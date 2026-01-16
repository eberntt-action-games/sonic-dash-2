using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectionHighlight : MonoBehaviour
{
	private delegate void EventHandler();

	public static SelectionHighlight instance;

	[SerializeField]
	private Transform highlight;

	[SerializeField]
	private Image sprite;

	[SerializeField]
	private TweenAlpha alphaTweener;

	private List<EventDelegate> onFinishedDelegate;

	private void Awake()
	{
		instance = this;
		onFinishedDelegate = new List<EventDelegate>
		{
			new EventDelegate(delegate
			{
				sprite.gameObject.SetActive(false);
			})
		};
	}

	private void OnDestroy()
	{
		instance = null;
	}

	private void Start()
	{
		alphaTweener.duration = 0.2f;
	}

	public void ShowHighlight(MapObject mapObject, bool _doFollow = false)
	{
		StopAllCoroutines();
		StartCoroutine(ShowRoutine(delegate
		{
			if ((bool)mapObject)
			{
				sprite.gameObject.SetActive(true);
				alphaTweener.onFinished = null;
				alphaTweener.PlayForward();
				sprite.rectTransform.sizeDelta = new Vector2(230f * mapObject.MapSize.x, 230f * mapObject.MapSize.z);
				if (!_doFollow)
				{
					highlight.position = mapObject.transform.position.SetY(0f) + new Vector3(0.15f, 0.1f, 0.15f);
				}
				else
				{
					StartCoroutine(doFollow(mapObject));
				}
			}
		}));
	}

	private IEnumerator doFollow(MapObject _mapObject)
	{
		while (_mapObject != null)
		{
			highlight.position = _mapObject.transform.position.SetY(0f) + new Vector3(0.15f, 0.1f, 0.15f);
			yield return null;
		}
	}

	public void ShowHighlight(Vector3 position, Vector2 size)
	{
		StopAllCoroutines();
		StartCoroutine(ShowRoutine(delegate
		{
			sprite.gameObject.SetActive(true);
			alphaTweener.onFinished = null;
			alphaTweener.PlayForward();
			sprite.rectTransform.sizeDelta = new Vector2(200f * size.x, 200f * size.y);
			highlight.position = new Vector3(position.x, 0f, position.z) + new Vector3(0.1f, 0.1f, 0.1f);
		}));
	}

	private IEnumerator ShowRoutine(EventHandler onShow)
	{
		if (sprite.gameObject.activeInHierarchy)
		{
			Hide();
		}
		while (sprite.gameObject.activeInHierarchy)
		{
			yield return null;
		}
		yield return null;
		onShow();
	}

	public void Hide()
	{
		if (sprite.gameObject.activeInHierarchy)
		{
			alphaTweener.onFinished = onFinishedDelegate;
			alphaTweener.PlayReverse();
		}
	}
}
