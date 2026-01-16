using System;

namespace UnityEngine.Purchasing.Security
{
	public class AppleTangle
	{
		private static byte[] data = Convert.FromBase64String("R00JSkZHTUBdQEZHWglGTwlcWkxWaIGx0PjjT7UNQjj5ipLNMgPqNoH1Vwsc4wz88Cb/Qv2LDQo43oiFRUwJYEdKBxgPGQ0vKnwtIjo0aFnpShpe3hMuBX/C8yYIJ/OTWjBmnEBPQEpIXUBGRwloXF1BRltAXVAYNqyqrDKwFG4e24CyaacF/Zi5O/EPGQ0vKnwtIjo0aFlZRUwJakxbXasoKS8gA69hr95KTSwoGajbGQMvvLdTJY1uonL9Px4a4u0mZOc9QPgfsGUEUZ7EpbL12l6y21/7Xhlm6J4ylLprDTsD7iY0n2S1d0rhYqk+TRwKPGI8cDSavd7ftbfmeZPocXlZRUwJe0ZGXQlqaBk3PiQZHxkdG2DxX7YaPUyIXr3gBCsqKCkoiqsoUAlIWlpcRExaCUhKSkxZXUhHSkwmtBTaAmABM+HX55yQJ/B3Nf/iFAlGTwldQUwJXUFMRwlIWVlFQEpIqT0C+UBuvV8g191CpAdpj95uZFZdQUZbQF1QGD8ZPS8qfC0qOiRoWV1AT0BKSF1MCUtQCUhHUAlZSFtdHBsYHRkaH3M+JBocGRsZEBsYHRk/GT0vKnwtKjokaFlZRUwJe0ZGXV5eB0hZWUVMB0pGRAZIWVlFTEpIBQlKTFtdQE9ASkhdTAlZRkVASlBbSEpdQEpMCVpdSF1MRExHXVoHGS8ZJi8qfDQ6KCjWLSwZKigo1hk0JC8gA69hr94kKCgsLCkqqygoKXUUD04JoxpD3iSr5vfCigbQekNyTU6mIZ0J3uKFBQlGWZ8WKBmlnmrmCUhHTQlKTFtdQE9ASkhdQEZHCVkZqy2SGasqiokqKygrKygrGSQvIA3LwvieWfYmbMgO49hEUcTOnD4+Gh9zGUsYIhkgLyp8LS86K3x6GDpsVzZlQnm/aKDtXUsiOaporhqjqKIwoPfQYkXcLoILGSvBMRfReSD6LCkqqygmKRmrKCMrqygoKc24gCAhAi8oLCwuKyg/N0FdXVlaEwYGXlMZqyhfGScvKnw0Jigo1i0tKisoLyp8NCctPy09AvlAbr1fINfdQqTwH1bornzwjrCQG2vS8fxYt1eIe+AwW9x0J/xWdrLbDCqTfKZkdCTYB2mP3m5kViF3GTYvKnw0Ci0xGT8GGajqLyECLygsLC4rKxmonzOomiF3GasoOC8qfDQJLasoIRmrKC0ZGTgvKnwtIzojaFlZRUwJYEdKBxhLRUwJWl1IR01IW00JXUxbRFoJSAOvYa/eJCgoLCwpGUsYIhkgLyp8gopYu256fOiGBmia0dLKWeTPimUtLzorfHoYOhk4Lyp8LSM6I2hZWZfdWrLH+00m4lBmHfGLF9BR1kLhCWpoGasoCxkkLyADr2Gv3iQoKChZRUwJakxbXUBPQEpIXUBGRwloXHCOLCBVPml/ODdd+p6iChJuivxGmBlxxXMtG6VBmqY090xa1k53TJV7TEVASEdKTAlGRwldQUBaCUpMWza48jduecIsxHdQrQTCH4t+ZXzFnBOE3SYnKbsimAg/B138FSTySz8uxVQQqqJ6CfoR7ZiWs2YjQtYC1aZaqEnvMnIgBrub0W1h2UkRtzzceYOj/PPN1fkgLh6ZXFwI");

		private static int[] order = new int[61]
		{
			43, 17, 54, 3, 57, 11, 49, 10, 34, 18,
			48, 59, 20, 49, 27, 40, 22, 41, 32, 59,
			39, 48, 39, 36, 44, 46, 29, 47, 56, 48,
			45, 43, 53, 34, 46, 39, 47, 39, 56, 45,
			58, 59, 43, 45, 46, 53, 53, 59, 53, 54,
			50, 54, 57, 57, 57, 56, 58, 59, 59, 59,
			60
		};

		private static int key = 41;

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
