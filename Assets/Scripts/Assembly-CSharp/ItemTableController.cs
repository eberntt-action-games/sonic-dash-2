using System;
using System.Collections;
using System.Collections.Generic;
using Candlelight;
using Foranj.SDK.Entities;
using UnityEngine;

[ExecuteInEditMode]
public class ItemTableController : MonoBehaviour
{
	[Serializable]
	public class ItemSprite
	{
		public ItemData Item;

		public Sprite Sprite;
	}

	public enum AnimationType
	{
		None = 0,
		Shaking = 1,
		Jumping = 2,
		Pulsing = 3
	}

	private class TableElement
	{
		public EntityProduction Item;

		public int Count;

		public TableElement(EntityProduction _element)
		{
			Item = _element;
			Count = _element.Count;
		}

		public TableElement()
		{
			Item = null;
			Count = 0;
		}
	}

	[NonSerialized]
	[HideInInspector]
	public EntityView View;

	[NonSerialized]
	[HideInInspector]
	public ComponentJobQueueData Data;

	private bool isSubscribed;

	[SerializeField]
	private TableItem[] icons;

	[SerializeField]
	[PropertyBackingField("IsClickable")]
	private bool isClickable;

	[SerializeField]
	[PropertyBackingField("DisableAutoScale")]
	private bool disableAutoScale;

	public bool SplitDrop;

	public bool UseGrowthAnimation;

	public Sprite[] GrowthFrames = new Sprite[0];

	public Sprite CustomProductionSprite;

	public ItemSprite[] CustomProductonSprites;

	public AnimationType Animation;

	[Tooltip("Если больше нуля, но одновременно будет активен лишь один элемент на столе, а остальные будут в последней Growth-фазе или невидимы. Следующий элемент станет активен черезе указанное количество секунд.")]
	public float ActiveTimeout;

	private Coroutine TimeoutRoutine;

	private EntityProduction __activeDrop;

	private TableItem __itemActive;

	private Coroutine AnimRoutine;

	private int DropIndex;

	private Transform trans;

	private Vector3 scale;

	private Vector3 position;

	public bool IsClickable
	{
		get
		{
			return isClickable;
		}
		set
		{
			isClickable = value;
			TableItem[] array = icons;
			foreach (TableItem tableItem in array)
			{
				tableItem.IsClickable = value;
			}
		}
	}

	public bool DisableAutoScale
	{
		get
		{
			return disableAutoScale;
		}
		set
		{
			disableAutoScale = value;
			TableItem[] array = icons;
			foreach (TableItem tableItem in array)
			{
				tableItem.AutoScale = !value;
			}
		}
	}

	private TableItem itemActive
	{
		get
		{
			return __itemActive;
		}
		set
		{
			if (ActiveTimeout > 0f && __itemActive != null && value == null && TimeoutRoutine == null)
			{
				TimeoutRoutine = StartCoroutine(Timeout());
			}
			__itemActive = value;
			activeDrop = ((!(__itemActive != null)) ? null : __itemActive.Drop);
		}
	}

	private EntityProduction activeDrop
	{
		get
		{
			if (__activeDrop == null)
			{
				__activeDrop = ((!(__itemActive != null)) ? null : __itemActive.Drop);
			}
			else if (__activeDrop.Count == 0)
			{
				__activeDrop = null;
			}
			return __activeDrop;
		}
		set
		{
			__activeDrop = value;
		}
	}

	private void Awake()
	{
		if (icons.Length == 0)
		{
			Debug.LogError("No icons listed. You probably do not have any ItemTable objects inside or forgot to apply the prefab. Object: " + base.name);
			UnityEngine.Object.Destroy(this);
			return;
		}
		View = GetComponent<EntityView>();
		if (View == null)
		{
			Destroy();
			return;
		}
		Data = View.Entity.GetData<ComponentJobQueueData>();
		if (Data == null)
		{
			Debug.LogError("Item Table Error! Entity does not have ComponentJobQueueData. Object:" + base.name);
			Destroy();
			return;
		}
		OnEnable();
		if (UseGrowthAnimation && Data.GetCurrentJob() != null)
		{
			BeginGrowth(Data, Data.GetCurrentJob());
		}
		UpdateTable(Data);
	}

