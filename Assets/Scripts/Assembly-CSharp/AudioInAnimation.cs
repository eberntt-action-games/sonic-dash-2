using UnityEngine;

public class AudioInAnimation : MonoBehaviour
{
	private void PlaySound(string animationName)
	{
		AudioController.Play(animationName);
	}
}
