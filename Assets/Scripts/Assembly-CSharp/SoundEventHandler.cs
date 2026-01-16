using System;
using Foranj.SDK;
using UnityEngine;

public class SoundEventHandler : MonoBehaviour
{
	private AudioObject player;

	public void playSound(string _soundID)
	{
		if (SoundManager.sfx && Player.Active.Loaded && !string.IsNullOrEmpty(_soundID))
		{
			if (player != null)
			{
				stopSound();
			}
			player = AudioController.Play(_soundID, base.transform);
			if (!(player == null))
			{
				AudioObject audioObject = player;
				audioObject.completelyPlayedDelegate = (AudioObject.AudioEventDelegate)Delegate.Remove(audioObject.completelyPlayedDelegate, new AudioObject.AudioEventDelegate(OnSoundEnded));
				AudioObject audioObject2 = player;
				audioObject2.completelyPlayedDelegate = (AudioObject.AudioEventDelegate)Delegate.Combine(audioObject2.completelyPlayedDelegate, new AudioObject.AudioEventDelegate(OnSoundEnded));
			}
		}
	}

	public void stopPermanent(float fade = -1f)
	{
		stopSound(fade);
	}

	public void stopSound(float fade = -1f)
	{
		if (!(player == null))
		{
			AudioObject audioObject = player;
			audioObject.completelyPlayedDelegate = (AudioObject.AudioEventDelegate)Delegate.Remove(audioObject.completelyPlayedDelegate, new AudioObject.AudioEventDelegate(OnSoundEnded));
			bool flag = fade > 0f;
			player.stopAfterFadeOut = flag;
			if (flag)
			{
				player.Stop(fade);
			}
			else
			{
				player.Stop();
			}
			player = null;
		}
	}

	private void OnSoundEnded(AudioObject finished)
	{
		finished.completelyPlayedDelegate = (AudioObject.AudioEventDelegate)Delegate.Remove(finished.completelyPlayedDelegate, new AudioObject.AudioEventDelegate(OnSoundEnded));
		player = null;
	}

	private void OnDestroy()
	{
		stopSound();
	}
}
