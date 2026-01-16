using UnityEngine;

public class ObjectParticle : MonoBehaviour
{
	public float Life;

	public Vector3 AngleSpeed;

	public Vector3 Speed;

	public Vector3 Gravity;

	public Vector3 Drag = Vector3.one;

	public bool UseBounce;

	public Vector3 BounseKoef = new Vector3(0.9f, -0.5f, 0.9f);

	private SpriteRenderer[] Spr;

	private Transform Trans;

	private float Time;

	public float FloorLevel;

	private void Awake()
	{
		Spr = GetComponentsInChildren<SpriteRenderer>();
		Trans = base.transform;
		base.hideFlags = HideFlags.HideInHierarchy;
	}

	private void Start()
	{
		if (Trans.position.y < FloorLevel)
		{
			FloorLevel = Trans.position.y;
		}
	}

	private void Update()
	{
		Trans.localPosition += Speed * UnityEngine.Time.deltaTime;
		Trans.Rotate(AngleSpeed * UnityEngine.Time.deltaTime);
		bool flag = false;
		Speed = Vector3.Scale(Speed + Gravity * UnityEngine.Time.deltaTime, Drag);
		if (UseBounce && Trans.localPosition.y <= FloorLevel && Speed.y < 0f)
		{
			flag = true;
			Trans.localPosition = Trans.localPosition.SetY(-0.005f + FloorLevel);
			Speed = Vector3.Scale(Speed, BounseKoef);
		}
		for (int num = Spr.Length - 1; num >= 0; num--)
		{
			Spr[num].color = new Color(1f, 1f, 1f, 4f - 4f * Time / Life);
		}
		if (Life > 0f)
		{
			if (Time > Life)
			{
				Object.Destroy(base.gameObject);
			}
			Time += UnityEngine.Time.deltaTime;
		}
		else if (flag && Speed.sqrMagnitude < 0.01f)
		{
			Object.Destroy(this);
		}
	}
}
