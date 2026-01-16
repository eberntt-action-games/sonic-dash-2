using UnityEngine;

public class PlaySoundMechanim : MonoBehaviour
{
	public void Play(string _name)
	{
		if (!string.IsNullOrEmpty(_name))
		{
			AudioController.Play(_name, base.transform.position);
		}
	}
}
