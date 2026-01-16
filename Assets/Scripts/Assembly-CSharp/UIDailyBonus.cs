using System.Collections;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.UI;

public class UIDailyBonus : WindowBase
{
	public struct Bonus
	{
		public int Coins;

		public int Gems;

		public Bonus(int _coins, int _gems)
		{
			Coins = _coins;
			Gems = _gems;
		}
	}

	[SerializeField]
	private GUIList daysList;

	[SerializeField]
	private Button takeButton;

	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private StringLocale messageTake = "daily_text";

	[SerializeField]
	private StringLocale messageComplete = "daily_text_complete";

	[SerializeField]
	private Text descriptionText;

	private EntityDaily entityDaily;

	public static UIDailyBonus Instance;

	protected override void Awake()
	{
		Instance = this;
		takeButton.onClick.AddListener(base.Close);
		closeButton.onClick.AddListener(base.Close);
		base.Awake();
	}

	public override bool Open(EntityBase _entity)
	{
		EntityDaily entityDaily = _entity as EntityDaily;
		if (entityDaily == null)
		{
			return false;
		}
		if (_entity.Player.level < entityDaily.LevelRequired)
		{
			SoaringText.instance.Init(entityDaily.LevelRequired, 1f);
			return false;
		}
		if (entityDaily.QuestRequired >= 0 && !_entity.Player.Quests.IsPlayingOrComplete(QuestDatabase.Instance[entityDaily.QuestRequired]))
		{
			return false;
		}
		this.entityDaily = entityDaily;
		if (!Open())
		{
			this.entityDaily = null;
			return false;
		}
		return true;
	}

	public override void OnOpen()
	{
		if (entityDaily == null)
		{
			entityDaily = Player.Current.Entities.GetEntity<EntityDaily>();
		}
		if (entityDaily == null)
		{
			Close();
			return;
		}
		takeButton.onClick.AddListener(base.Close);
		LoadData();
		descriptionText.text = ((!entityDaily.IsCollected) ? messageTake : messageComplete);
		takeButton.transform.parent.gameObject.SetActive(!entityDaily.IsCollected);
		closeButton.gameObject.SetActive(entityDaily.IsCollected);
	}

	public override void OnClose()
	{
		daysList.Clear();
		if (!entityDaily.IsCollected)
		{
			GameCamera.instance.Zoom(GameCamera.ZoomLevel.Close);
			GameCamera.instance.Follow(entityDaily.ViewObjectTransform);
		}
		CollectAll();
		entityDaily = null;
	}

	private void LoadData()
	{
		Item[] bonusList = entityDaily.BonusList;
		StopAllCoroutines();
		StartCoroutine(LoadDays(bonusList));
	}

	private IEnumerator LoadDays(Item[] _rewards)
	{
		if (entityDaily == null)
		{
			Debug.LogError("EntityDaily is null");
			Close();
			yield break;
		}
		int bonusPosition = entityDaily.BonusPosition;
		yield return new WaitForSeconds(0.01f);
		for (int i = 0; i < _rewards.Length; i++)
		{
			DayItemPrefab dayItemPrefab = (DayItemPrefab)daysList.getElement(i);
			dayItemPrefab.Init(_rewards[i], i, bonusPosition, i == _rewards.Length - 1);
		}
		yield return null;
	}

	private void CollectAll()
	{
		entityDaily.DoCollect();
	}
}
