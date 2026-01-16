using System;
using System.Collections.Generic;
using Foranj.SDK.Items;
using Foranj.SDK.Quests;
using UnityEngine;
using UnityEngine.Serialization;

public class EntityMineSettings : MonoBehaviour
{
	[Serializable]
	public class TypeBase
	{
		[HideInInspector]
		public int id;

		[Tooltip("Имя блока")]
		public string Name;

		[Tooltip("Вес блока для определения шанса его выпадения. Выше вес - больше шанс")]
		public float Weight = 1f;

		public static bool operator ==(TypeBase _l, TypeBase _r)
		{
			if ((object)_l == null || (object)_r == null)
			{
				return (object)_l == _r;
			}
			return _l.id == _r.id;
		}

		public static bool operator !=(TypeBase _l, TypeBase _r)
		{
			return !(_l == _r);
		}
	}

	[Serializable]
	public class BlockType : TypeBase
	{
		[Tooltip("Множитель для шанса руды в текущем блоке. 0 - руда в нём быть не может")]
		public float OreChanceMultiplier = 1f;

		[Tooltip("Если истина - блок будет невидим")]
		public bool Transparent;

		[Tooltip("Прочность блока. Ломается при достижении 0")]
		public int HP = 1;

		[Tooltip("Расширение блока. Если больше 0 - после создания блок начнёт расширяться во все стороны. Чем больше значение - тем сильнее он расширится")]
		public IntPair Expand = new IntPair(0, 0);

		[Tooltip("Насколько расширение блока ослабляется при переходе на следующий блок")]
		public IntPair ExpandReduction = new IntPair(0, 0);

		[Tooltip("Изображения. Центр и 4 стороны часовой стрелке, начиная с верха")]
		public Sprite[] Images = new Sprite[5];
	}

	[Serializable]
	public class OreType : TypeBase
	{
		public enum RewardType
		{
			Fixed = 0,
			Random = 1
		}

		[Tooltip("Тип получаемого предмета")]
		public RewardType Type;

		public int DataID;

		[Tooltip("Изображение закопаной руды")]
		public Sprite Image;

		[Tooltip("Префаб выкопаной руды")]
		[FormerlySerializedAs("ToolPrefab")]
		public UIMineItem Prefab;

		public List<Item> GetItems()
		{
			switch (Type)
			{
			case RewardType.Fixed:
			{
				List<Item> list2 = new List<Item>();
				list2.Add(new Item(ItemDatabase.instance[DataID], 1));
				return list2;
			}
			case RewardType.Random:
			{
				QuestInfo questInfo = TaskDatabase.instance[DataID].Generate(null);
				List<Item> list = new List<Item>(questInfo.tasks.Count + questInfo.rewards.Count);
				foreach (QuestTask task in questInfo.tasks)
				{
					list.Add(task.Item);
				}
				{
					foreach (QuestReward reward in questInfo.rewards)
					{
						list.Add(reward.Item);
					}
					return list;
				}
			}
			default:
				return null;
			}
		}
	}

	public abstract class ToolLogic
	{
		public delegate void OnToolUsedDelegate(ToolLogic _logic, EntityMine.Tile _centerTile, EntityMine.Tile[] _targets);

		[NonSerialized]
		public Tool Settings;

		public static event OnToolUsedDelegate OnToolUsed;

		public bool CanBePlaced(EntityMine _mine, int _x, int _y)
		{
			return CanBePlaced(_mine.Get(_x, _y));
		}

		public bool CanBePlaced(EntityMine.Tile _tile)
		{
			if (_tile == null)
			{
				return false;
			}
			bool flag = (int)((uint)((!_tile.Transparent) ? 1 : 2) & (uint)Settings.Placement) > 0;
			if (flag && !_tile.Transparent && !_tile.IsDestructable)
			{
				flag = false;
			}
			return flag;
		}

		public abstract EntityMine.Tile[] GetTargets(EntityMine _mine, int _x, int _y);

		public bool IsUseable(EntityMine.Tile _tile)
		{
			EntityMine.Tile[] targets = GetTargets(_tile.Owner, _tile.X, _tile.Owner.Global2Local(_tile.Y));
			if (targets == null)
			{
				return false;
			}
			return _tile.Owner.GotBlock(targets);
		}

		public bool Use(EntityMine _mine, int _x, int _y)
		{
			EntityMine.Tile[] targets = GetTargets(_mine, _x, _y);
			if (targets == null)
			{
				return false;
			}
			if (_mine.GotBlock(targets))
			{
				if (ToolLogic.OnToolUsed != null)
				{
					ToolLogic.OnToolUsed(this, _mine.Get(_x, _y), targets);
				}
				_mine.Hit(Settings.Damage, targets);
				return true;
			}
			return false;
		}

