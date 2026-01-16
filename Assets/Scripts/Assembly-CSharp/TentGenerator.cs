using System;
using System.Collections;
using System.Collections.Generic;
using Candlelight;
using UnityEngine;

public class TentGenerator : MonoBehaviour
{
	public interface ITent
	{
		event Action<bool> OnConfirm;

		event Action OnFinalClick;

		void Build();
	}

	public interface ITentPart
	{
		void PlayDestroy(TentGenerator _owner);
	}

	[Tooltip("Размер тента в клетках")]
	[SerializeField]
	[PropertyBackingField("Size")]
	private Vector3 size;

	[Header("Tent")]
	public Sprite TentUp;

	public Sprite TentSideOverlay;

	public Sprite TentSide;

	public Sprite TentShadow;

	public GameObject ShadowBox;

	public float sideScale = 1f;

	[Header("Pegs")]
	public Sprite MiddlePeg;

	public Sprite SidePeg;

	[Header("Ribbon")]
	public Sprite RibbonUp;

	public Sprite RibbonSide;

	public Sprite RibbonMain;

	public GameObject BalloonsPrfab;

	[Header("Misc")]
	public SpriteRenderer Shine;

	public SpriteRenderer ShinePart;

	public SpriteRenderer BoomEffect;

	public ParticleSystem DustEffect;

	private Transform Trans;

	private Transform Trans3D;

	private Transform Insides;

	private List<Transform> Parts;

	private SpriteRenderer[] RibbonParts;

	private ITent owner;

	private bool waitAnimationFinished = true;

	private bool isOpening;

	private const float range = 100f;

	private const float random = 30f;

	public Vector3 Size
	{
		get
		{
			return size;
		}
		set
		{
			value = new Vector3(Mathf.Max(Mathf.Ceil(value.x), 1f), value.y, Mathf.Max(1f, Mathf.Ceil(value.z)));
			size = value;
			Regenerate();
		}
	}

	public bool RibbonVisible
	{
		set
		{
			if (RibbonParts == null)
			{
				return;
			}
			SpriteRenderer[] ribbonParts = RibbonParts;
			foreach (SpriteRenderer spriteRenderer in ribbonParts)
			{
				spriteRenderer.gameObject.SetActive(value);
			}
			if (base.gameObject.activeSelf && Application.isPlaying)
			{
				if (value)
				{
					StartCoroutine("animateRibbon");
					StartCoroutine("animateIdle");
				}
				else
				{
					StopCoroutine("animateRibbon");
					StopCoroutine("animateIdle");
				}
			}
		}
	}

	private void OnEnable()
	{
		EntityView component = GetComponent<EntityView>();
		if (!(component == null))
		{
			owner = component.Entity as ITent;
			if (owner != null)
			{
				owner.OnConfirm += OnConfirm;
				owner.OnFinalClick += AnimateOpen;
			}
		}
	}

	private void OnDisable()
	{
		if (owner != null)
		{
			owner.OnConfirm -= OnConfirm;
			owner.OnFinalClick -= AnimateOpen;
		}
	}

	private void OnConfirm(bool _b)
	{
		if (_b)
		{
			StartCoroutine(animatePut());
		}
	}

	private IEnumerator animatePut()
	{
		Vector3 init = Trans3D.localPosition;
		float time = 0f;
		while (time < 1f)
		{
			Trans3D.localPosition = init + Vector3.up * (0.8f - Mathf.Pow((-0.38f + time) * 1.497f, 3f)) * 0.5f;
			time += Time.deltaTime * 3f;
			yield return null;
		}
		DustEffect.Play();
		GameCamera.SetCameraShake(1000f, true, 0.3f);
		Trans3D.localPosition = init;
		Trans3D.localScale = Vector3.one;
		TweenScaleMulti.Begin(Trans3D.gameObject, 0.5f, Vector3.one, new Vector3(1.3f, 0.6f, 1.3f), new Vector3(0.9f, 1.2f, 0.9f), Vector3.one);
	}