	private void Destroy()
	{
		for (int num = icons.Length - 1; num >= 0; num--)
		{
			icons[num].Set(null, true);
		}
		UnityEngine.Object.Destroy(this);
	}

	public void FindIcons()
	{
		icons = GetComponentsInChildren<TableItem>();
		TableItem[] array = icons;
		foreach (TableItem tableItem in array)
		{
			tableItem.Owner = this;
		}
		IsClickable = isClickable;
		DisableAutoScale = disableAutoScale;
	}

	private void OnEnable()
	{
		if (Data != null && !isSubscribed)
		{
			isSubscribed = true;
			Data.OnDropUpdate += UpdateTable;
			if (ActiveTimeout > 0f)
			{
				Data.OnTryClaim += OnTryClaim;
			}
			if (UseGrowthAnimation)
			{
				Data.OnProduceBegin += BeginGrowth;
				Data.OnProduceUpdate += UpdateGrowth;
				Data.OnProduceFinish += EndGrowth;
			}
		}
	}

	private void OnDisable()
	{
		if (Data != null && isSubscribed)
		{
			isSubscribed = false;
			Data.OnDropUpdate -= UpdateTable;
			if (ActiveTimeout > 0f)
			{
				Data.OnTryClaim -= OnTryClaim;
			}
			if (UseGrowthAnimation)
			{
				Data.OnProduceBegin -= BeginGrowth;
				Data.OnProduceUpdate -= UpdateGrowth;
				Data.OnProduceFinish -= EndGrowth;
			}
		}
	}

	private void OnTryClaim(ComponentJobQueueData _data, ref bool _isAllowed)
	{
		_isAllowed &= TimeoutRoutine == null;
	}

	private void UpdateTable(ComponentJobQueueData _data)
	{
		UpdateIcons(new List<EntityDrop>(_data.GetDrop()), ApplyDrop);
		AnimStart();
	}

	private IEnumerator Timeout()
	{
		yield return new WaitForSeconds(ActiveTimeout);
		TimeoutRoutine = null;
		UpdateActives<EntityDrop>(ApplyDrop);
	}

	private void ApplyDrop(TableItem _tableItem, EntityDrop _entityDrop)
	{
		Sprite sprite = null;
		if (itemActive != null && (itemActive.Drop == null || itemActive.Drop.Count == 0))
		{
			itemActive = null;
		}
		if (ActiveTimeout > 0f && itemActive == null)
		{
			itemActive = _tableItem;
		}
		if (itemActive != null)
		{
			_tableItem.IsClickable = _tableItem.Drop == itemActive.Drop && TimeoutRoutine == null;
		}
		if ((itemActive == null || itemActive == _tableItem) && TimeoutRoutine == null)
		{
			if (_entityDrop != null && _entityDrop.Count > 0)
			{
				sprite = ((!_tableItem.CustomDrop) ? CustomProductionSprite : _tableItem.CustomDropSprite);
				if (CustomProductonSprites != null && CustomProductonSprites.Length > 0)
				{
					ItemSprite[] customProductonSprites = CustomProductonSprites;
					foreach (ItemSprite itemSprite in customProductonSprites)
					{
						if (!(itemSprite.Item != _entityDrop.AsItem))
						{
							sprite = itemSprite.Sprite;
							break;
						}
					}
				}
			}
		}
		else
		{
			sprite = GrowthFrames.Last();
		}
		if (sprite == null)
		{
			_tableItem.Set(_entityDrop);
		}
		else
		{
			_tableItem.Set(_entityDrop, sprite);
		}
	}

	private void ApplyJob(TableItem _tableItem, EntityJob _entityDrop)
	{
		_tableItem.Set(_entityDrop.AsItem.icon, false);
	}

	private void BeginGrowth(ComponentJobQueueData _data, EntityJob _entityJob)
	{
		itemActive = null;
		UpdateIcons(new List<EntityJob> { _entityJob }, ApplyJob);
		UpdateGrowth(_data, _entityJob);
	}

