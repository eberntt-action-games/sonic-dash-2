using Foranj.SDK.Plugins;
using UnityEngine.EventSystems;

public class TapJoyButton : EnhancedButton
{
	public override void OnPointerUp(PointerEventData eventData)
	{
		base.OnPointerUp(eventData);
		TapjoyForanj.ShowOffers();
	}
}
