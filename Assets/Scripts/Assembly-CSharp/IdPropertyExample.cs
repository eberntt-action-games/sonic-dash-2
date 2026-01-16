using UnityEngine;

public class IdPropertyExample : MonoBehaviour
{
	[Id(typeof(UnitDatabase))]
	public int id;

	private void Start()
	{
		MonoBehaviour.print(DataManager.units[id].name);
	}
}
