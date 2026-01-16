using UnityEngine;

public class UnitMoveTester : MonoBehaviour
{
	private Unit unit;

	private void Awake()
	{
		unit = GetComponent<Unit>();
	}

	private void OnEnable()
	{
		if (unit != null)
		{
			GameCamera.OnEmptyClick += EmptyTap;
		}
	}

	private void OnDisable()
	{
		if (unit != null)
		{
			GameCamera.OnEmptyClick -= EmptyTap;
		}
	}

	private void EmptyTap()
	{
		Vector3 point = GameCamera.instance.ScreenPointToNavCoord();
		unit.Move(point);
	}
}
