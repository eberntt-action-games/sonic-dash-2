using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.Fences;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Pathfinding;
using UnityEngine;

namespace Foranj.SDK.Road
{
	[RequireComponent(typeof(MeshFilter))]
	[RequireComponent(typeof(MeshRenderer))]
	public abstract class RoadBase : MonoBehaviour
	{
		private Mesh _mesh;

		public float CellWidth;

		public float CellHeight;

		public RoadPoint[] InitPoints;

		public Dictionary<string, RoadPoint> Points = new Dictionary<string, RoadPoint>();

		[HideInInspector]
		public List<RoadPoint> UnconfirmedPoints = new List<RoadPoint>();

		[SerializeField]
		public RoadPointSettings[] Settings;

		protected const string DeleteRoadTag = "delete_road";

		public RoadPoint CurrentPoint { get; set; }

		public bool EditMode
		{
			get
			{
				return GUIManager.Instance.GetWindow<UIRoadEditInterface>().IsOpened;
			}
		}

		public EntityRoadBuilder RoadBuilder { get; set; }

		public virtual void Init(RoadPoint[] pPoints)
		{
			Points.Clear();
			if (pPoints != null && pPoints.Length > 0)
			{
				foreach (RoadPoint roadPoint in pPoints)
				{
					roadPoint.Road = this;
					AddPoint(roadPoint);
				}
			}
		}

		public virtual void Init(Vector2[] pPoints)
		{
			Points.Clear();
			if (pPoints != null && pPoints.Length > 0)
			{
				foreach (Vector2 point in pPoints)
				{
					RoadPoint pPoint = new RoadPoint(point, this);
					AddPoint(pPoint);
				}
			}
		}

		public void AddPoint(RoadPoint pPoint)
		{
			if (pPoint != null)
			{
				Points[PointAddress(pPoint.Point)] = pPoint;
			}
		}

		protected void RemovePoint(RoadPoint pPoint)
		{
			if (pPoint != null)
			{
				Points.Remove(PointAddress(pPoint.Point));
			}
		}

		public List<RoadPoint> GetLine(RoadPoint roadPoint)
		{
			List<RoadPoint> list = new List<RoadPoint>();
			if (roadPoint == null || roadPoint.NotDeleted)
			{
				return list;
			}
			list.Add(roadPoint);
			if (HavePoint(roadPoint.Point + Vector2.left * CellWidth) || HavePoint(roadPoint.Point + Vector2.right * CellWidth))
			{
				RoadPoint roadPoint2 = new RoadPoint(roadPoint.Point + Vector2.left * CellWidth, this);
				while (HavePoint(roadPoint2.Point) && !roadPoint2.NotDeleted && !HavePoint(roadPoint2.Point + Vector2.up * CellHeight) && !HavePoint(roadPoint2.Point + Vector2.down * CellHeight))
				{
					list.Add(roadPoint2);
					roadPoint2 = new RoadPoint(roadPoint2.Point + Vector2.left * CellWidth, this);
				}
				roadPoint2 = new RoadPoint(roadPoint.Point + Vector2.right * CellWidth, this);
				while (HavePoint(roadPoint2.Point) && !roadPoint2.NotDeleted && !HavePoint(roadPoint2.Point + Vector2.up * CellHeight) && !HavePoint(roadPoint2.Point + Vector2.down * CellHeight))
				{
					list.Add(roadPoint2);
					roadPoint2 = new RoadPoint(roadPoint2.Point + Vector2.right * CellWidth, this);
				}
			}
			else
			{
				RoadPoint roadPoint2 = new RoadPoint(roadPoint.Point + Vector2.up * CellWidth, this);
				while (HavePoint(roadPoint2.Point) && !roadPoint2.NotDeleted && !HavePoint(roadPoint2.Point + Vector2.right * CellHeight) && !HavePoint(roadPoint2.Point + Vector2.left * CellHeight))
				{
					list.Add(roadPoint2);
					roadPoint2 = new RoadPoint(roadPoint2.Point + Vector2.up * CellHeight, this);
				}
				roadPoint2 = new RoadPoint(roadPoint.Point + Vector2.down * CellHeight, this);
				while (HavePoint(roadPoint2.Point) && !roadPoint2.NotDeleted && !HavePoint(roadPoint2.Point + Vector2.right * CellHeight) && !HavePoint(roadPoint2.Point + Vector2.left * CellHeight))
				{
					list.Add(roadPoint2);
					roadPoint2 = new RoadPoint(roadPoint2.Point + Vector2.down * CellHeight, this);
				}
			}
			return list;
		}

