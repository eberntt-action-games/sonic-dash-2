using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Pathfinding;
using UnityEngine;

namespace Foranj.SDK.Road
{
	[ExecuteInEditMode]
	public class TheRoad : RoadBase
	{
		public static TheRoad Instance;

		public RoadFlag[] Flags;

		public BubbleGroup DeleteButton;

		private List<GraphNode> _sidewalkNodes;

		[HideInInspector]
		public List<RoadPoint> PathInside = new List<RoadPoint>();

		public List<RoadPoint> EndPoints
		{
			get
			{
				List<RoadPoint> list = new List<RoadPoint>();
				foreach (RoadPoint value in Points.Values)
				{
					int num = 0;
					if (HavePoint(value.Point + new Vector2(CellWidth, 0f)))
					{
						num++;
					}
					if (HavePoint(value.Point + new Vector2(0f - CellWidth, 0f)))
					{
						num++;
					}
					if (HavePoint(value.Point + new Vector2(0f, 0f - CellHeight)))
					{
						num++;
					}
					if (HavePoint(value.Point + new Vector2(0f, CellHeight)))
					{
						num++;
					}
					if (num == 1)
					{
						list.Add(value);
					}
				}
				return list;
			}
		}

		public List<GraphNode> SidewalkNodes
		{
			get
			{
				if (_sidewalkNodes == null)
				{
					_sidewalkNodes = new List<GraphNode>();
				}
				return _sidewalkNodes;
			}
			set
			{
				_sidewalkNodes = value;
			}
		}

		private void Awake()
		{
			Instance = this;
		}

		private void Start()
		{
			PlayerData.SerializationSubscribe("roadPoints", Serialize, Deserialize);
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

		protected override Item GetPrice()
		{
			return new Item(base.RoadBuilder.Pack.itemType, UnconfirmedPoints.Count * base.RoadBuilder.Pack.price);
		}

		public static Vector3 GetNearestRoadPoint(GraphNode _node)
		{
			return GetNearestRoadPoint((Vector3)_node.position);
		}

		public static Vector3 GetNearestRoadPoint(Vector3 _point)
		{
			RoadPoint nearestRoad = GetNearestRoad(_point);
			return (nearestRoad != null) ? nearestRoad.PointToWorld3D : _point;
		}

		public static RoadPoint GetNearestRoad(GraphNode _node)
		{
			return GetNearestRoad((Vector3)_node.position);
		}

		public static RoadPoint GetNearestRoad(Vector3 _point)
		{
			Vector2 vector = _point.xz();
			RoadPoint result = null;
			float num = float.MaxValue;
			foreach (RoadPoint value in Instance.Points.Values)
			{
				float sqrMagnitude = (value.PointToWorld - vector).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					result = value;
					num = sqrMagnitude;
				}
			}
			return result;
		}

		public void AddPoint(Vector3 worldPoint)
		{
			AddPoint(new RoadPoint(worldPoint, this));
		}

		public void AddPoint(RoadPoint roadPoint, bool _automaticBuild = true)
		{
			if (roadPoint.IsAvailible() && !HavePoint(roadPoint.Point))
			{
				base.CurrentPoint = roadPoint;
				if (_automaticBuild)
				{
					StartCoroutine(AutomaticBuild());
				}
				else
				{
					base.AddPoint(roadPoint);
					CheckCross(roadPoint);
					UnconfirmedPoints.Add(roadPoint);
					ReBuild();
					RefreshFlags();
					GUIManager.Instance.GetWindow<UIRoadEditInterface>().UpdateText(GetPrice());
				}
				if (!base.EditMode)
				{
					EditModeOn();
				}
			}
		}

		public override IEnumerator Delete()
		{
			yield return null;
			Delete(GetLine(base.CurrentPoint));
		}

		public void Delete(IEnumerable<RoadPoint> roadPoints)
		{
			foreach (RoadPoint roadPoint in roadPoints)
			{
				RemovePoint(roadPoint);
				DeleteTags(roadPoint);
			}
			ReBuild();
			if (Path.Instance != null)
			{
				Path.Instance.ReBuild();
			}
		}

		public void DeleteAll()
		{
			base.CurrentPoint = null;
			foreach (RoadPoint value in Points.Values)
			{
				RoadPoint[] initPoints = InitPoints;
				foreach (RoadPoint roadPoint in initPoints)
				{
					if (roadPoint.Point != value.Point)
					{
						DeleteTags(value);
					}
				}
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
			}
		}

		protected override void EditModeOff()
		{
			WindowBase.Close<UIRoadEditInterface>();
			WindowBackground.Instance.MapClick -= MapClickEdit;
			RoadFlag[] flags = Flags;
			foreach (RoadFlag roadFlag in flags)
			{
				roadFlag.gameObject.SetActive(false);
			}
			PathInside.Clear();
		}

		protected override void RefreshFlags()
		{
			if (HaveNeiberhoods(base.CurrentPoint))
			{
				Flags[0].MoveToCenter();
				Flags[0].gameObject.SetActive(true);
				Flags[1].gameObject.SetActive(false);
				return;
			}
			RoadFlag[] flags = Flags;
			foreach (RoadFlag roadFlag in flags)
			{
				roadFlag.gameObject.SetActive(true);
				roadFlag.MoveToDefault();
			}
		}

