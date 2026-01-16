using System;
using Foranj.SDK.Config;

namespace Foranj.SDK.IAP
{
	[Serializable]
	public class VirtualGood
	{
		public float _price;

		private string loadedPrice = string.Empty;

		private string _currency = string.Empty;

		public string _tag;

		[NonSerialized]
		public bool canPurchase = true;

		public string page;

		public bankPromoIcons showBanner;

		[Id(typeof(ItemDatabase))]
		public int id;

		public Expression amountExpression = new Expression("1");

		public string price
		{
			get
			{
				if (string.IsNullOrEmpty(loadedPrice))
				{
					return string.Format("{0} {1}", _price, currency);
				}
				return loadedPrice;
			}
			set
			{
				loadedPrice = value;
			}
		}

		public string currency
		{
			get
			{
				return (!string.IsNullOrEmpty(_currency)) ? _currency : "$";
			}
			set
			{
				_currency = value;
			}
		}

		public int amount
		{
			get
			{
				return (int)amountExpression.Evaluate(new Expression.Arg("L", Player.Current.level));
			}
		}

		public string tag
		{
			get
			{
				return _tag + "." + CurrentBundle.identifier;
			}
		}

		public string icon
		{
			get
			{
				switch (showBanner)
				{
				case bankPromoIcons.BEST:
					return "stiker_best";
				case bankPromoIcons.HIT:
					return "stiker_hit";
				case bankPromoIcons.HOT:
					return "stiker_hot";
				case bankPromoIcons.NEW:
					return "stiker_new";
				default:
					return string.Empty;
				}
			}
		}
	}
}
