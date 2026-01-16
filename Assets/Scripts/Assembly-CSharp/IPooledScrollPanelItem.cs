using UnityEngine;

public interface IPooledScrollPanelItem
{
	object Data { get; set; }

	GameObject gameObject { get; }

	Transform transform { get; }

	void OnShow();

	void OnHide();
}
