using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Items;
using UnityEngine;

public class HUD : MonoBehaviour
{
	[Serializable]
	public class IndicatorLink
	{
		[Id(typeof(ItemDatabase))]
		public int ItemID;

		public ResourceIndicator Indicator;
	}

	public static HUD instance;

	public Camera camera;

	public static Camera Camera;

	public static RectTransform rect;

	[SerializeField]
	private Transform particlePrefab;

	[SerializeField]
	private IndicatorLink[] links = new IndicatorLink[0];

	[SerializeField]
	private GUIList storageIndicatorList;

	private StorageIndicator[] storageIndicators;

	private int[] itemAnimCount;

	private Material[] itemMaterials;

	private Dictionary<ResourceIndicator, int> targetCounts = new Dictionary<ResourceIndicator, int>();

	private int particleCount;

	private Dictionary<Sprite, Material> materialDict = new Dictionary<Sprite, Material>();

	public static event Action<int> OnAnimationEnd;

	private void Awake()
	{
		instance = this;
		if (camera == null)
		{
			camera = base.transform.parent.GetComponentInChildren<Camera>();
		}
		Camera = camera;
		rect = GetComponent<RectTransform>();
		itemAnimCount = new int[ItemDatabase.instance.maxID + 1];
		itemMaterials = new Material[itemAnimCount.Length];
		IndicatorLink[] array = links;
		foreach (IndicatorLink indicatorLink in array)
		{
			targetCounts.Add(indicatorLink.Indicator, 0);
		}
		storageIndicatorList.Clear();
		storageIndicators = new StorageIndicator[Player.Current.Items.Storages.Length];
		for (int j = 0; j < Player.Current.Items.Storages.Length; j++)
		{
			PlayerItems.Storage storage = Player.Current.Items.Storages[j];
			StorageIndicator storageIndicator = storageIndicatorList.GetItem<StorageIndicator>((GUIItem t) => ((StorageIndicator)t).StorageTag == storage.StorageName, false);
			if (storageIndicator == null)
			{
				storageIndicator = storageIndicatorList.getElement(j).GetComponent<StorageIndicator>();
			}
			storageIndicator.Init(storage.StorageName.Tag);
			targetCounts.Add(storageIndicator, 0);
			storageIndicators[j] = storageIndicator;
		}
	}

	private void Destroy()
	{
		instance = null;
	}

