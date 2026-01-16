using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Foranj.SDK;
using UnityEngine;

public class Boat : Vehicle
{
	public static Boat instance;

	private ParticleSystem particleSystem;

	[SerializeField]
	private float cooldown;

	protected override void Awake()
	{
		base.Awake();
		instance = this;
		particleSystem = GetComponentInChildren<ParticleSystem>();
	}

	protected override void Start()
	{
		Player.OnLoaded += OnLoad;
	}

	protected void OnLoad(Player player, bool first)
	{
		StopCoroutine("StartPathRoutine");
		base.transform.position = path[path.nodes.Length - 1];
		base.transform.rotation = Quaternion.LookRotation(path[path.nodes.Length - 1] - path[path.nodes.Length - 2]);
		base.available = true;
	}

	private void OnEnable()
	{
		ToggleWiggle(true);
	}

	protected override void PathBegin()
	{
		base.PathBegin();
		ToggleTilt(true);
		particleSystem.Play();
	}

	protected override void PathDone()
	{
		ToggleTilt(false);
		particleSystem.Stop();
		if (!(path.nodes[path.nodes.Length - 1].transform.position == base.transform.position) && cooldown < 0f)
		{
			StopCoroutine("PathDoneRoutine");
			StartCoroutine("PathDoneRoutine");
		}
		else
		{
			base.PathDone();
		}
	}

	private IEnumerator PathDoneRoutine()
	{
		while (cooldown > 0f)
		{
			yield return new WaitForSeconds(1f);
		}
		_003CPathDone_003E__BaseCallProxy0();
	}

	private void OnTap()
	{
		UnityEngine.Debug.Log("tap");
	}

	[CompilerGenerated]
	[DebuggerHidden]
	private void _003CPathDone_003E__BaseCallProxy0()
	{
		base.PathDone();
	}
}
