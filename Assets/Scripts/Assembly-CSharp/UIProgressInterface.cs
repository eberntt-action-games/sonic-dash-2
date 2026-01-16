using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Plugins;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.UI;

public class UIProgressInterface : WindowBase, ITargetedWindow
{
	[SerializeField]
	private Text titleText;

	[SerializeField]
	private MainSlider slider;

	[SerializeField]
	private Text timeText;

	[SerializeField]
	private Button speedUpButton;

	[SerializeField]
	private GameObject priceIcon;

	[SerializeField]
	private Text priceText;

	[SerializeField]
	private RectTransform massSpeedupPanel;

	[SerializeField]
	private Image massSpeedupIcon;

	[SerializeField]
	private Text massSpeedupCount;

	[SerializeField]
	private Button massSpeedUpButton;

	[SerializeField]
	private GameObject massPriceIcon;

	[SerializeField]
	private Text massPriceText;

	[SerializeField]
	private Button videoSpeedUpButton;

	[SerializeField]
	private string massSpeedupEffect = "castSuccess";

	private int max = 60;

	private ComponentJobQueueData[] jobsData;

	private ComponentJobQueueData firstJob;

	private int activeJobs;

	[SerializeField]
	[Tooltip("Максимум сущностей, которые можно ускорить за просмотр рекламы")]
	private int maxAddSpeedup = 7;

	private Action<bool> onSpeedUp;

	private Func<bool, int> speedUpPrice;

	private int lastPrice = -1;

	private int lastMassPrice = -1;

	private void RefreshFirstJob()
	{
		ComponentJobQueueData componentJobQueueData = firstJob;
		if (firstJob != null)
		{
			firstJob.OnProduceUpdate -= JobUpdate;
			firstJob.OnProduceBegin -= JobBegin;
			firstJob.OnProduceFinish -= JobFinish;
		}
		activeJobs = 0;
		firstJob = null;
		if (jobsData == null)
		{
			return;
		}
		bool flag = jobsData.Length > 0 && jobsData.First().Entity.EntityData.Category == EntityCategory.Animal;
		int num = int.MaxValue;
		for (int num2 = jobsData.Length - 1; num2 >= 0; num2--)
		{
			ComponentJobQueueData componentJobQueueData2 = jobsData[num2];
			if (componentJobQueueData2 != null && componentJobQueueData2.GotJob())
			{
				EntityJob currentJob = componentJobQueueData2.GetCurrentJob();
				activeJobs++;
				int timer = currentJob.Timer;
				if (!flag || timer < num)
				{
					firstJob = jobsData[num2];
					num = timer;
				}
			}
		}
		if (firstJob != null)
		{
			firstJob.OnProduceUpdate += JobUpdate;
			firstJob.OnProduceBegin += JobBegin;
			firstJob.OnProduceFinish += JobFinish;
		}
		if (componentJobQueueData != firstJob && firstJob != null)
		{
			JobBegin(firstJob, firstJob.GetCurrentJob());
		}
	}

	protected override void Awake()
	{
		base.Awake();
		speedUpButton.onClick.AddListener(delegate
		{
			ComponentJobQueueData componentJobQueueData = firstJob;
			Action<bool> action = onSpeedUp;
			Close();
			firstJob = componentJobQueueData;
			action.Execute(false);
			if (!base.IsOpened)
			{
				firstJob = null;
			}
		});
		massSpeedUpButton.onClick.AddListener(delegate
		{
			Action<bool> action = onSpeedUp;
			Close();
			action.Execute(true);
		});
		videoSpeedUpButton.onClick.AddListener(delegate
		{
			AdsForanj.ShowRewardVideo(delegate(bool _isOk)
			{
				if (_isOk)
				{
					VideoSpeedUp(jobsData);
					Close();
				}
				else
				{
					SoaringText.instance.Init(Language.Get("ads_skipped"));
					Close();
				}
			});
		});
	}

	private void VideoSpeedUp(ComponentJobQueueData[] _jobs)
	{
		DoJobs(_jobs);
		float radius = 1f;
		Vector3 mid = Vector3.zero;
		foreach (ComponentJobQueueData componentJobQueueData in _jobs)
		{
			mid += componentJobQueueData.Entity.ViewObjectWorldPosition;
		}
		mid /= (float)_jobs.Length;
		foreach (ComponentJobQueueData componentJobQueueData2 in _jobs)
		{
			Vector3 viewObjectWorldPosition = componentJobQueueData2.Entity.ViewObjectWorldPosition;
			radius = Math.Max(radius, (viewObjectWorldPosition - mid).sqrMagnitude);
		}
		radius = Mathf.Min(Mathf.Sqrt(radius), 10f);
		GUIManager.Instance.CallTimeout(delegate
		{
			Transform transform = ClickerObjectBase.PlayPuff(mid, massSpeedupEffect);
			transform.transform.localScale = new Vector3(radius, radius, radius);
		}, 0.1f);
	}