	private IEnumerator animateRibbon()
	{
		float time = 0f;
		while (time < 1f)
		{
			Color clr = Color.white;
			clr.a = time;
			SpriteRenderer[] ribbonParts = RibbonParts;
			foreach (SpriteRenderer spriteRenderer in ribbonParts)
			{
				spriteRenderer.color = clr;
			}
			time += Time.deltaTime;
			yield return null;
		}
		SpriteRenderer[] ribbonParts2 = RibbonParts;
		foreach (SpriteRenderer spriteRenderer2 in ribbonParts2)
		{
			spriteRenderer2.color = Color.white;
		}
	}

	private IEnumerator animateIdle()
	{
		Vector3 posMid = Trans3D.localPosition;
		while (true)
		{
			waitAnimationFinished = false;
			switch (UnityEngine.Random.Range(1, 3))
			{
			case 0:
			{
				Vector3 posCurrent = Trans3D.localPosition;
				float time = 0f;
				TweenScaleMulti.Begin(Trans3D.gameObject, 1f, Vector3.one, Vector3.one, new Vector3(1.03f, 0.99f, 1.03f), Vector3.one);
				Vector3 posTarget = posMid + Vector3.one.RandomXZ(-0.1f, 0.1f);
				while (time <= 1f)
				{
					Trans3D.localPosition = Vector3.Lerp(posCurrent, posTarget, time);
					time += Time.deltaTime;
					yield return null;
				}
				break;
			}
			case 1:
				TweenScaleMulti.Begin(Trans3D.gameObject, 1f, Vector3.one, Vector3.one, new Vector3(0.98f, 1.1f, 0.98f), new Vector3(0.97f, 1.12f, 0.97f), new Vector3(1.02f, 0.93f, 1.02f), Vector3.one);
				break;
			case 2:
			{
				TweenScaleMulti twn = TweenScaleMulti.Begin(Trans3D.gameObject, 0.15f, Vector3.one, Vector3.one, new Vector3(1.05f, 0.95f, 1.05f));
				while (twn.enabled)
				{
					yield return null;
				}
				TweenScaleMulti.Begin(Trans3D.gameObject, 0.3f, Vector3.one, new Vector3(1.05f, 0.95f, 1.05f), new Vector3(0.9f, 1.15f, 0.9f), new Vector3(0.95f, 1.1f, 0.95f));
				float time = 0f;
				Vector3 pos = Trans3D.localPosition;
				while (time <= 1f)
				{
					Trans3D.localPosition = pos + Vector3.up * Mathf.Sin(time * (float)Math.PI) * 0.8f;
					time += Time.deltaTime * 1.5f;
					yield return null;
				}
				Trans3D.localPosition = pos;
				twn = TweenScaleMulti.Begin(Trans3D.gameObject, 0.6f, Vector3.one, new Vector3(1.05f, 0.95f, 1.05f), new Vector3(1.09f, 0.88f, 1.09f), new Vector3(0.98f, 1.05f, 0.98f), Vector3.one);
				while (twn.enabled)
				{
					yield return null;
				}
				break;
			}
			}
			waitAnimationFinished = true;
			yield return new WaitForSeconds(UnityEngine.Random.Range(2f, 4f));
		}
	}

	private void AnimateOpen()
	{
		if (!isOpening)
		{
			isOpening = true;
			StartCoroutine(animateOpen());
		}
	}

