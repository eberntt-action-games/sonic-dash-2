using System.Collections.Generic;
using Foranj.SDK.Items;
using UnityEngine;

public abstract class AreaInfoController : MonoBehaviour
{
	public abstract bool GetAreaUnlockable(Area _area);

	public abstract List<Item> GetAreaPrice(Area _area, List<Item> _customPrice);

	public abstract List<Item> GetAreaReward(Area _area, List<Item> _customReward);

	public abstract int GetAreaUnlockTime(Area _area, int _customTime);
}
