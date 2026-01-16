using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Pathfinding;
using UnityEngine;

namespace Foranj.SDK.Road
{
	[ExecuteInEditMode]
	public class Path : RoadBase
	{
		public static Path Instance;

		public RoadFlagBase[] Flags;

		public BubbleGroup DeleteButton;

		private List<RoadPoint> RoadCrossPoints = new List<RoadPoint>();

		private void Awake()
		{
			Instance = this;
		}

		private void Start()
		{
			GameCamera.instance.preClick += PreClick;
			GameCamera.OnClick += MapClick;
			PlayerData.SerializationSubscribe("pathPoints", Serialize, Deserialize);
		}

		protected override void ReCalPointTypes()
		{
			if (TheRoad.Instance != null)
			{
				for (int i = 0; i < Points.Values.Count; i++)
				{
					RoadPoint roadPoint = Points.Values.ToArray()[i];
					roadPoint.Type = RoadPointType.None;
					if (HavePoint(roadPoint.Point + new Vector2(CellWidth, 0f)))
					{
						roadPoint.Type++;
					}
					if (HavePoint(roadPoint.Point + new Vector2(0f - CellWidth, 0f)))
					{
						roadPoint.Type += 2;
					}
					if (HavePoint(roadPoint.Point + new Vector2(0f, 0f - CellHeight)))
					{
						roadPoint.Type += 4;
					}
					if (HavePoint(roadPoint.Point + new Vector2(0f, CellHeight)))
					{
						roadPoint.Type += 8;
					}
				}
			}
			else
			{
				base.ReCalPointTypes();
			}
		}

		public void MapClickEdit(Vector2 worldPoint)
		{
			RoadPoint roadPoint = new RoadPoint(GameCamera.instance.ScreenPointToNavCoord(worldPoint), this);
			if (roadPoint.IsAvailible() && !HavePoint(roadPoint.Point))
			{
				base.CurrentPoint = roadPoint;
				StartCoroutine(AutomaticBuild());
			}
		}

		private void PreClick()
		{
			Ray ray = GameCamera.instance.camera.MouseRay();
			RaycastHit hitInfo;
			if (!Physics.Raycast(ray, out hitInfo, 500f, LayersManager.clickable) || hitInfo.transform != DeleteButton.bubbles[0].transform)
			{
				DeleteButton.gameObject.SetActive(false);
			}
		}

		private void MapClick(Transform obj)
		{
			if (!Player.Active.IsCurrent())
			{
				return;
			}
			Ray ray = GameCamera.instance.camera.MouseRay();
			RaycastHit hitInfo;
			if (!(obj == null) || Physics.Raycast(ray, out hitInfo, 500f, LayersManager.clickable))
			{
				return;
			}
			SelectRoadPart();
			if (base.CurrentPoint == null || base.CurrentPoint.NotDeleted)
			{
				return;
			}
			DeleteButton.gameObject.SetActive(true);
			DeleteButton.transform.position = new Vector3(base.CurrentPoint.PointToWorld.x, 2f, base.CurrentPoint.PointToWorld.y);
			BubbleButton component = DeleteButton.bubbles[0].GetComponent<BubbleButton>();
			component.onClick = (Action)Delegate.Combine(component.onClick, (Action)delegate
			{
				UIConfirmAction uIConfirmAction = GUIManager.Instance.OpenWindow<UIConfirmAction>();
				uIConfirmAction.Init(delegate
				{
					StartCoroutine(Delete());
					DeleteButton.gameObject.SetActive(false);
				}, delegate
				{
					DeleteButton.gameObject.SetActive(false);
				}, "delete_road");
			});
		}

