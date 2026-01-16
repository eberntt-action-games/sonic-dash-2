using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class TiledArea : TiledAreaBase
{
	[Tooltip("Закрышивает неоткрытые территории вместо открытых")]
	public bool InvertSelection;

	private bool _isInit;

	protected override void Awake()
	{
		base.Awake();
		Area.OnGlobalUnlocked += Recalculate;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Area.OnGlobalUnlocked -= Recalculate;
	}

	private void Recalculate(Area _area, bool _b)
	{
		StopAllCoroutines();
		StartCoroutine(UpdateRoutine());
	}

	private IEnumerator UpdateRoutine()
	{
		yield return null;
		yield return null;
		List<GridNode> nodes = new List<GridNode>();
		if (!InvertSelection)
		{
			foreach (Area item in AreaManager.instance.AreasUnlocked)
			{
				nodes.AddRange(item.Nodes);
			}
		}
		else
		{
			foreach (Area area in AreaManager.instance.Areas)
			{
				if (!area.Unlocked)
				{
					nodes.AddRange(area.Nodes);
				}
			}
		}
		if (_isInit)
		{
			ApplySoft(nodes);
		}
		else
		{
			Apply(nodes);
		}
		_isInit = true;
	}
}
