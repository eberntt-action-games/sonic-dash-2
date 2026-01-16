using System.Collections.Generic;
using UnityEngine;

public class FarmBarnAppearance : MonoBehaviour
{
	[SerializeField]
	private Animator animator;

	[SerializeField]
	private List<string> customAnimationStates = new List<string>();

	[SerializeField]
	private List<string> idleAnimationStates = new List<string>();

	private Transform myTransform;

	private Vector3 rightVector3;

	private Vector3 forwardVector3;

	private bool reverted;

	protected static readonly Dictionary<string, int> customStateToHash = new Dictionary<string, int>
	{
		{
			"Idle",
			Hash.idIdle
		},
		{
			"Idle1",
			Hash.idIdle1
		},
		{
			"Idle2",
			Hash.idIdle2
		},
		{
			"Idle3",
			Hash.idIdle3
		},
		{
			"Move",
			Hash.idMove
		}
	};

	private readonly List<Transform> transforms = new List<Transform>();

	private Vector3[] positions;

	private Quaternion[] rotations;

	private bool[] activeFlags;

	private bool Reverted
	{
		set
		{
			if (reverted != value)
			{
				Vector3 localScale = myTransform.localScale;
				localScale.x = Mathf.Abs(localScale.x) * ((!value) ? 1f : (-1f));
				myTransform.localScale = localScale;
				reverted = value;
			}
		}
	}

	protected void CheckAnimDirection(Vector3 targetPosition, Vector3 startPosition)
	{
		Vector3 normalized = (targetPosition - startPosition).normalized;
		float num = Vector3.Dot(rightVector3, normalized);
		float num2 = Vector3.Dot(forwardVector3, normalized);
		if (Mathf.Abs(num2) > 0.01f)
		{
			if (Mathf.Abs(num2) > Mathf.Abs(num))
			{
				Reverted = num2 < 0f;
			}
			else
			{
				Reverted = num < 0f;
			}
		}
		else if (Mathf.Abs(num) > 0.001f)
		{
			Reverted = num < 0f;
		}
	}

	protected void Awake()
	{
		if (animator == null)
		{
			animator = GetComponent<Animator>();
		}
		if (!(animator == null))
		{
			for (int i = 0; i < customAnimationStates.Count; i++)
			{
				SetHash(customAnimationStates[i]);
			}
			myTransform = base.transform;
			rightVector3 = Camera.main.transform.right;
			forwardVector3 = Camera.main.transform.forward.normalized;
			reverted = Mathf.Abs(myTransform.localScale.x) < 0f;
			SavePose();
		}
	}

	protected void SetHash(string stateName)
	{
		if (!customStateToHash.ContainsKey(stateName))
		{
			customStateToHash[stateName] = Animator.StringToHash(stateName);
		}
	}

	public void TriggerState(int activeStateID)
	{
		LoadPose();
		animator.CrossFade(activeStateID, 0f);
	}

	public void OnMove(Vector3 targetPosition, Vector3 startPosition, float speed = 1f)
	{
		CheckAnimDirection(targetPosition, startPosition);
		TriggerState(Hash.idMove);
	}

	public void OnStop()
	{
		if (idleAnimationStates.Count > 0)
		{
			TriggerState(customStateToHash[idleAnimationStates[Random.Range(0, idleAnimationStates.Count)]]);
		}
	}

	private void SavePose()
	{
		GetComponentsInChildren(true, transforms);
		transforms.Remove(base.transform);
		positions = new Vector3[transforms.Count];
		rotations = new Quaternion[transforms.Count];
		activeFlags = new bool[transforms.Count];
		for (int i = 0; i < transforms.Count; i++)
		{
			positions[i] = transforms[i].localPosition;
			rotations[i] = transforms[i].localRotation;
			activeFlags[i] = transforms[i].gameObject.activeSelf;
		}
	}

	private void LoadPose()
	{
		if (transforms != null)
		{
			for (int i = 0; i < transforms.Count; i++)
			{
				transforms[i].localPosition = positions[i];
				transforms[i].localRotation = rotations[i];
				transforms[i].gameObject.SetActive(activeFlags[i]);
			}
		}
	}
}
