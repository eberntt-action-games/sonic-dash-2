using UnityEngine;

public class Foam : MonoBehaviour
{
	public SpriteRenderer sprite;

	private float start_pos_y;

	private float start_scale_y;

	private float start_scale_x;

	public float Alpha
	{
		set
		{
			if (value > 0.6f)
			{
				value = 0.6f;
			}
			sprite.color = new Color(1f, 1f, 1f, value);
		}
	}

	public float Start_P_Y
	{
		get
		{
			return start_pos_y;
		}
	}

	public float Start_S_Y
	{
		get
		{
			return start_scale_y;
		}
	}

	public float Start_S_X
	{
		get
		{
			return start_scale_x;
		}
	}

	private void Start()
	{
		sprite = GetComponent<SpriteRenderer>();
		start_pos_y = base.transform.localPosition.y;
		start_scale_y = base.transform.localScale.y;
		start_scale_x = base.transform.localScale.x;
	}
}
