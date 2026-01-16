using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Items;
using Foranj.SDK.Tutorial;
using JetBrains.Annotations;
using UnityEngine;

[ExecuteInEditMode]
public class QuestActions : TutorialBase, ISerializable<JsonObject>
{
	public enum QuestWindowStatus : byte
	{
		Normal = 0,
		ForcedVisible = 1,
		ForcedHidden = 2
	}

	public enum AutoCollectMode
	{
		Manual = 0,
		AutoOpen = 1,
		AutoComplete = 2
	}

	public class Objective
	{
		public QuestLogic Owner;

		[NotNull]
		public string Text;

		public int Progress;

		public int MaxProgress;

		private Sprite icon;

		[CanBeNull]
		public string Hint;

		[CanBeNull]
		public Sprite Icon
		{
			get
			{
				if (icon != null)
				{
					return icon;
				}
				QuestActions questActions = Owner.Root as QuestActions;
				if (questActions != null && questActions.OwnerQuest != null)
				{
					icon = questActions.OwnerQuest.icon;
				}
				return icon;
			}
			set
			{
				icon = value;
			}
		}

		public bool IsComplete
		{
			get
			{
				return Progress >= MaxProgress || Owner.IsSkipped;
			}
		}

		public bool IsSkipped
		{
			get
			{
				return Owner.IsSkipped;
			}
		}

		public Objective(QuestLogic _owner, string _text, int _progress, int _maxProgress)
		{
			Owner = _owner;
			Text = _text;
			Progress = _progress;
			MaxProgress = _maxProgress;
		}

		public Objective(QuestLogic _owner, string _text, Sprite _icon, int _progress, int _maxProgress)
		{
			Owner = _owner;
			Text = _text;
			Icon = _icon;
			Progress = _progress;
			MaxProgress = _maxProgress;
		}

		public Objective(QuestLogic _owner, string _text, bool _isDone)
		{
			Owner = _owner;
			Text = _text;
			Progress = (_isDone ? 1 : 0);
			MaxProgress = 1;
		}

		public Objective(QuestLogic _owner, string _text, Sprite _icon, bool _isDone)
			: this(_owner, _text, _isDone)
		{
			Icon = _icon;
		}

		public Objective(QuestLogic _owner, string _text, string _hint, int _progress, int _maxProgress)
			: this(_owner, _text, _progress, _maxProgress)
		{
			Hint = _hint;
		}

		public Objective(QuestLogic _owner, string _text, string _hint, Sprite _icon, int _progress, int _maxProgress)
			: this(_owner, _text, _icon, _progress, _maxProgress)
		{
			Hint = _hint;
		}

		public Objective(QuestLogic _owner, string _text, string _hint, bool _isDone)
			: this(_owner, _text, _isDone)
		{
			Hint = _hint;
		}

		public Objective(QuestLogic _owner, string _text, string _hint, Sprite _icon, bool _isDone)
			: this(_owner, _text, _hint, _isDone)
		{
			Icon = _icon;
		}

		public void Skip()
		{
			Owner.Skip();
		}

		public void Show()
		{
			Owner.Show();
		}

		public int ScalePrice(int _price)
		{
			return Math.Max(1, Mathf.CeilToInt((float)_price * Mathf.Clamp01(((float)MaxProgress - (float)Progress) / (float)MaxProgress)));
		}
	}

	[NonSerialized]
	public int LevelFixed;

	public QuestData OwnerQuest;

	[SerializeField]
	private QuestLogic[] logic;

	[SerializeField]
	private bool easyModeAllowed;

	public QuestWindowStatus WindowStatus;

	[CanBeNull]
	[HideInInspector]
	public QuestActionsOrder Orders;

	[SerializeField]
	private bool easyMode;

	[SerializeField]
	private AutoCollectMode autoCollect;

	public bool EasyModeAllowed
	{
		get
		{
			return easyModeAllowed;
		}
		set
		{
			easyModeAllowed = value;
			if (!easyModeAllowed)
			{
				EasyMode = false;
			}
		}
	}

	public QuestLogic[] AllObjectives
	{
		get
		{
			return logic;
		}
	}

	public bool IsConditionalStage
	{
		get
		{
			return logic != null && logic.Length > 0;
		}
	}

	public bool EasyMode
	{
		get
		{
			return easyMode;
		}
		set
		{
			easyMode = value;
		}
	}

	public AutoCollectMode AutoCollect
	{
		get
		{
			return autoCollect;
		}
		set
		{
			if (autoCollect != value)
			{
				autoCollect = value;
				AutoCollectRefresh();
			}
		}
	}

	public static event Action<string, int> OnGlobalQuestActionBegin;

	public static event Action<string, int> OnGlobalQuestActionEnd;

