using System.Collections.Generic;
using Foranj.SDK.Items;
using UnityEngine;

public class QuestLogicUseClicker : QuestLogic
{
	public new const string Name = "Quests/UseClicker";

	public new const string Description = "Использовать кликеры указанных типов нужное число раз";

	public List<int> ClickerTypes = new List<int>();

	public int Count = 10;

	public Sprite Icon;

	public StringLocale ClickerName = "Clickers";

	public StringLocale ClickerHint = string.Empty;

	private int progress;

	protected override void OnQuestBegin()
	{
		base.OnQuestBegin();
		ClickerManager.OnClicked += OnClick;
	}

	protected override void OnStart()
	{
		if (progress >= Count)
		{
			Complete();
		}
	}

	protected override void OnEnd()
	{
		ClickerManager.OnClicked -= OnClick;
	}

	private bool OnClick(ClickerManager.ClickerGroup _clickerGroup, object _element, GameObject _gameObject)
	{
		if (ClickerTypes.IndexOf(_clickerGroup.index) < 0)
		{
			return true;
		}
		if (++progress >= Count)
		{
			Complete();
		}
		onProgressUpdate.Execute();
		return true;
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = base.Serialize();
		jsonObject["p"] = progress;
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		base.Deserialize(_data);
		progress = _data.Get("p", 0);
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		string text = ((!string.IsNullOrEmpty(ClickerHint.Tag)) ? ClickerHint : null);
		if (text == null)
		{
			Item[] allDropItems = ToolsDropper.GetAllDropItems(ClickerTypes.Get(0, -1));
			if (allDropItems != null && allDropItems.Length > 0)
			{
				text = GetItemHint(allDropItems[0].Data);
			}
		}
		return new QuestActions.Objective(this, Language.Get("QuestUseClicker") + ": " + ClickerName.Tag.CapitalLocalize(), text, Icon, progress, Count);
	}

	public override void Show()
	{
		if (ClickerManager.Instance == null)
		{
			return;
		}
		List<GameObject> groupEntities = ClickerManager.Instance.GetGroupEntities(ClickerTypes);
		if (groupEntities.Count == 0)
		{
			groupEntities = ClickerManager.Instance.GetGroupEntities(ClickerTypes, false);
		}
		if (groupEntities.Count > 0)
		{
			ShowObject(groupEntities);
			return;
		}
		ClickerManager.PrefabGroup clickerGroup = ClickerManager.Instance.temps.Find((ClickerManager.PrefabGroup x) => x.Index == ClickerTypes[0]);
		StartCoroutine(ClickerManager.Instance.ShowAppearTimer(clickerGroup));
	}
}
