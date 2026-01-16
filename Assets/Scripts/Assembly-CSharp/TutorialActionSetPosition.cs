using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionSetPosition : TutorialAction
{
	public new const string Name = "Entities/SetPosition";

	[Tooltip("Если истина - позиция будет выставлена относительно первой сущности в целях")]
	public bool FirstEntityAsRoot;

	[VectorPositioner]
	public Vector3 Position;

	[Tooltip("Дополнительное случайное смещение относительно итоговой точки")]
	public Vector3 RandomOffset = Vector3.zero;

	protected override void Begin()
	{
		Vector3 vector;
		int num;
		if (FirstEntityAsRoot && Owner.Targets.Count > 1)
		{
			vector = Owner.Targets[0].ViewObjectWorldPosition;
			num = 1;
		}
		else
		{
			vector = Vector3.zero;
			num = 0;
		}
		for (int i = num; i < Owner.Targets.Count; i++)
		{
			Owner.Targets[i].ViewObjectWorldPosition = vector + Position + RandomOffset.RandomXYZ(-0.5f, 0.5f);
		}
		Complete();
	}
}
