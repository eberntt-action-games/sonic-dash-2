using Spine;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Spine/SkeletonAnimation")]
public class SkeletonAnimation : SkeletonRenderer, ISkeletonAnimation
{
	public Spine.AnimationState state;

	[SerializeField]
	private string _animationName;

	public bool loop;

	public float timeScale = 1f;

	public Skeleton Skeleton
	{
		get
		{
			return skeleton;
		}
	}

	public string AnimationName
	{
		get
		{
			if (!valid)
			{
				Debug.LogWarning("You tried access AnimationName but the SkeletonAnimation was not valid. Try checking your Skeleton Data for errors.");
				return null;
			}
			TrackEntry current = state.GetCurrent(0);
			return (current != null) ? current.Animation.Name : null;
		}
		set
		{
			if (!(_animationName == value))
			{
				_animationName = value;
				if (!valid)
				{
					Debug.LogWarning("You tried to change AnimationName but the SkeletonAnimation was not valid. Try checking your Skeleton Data for errors.");
				}
				else if (value == null || value.Length == 0)
				{
					state.ClearTrack(0);
				}
				else
				{
					state.SetAnimation(0, value, loop);
				}
			}
		}
	}

	public event UpdateBonesDelegate UpdateLocal
	{
		add
		{
			_UpdateLocal += value;
		}
		remove
		{
			_UpdateLocal -= value;
		}
	}

	public event UpdateBonesDelegate UpdateWorld
	{
		add
		{
			_UpdateWorld += value;
		}
		remove
		{
			_UpdateWorld -= value;
		}
	}

	public event UpdateBonesDelegate UpdateComplete
	{
		add
		{
			_UpdateComplete += value;
		}
		remove
		{
			_UpdateComplete -= value;
		}
	}

	protected event UpdateBonesDelegate _UpdateLocal;

	protected event UpdateBonesDelegate _UpdateWorld;

	protected event UpdateBonesDelegate _UpdateComplete;

	public override void Reset()
	{
		base.Reset();
		if (valid)
		{
			state = new Spine.AnimationState(skeletonDataAsset.GetAnimationStateData());
			if (_animationName != null && _animationName.Length > 0)
			{
				state.SetAnimation(0, _animationName, loop);
				Update(0f);
			}
		}
	}

	public virtual void Update()
	{
		Update(Time.deltaTime);
	}

	public virtual void Update(float deltaTime)
	{
		if (valid)
		{
			deltaTime *= timeScale;
			skeleton.Update(deltaTime);
			state.Update(deltaTime);
			state.Apply(skeleton);
			if (this._UpdateLocal != null)
			{
				this._UpdateLocal(this);
			}
			skeleton.UpdateWorldTransform();
			if (this._UpdateWorld != null)
			{
				this._UpdateWorld(this);
				skeleton.UpdateWorldTransform();
			}
			if (this._UpdateComplete != null)
			{
				this._UpdateComplete(this);
			}
		}
	}
}
