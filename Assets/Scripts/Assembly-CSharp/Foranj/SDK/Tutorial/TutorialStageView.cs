using System;
using UnityEngine;

namespace Foranj.SDK.Tutorial
{
	[ExecuteInEditMode]
	public class TutorialStageView : MonoBehaviour
	{
		[NonSerialized]
		public bool IsDestroyed;

		public TutorialStage Target;

		public Transform Transform;

		public int SiblingIndex;
	}
}
