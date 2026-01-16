using UnityEngine;

public class MapObjectSettings : MonoBehaviour
{
	public bool Draggable = true;

	private MapObject target;

	private void Start()
	{
		target = GetComponent<MapObject>();
		if (target == null)
		{
			Debug.LogError("MapObject not found. Too bad");
			Object.Destroy(this);
		}
		else
		{
			target.Draggable = Draggable;
			Object.Destroy(this);
		}
	}
}
