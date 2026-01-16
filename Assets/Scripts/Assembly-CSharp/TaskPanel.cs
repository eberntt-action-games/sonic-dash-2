using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.UI;

public class TaskPanel : MonoBehaviour
{
	public Button SpeedUpButton;

	public Text titleText;

	public Image CurrentJobImage;

	public Text CurrentJobCountText;

	public Text TimerText;

	public Text EmptyText;

	public Text boostPrice;

	public GUIList SlotItemsList;

	public Image SpeedupPriceIcon;

	private ComponentJobQueueData _jobData;

	private int lastPrice = -1;

	public void Refresh()
	{
		if (_jobData != null)
		{
			Init(_jobData);
		}
	}

	public void Init(ComponentJobQueueData jobData)
	{
		SlotItemsList.Clear();
		_jobData = jobData;
		int num = jobData.GetQueueSlots() - 1;
		EntityJob currentJob = jobData.GetCurrentJob();
		if (currentJob != null)
		{
			SpeedUpButton.gameObject.SetActive(true);
			CurrentJobImage.enabled = true;
			EmptyText.enabled = false;
			CurrentJobImage.sprite = ItemDatabase.instance[currentJob.ID].icon;
			int count = currentJob.Count;
			if (count > 1)
			{
				CurrentJobCountText.enabled = true;
				CurrentJobCountText.text = "x" + count;
			}
			else
			{
				CurrentJobCountText.enabled = false;
			}
			int i = 0;
			Queue<EntityJob> queue = new Queue<EntityJob>(jobData.GetJobs());
			queue.Dequeue();
			foreach (EntityJob item in queue)
			{
				((TaskItem)SlotItemsList.getElement(i)).Init(item.AsItem.icon);
				i++;
			}
			if (i < num)
			{
				for (; i < num; i++)
				{
					((TaskItem)SlotItemsList.getElement(i)).Init();
				}
			}
			if (base.gameObject.activeInHierarchy && _jobData != null)
			{
				StartCoroutine(UpdateTimer());
			}
			else
			{
				StopCoroutine(UpdateTimer());
			}
		}
		else
		{
			SpeedUpButton.gameObject.SetActive(false);
			CurrentJobImage.enabled = false;
			EmptyText.enabled = true;
			CurrentJobCountText.enabled = false;
			TimerText.enabled = false;
			for (int j = 0; j < num; j++)
			{
				((TaskItem)SlotItemsList.getElement(j)).Init();
			}
		}
		titleText.text = jobData.Entity.EntityData.name.Localize();
		if (_jobData.SlotPrice(num + 2) > 0)
		{
			InitSlotUp();
		}
	}

	private void SpeedUp()
	{
		Payment.Pay(new Item(Player.Current.Items.Gems.id, GamePricing.SpeedUpPrice(_jobData)), StatisticTag.RECIPE_SPEEDUP, delegate
		{
			_jobData.DoCurrentJob();
			Refresh();
		}, null, _jobData.Entity.ViewGameObject);
	}

	private void BuySlot()
	{
		if (_jobData.SlotPurchase())
		{
			Refresh();
		}
		else
		{
			UIBank.ShowPage(Player.Current.Items.Gems.id, StatisticTag.SLOTBUY);
		}
	}

	private void InitSlotUp()
	{
		int num = _jobData.GetQueueSlots() + 1;
		int price = _jobData.SlotPrice(num);
		TaskItem taskItem = (TaskItem)SlotItemsList.getElement(num);
		taskItem.Init(BuySlot, price);
	}

	private void SetTimer()
	{
		float num = _jobData.GetCurrentJob().Timer;
		if (num > 0f)
		{
			TimerText.text = Clocks.SecToTime(num);
		}
		else
		{
			TimerText.enabled = false;
		}
		int num2 = GamePricing.SpeedUpPrice(_jobData);
		if (num2 != lastPrice)
		{
			if (num2 > 0)
			{
				SpeedupPriceIcon.gameObject.SetActive(true);
				boostPrice.text = num2.ToString();
			}
			else
			{
				SpeedupPriceIcon.gameObject.SetActive(false);
				boostPrice.text = Language.Get("free");
			}
		}
		lastPrice = num2;
	}

	private IEnumerator UpdateTimer()
	{
		WaitForSeconds sec = new WaitForSeconds(1f);
		SetTimer();
		TimerText.enabled = true;
		while (_jobData.GetCurrentJob() != null)
		{
			SetTimer();
			yield return sec;
		}
		TimerText.enabled = false;
	}

	private void OnEnable()
	{
		GamePricing.PriceCalculationModified += RefreshTimer;
	}

	private void OnDisable()
	{
		GamePricing.PriceCalculationModified -= RefreshTimer;
	}

	private void RefreshTimer()
	{
		if (_jobData != null && _jobData.GotJob())
		{
			SetTimer();
		}
	}

	public void Open()
	{
		lastPrice = -1;
		SpeedUpButton.onClick.AddListener(SpeedUp);
		base.gameObject.SetActive(true);
	}

	public void Close()
	{
		SpeedUpButton.onClick.RemoveAllListeners();
		base.gameObject.SetActive(false);
	}
}