	public void ShowResourceDrop(Transform worldObject, List<Item> items)
	{
		List<Item>.Enumerator enumerator = items.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SetupResourceParticlesToWorldPoint(enumerator.Current.id, worldObject.position, enumerator.Current.Count);
		}
	}

	public void SetupResourceParticlesToWorldPoint(int id, Vector3 position, int addedAmount, int currentAmount)
	{
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(Camera.main, position);
		Vector3 worldPoint;
		RectTransformUtility.ScreenPointToWorldPointInRectangle(rect, screenPoint, camera, out worldPoint);
		Transform particle = SetupResourceParticles(id, worldPoint, addedAmount, currentAmount);
		StartCoroutine(FollowRoutine(position, particle));
	}

	public void SetupResourceParticlesToWorldPoint(int id, Vector3 position, int removedAmount)
	{
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(Camera.main, position);
		Vector3 worldPoint;
		RectTransformUtility.ScreenPointToWorldPointInRectangle(rect, screenPoint, camera, out worldPoint);
		Transform particle = SetupResourceParticles(id, worldPoint, removedAmount);
		StartCoroutine(FollowRoutine(position, particle));
	}

	private IEnumerator FollowRoutine(Vector3 worldPosition, Transform particle)
	{
		RectTransform r = GetComponent<RectTransform>();
		Camera c = GetComponentInChildren<Camera>();
		while (particle.gameObject.activeInHierarchy)
		{
			Vector2 p = RectTransformUtility.WorldToScreenPoint(Camera.main, worldPosition);
			Vector3 pos;
			RectTransformUtility.ScreenPointToWorldPointInRectangle(r, p, c, out pos);
			particle.position = pos;
			yield return null;
		}
	}

	public Transform SetupResourceParticles(int id, Vector3 position, int addedAmount, int currentAmount)
	{
		ResourceIndicator targetIndicator = GetIndicator(id);
		ItemData itemData = DataManager.items[id];
		if (itemData == null)
		{
			return null;
		}
		AttractedParticles attractedParticles = SpawnResourceParticle(position, itemData);
		float num = 80f / (80f + (float)particleCount);
		int amnt = Mathf.CeilToInt((float)addedAmount * num);
		itemAnimCount[id]++;
		if (targetCounts[targetIndicator]++ == 0)
		{
			targetIndicator.AnimationStart();
		}
		attractedParticles.Set(targetIndicator.target, amount: addedAmount, isExp: id == Player.Current.Items.Experience.id, targetPosition: default(Vector3), onParticleHit: delegate
		{
			targetIndicator.Pulse();
			targetIndicator.SetTargetValue(currentAmount, 1);
			targetIndicator.ValueTweenProgress();
		}, onLastParticleHit: delegate
		{
			targetIndicator.FinalPulse();
			targetIndicator.SetTargetValue((--itemAnimCount[id] <= 0) ? Player.Current.Items.ItemCount(id) : currentAmount, 1);
			targetIndicator.ValueTweenProgress();
			if (--targetCounts[targetIndicator] <= 0)
			{
				targetIndicator.AnimationEnd();
			}
			particleCount -= amnt;
			HUD.OnAnimationEnd.Execute(id);
		}, onParticleSpawn: null, sizeMult: 1f, _particleMultiplier: num);
		particleCount += amnt;
		return attractedParticles.transform;
	}

	public Transform SetupResourceParticles(int id, Vector3 position, int removedAmount)
	{
		if (removedAmount == 0)
		{
			return null;
		}
		ItemData item = DataManager.items[id];
		if (id == ItemDatabase.instance.basicCurrencyId)
		{
			ResourceIndicator targetIndicator = GetIndicator(id);
			Vector3 cameraPoint = DropContainer.GetCameraPoint(targetIndicator.target.transform);
			AttractedParticles attractedParticles = SpawnResourceParticle(cameraPoint, item);
			Vector3 targetPosition = position;
			int stepsCount = attractedParticles.Set(null, targetPosition, removedAmount, null, null, delegate
			{
				targetIndicator.ValueTweenProgress();
			});
			targetIndicator.SetTargetValue(Player.Current.Items.Coins.Count, stepsCount);
			return attractedParticles.transform;
		}
		AttractedParticles attractedParticles2 = SpawnResourceParticle(position, item);
		Transform target = null;
		attractedParticles2.Set(target, default(Vector3), removedAmount);
		return attractedParticles2.transform;
	}

	private ResourceIndicator GetIndicator(int id)
	{
		for (int num = links.Length - 1; num >= 0; num--)
		{
			if (links[num].ItemID == id)
			{
				return links[num].Indicator;
			}
		}
		PlayerItems.Storage storage = Player.Current.Items.GetStorage(id);
		return storageIndicators[Player.Current.Items.Storages.IndexOf(storage)];
	}

	private AttractedParticles SpawnResourceParticle(Vector3 position, ItemData _item)
	{
		AttractedParticles component = PoolManager.Pools["particles"].Spawn(particlePrefab, position, Quaternion.identity).GetComponent<AttractedParticles>();
		Renderer component2 = component.GetComponent<Renderer>();
		Material value = itemMaterials[_item.id];
		if (value == null)
		{
			if (!materialDict.TryGetValue(_item.icon, out value))
			{
				value = CreateMaterial(component2.sharedMaterial, _item.icon);
				materialDict.Add(_item.icon, value);
			}
			itemMaterials[_item.id] = value;
		}
		component2.sharedMaterial = value;
		return component;
	}

	private AttractedParticles SpawnResourceParticle(Vector3 position, Sprite _icon)
	{
		AttractedParticles component = PoolManager.Pools["particles"].Spawn(particlePrefab, position, Quaternion.identity).GetComponent<AttractedParticles>();
		Renderer component2 = component.GetComponent<Renderer>();
		Material value;
		if (!materialDict.TryGetValue(_icon, out value))
		{
			value = CreateMaterial(component2.sharedMaterial, _icon);
			materialDict.Add(_icon, value);
		}
		component2.sharedMaterial = value;
		return component;
	}

	private Material CreateMaterial(Material _source, Sprite _icon)
	{
		Material material = new Material(_source);
		material.name = _icon.name;
		material.mainTexture = _icon.texture;
		Rect rect = _icon.UVs();
		material.mainTextureOffset = rect.min;
		material.mainTextureScale = rect.size;
		return material;
	}
}
