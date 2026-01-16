using System;
using System.Collections.Generic;
using Foranj.SDK;
using UnityEngine;

public class ClickerSavedata : PlayerStored
{
	private class ClickInfo
	{
		public ClickerManager.ClickerGroup Group;

		public int Clicks;

		public float NextDecrease;

		public ClickInfo(ClickerManager.ClickerGroup _group, int _clicks, float _nextDecrease)
		{
			Group = _group;
			Clicks = _clicks;
			NextDecrease = _nextDecrease;
		}

		public ClickInfo(ClickerManager.ClickerGroup _group, float _nextDecrease)
		{
			Group = _group;
			Clicks = 1;
			NextDecrease = _nextDecrease;
		}

		public void AddClick()
		{
			Clicks++;
		}

		public void FreeClick()
		{
			Clicks--;
			NextDecrease += (float)(int)Group.RestoreSpeed * 60f;
		}
	}

	public new const string NameShort = "cms";

	public new const string NameFull = "Clickers";

	private readonly Dictionary<ClickerManager.ClickerGroup, ClickInfo> clicksDict = new Dictionary<ClickerManager.ClickerGroup, ClickInfo>();

	private readonly List<ClickInfo> clicksList = new List<ClickInfo>();

	private float lastCheck;

	static ClickerSavedata()
	{
		Player.OnBeforeLoad += Subscribe;
		Player.OnLevelUp += delegate(Player _player)
		{
			if (_player.IsCurrent())
			{
				_player.Clickers.BeforeDeserialize();
				ClickerManager.Instance.Activate();
			}
		};
	}

	public float GetNextTimeAppear(ClickerManager.ClickerGroup group)
	{
		if (!clicksDict.ContainsKey(group))
		{
			return -1f;
		}
		return (float)Math.Ceiling((double)clicksDict[group].NextDecrease / 60.0) * 60f;
	}

	public override void BeforeDeserialize()
	{
		clicksDict.Clear();
		clicksList.Clear();
	}

	public void AddClick(ClickerManager.ClickerGroup _group)
	{
		if (_group != null)
		{
			if (clicksDict.ContainsKey(_group))
			{
				clicksDict[_group].AddClick();
				return;
			}
			ClickInfo clickInfo = new ClickInfo(_group, Time.time + (float)(int)_group.RestoreSpeed * 60f);
			clicksDict.Add(_group, clickInfo);
			clicksList.Add(clickInfo);
		}
	}

	public int GetClicks(ClickerManager.ClickerGroup _group)
	{
		ClickInfo orDefault = clicksDict.GetOrDefault(_group);
		return (orDefault != null) ? orDefault.Clicks : 0;
	}

	private void Update()
	{
		if (!Player.IsCurrent())
		{
			return;
		}
		float time = Time.time;
		if (time - lastCheck < 60f)
		{
			return;
		}
		lastCheck = time;
		for (int num = clicksList.Count - 1; num >= 0; num--)
		{
			ClickInfo clickInfo = clicksList[num];
			bool flag = false;
			while (time >= clickInfo.NextDecrease)
			{
				flag = true;
				clickInfo.FreeClick();
			}
			if (flag)
			{
				ClickerManager.Instance.ActivateAuto(clickInfo.Group);
				if (clickInfo.Clicks <= 0)
				{
					clicksList.RemoveAt(num);
					clicksDict.Remove(clickInfo.Group);
				}
			}
		}
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = new JsonObject();
		jsonObject["t"] = DateTime.Now.ToBinary();
		if (Player.IsDateChangedNow)
		{
			Player.Clickers.BeforeDeserialize();
			ClickerManager.Instance.Activate();
			return jsonObject;
		}
		if (clicksList.Count > 0)
		{
			JsonArray jsonArray = new JsonArray(clicksList.Count);
			foreach (ClickInfo clicks in clicksList)
			{
				JsonObject jsonObject2 = new JsonObject();
				jsonObject2["i"] = clicks.Group.Index;
				jsonObject2["c"] = clicks.Clicks;
				jsonArray.Add(jsonObject2);
			}
			jsonObject["c"] = jsonArray;
		}
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		clicksDict.Clear();
		clicksList.Clear();
		if (Player.IsDateChanged)
		{
			return;
		}
		JsonArray jsonArray = _data.Get<JsonArray>("c");
		if (jsonArray == null)
		{
			return;
		}
		TimeSpan timeSpan = DateTime.Now - Player.LastSave;
		foreach (JsonObject item in jsonArray)
		{
			ClickerManager.ClickerGroup clickerGroup = ClickerManager.Instance.FindGroup<ClickerManager.ClickerGroup>(item.Get("i", -1));
			if (clickerGroup != null)
			{
				int value = clickerGroup.RestoreSpeed.Value;
				int num = ((value > 0) ? (item.Get("c", 0) - Math.Max(1, timeSpan.Minutes / value)) : 0);
				if (num > 0)
				{
					ClickInfo clickInfo = new ClickInfo(clickerGroup, num, Time.time + (float)(int)clickerGroup.RestoreSpeed * 60f);
					clicksDict.Add(clickerGroup, clickInfo);
					clicksList.Add(clickInfo);
				}
			}
		}
	}

	private static void Subscribe(Player _player, bool _b)
	{
		AreaManager.OnAreasApplied -= Activate;
		AreaManager.OnAreasApplied += Activate;
	}

	private static void Activate()
	{
		ClickerManager.Instance.Activate();
		AreaManager.OnAreasApplied -= Activate;
	}
}