		protected void SelectRoadPart()
		{
			Vector3 worldPoint = GameCamera.instance.ScreenPointToNavCoord();
			RoadPoint roadPoint = (CurrentPoint = GetRoadPoint(worldPoint));
			if (roadPoint != null)
			{
				RoadPoint[] array = GetLine(roadPoint).ToArray();
				if (array.Length != 0)
				{
					RoadHighlight.instance.HighlightLine(array);
				}
			}
		}

		protected virtual void DeleteTags(RoadPoint roadPoint)
		{
			List<GraphNode> pointNodes = roadPoint.GetPointNodes();
			foreach (GraphNode item in pointNodes)
			{
				item.Tag = 0u;
			}
		}

		protected virtual IEnumerator AutomaticBuild(List<GraphNode> disabledNodes = null)
		{
			yield return null;
			List<RoadPoint> connectedRoad = GetRoadForPoint();
			if (connectedRoad != null)
			{
				foreach (RoadPoint item in connectedRoad)
				{
					if (!HavePoint(item.Point))
					{
						AddPoint(item);
						CheckCross(item);
						UnconfirmedPoints.Add(item);
					}
				}
			}
			ReBuild();
			GUIManager.Instance.GetWindow<UIRoadEditInterface>().UpdateText(GetPrice());
			RefreshFlags();
		}

		public abstract IEnumerator Delete();

		public abstract void SetTags(RoadPoint roadPoint);

		protected abstract Item GetPrice();

		protected abstract void CheckCross(RoadPoint roadPoint);

		protected abstract void RefreshFlags();

		protected abstract void EditModeOn();

		protected abstract void EditModeOff();

		protected string PointAddress(Vector2 pPoint)
		{
			return (int)pPoint.x/*cast due to .constrained prefix*/ + "_" + (int)pPoint.y/*cast due to .constrained prefix*/;
		}

		public bool HavePoint(Vector2 pPoint)
		{
			return Points.ContainsKey(PointAddress(pPoint));
		}

		protected RoadPoint GetRoadPoint(Vector3 worldPoint)
		{
			RoadPoint roadPoint = new RoadPoint(worldPoint, this);
			foreach (RoadPoint value in Points.Values)
			{
				if (value.Point == roadPoint.Point)
				{
					return value;
				}
			}
			return null;
		}

		protected virtual void ReCalPointTypes()
		{
			foreach (RoadPoint value in Points.Values)
			{
				if (value.Type != RoadPointType.CrossRailway)
				{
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
				}
			}
		}

		private RoadPointSettings GetPointSetting(RoadPointSettings[] Settings, RoadPoint pPoint)
		{
			foreach (RoadPointSettings roadPointSettings in Settings)
			{
				if (roadPointSettings.Type == pPoint.Type)
				{
					return roadPointSettings;
				}
			}
			return Settings[0];
		}

		protected virtual RoadPoint[] GetSortedByDistancePoints(RoadPoint currentPoint)
		{
			RoadPoint[] array = new RoadPoint[Points.Count];
			Points.Values.ToList().FindAll((RoadPoint x) => x.GetPointNodes().First().area != -1).CopyTo(array, 0);
			for (int num = 0; num < array.Length - 1; num++)
			{
				for (int num2 = 0; num2 < array.Length - num - 1; num2++)
				{
					if (Vector2.Distance(array[num2].Point, currentPoint.Point) > Vector2.Distance(array[num2 + 1].Point, currentPoint.Point))
					{
						RoadPoint roadPoint = array[num2];
						array[num2] = array[num2 + 1];
						array[num2 + 1] = roadPoint;
					}
				}
			}
			return array;
		}

