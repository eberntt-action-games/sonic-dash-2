using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GraphicRaycasterEx : GraphicRaycaster
{
	public static event Action<List<RaycastResult>, PointerEventData> OnRaycast;

	public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
	{
		base.Raycast(eventData, resultAppendList);
		bool flag = false;
		if (resultAppendList.Count > 0)
		{
			GraphicRaycasterEx.OnRaycast.Execute(resultAppendList, eventData);
			if (resultAppendList.Count == 0)
			{
				flag = true;
			}
		}
		if (flag)
		{
			resultAppendList.Clear();
			resultAppendList.Add(new RaycastResult
			{
				gameObject = GameCamera.instance.gameObject,
				module = this
			});
		}
	}
}
