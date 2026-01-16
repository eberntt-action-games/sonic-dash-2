using Candlelight;
using UnityEngine;

public class DepthOffset : MonoBehaviour
{
	[Header("1 - значит один юнит ОТ камеры. -1 - один юнит К камере.")]
	public float Value = 1f;

	[SerializeField]
	[PropertyBackingField(typeof(DepthOffset), new object[] { "Apply" })]
	private bool apply;

	public bool Apply
	{
		get
		{
			return false;
		}
		set
		{
			if (value)
			{
				base.transform.Translate(Camera.main.transform.forward * Value, Space.World);
			}
		}
	}
}
