using System;
using Foranj.SDK.Config;
using Foranj.SDK.GUI;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.UI;

public class UIVoteInterface : WindowBase
{
	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Button noButton;

	[SerializeField]
	private Button voteButton;

	private event Action onClose;

	public override void OnOpen()
	{
		closeButton.onClick.AddListener(delegate
		{
			this.onClose = null;
			Close();
		});
		noButton.onClick.AddListener(MakeReport);
		voteButton.onClick.AddListener(delegate
		{
			Close();
		});
		UITutorialInterface.onTutorialOpen = (Action<WindowBase>)Delegate.Combine(UITutorialInterface.onTutorialOpen, new Action<WindowBase>(OnTutorialOpen));
	}

	private void OnTutorialOpen(WindowBase obj)
	{
		this.onClose = null;
		Close();
	}

	public override void OnClose()
	{
		this.onClose.Execute();
		this.onClose = null;
		UITutorialInterface.onTutorialOpen = (Action<WindowBase>)Delegate.Remove(UITutorialInterface.onTutorialOpen, new Action<WindowBase>(OnTutorialOpen));
		closeButton.onClick.RemoveAllListeners();
		voteButton.onClick.RemoveAllListeners();
		noButton.onClick.RemoveAllListeners();
	}

	private void MakeReport()
	{
		UISettingsInterface.Help();
	}

	public void LoadData(Action Vote)
	{
		Open();
		this.onClose = delegate
		{
			Vote();
			NativeTools.OpenURL(BundleManager.AppLink());
		};
	}

	public static void Show(Action Vote)
	{
		if (!QuestActions.IsCutsceneActive())
		{
			GUIManager.Instance.GetWindow<UIVoteInterface>().LoadData(Vote);
		}
	}
}
