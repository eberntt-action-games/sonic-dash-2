using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Items;

public class AreaInfoByOrder : AreaInfoController
{
	[Serializable]
	public class UnlockInfo
	{
		public int Level;

		public int Population;

		public int UnlockTime;

		public List<Item> Price = new List<Item>();

		public List<Item> Rewards = new List<Item>();
	}

	public StringLocale PopulationNeedTag = "population_need";

	public StringLocale LevelNeededTag = "Level_needed";

	[HideInPlay]
	public int AreasUnlocked;

	public UnlockInfo[] OrderedInfo = new UnlockInfo[1];

	public UnlockInfo CurrentInfo
	{
		get
		{
			return OrderedInfo.GetClamped(AreaManager.instance.AreasUnlocked.Count + AreaManager.instance.AreasInProgress.Count - AreaManager.instance.UnlockedByDefaultCount);
		}
	}

	public override bool GetAreaUnlockable(Area _area)
	{
		if (CurrentInfo == null)
		{
			return true;
		}
		int num = ((_area.Level <= 0) ? CurrentInfo.Level : _area.Level);
		if (Player.Current.level < num)
		{
			string pText = Language.Get(LevelNeededTag.Tag, num.ToString());
			SoaringText.instance.Init(pText);
			return false;
		}
		int num2 = ((_area.Population <= 0) ? CurrentInfo.Population : _area.Population);
		if (Player.Current.Population.Value < num2)
		{
			NeedPeopleMessages.Instance.Show(false);
			return false;
		}
		return true;
	}

	public override List<Item> GetAreaPrice(Area _area, List<Item> _customPrice)
	{
		if (CurrentInfo == null)
		{
			return new List<Item>();
		}
		return CurrentInfo.Price;
	}

	public override List<Item> GetAreaReward(Area _area, List<Item> _customReward)
	{
		if (CurrentInfo == null)
		{
			return new List<Item>();
		}
		return CurrentInfo.Rewards;
	}

	public override int GetAreaUnlockTime(Area _area, int _customTime)
	{
		if (CurrentInfo == null)
		{
			return 0;
		}
		return CurrentInfo.UnlockTime;
	}
}
