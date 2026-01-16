using System.Collections.Generic;

namespace Foranj.SDK.SocialPlatforms
{
	public static class SocialPlatformsParameters
	{
		public const string ACHIEVEMENT_TEST_KEY = "";

		public const string LEADERBOARD_ID = "";

		private const string ACH_TEST_ID = "";

		private static readonly Dictionary<string, string> achievementsDictionary = new Dictionary<string, string> { 
		{
			string.Empty,
			string.Empty
		} };

		public static string GetAchievementIdByKey(string achevementKey)
		{
			string value = string.Empty;
			achievementsDictionary.TryGetValue(achevementKey, out value);
			return value;
		}
	}
}
