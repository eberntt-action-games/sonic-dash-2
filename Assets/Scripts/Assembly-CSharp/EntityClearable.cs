using System;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

[HideEntities]
public class EntityClearable : EntityBase
{
	public int Level = 1;

	[Id(typeof(QuestDatabase))]
	public int QuestRequired = -1;

	[Id(typeof(EntityDatabase))]
	[Tooltip("Сущность, создаваемая при очистке")]
	public int EntityOnClear = -1;

	public ItemLight[] GiveOnClear = new ItemLight[0];

	public ItemLight[] SpawnOnClear = new ItemLight[0];

	private ClearableObject obj;

	private EntityData viewedAs;

	public override EntityData EntityData
	{
		get
		{
			return viewedAs ?? base.EntityData;
		}
	}

	public event Action<bool> OnClearEnd;

	public static event Action<EntityClearable, bool> OnGlobalClearEnd;

	protected override void Init()
	{
		ComponentMapObjectData data = GetData<ComponentMapObjectData>();
		data.OnSelectFirst += CheckLevel;
		viewedAs = EntityDatabase.instance[EntityOnClear];
	}

	private bool CheckLevel(bool _b)
	{
		if (base.Player.level < Level)
		{
			SoaringText.instance.Init(Level, 1f);
			return true;
		}
		QuestData questData = QuestDatabase.Instance[QuestRequired];
		if (questData != null && !base.Player.Quests.IsPlayingOrComplete(questData))
		{
			SoaringText.instance.Init(Language.Get("wait_button", questData.name.Localize()));
			return true;
		}
		return false;
	}

	public void ClearingBegin()
	{
		if (obj != null)
		{
			obj.ClearingBegin();
		}
	}

	public bool ClearingEnd()
	{
		if (obj != null)
		{
			return obj.ClearingEnd();
		}
		return false;
	}

	protected override GameObject ViewObjectInstantiate(EntityData _entity)
	{
		return base.ViewObjectInstantiate(base.EntityDataActual);
	}

	protected override void OnViewEnable()
	{
		obj = GetViewComponent<ClearableObject>();
		if (obj != null)
		{
			obj.OnClearEnd += DestroyOnClear;
		}
	}

	private void DestroyOnClear(bool _b)
	{
		if (_b)
		{
			base.Player.Items.AddItems(ItemLight.AsItems(GiveOnClear), base.ViewGameObject, StatisticTag.DESTROY, ProcessMethod.NoCheck);
			ItemLight[] spawnOnClear = SpawnOnClear;
			foreach (ItemLight itemLight in spawnOnClear)
			{
				ItemObject itemObject = ItemObject.Create(itemLight, base.ViewObjectPosition + Vector3.one.RandomXZ(-0.5f, 0.5f));
				ObjectParticle objectParticle = itemObject.gameObject.AddComponent<ObjectParticle>();
				objectParticle.Life = -1f;
				objectParticle.Drag = new Vector3(0.98f, 1f, 0.98f);
				objectParticle.BounseKoef = new Vector3(0.6f, -0.25f, 0.6f);
				objectParticle.UseBounce = true;
				objectParticle.Speed = Vector3.up * 3f + new Vector3(1f, 0f, 1f).RandomXZ(-1f);
				objectParticle.Gravity = Vector3.down * 9.81f;
			}
			EntityData entityData = EntityDatabase.instance[EntityOnClear];
			if (entityData != null)
			{
				EntityBase.Create(entityData, base.ViewObjectPosition, null, Controller).ViewObjectCreate();
			}
			UnityEngine.Object.Destroy(obj.gameObject, 3f);
			Destroy(false, false);
		}
		this.OnClearEnd.Execute(_b);
		EntityClearable.OnGlobalClearEnd.Execute(this, _b);
	}

	protected override void OnViewDisable()
	{
		if (obj != null)
		{
			obj.OnClearEnd -= DestroyOnClear;
		}
		obj = null;
	}
}
