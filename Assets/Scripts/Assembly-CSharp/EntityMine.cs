using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using UnityEngine;

public class EntityMine : EntityRepairable
{
	public class Tile : TiledGrid.ITile, ISerializable<JsonObject>
	{
		public EntityMine Owner;

		public int X;

		public int Y;

		public EntityMineSettings.BlockType Block;

		public EntityMineSettings.OreType Ore;

		public bool IsVisible;

		public int HP = 1;

		public int Expand;

		public static IntPair[] Dir4 = new IntPair[4]
		{
			new IntPair(0, -1),
			new IntPair(1, 0),
			new IntPair(0, 1),
			new IntPair(-1, 0)
		};

		public static IntPair[] Dir8 = new IntPair[8]
		{
			new IntPair(-1, 0),
			new IntPair(-1, -1),
			new IntPair(0, -1),
			new IntPair(1, -1),
			new IntPair(1, 0),
			new IntPair(1, 1),
			new IntPair(0, 1),
			new IntPair(-1, 1)
		};

		public int YLocal
		{
			get
			{
				return Owner.Global2Local(Y);
			}
		}

		public bool IsDestructable
		{
			get
			{
				return Block.HP >= 0;
			}
		}

		public bool Transparent
		{
			get
			{
				return (HP <= 0 && IsDestructable) || Block.Transparent;
			}
		}

		public int Mask { get; private set; }

		public int ShadowMask { get; private set; }

		public int NodeInGridIndex
		{
			get
			{
				return X + Owner.Global2Local(Y) * Owner.Settings.GridWidth;
			}
		}

		public Tile()
		{
		}

		public Tile(EntityMine _owner, int _x, int _y, EntityMineSettings.BlockType _type)
		{
			Owner = _owner;
			X = _x;
			Y = _y;
			Block = _type;
			HP = _type.HP;
			Expand = UnityEngine.Random.Range(_type.Expand.Left, _type.Expand.Right + 1);
		}

		public Tile(EntityMine _owner, JsonObject _data)
		{
			Owner = _owner;
			Deserialize(_data);
		}

		public void UpdateTileMask()
		{
			int num = Owner.Global2Local(Y);
			Mask = 0;
			for (int num2 = Dir4.Length - 1; num2 >= 0; num2--)
			{
				IntPair intPair = Dir4[num2];
				Mask |= (CheckConnection(X + intPair.Left, num + intPair.Right) ? (1 << num2) : 0);
			}
		}

		public void UpdateTileMask(int _directionIndex, bool _isConnected)
		{
			if (_isConnected)
			{
				Mask |= 1 << _directionIndex;
			}
			else
			{
				Mask &= ~(1 << _directionIndex);
			}
		}

		public void UpdateTileMask(int _directionIndex)
		{
			IntPair intPair = Dir4[_directionIndex];
			UpdateTileMask(_directionIndex, CheckConnection(X + intPair.Left, YLocal + intPair.Right));
		}

		public void UpdateTileMaskNeighbours()
		{
			int num = Owner.Global2Local(Y);
			for (int num2 = Dir4.Length - 1; num2 >= 0; num2--)
			{
				IntPair intPair = Dir4[num2];
				UpdateTileMaskNeighbours(X + intPair.Left, num + intPair.Right, (num2 + 2) % 4);
			}
		}

		private void UpdateTileMaskNeighbours(int _x, int _y, int _direction)
		{
			Tile tile = Get(Owner.Tiles, _x, _y);
			if (tile != null)
			{
				tile.UpdateTileMask(_direction, tile.CheckConnection(this));
			}
		}

		private bool CheckConnection(int _x, int _y)
		{
			return CheckConnection(Get(Owner.Tiles, _x, _y));
		}

		private bool CheckConnection(Tile _tile)
		{
			return _tile != null && _tile.Block == Block && _tile.Transparent == Transparent;
		}

