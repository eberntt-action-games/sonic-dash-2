using Foranj.SDK;
using Foranj.SDK.Items;
using UnityEngine;

public class Storage : MonoBehaviour
{
	public GameObject Slider;

	private Vector3 startPosition;

	private Vector3 maxSize;

	public string StorageTag = string.Empty;

	private PlayerItems.Storage TargetStorage;

	private void Awake()
	{
		Player.Current.Items.ItemUpdatedEventEnd += Items_ItemUpdatedEventEnd;
		startPosition = Slider.transform.localPosition;
		maxSize = Slider.transform.localScale;
		RefreshSlider();
		TargetStorage = Player.Current.Items.GetStorage(StorageTag);
	}

	private void OnDestroy()
	{
		Player.Current.Items.ItemUpdatedEventEnd -= Items_ItemUpdatedEventEnd;
	}

	private void Items_ItemUpdatedEventEnd(int pId, int pCount, GameObject _object, DisplayType _type, bool _isFirstTime)
	{
		RefreshSlider();
	}

	private void RefreshSlider()
	{
		float num = (float)TargetStorage.CurrentAmount / (float)TargetStorage.Size;
		Slider.transform.localScale = new Vector3(Slider.transform.localScale.x, num * maxSize.y, Slider.transform.localScale.z);
		Slider.transform.localPosition = new Vector3(Slider.transform.localPosition.x, num * startPosition.y, Slider.transform.localPosition.z);
	}
}
