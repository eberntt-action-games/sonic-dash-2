using System.Collections;
using Foranj.SDK;
using Foranj.SDK.Items;
using UnityEngine;

public class DropContainer : MonoBehaviour
{
	public static DropContainer Instance;

	public GameObject DropItemPrefab;

	public RectTransform r;

	private float time;

	private void OnItemUpdate(int id, int count, GameObject _object, DisplayType _type, bool _isFirst)
	{
		if (_type == DisplayType.Hidden || count == 0)
		{
			return;
		}
		if (count < 0)
		{
			Use(id, -count, _object);
			return;
		}
		bool flag = (GameCamera.GetRestrictions() & GameCamera.Restrictions.Clicks) > GameCamera.Restrictions.None;
		ItemData item = ItemDatabase.instance[id];
		ItemDatabase.CategorySettings categorySettings = ItemDatabase.instance.categorySettings.Find((ItemDatabase.CategorySettings t) => t.category == item.Category);
		if (_type == DisplayType.Normal)
		{
			_type = ((categorySettings.DropEffect != DisplayType.Normal) ? categorySettings.DropEffect : ((!_isFirst && item.Category == ItemCategory.Unique) ? DisplayType.DoNotShow : categorySettings.DropEffect));
		}
		if (item.Category != ItemCategory.Unique && flag && _type == DisplayType.Popup)
		{
			_type = DisplayType.Normal;
		}
		switch (_type)
		{
		case DisplayType.Normal:
		case DisplayType.DoNotShow:
			Drop(id, count, _object);
			break;
		case DisplayType.Popup:
			ItemDropInterface.instance.Show(id, count);
			break;
		case DisplayType.Drop:
		{
			int num = ((count >= 30) ? Mathf.Clamp(Mathf.RoundToInt((float)count / 15f), 1, 6) : Mathf.Min(count, 4));
			int num2 = Mathf.Max(1, count / num);
			float num3 = ((count <= 1) ? 1f : Mathf.Clamp((float)num2 / 15f, 0.7f, 1.5f));
			for (int num4 = num; num4 > 0; num4--)
			{
				GameObject gameObject = ((!(DropItemPrefab != null)) ? new GameObject() : Object.Instantiate(DropItemPrefab));
				Transform transform = gameObject.transform;
				transform.position = ((!(_object != null)) ? GameCamera.instance.GetPivot() : GetWorldPoint(_object.transform));
				transform.localScale = Vector3.one * num3;
				Billboard.ApplyBillboardRotation(transform, GameCamera.CameraActive);
				transform.Rotate(new Vector3(0f, 0f, Random.Range(-15f, 15f)), Space.Self);
				SpriteRenderer spriteRenderer = gameObject.GetComponentInChildren<SpriteRenderer>();
				if (spriteRenderer == null)
				{
					spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
					spriteRenderer.material = Materials.Get(MaterialType.Sprite);
				}
				spriteRenderer.sprite = item.icon;
				ParticleSystemRenderer component = gameObject.GetComponent<ParticleSystemRenderer>();
				if (component != null)
				{
					component.material.mainTexture = item.icon.texture;
					Rect rect = item.icon.UVs();
					component.material.mainTextureOffset = rect.min;
					component.material.mainTextureScale = rect.size;
				}
				MonoBase monoBase = gameObject.AddComponent<MonoBase>();
				monoBase.StartCoroutine(DropAnimation(transform, item, num2));
			}
			break;
		}
		case DisplayType.Hidden:
			break;
		}
	}