		public bool Use(EntityMine.Tile _tile)
		{
			return Use(_tile.Owner, _tile.X, _tile.YLocal);
		}
	}

	public class ToolLogicSingle : ToolLogic
	{
		public override EntityMine.Tile[] GetTargets(EntityMine _mine, int _x, int _y)
		{
			EntityMine.Tile tile = _mine.Get(_x, _y);
			return (tile == null) ? null : new EntityMine.Tile[1] { tile };
		}
	}

	public class ToolLogicHorizontal : ToolLogic
	{
		public override EntityMine.Tile[] GetTargets(EntityMine _mine, int _x, int _y)
		{
			int damage = Settings.Damage;
			List<EntityMine.Tile> list = new List<EntityMine.Tile>(_mine.Settings.GridWidth);
			if ((Settings.Placement & Tool.PlacementType.AtBlocks) > (Tool.PlacementType)0)
			{
				list.Add(_mine.Get(_x, _y));
			}
			for (int i = _x + 1; i < _mine.Settings.GridWidth; i++)
			{
				EntityMine.Tile tile = _mine.Get(i, _y);
				if (tile == null || !tile.IsDestructable)
				{
					break;
				}
				list.Add(tile);
				if (tile.HP - damage > 0)
				{
					break;
				}
			}
			for (int num = _x - 1; num >= 0; num--)
			{
				EntityMine.Tile tile2 = _mine.Get(num, _y);
				if (tile2 == null || !tile2.IsDestructable)
				{
					break;
				}
				list.Add(tile2);
				if (tile2.HP - damage > 0)
				{
					break;
				}
			}
			return list.ToArray();
		}
	}

	public class ToolLogicBox : ToolLogic
	{
		public override EntityMine.Tile[] GetTargets(EntityMine _mine, int _x, int _y)
		{
			bool flag = (Settings.Placement & Tool.PlacementType.AtBlocks) > (Tool.PlacementType)0;
			List<EntityMine.Tile> list = new List<EntityMine.Tile>(8);
			for (int i = _y - 1; i <= _y + 1; i++)
			{
				for (int j = _x - 1; j <= _x + 1; j++)
				{
					if (flag || j != _x || i != _y)
					{
						EntityMine.Tile tile = _mine.Get(j, i);
						if (tile != null)
						{
							list.Add(tile);
						}
					}
				}
			}
			return list.ToArray();
		}
	}

	[Serializable]
	public class Tool
	{
		[Flags]
		public enum PlacementType
		{
			AtBlocks = 1,
			AtEmptySpace = 2,
			Anywhere = 3
		}

		[Tooltip("Имя")]
		public string Name;

		[Tooltip("Тип предмета")]
		[Id(typeof(ItemDatabase))]
		public int Item;

		[Tooltip("Урон от инструмента")]
		public int Damage = 1;

		[Tooltip("Использование инструментов на сетке")]
		public PlacementType Placement = PlacementType.AtEmptySpace;

		[Tooltip("Префаб с анимацией инструмента")]
		public UIMineToolAnimation ToolPrefab;

		[SerializeField]
		[Tooltip("Логика инструмента")]
		[TypeSerialisedFilter(typeof(ToolLogic), false)]
		private TypeSerialized logic;

		private ToolLogic _logic;

		public ItemData ItemData
		{
			get
			{
				return ItemDatabase.instance[Item];
			}
		}

		public ToolLogic Logic
		{
			get
			{
				if (_logic == null)
				{
					_logic = (ToolLogic)Activator.CreateInstance(logic);
					_logic.Settings = this;
				}
				return _logic;
			}
		}
	}

	[Header("Сетка")]
	[Tooltip("Ширина сетки")]
	public int GridWidth = 7;

	[Tooltip("Высота сетки")]
	public int GridHeight = 7;

	[Tooltip("Обзор будет снижаться чтобы на указанном уровне не было дыр в полу")]
	public int FloorLevel = 7;

	[Header("Блоки")]
	[Tooltip("Типы земли")]
	public BlockType[] TileTypes = new BlockType[0];

	[Tooltip("Кадрый урона. Начиная с самого сильного.")]
	public Sprite[] DamageFrames = new Sprite[0];

	[Header("Руда")]
	[Tooltip("Типы руды")]
	public OreType[] OreTypes = new OreType[0];

	[Tooltip("Шанс на спавн руды")]
	public float OreChance = 0.05f;

	[Header("Инструменты")]
	[Tooltip("Типы инструментов")]
	public Tool[] Tools = new Tool[0];

	private void OnValidate()
	{
		for (int num = TileTypes.Length - 1; num >= 0; num--)
		{
			TileTypes[num].id = num;
		}
		for (int num2 = OreTypes.Length - 1; num2 >= 0; num2--)
		{
			OreTypes[num2].id = num2;
		}
	}
}
