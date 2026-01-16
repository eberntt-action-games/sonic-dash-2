using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class UIMoveBuildingsInStorage : WindowBase
{
	[SerializeField]
	protected Button okButton;

	[SerializeField]
	protected Button noButton;

	[SerializeField]
	protected Text question;

	private new const string tag = "instorage_text";

	public static void Show(EntityBase entity)
	{
		GUIManager.Instance.GetWindow<UIMoveBuildingsInStorage>().Init(entity);
	}

	public virtual void Init(EntityBase entity)
	{
		Open();
		question.text = "instorage_text".Localize();
		okButton.onClick.AddListener(delegate
		{
			OkButtonClick(entity);
		});
	}

	public virtual void OkButtonClick(EntityBase entity)
	{
		Close();
		UIMainInterface.MainInterface.StartCoroutine(UIMainInterface.MainInterface.ResetObject());
		Player.Current.Entities.AddEntityInStorage(entity);
	}

	public override void OnClose()
	{
		noButton.onClick.RemoveAllListeners();
		okButton.onClick.RemoveAllListeners();
		question.gameObject.SetActive(false);
		base.OnClose();
	}

	public override void OnOpen()
	{
		question.gameObject.SetActive(true);
		noButton.onClick.AddListener(delegate
		{
			StartCoroutine(UIMainInterface.MainInterface.ResetObject(true));
			Close();
		});
		base.OnOpen();
	}
}
