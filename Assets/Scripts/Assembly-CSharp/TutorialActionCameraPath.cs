using System;
using System.Collections;
using Foranj.SDK.Tutorial;
using UnityEngine;

public class TutorialActionCameraPath : TutorialAction
{
	[Serializable]
	private class PathElement
	{
		[VectorPositioner]
		public Vector3 Position;

		public float Time = 1f;
	}

	public new const string Name = "Camera/Path";

	[SerializeField]
	private PathElement[] path = new PathElement[0];

	protected override void Begin()
	{
		if (path.Length == 0)
		{
			Complete();
		}
		else
		{
			StartCoroutine(PathRoutine());
		}
	}

	protected override void End()
	{
		StopAllCoroutines();
	}

	private IEnumerator PathRoutine()
	{
		float totalTime = 0f;
		Vector3[] tempPath = new Vector3[path.Length];
		for (int num = tempPath.Length - 1; num >= 0; num--)
		{
			tempPath[num] = path[num].Position;
			totalTime += path[num].Time;
		}
		tempPath = iTween.PreparePath(tempPath);
		float timestep = 1f / totalTime;
		float p = 0f;
		while (p < 1f)
		{
			GameCamera.instance.ShowInstant(iTween.Interp(tempPath, p));
			p += Time.deltaTime * timestep;
			yield return null;
		}
		Complete();
	}
}
