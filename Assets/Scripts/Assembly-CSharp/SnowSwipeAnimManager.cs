using UnityEngine;
using UnityEngine.UI;

public class SnowSwipeAnimManager : MonoBehaviour
{
	[SerializeField]
	private Text storageCount;

	public void InitCount()
	{
		storageCount.text = "44/80";
	}

	public void IncrementCount()
	{
		storageCount.text = "45/80";
	}

	public void IncrementMultCount()
	{
		storageCount.text = "48/80";
	}
}