	private void EndGrowth(ComponentJobQueueData _data, EntityJob _entityJob)
	{
		itemActive = null;
		for (int num = icons.Length - 1; num >= 0; num--)
		{
			if (icons[num].Drop == _entityJob)
			{
				icons[num].Reset();
			}
		}
	}

	private void UpdateGrowth(ComponentJobQueueData _data, EntityJob _job)
	{
		if (icons.Length == 0)
		{
			return;
		}
		for (int num = icons.Length - 1; num >= 0; num--)
		{
			if (icons[num].Drop == _job)
			{
				bool customGrowth = icons[num].CustomGrowth;
				int num2 = ((!customGrowth) ? GrowthFrames : icons[num].CustomGrowthSprites).Length;
				int index = num2 - Mathf.FloorToInt((float)num2 * ((float)(_job.Timer - 1) / (float)_job.Length)) - 1;
				icons[num].Set(((!customGrowth) ? GrowthFrames : icons[num].CustomGrowthSprites).GetClamped(index), false);
			}
		}
	}

	private void UpdateIcons<T>(List<T> drops, Action<TableItem, T> _applyIcon) where T : EntityProduction
	{
		Dictionary<EntityProduction, TableElement> dictionary = new Dictionary<EntityProduction, TableElement>();
		foreach (T drop2 in drops)
		{
			dictionary.Add(drop2, new TableElement(drop2));
		}
		if (itemActive != null)
		{
			int num = icons.IndexOf(itemActive);
			if (num >= 0)
			{
				TableItem tableItem = icons.Last();
				icons[icons.Length - 1] = itemActive;
				icons[num] = tableItem;
			}
		}
		if (itemActive != null)
		{
			if (activeDrop == null)
			{
				activeDrop = itemActive.Drop;
			}
			itemActive.Reset();
		}
		TableItem[] array = icons;
		foreach (TableItem tableItem2 in array)
		{
			EntityProduction drop = tableItem2.Drop;
			if (drop != null)
			{
				TableElement tableElement = ((!dictionary.ContainsKey(drop)) ? new TableElement() : dictionary[drop]);
				if (tableElement.Count <= 0)
				{
					tableItem2.Reset();
				}
				else
				{
					tableElement.Count -= (SplitDrop ? 1 : drop.Count);
				}
			}
			else
			{
				tableItem2.Reset();
			}
		}
		if (drops.Count == 0)
		{
			return;
		}
		UpdateActives(_applyIcon);
		int num2 = 0;
		TableElement tableElement2 = null;
		TableItem[] array2 = icons;
		foreach (TableItem tableItem3 in array2)
		{
			if (tableItem3.Drop != null)
			{
				continue;
			}
			if (tableElement2 == null)
			{
				while (num2 < drops.Count)
				{
					tableElement2 = dictionary[drops[num2++]];
					if (tableElement2.Count <= 0)
					{
						tableElement2 = null;
						continue;
					}
					break;
				}
			}
			if (tableElement2 == null)
			{
				break;
			}
			_applyIcon(tableItem3, (T)tableElement2.Item);
			tableItem3.Drop = tableElement2.Item;
			if (tableItem3 == itemActive)
			{
				activeDrop = tableItem3.Drop;
			}
			tableElement2.Count -= (SplitDrop ? 1 : tableElement2.Item.Count);
			if (tableElement2.Count <= 0)
			{
				tableElement2 = null;
			}
		}
	}

	private void UpdateActives<T>(Action<TableItem, T> _applyIcon) where T : EntityProduction
	{
		if (activeDrop == null)
		{
			return;
		}
		TableItem[] array = icons;
		foreach (TableItem tableItem in array)
		{
			if (tableItem.Drop == activeDrop)
			{
				_applyIcon(tableItem, (T)activeDrop);
			}
		}
	}

	private void AnimStop()
	{
		if (AnimRoutine != null)
		{
			StopCoroutine(AnimRoutine);
			if (trans != null)
			{
				trans.localPosition = position;
				trans.localScale = scale;
			}
		}
	}

