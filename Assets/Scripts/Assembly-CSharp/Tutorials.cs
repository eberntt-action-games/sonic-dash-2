using System;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Tutorial;

public class Tutorials : PlayerStored
{
	public new const string NameShort = "tut";

	public new const string NameFull = "Tutorials";

	private static readonly List<Tutorial> Active;

	private readonly Dictionary<string, int> playCount = new Dictionary<string, int>();

	private static WeakReference<Tutorials> current;

	private static bool executeEvents;

	public static Tutorials Current
	{
		get
		{
			return current ?? (current = Player.Current.GetComponent<Tutorials>());
		}
	}

	public static event Action<Tutorial, int> OnBegin;

	public static event Action<Tutorial, int> OnEnd;

	public static event Action OnUpdate;

	static Tutorials()
	{
		Active = new List<Tutorial>();
		executeEvents = true;
		Player.CanSave += PlayerOnCanSave;
	}

	private static void PlayerOnCanSave(ref bool _canSave)
	{
		bool flag = true;
		for (int num = Active.Count - 1; num >= 0; num--)
		{
			if (!Active[num].IsWeak)
			{
				flag = false;
				break;
			}
		}
		_canSave &= flag;
	}

	private void Awake()
	{
		if (Player.Active.IsCurrent())
		{
			Player.OnBeforeLoad += CancelingPlaying;
		}
		else
		{
			base.gameObject.SetActive(false);
		}
	}

	private void OnDestroy()
	{
		Player.OnBeforeLoad -= CancelingPlaying;
	}

	private void CancelingPlaying(Player _player, bool _isFirstLoad)
	{
		if (!_isFirstLoad || !_player.IsCurrent())
		{
			executeEvents = false;
			for (int num = Active.Count - 1; num >= 0; num--)
			{
				Active[num].Break();
			}
			executeEvents = true;
		}
	}

	public static void Begin(Tutorial _tutorial)
	{
		Active.Add(_tutorial);
		int num = Current.playCount.Request(_tutorial.SavegameKey, 0) + 1;
		Current.playCount[_tutorial.SavegameKey] = num;
		Tutorials.OnBegin.Execute(_tutorial, num);
	}

	public static void Stop(Tutorial _tutorial)
	{
		Active.Remove(_tutorial);
		if (executeEvents)
		{
			Tutorials.OnEnd.Execute(_tutorial, Current.playCount.Request(_tutorial.SavegameKey, 0));
		}
	}

	public static bool IsPlaying(Tutorial _tutorial)
	{
		return Active.Contains(_tutorial);
	}

	public static int PlayCount(Tutorial _tutorial)
	{
		if (_tutorial == null)
		{
			return 0;
		}
		return Current.playCount.Request(_tutorial.SavegameKey, 0);
	}

	public static void PlayeCountSet(Tutorial _tutorial, int _count)
	{
		Current.playCount.Replace(_tutorial.SavegameKey, _count);
	}

	private void Update()
	{
		Tutorials.OnUpdate.Execute();
	}

	public override JsonObject Serialize()
	{
		JsonObject jsonObject = new JsonObject();
		foreach (KeyValuePair<string, int> item in playCount)
		{
			if (!string.IsNullOrEmpty(item.Key) && item.Value > 0)
			{
				jsonObject.Add(item.Key, item.Value);
			}
		}
		return jsonObject;
	}

	public override void Deserialize(JsonObject _data)
	{
		playCount.Clear();
		if (_data == null)
		{
			return;
		}
		foreach (KeyValuePair<string, object> _datum in _data)
		{
			playCount.Add(_datum.Key, _datum.Value.Cast(0));
		}
	}
}
