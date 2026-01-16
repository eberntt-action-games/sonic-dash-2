using System.Collections;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;
using UnityEngine.EventSystems;

public class FlyingShip : Vehicle, IEntityView, IClickable, IEventSystemHandler
{
	public static FlyingShip instance;

	public float defaultSpeed = 5f;

	public float speedUpSpeed = 10f;

	[SerializeField]
	protected BezierPath pathFirst;

	[SerializeField]
	protected ParticleSystem Effect;

	private EntityPort port;

	private Vector3 lookVector;

	protected virtual EntityPort Port
	{
		get
		{
			return port;
		}
		set
		{
			port = value;
		}
	}

	public override bool unlocked
	{
		get
		{
			return Port.Level <= Player.Current.level;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		Player.OnAfterLoaded += PlayerOnOnAfterLoaded;
		instance = this;
	}

	public void Init(EntityBase _base, EntityData _data)
	{
		Port = _base as EntityPort;
	}

	public IEnumerator PlayEffect()
	{
		yield return new WaitForSeconds(2f);
		Effect.Play();
	}

	protected void OnDestroy()
	{
		Port = null;
		Player.OnAfterLoaded -= PlayerOnOnAfterLoaded;
	}

	private void PlayerOnOnAfterLoaded(Player player, bool b)
	{
		if (b)
		{
			Start();
		}
	}

	protected override void Start()
	{
		base.Start();
		Effect.Stop();
	}

	public void StartShip()
	{
		base.transform.position = pathFirst[0];
		Set(pathFirst.nodes);
		StartCoroutine(ShowShip());
	}

	private IEnumerator ShowShip()
	{
		yield return new WaitForSeconds(2f);
		GameCamera.instance.Zoom(GameCamera.ZoomLevel.Normal);
		GameCamera.instance.Follow(base.transform);
	}

	public void OnTap()
	{
		if (Player.Active.IsCurrent() && !(Port == null) && unlocked)
		{
			Port.OnSelect(true);
		}
	}

	protected override void PathBegin()
	{
		ToggleWiggle(false);
		ToggleTilt(false);
		StartCoroutine(PlayEffect());
		StopCoroutine(PlaySound());
		StartCoroutine((!base.available) ? PlaySound(11) : PlaySound(1));
		base.PathBegin();
	}

	protected override void PathDone()
	{
		Effect.Stop();
		speed = defaultSpeed;
		ToggleWiggle(true);
		base.available = !IsGoingBack;
		if (!base.available)
		{
			IsGoingBack = false;
			IsPathReversed = false;
		}
		else
		{
			OnReturn();
			collider.enabled = true;
		}
	}

	private IEnumerator PlaySound(int delayBeforeStart = 0)
	{
		yield return new WaitForSeconds(delayBeforeStart);
		AudioController.Play("shipFly");
		yield return new WaitForSeconds(3.9f);
		AudioController.Stop("shipFly");
	}

	public void SpeedUp(EventHandler onReturn = null)
	{
		speed = speedUpSpeed;
		base.gameObject.transform.position = path.nodes[0].position;
		Summon(onReturn);
		ReturnTime = -1L;
	}

	protected override void OnMove(Transform _trans, Vector3 _positionPrevious, Vector3 _positionCurrent, Quaternion _nodeRotation)
	{
		Vector3 normalized = (_positionCurrent - _positionPrevious).normalized;
		lookVector = Vector3.Lerp(lookVector, normalized, 0.2f);
		_trans.localRotation = Quaternion.LookRotation(lookVector, Vector3.up);
	}
}
