using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class UIMine : WindowBase
{
	private class AnimationQueueElement
	{
		public int Priority;

		public Func<IEnumerator> Function;

		public Action Action;

		public object Reference;

		public AnimationQueueElement(Func<IEnumerator> _function, int _priority, object _reference = null)
		{
			Function = _function;
			Priority = _priority;
			Reference = _reference;
		}

		public AnimationQueueElement(Action _action, int _priority, object _reference = null)
		{
			Action = _action;
			Priority = _priority;
			Reference = _reference;
		}
	}

	[Tooltip("Объект, хранящий все тайлы")]
	public RectTransform Layout;

	[Tooltip("Объект, хранящий все руды")]
	public RectTransform OresLayout;

	[Tooltip("Скролл для смещения обзора шахты")]
	public RectTransform Scroller;

	[Tooltip("Префаб тайла шахты")]
	public UIMineTile TilePrefab;

	[Tooltip("Счётчик текущей глубины")]
	public Text DepthCounter;

	[Tooltip("Эффект пыли при углублении шахты")]
	public ParticleSystem DustParticles;

	[Tooltip("Список инструментов")]
	public GUIList Tools;

	[Tooltip("Индикатор. в который летят все полученные предметы")]
	public ResourceIndicator Box;

	[Tooltip("Части тайлов тени. Центр, Стороны, Угол, Внутренний угол")]
	public Sprite[] ShadowParts = new Sprite[4];

	private bool TargetChanged = true;

	private float tileWidth;

	private float tileHeight;

	private float offsetX;

	private float offsetY;

	private Vector3 tileHeightOffset;

	private int local2global;

	private int GridWidth;

	private int GridHeight;

	private List<UIMineTile> activeTiles = new List<UIMineTile>();

	private UIMineTile[,] Tiles;

	private List<UIMineItem> Ores = new List<UIMineItem>();

	private Vector2 scrollerDefaultPosition;

	private Stack<UIMineTile> TilePool = new Stack<UIMineTile>();

	private UIMineTile[] currentHighlight;

	private List<AnimationQueueElement> animationQueue = new List<AnimationQueueElement>();

	private Coroutine animationRoutine;

	private AudioObject descendSound;

	public EntityMine Target { get; private set; }

	public bool IsInteractable
	{
		get
		{
			return animationRoutine == null;
		}
	}

	public override bool Open(EntityBase _entity)
	{
		EntityMine entityMine = _entity as EntityMine;
		if (Target != entityMine)
		{
			Target = entityMine;
			TargetChanged = true;
		}
		if (Target != null && Open())
		{
			return true;
		}
		Target = null;
		return false;
	}

	protected override bool TryOpen()
	{
		return Target != null;
	}

	public override void OnOpen()
	{
		Target.OnLineAdded += OnLineAdded;
		Target.OnTilesModified += OnTilesModified;
		Target.OnTileVisibilityChanged += OnVisibilityChanged;
		Target.OnOreMined += OreMined;
		Target.OnOreMoved += OreMoved;
		Target.OnOreGathered += OreGathered;
		Target.OnToolUsed += OnToolUsed;
		Init();
	}

	public override void OnClose()
	{
		if (Target != null)
		{
			Target.OnLineAdded -= OnLineAdded;
			Target.OnTilesModified -= OnTilesModified;
			Target.OnTileVisibilityChanged -= OnVisibilityChanged;
			Target.OnOreMined -= OreMined;
			Target.OnOreMoved -= OreMoved;
			Target.OnOreGathered -= OreGathered;
			Target.OnToolUsed -= OnToolUsed;
		}
		if (animationRoutine != null)
		{
			this.StopCoroutine(ref animationRoutine);
			TargetChanged = true;
			animationQueue.Clear();
			StopDescending();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		Rect rect = ((RectTransform)TilePrefab.transform).rect;
		tileWidth = rect.width;
		tileHeight = rect.height;
		TilePrefab.gameObject.SetActive(false);
		scrollerDefaultPosition = Scroller.anchoredPosition;
		tileHeightOffset = new Vector3(0f, tileHeight, 0f);
	}

	private void Init()
	{
		if (TargetChanged)
		{
			GridWidth = Target.Settings.GridWidth;
			GridHeight = Target.Settings.FloorLevel;
			offsetX = (Layout.rect.width - (float)GridWidth * tileWidth) * 0.5f + tileWidth * 0.5f;
			offsetY = (0f - tileHeight) * 0.5f;
			Tiles = new UIMineTile[GridWidth, GridHeight];
		}
		Tools.Clear();
		EntityMineSettings.Tool[] tools = Target.Settings.Tools;
		foreach (EntityMineSettings.Tool tool in tools)
		{
			Tools.GetItem<UIMineTool>().Init(tool);
		}
		if (TargetChanged)
		{
			ResetTiles();
		}
	}

	private UIMineTile TilePop()
	{
		UIMineTile uIMineTile;
		if (TilePool.Count > 0)
		{
			uIMineTile = null;
			while (uIMineTile == null && TilePool.Count > 0)
			{
				uIMineTile = TilePool.Pop();
			}
			if (uIMineTile != null)
			{
				uIMineTile.gameObject.SetActive(true);
				activeTiles.Add(uIMineTile);
				return uIMineTile;
			}
		}
		uIMineTile = UnityEngine.Object.Instantiate(TilePrefab.gameObject).GetComponent<UIMineTile>();
		uIMineTile.transform.SetParent(Layout.transform, false);
		uIMineTile.gameObject.SetActive(true);
		activeTiles.Add(uIMineTile);
		return uIMineTile;
	}

	private void TilePush(UIMineTile _tile)
	{
		_tile.Deinit();
		_tile.gameObject.SetActive(false);
		_tile.transform.SetSiblingIndex(_tile.transform.parent.childCount - 1);
		TilePool.Push(_tile);
		activeTiles.Remove(_tile);
	}

	public void SetHighlight(EntityMine.Tile[] _tiles, UIMineTile.HighlightType _highlight)
	{
		HideHighlight();
		if (_tiles == null || _tiles.Length == 0)
		{
			return;
		}
		currentHighlight = new UIMineTile[_tiles.Length];
		int num = Target.Global2Local(0);
		for (int num2 = _tiles.Length - 1; num2 >= 0; num2--)
		{
			EntityMine.Tile tile = _tiles[num2];
			UIMineTile uIMineTile = Tiles.Get(tile.X, tile.Y + num);
			if (uIMineTile != null)
			{
				uIMineTile.ShowHighlight(_highlight);
			}
			currentHighlight[num2] = uIMineTile;
		}
	}

	public void HideHighlight()
	{
		if (currentHighlight == null)
		{
			return;
		}
		for (int num = currentHighlight.Length - 1; num >= 0; num--)
		{
			UIMineTile uIMineTile = currentHighlight[num];
			if (uIMineTile != null)
			{
				uIMineTile.HideHightlight();
			}
		}
		currentHighlight = null;
	}

	private void AddAnimation(Func<IEnumerator> _routineCaller, int _priority = 100, object _reference = null, bool _overrideReference = true)
	{
		_AddAnimation(new AnimationQueueElement(_routineCaller, _priority, _reference), _overrideReference);
	}

	private void AddAnimation(Action _actionCaller, int _priority = 100, object _reference = null, bool _overrideReference = true)
	{
		_AddAnimation(new AnimationQueueElement(_actionCaller, _priority, _reference), _overrideReference);
	}

	private void _AddAnimation(AnimationQueueElement _animation, bool _overrideReference)
	{
		for (int num = animationQueue.Count - 1; num >= 0; num--)
		{
			AnimationQueueElement animationQueueElement = animationQueue[num];
			if (_animation.Reference != null && animationQueueElement.Reference == _animation.Reference)
			{
				if (!_overrideReference)
				{
					return;
				}
				animationQueue.RemoveAt(num);
			}
		}
		bool flag = false;
		for (int num2 = animationQueue.Count - 1; num2 >= 0; num2--)
		{
			AnimationQueueElement animationQueueElement2 = animationQueue[num2];
			if (!flag && _animation.Priority >= animationQueueElement2.Priority)
			{
				animationQueue.Insert(num2 + 1, _animation);
				flag = true;
			}
		}
		if (!flag)
		{
			animationQueue.Insert(0, _animation);
		}
		if (animationRoutine == null)
		{
			animationRoutine = StartCoroutine(PlayAnimationRoutine());
		}
	}

	private IEnumerator PlayAnimationRoutine()
	{
		yield return null;
		yield return null;
		while (animationQueue.Count > 0)
		{
			AnimationQueueElement routineCaller = animationQueue[0];
			animationQueue.RemoveAt(0);
			if (routineCaller.Function != null)
			{
				IEnumerator currentElement = routineCaller.Function();
				do
				{
					yield return currentElement.Current;
				}
				while (currentElement.MoveNext());
			}
			else
			{
				routineCaller.Action.Execute();
			}
		}
		animationRoutine = null;
	}

	private void OnLineAdded(IList<EntityMine.Tile> _tiles, int _depth)
	{
		int newOffset = Target.Local2Global(0);
		EntityMine.Tile[] floorLine = Target.Tiles[GridHeight - 1];
		AddAnimation((Action)StartDescending, 100, (object)"StartDescending", false);
		AddAnimation(() => OnLineAddedRoutine(floorLine, _depth, newOffset));
		AddAnimation((Action)StopDescending, 101, (object)"StopDescending", false);
	}

	private void StartDescending()
	{
		DustParticles.Play();
		if (descendSound != null)
		{
			descendSound.Stop();
		}
		descendSound = AudioController.Play("MineDescend");
		if (descendSound != null)
		{
			descendSound.FadeIn(0.15f);
		}
	}

	private void StopDescending()
	{
		DustParticles.Stop();
		if (descendSound != null)
		{
			descendSound.Stop(0.4f);
			descendSound = null;
		}
	}

	private IEnumerator OnLineAddedRoutine(EntityMine.Tile[] _newLine, int _depth, int _newOffset)
	{
		Vector3 posStart = Scroller.anchoredPosition + Vector2.down * tileHeight;
		local2global = _newOffset;
		UIMineTile[] previousLine = NextLine(_newLine);
		Scroller.anchoredPosition = posStart;
		float time = 0f;
		while (time < 1f)
		{
			Scroller.anchoredPosition = Vector2.Lerp(posStart, scrollerDefaultPosition, time) + Vector2.one.RandomXY(-1f);
			time += Time.deltaTime * 2f;
			yield return null;
		}
		Scroller.anchoredPosition = scrollerDefaultPosition;
		DepthCounter.text = _depth.ToString();
		UIMineTile[] array = previousLine;
		foreach (UIMineTile tile in array)
		{
			TilePush(tile);
		}
	}

	private void OnToolUsed(EntityMineSettings.ToolLogic _logic, EntityMine.Tile _tile, EntityMine.Tile[] _tiles)
	{
		AddAnimation(() => UIMineToolAnimation.PlayAnimation(this, _tile, _logic.Settings, _tiles));
	}

	private void OnTilesModified(IList<EntityMine.Tile> _tiles)
	{
		AddAnimation(delegate
		{
			RefreshTiles(_tiles);
		});
	}

	private void OnVisibilityChanged(IList<EntityMine.Tile> _tiles)
	{
		AddAnimation(delegate
		{
			List<UIMineTile> list = new List<UIMineTile>();
			foreach (EntityMine.Tile _tile in _tiles)
			{
				int num = _tile.Y - local2global;
				for (int i = num - 1; i <= num + 1; i++)
				{
					for (int j = _tile.X - 1; j <= _tile.X + 1; j++)
					{
						UIMineTile tile = GetTile(j, i);
						if (tile != null)
						{
							list.AddOnce(tile);
						}
					}
				}
			}
			foreach (UIMineTile item in list)
			{
				item.RefreshShadowMask();
				item.RefreshOre();
			}
		});
	}

	private UIMineItem OreCreate(EntityMine.OreItem _ore)
	{
		return OreCreate(_ore, _ore.X, _ore.Y);
	}

	private UIMineItem OreCreate(EntityMine.OreItem _ore, int _x, int _y)
	{
		UIMineItem component = UnityEngine.Object.Instantiate(_ore.Ore.Prefab.gameObject).GetComponent<UIMineItem>();
		RectTransform rectTransform = (RectTransform)component.transform;
		rectTransform.SetParent(OresLayout, false);
		rectTransform.anchoredPosition = GetGridPosition(_x, _y - local2global);
		component.Init(_ore);
		Ores.Add(component);
		AudioController.Play("PickOre");
		return component;
	}

	private void OreDestroy(UIMineItem _item, bool _destroyPrefab = true)
	{
		if (!(_item == null))
		{
			Ores.Remove(_item);
			if (_destroyPrefab)
			{
				UnityEngine.Object.Destroy(_item.gameObject);
			}
		}
	}

	public UIMineItem OreFind(EntityMine.OreItem _oreItem)
	{
		for (int num = Ores.Count - 1; num >= 0; num--)
		{
			UIMineItem uIMineItem = Ores[num];
			if (uIMineItem.Target == _oreItem)
			{
				return uIMineItem;
			}
		}
		return null;
	}

	public EntityMine.OreItem OreFind(int _x, int _y)
	{
		for (int num = Target.Ores.Count - 1; num >= 0; num--)
		{
			EntityMine.OreItem oreItem = Target.Ores[num];
			if (oreItem.X == _x && oreItem.Y == _y)
			{
				return oreItem;
			}
		}
		return null;
	}

	private void OreMined(EntityMine.Tile _tile, EntityMine.OreItem _oreItem)
	{
		int x = _oreItem.X;
		int y = _oreItem.Y;
		AddAnimation(delegate
		{
			OreCreate(_oreItem, x, y);
		});
	}

	private void OreGathered(EntityMine.OreItem _oreItem)
	{
		AddAnimation(() => GatherAnim(_oreItem));
	}

	private IEnumerator GatherAnim(EntityMine.OreItem _oreItem)
	{
		UIMineItem ore = OreFind(_oreItem);
		if (!(ore == null))
		{
			Ores.Remove(ore);
			ore.PlayGather(Box);
			yield return new WaitForSeconds(0.1f);
		}
	}

	private void OreMoved(EntityMine.OreItem _oreItem, int _yFrom)
	{
		AddAnimation(() => OreMovedRoutine(_oreItem, _yFrom), 102, _oreItem, false);
	}

	private IEnumerator OreMovedRoutine(EntityMine.OreItem _oreItem, int _yFrom)
	{
		UIMineItem ore = OreFind(_oreItem);
		if (!(ore == null))
		{
			yield return ore.Move(GetGridPosition(_oreItem.X, _yFrom - local2global), GetGridPosition(_oreItem.X, _oreItem.Y - local2global), (float)Mathf.Abs(_oreItem.Y - _yFrom) * 0.3f + 0.3f);
		}
	}

	private void ResetTiles()
	{
		local2global = Target.Local2Global(0);
		Scroller.anchoredPosition = scrollerDefaultPosition;
		for (int num = activeTiles.Count - 1; num >= 0; num--)
		{
			TilePush(activeTiles[num]);
		}
		activeTiles.Clear();
		for (int num2 = Ores.Count - 1; num2 >= 0; num2--)
		{
			OreDestroy(Ores[num2]);
		}
		for (int i = 0; i < GridHeight; i++)
		{
			for (int j = 0; j < GridWidth; j++)
			{
				EntityMine.Tile tile = Target.Tiles[i][j];
				AddTile(tile, j, i);
			}
		}
		foreach (EntityMine.OreItem ore in Target.Ores)
		{
			OreCreate(ore);
		}
		SortTiles();
		DepthCounter.text = Target.Depth.ToString();
	}

	private UIMineTile[] NextLine(EntityMine.Tile[] _newLine)
	{
		UIMineTile[] array = new UIMineTile[GridWidth];
		for (int num = array.Length - 1; num >= 0; num--)
		{
			array[num] = Tiles[num, 0];
		}
		int i;
		for (i = 1; i < GridHeight; i++)
		{
			for (int num = 0; num < GridWidth; num++)
			{
				Tiles[num, i - 1] = Tiles[num, i];
			}
		}
		foreach (Transform item in Layout)
		{
			item.localPosition += tileHeightOffset;
		}
		foreach (Transform item2 in OresLayout)
		{
			item2.localPosition += tileHeightOffset;
		}
		i = GridHeight - 1;
		for (int num = 0; num < _newLine.Length; num++)
		{
			AddTile(_newLine[num], num, i);
			for (int j = i - 3; j < i; j++)
			{
				Tiles[num, j].RefreshBlock();
			}
		}
		SortTiles();
		return array;
	}

	private void AddTile(EntityMine.Tile _tile, int _x, int _y)
	{
		UIMineTile uIMineTile = TilePop();
		Tiles[_x, _y] = uIMineTile;
		uIMineTile.Init(_tile);
		((RectTransform)uIMineTile.transform).anchoredPosition = GetGridPosition(_x, _y);
	}

	public void RefreshTiles(IList<EntityMine.Tile> _tiles)
	{
		List<UIMineTile> list = new List<UIMineTile>();
		int num = Target.Global2Local(0);
		foreach (EntityMine.Tile _tile in _tiles)
		{
			int num2 = _tile.Y + num;
			UIMineTile tile = GetTile(_tile.X, num2);
			if (tile != null)
			{
				list.Add(tile);
			}
			IntPair[] dir = EntityMine.Tile.Dir4;
			foreach (IntPair intPair in dir)
			{
				tile = GetTile(_tile.X + intPair.Left, num2 + intPair.Right);
				if (tile != null)
				{
					list.AddOnce(tile);
				}
			}
		}
		foreach (UIMineTile item in list)
		{
			item.RefreshBlock();
		}
	}

	public Vector2 GetGridPosition(int _x, int _y, bool _isLocal = true)
	{
		if (!_isLocal)
		{
			_y -= local2global;
		}
		return new Vector2(offsetX + tileWidth * (float)_x, offsetY - tileHeight * (float)_y);
	}

	private UIMineTile GetTile(int _x, int _y)
	{
		if (_x < 0 || _x >= GridWidth || _y < 0 || _y >= GridHeight)
		{
			return null;
		}
		return Tiles[_x, _y];
	}

	private void SortTiles()
	{
		activeTiles.Sort((UIMineTile _l, UIMineTile _r) => Math.Sign(GetTileDepth(_l) - GetTileDepth(_r)));
		for (int num = 0; num < activeTiles.Count; num++)
		{
			activeTiles[num].transform.SetSiblingIndex(num);
		}
	}

	private int GetTileDepth(UIMineTile _tile)
	{
		return _tile.Target.X + (_tile.Target.Y + local2global) * GridWidth + _tile.Target.Block.id * 1000;
	}
}
