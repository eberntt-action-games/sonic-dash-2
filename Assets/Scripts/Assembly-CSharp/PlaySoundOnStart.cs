using UnityEngine;

public class PlaySoundOnStart : MonoBehaviour
{
	public string audioID;

	public bool PlayOnStart = true;

	private void Start()
	{
		if (PlayOnStart)
		{
			Play();
		}
	}

	public void Play()
	{
		if (!string.IsNullOrEmpty(audioID))
		{
			AudioController.Play(audioID, base.transform);
		}
	}
}
