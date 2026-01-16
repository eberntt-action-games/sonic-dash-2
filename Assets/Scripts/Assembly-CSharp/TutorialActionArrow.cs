using System;
using Foranj.SDK.Entities;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionArrow : TutorialAction
{
	public enum Mode : byte
	{
		FirstEntity = 0,
		FirstUI = 1,
		UI2Entity = 2,
		Entity2UI = 3,
		Hide = 4,
		UIs = 5,
		Entities = 6,
		SwapClear = 7
	}

	public new const string Name = "Misc/Arrow";

	public Mode ArrowMode;

	public Vector3 Side = Vector3.zero;

	public float ArrowRotation;

	protected override void Begin()
	{
		FloatingGUI.Hide(base.Root);
		switch (ArrowMode)
		{
		case Mode.FirstEntity:
			foreach (EntityBase target in Owner.Targets)
			{
				if (target == null)
				{
					continue;
				}
				FloatingGUI.ArrowShow(base.Root, target, Side, ArrowRotation);
				break;
			}
			break;
		case Mode.FirstUI:
			foreach (GameObject uITarget in Owner.UITargets)
			{
				if (uITarget == null)
				{
					continue;
				}
				FloatingGUI.ArrowShow(base.Root, uITarget.transform, Side, ArrowRotation);
				break;
			}
			break;
		case Mode.UI2Entity:
			foreach (GameObject uITarget2 in Owner.UITargets)
			{
				if (uITarget2 == null)
				{
					continue;
				}
				FloatingGUI.HandBegin(base.Root, uITarget2.transform, Easing.easeInOutBack);
				break;
			}
			foreach (EntityBase target2 in Owner.Targets)
			{
				if (target2 != null)
				{
					FloatingGUI.HandAppend(base.Root, target2.ViewObjectTransform, Easing.easeInOutCirc);
				}
			}
			break;
		case Mode.Entity2UI:
			foreach (EntityBase target3 in Owner.Targets)
			{
				if (target3 == null)
				{
					continue;
				}
				FloatingGUI.HandBegin(base.Root, target3.ViewObjectTransform, Easing.easeInOutBack);
				break;
			}
			foreach (GameObject uITarget3 in Owner.UITargets)
			{
				if (uITarget3 != null)
				{
					FloatingGUI.HandAppend(base.Root, uITarget3.transform);
				}
			}
			break;
		case Mode.Entities:
			foreach (EntityBase target4 in Owner.Targets)
			{
				if (target4 != null)
				{
					FloatingGUI.HandAppend(base.Root, target4.ViewObjectTransform, Easing.easeInOutCirc);
				}
			}
			break;
		case Mode.UIs:
			foreach (GameObject uITarget4 in Owner.UITargets)
			{
				if (uITarget4 != null)
				{
					FloatingGUI.HandAppend(base.Root, uITarget4.transform, Easing.easeInOutBack);
				}
			}
			break;
		case Mode.SwapClear:
		{
			foreach (GameObject uITarget5 in Owner.UITargets)
			{
				if (uITarget5 == null)
				{
					continue;
				}
				FloatingGUI.HandBegin(base.Root, uITarget5.transform, Easing.easeInOutBack);
				break;
			}
			EntityBase entityBase = Owner.Targets.First();
			if (entityBase != null)
			{
				Transform viewObjectTransform = entityBase.ViewObjectTransform;
				for (float num = 0f; num < (float)Math.PI * 5f; num += (float)Math.PI)
				{
					FloatingGUI.HandAppend(base.Root, viewObjectTransform, Easing.easeInOutCirc, Vector3.Scale(new Vector3(Mathf.Cos(-(float)Math.PI / 4f + num), Mathf.Cos(num / 5f), Mathf.Sin(-(float)Math.PI / 4f + num)), Side));
				}
			}
			break;
		}
		}
		Complete();
	}

	public TutorialActionArrow Set(Mode _arrowMode = Mode.FirstEntity, Vector3 _side = default(Vector3), float _rotation = 0f)
	{
		ArrowMode = _arrowMode;
		Side = _side;
		ArrowRotation = _rotation;
		return this;
	}
}
