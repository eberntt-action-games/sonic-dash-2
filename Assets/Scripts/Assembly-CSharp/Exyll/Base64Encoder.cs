namespace Exyll
{
	public class Base64Encoder : BaseEncoder
	{
		private const string CharacterSetBase = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

		public readonly char PlusChar;

		public readonly char SlashChar;

		public static readonly Base64Encoder Default = new Base64Encoder('+', '/', true);

		public static readonly Base64Encoder DefaultNoPadding = new Base64Encoder('+', '/', false);

		public static readonly Base64Encoder UrlEncoding = new Base64Encoder('-', '_', false);

		public static readonly Base64Encoder XmlEncoding = new Base64Encoder('_', ':', false);

		public static readonly Base64Encoder RegExEncoding = new Base64Encoder('!', '-', false);

		public static readonly Base64Encoder FileEncoding = new Base64Encoder('+', '-', false);

		public Base64Encoder(char plusChar, char slashChar, bool paddingEnabled)
			: base(("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789" + plusChar + slashChar).ToCharArray(), paddingEnabled)
		{
			PlusChar = plusChar;
			SlashChar = slashChar;
		}

		public static byte[] FromBase64String(string data)
		{
			return Default.FromBase(data);
		}

		public static string ToBase64String(byte[] data)
		{
			return Default.ToBase(data);
		}
	}
}
