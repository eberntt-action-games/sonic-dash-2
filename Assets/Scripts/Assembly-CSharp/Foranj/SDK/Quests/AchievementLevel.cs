using System;
using Foranj.SDK.Items;

namespace Foranj.SDK.Quests
{
	[Serializable]
	public class AchievementLevel
	{
		public int goal;

		public Item[] reward;

		public string id;
	}
}
