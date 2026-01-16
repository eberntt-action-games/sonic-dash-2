using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemDropInterface : WindowBase, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	private Image itemImage;

	public float time = 3f;

	public static ItemDropInterface instance;

	private Action drop;

	private List<Item> queue = new List<Item>();

	public void Show(int id, int count, bool isNew = true)
	{
		if (Payment.DidPaid)
		{
			drop = null;
			queue.Clear();
			return;
		}
		if (isNew)
		{
			bool flag = false;
			foreach (Item item in queue)
			{
				if (item.id == id)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				queue.Add(new Item(id, count));
			}
		}
		drop = delegate
		{
			if (queue.Count != 0)
			{
				int currentAmount = Player.Current.Items.ItemCount(queue[0].id);
				HUD.instance.SetupResourceParticles(queue[0].id, Vector3.zero, queue[0].Count, currentAmount);
				queue.Remove(queue[0]);
				if (queue.Count >= 1)
				{
					Show(queue[0].id, queue[0].Count, false);
				}
			}
		};
		GUIManager.Instance.OpenWindowQueued<ItemDropInterface>(null);
	}

	public override bool Open(EntityBase _entity)
	{
		if (queue.Count > 0)
		{
			itemImage.sprite = queue[0].Data.icon;
			return base.Open(_entity);
		}
		return false;
	}

	public override void OnOpen()
	{
		GUIVignette.Show(5f);
		GameCamera.instance.preClick += OnPreClick;
		StartCoroutine(Wait());
	}

	public override void OnClose()
	{
		GUIVignette.Hide(5f);
		GameCamera.instance.preClick -= OnPreClick;
		drop.Execute();
	}

	private void OnPreClick()
	{
		StopAllCoroutines();
		Close();
	}

	protected override void Awake()
	{
		instance = this;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		Close();
	}

	public IEnumerator Wait()
	{
		yield return new WaitForSeconds(time);
		Close();
	}
}