		public void UpdateShadowMask()
		{
			int num = Owner.Global2Local(Y);
			ShadowMask = 0;
			for (int num2 = Dir8.Length - 1; num2 >= 0; num2--)
			{
				IntPair intPair = Dir8[num2];
				ShadowMask |= (CheckShadow(X + intPair.Left, num + intPair.Right) ? (1 << num2) : 0);
			}
		}

		public void UpdateShadowMask(int _directionIndex, bool _gotShadow)
		{
			if (_gotShadow)
			{
				ShadowMask |= 1 << _directionIndex;
			}
			else
			{
				ShadowMask &= ~(1 << _directionIndex);
			}
		}

		public void UpdateShadowMask(int _directionIndex)
		{
			IntPair intPair = Dir8[_directionIndex];
			UpdateShadowMask(_directionIndex, CheckShadow(X + intPair.Left, YLocal + intPair.Right));
		}

		public void UpdateShadowMaskkNeighbours()
		{
			int num = Owner.Global2Local(Y);
			for (int num2 = Dir8.Length - 1; num2 >= 0; num2--)
			{
				IntPair intPair = Dir8[num2];
				Tile tile = Get(Owner.Tiles, X + intPair.Left, num + intPair.Right);
				if (tile != null)
				{
					tile.UpdateShadowMask((num2 + 4) % 8, tile.CheckShadow(this));
				}
			}
		}

		private bool CheckShadow(int _x, int _y)
		{
			return CheckShadow(Get(Owner.Tiles, _x, _y));
		}

		private bool CheckShadow(Tile _tile)
		{
			return _tile == null || !_tile.IsVisible;
		}

		public override string ToString()
		{
			return Block.Name + " [" + X + ", " + Y + "]";
		}

		public JsonObject Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject["x"] = X;
			jsonObject["y"] = Y;
			jsonObject["b"] = Block.id;
			if (Ore != null)
			{
				jsonObject["o"] = Ore.id;
			}
			if (HP != Block.HP)
			{
				jsonObject["h"] = HP;
			}
			if (IsVisible)
			{
				jsonObject["v"] = true;
			}
			if (Expand > 0)
			{
				jsonObject["e"] = Expand;
			}
			return jsonObject;
		}