	public void SetMax(int _max)
	{
		max = _max;
	}

	public void SetProgress(int _seconds, bool _instant = true)
	{
		timeText.text = Clocks.SecToTime(_seconds);
		if (_instant)
		{
			slider.value = (float)(max - _seconds) / (float)max;
		}
		else
		{
			slider.SetAnimated((float)(max - _seconds) / (float)max, 0.5f, Easing.easeOutElastic);
		}
		priceText.gameObject.SetActive(speedUpPrice != null);
		if (speedUpPrice == null)
		{
			return;
		}
		int num = speedUpPrice(false);
		if (num != lastPrice)
		{
			if (num > 0)
			{
				priceIcon.SetActive(true);
				priceText.text = num.ToString();
			}
			else
			{
				priceIcon.SetActive(false);
				priceText.text = Language.Get("free");
			}
		}
		lastPrice = num;
		if (!massSpeedupPanel.gameObject.activeSelf)
		{
			return;
		}
		num = speedUpPrice(true);
		if (num != lastMassPrice)
		{
			if (num > 0)
			{
				massPriceIcon.SetActive(true);
				massPriceText.text = num.ToString();
			}
			else
			{
				massPriceIcon.SetActive(false);
				massPriceText.text = Language.Get("free");
			}
		}
		lastMassPrice = num;
	}

	public void Subscribe(ComponentJobQueueData[] _jobsData)
	{
		Unsubscribe();
		jobsData = _jobsData;
		RefreshFirstJob();
		if (firstJob == null)
		{
			Debug.Log("No job data found");
			Close();
		}
	}

	public void Unsubscribe()
	{
		if (jobsData != null)
		{
			jobsData = null;
			RefreshFirstJob();
		}
	}

	private void JobFinish(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		SetProgress(0);
		Close();
	}

	private void JobBegin(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		if (_entityJob != null)
		{
			RefreshFirstJob();
			massSpeedupPanel.gameObject.SetActive(activeJobs > 1);
			if (massSpeedupPanel.gameObject.activeSelf)
			{
				massSpeedupCount.text = string.Format("x{0}", activeJobs);
			}
			SetMax(_entityJob.Length);
			SetProgress(_entityJob.Timer);
		}
	}

	private void JobUpdate(ComponentJobQueueData _componentJobQueueData, EntityJob _entityJob)
	{
		SetProgress(_entityJob.Timer, false);
	}

	private int SpeedUpPrice(ComponentJobQueueData[] _jobs, bool _isMass)
	{
		if (!_isMass)
		{
			return GamePricing.SpeedUpPrice(firstJob);
		}
		return GamePricing.SpeedUpPrice(_jobs);
	}

	private void SpeedUp(ComponentJobQueueData[] _jobs, bool _isMass)
	{
		if (!(_isMass ? TrySpeedUp(_jobs) : TrySpeedUp(firstJob)))
		{
			UIBank.ShowPage(ItemDatabase.instance.bankCurrencyId, StatisticTag.RECIPE_SPEEDUP);
		}
	}

	public static bool TrySpeedUp(ComponentJobQueueData _job)
	{
		if (_job == null || _job.Entity == null || !_job.GotJob())
		{
			return true;
		}
		EntityBase entity = _job.Entity;
		EntityBase nextByCategory = entity.GetNextByCategory(true, _job.GetCurrentJob().ID);
		if (!_job.SpeedUp())
		{
			return false;
		}
		if (nextByCategory != null && entity.EntityData.Category != EntityCategory.Clicker)
		{
			nextByCategory.GetData<ComponentMapObjectData>().OnObjectSelect();
		}
		return true;
	}

	public static bool TrySpeedUp(ComponentJobQueueData[] _jobs)
	{
		int count = GamePricing.SpeedUpPrice(_jobs);
		if (Player.Current.Items.RemoveItem(ItemDatabase.instance.bankCurrencyId, count, _jobs[0].Entity.ViewGameObject, StatisticTag.RECIPE_SPEEDUP))
		{
			DoJobs(_jobs);
			return true;
		}
		return false;
	}

	private static void DoJobs(ComponentJobQueueData[] _jobs)
	{
		ComponentJobQueueData[] array = _jobs.ToArray();
		ComponentJobQueueData[] array2 = array;
		foreach (ComponentJobQueueData componentJobQueueData in array2)
		{
			componentJobQueueData.DoCurrentJob();
		}
	}

