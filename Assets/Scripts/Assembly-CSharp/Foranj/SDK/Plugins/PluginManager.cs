using UnityEngine;

namespace Foranj.SDK.Plugins
{
	public class PluginManager : MonoBehaviour
	{
		private void Awake()
		{
			for (int num = base.transform.childCount - 1; num >= 0; num--)
			{
				base.transform.GetChild(num).gameObject.SetActive(false);
			}
			Player.OnAfterLoaded += OnAfterLoaded;
		}

		private void OnAfterLoaded(Player pPlayer, bool isFirst)
		{
			Player.OnAfterLoaded -= OnAfterLoaded;
			for (int num = base.transform.childCount - 1; num >= 0; num--)
			{
				base.transform.GetChild(num).gameObject.SetActive(true);
			}
		}
	}
}
