using UnityEngine;

public class ClickerObjectBase : MonoBehaviour
{
	[SerializeField]
	protected BoxCollider cldr;

	protected Vector3 initialScale = Vector3.one;

	private bool isClickable = true;

	protected bool IsClickable
	{
		get
		{
			return isClickable;
		}
		set
		{
			isClickable = value;
			if (cldr != null)
			{
				cldr.enabled = value;
			}
		}
	}

	protected virtual void Awake()
	{
		base.gameObject.layer = LayersManager.clickerLayer;
		initialScale = base.transform.localScale;
		if (cldr != null)
		{
			cldr.enabled = isClickable;
		}
	}

	public virtual void Init()
	{
		OnInit();
	}

	protected virtual void OnInit()
	{
		IsClickable = false;
		TweenScaleMulti tweenScaleMulti = TweenScaleMulti.Begin(base.gameObject, 0.3f, initialScale, Vector3.zero, Vector3.one * 1.1f, Vector3.one);
		tweenScaleMulti.onFinished.Add(new EventDelegate(delegate
		{
			IsClickable = true;
		}));
	}

	protected virtual void OnCollected()
	{
		IsClickable = false;
		float num = ((!(base.transform.localScale.x > 0f)) ? (-1f) : 1f);
		TweenScaleMulti.Begin(base.gameObject, 0.5f, base.transform.localScale, new Vector3(num, 1f, 1f), new Vector3(num * 1.2f, 0.9f, 1.2f), new Vector3(num * 1.15f, 0.95f, 1.15f), new Vector3(num * 1.1f, 1.1f, 1.1f), new Vector3(num, 1f, 1f), Vector3.zero);
		this.CallTimeout(PlayPuff, 0.5f);
		SpawnPool spawnPool = PoolManager.Pools["clickers"];
		if (spawnPool.IsSpawned(base.transform))
		{
			spawnPool.Despawn(base.transform, 1f);
		}
		else
		{
			Object.Destroy(base.gameObject, 1f);
		}
	}

	public void Despawn()
	{
		SpawnPool spawnPool = PoolManager.Pools["clickers"];
		if (spawnPool.IsSpawned(base.transform))
		{
			spawnPool.Despawn(base.transform);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}

	protected void PlayPuff()
	{
		PlayPuff(base.transform.position);
	}

	public static Transform PlayPuff(Vector3 _position, string _effectName = "Puff")
	{
		SpawnPool spawnPool = PoolManager.Pools["particles"];
		Transform transform = spawnPool.Spawn(_effectName);
		transform.transform.position = _position;
		ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystem>(true);
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			particleSystem.Play();
		}
		spawnPool.Despawn(transform, 4f);
		return transform;
	}

	protected virtual void Reset()
	{
		cldr = GetComponentInChildren<BoxCollider>() ?? base.gameObject.AddComponent<BoxCollider>();
		cldr.isTrigger = true;
	}
}
