namespace Foranj.SDK.Networking
{
	public static class ServerConfig
	{
		public static string uServer = "http://ft.foranj.com/hp/";

		public static string uProfile = "profiles/";

		public static string contentURL = "http://twist.foranj.com/content/";

		public static bool storeProfileOnServer = true;

		public static bool storeLocalProfile = true;

		public static readonly float LOADING_TIMEOUT = 10f;

		public static readonly float REPEAT_TIMEOUT = 5f;

		public static string Sole = "faj;ldkfjeoi";

		public const string EDITOR_SERVER_FOLDER_FORMAT = "/Resources/Islands/";

		private const string TEST_ENEMY_ID = "0";

		public static MessageArgs SavedParams
		{
			get
			{
				MessageArgs messageArgs = new MessageArgs();
				messageArgs.Add(StoreParamName.userID, Player.Current.UserId);
				return messageArgs;
			}
		}
	}
}
