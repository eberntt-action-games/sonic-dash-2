using Foranj.SDK;
using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class UIHintInterface : WindowBase
{
	[SerializeField]
	protected Text titleText;

	[SerializeField]
	private RectTransform hintTransform;

	[SerializeField]
	private Transform hintBG;

	[SerializeField]
	private Text currentCountText;

	[SerializeField]
	private Text maxCountText;

	[SerializeField]
	private Text attentionText;

	[SerializeField]
	private SpriteToggle attentionImage;

	public static UIHintInterface Instance;

	protected override void Awake()
	{
		Instance = this;
		base.Awake();
	}

	public void Init()
	{
		if (Player.Current == null)
		{
			Debug.LogError("Player.Current");
			Close();
			return;
		}
		if (CityBillboard.Instance != null)
		{
			titleText.text = CityBillboard.Instance.CityName;
			titleText.enabled = true;
		}
		else
		{
			titleText.enabled = false;
		}
		int num = Player.Current.Population.Value + Population.IncompletePopulationInfo.Value;
		int limit = Player.Current.Population.Limit;
		currentCountText.text = num.ToString();
		maxCountText.text = limit.ToString();
		bool flag = num >= limit;
		attentionImage.Active = flag;
		attentionText.text = ((!flag) ? Language.Get("default_text_people") : Language.Get("attention_text_people"));
	}

	public override void OnOpen()
	{
		Init();
	}
}
