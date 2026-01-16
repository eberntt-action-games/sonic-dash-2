using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class QuestLine : GUIItem
{
	[SerializeField]
	private Image itemImage;

	[SerializeField]
	private Text itemProgress;

	[SerializeField]
	private Text itemDescription;

	public Button infoButton;

	[SerializeField]
	private Image okImage;

	public QuestActions.Objective Objective;

	internal void Init(QuestActions.Objective obj)
	{
		Objective = obj;
		itemImage.sprite = obj.Icon;
		itemImage.color = ((!(itemImage.sprite == null)) ? Color.white : new Color(0f, 0f, 0f, 0f));
		itemDescription.text = obj.Text;
		infoButton.onClick.RemoveAllListeners();
		itemProgress.enabled = obj.MaxProgress > 1;
		itemProgress.text = obj.Progress + " / " + obj.MaxProgress;
		if (obj.IsComplete)
		{
			okImage.enabled = true;
			infoButton.gameObject.SetActive(false);
			return;
		}
		okImage.enabled = false;
		infoButton.gameObject.SetActive(true);
		infoButton.onClick.AddListener(delegate
		{
			GUIManager.Instance.CloseAllWindows();
			obj.Show();
		});
	}
}
