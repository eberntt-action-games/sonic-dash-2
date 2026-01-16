using System;
using System.Collections.Generic;
using Foranj.SDK.Items;

namespace Foranj.SDK
{
	[Serializable]
	public class SingleLevedData
	{
		public int experience = 100;

		public int tutorialQuests;

		public int easyQuests;

		public float challengeChance = 0.05f;

		public List<Item> reward = new List<Item>();
	}
}
