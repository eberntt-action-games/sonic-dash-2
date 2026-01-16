using System.Collections.Generic;
using UnityEngine;

public class BubbleGroup : MonoBehaviour
{
	public Bubble[] bubbles;

	private Transform trans;

	public void Hide(float _time = 0f)
	{
		Bubbles.Hide(this, _time);
	}

	private void Awake()
	{
		trans = base.transform;
	}

	public List<T> GetBubbles<T>() where T : Bubble
	{
		List<T> list = new List<T>();
		for (int num = bubbles.Length - 1; num >= 0; num--)
		{
			T val = bubbles[num] as T;
			if (val != null)
			{
				list.Add(val);
			}
		}
		return list;
	}

	private void LateUpdate()
	{
		UpdateScale(GameCamera.instance.zoom);
	}

	private void UpdateScale(float _zoom)
	{
		_zoom = 0.8f + 1.4f * Mathf.Max(0f, _zoom);
		trans.localScale = Vector3.Scale(new Vector3(_zoom, _zoom, _zoom), trans.parent.lossyScale.Sign());
	}
}
