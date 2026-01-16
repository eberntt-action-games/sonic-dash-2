using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Entities;
using Foranj.SDK.Road;
using Foranj.SDK.Tutorial;
using UnityEngine;

[ExecuteInEditMode]
public class VCFreeArea : VCReactor
{
	public BoxCollider Collider;

	public ushort[] EntitiesToIgnore;

	public List<Vector3> RoadsToIgnore = new List<Vector3>();

	public List<Vector3> PathToIgnore = new List<Vector3>();

	[Tooltip("Запускать сценку если какая-то сущность была перенесена на склад")]
	public Tutorial LaunchOnTrigger;

	protected override void OnVersionChanged(Player _player)
	{
		bool flag = false;
		foreach (EntityBase item in _player.Entities.GetEntities().ToList())
		{
			if (!EntitiesToIgnore.Contains(item.ID) && IsInside(item.ViewObjectPosition))
			{
				EntityCategory category = item.EntityData.Category;
				if (category == EntityCategory.Clicker || category == EntityCategory.Garbage)
				{
					item.Destroy();
					continue;
				}
				_player.Entities.AddEntityInStorage(item, true);
				flag = true;
			}
		}
		List<RoadPoint> list = new List<RoadPoint>();
		foreach (RoadPoint value in Path.Instance.Points.Values)
		{
			if (IsInside(value, PathToIgnore))
			{
				list.Add(value);
			}
		}
		Path.Instance.Delete(list);
		list.Clear();
		foreach (RoadPoint value2 in TheRoad.Instance.Points.Values)
		{
			if (IsInside(value2, RoadsToIgnore))
			{
				list.Add(value2);
			}
		}
		TheRoad.Instance.Delete(list);
		if (flag && LaunchOnTrigger != null && _player.IsCurrent())
		{
			LaunchOnTrigger.Begin();
		}
	}

	private bool IsInside(Vector3 _position)
	{
		return Collider != null && _position.IsInside(new Bounds(base.transform.position + Collider.center, Collider.size));
	}

	private bool IsInside(RoadPoint _point, List<Vector3> _ignoreList)
	{
		Vector3 pointToWorld3D = _point.PointToWorld3D;
		foreach (Vector3 _ignore in _ignoreList)
		{
			if ((pointToWorld3D - _ignore).sqrMagnitude <= 0.2f)
			{
				return false;
			}
		}
		return IsInside(pointToWorld3D);
	}

	private new void Reset()
	{
		Collider = GetComponentInChildren<BoxCollider>() ?? base.gameObject.AddComponent<BoxCollider>();
		Collider.isTrigger = true;
	}
}