		protected override IEnumerator AutomaticBuild(List<GraphNode> disabledNodes = null)
		{
			yield return null;
			RoadPoint endPoint = GetSortedByDistancePoints(base.CurrentPoint).First();
			if (disabledNodes != null)
			{
				foreach (GraphNode disabledNode in disabledNodes)
				{
					disabledNode.Walkable = false;
				}
			}
			Seeker seeker = base.gameObject.GetComponent<Seeker>() ?? base.gameObject.AddComponent<Seeker>();
			seeker.StartPath(base.CurrentPoint.PointToWorld3D, endPoint.PointToWorld3D, delegate(Pathfinding.Path p)
			{
				if (disabledNodes != null)
				{
					foreach (GraphNode disabledNode2 in disabledNodes)
					{
						disabledNode2.Walkable = true;
					}
				}
				StartCoroutine(OnAfterPathFind(p));
			});
		}

		private IEnumerator OnAfterPathFind(Pathfinding.Path p)
		{
			yield return null;
			if (p.vectorPath.Count == 0 && base.EditMode)
			{
				p.vectorPath.Add(base.CurrentPoint.PointToWorld3D);
			}
			foreach (Vector3 item in p.vectorPath)
			{
				RoadPoint roadPoint = new RoadPoint(item, this);
				if (!HavePoint(roadPoint.Point) && roadPoint.IsAvailible())
				{
					GraphNode graphNode = roadPoint.GetPointNodes().First();
					if (graphNode.Tag != 0)
					{
						roadPoint.IsCross = true;
					}
					base.AddPoint(roadPoint);
					if (base.EditMode)
					{
						UnconfirmedPoints.Add(roadPoint);
					}
				}
			}
			if (!base.EditMode)
			{
				_003CConfirmChanges_003E__BaseCallProxy0(false);
			}
			else
			{
				GUIManager.Instance.GetWindow<UIRoadEditInterface>().UpdateText(GetPrice());
				RefreshFlags();
			}
			ReBuild();
		}

		protected override Item GetPrice()
		{
			int num = 0;
			foreach (RoadPoint unconfirmedPoint in UnconfirmedPoints)
			{
				bool flag = false;
				foreach (RoadPoint value in TheRoad.Instance.Points.Values)
				{
					if (value.NodesContainPoint(unconfirmedPoint))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					num++;
				}
			}
			return new Item(base.RoadBuilder.Pack.itemType, num * base.RoadBuilder.Pack.price);
		}

		public void AddPoint(Vector3 worldPoint)
		{
			AddPoint(new RoadPoint(worldPoint, this));
		}

		public void AddPoint(RoadPoint newPoint, bool _automaticBuild = true)
		{
			if (!newPoint.IsAvailible() || HavePoint(newPoint.Point))
			{
				return;
			}
			base.CurrentPoint = newPoint;
			if (_automaticBuild)
			{
				StartCoroutine(AutomaticBuild());
			}
			else
			{
				List<GraphNode> pointNodes = newPoint.GetPointNodes();
				if (pointNodes.Count == 0)
				{
					return;
				}
				GraphNode graphNode = pointNodes.First();
				if (graphNode.Tag != 0)
				{
					return;
				}
				base.AddPoint(newPoint);
				if (base.EditMode)
				{
					CheckCross(newPoint);
					UnconfirmedPoints.Add(newPoint);
				}
				ReBuild();
				RefreshFlags();
				GUIManager.Instance.GetWindow<UIRoadEditInterface>().UpdateText(GetPrice());
			}
			if (!base.EditMode)
			{
				EditModeOn();
			}
		}

		public void Delete(IEnumerable<RoadPoint> points, bool rebuild = true)
		{
			foreach (RoadPoint point in points)
			{
				RemovePoint(point);
			}
			if (rebuild)
			{
				ReBuild();
			}
		}

		public override IEnumerator Delete()
		{
			yield return null;
			foreach (RoadPoint item in GetLine(base.CurrentPoint))
			{
				RemovePoint(item);
				DeleteTags(item);
				foreach (RoadPoint value in TheRoad.Instance.Points.Values)
				{
					TheRoad.Instance.SetTags(value);
				}
			}
			if (TheRoad.Instance != null)
			{
				TheRoad.Instance.RefreshCrosses();
			}
			ReBuild();
		}

