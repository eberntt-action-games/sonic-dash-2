using System;
using System.Collections.Generic;
using Foranj.SDK;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickerObject : ClickerObjectBase, IClickable, IEventSystemHandler
{
	public static readonly List<ClickerObject> Existing = new List<ClickerObject>(20);

	public bool ClickableForOtherPlayer;

	public ClickerManager.PrefabGroup Group { get; private set; }

	public ClickerManager.ClickerObjectInfo Info { get; private set; }

	public ClickerArea Area { get; private set; }

	public Bounds SpawnArea { get; private set; }

	public static event Action<ClickerObject> OnSpawn;

	public static event Action<ClickerObject> OnCollect;

	public event Action OnCollectThis;

	public void Init(ClickerManager.PrefabGroup _group, ClickerManager.ClickerObjectInfo _info, ClickerArea _area, Bounds _spawnBox)
	{
		Group = _group;
		Info = _info;
		Area = _area;
		SpawnArea = _spawnBox;
		OnInit();
		ClickerObject.OnSpawn.Execute(this);
	}

	public bool Collect()
	{
		if (!ClickableForOtherPlayer && !Player.Active.IsCurrent())
		{
			return false;
		}
		if (Group != null && !ClickerManager.Instance.DoClick(this))
		{
			return false;
		}
		OnCollected();
		this.OnCollectThis.Execute();
		ClickerObject.OnCollect.Execute(this);
		return true;
	}

	public void OnTap()
	{
		if (base.IsClickable)
		{
			Collect();
		}
	}

	protected virtual void OnEnable()
	{
		Existing.Add(this);
	}

	protected virtual void OnDisable()
	{
		Existing.Remove(this);
	}
}
