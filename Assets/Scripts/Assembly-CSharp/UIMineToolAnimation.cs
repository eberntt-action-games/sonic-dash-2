using System.Collections;
using UnityEngine;

public class UIMineToolAnimation : MonoBehaviour
{
	[Tooltip("Аниматор инструмента")]
	public Animator Anim;

	[Tooltip("Эффект, проигрывающийся на блоке при применении на него инструмента")]
	public ParticleSystem BlockDestructionEffect;

	private bool isAnimated;

	public UIMine Owner { get; set; }

	private void Reset()
	{
		Anim = GetComponentInChildren<Animator>();
	}

	public virtual IEnumerator PlayAnimation(EntityMine.Tile[] _tiles)
	{
		isAnimated = true;
		yield return null;
		AnimatorStateInfo state = Anim.GetCurrentAnimatorStateInfo(0);
		yield return new WaitForSeconds(state.length * (1f - state.normalizedTime));
		foreach (EntityMine.Tile tile in _tiles)
		{
			Vector2 gridPosition = Owner.GetGridPosition(tile.X, tile.Y, false);
			ParticleSystem component = Object.Instantiate(BlockDestructionEffect.gameObject).GetComponent<ParticleSystem>();
			component.transform.SetParent(Owner.OresLayout, false);
			((RectTransform)component.transform).anchoredPosition = gridPosition;
			Object.Destroy(component.gameObject, component.main.duration);
		}
		StartCoroutine(DoDestroy());
	}

	private IEnumerator DoDestroy()
	{
		float time = 0f;
		Transform trans = base.transform;
		Vector3 scl = trans.localScale;
		while (time < 1f)
		{
			trans.localScale = scl * Easing.easeInOutCirc(1f, 0f, time);
			time += Time.deltaTime * 3f;
			yield return null;
		}
		Object.Destroy(base.gameObject);
	}

	private void OnDisable()
	{
		if (isAnimated)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public static IEnumerator PlayAnimation(UIMine _mine, EntityMine.Tile _target, EntityMineSettings.Tool _tool, EntityMine.Tile[] _tiles = null)
	{
		if (!(_tool.ToolPrefab == null))
		{
			UIMineToolAnimation obj = Object.Instantiate(_tool.ToolPrefab.gameObject).GetComponent<UIMineToolAnimation>();
			obj.Owner = _mine;
			RectTransform trans = (RectTransform)obj.transform;
			trans.SetParent(_mine.OresLayout, false);
			trans.anchoredPosition = _mine.GetGridPosition(_target.X, _target.Y, false);
			obj.gameObject.SetActive(true);
			if (_tiles == null)
			{
				_tiles = _tool.Logic.GetTargets(_target.Owner, _target.X, _target.YLocal);
			}
			IEnumerator routine = obj.PlayAnimation(_tiles);
			do
			{
				yield return routine.Current;
			}
			while (routine.MoveNext());
		}
	}
}
