using UnityEngine;

public abstract class AdsForanj : MonoBehaviour
{
	public delegate void onAdsShowComplete(bool isOk);

	protected static AdsForanj instance;

	[SerializeField]
	public int CoolDownTime = 14400;

	[SerializeField]
	public int poolSize = 3;

	public static bool RewardVideoReady()
	{
		return instance != null && instance.rewardVideoReady();
	}

	public static void ShowRewardVideo(onAdsShowComplete pOnAdsShowComplete)
	{
		instance.showRewardVideo(pOnAdsShowComplete);
	}

	protected abstract bool rewardVideoReady();

	protected abstract void showRewardVideo(onAdsShowComplete pOnAdsShowComplete);
}
