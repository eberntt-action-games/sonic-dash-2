using Foranj.SDK.Entities;
using UnityEngine;

public class QuestLogicUseRecipe : QuestLogic
{
	public new const string Name = "Quests/UseRecipe";

	public new const string Description = "Запустить рецепт для указанного предмета указанное число раз.";

	[Tooltip("Запуск рецепта для указанного предмета")]
	public ItemData Item;

	public int Count;

	private EntityData producer;

	private int progress;

	protected override string Autoname()
	{
		return "Use Recipe: " + ((!(Item != null)) ? "null" : Item.name);
	}

	protected override void OnQuestBegin()
	{
		base.OnQuestBegin();
		producer = EntityDatabase.instance.GetProducer(Item.id);
		ComponentJobQueueData.OnGlobalProduceEnqueue += CheckBegin;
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
		ComponentJobQueueData.OnGlobalProduceEnqueue -= CheckBegin;
	}

	private void CheckBegin(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		if (!(_entityJob.AsItem != Item))
		{
			progress++;
			onProgressUpdate.Execute();
			if (progress >= Count)
			{
				Complete();
			}
		}
	}

	public override QuestActions.Objective GetObjectivesInfo()
	{
		return new QuestActions.Objective(this, Language.Get("QuestUseRecipe") + ": " + Item.name.CapitalLocalize(), GetItemHint(Item), Item.icon, progress, Count);
	}

	public override void Show()
	{
		if (producer != null)
		{
			ShowObject(producer);
		}
		else
		{
			SoaringText.instance.Init(Language.Get("QuestProducerNotFound"));
		}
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
}
