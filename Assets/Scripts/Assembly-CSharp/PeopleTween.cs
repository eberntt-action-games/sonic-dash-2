using UnityEngine;

public class PeopleTween : MonoBehaviour
{
	private TweenColor tweenColor;

	private void Awake()
	{
		if (!tweenColor)
		{
			tweenColor = base.gameObject.AddComponent<TweenColor>();
		}
	}

	public void StartTween(Color color)
	{
	}
}