	public override bool Open(EntityBase _entity)
	{
		if (_entity == null)
		{
			return false;
		}
		return Open(new EntityBase[1] { _entity });
	}

	public bool Open(IList<EntityBase> _entities)
	{
		if (_entities == null || _entities.Count == 0)
		{
			return false;
		}
		ComponentJobQueueData[] array = new ComponentJobQueueData[_entities.Count];
		for (int num = _entities.Count - 1; num >= 0; num--)
		{
			array[num] = _entities[num].GetData<ComponentJobQueueData>();
		}
		return Open(array);
	}

	public bool Open(ComponentJobQueueData[] _jobs)
	{
		if (_jobs == null || _jobs.Length == 0)
		{
			return false;
		}
		if (AdsForanj.RewardVideoReady() && _jobs.Length > maxAddSpeedup)
		{
			Array.Resize(ref _jobs, maxAddSpeedup);
		}
		Subscribe(_jobs);
		if (firstJob != null && (Open() || base.IsOpened))
		{
			onSpeedUp = delegate(bool _b)
			{
				SpeedUp(_jobs, _b);
			};
			speedUpPrice = (bool _b) => SpeedUpPrice(_jobs, _b);
			titleText.enabled = true;
			titleText.text = ((firstJob.Entity.EntityData.Category != EntityCategory.Farm) ? firstJob.Entity.EntityData.name.CapitalLocalize() : firstJob.GetCurrentJob().AsItem.name.CapitalLocalize());
			massSpeedupIcon.sprite = firstJob.Entity.EntityData.icon;
			JobBegin(firstJob, firstJob.GetCurrentJob());
			if (AdsForanj.RewardVideoReady())
			{
				massSpeedUpButton.gameObject.SetActive(false);
				videoSpeedUpButton.gameObject.SetActive(true);
			}
			else
			{
				massSpeedUpButton.gameObject.SetActive(true);
				videoSpeedUpButton.gameObject.SetActive(false);
			}
			return true;
		}
		Close();
		Unsubscribe();
		return false;
	}

	public bool Open(long _finishTime, int _length, string _name = null, Action _onSpeedUp = null, Func<int> _speedupPrice = null)
	{
		if (Clocks.time > _finishTime)
		{
			return false;
		}
		if (!Open())
		{
			return false;
		}
		if (_name != null)
		{
			titleText.enabled = true;
			titleText.text = _name;
		}
		else
		{
			titleText.enabled = false;
		}
		speedUpButton.gameObject.SetActive(_onSpeedUp != null);
		massSpeedupPanel.gameObject.SetActive(false);
		if (_onSpeedUp != null)
		{
			onSpeedUp = delegate
			{
				_onSpeedUp.Execute();
			};
		}
		else
		{
			onSpeedUp = null;
		}
		if (_speedupPrice != null)
		{
			speedUpPrice = (bool _b) => _speedupPrice();
		}
		else
		{
			speedUpPrice = (bool _b) => GamePricing.SpeedUpPrice(_finishTime);
		}
		StartCoroutine(RTimer(_finishTime, _length));
		return true;
	}

	private IEnumerator RTimer(long _finishTime, int _length)
	{
		SetMax(_length);
		SetProgress((int)(_finishTime - Clocks.time));
		yield return null;
		WaitForSeconds waiter = new WaitForSeconds(1f);
		while (_finishTime > Clocks.time)
		{
			SetProgress((int)(_finishTime - Clocks.time), false);
			yield return waiter;
		}
		Close();
	}

	public static void HideTitle()
	{
		GUIElement<WindowBase>.GetElement<UIProgressInterface>().titleText.gameObject.SetActive(false);
	}

	public override void OnOpen()
	{
		GamePricing.PriceCalculationModified += RefreshTimer;
	}

	private void RefreshTimer()
	{
		EntityJob entityJob = ((firstJob == null) ? null : firstJob.GetCurrentJob());
		if (entityJob != null)
		{
			SetProgress(entityJob.Timer);
		}
	}

	public override void OnClose()
	{
		onSpeedUp = null;
		GamePricing.PriceCalculationModified -= RefreshTimer;
		Unsubscribe();
		StopAllCoroutines();
	}

	public EntityBase[] GetTargets()
	{
		if (jobsData == null)
		{
			return null;
		}
		EntityBase[] array = new EntityBase[jobsData.Length];
		for (int num = jobsData.Length - 1; num >= 0; num--)
		{
			array[num] = jobsData[num].Entity;
		}
		return array;
	}
}
