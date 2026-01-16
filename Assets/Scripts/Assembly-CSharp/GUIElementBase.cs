using System;
using UnityEngine;

public abstract class GUIElementBase : MonoBehaviour
{
	protected Action onThisOpened;

	protected Action onThisClosed;

	public event Action OnThisOpened
	{
		add
		{
			onThisOpened = (Action)Delegate.Combine(onThisOpened, value);
		}
		remove
		{
			onThisOpened = (Action)Delegate.Remove(onThisOpened, value);
		}
	}

	public event Action OnThisClosed
	{
		add
		{
			onThisClosed = (Action)Delegate.Combine(onThisClosed, value);
		}
		remove
		{
			onThisClosed = (Action)Delegate.Remove(onThisClosed, value);
		}
	}
}
