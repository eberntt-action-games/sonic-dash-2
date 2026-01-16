using System;
using Foranj.SDK.Entities;
using UnityEngine;

public class ClearableObject : MonoBehaviour, IEntityView
{
	public ClearableObjectItem[] Items = new ClearableObjectItem[0];

	[Range(0f, 1f)]
	[Tooltip("После скольки процентов очискти она будет считаться успешной")]
	public float ClearThreshold = 0.9f;

	[Range(0f, 1f)]
	[Tooltip("После скольки процентов очистки окно очистки закроется автоматически, не дожидась окончания свапа")]
	public float ClearStopThreshold = 1f;

	[Tooltip("Количество попыток сбора, которые нужно, чтобы объект сдался и сам себя расчистил")]
	public int FoolproofLevel = 3;

	private int clearTries;

	private int clearedItems;

	[NonSerialized]
	public EntityBase Owner;

	public float Progress
	{
		get
		{
			return (float)clearedItems / (float)Items.Length;
		}
	}

	public event Action<bool> OnClearEnd;

	public virtual void ClearingBegin()
	{
		clearedItems = 0;
		for (int num = Items.Length - 1; num >= 0; num--)
		{
			Items[num].OnStateChanged += OnStateChanged;
			Items[num].Collider.enabled = true;
			Items[num].Life = 1f;
		}
	}

	public virtual bool ClearingEnd()
	{
		bool flag = ++clearTries >= FoolproofLevel || Progress >= ClearThreshold;
		clearedItems = 0;
		for (int num = Items.Length - 1; num >= 0; num--)
		{
			ClearableObjectItem clearableObjectItem = Items[num];
			clearableObjectItem.OnStateChanged -= OnStateChanged;
			clearableObjectItem.Collider.enabled = false;
			clearableObjectItem.State = (flag ? ClearableObjectItem.ClearState.Cleared : ClearableObjectItem.ClearState.Uncleared);
			Items[num].Life = ((!flag) ? 1f : 0f);
		}
		this.OnClearEnd.Execute(flag);
		return flag;
	}

	private void Awake()
	{
		for (int num = Items.Length - 1; num >= 0; num--)
		{
			Items[num].Owner = this;
		}
	}

	private void OnStateChanged(ClearableObjectItem _item, ClearableObjectItem.ClearState _previousState, ClearableObjectItem.ClearState _clearState)
	{
		bool flag = (int)_previousState >= 2;
		bool flag2 = (int)_clearState >= 2;
		if (flag != flag2)
		{
			clearedItems += (flag2 ? 1 : (-1));
			_item.Collider.enabled = !flag2;
			if (Progress >= ClearStopThreshold)
			{
				ClearingEnd();
			}
		}
	}

	public void Init(EntityBase _base, EntityData _data)
	{
		Owner = _base;
	}
}
