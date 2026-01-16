using System;
using System.Collections.Generic;
using UnityEngine;

namespace Foranj.SDK.Fences
{
	[Serializable]
	public class HouseFence
	{
		public ushort HouseId;

		public int FenceID;

		[HideInInspector]
		public List<FenceTile> FenceTiles = new List<FenceTile>();
	}
}
