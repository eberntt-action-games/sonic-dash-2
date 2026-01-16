using System;
using UnityEngine;
using UnityEngine.UI;

public class TrainItemPrefab : LoadItemPrefab
{
	[SerializeField]
	protected Animator doorAnimation;

	[SerializeField]
	protected Image loadItemImage;

	private bool isLoaded;

	public override bool LoadedItem
	{
		set
		{
			if (value)
			{
				if (!isLoaded)
				{
					doorAnimation.CrossFade("Close", 0f);
					isLoaded = true;
				}
				else
				{
					doorAnimation.CrossFade("SetClose", 0f);
				}
			}
			base.LoadedItem = value;
		}
	}

	public override void Init(OtherQuestTask quest, Action refresh)
	{
		base.Init(quest, refresh);
		loadItemImage.sprite = image.sprite;
		loadItemImage.enabled = false;
	}

	public void ResetPrefab()
	{
		isLoaded = false;
	}
}
