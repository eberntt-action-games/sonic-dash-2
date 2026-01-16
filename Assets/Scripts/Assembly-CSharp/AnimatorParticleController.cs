using UnityEngine;

public class AnimatorParticleController : MonoBehaviour
{
	public ParticleSystem Target;

	public void Play()
	{
		Target.Play();
	}

	public void Stop()
	{
		Target.Stop();
	}

	private void Reset()
	{
		Target = GetComponentInChildren<ParticleSystem>();
	}
}
