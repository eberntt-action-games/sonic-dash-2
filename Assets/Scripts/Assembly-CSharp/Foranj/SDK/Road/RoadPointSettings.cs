using System;
using UnityEngine;

namespace Foranj.SDK.Road
{
	[Serializable]
	public class RoadPointSettings
	{
		[SerializeField]
		private string Name;

		public RoadPointType Type;

		public Sprite sprite;

		public bool rotateRight;

		public bool rotateLeft;

		public bool flipX;

		public bool flipY;
	}
}
