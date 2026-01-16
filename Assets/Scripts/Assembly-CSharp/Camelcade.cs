using System;
using Foranj.SDK.Entities;
using UnityEngine;
using UnityEngine.EventSystems;

public class Camelcade : Vehicle, IEntityView, IClickable, IEventSystemHandler
{
	[SerializeField]
	[Tooltip("Обычная скорость")]
	private float defaultSpeed = 1f;

	[SerializeField]
	[Tooltip("Скорость при возвращении за кристаллы")]
	private float speedUpSpeed = 0.5f;

	private bool isSpeedUp;

	[NonSerialized]
	public EntityCamelcadeStation Owner;

	public Carriage[] Carriages;

	public void Init(EntityBase _base, EntityData _data)
	{
		Owner = _base as EntityCamelcadeStation;
		ToggleWiggle(false);
		if (Owner == null)
		{
			return;
		}
		if (Owner.Cooldown < 0)
		{
			SetCarriegesCollider(false);
		}
		Owner.Unsuscribe();
		for (int i = 0; i < Carriages.Length; i++)
		{
			Carriage obj = Carriages[i];
			obj.OnComplete = (Action<EntityPort.Request>)Delegate.Combine(obj.OnComplete, new Action<EntityPort.Request>(Owner.OnComplete));
		}
		if (!(Owner != null))
		{
			return;
		}
		Owner.OnGenerate += delegate
		{
			for (int j = 0; j < Carriages.Length; j++)
			{
				Carriages[j].Init(Owner.GetRequests()[j]);
			}
		};
	}

	protected void OnDestroy()
	{
		onReturnOnce = null;
		if (!(Owner == null) && Carriages != null)
		{
			Carriage[] carriages = Carriages;
			foreach (Carriage carriage in carriages)
			{
				carriage.OnComplete = (Action<EntityPort.Request>)Delegate.Remove(carriage.OnComplete, new Action<EntityPort.Request>(Owner.OnComplete));
			}
			StopAllCoroutines();
		}
	}

	protected override void Start()
	{
	}

	public override void Send(EventHandler _onReturn = null)
	{
		if (base.available && unlocked)
		{
			IsGoingBack = true;
			onReturnOnce = _onReturn;
			speed = defaultSpeed;
			isSpeedUp = false;
			SetCarriagesScale(1);
			SetDefaultPosition();
			Set(path.reverseNodes);
		}
	}

	public void Summon(EventHandler _onReturn = null, bool _speedUp = false)
	{
		if (!base.available && unlocked)
		{
			onReturnOnce = _onReturn;
			IsGoingBack = false;
			isSpeedUp = _speedUp;
			iTween.Stop(base.gameObject);
			base.transform.position = path[0];
			speed = ((!_speedUp) ? defaultSpeed : speedUpSpeed);
			SetCarriagesScale(-1);
			Set(path.nodes);
		}
	}

	protected override void Set(Transform[] _currentPath)
	{
		iTween.Stop(base.gameObject);
		PathBegin();
		float num = 0f;
		for (int i = 1; i < _currentPath.Length - 1; i++)
		{
			num += Vector3.Distance(_currentPath[i].position, _currentPath[i - 1].position);
		}
		iTween.MoveTo(base.gameObject, iTween.Hash("path", _currentPath, "time", num / speed, "looktime", 0.5f, "easetype", iTween.EaseType.linear, "oncomplete", "PathDone"));
	}

	protected override void PathDone()
	{
		base.available = !IsGoingBack;
		if (base.available)
		{
			OnReturn();
			SetCarriegesCollider(true);
			SetCarriagesScale(1);
		}
	}

	protected override void PathBegin()
	{
		SetCarriegesCollider(false);
		base.PathBegin();
	}

	public void SetDefaultPosition()
	{
		base.transform.position = path[path.count - 1];
	}

	private void SetCarriegesCollider(bool _enable)
	{
		Carriage[] carriages = Carriages;
		foreach (Carriage carriage in carriages)
		{
			carriage.MyCollider.enabled = _enable;
			carriage.Go(isSpeedUp);
		}
	}

	public void InitCarriages()
	{
		if (!unlocked)
		{
			Carriage[] carriages = Carriages;
			foreach (Carriage carriage in carriages)
			{
				carriage.Clear();
			}
			return;
		}
		int num = 0;
		int num2 = Carriages.Length;
		EntityPort.Request[] requests = Owner.GetRequests();
		foreach (EntityPort.Request request in requests)
		{
			if (num < num2)
			{
				Carriages[num].Init(request);
				num++;
			}
		}
	}

	private void SetCarriagesScale(int _scale)
	{
		Carriage[] carriages = Carriages;
		foreach (Carriage carriage in carriages)
		{
			carriage.SetScale(new Vector3((float)_scale * 0.6f, 0.6f, 0.6f));
		}
	}

	public void OnTap()
	{
		if (Owner != null)
		{
			Owner.TakeRewards();
		}
	}
}
