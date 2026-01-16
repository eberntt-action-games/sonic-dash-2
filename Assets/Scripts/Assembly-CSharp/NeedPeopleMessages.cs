using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class NeedPeopleMessages : WindowBase
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Button okButton;

	[SerializeField]
	private Text titleText;

	[SerializeField]
	private Text desText;

	[SerializeField]
	private Image peopleImage;

	[SerializeField]
	private Image houseImage;

	[SerializeField]
	private Sprite[] houseSprite = new Sprite[2];

	private const string MaxPeopleTitleLocale = "maxPeopleLocale";

	private const string MaxPeopleTextLocale = "maxPeopleTextLocale";

	private const string WorkPeopleTitleLocale = "workPeopleLocale";

	private const string WorkPeopleTextLocale = "workPeopleTextLocale";

	public static NeedPeopleMessages Instance { get; set; }

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
	}

	public void InitWork()
	{
		ShopWindow.Show(EntityCategory.House);
		Open();
		titleText.text = Language.Get("workPeopleLocale");
		desText.text = Language.Get("workPeopleTextLocale");
		peopleImage.sprite = ShopWindow.GetPriceSprite(SpritesEnum.People);
		houseImage.sprite = houseSprite[1];
	}

	public void InitMax()
	{
		ShopWindow.Show(EntityCategory.Administration);
		Open();
		titleText.text = Language.Get("maxPeopleLocale");
		desText.text = Language.Get("maxPeopleTextLocale");
		peopleImage.sprite = ShopWindow.GetPriceSprite(SpritesEnum.MaxPeople);
		houseImage.sprite = houseSprite[0];
	}

	public void Show(bool max)
	{
		WindowBase.Close<ShopWindow>();
		if (max)
		{
			UIMainInterface.MainInterface.WaitCloseWindows(InitMax, 0.5f);
		}
		else
		{
			UIMainInterface.MainInterface.WaitCloseWindows(InitWork, 0.5f);
		}
	}

	public override void OnOpen()
	{
		okButton.onClick.AddListener(delegate
		{
			Close();
		});
		closeButton.onClick.AddListener(delegate
		{
			Close();
		});
		base.OnOpen();
	}

	public override void OnClose()
	{
		okButton.onClick.RemoveAllListeners();
		closeButton.onClick.RemoveAllListeners();
		base.OnClose();
	}
}
