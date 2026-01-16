using System;
using UnityEngine;

namespace Foranj.SDK.IAP
{
	[Serializable]
	public class OfferType
	{
		public string _tag;

		public string _baseTag;

		public int LevelStart;

		public int offerTime = 3600;

		public long Cooldown = 43200L;

		public bool CheckPays;

		public int minPays;

		public int maxPays;

		public VirtualGood myGood
		{
			get
			{
				return BankBundles.getByTag(_tag);
			}
		}

		public VirtualGood baseGood
		{
			get
			{
				return BankBundles.getByTag(_baseTag);
			}
		}

		public int sale
		{
			get
			{
				return Mathf.RoundToInt(100f - myGood._price / baseGood._price * 100f);
			}
		}
	}
}
