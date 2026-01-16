using System;
using System.Collections;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Tools;
using UnityEngine;
using UnityEngine.UI;

public class DeskShipController : MonoBehaviour, IEntityView
{
	public Text TimeText;

	private EntityPort port;

	private bool speedUp;

	public BoatBoxes BoxPrefab;

	[VectorPositioner]
	public Vector3[] BoxPositions;

	private BoatBoxes[] boatBoxes;

	private Coroutine loadBoxesRoutine;

	private void Start()
	{
		speedUp = true;
	}

	private void Update()
	{
	}

	private IEnumerator SetTime()
	{
		WaitForSeconds sec = new WaitForSeconds(1f);
		while (port.NextArriveTime > 0)
		{
			TimeText.text = Clocks.SecToTime(port.NextArriveTime - Clocks.time);
			yield return sec;
		}
		TimeText.text = string.Empty;
	}

	public void Init(EntityBase _base, EntityData _data)
	{
		port = _base as EntityPort;
		if (!(port == null))
		{
			port.OnShipReturn += Refresh;
			port.OnShipReturn += Load;
			port.OnShipSend += HideBoxes;
			port.OnRewardTaken += Refresh;
			port.OnGotReward += Refresh;
			port.OnGotReward += Load;
			BoatBoxes[] array = this.boatBoxes;
			foreach (BoatBoxes boatBoxes in array)
			{
				boatBoxes.Owner = port;
				boatBoxes.OnComplete = (Action<EntityPort.Request>)Delegate.Combine(boatBoxes.OnComplete, new Action<EntityPort.Request>(OnComplete));
			}
			Refresh();
		}
	}

	private void OnDestroy()
	{
		if (!(port == null))
		{
			port.OnShipSend -= HideBoxes;
			port.OnShipReturn -= Refresh;
			port.OnShipReturn -= Load;
			port.OnRewardTaken -= Refresh;
			port.OnGotReward -= Refresh;
			port.OnGotReward -= Load;
			BoatBoxes[] array = this.boatBoxes;
			foreach (BoatBoxes boatBoxes in array)
			{
				boatBoxes.OnComplete = (Action<EntityPort.Request>)Delegate.Remove(boatBoxes.OnComplete, new Action<EntityPort.Request>(OnComplete));
			}
		}
	}

	private void Refresh()
	{
		InitBoxes();
		if (port.NextArriveTime > 0)
		{
			HideBoxes();
		}
	}

	private void HideBoxes()
	{
		if (port.NextArriveTime > 0)
		{
			BoatBoxes[] array = this.boatBoxes;
			foreach (BoatBoxes boatBoxes in array)
			{
				boatBoxes.Hide();
			}
		}
	}

	private void OnComplete(EntityPort.Request request)
	{
		Player.Current.Tasks.QuestComplete(request.BaseQuest);
		if (port.TrySendShip())
		{
			SpawnPool spawnPool = PoolManager.Pools["particles"];
			Transform transform = spawnPool.Spawn("Puff");
			transform.transform.position = base.transform.position;
			ParticleSystem[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystem>(true);
			foreach (ParticleSystem particleSystem in componentsInChildren)
			{
				particleSystem.Play();
			}
			spawnPool.Despawn(transform, 4f);
		}
	}

	private void Awake()
	{
		BoxPrefab.gameObject.SetActive(false);
		BoatBoxes boatBoxes = BoxPrefab;
		this.boatBoxes = new BoatBoxes[BoxPositions.Length];
		for (int num = BoxPositions.Length - 1; num >= 0; num--)
		{
			if (boatBoxes == null)
			{
				boatBoxes = UnityEngine.Object.Instantiate(BoxPrefab.gameObject).GetComponent<BoatBoxes>();
				boatBoxes.transform.SetParent(BoxPrefab.transform.parent, false);
			}
			boatBoxes.transform.position = BoxPositions[num];
			this.boatBoxes[num] = boatBoxes;
			boatBoxes.gameObject.SetActive(true);
			boatBoxes.transform.localScale = Vector3.zero;
			boatBoxes = null;
		}
	}

	public BoatBoxes GetBox(EntityPort.Request request)
	{
		return boatBoxes.ToList().Find((BoatBoxes x) => x.TargetRequest == request);
	}

	private void Load()
	{
		if (port.Level <= Player.Current.level)
		{
			this.StartCoroutine(LoadBoxes(), ref loadBoxesRoutine);
		}
	}

	private IEnumerator LoadBoxes()
	{
		int max = ((port.GetRequests().Length <= boatBoxes.Length) ? port.GetRequests().Length : boatBoxes.Length);
		for (int i = 0; i < max; i++)
		{
			boatBoxes[i].Load();
			yield return new WaitForSeconds(0.5f);
		}
		loadBoxesRoutine = null;
	}

	private void InitBoxes()
	{
		if (port.Level > Player.Current.level || !Player.Current.IsCurrent())
		{
			HideBoxes();
			return;
		}
		int num = 0;
		EntityPort.Request[] requests = port.GetRequests();
		BoatBoxes[] array = this.boatBoxes;
		foreach (BoatBoxes boatBoxes in array)
		{
			EntityPort.Request request = ((num >= requests.Length) ? null : requests[num]);
			boatBoxes.Init(request);
			num++;
		}
	}
}
