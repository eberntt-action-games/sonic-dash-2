using System;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Quests;

public class EntitySnowman : EntityCitizen
{
	public List<int> ItemsAcquired = new List<int>();

	public event Action<Item[]> OnItemAcquired;

	protected override void Init()
	{
		base.Init();
		base.IsTemporary = false;
		EntityNPC.OnGlobalSold += Sold;
		GetData<ComponentMapObjectData>().OnSelectFirst += OnTap;
	}

	private bool OnTap(bool _b)
	{
		if (base.CurrentEntityState == EntityState.UPGRADE)
		{
			EntitySanta entity = base.Player.Entities.GetEntity<EntitySanta>();
			if (entity == null)
			{
				return true;
			}
			if (entity.ViewObject != null)
			{
				entity.GetData<ComponentMapObjectData>().OnObjectSelect();
			}
			else
			{
				SoaringText.instance.Init(Language.Get("tut5SantaFirst"));
				GameCamera.instance.ShowObject(base.Player.Entities.GetEntity<EntitySleds>().ViewObjectTransform);
			}
			return true;
		}
		if (base.Quest != null)
		{
			UIMobsInterface.Show(this);
			return true;
		}
		return false;
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		base.Destroy(_isClearing, _removeViewObject);
		EntityNPC.OnGlobalSold -= Sold;
	}

	private void Sold(EntityNPC _entityNpc, QuestInfo _questInfo)
	{
		if (!(_entityNpc is EntitySanta) || base.CurrentEntityState != EntityState.UPGRADE)
		{
			return;
		}
		foreach (QuestTask task in _questInfo.tasks)
		{
			ItemsAcquired.AddOnce(task.Item.id);
		}
		this.OnItemAcquired.Execute(_questInfo.tasks.ToItems());
	}

	protected override bool CanTakeQuest()
	{
		return base.Quest == null && base.Player.Tasks.GotPremade(MainGenerator);
	}

	protected override void CompleteQuest()
	{
		base.CompleteQuest();
		TakeQuest();
	}

	protected override void OnViewEnable()
	{
		base.OnViewEnable();
		base.map.mapObject.gameObject.layer = LayersManager.clickableLayer;
	}

	protected override void OnStop(Unit _unit)
	{
		if (isMoving)
		{
			isMoving = false;
			base.map.IsClickableReset(this);
			EntityNPC.onGlobalArrived.Execute(this);
			onArrived.Execute(this);
		}
		base.Target = null;
		PlayHello(unit.appearance.IdleAnimationStates.GetRandom());
		if (base.Quest != null && EntityNPC.onQuestRemind != null && _unit != null)
		{
			EntityNPC.onQuestRemind(this, base.Quest, true);
		}
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		if (base.CurrentEntityState != EntityState.UPGRADE)
		{
			return jsonObject;
		}
		JsonArray jsonArray = new JsonArray(ItemsAcquired.Count);
		foreach (int item in ItemsAcquired)
		{
			jsonArray.Add(item);
		}
		jsonObject["i"] = jsonArray;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		ItemsAcquired.Clear();
		JsonArray jsonArray = _data.Get<JsonArray>("i");
		if (jsonArray == null)
		{
			return;
		}
		foreach (object item in jsonArray)
		{
			ItemsAcquired.Add(item.Cast(-1));
		}
	}
}
