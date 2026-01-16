using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BubbleDialog : Bubble, IPointerClickHandler, IEventSystemHandler
{
	private static List<BubbleDialog> Opened = new List<BubbleDialog>();

	public Text Text;

	public Animation Anims;

	public Button NextButton;

	public GraphicRaycaster Raycaster;

	public Transform CameraTarget;

	public RectTransform MoveableBubble;

	private Action onNext;

	private bool isClosing;

	private float currentPos;

	public ITutorialStageController OwnerTutorial { get; private set; }

	public static EntityBase GetTarget(EntityBase _target, GameObject _speakerPrefab)
	{
		if (_speakerPrefab != null && (_target == null || _target.EntityData.prefab != _speakerPrefab))
		{
			_target = Player.Active.Entities.GetEntity((EntityBase _e) => _e.EntityData.prefab == _speakerPrefab);
		}
		return _target;
	}

	public static BubbleDialog Show(EntityBase _target, ITutorialStageController _owner, string _text, bool _closeOnAnyClick, bool _showButton, Action _onNext)
	{
		if (_target == null)
		{
			return null;
		}
		if (_target.ViewObject == null)
		{
			_target.ViewObjectCreate();
		}
		BubbleDialog bubbleDialog = null;
		BubbleGroup bubbleGroup = Bubbles.Get(_target.BubbleNode, "dlg");
		if (bubbleGroup != null)
		{
			bubbleDialog = bubbleGroup.bubbles.First() as BubbleDialog;
		}
		if (bubbleDialog == null)
		{
			bubbleDialog = Bubbles.BPrefab(UITutorialInterface.DialogBubblePrefab.gameObject).GetComponent<BubbleDialog>();
			Bubbles.ShowCustom(_target.BubbleNode, "dlg", bubbleDialog);
		}
		bubbleDialog.Init(_owner, _text, _closeOnAnyClick, _showButton, _onNext);
		if (bubbleDialog.CameraTarget != null && Map.instance.currentMode != Map.MapControlMode.Drag)
		{
			GameCamera.instance.Follow(bubbleDialog.CameraTarget);
		}
		return bubbleDialog;
	}

	public static void Hide(ITutorialStageController _owner)
	{
		for (int num = Opened.Count - 1; num >= 0; num--)
		{
			if (Opened[num].OwnerTutorial == _owner)
			{
				Opened[num].Close();
			}
		}
	}

	public void Init(ITutorialStageController _owner, string _text, bool _closeOnAnyClick, bool _showButton, Action _onNext)
	{
		if (OwnerTutorial != null)
		{
			OwnerTutorial.OnStopEvent -= Close;
		}
		OwnerTutorial = _owner;
		OwnerTutorial.OnStopEvent += Close;
		if (isClosing)
		{
			isClosing = false;
			Anims.Stop();
			Anims.Play("Show");
		}
		NextButton.gameObject.SetActive(_showButton);
		Raycaster.enabled = _showButton;
		GameCamera.OnClick -= CloseOnAnyClick;
		if (_closeOnAnyClick)
		{
			GameCamera.OnClick += CloseOnAnyClick;
		}
		isClosing = false;
		Text.text = _text;
		SetPosition(GetDesiredPos());
		onNext.Execute();
		onNext = _onNext;
	}

	public void SetPosition(float _percentage)
	{
		_percentage = Mathf.Clamp(_percentage, -0.5f, 0.5f);
		currentPos = _percentage;
		Vector2 anchoredPosition = MoveableBubble.anchoredPosition;
		anchoredPosition.x = ((RectTransform)MoveableBubble.parent).rect.width * (0f - _percentage - 0.5f);
		MoveableBubble.anchoredPosition = anchoredPosition;
	}

	private float GetDesiredPos()
	{
		float num = GameCamera.instance.camera.WorldToScreenPoint(base.transform.position).x - (float)Screen.width * 0.5f;
		return num / ((float)Screen.width - MoveableBubble.rect.width) * 2f;
	}

	private void Update()
	{
		float desiredPos = GetDesiredPos();
		float num = 0.15f + 0.1f * (float)Screen.width / (float)Screen.height;
		float num2 = Mathf.Min(Mathf.Pow(Mathf.Max(0f, Mathf.Abs(desiredPos - currentPos) - num), 0.5f), 1f);
		if (num2 > 0f)
		{
			SetPosition(Mathf.Lerp(currentPos, desiredPos, num2 * 10f * Time.deltaTime));
		}
	}

	private void Close(ITutorialStageController _tutorialStageController)
	{
		if (OwnerTutorial == _tutorialStageController)
		{
			Close();
		}
	}

	public void Close()
	{
		if (!isClosing)
		{
			if (GameCamera.CurrentZoomTargets.Contains(CameraTarget))
			{
				GameCamera.instance.StopFollow();
			}
			onNext.Execute();
			onNext = null;
			isClosing = true;
			Anims.Play("Hide");
		}
	}

	public void AnimatorFinish()
	{
		Bubbles.Hide(base.Owner, 0.01f);
	}

	private void OnEnable()
	{
		Opened.Add(this);
		Anims.Play("Show");
	}

	private void OnDisable()
	{
		if (OwnerTutorial != null)
		{
			OwnerTutorial.OnStopEvent -= Close;
		}
		OwnerTutorial = null;
		onNext.Execute();
		onNext = null;
		Opened.Remove(this);
		GameCamera.OnClick -= CloseOnAnyClick;
	}

	private void CloseOnAnyClick(Transform _transform)
	{
		Close();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.eligibleForClick)
		{
			Close();
		}
	}
}
