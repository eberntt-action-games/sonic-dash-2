using System;
using System.Collections;
using System.Collections.Generic;
using Candlelight;
using JetBrains.Annotations;
using UnityEngine;

[ExecuteInEditMode]
public class ClickerArea : MonoBehaviour, ISerializationCallbackReceiver
{
	[Serializable]
	private struct Savedata
	{
		public int GroupIndex;

		public Bounds Collider;

		public int DisabledArea;

		public bool GotDisabledArea;

		public bool GotCollider;

		public Savedata(int _groupIndex, Bounds? _collider, int area)
		{
			GroupIndex = _groupIndex;
			GotCollider = _collider.HasValue;
			GotDisabledArea = true;
			Collider = ((!_collider.HasValue) ? default(Bounds) : _collider.Value);
			DisabledArea = area;
		}

		public Savedata(ClickerGroup _group)
		{
			if (_group == null)
			{
				GroupIndex = -1;
				Collider = default(Bounds);
				DisabledArea = -1;
				GotCollider = false;
				GotDisabledArea = false;
				return;
			}
			GroupIndex = _group.GroupIndex;
			Bounds? collider = _group.Collider;
			if (collider.HasValue)
			{
				Collider = _group.Collider.Value;
				DisabledArea = _group.DisabledArea;
				GotCollider = true;
				GotDisabledArea = true;
			}
			else
			{
				DisabledArea = _group.DisabledArea;
				Collider = default(Bounds);
				GotCollider = false;
				GotDisabledArea = true;
			}
		}
	}

	public class ClickerGroup
	{
		[SerializeField]
		private ClickerArea owner;

		private ClickerManager.PrefabGroup cached;

		[SerializeField]
		private int groupIndex = -1;

		public Bounds? Collider;

		public int DisabledArea;

		public ClickerManager.PrefabGroup Group
		{
			get
			{
				if (cached == null)
				{
					cached = ((!(owner != null)) ? null : owner.Owner.FindGroup<ClickerManager.PrefabGroup>(groupIndex));
				}
				return cached;
			}
			set
			{
				int num = ((value == null) ? (-1) : value.Index);
				if (num != groupIndex)
				{
					groupIndex = num;
					cached = null;
				}
			}
		}

		public int GroupIndex
		{
			get
			{
				return groupIndex;
			}
		}

		public ClickerGroup(ClickerArea _owner)
		{
			owner = _owner;
			Group = null;
			Collider = null;
			DisabledArea = -1;
		}

		public ClickerGroup(ClickerArea _owner, int _index, Bounds? _cldr, int disabedArea)
		{
			owner = _owner;
			groupIndex = _index;
			Collider = _cldr;
			DisabledArea = disabedArea;
		}

		public ClickerGroup(ClickerArea _owner, ClickerManager.PrefabGroup _group, Bounds? _cldr, int disabedArea)
		{
			owner = _owner;
			Group = _group;
			Collider = _cldr;
			DisabledArea = disabedArea;
		}

		public Bounds GetCollider()
		{
			Bounds? collider = Collider;
			if (collider.HasValue)
			{
				return Collider.Value;
			}
			return AreaManager.instance.AreasUnlocked.FindAll((Area x) => x.Mode != Area.AreaMode.Frozen && x.Index != DisabledArea).GetRandom().ZoneBorder;
		}
	}

	private class ParsedInfo
	{
		public ClickerGroup Group;

		public ClickerManager.ClickerObjectInfo Info;

		public ParsedInfo(ClickerGroup _group, ClickerManager.ClickerObjectInfo _info)
		{
			Group = _group;
			Info = _info;
		}
	}

	[SerializeField]
	[CanBeNull]
	private ClickerManager owner;

	[SerializeField]
	[PropertyBackingField("Index")]
	private int index = -1;

	[Tooltip("Максимальное число сгенерированных кликеров")]
	public int MaxCount = 5;

	[SerializeField]
	[HideInInspector]
	private Savedata[] groupIndexes = new Savedata[0];

	private List<ParsedInfo> info;

