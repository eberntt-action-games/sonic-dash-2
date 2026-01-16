using System;
using System.Collections.Generic;
using System.Reflection;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialConditionEvent : TutorialCondition
{
	public enum EventType
	{
		Static = 0,
		AnyTarget = 1,
		AllTargets = 2
	}

	public new const string Name = "Conditions/Event";

	public new const string Description = "Срабатывает при выполнении события. Результат роли не играет - лишь сам факт выполнения.";

	public TypeSerialized TargetType;

	public string EventName;

	public EventType Type;

	public byte Cost = 2;

	private EventInfo ev;

	private Delegate del;

	private List<object> InvokeTargets = new List<object>();

	private byte invokeCount;

	public override int GetCost()
	{
		return Cost;
	}

	protected override void Begin()
	{
		invokeCount = 0;
		ev = TargetType.Type.GetEvent(EventName, (BindingFlags)(0x10 | ((Type != EventType.Static) ? 4 : 8)));
		if (ev == null)
		{
			Debug.LogError("Event not found!");
			Complete();
			return;
		}
		del = Delegates.Make(ev, Invoked);
		if (Type == EventType.Static)
		{
			InvokeTargets.Add(null);
		}
		else if (typeof(EntityBase).IsAssignableFrom(TargetType))
		{
			foreach (EntityBase target in Owner.Targets)
			{
				if (target.GetType() == TargetType.Type)
				{
					InvokeTargets.Add(target);
				}
			}
		}
		else if (typeof(iComponentData).IsAssignableFrom(TargetType))
		{
			foreach (EntityBase target2 in Owner.Targets)
			{
				iComponentData data = target2.GetData(TargetType);
				InvokeTargets.Add(data);
			}
		}
		else if (typeof(PlayerStored).IsAssignableFrom(TargetType))
		{
			InvokeTargets.Add(Player.Current.GetComponent(TargetType));
		}
		else
		{
			foreach (GameObject uITarget in Owner.UITargets)
			{
				InvokeTargets.Add(uITarget);
			}
		}
		if (InvokeTargets.Count == 0)
		{
			Debug.Log("No targets found/selected. Was unable to subscribe to non-static event!");
			Complete();
			return;
		}
		foreach (object invokeTarget in InvokeTargets)
		{
			ev.AddEventHandler(invokeTarget, del);
		}
	}

	protected override void End()
	{
		for (int num = InvokeTargets.Count - 1; num >= 0; num--)
		{
			ev.RemoveEventHandler(InvokeTargets[num], del);
		}
	}

	protected void Invoked()
	{
		Debug.Log("Invoked!");
		if (Type != EventType.AllTargets)
		{
			Complete();
		}
		else if (++invokeCount >= InvokeTargets.Count)
		{
			Complete();
		}
	}
}