		public virtual bool HaveNeiberhoods(RoadPoint roadPoint)
		{
			if (HavePoint(roadPoint.Point + new Vector2(CellWidth, 0f)) || HavePoint(roadPoint.Point + new Vector2(0f - CellWidth, 0f)) || HavePoint(roadPoint.Point + new Vector2(0f, 0f - CellHeight)) || HavePoint(roadPoint.Point + new Vector2(0f, CellHeight)))
			{
				return true;
			}
			return false;
		}

		public virtual List<RoadPoint> FindRoadInNodes(List<GraphNode> nodes)
		{
			List<RoadPoint> list = new List<RoadPoint>();
			foreach (GraphNode node in nodes)
			{
				if (node.Tag == 0)
				{
					continue;
				}
				foreach (RoadPoint value in Points.Values)
				{
					if (value.GetPointNodes().Contains(node))
					{
						list.Add(value);
					}
				}
			}
			return list;
		}

		protected List<RoadPoint> GetRoadForPoint()
		{
			List<RoadPoint> result = new List<RoadPoint>();
			RoadPoint roadPoint = null;
			if (CurrentPoint == null)
			{
				return result;
			}
			RoadPoint[] sortedByDistancePoints = GetSortedByDistancePoints(CurrentPoint);
			if (sortedByDistancePoints == null)
			{
				return result;
			}
			roadPoint = sortedByDistancePoints.First();
			RoadSearcher roadSearcher = new RoadSearcher(this, roadPoint);
			result = roadSearcher.FindPath(CurrentPoint);
			if (roadPoint != null && result.Contains(roadPoint))
			{
				result.Remove(roadPoint);
			}
			if (result != null && result.Count == 0)
			{
				result.Add(CurrentPoint);
			}
			return result;
		}

		public virtual void CancelChanges()
		{
			RoadPoint[] array = new RoadPoint[Points.Count];
			Points.Values.CopyTo(array, 0);
			foreach (RoadPoint unconfirmedPoint in UnconfirmedPoints)
			{
				Points.Remove(PointAddress(unconfirmedPoint.Point));
			}
			UnconfirmedPoints.Clear();
		}

		public virtual void ConfirmChanges(bool forced = false)
		{
			foreach (RoadPoint value in Points.Values)
			{
				SetTags(value);
			}
			UnconfirmedPoints.Clear();
			HouseFenceBuilder.Instance.ReBuild();
		}

