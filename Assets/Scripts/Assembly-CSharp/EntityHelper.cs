using Foranj.SDK;
using Foranj.SDK.Items;

internal static class EntityHelper
{
	public static int BuildTime(this EntityData _data)
	{
		return _data.GetBuildTime(Player.Current);
	}

	public static int BuildReward(this EntityData _data)
	{
		return _data.GetBuildReward(Player.Current);
	}

	public static Item Price(this EntityData _data)
	{
		if (_data == null)
		{
			return new Item(ItemDatabase.instance.basicCurrency, 0);
		}
		return _data.GetPrice(Player.Current);
	}

	public static Item SellPrice(this EntityData _data)
	{
		return _data.SellPrice(Player.Current);
	}

	public static int Count(this EntityData _data)
	{
		return Player.Current.Entities.GetEntities(_data).Count;
	}

	public static EntityData.CanBuyInfo Buyable(this EntityData _data)
	{
		return _data.CanBuy(Player.Current);
	}

	public static int MaxCount(this EntityData _data)
	{
		return _data.GetMaximum(Player.Current);
	}

	public static int MinLevel(this EntityData _data)
	{
		return _data.GetMinLevel();
	}
}
