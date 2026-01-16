using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Quests;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UIRoulette : WindowBase
{
	private enum RouletteState
	{
		roll = 0,
		rolling = 1,
		getprize = 2
	}

	[Header("Барабан")]
	[SerializeField]
	[Tooltip("Список секторов")]
	private UIRouletteSector[] sectors;

	[SerializeField]
	[Tooltip("Барабан")]
	[FormerlySerializedAs("rollerCircle")]
	private Rigidbody2D rouletteBody;

	[SerializeField]
	[Tooltip("Крепление барабана")]
	[FormerlySerializedAs("joy")]
	private HingeJoint2D rouletteJoint;

	[SerializeField]
	[Tooltip("Кончик стрелки для определения сектора")]
	[FormerlySerializedAs("detector")]
	private RectTransform rouletteDetector;

	[Header("Лампочки")]
	[SerializeField]
	[Tooltip("Префаб лампочки для анимации")]
	private Image pointImage;

	[SerializeField]
	[Tooltip("Спрайты лампочек для анимации")]
	[FormerlySerializedAs("colors")]
	private Sprite[] pointSprites;

	[Header("Кнопки")]
	[SerializeField]
	[Tooltip("Кнопка вращения/сбора награды")]
	private Button rollButton;

	[SerializeField]
	[Tooltip("Текст кнопка вращения/сбора награды")]
	[FormerlySerializedAs("extraBtnText")]
	private UILocale rollLocale;

	[SerializeField]
	[Tooltip("Кнопка закрытия окна")]
	private Button closeButton;

	[Header("Цена прокрутки")]
	[Tooltip("Стоимость кручения")]
	public Item Price;

	[SerializeField]
	[Tooltip("Иконка предмета для оплаты")]
	private ClickableItemPrefab priceItem;

	[Header("Награда")]
	[SerializeField]
	[Tooltip("Генератор наград")]
	private TaskData rewardGenerator;

	[SerializeField]
	[Tooltip("Иконка текущуй награды")]
	private Image rewardIcon;

	[SerializeField]
	[Tooltip("Размер текущей награды")]
	private Text rewardCount;

	public static bool rolling;

	private Item[] currentPrizes;

	private Item currentReward;

	private int _currentSector = -1;

	private float sectorSize;

	private Coroutine animationRoutine;

	private Image[] pointImages;

	private Coroutine initRoutine;

	private Coroutine rollRoutine;

	public bool isFree { get; set; }

	private int currentSector
	{
		get
		{
			return _currentSector;
		}
		set
		{
			if (_currentSector != value)
			{
				_currentSector = value;
				UIRouletteSector.CurrentlySelected = sectors[value];
			}
		}
	}

	private RouletteState State
	{
		get
		{
			if (currentReward != null)
			{
				return RouletteState.getprize;
			}
			return (rollRoutine != null) ? RouletteState.rolling : RouletteState.roll;
		}
	}

	public static event Action OnRolled;

	protected override void Awake()
	{
		base.Awake();
		closeButton.onClick.AddListener(delegate
		{
			Close();
		});
		rollButton.onClick.AddListener(DoRoll);
		InitRouletteMath();
		CreateLights();
		PlayerData.SerializationSubscribe("rlt", OnSerialize, OnDeserialize);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		rolling = false;
		RefreshPrizes();
		RefreshPrice();
		if (currentReward == null)
		{
			SetRollAngle(UnityEngine.Random.Range(0, sectors.Length));
		}
		else
		{
			SetRollAngle(sectors.IndexOf((UIRouletteSector _t) => Item.IsIdentical(_t.myItem, currentReward)));
		}
		this.StartCoroutine(AnimationRoutine(), ref animationRoutine);
	}

	public override void OnClose()
	{
		base.OnClose();
		this.StopCoroutine(ref rollRoutine);
		this.StopCoroutine(ref animationRoutine);
		this.StopCoroutine(ref initRoutine);
		rouletteBody.angularVelocity = 0f;
		rouletteJoint.useMotor = false;
		rolling = false;
	}

	protected override bool TryClose()
	{
		return !rolling;
	}

	private bool ChoosePrizes(ref Item[] _prizes, bool _doReset = false)
	{
		bool result = false;
		if (_prizes == null || _doReset)
		{
			_prizes = new Item[sectors.Length];
		}
		else if (_prizes.Length != sectors.Length)
		{
			Array.Resize(ref _prizes, sectors.Length);
		}
		List<Item> list = new List<Item>(sectors.Length);
		for (int num = _prizes.Length - 1; num >= 0; num--)
		{
			if (!(_prizes[num] != null) || !(_prizes[num].Data != null))
			{
				if (list.Count == 0)
				{
					QuestInfo questInfo = rewardGenerator.Generate(null);
					if (questInfo.tasks.Count == 0)
					{
						Debug.LogError("Empty tasks generated for " + rewardGenerator.name);
						list.Add(new Item(ItemDatabase.instance.basicCurrency, 100));
					}
					else
					{
						foreach (QuestTask task in questInfo.tasks)
						{
							list.Add(task.Item);
						}
					}
				}
				int index = UnityEngine.Random.Range(0, list.Count);
				_prizes[num] = list[index];
				list.RemoveAt(index);
				result = true;
			}
		}
		currentReward = null;
		return result;
	}

	private void OnDeserialize(Player _player, JsonObject _data)
	{
		if (!_player.IsCurrent())
		{
			return;
		}
		JsonObject jsonObject = _data.Get<JsonObject>("r");
		currentReward = ((jsonObject == null) ? null : new Item(jsonObject));
		currentPrizes = null;
		if (!_player.IsDateChanged)
		{
			JsonArray jsonArray = _data.Get<JsonArray>("l");
			if (jsonArray != null)
			{
				currentPrizes = new Item[jsonArray.Count];
				for (int num = jsonArray.Count - 1; num >= 0; num--)
				{
					currentPrizes[num] = new Item((JsonObject)jsonArray[num]);
				}
				ChoosePrizes(ref currentPrizes);
			}
		}
		else
		{
			ChoosePrizes(ref currentPrizes, true);
		}
		isFree = _data == null || !_data.ContainsKey("free") || _data.Get("free", false);
		if (!isFree)
		{
			isFree = Player.Current.IsDateChanged;
		}
	}

	private JsonObject OnSerialize(Player _player)
	{
		if (!_player.IsCurrent() || currentPrizes == null)
		{
			return null;
		}
		if (_player.IsDateChangedNow)
		{
			ChoosePrizes(ref currentPrizes, true);
		}
		JsonObject jsonObject = new JsonObject();
		JsonArray jsonArray = new JsonArray(currentPrizes.Length);
		Item[] array = currentPrizes;
		foreach (Item item in array)
		{
			jsonArray.Add(item.Serialize());
		}
		jsonObject["l"] = jsonArray;
		if (currentReward != null)
		{
			jsonObject["r"] = currentReward.Serialize();
		}
		jsonObject["free"] = isFree;
		return jsonObject;
	}

	private float GetAngle(Vector2 _point1, Vector2 _point2)
	{
		float angle = GetAngle180(_point1, _point2);
		return (!(angle >= 0f)) ? (angle + 360f) : angle;
	}

	private float GetAngle180(Vector2 _point1, Vector2 _point2)
	{
		Vector2 vector = _point2 - _point1;
		return 57.29578f * Mathf.Atan2(vector.y, vector.x);
	}

	public void InitRouletteMath()
	{
		sectorSize = 360f / (float)sectors.Length;
	}

	public int GetCurrentSector()
	{
		Vector3 position = rouletteBody.transform.position;
		Vector3 position2 = rouletteDetector.position;
		float num = GetAngle(position, sectors[0].transform.position) + sectorSize * 0.5f;
		float angle = GetAngle(position, position2);
		int num2 = Mathf.RoundToInt((num - angle) / sectorSize);
		return ((num2 < 0) ? (sectors.Length + num2) : num2) % sectors.Length;
	}

	public float GetSectorAngle(int _sector)
	{
		_sector = ((_sector < 0) ? (sectors.Length + _sector) : _sector) % sectors.Length;
		float num = GetAngle(rouletteBody.transform.position, sectors[_sector].transform.position) + sectorSize * 0.5f;
		return (0f - num + rouletteBody.transform.eulerAngles.z) % 360f;
	}

	public Item GetCurrentItem()
	{
		UIRouletteSector uIRouletteSector = sectors.Get(GetCurrentSector());
		return (!(uIRouletteSector != null)) ? null : uIRouletteSector.myItem;
	}

	private void CreateLights()
	{
		float magnitude = pointImage.rectTransform.anchoredPosition.magnitude;
		pointImages = new Image[24];
		Image image = null;
		int num = 0;
		float num2 = (float)Math.PI / 16f;
		for (int num3 = 32; num3 >= 0; num3--)
		{
			if (num3 % 4 != 0)
			{
				image = ((!(image == null)) ? UnityEngine.Object.Instantiate(pointImage.gameObject).GetComponent<Image>() : pointImage);
				RectTransform rectTransform = image.rectTransform;
				rectTransform.SetParent(rouletteBody.transform, false);
				rectTransform.localScale = Vector3.one;
				rectTransform.anchoredPosition = new Vector2(Mathf.Sin(num2 * (float)num3) * magnitude, Mathf.Cos(num2 * (float)num3) * magnitude);
				pointImages[num++] = image;
			}
		}
	}

	private IEnumerator AnimationRoutine()
	{
		WaitForSeconds waiter = new WaitForSeconds(0.25f);
		int strt = 0;
		while (true)
		{
			for (int num = pointImages.Length - 1; num >= 0; num--)
			{
				pointImages[num].sprite = pointSprites[(strt + num) % pointSprites.Length];
			}
			int num2 = strt + 1;
			strt = num2 % 4;
			yield return waiter;
		}
	}

	private IEnumerator DoInitRoutine()
	{
		WaitForFixedUpdate fixedWait = new WaitForFixedUpdate();
		float time = 0f;
		while (time < 1f)
		{
			int newSector = GetCurrentSector();
			if (newSector != currentSector)
			{
				currentSector = newSector;
				RefreshReward();
			}
			for (int num = sectors.Length - 1; num >= 0; num--)
			{
				LookDown.Apply(sectors[num].icon.transform);
			}
			time += Time.fixedDeltaTime;
			yield return fixedWait;
		}
		initRoutine = null;
	}

	private void SetRollAngle(int _sector)
	{
		SetRollAngle(GetSectorAngle(_sector));
	}

	private void SetRollAngle(float _angle)
	{
		rouletteBody.MoveRotation(_angle);
		this.StartCoroutine(DoInitRoutine(), ref initRoutine);
	}

	private void RefreshReward()
	{
		rewardIcon.sprite = UIRouletteSector.CurrentlySelected.myItem.Data.icon;
		rewardCount.text = "x" + UIRouletteSector.CurrentlySelected.myItem.Count;
	}

	private void RefreshPrice()
	{
		priceItem.Init(Price.Data.icon);
		int num = Player.Current.Items.ItemCount(Price.id);
		if (State != RouletteState.roll)
		{
			num = Mathf.Max(0, num - (int)Price.Count);
		}
		if ((int)Price.Count == 1)
		{
			priceItem.Init(Price.Data, isFree ? Color.white : (((int)Price.Count > num) ? GUIItem.BadColor : GUIItem.GoodColor), (!isFree) ? num.ToString() : "free!");
		}
		else
		{
			priceItem.Init(Price.Data, isFree ? Color.white : (((int)Price.Count > num) ? GUIItem.BadColor : GUIItem.GoodColor), (!isFree) ? (num + "/" + Price.Count) : "free!");
		}
	}

	private void RefreshPrizes()
	{
		if (currentPrizes == null)
		{
			ChoosePrizes(ref currentPrizes, true);
		}
		for (int num = sectors.Length - 1; num >= 0; num--)
		{
			sectors[num].Init(currentPrizes[num]);
		}
		RefreshButton();
	}

	private void RefreshButton()
	{
		rollButton.gameObject.SetActive(State != RouletteState.rolling);
		if (rollButton.gameObject.activeSelf)
		{
			rollLocale.Localize("roulete_" + State);
		}
	}

	private void DoRoll()
	{
		if (rolling)
		{
			return;
		}
		switch (State)
		{
		case RouletteState.roll:
			if (!isFree && !Player.Current.Items.CanRemoveItem(Price))
			{
				List<Item> list = new List<Item>();
				list.Add(Price);
				Payment.PurchaseShortage(list, StatisticTag.PROMO, delegate
				{
					Open();
					DoRoll();
				}, null, base.gameObject);
				Close();
				return;
			}
			RefreshPrice();
			if (!rolling || rouletteBody.angularVelocity > 100f || rouletteBody.angularVelocity < -100f)
			{
				this.StartCoroutine(DoRollRoutine(), ref rollRoutine);
			}
			break;
		case RouletteState.getprize:
			TakeReward();
			Close();
			break;
		}
		RefreshButton();
		RefreshPrice();
	}

	private void StopRolling()
	{
		rolling = false;
		rouletteBody.angularVelocity = 0f;
		currentSector = GetCurrentSector();
		RefreshReward();
		currentReward = sectors[currentSector].myItem;
		RefreshButton();
		UIRoulette.OnRolled.Execute();
	}

	private bool TakeReward(bool _forced = false)
	{
		if (currentReward == null)
		{
			return false;
		}
		if (!isFree && !Player.Current.Items.CanRemoveItem(Price))
		{
			currentReward = null;
			if (base.IsOpened)
			{
				Close();
			}
			return false;
		}
		if (!isFree)
		{
			Player.Current.Items.RemoveItem(Price, base.gameObject, StatisticTag.PROMO);
		}
		if (currentReward != null)
		{
			AudioController.Play("RouletteTakeReward");
			Player.Current.Items.AddItem(currentReward, base.gameObject, StatisticTag.PROMO, ProcessMethod.Reject, DisplayType.Popup);
			currentReward = null;
		}
		isFree = false;
		ChoosePrizes(ref currentPrizes, true);
		RefreshPrice();
		return true;
	}

	private IEnumerator DoRollRoutine()
	{
		rolling = true;
		JointMotor2D motor = rouletteJoint.motor;
		motor.motorSpeed = UnityEngine.Random.Range(600f, 1300f);
		rouletteJoint.motor = motor;
		rouletteJoint.useMotor = true;
		float time = 1f;
		WaitForFixedUpdate fixedWait = new WaitForFixedUpdate();
		while (rolling)
		{
			int newSector = GetCurrentSector();
			if (newSector != currentSector)
			{
				currentSector = newSector;
				AudioObject audioObject = AudioController.Play("RouletteTick");
				if (audioObject != null)
				{
					audioObject.pitch *= Mathf.Clamp((400f + Mathf.Abs(rouletteBody.angularVelocity)) / 1000f, 0.9f, 1.3f);
				}
				RefreshReward();
			}
			if (time > 0f)
			{
				time -= Time.fixedDeltaTime;
				if (time <= 0f)
				{
					rouletteJoint.useMotor = false;
				}
			}
			else
			{
				float num = Mathf.Abs(rouletteBody.angularVelocity);
				if (num < 5f)
				{
					rouletteBody.angularVelocity *= 0.9f;
				}
				if (num <= 0.05f)
				{
					StopRolling();
					rollRoutine = null;
					yield break;
				}
			}
			yield return fixedWait;
		}
		rollRoutine = null;
	}
}
