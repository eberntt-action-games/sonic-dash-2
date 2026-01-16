using UnityEngine;

public class Bubble : MonoBehaviour
{
	public BubbleGroup Owner { get; set; }

	public virtual void SetRotation(float _angleDegrees)
	{
	}
}
