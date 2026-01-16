using System;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public interface ITutorialStageController
{
	bool IsWeak { get; set; }

	ITutorialStageController Root { get; }

	List<EntityBase> Targets { get; }

	List<GameObject> UITargets { get; }

	List<Func<bool>> Conditions { get; }

	TutorialStage currentStage { get; }

	event Action<ITutorialStageController> OnStartEvent;

	event Action<ITutorialStageController> OnStopEvent;

	void RefreshLinks();

	List<ITutorialStage> GetStages();

	void StateChange(TutorialStage _stage);

	void TryContinue();

	Transform GetNode();

	int GetCost();
}
