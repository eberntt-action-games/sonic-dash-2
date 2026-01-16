using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.SocialPlatforms;
using UnityEngine;
using UnityEngine.UI;

public class UILevelUpInterface : WindowBase
{
	[SerializeField]
	private Button fbButton;

	[SerializeField]
	private CheckBoxButton checkBoxButton;

	[SerializeField]
	private GroupLayoutPool newItemPanel;

	[SerializeField]
	private Text levelText;

	[SerializeField]
	private GroupLayoutPool rewardItems;

	[SerializeField]
	private Button rewardButton;

	private static int _currentLevel;

	protected override void Awake()
	{
		base.Awake();
		fbButton.onClick.AddListener(delegate
		{
			SocialManager.FacebookLogin(AdjustFacebookButton);
		});
		rewardButton.onClick.AddListener(delegate
		{
			Close();
		});
	}

	private void AdjustFacebookButton()
	{
		bool facebookLoggedIn = SocialManager.facebookLoggedIn;
		fbButton.transform.parent.gameObject.SetActive(!facebookLoggedIn);
		checkBoxButton.transform.parent.gameObject.SetActive(facebookLoggedIn);
		checkBoxButton.Active = facebookLoggedIn;
	}

	private void OnEnable()
	{
		GameCamera.Allow(this, GameCamera.Restrictions.None, null, new GameObject[1] { base.gameObject });
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		GameCamera.Disallow(this);
	}

	private void Init()
	{
		_currentLevel = Player.Current.level;
		rewardItems.Clear();
		List<Item> reward = PlayerExperience.instance.levels[Player.Current.level - 1].reward;
		int num = 0;
		foreach (Item item in reward)
		{
			if ((int)item.Count > 0)
			{
				ItemPrefab component = rewardItems.getElement(num, true).GetComponent<ItemPrefab>();
				component.Init(item.id, "x" + item.Count);
				num++;
			}
		}
		if (Player.FBAvailible)
		{
			AdjustFacebookButton();
		}
		else
		{
			fbButton.transform.parent.gameObject.SetActive(false);
			checkBoxButton.transform.parent.gameObject.SetActive(false);
		}
		EntityDatabase.NewsReport news = EntityDatabase.GetNews(_currentLevel);
		List<EntityData> newEntities = news.NewEntities;
		List<ItemData> newReceipes = news.NewReceipes;
		List<EntityDatabase.NewsReport.EntityCapacity> increasedCapacity = news.IncreasedCapacity;
		int num2 = 0;
		foreach (EntityData item2 in newEntities)
		{
			NewItemsPrefab component2 = newItemPanel.getElement(num2, true).GetComponent<NewItemsPrefab>();
			component2.InitEntity(item2.id);
			num2++;
		}
		foreach (EntityData item3 in news.Unlocked)
		{
			if (!(EntityDatabase.instance[item3.id].icon == null))
			{
				NewItemsPrefab component3 = newItemPanel.getElement(num2, true).GetComponent<NewItemsPrefab>();
				component3.InitEntity(item3.id);
				num2++;
			}
		}
		foreach (ItemData item4 in newReceipes)
		{
			if (item4.Category != ItemCategory.Currency && item4.Category != ItemCategory.None)
			{
				NewItemsPrefab component4 = newItemPanel.getElement(num2, true).GetComponent<NewItemsPrefab>();
				component4.InitItem(item4.id);
				num2++;
			}
		}
		foreach (EntityDatabase.NewsReport.EntityCapacity item5 in increasedCapacity)
		{
			NewItemsPrefab component5 = newItemPanel.getElement(num2, true).GetComponent<NewItemsPrefab>();
			component5.Init(item5.Entity.id, item5.Count);
			num2++;
		}
		if (levelText != null)
		{
			levelText.text = _currentLevel.ToString();
		}
	}

	public void ShareWithFriend()
	{
		if (Player.Current.level >= 4 && checkBoxButton.Active)
		{
			SocialManager.FacebookPostLevelUp(_currentLevel);
		}
	}

	public override void OnOpen()
	{
		Init();
	}

	public override void OnClose()
	{
		PlayerExperience.TakeReward();
		ShareWithFriend();
		newItemPanel.Clear();
	}
}
