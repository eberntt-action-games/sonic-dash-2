using AnimationOrTween;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickableItemPrefab : ItemPrefab, IPointerDownHandler, IEventSystemHandler
{
	[SerializeField]
	protected TweenScale iconScaleTweener;

	protected int myId;

	[SerializeField]
	protected bool showHint;

	protected bool isItem = true;

	public int ItemId
	{
		get
		{
			return myId;
		}
	}

	protected virtual void Awake()
	{
		iconScaleTweener.method = UITweener.Method.EaseInOut;
		iconScaleTweener.duration = 0.25f;
		iconScaleTweener.SetOnFinished(new EventDelegate(OnTweenerFinished)
		{
			oneShot = false
		});
	}

	private void OnTweenerFinished()
	{
		if (iconScaleTweener.direction == Direction.Forward)
		{
			iconScaleTweener.PlayReverse();
		}
	}

	protected void MaximazeIcon()
	{
		iconScaleTweener.ResetToBeginning();
		iconScaleTweener.SetOnFinished(new EventDelegate(OnTweenerFinished)
		{
			oneShot = false
		});
		iconScaleTweener.PlayForward();
	}

	protected void MinIcon()
	{
		image.transform.localScale = Vector3.one;
	}

	public virtual void Init(int id, int count, int need, bool _showCount = true)
	{
		myId = id;
		showHint = true;
		image.sprite = ItemDatabase.instance[id].icon;
		countText.text = string.Format("{1}/{0}", need, count);
		if (count >= need)
		{
			countText.color = GUIItem.GoodColor;
		}
		else
		{
			countText.color = GUIItem.BadColor;
		}
	}

	public override void Init(int id, string count)
	{
		base.Init(id, count);
		showHint = true;
		myId = id;
	}

	public void Init(ItemData itemData, Color _color, string _text = null)
	{
		myId = itemData.id;
		Init(itemData.icon, _text);
		countText.color = _color;
	}

	public virtual void OnPointerDown(PointerEventData eventData)
	{
		MaximazeIcon();
		ShowHint();
		AudioController.Play("tap");
	}

	protected virtual void ShowHint()
	{
		if (showHint && myId != Player.Current.Items.Coins.id)
		{
			if (isItem)
			{
				GUIManager.Instance.GetWindow<UIItemHInt>().Init(new Item(myId, 0));
			}
			else
			{
				GUIManager.Instance.GetWindow<UIItemHInt>().Init(EntityDatabase.instance[myId]);
			}
		}
	}

	protected virtual void HideHint()
	{
		GUIManager.Instance.GetWindow<UIItemHInt>().Close();
	}
}
