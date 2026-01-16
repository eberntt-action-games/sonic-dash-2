using UnityEngine;

public class PopOnEnable : MonoBehaviour
{
	public Transform TransformTarget;

	private void Reset()
	{
		TransformTarget = base.transform;
	}

	protected virtual void OnEnable()
	{
		if (TransformTarget == null)
		{
			TransformTarget = base.transform;
		}
		DoScaling(TransformTarget, 0.3f, Vector2.one * 0.2f, new Vector2(1.1f, 0.8f), new Vector2(0.95f, 1.1f), Vector2.one);
	}

	public static TweenScaleMulti DoScaling(Transform _target, float _time, params Vector2[] _sizes)
	{
		if (_target == null || _sizes == null)
		{
			return null;
		}
		Billboard componentInChildren = _target.GetComponentInChildren<Billboard>();
		bool flag;
		GameObject gameObject;
		Vector3 baseScale;
		if (componentInChildren != null)
		{
			flag = true;
			gameObject = componentInChildren.gameObject;
			baseScale = gameObject.transform.localScale.Abs();
		}
		else
		{
			flag = false;
			gameObject = _target.gameObject;
			baseScale = Vector3.one;
		}
		Vector3[] array = new Vector3[_sizes.Length];
		for (int num = _sizes.Length - 1; num >= 0; num--)
		{
			Vector2 vector = _sizes[num];
			array[num] = new Vector3(vector.x, vector.y, (!flag) ? vector.x : 1f);
		}
		return TweenScaleMulti.Begin(gameObject, _time, baseScale, array);
	}
}
