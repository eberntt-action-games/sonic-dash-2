using UnityEngine;

public class ClickerObjectIcon : ClickerObject
{
	[SerializeField]
	private SpriteRenderer image;

	protected override void OnInit()
	{
		base.OnInit();
		image.sprite = base.Info.Icon;
	}

	protected override void Reset()
	{
		base.Reset();
		cldr.size = new Vector3(1f, 1f, 0.1f);
		if (!GetComponentInChildren<Billboard>())
		{
			base.gameObject.AddComponent<Billboard>();
		}
		image = GetComponentInChildren<SpriteRenderer>() ?? base.gameObject.AddComponent<SpriteRenderer>();
	}

	protected override void OnCollected()
	{
		base.IsClickable = false;
		float num = ((!(base.transform.localScale.x > 0f)) ? (-1f) : 1f);
		TweenScaleMulti.Begin(base.gameObject, 0.08f, base.transform.localScale, new Vector3(num, 1f, 1f), new Vector3(num * 1.2f, 0.9f, 1.2f), new Vector3(num * 1.15f, 1.15f, 1.15f), new Vector3(num * 1.3f, 1.3f, 1.3f));
		this.CallTimeout(base.PlayPuff, 0.08f);
		PoolManager.Pools["clickers"].Despawn(base.transform, 0.1f);
	}
}
