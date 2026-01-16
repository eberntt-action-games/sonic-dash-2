using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.BannerRouter;
using Foranj.SDK.SocialPlatforms;
using UnityEngine;
using UnityEngine.UI;

public class UISuperFriendly : BannerRouterWindow
{
	[Serializable]
	public class FbQuest
	{
		public string Tag;

		public int gemReward;

		public FbQuestParameter[] Parameters;
	}

	[Serializable]
	public class FbQuestParameter
	{
		public string Name;

		public int Value;
	}

	[Tooltip("Квесты ФБ")]
	[SerializeField]
	private FbQuest[] fbQuests;

	[SerializeField]
	private Button MoreAppsButton;

	public UISuperFriendlyButton[] buttons;

	public static UISuperFriendly instance;

	public Button CloseButton;

	private Action<int> onClick;

	private static int questStage;

	[SerializeField]
	private Button infoButton;

	[SerializeField]
	private GameObject infoHint;

	public static int QuestStage
	{
		get
		{
			return questStage;
		}
	}

	public static bool QuestDone
	{
		get
		{
			return questStage >= 3;
		}
	}

	protected override void Awake()
	{
		instance = this;
		onClick = (Action<int>)Delegate.Combine(onClick, new Action<int>(FBButtonPressed));
		PlayerData.SerializationUnsubscribe("fbquest");
		PlayerData.SerializationSubscribe("fbquest", OnSerialize, OnDeserialize);
	}

	private void OnDeserialize(Player player, JsonObject jsonObject)
	{
		questStage = jsonObject.Get("questStage", 0);
	}

	private JsonObject OnSerialize(Player player)
	{
		JsonObject jsonObject = new JsonObject();
		jsonObject["questStage"] = questStage;
		return jsonObject;
	}

	public void FBButtonPressed(int FBType)
	{
		if (FBType <= questStage)
		{
			return;
		}
		if (FBType == 1 && questStage == 0)
		{
			if (SocialManager.facebookLoggedIn)
			{
				questStage = 1;
				Load();
			}
			else
			{
				SocialManager.FacebookLogin(Load);
			}
		}
		else if (FBType == 2 && questStage == 1)
		{
			questStage = 2;
			SocialManager.OpenGroupFBApp();
			Load();
		}
		else if (FBType == 3 && questStage == 2)
		{
			List<SocialManager.SocialData> list = SocialManager.friends.FindAll((SocialManager.SocialData x) => !x.isBot);
			if (list.Count >= fbQuests[FBType - 1].Parameters[0].Value)
			{
				questStage = 3;
				Load();
			}
			else
			{
				SocialManager.AppRequest();
				Close();
			}
		}
	}

	private string GetQuestName(int FBType)
	{
		if (fbQuests[FBType - 1].Parameters.Length == 0)
		{
			return fbQuests[FBType - 1].Tag.Localize();
		}
		string text = fbQuests[FBType - 1].Tag.Localize();
		for (int i = 0; i < fbQuests[FBType - 1].Parameters.Length; i++)
		{
			text = text.Replace("{" + i + "}", fbQuests[FBType - 1].Parameters[i].Value.ToString());
		}
		return text;
	}

	public void Load()
	{
		for (int i = 0; i < buttons.Length; i++)
		{
			buttons[i].Init(onClick, fbQuests[i].gemReward, GetQuestName(i + 1));
		}
	}

	public override void OnOpen()
	{
		CloseButton.onClick.AddListener(base.Close);
		infoButton.onClick.AddListener(delegate
		{
			SetHintVisible(!infoHint.activeSelf);
		});
		Load();
		UpdateBanners(true);
		if (banners == null || myFile == null)
		{
			bannerButton.gameObject.SetActive(false);
		}
		base.OnOpen();
	}

	public override void OnClose()
	{
		CloseButton.onClick.RemoveAllListeners();
		infoButton.onClick.RemoveAllListeners();
		infoHint.SetActive(false);
		base.OnClose();
	}

	private void SetHintVisible(bool _visible)
	{
		infoHint.SetActive(_visible);
	}
}
