using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Billboard))]
public class ItemObject : ClickerObjectBase, IClickable, IEventSystemHandler
{
	private Item _item;

	public bool IsSaved = true;

	public SpriteRenderer Sprite;

	private static bool CheckedPrefab = false;

	private static ItemObject ClickerPrefab = null;

	private static SpawnPool Pool;

	public static readonly List<ItemObject> Items = new List<ItemObject>();

	public Item Item
	{
		get
		{
			return _item;
		}
		set
		{
			_item = value;
			ApplyItem();
		}
	}

	private void ApplyItem()
	{
		if (!(Sprite == null))
		{
			Sprite.sprite = ((!(_item != null)) ? null : _item.Data.icon);
		}
	}

	public void OnTap()
	{
		if (!(_item == null) && Player.Current.Items.AddItem(Item, base.gameObject, StatisticTag.DESTROY))
		{
			Items.Remove(this);
			_item = null;
			OnCollected();
		}
	}

	protected override void Reset()
	{
		base.Reset();
		cldr.size = new Vector3(1f, 1f, 0f);
		Sprite = GetComponentInChildren<SpriteRenderer>();
		if (Sprite == null)
		{
			Sprite = base.gameObject.AddComponent<SpriteRenderer>();
			Sprite.material = Materials.Get(MaterialType.Sprite);
		}
	}

	public static ItemObject Create(Item _item, Vector3 _position)
	{
		if (!CheckedPrefab)
		{
			CheckedPrefab = true;
			if (PoolManager.Pools.ContainsKey("clickers"))
			{
				Pool = PoolManager.Pools["clickers"];
				if (Pool.prefabs.ContainsKey("ItemObject"))
				{
					ClickerPrefab = Pool.prefabs["ItemObject"].GetComponent<ItemObject>();
				}
			}
		}
		ItemObject itemObject;
		if (ClickerPrefab == null)
		{
			itemObject = new GameObject(_item.name).AddComponent<ItemObject>();
			itemObject.Reset();
		}
		else
		{
			itemObject = Pool.Spawn(ClickerPrefab.transform).GetComponent<ItemObject>();
		}
		Items.Add(itemObject);
		itemObject.Item = _item;
		itemObject.transform.position = _position;
		return itemObject;
	}

	public static void Destroy(ItemObject _object)
	{
		if (ClickerPrefab == null)
		{
			Object.Destroy(_object.gameObject);
		}
		else
		{
			Pool.Despawn(_object.transform);
		}
		Items.Remove(_object);
	}

	private void OnEnable()
	{
		OnInit();
	}

	[RuntimeInitializeOnLoadMethod]
	private static void InitSave()
	{
		PlayerData.SerializationSubscribe("iobj", OnSerialize, OnDeserialize);
	}

	private static JsonArray OnSerialize(Player _player)
	{
		if (Items.Count == 0)
		{
			return null;
		}
		JsonArray jsonArray = new JsonArray(Items.Count);
		foreach (ItemObject item in Items)
		{
			if (!(item.Item == null) && item.IsSaved)
			{
				JsonObject jsonObject = new JsonObject();
				jsonObject["i"] = item.Item.Serialize();
				jsonObject["p"] = item.transform.position.SerializeXZ();
				jsonArray.Add(jsonObject);
			}
		}
		return jsonArray;
	}

	private static void OnDeserialize(Player _player, JsonArray _data)
	{
		for (int num = Items.Count - 1; num >= 0; num--)
		{
			Destroy(Items[num]);
		}
		if (_data == null || !_player.IsCurrent())
		{
			return;
		}
		foreach (JsonObject _datum in _data)
		{
			Create(new Item(_datum.Get<JsonObject>("i")), _datum.Get<JsonObject>("p").DeserializeAsVector3());
		}
	}
}