		protected override void CheckCross(RoadPoint roadPoint)
		{
			if (!(Path.Instance != null))
			{
				return;
			}
			foreach (RoadPoint value in Path.Instance.Points.Values)
			{
				if (roadPoint.NodesContainPoint(value))
				{
					int nodeIndex = value.GetPointNodes().First().NodeIndex;
					if (nodeIndex == roadPoint.GetPointNodes()[4].NodeIndex)
					{
						PathInside.Add(value);
					}
					if (HavePoint(roadPoint.Point + new Vector2(0f - CellWidth, 0f)) && nodeIndex == roadPoint.GetPointNodes()[1].NodeIndex)
					{
						PathInside.Add(value);
					}
					if (HavePoint(roadPoint.Point + new Vector2(CellWidth, 0f)) && nodeIndex == roadPoint.GetPointNodes()[7].NodeIndex)
					{
						PathInside.Add(value);
					}
					if (HavePoint(roadPoint.Point + new Vector2(0f, 0f - CellHeight)) && nodeIndex == roadPoint.GetPointNodes()[3].NodeIndex)
					{
						PathInside.Add(value);
					}
					if (HavePoint(roadPoint.Point + new Vector2(0f, CellHeight)) && nodeIndex == roadPoint.GetPointNodes()[5].NodeIndex)
					{
						PathInside.Add(value);
					}
					value.IsCross = true;
					roadPoint.IsCross = true;
				}
			}
			Path.Instance.Delete(PathInside.ToArray());
		}

		protected override void ReCalPointTypes()
		{
			foreach (RoadPoint value in Points.Values)
			{
				if (value.Type == RoadPointType.CrossRailway)
				{
					continue;
				}
				value.Type = RoadPointType.None;
				if (HavePoint(value.Point + new Vector2(CellWidth, 0f)))
				{
					value.Type++;
				}
				if (HavePoint(value.Point + new Vector2(0f - CellWidth, 0f)))
				{
					value.Type += 2;
				}
				if (HavePoint(value.Point + new Vector2(0f, 0f - CellHeight)))
				{
					value.Type += 4;
				}
				if (HavePoint(value.Point + new Vector2(0f, CellHeight)))
				{
					value.Type += 8;
				}
				if (value.IsCross)
				{
					if (value.Type == RoadPointType.LineLR || value.Type == RoadPointType.Left || value.Type == RoadPointType.Right || value.Type == RoadPointType.None)
					{
						value.Type = RoadPointType.CrossLR;
					}
					if (value.Type == RoadPointType.LineUD || value.Type == RoadPointType.Bottom || value.Type == RoadPointType.Top)
					{
						value.Type = RoadPointType.CrossTB;
					}
				}
			}
		}

		private void AddToSidewalk(GraphNode node)
		{
			if (node.Tag != 3)
			{
				node.Tag = 2u;
			}
			if (!SidewalkNodes.Contains(node))
			{
				SidewalkNodes.Add(node);
			}
		}

		public override void SetTags(RoadPoint pPoint)
		{
			List<GraphNode> pointNodes = pPoint.GetPointNodes();
			foreach (GraphNode item in pointNodes)
			{
				item.Tag = 1u;
			}
		}

		protected override void DeleteTags(RoadPoint roadPoint)
		{
			List<GraphNode> pointNodes = roadPoint.GetPointNodes();
			foreach (GraphNode item in pointNodes)
			{
				if (SidewalkNodes.Contains(item))
				{
					SidewalkNodes.Remove(item);
				}
				item.Tag = 0u;
			}
			foreach (RoadPoint value in Path.Instance.Points.Values)
			{
				if (roadPoint.NodesContainPoint(value))
				{
					value.GetPointNodes().First().Tag = 3u;
				}
			}
		}

		public void RefreshCrosses()
		{
			if (Path.Instance != null)
			{
				foreach (RoadPoint value in Points.Values)
				{
					if (!value.IsCross)
					{
						continue;
					}
					bool isCross = false;
					foreach (RoadPoint value2 in Path.Instance.Points.Values)
					{
						if (value.NodesContainPoint(value2))
						{
							isCross = true;
							break;
						}
					}
					value.IsCross = isCross;
				}
			}
			ReBuild();
			foreach (RoadPoint value3 in Points.Values)
			{
				SetTags(value3);
			}
		}

		public override void ConfirmChanges(bool forced = false)
		{
			if (forced || base.RoadBuilder.TakeMoney(UnconfirmedPoints.Count, delegate
			{
				ConfirmChanges(true);
			}, CancelChanges))
			{
				base.ConfirmChanges();
				EditModeOff();
			}
		}

		public override void CancelChanges()
		{
			base.CancelChanges();
			foreach (RoadPoint item in PathInside)
			{
				((RoadBase)Path.Instance).AddPoint(item);
				foreach (RoadPoint value in Points.Values)
				{
					if (value.NodesContainPoint(item))
					{
						item.IsCross = true;
						break;
					}
				}
			}
			Path.Instance.ReBuild();
			EditModeOff();
			ReBuild();
		}

		public JsonObject Serialize(Player player)
		{
			List<RoadPoint> list = Points.Values.ToList();
			foreach (RoadPoint unconfirmedPoint in UnconfirmedPoints)
			{
				list.Remove(unconfirmedPoint);
			}
			return Serialize(list.ToArray(), "roadPoints");
		}

		public void Deserialize(Player player, JsonObject _data)
		{
			base.Deserialize(_data, "roadPoints");
			ReBuild();
			foreach (RoadPoint value in Points.Values)
			{
				SetTags(value);
				if (!(Path.Instance != null))
				{
					continue;
				}
				foreach (RoadPoint value2 in Path.Instance.Points.Values)
				{
					if (value.NodesContainPoint(value2))
					{
						value2.IsCross = true;
					}
				}
			}
			if (Path.Instance != null)
			{
				Path.Instance.ReBuild();
			}
		}
	}
}
