using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Plugins;
using UnityEngine;
using UnityEngine.UI;

public class UIChristmasTreeIndicator : WindowBase
{
	public Button MainButton;

	public ResourceIndicator Indicator;

	public UIValueSlider Slider;

	[Id(typeof(ItemDatabase))]
	public int JoyItemId;

	private EntityChristmasTree tree;

	protected override void Awake()
	{
		base.Awake();
		Player.Current.Items.ItemsUpdatedEvent += ItemsChanged;
		tree = Player.Current.Entities.GetEntity<EntityChristmasTree>();
		if (tree == null)
		{
			EntityBase.OnEntityVisibility += FindTree;
		}
		else
		{
			FindTree(tree.ViewObject, true);
		}
		MainButton.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		if (tree != null)
		{
			GameCamera.instance.ShowObject(tree.ViewObjectTransform);
		}
	}

	private void FindTree(EntityView _entityView, bool _b)
	{
		if (_b)
		{
			if (_entityView == null || _entityView.Entity == null)
			{
				Debug.LogError("wtf?");
			}
			tree = _entityView.Entity as EntityChristmasTree;
			if (tree != null)
			{
				UpdateSlider();
				tree.OnRequrementsUpdated += UpdateSlider;
				tree.OnThisEntityDestroy += OnTreeDestroyed;
				EntityBase.OnEntityVisibility -= FindTree;
			}
		}
	}

	private void OnTreeDestroyed(bool _b)
	{
		tree.OnRequrementsUpdated -= UpdateSlider;
		tree.OnThisEntityDestroy -= OnTreeDestroyed;
		tree = null;
		EntityBase.OnEntityVisibility += FindTree;
	}

	private void OnDestroy()
	{
		EntityBase.OnEntityVisibility -= FindTree;
		if (tree != null)
		{
			tree.OnRequrementsUpdated -= UpdateSlider;
		}
	}

	private void UpdateSlider()
	{
		Slider.SetWithoutAnimation(Player.Current.Items.ItemCount(JoyItemId), tree.JoyNeeded);
	}

	private void ItemsChanged(int _pId, int _pCount, StatisticTag pStatisticTag)
	{
		if (_pId == JoyItemId)
		{
			Open();
			StopAllCoroutines();
			this.CallTimeout(base.Close, 5f);
		}
	}
}
