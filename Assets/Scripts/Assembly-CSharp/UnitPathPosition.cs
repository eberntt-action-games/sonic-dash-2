using UnityEngine;

public class UnitPathPosition : MonoBehaviour
{
	[Tooltip("Размер области")]
	public Vector2 Size = new Vector3(1f, 1f);

	[Tooltip("Приблизительное время, в течении которого моб будет стоять на точке")]
	public FloatPair Wait = new FloatPair(2f, 4.5f);

	[Range(0f, 100f)]
	[Tooltip("Шанс на использование анимаций из списка области")]
	public byte StateChance;

	[Tooltip("Список возможных анимаций")]
	public UnitAppearance.AnimationState[] States = new UnitAppearance.AnimationState[0];

	public bool IsOccupied { get; set; }

	public Vector3 Center
	{
		get
		{
			return base.transform.position;
		}
	}

	public Vector3 GetRandomPoint(bool _local = false, Transform _target = null)
	{
		Vector3 point = new Vector3((Random.value - 0.5f) * Size.x, 0f, (Random.value - 0.5f) * Size.y);
		return GetPoint(point, _local, _target);
	}

	public Vector3 GetPoint(Vector3 _point, bool _local = false, Transform _target = null)
	{
		if (_local && _target == null)
		{
			return _point;
		}
		_point = base.transform.TransformPoint(_point);
		if (!_local)
		{
			return _point;
		}
		return _target.InverseTransformPoint(_point);
	}

	private void OnDrawGizmosSelected()
	{
		float num = Size.x * 0.5f;
		float num2 = Size.y * 0.5f;
		Vector3 point = GetPoint(new Vector3(0f - num, 0f, 0f - num2));
		Vector3 point2 = GetPoint(new Vector3(num, 0f, 0f - num2));
		Vector3 point3 = GetPoint(new Vector3(num, 0f, num2));
		Vector3 point4 = GetPoint(new Vector3(0f - num, 0f, num2));
		Gizmos.DrawLine(point, point2);
		Gizmos.DrawLine(point2, point3);
		Gizmos.DrawLine(point3, point4);
		Gizmos.DrawLine(point4, point);
	}
}
