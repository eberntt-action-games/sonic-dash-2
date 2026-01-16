using UnityEngine;

[ExecuteInEditMode]
public class FoamController : MonoBehaviour
{
	public float amplitude = 1f;

	public float speed = 1f;

	public float offset;

	public Foam[] myFoams;

	private float currenMove;

	private float prevMove;

	private bool toCoast;

	private Vector3 pos;

	private void UpdateWaves()
	{
		prevMove = currenMove;
		currenMove = amplitude * Mathf.Sin(Time.time * speed + offset) - amplitude;
		toCoast = prevMove <= currenMove;
		for (int i = 0; i < myFoams.Length; i++)
		{
			if (myFoams[i].sprite.isVisible)
			{
				if (toCoast)
				{
					myFoams[i].gameObject.transform.localPosition = new Vector3(0f, currenMove, 0f);
					myFoams[i].gameObject.transform.localScale = new Vector3(myFoams[i].Start_S_X - currenMove * 0.3f, 1f - currenMove * 0.5f, 1f);
				}
				else
				{
					myFoams[i].gameObject.transform.localPosition = new Vector3(0f, currenMove * 0.1f, 0f);
					myFoams[i].gameObject.transform.localScale = new Vector3(myFoams[i].gameObject.transform.localScale.x, 1f - currenMove, 1f);
				}
				myFoams[i].Alpha = amplitude * 2f + currenMove;
			}
		}
	}

	private void Update()
	{
		UpdateWaves();
	}
}