	public static bool IsCutsceneActive()
	{
		if (TutorialBase.Active.Count == 0)
		{
			return false;
		}
		using (List<TutorialBase>.Enumerator enumerator = TutorialBase.Active.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				TutorialBase current = enumerator.Current;
				QuestActions questActions = current as QuestActions;
				if (questActions == null)
				{
					return !current.IsWeak;
				}
				return !questActions.IsConditionalStage;
			}
		}
		return false;
	}

	public bool IsVisible()
	{
		switch (WindowStatus)
		{
		case QuestWindowStatus.ForcedHidden:
			return false;
		case QuestWindowStatus.ForcedVisible:
			return true;
		default:
			return IsConditionalStage && (Orders == null || !Orders.IsComplete);
		}
	}

	public List<Item> GetReward()
	{
		List<Item> list = new List<Item>(OwnerQuest.Reward.Length + 4);
		PlayerItems.AddItemsToListWithoutDuplicates(OwnerQuest.Reward, list);
		foreach (Item item in list)
		{
			if (item.id == ItemDatabase.instance.expId && (int)item.Count <= 0)
			{
				item.Count = Player.Current.ExpNeedToLevel();
			}
		}
		QuestLogic[] array = logic;
		foreach (QuestLogic questLogic in array)
		{
			Item[] bonusReward = questLogic.GetBonusReward();
			if (bonusReward != null)
			{
				PlayerItems.AddItemsToListWithoutDuplicates(bonusReward, list);
			}
		}
		return list;
	}

	private void AutoCollectRefresh()
	{
		if (!EasyMode)
		{
			return;
		}
		QuestActionPutReward questActionPutReward = (QuestActionPutReward)Stages.Find((TutorialStage t) => t is QuestActionPutReward);
		if (logic.Length == 0)
		{
			if (questActionPutReward != null)
			{
				Stages.Remove(questActionPutReward);
				UnityEngine.Object.DestroyImmediate(questActionPutReward, true);
			}
		}
		else if (!(questActionPutReward == null))
		{
			if (Stages.IndexOf(questActionPutReward) != Stages.Count - 1)
			{
				Stages.Remove(questActionPutReward);
				Stages.Add(questActionPutReward);
			}
			questActionPutReward.CollectMode = autoCollect;
		}
	}

	public bool IsComplete()
	{
		List<Objective> objectives = GetObjectives();
		foreach (Objective item in objectives)
		{
			if (!item.IsComplete)
			{
				return false;
			}
		}
		return true;
	}

	protected override void OnBegin()
	{
		QuestActions.OnGlobalQuestActionBegin.Execute(OwnerQuest.name, (!(Orders != null)) ? (-1) : Orders.Acts.IndexOf(this));
		base.OnBegin();
	}

	protected override void OnStop()
	{
		FloatingGUI.ClearVisible(this);
		if (!IsConditionalStage)
		{
			GameCamera.instance.Zoom(GameCamera.ZoomLevel.Normal);
		}
		QuestActions.OnGlobalQuestActionEnd.Execute(OwnerQuest.name, (!(Orders != null)) ? (-1) : Orders.Acts.IndexOf(this));
		base.OnStop();
	}

	public override string ToString()
	{
		return OwnerQuest.name + " STG[" + ((!(Orders != null)) ? "?" : Orders.Acts.IndexOf(this).ToString()) + "]";
	}

	private int GetSaveHash()
	{
		return Stages.Count + logic.Length * 100;
	}

	public List<Objective> GetObjectives()
	{
		List<Objective> list = new List<Objective>(logic.Length);
		QuestLogic[] array = logic;
		foreach (QuestLogic questLogic in array)
		{
			Objective objectivesInfo = questLogic.GetObjectivesInfo();
			if (objectivesInfo != null)
			{
				list.Add(objectivesInfo);
			}
		}
		return list;
	}

	public QuestLogic[] GetTasks()
	{
		return logic;
	}

	public void Show()
	{
		QuestLogic questLogic = base.Stage as QuestLogic;
		if (questLogic != null)
		{
			questLogic.Show();
			return;
		}
		QuestLogic[] array = logic;
		foreach (QuestLogic questLogic2 in array)
		{
			if (questLogic2.IsPlaying)
			{
				questLogic2.Show();
				return;
			}
		}
		Debug.LogWarning("No targets or logic. Can't say what to show");
	}

	public void ShowObject(Transform _trans)
	{
		GameCamera.instance.ShowObject(_trans, this);
	}

	public JsonObject Serialize()
	{
		if (logic.Length == 0)
		{
			return null;
		}
		JsonArray jsonArray = new JsonArray(logic.Length);
		QuestLogic[] array = logic;
		foreach (QuestLogic questLogic in array)
		{
			jsonArray.Add(questLogic.Serialize());
		}
		if (jsonArray.Count == 0)
		{
			return null;
		}
		JsonObject jsonObject = new JsonObject();
		jsonObject["d"] = jsonArray;
		jsonObject["h"] = GetSaveHash();
		jsonObject["l"] = LevelFixed;
		return jsonObject;
	}

	public void Deserialize(JsonObject _data)
	{
		LevelFixed = _data.Get("l", Player.Current.level);
		JsonArray jsonArray = _data.Get<JsonArray>("d");
		if (jsonArray == null)
		{
			return;
		}
		if (_data.Get("h", 0) != GetSaveHash())
		{
			Debug.LogWarning("Quest was modified. Old savedata does not work");
			return;
		}
		for (int i = 0; i < logic.Length; i++)
		{
			QuestLogic questLogic = logic[i];
			JsonObject data = jsonArray[i] as JsonObject;
			questLogic.Deserialize(data);
		}
	}
}