	private void AnimStart()
	{
		if (Animation != AnimationType.None && AnimRoutine == null && Data != null && Data.GotDrop())
		{
			trans = null;
			DropIndex = 0;
			IEnumerator enumerator = null;
			switch (Animation)
			{
			case AnimationType.Pulsing:
				enumerator = AnimPulse();
				break;
			case AnimationType.Shaking:
				enumerator = AnimShake();
				break;
			case AnimationType.Jumping:
				enumerator = AnimJump();
				break;
			}
			if (enumerator != null)
			{
				AnimRoutine = StartCoroutine(enumerator);
			}
		}
	}

	private bool GetDrop()
	{
		if (Data == null || !Data.GotDrop())
		{
			trans = null;
			return false;
		}
		for (int i = 0; i < icons.Length; i++)
		{
			DropIndex = ++DropIndex % icons.Length;
			if (icons[DropIndex].Drop != null)
			{
				trans = icons[DropIndex].transform;
				scale = trans.localScale;
				position = trans.localPosition;
				return true;
			}
		}
		trans = null;
		return false;
	}

	private void ResetDrop()
	{
		if (trans != null)
		{
			trans.localPosition = position;
			trans.localScale = scale;
		}
	}

	private IEnumerator AnimJump()
	{
		Vector3[] pos = new Vector3[7]
		{
			Vector3.zero,
			Vector3.zero,
			Vector3.up * 0.1f,
			Vector3.up * 0.12f,
			Vector3.up * 0.09f,
			Vector3.zero,
			Vector3.zero
		};
		Vector3[] scl = new Vector3[10]
		{
			Vector3.one,
			new Vector3(1.05f, 0.95f, 1f),
			new Vector3(0.95f, 1.05f, 1f),
			new Vector3(0.99f, 1.01f, 1f),
			Vector3.one,
			new Vector3(0.99f, 1.01f, 1f),
			new Vector3(0.95f, 1.05f, 1f),
			new Vector3(0.93f, 1.1f, 1f),
			new Vector3(1.08f, 0.92f, 1f),
			Vector3.one
		};
		while (Data.GotDrop())
		{
			float progress = 0f;
			while (progress < 1f && !(trans == null))
			{
				trans.localPosition = position + pos.Lerp(progress);
				trans.localScale = Vector3.Scale(scl.Lerp(progress), scale);
				progress += Time.deltaTime * 1.1f;
				yield return null;
			}
			ResetDrop();
			yield return new WaitForSeconds(UnityEngine.Random.Range(1.5f, 3f));
			if (!GetDrop())
			{
				break;
			}
		}
		AnimStop();
	}

	private IEnumerator AnimShake()
	{
		Vector3[] randomPositions = new Vector3[5];
		for (int num = randomPositions.Length - 1; num >= 0; num--)
		{
			randomPositions[num] = Vector2.one.RandomXY(-0.01f, 0.01f);
		}
		while (Data.GotDrop())
		{
			float progress = 0f;
			while (progress < 1f && !(trans == null))
			{
				trans.localPosition = position + randomPositions.Lerp(progress) * Mathf.Sin((float)Math.PI * progress);
				progress += Time.deltaTime;
				yield return null;
			}
			ResetDrop();
			yield return new WaitForSeconds(UnityEngine.Random.Range(1.5f, 3f));
			if (!GetDrop())
			{
				break;
			}
		}
		AnimStop();
	}

	private IEnumerator AnimPulse()
	{
		while (Data.GotDrop())
		{
			float progress = 0f;
			while (progress < 1f && !(trans == null))
			{
				trans.localScale = scale * (1f + 0.1f * Mathf.Sin((float)Math.PI * progress));
				progress += Time.deltaTime;
				yield return null;
			}
			ResetDrop();
			yield return new WaitForSeconds(UnityEngine.Random.Range(1.5f, 3f));
			if (!GetDrop())
			{
				break;
			}
		}
		AnimStop();
	}
}
