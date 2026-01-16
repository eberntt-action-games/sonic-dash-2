using UnityEngine;

public class CoinsBubble : BubbleButton
{
	[SerializeField]
	private Animator animator;

	private Transform _shine;

	public void ShowShine()
	{
		if (_shine == null)
		{
			_shine = Object.Instantiate(Bubbles.GetShine());
			_shine.SetParent(base.transform);
			_shine.localPosition = Vector3.zero;
			_shine.localScale = Vector3.one;
			_shine.rotation = new Quaternion(0f, 0f, 0f, 0f);
		}
		else
		{
			_shine.gameObject.SetActive(true);
		}
	}
}