		public void Deserialize(JsonObject _data)
		{
			X = _data.Get("x", 0);
			Y = _data.Get("y", 0);
			Block = Owner.Settings.TileTypes[_data.Get("b", 0)];
			Ore = Owner.Settings.OreTypes.Get(_data.Get("o", -1));
			HP = _data.Get("h", Block.HP);
			IsVisible = _data.Get("v", false);
			Expand = _data.Get("e", 0);
		}
	}

	public class OreItem : ISerializable<JsonObject>
	{
		public EntityMine Owner;

		public int X;

		public int Y;

		public EntityMineSettings.OreType Ore;

		public List<Item> Container;

		public int YLocal
		{
			get
			{
				return Owner.Global2Local(Y);
			}
		}

		public OreItem(EntityMine _owner, EntityMineSettings.OreType _ore)
		{
			Owner = _owner;
			Ore = _ore;
			Container = _ore.GetItems();
		}

		public OreItem(EntityMine _owner, Tile _tile)
			: this(_owner, _tile.Ore)
		{
			X = _tile.X;
			Y = _tile.Y;
		}

		public OreItem(EntityMine _owner, JsonObject _data)
		{
			Owner = _owner;
			Deserialize(_data);
		}

		public override string ToString()
		{
			return Ore.Name + " [" + X + ", " + Y + " (" + YLocal + ")]";
		}

		public JsonObject Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject["x"] = X;
			jsonObject["y"] = Y;
			jsonObject["o"] = Ore.id;
			if (Ore.Type == EntityMineSettings.OreType.RewardType.Random)
			{
				JsonArray jsonArray = new JsonArray(Container.Count);
				foreach (Item item in Container)
				{
					jsonArray.Add(item.Serialize());
				}
				jsonObject["r"] = jsonArray;
			}
			return jsonObject;
		}

		public void Deserialize(JsonObject _data)
		{
			X = _data.Get("x", 0);
			Y = _data.Get("y", 0);
			Ore = Owner.Settings.OreTypes[_data.Get("o", 0)];
			JsonArray jsonArray = _data.Get<JsonArray>("r");
			if (jsonArray != null)
			{
				Container = new List<Item>(jsonArray.Count);
				{
					foreach (JsonObject item in jsonArray)
					{
						Container.Add(new Item(item));
					}
					return;
				}
			}
			Container = Ore.GetItems();
		}
	}

	public delegate void OnLineAddedDelegate(IList<Tile> _newLine, int _lineDepth);

	public delegate void OnTilesModifiedDelegate(IList<Tile> _tiles);

	public delegate void OnOreMinedDelegate(Tile _sourceTile, OreItem _ore);

	public delegate void OnOreGatheredDelegate(OreItem _ore);

	public delegate void OnOreMovedDelegate(OreItem _ore, int _yPrevious);

	protected EntityMineSettings settings;

	public List<OreItem> Ores = new List<OreItem>();

	public Tile[][] Tiles;

	private int depth;

	private float currentOreChance;

	public EntityMineSettings Settings
	{
		get
		{
			if (settings == null)
			{
				settings = EntityData.prefab.GetComponent<EntityMineSettings>();
			}
			return settings;
		}
	}

	public int Depth
	{
		get
		{
			return depth - Tiles.Length + Settings.FloorLevel;
		}
	}

	public event OnLineAddedDelegate OnLineAdded;

	public event OnTilesModifiedDelegate OnTilesModified;

	public event OnTilesModifiedDelegate OnTileVisibilityChanged;

	public event OnOreMinedDelegate OnOreMined;

	public event OnOreGatheredDelegate OnOreGathered;

	public event OnOreMovedDelegate OnOreMoved;

	public event EntityMineSettings.ToolLogic.OnToolUsedDelegate OnToolUsed;

	protected override void Init()
	{
		base.Init();
		EntityMineSettings.ToolLogic.OnToolUsed += OnToolUsedProxy;
		Regenerate();
	}

	public override void Destroy(bool _isClearing = false, bool _removeViewObject = true)
	{
		EntityMineSettings.ToolLogic.OnToolUsed -= OnToolUsedProxy;
		base.Destroy(_isClearing, _removeViewObject);
	}

	private void OnToolUsedProxy(EntityMineSettings.ToolLogic _logic, Tile _centerTile, Tile[] _targets)
	{
		if (this.OnToolUsed != null && _centerTile != null && _centerTile.Owner == this)
		{
			this.OnToolUsed(_logic, _centerTile, _targets);
		}
	}

	private bool GotTools()
	{
		EntityMineSettings.Tool[] tools = Settings.Tools;
		foreach (EntityMineSettings.Tool tool in tools)
		{
			if (base.Player.Items.ItemCount(tool.Item) > 0)
			{
				return true;
			}
		}
		return false;
	}

	private void ItemsChanged(int _pId, int _pCount, StatisticTag _pStatisticTag)
	{
		for (int num = Settings.Tools.Length - 1; num >= 0; num--)
		{
			if (Settings.Tools[num].Item == _pId)
			{
				PlayAnimation(GotTools());
				break;
			}
		}
	}

	private void PlayAnimation(bool _isEnabled)
	{
		Anim.SetBool("IsEnabled", _isEnabled);
	}

	private void PlayerOnRepaired(EntityDatabase.IUnlockable _unlock)
	{
		base.OnRepaired -= PlayerOnRepaired;
		PlayAnimation(GotTools());
		base.Player.Items.ItemsUpdatedEvent += ItemsChanged;
	}

	protected override void OnViewEnable()
	{
		base.OnViewEnable();
		if (base.IsRepaired)
		{
			PlayAnimation(GotTools());
			base.Player.Items.ItemsUpdatedEvent += ItemsChanged;
		}
		else
		{
			base.OnRepaired += PlayerOnRepaired;
		}
	}

	protected override void OnViewDisable()
	{
		base.OnViewDisable();
		base.Player.Items.ItemsUpdatedEvent -= ItemsChanged;
		base.OnRepaired -= PlayerOnRepaired;
	}

	public void Regenerate()
	{
		depth = 0;
		currentOreChance = Settings.OreChance;
		Tiles = new Tile[Settings.GridHeight][];
		for (int i = 0; i < Settings.GridHeight; i++)
		{
			Tiles[i] = GenerateLine((i <= 0) ? null : Tiles[i - 1]);
		}
		for (int j = 0; j < Tiles.Length; j++)
		{
			Tile[] array = Tiles[j];
			for (int k = 0; k < array.Length; k++)
			{
				array[k].UpdateTileMask();
				array[k].UpdateShadowMask();
			}
		}
		for (int num = Settings.GridWidth - 1; num >= 0; num--)
		{
			SetVisible(num, 0);
		}
		if (GotHole())
		{
			NextLine();
		}
		CheckPassable();
	}

	private void NextLine()
	{
		int num = Local2Global(0);
		for (int num2 = Ores.Count - 1; num2 >= 0; num2--)
		{
			OreItem oreItem = Ores[num2];
			if (oreItem.Y <= num && !GatherOre(oreItem))
			{
				foreach (Item item in oreItem.Container)
				{
					ItemObject.Create(item, base.ViewObjectPosition + Vector3.one.RandomXZ(-4f, 4f));
				}
			}
		}
		int num3 = Settings.GridHeight - 1;
		int num4 = Settings.GridHeight - 2;
		for (int i = 0; i < num3; i++)
		{
			Tiles[i] = Tiles[i + 1];
		}
		Tile[] array = Tiles[num4];
		Tile[] array2 = GenerateLine(array);
		Tiles[num3] = array2;
		for (int j = Settings.GridHeight - 3; j < Settings.GridHeight; j++)
		{
			Tile[] array3 = Tiles[j];
			for (int k = 0; k < array2.Length; k++)
			{
				Tile tile = array3[k];
				tile.UpdateTileMask();
				tile.UpdateShadowMask();
			}
		}
		for (int num5 = Settings.GridWidth - 1; num5 >= 0; num5--)
		{
			if (array[num5].IsVisible)
			{
				SetVisible(num5, num4);
			}
		}
		if (this.OnLineAdded != null)
		{
			this.OnLineAdded(Tiles[num3], Depth);
		}
		MoveOres();
		if (GotHole())
		{
			NextLine();
		}
	}

	private Tile[] GenerateLine(Tile[] _previousLine = null)
	{
		Tile[] array = new Tile[Settings.GridWidth];
		for (int num = Settings.GridWidth - 1; num >= 0; num--)
		{
			array[num] = new Tile(this, (byte)num, depth, GetRandom(Settings.TileTypes));
		}
		Tile[][] array2 = ((_previousLine != null) ? new Tile[2][] { _previousLine, array } : new Tile[1][] { array });
		for (int i = 0; i < array2.Length; i++)
		{
			for (int j = 0; j < array2[i].Length; j++)
			{
				Expand(array2, j, i);
			}
		}
		FixInpassibility(_previousLine);
		FixInpassibility(array);
		for (int k = 0; k < Settings.GridWidth; k++)
		{
			Tile tile = array[k];
			if (tile.Block.OreChanceMultiplier <= 0f || !tile.IsDestructable)
			{
				currentOreChance = (1f - currentOreChance) * (1f - Settings.OreChance);
			}
			else if (!(UnityEngine.Random.value > currentOreChance * tile.Block.OreChanceMultiplier))
			{
				currentOreChance = Settings.OreChance;
				tile.Ore = GetRandom(Settings.OreTypes);
			}
		}
		depth++;
		return array;
	}

	private void FixInpassibility(Tile[] _line)
	{
		if (_line == null)
		{
			return;
		}
		bool flag = false;
		foreach (Tile tile in _line)
		{
			if (tile.IsDestructable)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_line.GetRandom().Block = Settings.TileTypes[0];
		}
	}

	public void CheckPassable()
	{
		MapSimple.Point point = new MapSimple.Point(0, -1);
		for (int num = Settings.GridWidth - 1; num >= 0; num--)
		{
			Tile tile = Tiles[0][num];
			if (tile.IsVisible && tile.IsDestructable)
			{
				MapSimple.Point _lowestReached;
				if (FindWayDown(num, 0, out _lowestReached))
				{
					return;
				}
				if (_lowestReached.Y > point.Y)
				{
					point = _lowestReached;
				}
			}
		}
		Tile tile2 = Get(point.X, point.Y);
		if (tile2 != null)
		{
			tile2.Block = Settings.TileTypes[1];
			tile2.HP = tile2.Block.HP;
			tile2.Expand = 0;
			tile2.UpdateTileMask();
			tile2.UpdateTileMaskNeighbours();
		}
	}

	private bool FindWayDown(int _x, int _y, out MapSimple.Point _lowestReached)
	{
		_lowestReached = new MapSimple.Point(_x, _y);
		List<MapSimple.Point> list = new List<MapSimple.Point>(2);
		list.Add(new MapSimple.Point(_x, _y + 1));
		List<MapSimple.Point> list2 = new List<MapSimple.Point>();
		list2.Add(_lowestReached);
		while (list.Count > 0)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				MapSimple.Point point = list[num];
				list2.Add(point);
				list.RemoveAt(num);
				if (point.Y >= Settings.GridHeight)
				{
					return true;
				}
				if (_lowestReached.Y < point.Y)
				{
					_lowestReached = point;
				}
				Tile tile = Tiles[point.Y][point.X];
				if (tile.Transparent || tile.IsDestructable)
				{
					list.Add(new MapSimple.Point(point.X, point.Y + 1));
				}
				else
				{
					if (point.X > 0)
					{
						MapSimple.Point item = new MapSimple.Point(point.X - 1, point.Y);
						Tile tile2 = Tiles[item.Y][item.X];
						if ((tile2.IsDestructable || tile2.Transparent) && !list2.Contains(item))
						{
							list.Add(item);
						}
					}
					if (point.X < Settings.GridWidth - 1)
					{
						MapSimple.Point item2 = new MapSimple.Point(point.X + 1, point.Y);
						Tile tile3 = Tiles[item2.Y][item2.X];
						if ((tile3.IsDestructable || tile3.Transparent) && !list2.Contains(item2))
						{
							list.Add(item2);
						}
					}
				}
			}
		}
		return false;
	}

	private void Expand(Tile[][] _lines, int _x, int _y)
	{
		Tile tile = _lines[_y][_x];
		if (tile.Expand > 0)
		{
			_ExpandInternal(_lines, tile, _x - 1, _y);
			_ExpandInternal(_lines, tile, _x + 1, _y);
			_ExpandInternal(_lines, tile, _x, _y + 1);
			_ExpandInternal(_lines, tile, _x, _y - 1);
		}
	}

	private void _ExpandInternal(Tile[][] _lines, Tile _source, int _x, int _y)
	{
		Tile tile = Get(_lines, _x, _y);
		if (tile != null && !(tile.Block == _source.Block) && tile.Expand <= _source.Expand)
		{
			tile.Block = _source.Block;
			tile.HP = _source.HP;
			tile.UpdateTileMask();
			if (tile.Ore != null && (tile.Block.Transparent || !tile.IsDestructable))
			{
				tile.Ore = null;
				currentOreChance = (1f - currentOreChance) * (1f - Settings.OreChance);
			}
			tile.Expand = Mathf.Max(0, _source.Expand - UnityEngine.Random.Range(_source.Block.ExpandReduction.Left, _source.Block.ExpandReduction.Right));
			if (tile.Expand > 0)
			{
				Expand(_lines, _x, _y);
			}
		}
	}

	public void SetVisible(int _x, int _y)
	{
		Tile tile = Get(Tiles, _x, _y);
		if (tile != null)
		{
			List<Tile> list = new List<Tile>();
			_SetVisibleInternal(_x, _y, list, true);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				list[num].UpdateShadowMaskkNeighbours();
			}
			if (this.OnTileVisibilityChanged != null)
			{
				this.OnTileVisibilityChanged(list);
			}
		}
	}

	private void _SetVisibleInternal(int _x, int _y, List<Tile> _tiles, bool _ignoreSelfVisibility = false)
	{
		Tile tile = Get(Tiles, _x, _y);
		if (tile != null && (!tile.IsVisible || _ignoreSelfVisibility))
		{
			_tiles.Add(tile);
			tile.IsVisible = true;
			if (tile.Transparent)
			{
				_SetVisibleInternal(_x - 1, _y, _tiles);
				_SetVisibleInternal(_x + 1, _y, _tiles);
				_SetVisibleInternal(_x, _y + 1, _tiles);
				_SetVisibleInternal(_x, _y - 1, _tiles);
			}
		}
	}

	public void Hit(int _damage, params Tile[] _tiles)
	{
		if (_tiles == null || _tiles.Length == 0)
		{
			return;
		}
		bool flag = false;
		foreach (Tile tile in _tiles)
		{
			if (tile == null || tile.Transparent || !tile.IsDestructable)
			{
				continue;
			}
			tile.HP = Math.Max(0, tile.HP - _damage);
			if (tile.Transparent)
			{
				tile.UpdateTileMaskNeighbours();
				if (tile.Ore != null)
				{
					OreItem oreItem = new OreItem(this, tile);
					tile.Ore = null;
					Ores.Add(oreItem);
					SortOres();
					if (this.OnOreMined != null)
					{
						this.OnOreMined(tile, oreItem);
					}
				}
			}
			flag = true;
		}
		if (flag)
		{
			foreach (Tile tile2 in _tiles)
			{
				SetVisible(tile2.X, tile2.YLocal);
			}
			if (this.OnTilesModified != null)
			{
				this.OnTilesModified(_tiles);
			}
			MoveOres();
			if (GotHole())
			{
				NextLine();
				CheckPassable();
			}
		}
	}

	public bool GatherOre(OreItem _ore)
	{
		if (base.Player.Items.AddItems(_ore.Container, base.ViewGameObject, StatisticTag.DROP, ProcessMethod.Reject, DisplayType.Hidden))
		{
			float num = 0f;
			foreach (Item item in _ore.Container)
			{
				num += item.Data.ExpOnUse * (float)(int)item.Count;
			}
			base.Player.Items.AddItem(ItemDatabase.instance.expId, Mathf.RoundToInt(num), null, StatisticTag.DROP, ProcessMethod.NoCheck);
			Ores.Remove(_ore);
			if (this.OnOreGathered != null)
			{
				this.OnOreGathered(_ore);
			}
			MoveOres();
			return true;
		}
		return false;
	}

	private void MoveOres()
	{
		foreach (OreItem ore in Ores)
		{
			int y = ore.Y;
			int num = y;
			for (int i = ore.YLocal + 1; i < Settings.FloorLevel; i++)
			{
				if (!Tiles.IsInRange(i) || !Tiles[i].IsInRange(ore.X))
				{
					Tile[] array = Tiles.Get(i);
					Debug.LogError("Tiles [" + ore.X + ", " + i + "] is not in range of Tiles[" + ((array == null) ? "?" : array.Length.ToString()) + ", " + Tiles.Length + "]");
					continue;
				}
				Tile tile = Tiles[i][ore.X];
				if (!tile.Transparent)
				{
					break;
				}
				int num2 = Local2Global(i);
				int num3 = Ores.Count - 1;
				while (true)
				{
					if (num3 >= 0)
					{
						OreItem oreItem = Ores[num3];
						if (oreItem != ore && oreItem.X == ore.X && oreItem.Y == num2)
						{
							break;
						}
						num3--;
						continue;
					}
					num = tile.Y;
					break;
				}
			}
			if (num != y)
			{
				ore.Y = num;
				if (this.OnOreMoved != null)
				{
					this.OnOreMoved(ore, y);
				}
			}
		}
		SortOres();
	}

	private void SortOres()
	{
		Ores.Sort((OreItem _l, OreItem _r) => Math.Sign(_r.Y - _l.Y));
	}

	public int Global2Local(int _y)
	{
		return _y - depth + Tiles.Length;
	}

	public int Local2Global(int _y)
	{
		return _y + depth - Tiles.Length;
	}

	private bool GotHole(Tile[] _line = null)
	{
		if (_line == null)
		{
			_line = Tiles[Settings.FloorLevel - 1];
		}
		for (int num = _line.Length - 1; num >= 0; num--)
		{
			Tile tile = _line[num];
			if (tile.IsVisible && tile.Transparent)
			{
				return true;
			}
		}
		return false;
	}

	public bool GotBlock(params Tile[] _tiles)
	{
		if (_tiles == null || _tiles.Length == 0)
		{
			return false;
		}
		foreach (Tile tile in _tiles)
		{
			if (tile != null && !tile.Transparent && tile.IsDestructable)
			{
				return true;
			}
		}
		return false;
	}

	public static Tile Get(Tile[][] _lines, int _x, int _y)
	{
		if (_y < 0 || _y >= _lines.Length || _lines[_y] == null || _x < 0 || _x >= _lines[_y].Length)
		{
			return null;
		}
		return _lines[_y][_x];
	}

	public Tile Get(int _x, int _y)
	{
		return Get(Tiles, _x, _y);
	}

	private static T GetRandom<T>(T[] _array) where T : EntityMineSettings.TypeBase
	{
		float num = 0f;
		foreach (T val in _array)
		{
			num += val.Weight;
		}
		float num2 = 0f;
		float num3 = UnityEngine.Random.value * num;
		for (int j = 0; j < _array.Length; j++)
		{
			num2 += _array[j].Weight;
			if (num3 <= num2)
			{
				return _array[j];
			}
		}
		return (T)null;
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["c"] = currentOreChance;
		JsonArray jsonArray = new JsonArray(Ores.Count);
		foreach (OreItem ore in Ores)
		{
			jsonArray.Add(ore.Serialize());
		}
		jsonObject["o"] = jsonArray;
		jsonArray = new JsonArray(Settings.GridWidth * Settings.GridHeight);
		for (int i = 0; i < Tiles.Length; i++)
		{
			Tile[] array = Tiles[i];
			for (int j = 0; j < array.Length; j++)
			{
				jsonArray.Add(array[j].Serialize());
			}
		}
		jsonObject["t"] = jsonArray;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		depth = Settings.GridHeight;
		currentOreChance = _data.Get("c", Settings.OreChance);
		Ores.Clear();
		JsonArray jsonArray = _data.Get<JsonArray>("o");
		if (jsonArray != null)
		{
			foreach (JsonObject item in jsonArray)
			{
				Ores.Add(new OreItem(this, item));
			}
		}
		jsonArray = _data.Get<JsonArray>("t");
		if (jsonArray != null)
		{
			for (int i = 0; i < jsonArray.Count; i++)
			{
				int num = i % Settings.GridWidth;
				int num2 = i / Settings.GridWidth;
				Tile tile = Tiles[num2][num];
				tile.Deserialize((JsonObject)jsonArray[i]);
				depth = Math.Max(tile.Y + 1, depth);
				if (tile.Transparent && tile.Ore != null)
				{
					tile.Ore = null;
				}
			}
		}
		SortOres();
		for (int j = 0; j < Tiles.Length; j++)
		{
			Tile[] array = Tiles[j];
			for (int k = 0; k < array.Length; k++)
			{
				array[k].UpdateTileMask();
				array[k].UpdateShadowMask();
			}
		}
		CheckPassable();
	}
}
