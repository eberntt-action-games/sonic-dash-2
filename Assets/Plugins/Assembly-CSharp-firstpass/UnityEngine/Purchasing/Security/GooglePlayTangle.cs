using System;

namespace UnityEngine.Purchasing.Security
{
	public class GooglePlayTangle
	{
		private static byte[] data = Convert.FromBase64String("sHZF/1+toJr6i7nS6VUgd18l/MopIUiTUKRXSES6kCN/9zjVoQRZgytWEteJvb72rk+7BurPYUjgHP366cwcMW0BbTjqLVnbuQ6EZ7AqjadrVHfgjxX0OU1+TLcQIKH77k91Aj+eD5okJRvkSQwhLXOSGv2fsAuHMrG/sIAysbqyMrGxsCOOS8Frk37xtRrsbnMmBTOhQ/jeDxrsyu2OLohO0yMo6g/DL7B0zXgrZSTF1+J8/2ps4Y1aH8D6DEnnhu1lIdSYbV6AMrGSgL22uZo2+DZHvbGxsbWws3H/WffGbpfP/E7MOPPpY9tMIJg19tWIqxZ5yurje+AKHfcrvPSPZ7RN1EYjp+siPH7xv/iVGl631QdhpcQobj7KkIteD7KzsbCx");

		private static int[] order = new int[15]
		{
			6, 3, 8, 4, 5, 11, 11, 8, 12, 9,
			11, 13, 12, 13, 14
		};

		private static int key = 176;

		public static readonly bool IsPopulated = true;

		public static byte[] Data()
		{
			if (!IsPopulated)
			{
				return null;
			}
			return Obfuscator.DeObfuscate(data, order, key);
		}
	}
}
