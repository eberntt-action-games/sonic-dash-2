using System.Collections.Generic;
using UnityEngine;

namespace Foranj.SDK.IAP
{
	public class BankBundles : MonoBehaviour
	{
		public List<VirtualGood> savedList = new List<VirtualGood>();

		private static BankBundles instance;

		private static int _buysum = -1;

		public static List<VirtualGood> list
		{
			get
			{
				if (instance == null)
				{
					return null;
				}
				return instance.savedList;
			}
		}

		public static int BuyCount
		{
			get
			{
				string text = Buyed();
				if (string.IsNullOrEmpty(text))
				{
					return 0;
				}
				text = text.Trim().Replace("  ", ",");
				return text.Split(',').Length;
			}
		}

		public static int BuySum
		{
			get
			{
				if (_buysum < 0)
				{
					_buysum = 0;
					string text = Buyed();
					if (!string.IsNullOrEmpty(text))
					{
						string[] array = text.Trim().Split(' ');
						string[] array2 = array;
						foreach (string pSKU in array2)
						{
							VirtualGood bySKU = getBySKU(pSKU);
							if (bySKU != null)
							{
								_buysum += Mathf.RoundToInt(bySKU._price);
							}
						}
					}
				}
				return _buysum;
			}
		}

		private void Awake()
		{
			instance = this;
		}

		public static VirtualGood getBySKU(string pSKU)
		{
			return list.Find((VirtualGood obj) => obj.tag.Equals(pSKU));
		}

		public static VirtualGood getByTag(string pTag)
		{
			return list.Find((VirtualGood obj) => obj._tag.Equals(pTag));
		}

		public static string[] assets()
		{
			return AssetsList().ToArray();
		}

		public static List<string> AssetsList()
		{
			List<string> list = new List<string>();
			foreach (VirtualGood item in BankBundles.list)
			{
				list.Add(item.tag);
			}
			return list;
		}

		public static string Buyed()
		{
			if (PlayerPrefs.HasKey("byed"))
			{
				return PlayerPrefs.GetString("byed");
			}
			return string.Empty;
		}

		public static void AddBuy(string sku)
		{
			_buysum = -1;
			string value = ((!PlayerPrefs.HasKey("byed")) ? sku : (PlayerPrefs.GetString("byed") + " " + sku));
			PlayerPrefs.SetString("byed", value);
		}
	}
}
