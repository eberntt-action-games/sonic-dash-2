using System;
using System.Collections;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Items;
using UnityEngine;

public class ChristmasTreeView : MonoBehaviour, IEntityView
{
	[Serializable]
	public class LevelImage
	{
		public int TreeLevel;

		public StringHashed StayAnim;

		public StringHashed CompleteAnim;

		public StringHashed HappyAnim;
	}

	public Animator TreeAnim;

	public LevelImage[] Images = new LevelImage[1];

	[NonSerialized]
	public EntityChristmasTree Tree;

	public ChristmasTreePresent[] Presents;

	public ParticleSystem[] LevelUpEffects;

	private int treeLevelVisual;

	private void Awake()
	{
		ChristmasTreePresent[] presents = Presents;
		foreach (ChristmasTreePresent christmasTreePresent in presents)
		{
			christmasTreePresent.gameObject.SetActive(false);
		}
	}

	public void Init(EntityBase _base, EntityData _data)
	{
		Tree = _base as EntityChristmasTree;
		if (!(Tree == null))
		{
			Tree.OnRewardReady += UpdateReward;
			Tree.OnBeforeRewardCollected += PrepareToCollect;
			Tree.OnRewardCollected += OnCollect;
			Tree.OnDecorationUsed += OnLevel;
			treeLevelVisual = Tree.TreeLevel;
			UpdateReward();
		}
	}

	private void OnDestroy()
	{
		if (!(Tree == null))
		{
			Tree.OnBeforeRewardCollected -= PrepareToCollect;
			Tree.OnRewardReady -= UpdateReward;
			Tree.OnRewardCollected -= OnCollect;
			Tree.OnDecorationUsed -= OnLevel;
		}
	}

	private void PrepareToCollect()
	{
		Tree.Player.Items.EffectDelayBegin();
	}

	private void OnCollect()
	{
		StopAllCoroutines();
		StartCoroutine(PlayCollectAnimation());
	}

	private void OnLevel(ItemCraftData _itemCraftData)
	{
		bool flag = GetLevelInfo(treeLevelVisual) != GetLevelInfo(Tree.TreeLevel);
		treeLevelVisual = Tree.TreeLevel;
		if (flag)
		{
			StopAllCoroutines();
			StartCoroutine(PlayLevelUpAnimation());
		}
	}

	private IEnumerator PlayLevelUpAnimation()
	{
		ParticleSystem[] levelUpEffects = LevelUpEffects;
		foreach (ParticleSystem particleSystem in levelUpEffects)
		{
			particleSystem.Play();
		}
		yield return new WaitForSeconds(3f);
		Vector3 scl = TreeAnim.transform.localScale;
		TweenScaleMulti.Begin(TreeAnim.gameObject, 0.5f, scl, Vector3.one, new Vector3(1.2f, 0.9f, 1.2f), new Vector3(1.15f, 0.95f, 1.15f), new Vector3(1.1f, 1.1f, 1.1f), Vector3.one, Vector3.one * 0.25f);
		int cnt = 0;
		while (cnt++ < 5)
		{
			ClickerObjectBase.PlayPuff(TreeAnim.transform.position + Vector3.up * (5 - cnt));
			yield return new WaitForSeconds(0.1f);
		}
		UpdateTreeImage();
		TweenScaleMulti.Begin(TreeAnim.gameObject, 0.2f, scl, Vector3.one * 0.25f, new Vector3(0.9f, 1.2f, 0.9f), new Vector3(1.05f, 0.95f, 1.05f), Vector3.one);
	}

	private IEnumerator PlayCollectAnimation()
	{
		LevelImage info = GetLevelInfo(Tree.TreeLevel);
		TreeAnim.Play(info.HappyAnim.Hash);
		PlayerItems.EffectStack effects = Tree.Player.Items.EffectDelayEnd();
		PlayerItems.EffectStack[] customStacks = new PlayerItems.EffectStack[Presents.Length];
		int i;
		for (i = customStacks.Length - 1; i >= 0; i--)
		{
			customStacks[i] = new PlayerItems.EffectStack();
		}
		i = 0;
		for (int num = effects.Stack.Count - 1; num >= 0; num--)
		{
			PlayerItems.OnItemUpdateStack onItemUpdateStack = effects.Stack[num];
			if (onItemUpdateStack.Count < 0)
			{
				onItemUpdateStack.Object = TreeAnim.gameObject;
			}
			else
			{
				for (int num2 = onItemUpdateStack.Count - 1; num2 >= 0; num2--)
				{
					customStacks[i].Stack.Add(new PlayerItems.OnItemUpdateStack(onItemUpdateStack.ID, 1, Presents[i].gameObject, DisplayType.Drop, onItemUpdateStack.IsFirstItem));
					int num3 = i + 1;
					i = num3 % Presents.Length;
				}
				effects.Stack.RemoveAt(num);
			}
		}
		Tree.Player.Items.EffectDelayExecute(effects);
		yield return new WaitForSeconds(0.4f);
		ClickerObjectBase.PlayPuff(base.transform.position, "Confetti");
		yield return new WaitForSeconds(0.3f);
		for (i = 0; i < Presents.Length; i++)
		{
			StartCoroutine(TakePresent(Presents[i], customStacks[i]));
			yield return new WaitForSeconds(0.2f);
		}
		UpdateTreeImage();
	}

	private IEnumerator TakePresent(ChristmasTreePresent _present, PlayerItems.EffectStack _stack)
	{
		yield return _present.OpenUp();
		AudioController.Play("boxPick");
		Tree.Player.Items.EffectDelayExecute(_stack);
		yield return new WaitForSeconds(1f);
		TweenScaleMulti.Begin(_present.gameObject, 0.5f, _present.transform.localScale, Vector3.one, new Vector3(1.2f, 0.9f, 1.2f), new Vector3(1.15f, 0.95f, 1.15f), new Vector3(1.1f, 1.1f, 1.1f), Vector3.one, Vector3.zero);
		yield return new WaitForSeconds(0.5f);
		ClickerObjectBase.PlayPuff(_present.transform.position);
		_present.gameObject.SetActive(false);
	}

	private void UpdateReward()
	{
		UpdateTreeImage();
		StopAllCoroutines();
		StartCoroutine(ShowBoxes(Tree.RewardReady));
	}

	private LevelImage GetLevelInfo(int _treeLevel)
	{
		for (int num = Images.Length - 1; num >= 0; num--)
		{
			if (_treeLevel >= Images[num].TreeLevel)
			{
				return Images[num];
			}
		}
		return null;
	}

	private void UpdateTreeImage()
	{
		LevelImage levelInfo = GetLevelInfo(Tree.TreeLevel);
		TreeAnim.Play((!Tree.RewardReady) ? levelInfo.StayAnim.Hash : levelInfo.CompleteAnim.Hash);
	}

	private IEnumerator ShowBoxes(bool _isVisible)
	{
		WaitForSeconds waiter = new WaitForSeconds(0.1f);
		ChristmasTreePresent[] presents = Presents;
		foreach (ChristmasTreePresent o in presents)
		{
			o.gameObject.SetActive(_isVisible);
			yield return waiter;
		}
	}
}
