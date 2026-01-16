using UnityEngine;

public static class LayersManager
{
	public static int clickableLayer { get; private set; }

	public static int areaLayer { get; private set; }

	public static int clickerLayer { get; private set; }

	public static LayerMask clickable
	{
		get
		{
			return 1 << clickableLayer;
		}
	}

	public static LayerMask clicker
	{
		get
		{
			return 1 << clickerLayer;
		}
	}

	public static LayerMask area
	{
		get
		{
			return 1 << areaLayer;
		}
	}

	static LayersManager()
	{
		clickableLayer = LayerMask.NameToLayer("Clickable");
		clickerLayer = LayerMask.NameToLayer("Clicker");
		areaLayer = LayerMask.NameToLayer("Area");
	}

	public static bool IsInLayerMask(GameObject obj, LayerMask mask)
	{
		if (obj == null)
		{
			return false;
		}
		return (mask.value & (1 << obj.layer)) > 0;
	}
}
