using System;
using System.Collections.Generic;
using Foranj.SDK;
using UnityEngine;

public class QuestActionsOrder : MonoBehaviour, ISerializable<JsonObject>
{
	public QuestData OwnerQuest;

	public List<QuestActions> Acts = new List<QuestActions>();

	private int stage;

	private QuestActions active;

	[NonSerialized]
	public bool IsComplete;

	public QuestActions Active
	{
		get
		{
			return active;
		}
	}

	public bool IsLoaded { get; private set; }

	public event Action<QuestActions> OnStartEvent;

	public event Action OnStopEvent;

	public static event Action<string, int, string> onGlobalActionBegin;

	public static event Action<string, int, string> onGlobalActionEnd;

	public void Begin()
	{
		if (!(active != null))
		{
			active = Acts.Get(stage);
			if (active == null)
			{
				Stop();
				return;
			}
			QuestActionsOrder.onGlobalActionBegin.Execute(base.name, stage, active.name);
			active.OnStopEvent += OnStop;
			active.Orders = this;
			active.Begin();
			this.OnStartEvent.Execute(active);
		}
	}

	private void OnStop(ITutorialStageController _tutorialStageController)
	{
		_tutorialStageController.OnStopEvent -= OnStop;
		if (active != null)
		{
			QuestActionsOrder.onGlobalActionEnd.Execute(base.name, stage, active.name);
		}
		active = null;
		stage++;
		Begin();
	}

	public void Stop()
	{
		IsLoaded = false;
		stage = 0;
		if (active != null)
		{
			active.OnStopEvent -= OnStop;
			active.Stop();
			QuestActionsOrder.onGlobalActionEnd.Execute(base.name, stage, active.name);
		}
		else
		{
			QuestActionsOrder.onGlobalActionEnd.Execute(base.name, 0, string.Empty);
		}
		active = null;
		this.OnStopEvent.Execute();
	}

	public void Destroy()
	{
		this.OnStopEvent = null;
		Stop();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public JsonObject Serialize()
	{
		if (object.ReferenceEquals(active, null))
		{
			return null;
		}
		JsonObject jsonObject = new JsonObject();
		jsonObject["s"] = stage;
		if (IsComplete)
		{
			jsonObject["cmp"] = true;
		}
		JsonArray jsonArray = new JsonArray(Acts.Count);
		foreach (QuestActions act in Acts)
		{
			jsonArray.Add(act.Serialize());
		}
		jsonObject["da"] = jsonArray;
		return jsonObject;
	}

	public void Deserialize(JsonObject _data)
	{
		IsLoaded = _data != null;
		stage = _data.Get("s", 0);
		IsComplete = _data.Get("cmp", false);
		JsonObject jsonObject = _data.Get<JsonObject>("d");
		if (jsonObject != null)
		{
			QuestActions questActions = Acts.Get(stage);
			if (questActions != null)
			{
				questActions.Deserialize(jsonObject);
			}
		}
		JsonArray jsonArray = _data.Get<JsonArray>("da");
		if (jsonArray == null)
		{
			return;
		}
		for (int i = 0; i < jsonArray.Count; i++)
		{
			QuestActions questActions2 = Acts.Get(i);
			if (!(questActions2 == null))
			{
				questActions2.Deserialize((JsonObject)jsonArray[i]);
			}
		}
	}
}