	private IEnumerator DropAnimation(Transform _trans, ItemData _item, int _partSize)
	{
		float life = Random.Range(1.5f, 2.5f);
		float time = 0f;
		Vector3 speed = new Vector3(Random.Range(-1.3f, 1.3f), Random.Range(3f, 6f), Random.Range(-1.3f, 1.3f));
		Vector3 gravity = new Vector3(0f, -8f, 0f);
		Vector3 bounceFriction = new Vector3(0.8f, -0.2f, 0.8f);
		Vector3 angleSpeed = new Vector3(0f, 0f, Random.Range(-15f, 15f));
		float baseSpeed = speed.sqrMagnitude;
		Vector3 baseScale = _trans.localScale;
		float floorLevel = Mathf.Min(_trans.position.y, 0f);
		TweenScaleMulti.Begin(_trans.gameObject, 0.3f, baseScale, Vector3.zero, new Vector3(1.3f, 1.3f, 1f), Vector3.one);
		while (time < life)
		{
			_trans.localPosition += speed * Time.deltaTime;
			_trans.Rotate(angleSpeed * Time.deltaTime * (speed.sqrMagnitude / baseSpeed));
			speed += gravity * Time.deltaTime;
			if (_trans.localPosition.y <= floorLevel && speed.y < -0.01f)
			{
				TweenScaleMulti.Begin(_trans.gameObject, 0.3f, baseScale, Vector3.one, new Vector3(1.1f, 0.8f, 1f), new Vector3(0.95f, 1.1f, 1f), Vector3.one);
				_trans.localPosition = _trans.localPosition.SetY(-0.01f + floorLevel);
				speed = Vector3.Scale(speed, bounceFriction);
			}
			time += Time.deltaTime;
			yield return null;
		}
		yield return null;
		TweenScaleMulti.Begin(_trans.gameObject, 0.3f, baseScale, Vector3.one, new Vector3(1.1f, 1.1f, 1f), Vector3.one, Vector3.zero);
		yield return new WaitForSeconds(0.3f);
		AudioController.Play("pop");
		Drop(_item.id, _partSize, _trans.gameObject);
		ClickerObjectBase.PlayPuff(_trans.position);
		Object.Destroy(_trans.gameObject);
	}

	public void Drop(int id, int count, GameObject _object)
	{
		int currentAmount = Player.Current.Items.ItemCount(id);
		HUD.instance.SetupResourceParticles(id, GetPoint((!(_object != null)) ? null : _object.transform), count, currentAmount);
	}

	public void Use(int id, int count, GameObject _object)
	{
		HUD.instance.SetupResourceParticles(id, GetPoint((!(_object != null)) ? null : _object.transform), count);
	}

	public static Vector3 GetPoint(Transform _object)
	{
		if (_object == null)
		{
			return GameCamera.instance.ScreenPointToNavCoord(Input.mousePosition, GameCamera.CameraActive);
		}
		if (_object is RectTransform)
		{
			Vector2 vector = RectTransformUtility.WorldToScreenPoint(HUD.Camera, _object.position);
			return GameCamera.CameraActive.ScreenPointToRay(vector).GetPoint(100f);
		}
		return _object.position;
	}

	public static Vector3 GetWorldPoint(Transform _object)
	{
		Vector3 vector;
		if (_object != null)
		{
			if (!(_object is RectTransform))
			{
				return _object.position;
			}
			vector = RectTransformUtility.WorldToScreenPoint(HUD.Camera, _object.position);
		}
		else
		{
			vector = Input.mousePosition;
		}
		return GameCamera.instance.ScreenPointToNavCoord(vector, GameCamera.CameraActive);
	}

	public static Vector3 GetCameraPoint(Transform _object)
	{
		return GameCamera.CameraActive.ScreenPointToRay(GetScreenPoint(_object)).GetPoint(100f);
	}

	public static Vector3 GetScreenPoint(Transform _object)
	{
		if (_object != null)
		{
			if (_object is RectTransform)
			{
				return RectTransformUtility.WorldToScreenPoint(HUD.Camera, _object.position);
			}
			return RectTransformUtility.WorldToScreenPoint(GameCamera.CameraActive, _object.position);
		}
		return Input.mousePosition;
	}

	private void Awake()
	{
		r = GetComponent<RectTransform>();
		Player.Current.Items.ItemUpdatedEventEnd += OnItemUpdate;
		Player.OnActiveChanged += PlayerOnOnActiveChanged;
		Instance = this;
	}

	private void PlayerOnOnActiveChanged(Player player)
	{
		time = Time.time;
	}

	private bool Check()
	{
		return Time.time - time < 2f;
	}
}