		public void DeleteAll()
		{
			base.CurrentPoint = null;
			foreach (RoadPoint value in Points.Values)
			{
				DeleteTags(value);
			}
			if (TheRoad.Instance != null)
			{
				TheRoad.Instance.RefreshCrosses();
			}
			base.Init(InitPoints);
			ReBuild();
		}

		protected override void EditModeOn()
		{
			if (base.CurrentPoint != null)
			{
				WindowBackground.Instance.MapClick += MapClickEdit;
				UIRoadEditInterface uIRoadEditInterface = GUIManager.Instance.OpenWindow<UIRoadEditInterface>();
				uIRoadEditInterface.Init(delegate
				{
					ConfirmChanges();
				}, CancelChanges);
				RoadFlagBase[] flags = Flags;
				foreach (RoadFlagBase roadFlagBase in flags)
				{
					roadFlagBase.gameObject.SetActive(true);
				}
			}
		}

		protected override void EditModeOff()
		{
			WindowBase.Close<UIRoadEditInterface>();
			WindowBackground.Instance.MapClick -= MapClickEdit;
			RoadFlagBase[] flags = Flags;
			foreach (RoadFlagBase roadFlagBase in flags)
			{
				roadFlagBase.gameObject.SetActive(false);
			}
		}

		protected override void CheckCross(RoadPoint targetPoint)
		{
			if (!(TheRoad.Instance != null))
			{
				return;
			}
			foreach (RoadPoint value in TheRoad.Instance.Points.Values)
			{
				if (!value.NodesContainPoint(targetPoint))
				{
					continue;
				}
				bool flag = false;
				foreach (RoadPoint value2 in TheRoad.Instance.Points.Values)
				{
					if (value.NodesContainPoint(value2))
					{
						flag = true;
						break;
					}
				}
				if (flag && !value.IsCross && (value.Type == RoadPointType.LineLR || value.Type == RoadPointType.LineUD))
				{
					value.IsCross = true;
					RoadCrossPoints.Add(value);
					TheRoad.Instance.ReBuild();
				}
			}
		}

		protected override void RefreshFlags()
		{
			Flags[0].MoveToDefault();
		}

		public override void ConfirmChanges(bool forced = false)
		{
			ReBuild();
			int num = 0;
			foreach (RoadPoint unconfirmedPoint in UnconfirmedPoints)
			{
				num++;
				foreach (RoadPoint value in TheRoad.Instance.Points.Values)
				{
					if (value.NodesContainPoint(unconfirmedPoint))
					{
						num--;
						break;
					}
				}
			}
			if (!forced && !base.RoadBuilder.TakeMoney(num, delegate
			{
				ConfirmChanges(true);
			}, CancelChanges))
			{
				return;
			}
			foreach (RoadPoint roadCrossPoint in RoadCrossPoints)
			{
				roadCrossPoint.IsCross = true;
			}
			RoadCrossPoints.Clear();
			if (TheRoad.Instance != null)
			{
				TheRoad.Instance.RefreshCrosses();
			}
			EditModeOff();
			base.ConfirmChanges();
		}

		public override void CancelChanges()
		{
			foreach (RoadPoint roadCrossPoint in RoadCrossPoints)
			{
				roadCrossPoint.IsCross = false;
			}
			RoadCrossPoints.Clear();
			if (TheRoad.Instance != null)
			{
				TheRoad.Instance.ReBuild();
			}
			base.CancelChanges();
			EditModeOff();
			ReBuild();
		}

		public override bool HaveNeiberhoods(RoadPoint pathPoint)
		{
			foreach (RoadPoint value in TheRoad.Instance.Points.Values)
			{
				string key = PointAddress(pathPoint.Point + new Vector2(CellWidth, 0f));
				if (Points.ContainsKey(key) && !value.NodesContainPoint(Points[key]))
				{
					return true;
				}
				key = PointAddress(pathPoint.Point + new Vector2(0f - CellWidth, 0f));
				if (Points.ContainsKey(key) && !value.NodesContainPoint(Points[key]))
				{
					return true;
				}
				key = PointAddress(pathPoint.Point + new Vector2(0f, 0f - CellHeight));
				if (Points.ContainsKey(key) && !value.NodesContainPoint(Points[key]))
				{
					return true;
				}
				key = PointAddress(pathPoint.Point + new Vector2(0f, CellHeight));
				if (Points.ContainsKey(key) && !value.NodesContainPoint(Points[key]))
				{
					return true;
				}
			}
			return false;
		}

