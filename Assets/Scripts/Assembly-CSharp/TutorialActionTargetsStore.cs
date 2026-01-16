using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionTargetsStore : TutorialAction
{
	public enum StoreAction
	{
		Replace = 0,
		Add = 1,
		Clear = 2,
		Load = 3
	}

	private class StoredData
	{
		public List<EntityBase> Entities = new List<EntityBase>();

		public List<GameObject> UI = new List<GameObject>();
	}

	public new const string Name = "Targets/StoreTargets";

	private const int StoreSize = 5;

	[Range(0f, 4f)]
	public int Slot;

	public StoreAction Action;

	public bool UseGlobalStorage;

	private static readonly Dictionary<ITutorialStageController, StoredData[]> Store = new Dictionary<ITutorialStageController, StoredData[]>();

	private static readonly StoredData[] GlobalStore = new StoredData[5];

	protected override string Autoname()
	{
		return string.Concat(base.Autoname(), ": ", Action, ", Slot ", Slot);
	}

	protected override void Begin()
	{
		base.Root.OnStopEvent -= OnOwnerStopped;
		base.Root.OnStopEvent += OnOwnerStopped;
		StoredData[] value;
		if (Action == StoreAction.Clear)
		{
			if (!UseGlobalStorage)
			{
				if (Store.TryGetValue(base.Root, out value))
				{
					value[Slot] = null;
				}
			}
			else
			{
				GlobalStore[Slot] = null;
			}
			Complete();
			return;
		}
		if (!UseGlobalStorage)
		{
			if (!Store.TryGetValue(base.Root, out value))
			{
				value = new StoredData[5];
				Store.Add(base.Root, value);
			}
		}
		else
		{
			value = GlobalStore;
		}
		StoredData storedData = value[Slot];
		if (storedData == null)
		{
			storedData = new StoredData();
			value[Slot] = storedData;
		}
		switch (Action)
		{
		case StoreAction.Replace:
			storedData.Entities.Clear();
			storedData.UI.Clear();
			storedData.Entities.AddRange(Owner.Targets);
			storedData.UI.AddRange(Owner.UITargets);
			break;
		case StoreAction.Add:
			storedData.Entities.AddRange(Owner.Targets);
			storedData.UI.AddRange(Owner.UITargets);
			break;
		case StoreAction.Load:
			Owner.Targets.Clear();
			Owner.UITargets.Clear();
			Owner.Targets.AddRange(storedData.Entities);
			Owner.UITargets.AddRange(storedData.UI);
			GameCamera.UpdateRestrictions();
			break;
		}
		Complete();
	}

	private void OnOwnerStopped(ITutorialStageController _tutorialStageController)
	{
		if (!object.ReferenceEquals(_tutorialStageController, null))
		{
			Store.Remove(_tutorialStageController);
		}
	}
}
