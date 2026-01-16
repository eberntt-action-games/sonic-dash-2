using System;
using Foranj.SDK;
using UnityEngine;

public class CityBillboard : LanguageReciever
{
	[SerializeField]
	private TextMesh text;

	public float DefaultCharacterSize = 0.12f;

	public float MaxCharacterSize = 0.25f;

	public static CityBillboard Instance;

	public static Action<string> OnNameLoad;

	public static Action<string> OnNameChanged;

	private static string _cityName = string.Empty;

	public string CityName
	{
		get
		{
			return (_cityName.Length <= 0) ? Language.Get("city_name") : _cityName;
		}
	}

	public static bool IsDefaultName
	{
		get
		{
			return _cityName.Length == 0;
		}
	}

	public void SetCityName(string name)
	{
		string text = name.Replace(" ", string.Empty);
		if (text.Length >= 1)
		{
			_cityName = name;
			OnNameChanged.Execute(_cityName);
			SetNameForBillboard(CityName);
		}
	}

	private static string SplitString(string[] split, int max)
	{
		string text = string.Empty;
		int num = 0;
		foreach (string text2 in split)
		{
			if (num + text2.Length <= max)
			{
				text = text + text2 + " ";
				num += text2.Length + 1;
			}
			else
			{
				num = text2.Length + 1;
				text = text + "\r\n" + text2 + " ";
			}
		}
		return text;
	}

	private void SetNameForBillboard(string input)
	{
		if (input.Length > 7 && input.Contains(" "))
		{
			text.characterSize = DefaultCharacterSize;
			string[] array = input.Split(' ');
			text.text = ((array.Length != 2) ? SplitString(array, 8) : input.Replace(" ", "\r\n"));
		}
		else
		{
			float num = 2f / (float)input.Length;
			text.characterSize = ((!(num < MaxCharacterSize)) ? MaxCharacterSize : num);
			text.text = input;
		}
		OnNameLoad.Execute(CityName);
	}

	private JsonObject Serialize(Player arg1)
	{
		JsonObject jsonObject = new JsonObject();
		jsonObject["cityname"] = _cityName;
		return jsonObject;
	}

	private void Deserialize(Player arg1, JsonObject _jsonObject)
	{
		_cityName = _jsonObject.Get("cityname", string.Empty);
	}

	private void Awake()
	{
		PlayerData.SerializationSubscribe("cityname", Serialize, Deserialize);
		Deserialize(Player.Active, PlayerData.Get<JsonObject>("cityname", false, Player.Active));
		SetNameForBillboard(CityName);
		Instance = this;
	}

	public override void ChangedLanguage(LanguageCode _code)
	{
		if (IsDefaultName)
		{
			SetNameForBillboard(CityName);
		}
	}
}
