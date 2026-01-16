using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using Foranj.SDK.Tools;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
	[Serializable]
	protected class ItemSound
	{
		[Id(typeof(ItemDatabase))]
		public int id;

		public string soundID;
	}

	[Serializable]
	protected class EntitySound
	{
		[Id(typeof(EntityDatabase))]
		public int id;

		public string soundID;
	}

	public static SoundManager instance;

	[SerializeField]
	protected ItemSound[] soundsOnGet;

	[SerializeField]
	protected ItemSound[] soundsOnSpend;

	[SerializeField]
	protected ItemSound[] toolSounds;

	[SerializeField]
	protected EntitySound[] soundsOnIdle;

	[SerializeField]
	protected EntitySound[] soundsOnStart;

	[SerializeField]
	protected string congrats;

	private long nextAnimalSound;

	public static bool sfx { get; private set; }

	public static bool music { get; private set; }

	private void Awake()
	{
		instance = this;
		InitializeSettings();
		Player.Current.Items.ItemUpdatedEventEnd += OnItemUpdate;
		Player.OnLevelUp += delegate
		{
			if (sfx && Player.Current.Loaded)
			{
				AudioController.Play(congrats);
			}
		};
		EntityBuilder.OnGlobalBuilt += OnEntityBuild;
		PlayerItems.Storage.OnStorageUpdate += OnStorageUpdate;
		GameCamera.OnClickEntity += delegate(Transform clicked, bool isLongProgress)
		{
			if (!AudioController.IsPlaying("tap") && !isLongProgress)
			{
				AudioController.Play("tap");
			}
			return clicked;
		};
		nextAnimalSound = Clocks.time + 10;
	}

	private void Update()
	{
		if (Player.Current.Loaded && nextAnimalSound <= Clocks.time && soundsOnIdle.Length != 0)
		{
			EntitySound entitySound = soundsOnIdle[UnityEngine.Random.Range(0, soundsOnIdle.Length)];
			List<EntityBase> entities = Player.Current.Entities.GetEntities(entitySound.id);
			if (entities.Count > 0)
			{
				AudioController.Play(entitySound.soundID);
				nextAnimalSound = Clocks.time + 7;
			}
			else
			{
				nextAnimalSound = Clocks.time + 1;
			}
		}
	}

	private void OnStorageUpdate(PlayerItems.Storage _storage, GameObject _obj)
	{
		AudioController.Play(congrats);
	}

	private void OnEntityBuild(EntityBase ent, bool timed)
	{
		if (ent.EntityData.Category != EntityCategory.Farm && ent.EntityData.Category != EntityCategory.Clicker && sfx && timed && Player.Current.Loaded)
		{
			AudioController.Play(congrats);
		}
	}

	public void PlayToolSound(ItemData item)
	{
		if (item == null)
		{
			return;
		}
		ItemSound[] array = toolSounds;
		foreach (ItemSound itemSound in array)
		{
			if (itemSound.id == item.id)
			{
				AudioController.Play(itemSound.soundID);
				break;
			}
		}
	}

	private void OnItemUpdate(int id, int count, GameObject _gameObject, DisplayType _type, bool _isFirstTime)
	{
		if (!sfx || !Player.Current.Loaded)
		{
			return;
		}
		if (count > 0)
		{
			ItemSound[] array = soundsOnGet;
			foreach (ItemSound itemSound in array)
			{
				if (itemSound.id == id)
				{
					AudioController.Play(itemSound.soundID);
				}
			}
		}
		else
		{
			if (count >= 0)
			{
				return;
			}
			if (_gameObject != null && _gameObject.GetComponent<EntityView>() != null)
			{
				EntitySound[] array2 = soundsOnStart;
				foreach (EntitySound entitySound in array2)
				{
					if (entitySound.id == _gameObject.GetComponent<EntityView>().Entity.EntityData.id)
					{
						AudioController.Play(entitySound.soundID);
						return;
					}
				}
			}
			ItemSound[] array3 = soundsOnSpend;
			foreach (ItemSound itemSound2 in array3)
			{
				if (itemSound2.id == id)
				{
					AudioController.Play(itemSound2.soundID);
				}
			}
		}
	}

	public static void ToggleSound(bool value)
	{
		sfx = value;
		AudioController.SetCategoryVolume("SFX", sfx ? 1 : 0);
		PlayerPrefs.SetInt("SFX", sfx ? 1 : 0);
		PlayerPrefs.Save();
	}

	public static void ToggleMusic(bool value)
	{
		music = value;
		if (music)
		{
			PlayMusic();
		}
		else
		{
			StopMusic();
		}
		PlayerPrefs.SetInt("Music", music ? 1 : 0);
		PlayerPrefs.Save();
	}

	private static void PlayMusic()
	{
		AudioController.SetCategoryVolume("Music", 1f);
		AudioController.PlayMusic(AudioController.GetCategory("Music").AudioItems[0].Name);
		instance.StopCoroutine("StopMusicRoutine");
	}

	private static void StopMusic()
	{
		AudioController.StopMusic(1f);
		if (instance.gameObject.activeInHierarchy)
		{
			instance.StopCoroutine("StopMusicRoutine");
			instance.StartCoroutine("StopMusicRoutine");
		}
		else
		{
			AudioController.SetCategoryVolume("Music", 0f);
		}
	}

	private IEnumerator StopMusicRoutine()
	{
		yield return new WaitForSeconds(1f);
		AudioController.SetCategoryVolume("Music", 0f);
	}

	private static void InitializeSettings()
	{
		if (!PlayerPrefs.HasKey("SFX"))
		{
			PlayerPrefs.SetInt("SFX", 1);
		}
		if (!PlayerPrefs.HasKey("Music"))
		{
			PlayerPrefs.SetInt("Music", 1);
		}
		bool value = PlayerPrefs.GetInt("SFX") == 1;
		bool value2 = PlayerPrefs.GetInt("Music") == 1;
		ToggleSound(value);
		ToggleMusic(value2);
	}

	public static void SustainSound(ref PoolableReference<AudioObject> sound, string audioItemName, Vector3 position)
	{
		AudioObject audioObject = null;
		if (sound != null)
		{
			audioObject = sound.Get();
		}
		if (audioObject == null || !audioObject.IsPlaying())
		{
			sound = new PoolableReference<AudioObject>(AudioController.Play(audioItemName, position));
		}
		else
		{
			audioObject.transform.position = position;
		}
	}

	public static bool InterruptSound(ref PoolableReference<AudioObject> sound)
	{
		AudioObject audioObject = null;
		if (sound != null)
		{
			audioObject = sound.Get();
		}
		if (audioObject != null && audioObject.IsPlaying())
		{
			audioObject.Stop();
			return true;
		}
		return false;
	}

	public static bool FadeOutSound(ref PoolableReference<AudioObject> sound)
	{
		AudioObject audioObject = null;
		if (sound != null)
		{
			audioObject = sound.Get();
		}
		if (audioObject != null && audioObject.IsPlaying())
		{
			audioObject.stopAfterFadeOut = true;
			audioObject.FadeOut(1f);
			return true;
		}
		return false;
	}
}
