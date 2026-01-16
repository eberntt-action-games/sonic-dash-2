using System.Collections;
using Foranj.SDK;
using Foranj.SDK.GUI;
using Foranj.SDK.SocialPlatforms;
using UnityEngine;

public class ProfileLoader : MonoBehaviour
{
	public StringLocale DialogTitle = "Cloud Save";

	[Header("Server check")]
	[Tooltip("Сообщение, показываемое когда на сервере найден более новый профиль. {0} - уровень игрока в профиле, {1} - Дата загрузки профиля")]
	public StringLocale LoadMessage = "There is a newer savegame in the Cloud.\n<color=#FFC923FF>Level {0}, {1}</color>\nDo you wish to preview it? Loading may take some time.";

	public StringLocale LoadConfirm = "Preview";

	public StringLocale LoadRefuse = "Cancel";

	public StringLocale LoadFailedMessage = "Failed to load profile. Try again later by reconnecting to Facebook.";

	public StringLocale LoadFailedOK = "OK.";

	[Header("Pereview Mode")]
	public StringLocale PreviewModeMessage = "Profile loaded in <color=#FFC923FF>Preview Mode</color>. Do you want to replace your current savegame with this profile?";

	public StringLocale PreviewModeReplace = "Replace";

	public StringLocale PreviewModeAskLater = "Wait";

	public StringLocale PreviewModeCancel = "Cancel";

	private int levelOnServer;

	private void Awake()
	{
		SocialManager.OnLogin += ReturnProfileInfo;
	}

	private void ReturnProfileInfo(bool _b)
	{
		if (_b)
		{
			Player.Current.CheckUploadedProfile(CheckProfileTime);
		}
	}

	private void CheckProfileTime(Player.CloudInfo _info)
	{
		if (_info != null && (Player.Current.IsNewProfile || _info.SaveTime > Player.Current.LastSave || _info.Level > Player.Current.level))
		{
			levelOnServer = _info.Level;
			UIDialog.ShowQueued(DialogTitle, string.Format(LoadMessage, _info.Level, _info.SaveTime.ToString("g")), new UIDialog.ButtonBlue(LoadConfirm, DoLoad), new UIDialog.ButtonRed(LoadRefuse, WindowBase.Close<UIDialog>, true));
		}
	}

	private void DoLoad()
	{
		Player.Current.StartCoroutine(loadingRoutine());
	}

	private IEnumerator loadingRoutine()
	{
		Player.Current.Save();
		Subscribe();
		yield return Player.Current.Load(Player.Current.UserId);
		if (!Player.Current.Loaded)
		{
			Unsubscribe();
			Player.Current.Load();
			Player.Current.CallTimeout(delegate
			{
				UIDialog.ShowQueued(DialogTitle, LoadFailedMessage, new UIDialog.ButtonDefault(LoadFailedOK, WindowBase.Close<UIDialog>, true));
			}, 3f);
		}
		else
		{
			yield return new WaitForSeconds(5f);
			ShowReplaceDialog();
		}
	}

	private void ShowReplaceDialog()
	{
		UIDialog.Show(DialogTitle, PreviewModeMessage, new UIDialog.ButtonBlue(PreviewModeReplace, DoReplace), new UIDialog.ButtonDefault(PreviewModeAskLater, RemindLater), new UIDialog.ButtonRed(PreviewModeCancel, DoRevert, true));
	}

	private void DoRevert()
	{
		Unsubscribe();
		Player.Current.Load();
	}

	private void RemindLater()
	{
		Player.Current.CallTimeout(ShowReplaceDialog, 15f);
	}

	private void DoReplace()
	{
		Unsubscribe();
		WindowBase.Close<UIDialog>();
		Player.Current.Save();
	}

	private void Subscribe()
	{
		Player.CanSave += DisabeSaves;
		Player.OnLoaded += OnLoaded;
	}

	private void Unsubscribe()
	{
		Player.CanSave -= DisabeSaves;
		Player.OnLoaded -= OnLoaded;
	}

	private void OnLoaded(Player _player, bool _b)
	{
		if (!_player.IsCurrent())
		{
			Unsubscribe();
		}
		else if (_player.level < levelOnServer && _player.level == 1)
		{
			_player.level = levelOnServer;
		}
	}

	private static void DisabeSaves(ref bool _canSave)
	{
		_canSave = false;
	}
}
