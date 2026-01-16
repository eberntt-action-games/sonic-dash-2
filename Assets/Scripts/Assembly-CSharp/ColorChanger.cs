using UnityEngine;
using UnityEngine.UI;

public class ColorChanger : MonoBehaviour
{
	public Color[] Colors;

	public int timer;

	private float tm;

	public Image image;

	public Animation animation;

	private int cno;

	private float tm2;

	private void Update()
	{
		tm -= Time.deltaTime;
		if (tm < 0f)
		{
			tm = timer;
			if (++cno >= Colors.Length)
			{
				cno = 0;
			}
			image.color = Colors[cno];
		}
		tm2 -= Time.deltaTime;
		if (tm2 < 0f)
		{
			tm2 = Random.Range(5, 30);
			animation.Play();
		}
	}
}