	private List<ClickerObject> objects;

	private Coroutine activationRoutine;

	[SerializeField]
	public List<ClickerGroup> Groups = new List<ClickerGroup>();

	public ClickerManager Owner
	{
		get
		{
			return owner;
		}
	}

	public int Index
	{
		get
		{
			if (index == -1 && owner != null)
			{
				index = owner.GetNextId();
			}
			return index;
		}
	}

	public int Count
	{
		get
		{
			return (objects != null) ? objects.Count : 0;
		}
	}

	public void Activate(bool _onlyOne = false)
	{
		if (Groups.Count == 0)
		{
			return;
		}
		if (info == null)
		{
			objects = new List<ClickerObject>(MaxCount);
			info = new List<ParsedInfo>(Groups.Count * 4);
			foreach (ClickerGroup group in Groups)
			{
				foreach (ClickerManager.ClickerObjectInfo clicker in group.Group.Clickers)
				{
					info.Add(new ParsedInfo(group, clicker));
				}
			}
		}
		int count = objects.Count;
		if (count >= MaxCount)
		{
			return;
		}
		if (_onlyOne || MaxCount - count == 1)
		{
			Activate(info.GetRandom());
			return;
		}
		info.Shuffle();
		if (activationRoutine != null)
		{
			StopCoroutine(activationRoutine);
		}
		activationRoutine = StartCoroutine(activeRoutine());
	}

	private IEnumerator activeRoutine()
	{
		yield return new WaitForSeconds(UnityEngine.Random.Range(0.5f, 2f));
		while (true)
		{
			foreach (ParsedInfo i in info)
			{
				if (objects.Count >= MaxCount)
				{
					activationRoutine = null;
					yield break;
				}
				Activate(i);
				yield return new WaitForSeconds(UnityEngine.Random.Range(0.5f, 2f));
			}
		}
	}

	private void Activate(ParsedInfo _info)
	{
		int availableCount = _info.Group.Group.AvailableCount;
		if (availableCount <= 0)
		{
			return;
		}
		ClickerObject component = PoolManager.Pools["clickers"].Spawn((!(_info.Info.Object is ClickerObject)) ? Owner.DefaultObject.name : _info.Info.Object.name).GetComponent<ClickerObject>();
		Transform transform = component.transform;
		Bounds collider = _info.Group.GetCollider();
		transform.SetParent(base.transform);
		sbyte b = 4;
		bool flag;
		do
		{
			flag = false;
			transform.position = collider.GetRandomPoint(false);
			if (b <= 0)
			{
				break;
			}
			foreach (ClickerObject @object in objects)
			{
				if ((@object.transform.position - transform.position).sqrMagnitude > 1f)
				{
					continue;
				}
				flag = true;
				b--;
				break;
			}
		}
		while (flag);
		component.Init(_info.Group.Group, _info.Info, this, collider);
		_info.Group.Group.Usages++;
		objects.Add(component);
	}

	public void Deactivate(ClickerObject _obj)
	{
		objects.Remove(_obj);
	}

	public void Clear()
	{
		if (objects != null)
		{
			for (int num = objects.Count - 1; num >= 0; num--)
			{
				objects[num].Despawn();
			}
			objects.Clear();
		}
	}

	public void OnBeforeSerialize()
	{
		index = Index;
		groupIndexes = new Savedata[Groups.Count];
		for (int i = 0; i < Groups.Count; i++)
		{
			groupIndexes[i] = new Savedata(Groups[i]);
		}
	}

	public void OnAfterDeserialize()
	{
		if (!(owner == null))
		{
			Groups = new List<ClickerGroup>(groupIndexes.Length);
			Savedata[] array = groupIndexes;
			for (int i = 0; i < array.Length; i++)
			{
				Savedata savedata = array[i];
				Groups.Add(new ClickerGroup(this, savedata.GroupIndex, (!savedata.GotCollider) ? ((Bounds?)null) : new Bounds?(savedata.Collider), (!savedata.GotDisabledArea) ? (-1) : savedata.DisabledArea));
			}
		}
	}
}
