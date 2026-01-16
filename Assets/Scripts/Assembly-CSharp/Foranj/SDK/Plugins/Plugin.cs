using Foranj.SDK.Config;
using UnityEngine;

namespace Foranj.SDK.Plugins
{
	public class Plugin : MonoBehaviour
	{
		[SerializeField]
		[BitMask(typeof(PlatformTypes))]
		private PlatformTypes platforms;

		private void Awake()
		{
			int num = (int)platforms;
			int platform = (int)BundleManager.platform;
			if ((num & platform) <= 0)
			{
				base.gameObject.SetActive(false);
				Object.Destroy(base.gameObject);
			}
		}
	}
}
