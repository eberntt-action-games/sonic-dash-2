using System;
using System.Collections.Generic;
using Foranj.SDK.Items;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
public class QuestData : DatabaseEntry
{
	public QuestCategory Category;

	public StringLocale Title;

	public StringLocale Description;

	[Tooltip("Префаб моба, дающего квест")]
	public GameObject GiverPrefab;

	[Tooltip("Уровень игрока с которого данный квест может быть запущен")]
	public int Level = 1;

	[Tooltip("Список квестов, необходимых для завершения прежде чем данный квест может быть запущен")]
	public QuestData[] RequiredQuests = new QuestData[0];

	[Tooltip("Награда за выполнение квеста")]
	public Item[] Reward = new Item[0];

	[Tooltip("Использовать ли отложенный запуск для квеста.")]
	public bool UsePending = true;

	[Tooltip("Квест может выполняться только на указанном уровне")]
	public bool LevelBinding;

	[SerializeField]
	private GameObject holder;

	[SerializeField]
	private QuestActionsOrder order;

	public GameObject Holder
	{
		get
		{
			return holder;
		}
	}

	public QuestActionsOrder Order
	{
		get
		{
			return order;
		}
	}

	public List<QuestActions> Stages
	{
		get
		{
			return Order.Acts;
		}
	}

	public QuestActions GetStage(int _position)
	{
		return Stages.Get(_position);
	}

	public override List<ScriptableObject> ComponentList()
	{
		return null;
	}

	public override string GetCategoryKey()
	{
		return Category.ToString();
	}

	public override byte GetCategoryID()
	{
		return (byte)Category;
	}

	public override void SetCategory(byte _categoryID)
	{
		Category = (QuestCategory)_categoryID;
	}
}
