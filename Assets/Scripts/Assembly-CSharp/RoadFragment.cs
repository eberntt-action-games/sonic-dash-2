using System;
using System.Collections;
using Foranj.SDK.Items;
using Foranj.SDK.Road;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[ExecuteInEditMode]
public class RoadFragment : RoadBase
{
	private void Awake()
	{
		base.Init(new Vector2[1] { Vector2.zero });
		RoadPointSettings[] settings = TheRoad.Instance.Settings;
		ReBuild(true, settings);
	}

	protected override void CheckCross(RoadPoint roadPoint)
	{
		throw new NotImplementedException();
	}

	protected override void RefreshFlags()
	{
		throw new NotImplementedException();
	}

	protected override void EditModeOn()
	{
		throw new NotImplementedException();
	}

	protected override void EditModeOff()
	{
		throw new NotImplementedException();
	}

	public override void SetTags(RoadPoint roadPoint)
	{
	}

	public override IEnumerator Delete()
	{
		throw new NotImplementedException();
	}

	protected override Item GetPrice()
	{
		throw new NotImplementedException();
	}
}
