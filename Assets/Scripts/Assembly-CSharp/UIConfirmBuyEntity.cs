using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.UI;

public class UIConfirmBuyEntity : WindowBase
{
	public Image priceImage;

	public Text priceText;

	public Button revert;

	public Button ok;

	public Button no;

	public Button toStorage;

	[SerializeField]
	private GameObject pricePanel;

	[SerializeField]
	private Button EditModeButton;

	[SerializeField]
	private Text confirmText;

	private readonly string confirmTag = "confirm_move";

	public static UIConfirmBuyEntity instance;

	[HideInInspector]
	public EntityBase _currentEntity;

	protected override void Awake()
	{
		instance = this;
		base.Awake();
		if (ok != null)
		{
			ok.onClick.AddListener(delegate
			{
				if (Map.instance.DragAccept())
				{
					Close();
				}
			});
		}
		if (no != null)
		{
			no.onClick.AddListener(delegate
			{
				if (Map.instance.DragCancel())
				{
					Close();
				}
			});
		}
		if (revert != null)
		{
			revert.onClick.AddListener(delegate
			{
				Map.instance.DoFlip();
			});
		}
		if (toStorage != null)
		{
			toStorage.onClick.AddListener(delegate
			{
				EntityBase entity = Map.instance.CurrenltyDragged.data.Entity;
				Map.instance.DragCancel(true);
				if (Player.Current.Entities.AddEntityInStorage(entity))
				{
					Close();
				}
			});
		}
		if (EditModeButton != null)
		{
			EditModeButton.onClick.AddListener(EditModeOn);
		}
	}

	public override void OnOpen()
	{
		pricePanel.SetActive(true);
		Map.OnDragFinalize += Map_OnDragEnd;
		if (Player.Current.Entities.FoundationsOn)
		{
			EditModeOn();
		}
		List<GameObject> list = new List<GameObject>(2);
		if ((bool)ok)
		{
			list.Add(ok.gameObject);
		}
		if ((bool)revert)
		{
			list.Add(revert.gameObject);
		}
		GameCamera.Allow(this, GameCamera.Restrictions.None, null, list);
		base.OnOpen();
	}

	private void Map_OnDragEnd(MapObject obj)
	{
		Close();
	}

	public override void OnClose()
	{
		Map.OnDragFinalize -= Map_OnDragEnd;
		Map.instance.DragAccept();
		EndBuy();
		GameCamera.Disallow(this);
		Player.Current.Entities.HideFoundations();
		pricePanel.SetActive(false);
		confirmText.gameObject.SetActive(false);
		base.OnClose();
	}

	private void EditModeOn()
	{
		EditModeButton.onClick.RemoveAllListeners();
		EditModeButton.onClick.AddListener(EditModeOff);
		Player.Current.Entities.ShowFoundations(_currentEntity);
	}

	private void EditModeOff()
	{
		EditModeButton.onClick.RemoveAllListeners();
		EditModeButton.onClick.AddListener(EditModeOn);
		Player.Current.Entities.HideFoundations();
		Player.Current.Entities.FoundationsOn = false;
	}

	public override bool Open(EntityBase _entity)
	{
		if (base.IsOpened)
		{
			if (_currentEntity == _entity)
			{
				return false;
			}
			Player.Current.Entities.HideFoundations();
			_currentEntity = _entity;
			if (Player.Current.Entities.FoundationsOn)
			{
				EditModeOn();
			}
		}
		else
		{
			_currentEntity = _entity;
		}
		if (base.IsOpened || base.Open(_entity))
		{
			pricePanel.SetActive(false);
			if (toStorage != null)
			{
				ComponentMapObjectData data = _entity.GetData<ComponentMapObjectData>();
				toStorage.gameObject.SetActive(data != null && data.Storeable);
			}
			confirmText.gameObject.SetActive(true);
			confirmText.text = confirmTag.Localize();
			return true;
		}
		return false;
	}

	public IEnumerator BuyNext(EntityData entity, bool takeMoney)
	{
		yield return new WaitForSeconds(0.1f);
		StartBuy(entity, takeMoney);
	}

	public void StartBuy(EntityData entity, bool takeMoney)
	{
		if (!base.IsOpened && !TryOpen())
		{
			return;
		}
		_currentEntity = EntityBuilder.CreateDraggable(entity, takeMoney);
		Map.OnDragFinalize -= Map_OnDragEnd;
		Map.OnDragFinalize += Map_OnDragEnd;
		if (takeMoney)
		{
			Open();
			pricePanel.SetActive(true);
			if (toStorage != null)
			{
				toStorage.gameObject.SetActive(false);
			}
			Item item = entity.Price();
			priceText.text = item.Count.ToString();
			priceImage.sprite = ((!(item.Data != null)) ? priceImage.sprite : item.Data.icon);
		}
	}

	public void EndBuy()
	{
		_currentEntity = null;
	}
}
