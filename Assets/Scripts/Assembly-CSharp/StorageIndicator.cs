using Foranj.SDK;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.EventSystems;

public class StorageIndicator : ResourceIndicator, IPointerClickHandler, IEventSystemHandler
{
	public string StorageTag = string.Empty;

	private PlayerItems.Storage targetStorage;

	private Coroutine closeTimeoutRoutine;

	private void Awake()
	{
		PlayerItems.Storage.OnStorageUpdate += OnStorageUpdate;
		Player.OnLoaded += OnPlayerLoaded;
		if (Player.Current.Loaded)
		{
			OnPlayerLoaded(Player.Current, false);
		}
		if (expSlider != null)
		{
			expSlider.SetWithoutAnimation(0, 0);
		}
	}

	public void Init(string _tag)
	{
		StorageTag = _tag;
		if (Player.Current.Loaded)
		{
			OnPlayerLoaded(Player.Current, false);
		}
	}

	private void OnDestroy()
	{
		PlayerItems.Storage.OnStorageUpdate -= OnStorageUpdate;
		Player.OnLoaded -= OnPlayerLoaded;
	}

	private void OnPlayerLoaded(Player _player, bool _b)
	{
		if (_player.IsCurrent())
		{
			targetStorage = _player.Items.GetStorage(StorageTag);
			if (icon.sprite == null)
			{
				icon.sprite = targetStorage.StorageIcon;
			}
			OnStorageUpdate(targetStorage, null);
		}
	}

	private void OnStorageUpdate(PlayerItems.Storage _storage, GameObject _object)
	{
		if (_storage == targetStorage && expSlider != null)
		{
			expSlider.SetWithoutAnimation(_storage.CurrentAmount, _storage.Size);
		}
	}

	public override void AnimationStart()
	{
		if (closeTimeoutRoutine != null)
		{
			StopCoroutine(closeTimeoutRoutine);
			closeTimeoutRoutine = null;
		}
		IconEnable(true);
	}

	public override void AnimationEnd()
	{
		if (closeTimeoutRoutine != null)
		{
			StopCoroutine(closeTimeoutRoutine);
			closeTimeoutRoutine = null;
		}
		Pulse();
		closeTimeoutRoutine = this.CallTimeout(delegate
		{
			IconEnable(false);
		}, 2.5f);
	}

	public override void SetTargetValue(int targetValue, int stepsCount)
	{
		if (targetStorage != null)
		{
			base.SetTargetValue(targetStorage.CurrentAmount, stepsCount);
		}
	}

	protected override void SetValue(int value)
	{
		base.SetValue(targetStorage.CurrentAmount);
	}

	public override void Pulse()
	{
		IconEnable(true);
		base.Pulse();
	}

	public override void ColorTweenerOnFinished()
	{
		base.ColorTweenerOnFinished();
		IconEnable(false);
	}

	public override void FinalPulse()
	{
		IconEnable(true);
		FinalPulse(0.8f);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (targetStorage != null)
		{
			UINewStorage.Show(targetStorage);
		}
	}
}
