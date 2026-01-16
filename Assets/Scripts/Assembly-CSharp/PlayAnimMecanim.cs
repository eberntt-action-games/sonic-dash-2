using UnityEngine;

public class PlayAnimMecanim : MonoBehaviour
{
	public Animator Anim;

	public string[] Animations;

	public float CurrentClipIndex = -1f;

	private int previousClip = -1;

	private void Reset()
	{
		Anim = GetComponentInChildren<Animator>();
		Animations = new string[Anim.runtimeAnimatorController.animationClips.Length];
		int num = 0;
		AnimationClip[] animationClips = Anim.runtimeAnimatorController.animationClips;
		foreach (AnimationClip animationClip in animationClips)
		{
			Animations[num++] = animationClip.name;
		}
	}

	private void Update()
	{
		if (!(CurrentClipIndex < 0f))
		{
			int num = Mathf.RoundToInt(CurrentClipIndex);
			if (num != previousClip)
			{
				Anim.Play(Animations.GetClamped(num));
				previousClip = num;
			}
		}
	}
}