	private IEnumerator animateOpen()
	{
		while (!waitAnimationFinished)
		{
			yield return null;
		}
		StopCoroutine("animateIdle");
		Transform shineTrans = Shine.transform;
		Material inMat = Insides.GetComponent<MeshRenderer>().material;
		SpriteRenderer[] subshines = new SpriteRenderer[3];
		List<float> angles = new List<float>(subshines.Length);
		for (int num = subshines.Length - 1; num >= 0; num--)
		{
			angles.Add(-50f + (float)num * (100f / (float)(subshines.Length - 1)) + UnityEngine.Random.Range(-30f, 30f));
		}
		for (int num2 = subshines.Length - 1; num2 >= 0; num2--)
		{
			SpriteRenderer component = UnityEngine.Object.Instantiate(ShinePart.gameObject).GetComponent<SpriteRenderer>();
			component.transform.SetParent(base.transform, false);
			component.transform.localPosition = Vector3.zero;
			Billboard.ApplyBillboardRotation(component.transform, GameCamera.instance.camera);
			int index = UnityEngine.Random.Range(0, angles.Count);
			component.transform.Rotate(0f, 0f, angles[index]);
			angles.RemoveAt(index);
			component.color = Color.black;
			component.gameObject.SetActive(true);
			subshines[num2] = component;
		}
		Color clrSource = inMat.color;
		float time = 0f;
		while (time <= 1f)
		{
			Trans3D.localScale = Vector3.one + new Vector3(0.2f, 0.4f, 0.2f) * Mathf.Pow(time, 0.2f);
			inMat.color = Color.Lerp(clrSource, Color.white, time);
			for (int num3 = subshines.Length - 1; num3 >= 0; num3--)
			{
				float num4 = time * ((float)subshines.Length + 1f) - (float)num3;
				num4 = Mathf.Min(1f, num4) + (Mathf.Max(num4, 1f) - 1f) * 0.1f;
				subshines[num3].color = Color.Lerp(Color.black, Color.white, num4);
				subshines[num3].transform.localScale = new Vector3(2f * num4, 3f / (Mathf.Min(1f, num4) * 0.8f + 0.2f), 1f);
			}
			time += Time.deltaTime * 1f;
			yield return null;
		}
		for (int num5 = subshines.Length - 1; num5 >= 0; num5--)
		{
			UnityEngine.Object.Destroy(subshines[num5].gameObject);
		}
		Trans.localScale = Vector3.one;
		foreach (Transform part in Parts)
		{
			part.SetParent(null, true);
			ITentPart component2 = part.GetComponent<ITentPart>();
			if (component2 == null)
			{
				ObjectParticle objectParticle = part.gameObject.AddComponent<ObjectParticle>();
				objectParticle.Life = UnityEngine.Random.Range(1.3f, 2f);
				objectParticle.AngleSpeed = Vector3.one.RandomXYZ(-270f, 270f);
				objectParticle.Speed = 4f * (part.position - Trans.position) + Vector3.up * 9f;
				objectParticle.Gravity = Vector3.down * 10f;
			}
			else
			{
				component2.PlayDestroy(this);
			}
		}
		GameCamera.SetCameraShake(3000f, true, 0.1f);
		base.transform.SetParent(null, true);
		owner.Build();
		UnityEngine.Object.Destroy(Insides.gameObject);
		Transform boomTrans = BoomEffect.transform;
		BoomEffect.gameObject.SetActive(true);
		Shine.gameObject.SetActive(true);
		DustEffect.Play();
		time = 1f;
		while (time <= (float)Math.PI)
		{
			boomTrans.localScale = Vector3.one * Mathf.Log(Mathf.Sqrt(time - 1f) + 1f, 2f) * 10f;
			BoomEffect.color = new Color(1f, 1f, 1f, 2f - (time - 1f) * 2f);
			shineTrans.localScale = Vector3.one * Mathf.Sin(time) * 4f;
			shineTrans.Rotate(new Vector3(0f, 0f, Time.deltaTime * 30f), Space.Self);
			time += Time.deltaTime;
			yield return null;
		}
		while (DustEffect.isPlaying)
		{
			yield return null;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void Regenerate()
	{
		Shine.transform.SetParent(null, false);
		if (Trans != null)
		{
			UnityEngine.Object.DestroyImmediate(Trans.gameObject);
		}
		GameObject gameObject = new GameObject("holder");
		Trans = gameObject.transform;
		Parts = new List<Transform>();
		Insides = MakeInsides();
		int num = Mathf.Max(1, Mathf.Min(Mathf.FloorToInt(Size.x / 2f), Mathf.RoundToInt(Size.x / Size.y)));
		int num2 = Mathf.Max(1, Mathf.Min(Mathf.FloorToInt(Size.z / 2f), Mathf.RoundToInt(Size.z / Size.y)));
		float num3 = Size.x / (float)num;
		float num4 = Size.z / (float)num2;
		float value = Mathf.Max(num3, num4);
		for (int i = 0; i < num; i++)
		{
			MakeSideRight((float)i * num3, 0f, TentSide, num3);
			Transform transform = MakeSideRight((float)i * num3, 0f, TentSideOverlay, num3);
			transform.localScale = transform.localScale.SetY(value);
		}
		for (int j = 0; j < num2; j++)
		{
			MakeSideLeft(0f, (float)j * num4, TentSide, num4);
			Transform transform2 = MakeSideLeft(0f, (float)j * num4, TentSideOverlay, num4);
			transform2.localScale = transform2.localScale.SetY(value);
		}
		MakeTop(TentUp);
		Trans.localRotation = Quaternion.Euler(0f, 180f, 0f);
		Trans.localPosition = base.transform.position + new Vector3(size.x * 0.5f, 0f, size.z * 0.5f);
		Transform objectTransform = MakePart(MiddlePeg, -0.1f, -0.1f);
		Billboard.ApplyBillboardRotation(objectTransform, Camera.main);
		objectTransform = MakePart(SidePeg, Size.x + 0.1f, -0.1f);
		Billboard.ApplyBillboardRotation(objectTransform, Camera.main);
		objectTransform = MakePart(SidePeg, -0.1f, Size.z + 0.1f);
		Billboard.ApplyBillboardRotation(objectTransform, Camera.main, true, true);
		float num5 = Mathf.Max(Size.x, Size.y, Size.z) * 0.5f;
		List<SpriteRenderer> list = new List<SpriteRenderer>();
		Transform transform3 = MakePart(RibbonSide, Size.x * 0.5f, 0f);
		transform3.Rotate(0f, 0f, 0f);
		transform3.localScale = new Vector3(1f, size.y + 0.1f, 1f);
		transform3.Translate(-Camera.main.transform.forward * num5 * 0.8f, Space.World);
		list.Add(transform3.GetComponent<SpriteRenderer>());
		transform3 = MakePart(RibbonSide, 0f, Size.z * 0.5f);
		transform3.Rotate(0f, -90f, 0f);
		transform3.localScale = new Vector3(1f, size.y + 0.1f, 1f);
		transform3.Translate(-Camera.main.transform.forward * num5 * 0.8f, Space.World);
		list.Add(transform3.GetComponent<SpriteRenderer>());
		transform3 = MakePart(RibbonUp, Size.x * 0.5f, Size.z);
		transform3.Translate(0f, size.y + 0.1f, 0f);
		transform3.Rotate(90f, 180f, 0f);
		transform3.localScale = new Vector3(-1f, size.z * 0.5f, 1f);
		transform3.Translate(-Camera.main.transform.forward * num5, Space.World);
		list.Add(transform3.GetComponent<SpriteRenderer>());
		transform3 = MakePart(RibbonUp, Size.x, Size.z * 0.5f);
		transform3.Translate(0f, size.y + 0.1f, 0f);
		transform3.Rotate(-90f, 90f, 0f);
		transform3.localScale = new Vector3(-1f, size.x * 0.5f, 1f);
		transform3.Translate(-Camera.main.transform.forward * num5, Space.World);
		list.Add(transform3.GetComponent<SpriteRenderer>());
		transform3 = MakePart(RibbonMain, Size.x * 0.5f, Size.z * 0.5f);
		transform3.Translate(0f, size.y + 0.15f, 0f);
		transform3.Translate(-Camera.main.transform.forward * num5 * 1.2f, Space.World);
		transform3.gameObject.AddComponent<Billboard>();
		list.Add(transform3.GetComponent<SpriteRenderer>());
		transform3 = MakePart(UnityEngine.Object.Instantiate(BalloonsPrfab), Size.x * 0.5f, -0.45f);
		Billboard.ApplyBillboardRotation(transform3, Camera.main);
		transform3.Translate(-Camera.main.transform.forward * num5 * 1.2f, Space.World);
		transform3.localScale = new Vector3(1f, 1f, 1f);
		list.AddRange(transform3.GetComponentsInChildren<SpriteRenderer>(true));
		transform3 = MakePart(UnityEngine.Object.Instantiate(BalloonsPrfab), -0.45f, Size.z * 0.5f);
		Billboard.ApplyBillboardRotation(transform3, Camera.main);
		transform3.Translate(-Camera.main.transform.forward * num5 * 1.2f, Space.World);
		transform3.localScale = new Vector3(1f, 1f, 1f);
		list.AddRange(transform3.GetComponentsInChildren<SpriteRenderer>(true));
		RibbonParts = list.ToArray();
		Shine.transform.SetParent(Trans, false);
		GameObject gameObject2 = new GameObject("BBoard");
		gameObject2.AddComponent<Billboard>();
		gameObject2.transform.SetParent(base.transform, false);
		gameObject2.transform.localPosition = Vector3.zero;
		Trans.SetParent(gameObject2.transform, true);
		gameObject2.transform.localScale = new Vector3(1f, 1f, 0.35f);
		Trans3D = Trans;
		Trans = gameObject2.transform;
		Shine.transform.position = Trans.position;
		RibbonVisible = !Application.isPlaying;
	}

	private Transform MakePart(Sprite _sprite, float _x, float _y)
	{
		GameObject gameObject = new GameObject("part");
		SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
		spriteRenderer.sprite = _sprite;
		spriteRenderer.material = Materials.Get(MaterialType.Sprite);
		return MakePart(gameObject, _x, _y);
	}

	private Transform MakePart(GameObject _object, float _x, float _y)
	{
		Transform transform = _object.transform;
		transform.SetParent(Trans, false);
		transform.localPosition = new Vector3(_x, 0f, _y);
		Parts.Add(transform);
		return transform;
	}

	private Transform MakeSideLeft(float _x, float _y, Sprite _image, float _scale = 1f)
	{
		Transform transform = MakePart(_image, _x, _y);
		transform.Translate(0f, size.y, 0.5f * _scale);
		transform.Rotate(0f, Choose<float>(90f), 0f);
		_scale *= sideScale;
		transform.localScale = new Vector3(_scale, size.y, _scale);
		return transform;
	}

	private Transform MakeSideRight(float _x, float _y, Sprite _image, float _scale = 1f)
	{
		Transform transform = MakePart(_image, _x, _y);
		transform.Translate(0.5f * _scale, size.y, 0f);
		transform.Rotate(0f, Choose<float>(180f), 0f);
		_scale *= sideScale;
		transform.localScale = new Vector3(_scale, size.y, _scale);
		return transform;
	}

	private Transform MakeTop(Sprite _image)
	{
		Transform transform = MakePart(_image, size.x * 0.5f, Size.z * 0.5f);
		transform.Translate(0f, size.y, 0f);
		transform.Rotate(90f, 0f, 0f);
		transform.localScale = new Vector3(Size.x, Size.z, 1f);
		return transform;
	}

	private void MakeBottom()
	{
		Transform transform = MakePart(TentShadow, 0f, 0f);
		transform.Translate(0f, 0.05f, 0f);
		transform.Rotate(90f, 0f, 0f);
		transform.localScale = Size;
	}

	private Transform MakeInsides()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(ShadowBox);
		Transform transform = gameObject.transform;
		transform.SetParent(Trans, false);
		transform.localPosition = size * 0.52f;
		transform.localScale = size * 0.95f - new Vector3(0.1f, 0.25f, 0.1f);
		return transform;
	}

	private T Choose<T>(params T[] _values)
	{
		int num = UnityEngine.Random.Range(0, _values.Length);
		return _values[num];
	}
}