		public void ReBuild(bool _autoUpdateTypes = true, RoadPointSettings[] settings = null)
		{
			if (settings != null)
			{
				Settings = settings;
			}
			if (_mesh == null)
			{
				MeshFilter component = GetComponent<MeshFilter>();
				component.sharedMesh = new Mesh();
				_mesh = component.sharedMesh;
			}
			_mesh.Clear();
			int count = Points.Count;
			if (_autoUpdateTypes)
			{
				ReCalPointTypes();
			}
			Vector3[] array = new Vector3[count * 4];
			int[] array2 = new int[count * 6];
			Vector2[] array3 = new Vector2[count * 4];
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (RoadPoint value in Points.Values)
			{
				RoadPointSettings pointSetting = GetPointSetting(Settings, value);
				Rect pointRect = value.GetPointRect();
				array2[num3++] = num + 2;
				array2[num3++] = num + 1;
				array2[num3++] = num;
				array2[num3++] = num;
				array2[num3++] = num + 3;
				array2[num3++] = num + 2;
				array[num++] = new Vector3(pointRect.xMin, 0f, pointRect.yMin);
				array[num++] = new Vector3(pointRect.xMax, 0f, pointRect.yMin);
				array[num++] = new Vector3(pointRect.xMax, 0f, pointRect.yMax);
				array[num++] = new Vector3(pointRect.xMin, 0f, pointRect.yMax);
				Rect rect = pointSetting.sprite.UVs(Vector2.one * 0.5f);
				Vector2 vector = new Vector2(rect.xMin, rect.yMin);
				Vector2 vector2 = new Vector2(rect.xMax, rect.yMin);
				Vector2 vector3 = new Vector2(rect.xMax, rect.yMax);
				Vector2 vector4 = new Vector2(rect.xMin, rect.yMax);
				if (pointSetting.rotateRight)
				{
					Vector2 vector5 = vector;
					vector = vector4;
					vector4 = vector3;
					vector3 = vector2;
					vector2 = vector5;
				}
				else if (pointSetting.rotateLeft)
				{
					Vector2 vector5 = vector;
					vector = vector2;
					vector2 = vector3;
					vector3 = vector4;
					vector4 = vector5;
				}
				if (pointSetting.flipX)
				{
					Vector2 vector5 = vector4;
					vector4 = vector3;
					vector3 = vector5;
					vector5 = vector;
					vector = vector2;
					vector2 = vector5;
				}
				if (pointSetting.flipY)
				{
					Vector2 vector5 = vector4;
					vector4 = vector;
					vector = vector5;
					vector5 = vector3;
					vector3 = vector2;
					vector2 = vector5;
				}
				array3[num2++] = vector;
				array3[num2++] = vector2;
				array3[num2++] = vector3;
				array3[num2++] = vector4;
			}
			_mesh.vertices = array;
			_mesh.triangles = array2;
			_mesh.uv = array3;
			_mesh.RecalculateNormals();
			_mesh.RecalculateBounds();
		}

		protected JsonObject Serialize(RoadPoint[] points, string key)
		{
			JsonArray jsonArray = new JsonArray(points.Length);
			int num = 0;
			foreach (RoadPoint roadPoint in points)
			{
				float[] array = new float[2]
				{
					roadPoint.Point.x,
					roadPoint.Point.y
				};
				JsonArray jsonArray2 = new JsonArray();
				jsonArray2.Add(array[0]);
				jsonArray2.Add(array[1]);
				jsonArray2.Add(roadPoint.IsCross);
				jsonArray2.Add(roadPoint.NotDeleted);
				JsonArray item = jsonArray2;
				jsonArray.Add(item);
				num++;
			}
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add(key, jsonArray);
			return jsonObject;
		}

		protected virtual void Deserialize(JsonObject _data, string key)
		{
			Points.Clear();
			JsonArray jsonArray = _data.Get<JsonArray>(key);
			if (jsonArray != null)
			{
				foreach (JsonArray item in jsonArray)
				{
					if (item.Count < 3)
					{
						Debug.LogError("Error when deserializting the road. Point doesn't have 3 values: " + item.ToString());
						continue;
					}
					float x = item[0].Cast(0f);
					float y = item[1].Cast(0f);
					RoadPoint roadPoint = new RoadPoint(new Vector2(x, y), this);
					roadPoint.IsCross = item[2].Cast(false);
					if (item.Count > 3)
					{
						roadPoint.NotDeleted = item[3].Cast(false);
					}
					if (!roadPoint.NotDeleted || InitPoints.Contains(roadPoint))
					{
						AddPoint(roadPoint);
					}
				}
				RoadPoint[] initPoints = InitPoints;
				foreach (RoadPoint roadPoint2 in initPoints)
				{
					if (!Points.ContainsKey(PointAddress(roadPoint2.Point)))
					{
						RoadPoint roadPoint3 = new RoadPoint(roadPoint2.Point, this);
						roadPoint3.IsCross = roadPoint2.IsCross;
						RoadPoint pPoint = roadPoint3;
						AddPoint(pPoint);
					}
					else
					{
						Points[PointAddress(roadPoint2.Point)].Type = roadPoint2.Type;
						Points[PointAddress(roadPoint2.Point)].NotDeleted = roadPoint2.NotDeleted;
					}
				}
			}
			else
			{
				Init(InitPoints);
			}
		}
	}
}