		protected override RoadPoint[] GetSortedByDistancePoints(RoadPoint currentPoint)
		{
			List<RoadPoint> list = Points.Values.ToList();
			List<RoadPoint> list2 = TheRoad.Instance.Points.Values.ToList().FindAll((RoadPoint x) => x.GetPointNodes().Count != 0 && x.GetPointNodes().First().area != -1);
			if (TheRoad.Instance != null)
			{
				foreach (RoadPoint item in list2)
				{
					for (float num = 0f - CellWidth; num <= CellWidth; num += CellWidth)
					{
						for (float num2 = 0f - CellHeight; num2 <= CellHeight; num2 += CellHeight)
						{
							Vector3 worldPoint = new Vector3(item.PointToWorld.x + num, 0f, item.PointToWorld.y + num2);
							list.Add(new RoadPoint(worldPoint, this));
						}
					}
				}
			}
			for (int num3 = 0; num3 < list.Count - 1; num3++)
			{
				for (int num4 = 0; num4 < list.Count - num3 - 1; num4++)
				{
					if (Vector2.Distance(list[num4].Point, currentPoint.Point) > Vector2.Distance(list[num4 + 1].Point, currentPoint.Point))
					{
						RoadPoint value = list[num4];
						list[num4] = list[num4 + 1];
						list[num4 + 1] = value;
					}
				}
			}
			return list.ToArray();
		}

		public override void SetTags(RoadPoint pPoint)
		{
			List<GraphNode> pointNodes = pPoint.GetPointNodes();
			if (pointNodes.Count == 1 && pointNodes[0].Tag != 2)
			{
				pointNodes[0].Tag = 3u;
			}
		}

		protected override void DeleteTags(RoadPoint roadPoint)
		{
			List<GraphNode> pointNodes = roadPoint.GetPointNodes();
			foreach (GraphNode item in pointNodes)
			{
				if (item.Tag == 3)
				{
					item.Tag = 0u;
				}
			}
		}

		public IEnumerator BuildPathForHouse(List<GraphNode> disabledNodes, Vector3 entrace)
		{
			yield return null;
			Delete(FindRoadInNodes(disabledNodes), false);
			RoadPoint newPoint = new RoadPoint(entrace, this);
			if (!newPoint.IsAvailible())
			{
				foreach (GraphNode disabledNode in disabledNodes)
				{
					if (disabledNode.Walkable)
					{
						newPoint = new RoadPoint((Vector3)disabledNode.position, this);
						break;
					}
				}
			}
			if (!HavePoint(newPoint.Point))
			{
				base.CurrentPoint = newPoint;
				StartCoroutine(AutomaticBuild(disabledNodes));
			}
		}

		public JsonObject Serialize(Player player)
		{
			List<RoadPoint> list = Points.Values.ToList();
			foreach (RoadPoint unconfirmedPoint in UnconfirmedPoints)
			{
				list.Remove(unconfirmedPoint);
			}
			return Serialize(list.ToArray(), "pathPoints");
		}

		public void Deserialize(Player player, JsonObject _data)
		{
			base.Deserialize(_data, "pathPoints");
			foreach (RoadPoint value in Points.Values)
			{
				SetTags(value);
			}
			DeleteButton.gameObject.SetActive(false);
			ReBuild();
		}

		[CompilerGenerated]
		[DebuggerHidden]
		private void _003CConfirmChanges_003E__BaseCallProxy0(bool forced)
		{
			base.ConfirmChanges(forced);
		}
	}
}
