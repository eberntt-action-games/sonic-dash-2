using Foranj.SDK;
using UnityEngine;

public abstract class VCReactor<TPack> : MonoBehaviour where TPack : VCPackBase
{
	public TPack[] Packs = new TPack[0];

	protected virtual void OnEnable()
	{
		Player.OnVersionChanged += CallVersionChanged;
	}

	protected virtual void OnDisable()
	{
		Player.OnVersionChanged -= CallVersionChanged;
	}

	private void CallVersionChanged(Player _player, GameVersion _gameVersion)
	{
		OnVersionChanged();
		TPack[] packs = Packs;
		foreach (TPack val in packs)
		{
			if (Player.VersionCurrent >= val.UpdateTo && _player.VersionLoaded < val.UpdateTo)
			{
				ApplyPack(_player, val);
			}
		}
	}

	protected virtual void OnVersionChanged()
	{
	}

	protected virtual void ApplyPack(Player _player, TPack _pack)
	{
	}
}
public abstract class VCReactor : MonoBehaviour
{
	public GameVersion TargetVersion;

	protected virtual void OnEnable()
	{
		Player.OnVersionChanged += CallVersionChanged;
	}

	protected virtual void OnDisable()
	{
		Player.OnVersionChanged -= CallVersionChanged;
	}

	private void CallVersionChanged(Player _player, GameVersion _gameVersion)
	{
		if (_gameVersion < TargetVersion && GameVersion.Current >= TargetVersion)
		{
			OnVersionChanged(_player);
		}
	}

	protected virtual void OnVersionChanged(Player _player)
	{
	}

	protected virtual void Reset()
	{
		TargetVersion = GameVersion.Current;
	}
}
