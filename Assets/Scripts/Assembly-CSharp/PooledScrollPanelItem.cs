using UnityEngine;

public class PooledScrollPanelItem : MonoBehaviour, IPooledScrollPanelItem
{
	public virtual object Data { get; set; }

	GameObject IPooledScrollPanelItem.gameObject
	{
		get
		{
			return base.gameObject;
		}
	}

	Transform IPooledScrollPanelItem.transform
	{
		get
		{
			return base.transform;
		}
	}

	public virtual void OnShow()
	{
	}

	public virtual void OnHide()
	{
	}
}
