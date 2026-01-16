using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Foranj.SDK.Tools
{
	public static class StringUtils
	{
		public static string time
		{
			get
			{
				return (DateTime.Now.Ticks / 10000000).ToString();
			}
		}

		public static string formatPrice(int pPrice)
		{
			int num = pPrice / 1000000;
			pPrice -= num * 1000000;
			int num2 = pPrice / 1000;
			pPrice -= num2 * 1000;
			if (num > 0)
			{
				return num + " " + string.Format("{0:D3}", num2) + " " + string.Format("{0:D3}", pPrice);
			}
			if (num2 > 0)
			{
				return num2 + " " + string.Format("{0:D3}", pPrice);
			}
			return pPrice.ToString();
		}

		public static string Md5Sum(string strToEncrypt, string pSole)
		{
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			byte[] bytes = uTF8Encoding.GetBytes(strToEncrypt + pSole);
			MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
			byte[] array = mD5CryptoServiceProvider.ComputeHash(bytes);
			string text = string.Empty;
			for (int i = 0; i < array.Length; i++)
			{
				text += Convert.ToString(array[i], 16).PadLeft(2, '0');
			}
			return text.PadLeft(32, '0');
		}

		public static string EscapeURL(string url)
		{
			return WWW.EscapeURL(url).Replace("+", "%20");
		}
	}
}
