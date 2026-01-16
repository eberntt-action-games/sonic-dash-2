using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Pathfinding;
using UnityEngine;

namespace Foranj.SDK.Fences
{
	public class HouseFenceBuilder : MonoBehaviour
	{
		public static HouseFenceBuilder Instance;

		public BubbleGroup DeleteButton;

		private HouseFence SelectedFence;

		public List<HouseFence> InitFences;

		private List<HouseFence> fences = new List<HouseFence>();

		private Vector3 prevPosition;

		private Vector3 currentPosition;

		private const string DeleteTag = "delete_fence";

		public float GetCoinBonus(ushort houseID)
		{
			HouseFence fenceByHouseID = GetFenceByHouseID(houseID);
			if (fenceByHouseID == null)
			{
				return 0f;
			}
			EntityData data = EntityDatabase.instance[fenceByHouseID.FenceID];
			FilterValuesLocalData locals = Filter<FilterValuesGlobalData, FilterValuesLocalData>.GetLocals(data);
			return (float)locals.GetValue("coins", (short)0) / 100f;
		}

		private void Awake()
		{
			Instance = this;
			PlayerData.SerializationSubscribe("fence", Serialize, Deserialize);
		}

		private void Suscribe()
		{
			if (Player.Active.IsCurrent())
			{
				MapObject.OnAllCollidersActivated += InitReBuild;
				GameCamera.OnEmptyClick += OnEmptyClick;
			}
		}

		private void UnSuscribe()
		{
			MapObject.OnAllCollidersActivated -= InitReBuild;
			GameCamera.OnEmptyClick -= OnEmptyClick;
		}

		private void Destroy()
		{
			UnSuscribe();
		}

		private void OnEmptyClick()
		{
			DeselectFence();
		}

		public void OnClick(FenceView target)
		{
			HouseFence houseFenceByTile = GetHouseFenceByTile(target);
			if (houseFenceByTile != null)
			{
				BubbleButton component = DeleteButton.bubbles[0].GetComponent<BubbleButton>();
				component.onClick = (Action)Delegate.Combine(component.onClick, (Action)delegate
				{
					UIConfirmAction uIConfirmAction = GUIManager.Instance.OpenWindow<UIConfirmAction>();
					uIConfirmAction.Init(delegate
					{
						DeleteFence();
					}, null, "delete_fence");
					DeleteButton.gameObject.SetActive(false);
				});
				float num = float.MaxValue;
				float num2 = float.MaxValue;
				float num3 = float.MinValue;
				float num4 = float.MinValue;
				foreach (FenceTile fenceTile in houseFenceByTile.FenceTiles)
				{
					if (fenceTile.go.transform.position.x < num)
					{
						num = fenceTile.go.transform.position.x;
					}
					if (fenceTile.go.transform.position.z < num2)
					{
						num2 = fenceTile.go.transform.position.z;
					}
					if (fenceTile.go.transform.position.x > num3)
					{
						num3 = fenceTile.go.transform.position.x;
					}
					if (fenceTile.go.transform.position.z > num4)
					{
						num4 = fenceTile.go.transform.position.z;
					}
				}
				Vector3 vector = new Vector3((num3 + num) / 2f, houseFenceByTile.FenceTiles.First().go.transform.position.y, (num4 + num2) / 2f);
				SelectionHighlight.instance.ShowHighlight(vector, new Vector2(num3 - num + 1f, num4 - num2 + 1f));
				SelectedFence = houseFenceByTile;
				DeleteButton.transform.position = vector + 2f * Vector3.one;
				DeleteButton.gameObject.SetActive(true);
			}
			else if (!GUIManager.Instance.GetWindow<UIConfirmAction>().IsOpened)
			{
				Instance.DeselectFence();
			}
		}

		public Item GetFencePrice(int houseId)
		{
			int num = -1;
			foreach (HouseFence fence in fences)
			{
				if (fence.HouseId == houseId)
				{
					num = fence.FenceID;
					break;
				}
			}
			if (num == -1)
			{
				return null;
			}
			EntityData data = EntityDatabase.instance[num];
			return data.Price();
		}

		public bool CheckNodeHasFence(GraphNode node, ref ushort houseId)
		{
			foreach (HouseFence fence in fences)
			{
				foreach (FenceTile fenceTile in fence.FenceTiles)
				{
					if (fenceTile.Node == node)
					{
						houseId = fence.HouseId;
						return true;
					}
				}
			}
			return false;
		}

		public bool CheckCrossFence(MapObject mo)
		{
			int num = 0;
			ushort houseId = 0;
			GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
			List<GraphNode> nodesInArea = gridGraph.GetNodesInArea(mo.BoundingBox);
			foreach (GraphNode item in nodesInArea)
			{
				MapObject mapObjectBySafetyNode = item.GetMapObjectBySafetyNode();
				if (CheckNodeHasFence(item, ref houseId) || (mapObjectBySafetyNode != null && mapObjectBySafetyNode.data.Entity.ID == houseId))
				{
					num++;
				}
			}
			return num != 0 && num != nodesInArea.Count;
		}

		public void DeselectFence()
		{
			SelectedFence = null;
			if (DeleteButton != null)
			{
				DeleteButton.gameObject.SetActive(false);
			}
		}

		public void DragFence(ushort houseId)
		{
			HouseFence fenceByHouseID = GetFenceByHouseID(houseId);
			if (fenceByHouseID == null)
			{
				return;
			}
			EntityBase entityByID = Player.Current.Entities.GetEntityByID(houseId);
			prevPosition = currentPosition;
			currentPosition = entityByID.ViewObjectPosition;
			foreach (FenceTile fenceTile in fenceByHouseID.FenceTiles)
			{
				if (prevPosition == Vector3.zero)
				{
					fenceTile.go.transform.position += new Vector3(0f, 0.64f, 0f);
				}
				else
				{
					fenceTile.go.transform.position += currentPosition - prevPosition;
				}
			}
		}

		private void InitReBuild()
		{
			ReBuild();
			MapObject.OnAllCollidersActivated -= InitReBuild;
		}

		public void ReBuild(int houseId = -1)
		{
			for (int i = 0; i < fences.Count; i++)
			{
				if ((houseId != -1 && fences[i].HouseId != houseId) || fences[i].FenceTiles == null)
				{
					continue;
				}
				foreach (FenceTile fenceTile in fences[i].FenceTiles)
				{
					UnityEngine.Object.Destroy(fenceTile.go);
				}
				fences[i].FenceTiles.Clear();
				HouseFence houseFence = fences[i];
				BuildFence(ref houseFence);
				fences[i] = houseFence;
				currentPosition = Vector3.zero;
			}
		}

		public void AddFence(EntityData fenceEntity, ushort houseId)
		{
			HouseFence houseFence = new HouseFence();
			houseFence.FenceID = fenceEntity.id;
			houseFence.HouseId = houseId;
			HouseFence houseFence2 = houseFence;
			if (FenceExists(houseFence2.HouseId))
			{
				DeleteFence(houseId);
			}
			BuildFence(ref houseFence2);
			fences.Add(houseFence2);
		}

		private HouseFence GetFenceByHouseID(ushort houseID)
		{
			foreach (HouseFence fence in fences)
			{
				if (fence.HouseId == houseID)
				{
					return fence;
				}
			}
			return null;
		}

		public void DeleteFence(ushort houseID)
		{
			HouseFence fenceByHouseID = GetFenceByHouseID(houseID);
			SelectedFence = fenceByHouseID;
			DeleteFence();
		}

		private void DeleteFence()
		{
			SelectionHighlight.instance.Hide();
			if (SelectedFence == null)
			{
				return;
			}
			foreach (FenceTile fenceTile in SelectedFence.FenceTiles)
			{
				UnityEngine.Object.Destroy(fenceTile.go);
			}
			fences.Remove(SelectedFence);
		}

		public bool FenceExists(ushort houseID, int fenceId = -1)
		{
			foreach (HouseFence fence in fences)
			{
				if (fence.HouseId == houseID && (fenceId == -1 || fence.FenceID == fenceId) && fence.FenceTiles.Count > 0)
				{
					return true;
				}
			}
			return false;
		}

		private void BuildFence(ref HouseFence houseFence)
		{
			Dictionary<Direction, int> dictionary = new Dictionary<Direction, int>();
			dictionary.Add(Direction.UP, 0);
			dictionary.Add(Direction.LEFT, 0);
			dictionary.Add(Direction.DOWN, 0);
			dictionary.Add(Direction.RIGHT, 0);
			Dictionary<Direction, int> dictionary2 = dictionary;
			GridGraph gridGraph = AstarPath.active.astarData.gridGraph;
			EntityBase entityByID = Player.Current.Entities.GetEntityByID(houseFence.HouseId);
			if (entityByID == null)
			{
				return;
			}
			ComponentMapObjectData data = entityByID.GetData<ComponentMapObjectData>();
			MapObject mapObject = data.mapObject;
			if (mapObject == null)
			{
				return;
			}
			int num = (int)Math.Round(mapObject.MapSize.x);
			int num2 = (int)Math.Round(mapObject.MapSize.z);
			ComponentMapObjectSettings settings = entityByID.GetSettings<ComponentMapObjectSettings>();
			Vector3 entrancePosition = settings.EntrancePosition;
			GraphNode graphNode = gridGraph.GetNodesInArea(new Bounds(mapObject.transform.position + entrancePosition, Vector3.one)).First();
			List<FenceTile> list = new List<FenceTile>();
			Dictionary<Direction, bool> dictionary3 = new Dictionary<Direction, bool>();
			dictionary3.Add(Direction.DOWN, false);
			dictionary3.Add(Direction.UP, false);
			dictionary3.Add(Direction.LEFT, false);
			dictionary3.Add(Direction.RIGHT, false);
			Dictionary<Direction, bool> dictionary4 = dictionary3;
			List<GraphNode> list2 = new List<GraphNode>();
			foreach (GraphNode item5 in gridGraph.GetNodesInArea(new Bounds(mapObject.transform.position, new Vector3(num + 4, 1f, num2 + 4))))
			{
				if (!gridGraph.GetNodesInArea(new Bounds(mapObject.transform.position, new Vector3(num + 2, 1f, num2 + 2))).Contains(item5))
				{
					list2.Add(item5);
				}
			}
			foreach (GraphNode item6 in list2)
			{
				if ((list2.Contains(item6.GetNeighboor(Direction.DOWN)) || list2.Contains(item6.GetNeighboor(Direction.UP))) && ((Vector3)item6.position).x < mapObject.transform.position.x)
				{
					FenceTile fenceTile = new FenceTile();
					fenceTile.Node = item6;
					fenceTile.Direction = Direction.RIGHT;
					FenceTile item = fenceTile;
					list.Add(item);
				}
				if ((list2.Contains(item6.GetNeighboor(Direction.DOWN)) || list2.Contains(item6.GetNeighboor(Direction.UP))) && ((Vector3)item6.position).x > mapObject.transform.position.x)
				{
					FenceTile fenceTile = new FenceTile();
					fenceTile.Node = item6;
					fenceTile.Direction = Direction.LEFT;
					FenceTile item2 = fenceTile;
					list.Add(item2);
				}
				if ((list2.Contains(item6.GetNeighboor(Direction.LEFT)) || list2.Contains(item6.GetNeighboor(Direction.RIGHT))) && ((Vector3)item6.position).z < mapObject.transform.position.z)
				{
					FenceTile fenceTile = new FenceTile();
					fenceTile.Node = item6;
					fenceTile.Direction = Direction.UP;
					FenceTile item3 = fenceTile;
					list.Add(item3);
				}
				if ((list2.Contains(item6.GetNeighboor(Direction.LEFT)) || list2.Contains(item6.GetNeighboor(Direction.RIGHT))) && ((Vector3)item6.position).z > mapObject.transform.position.z)
				{
					FenceTile fenceTile = new FenceTile();
					fenceTile.Node = item6;
					fenceTile.Direction = Direction.DOWN;
					FenceTile item4 = fenceTile;
					list.Add(item4);
				}
			}
			foreach (FenceTile item7 in list)
			{
				if ((!FenceAvailible(item7.Node, entityByID.ID) || item7.Node.GetMapObjectBySafetyNode() != null) && !IsCornerNode(item7.Node, list2))
				{
					dictionary4[item7.Direction] = true;
				}
			}
			RemoveCornerNodes(list, dictionary4, list2);
			for (int i = 0; i < list.Count; i++)
			{
				if (dictionary4[list[i].Direction])
				{
					switch (list[i].Direction)
					{
					case Direction.UP:
						list[i].Node = list[i].Node.GetNeighboor(Direction.DOWN);
						break;
					case Direction.LEFT:
						list[i].Node = list[i].Node.GetNeighboor(Direction.RIGHT);
						break;
					case Direction.DOWN:
						list[i].Node = list[i].Node.GetNeighboor(Direction.UP);
						break;
					case Direction.RIGHT:
						list[i].Node = list[i].Node.GetNeighboor(Direction.LEFT);
						break;
					}
				}
			}
			list2.Clear();
			foreach (FenceTile item8 in list)
			{
				list2.Add(item8.Node);
			}
			dictionary3 = new Dictionary<Direction, bool>();
			dictionary3.Add(Direction.DOWN, false);
			dictionary3.Add(Direction.UP, false);
			dictionary3.Add(Direction.LEFT, false);
			dictionary3.Add(Direction.RIGHT, false);
			dictionary4 = dictionary3;
			for (int j = 0; j < list.Count; j++)
			{
				if ((!FenceAvailible(list[j].Node, entityByID.ID) || (list[j].Node.GetMapObjectBySafetyNode() != null && list[j].Node.GetMapObjectBySafetyNode() != mapObject)) && !IsCornerNode(list[j].Node, list2))
				{
					dictionary4[list[j].Direction] = true;
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				if ((FenceAvailible(list[k].Node, entityByID.ID) && (!(list[k].Node.GetMapObjectBySafetyNode() != null) || !(list[k].Node.GetMapObjectBySafetyNode() != mapObject))) || !IsCornerNode(list[k].Node, list2))
				{
					continue;
				}
				foreach (FenceTile item9 in list)
				{
					if (item9.Node.NodeIndex == list[k].Node.NodeIndex && item9 != list[k] && !dictionary4[item9.Direction])
					{
						dictionary4[list[k].Direction] = true;
					}
				}
			}
			RemoveCornerNodes(list, dictionary4, list2);
			for (int l = 0; l < list.Count; l++)
			{
				if (dictionary4[list[l].Direction])
				{
					switch (list[l].Direction)
					{
					case Direction.UP:
						list[l].Node = list[l].Node.GetNeighboor(Direction.DOWN);
						break;
					case Direction.LEFT:
						list[l].Node = list[l].Node.GetNeighboor(Direction.RIGHT);
						break;
					case Direction.DOWN:
						list[l].Node = list[l].Node.GetNeighboor(Direction.UP);
						break;
					case Direction.RIGHT:
						list[l].Node = list[l].Node.GetNeighboor(Direction.LEFT);
						break;
					}
				}
			}
			list2.Clear();
			foreach (FenceTile item10 in list)
			{
				list2.Add(item10.Node);
			}
			dictionary3 = new Dictionary<Direction, bool>();
			dictionary3.Add(Direction.DOWN, false);
			dictionary3.Add(Direction.UP, false);
			dictionary3.Add(Direction.LEFT, false);
			dictionary3.Add(Direction.RIGHT, false);
			dictionary4 = dictionary3;
			foreach (FenceTile item11 in list)
			{
				if (!(item11.Node.mapObject != null) || item11.Node.mapObject.data.Entity.EntityData.Category != EntityCategory.Decoration || !item11.Node.mapObject)
				{
					continue;
				}
				foreach (GraphNode decorNode in item11.Node.mapObject.Nodes)
				{
					if (list.Find((FenceTile x) => x.Node.NodeIndex == decorNode.NodeIndex) == null && !mapObject.SafetyNodes.Contains(decorNode))
					{
						dictionary4[item11.Direction] = true;
					}
				}
			}
			RemoveCornerNodes(list, dictionary4, list2);
			EntityData entityData = EntityDatabase.instance[houseFence.FenceID];
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				FenceTile fenceTile2 = list[num3];
				fenceTile2.Fence = houseFence;
				Vector3 vector = default(Vector3);
				Vector3 eulerAngles = default(Vector3);
				Vector3 vector2 = default(Vector3);
				switch (fenceTile2.Direction)
				{
				case Direction.UP:
					if (dictionary4[fenceTile2.Direction])
					{
						fenceTile2.Node = gridGraph.nodes[(fenceTile2.Node as GridNode).NodeInGridIndex + gridGraph.neighbourOffsets[2]];
					}
					vector = (Vector3)fenceTile2.Node.position + new Vector3(0f, 0f, -0.5f);
					eulerAngles = new Vector3(0f, 180f, 0f);
					dictionary2[Direction.UP]++;
					break;
				case Direction.LEFT:
					if (dictionary4[fenceTile2.Direction])
					{
						fenceTile2.Node = gridGraph.nodes[(fenceTile2.Node as GridNode).NodeInGridIndex + gridGraph.neighbourOffsets[3]];
					}
					vector = (Vector3)fenceTile2.Node.position + new Vector3(0.5f, 0f, 0f);
					eulerAngles = new Vector3(0f, 90f, 0f);
					dictionary2[Direction.LEFT]++;
					break;
				case Direction.DOWN:
					if (dictionary4[fenceTile2.Direction])
					{
						fenceTile2.Node = gridGraph.nodes[(fenceTile2.Node as GridNode).NodeInGridIndex + gridGraph.neighbourOffsets[0]];
					}
					vector = (Vector3)fenceTile2.Node.position + new Vector3(0f, 0f, 0.5f);
					eulerAngles = new Vector3(0f, 180f, 0f);
					dictionary2[Direction.DOWN]++;
					break;
				case Direction.RIGHT:
					if (dictionary4[fenceTile2.Direction])
					{
						fenceTile2.Node = gridGraph.nodes[(fenceTile2.Node as GridNode).NodeInGridIndex + gridGraph.neighbourOffsets[1]];
					}
					vector = (Vector3)fenceTile2.Node.position + new Vector3(-0.5f, 0f, 0f);
					eulerAngles = new Vector3(0f, 90f, 0f);
					dictionary2[Direction.RIGHT]++;
					break;
				}
				GameObject gameObject = UnityEngine.Object.Instantiate(entityData.prefab);
				gameObject.transform.position += vector;
				gameObject.transform.localScale += vector2;
				gameObject.transform.Rotate(eulerAngles);
				gameObject.transform.SetParent(base.transform);
				FenceView component = gameObject.GetComponent<FenceView>();
				component.Tile = fenceTile2;
				fenceTile2.View = component;
				fenceTile2.go = component.gameObject;
				houseFence.FenceTiles.Add(fenceTile2);
				if (fenceTile2.Node.NodeIndex == graphNode.NodeIndex || IsEntrace(fenceTile2))
				{
					if (!component.SetDoor())
					{
						SpriteRenderer component2 = gameObject.GetComponent<SpriteRenderer>();
						component2.enabled = false;
					}
					else
					{
						gameObject.GetComponent<Animator>().enabled = true;
					}
				}
				else
				{
					component.SetFence();
				}
			}
			foreach (FenceTile item12 in list)
			{
				item12.View.Set();
			}
		}

		private void RemoveCornerNodes(List<FenceTile> fenceTiles, Dictionary<Direction, bool> shiftingDirections, List<GraphNode> fenceNodes)
		{
			List<FenceTile> list = new List<FenceTile>();
			foreach (KeyValuePair<Direction, bool> shiftingDirection in shiftingDirections)
			{
				if (!shiftingDirection.Value)
				{
					continue;
				}
				switch (shiftingDirection.Key)
				{
				case Direction.UP:
				{
					for (int l = 0; l < fenceTiles.Count; l++)
					{
						if ((fenceTiles[l].Direction == Direction.LEFT || fenceTiles[l].Direction == Direction.RIGHT) && !fenceNodes.Contains(fenceTiles[l].Node.GetNeighboor(Direction.UP)))
						{
							list.Add(fenceTiles[l]);
						}
					}
					break;
				}
				case Direction.LEFT:
				{
					for (int j = 0; j < fenceTiles.Count; j++)
					{
						if ((fenceTiles[j].Direction == Direction.UP || fenceTiles[j].Direction == Direction.DOWN) && !fenceNodes.Contains(fenceTiles[j].Node.GetNeighboor(Direction.LEFT)))
						{
							list.Add(fenceTiles[j]);
						}
					}
					break;
				}
				case Direction.DOWN:
				{
					for (int k = 0; k < fenceTiles.Count; k++)
					{
						if ((fenceTiles[k].Direction == Direction.LEFT || fenceTiles[k].Direction == Direction.RIGHT) && !fenceNodes.Contains(fenceTiles[k].Node.GetNeighboor(Direction.DOWN)))
						{
							list.Add(fenceTiles[k]);
						}
					}
					break;
				}
				case Direction.RIGHT:
				{
					for (int i = 0; i < fenceTiles.Count; i++)
					{
						if ((fenceTiles[i].Direction == Direction.UP || fenceTiles[i].Direction == Direction.DOWN) && !fenceNodes.Contains(fenceTiles[i].Node.GetNeighboor(Direction.RIGHT)))
						{
							list.Add(fenceTiles[i]);
						}
					}
					break;
				}
				}
			}
			foreach (FenceTile item in list)
			{
				fenceTiles.Remove(item);
			}
		}

		private bool IsCornerNode(GraphNode node, List<GraphNode> zone)
		{
			if (node == null)
			{
				return false;
			}
			if ((zone.Contains(node.GetNeighboor(Direction.UP)) && zone.Contains(node.GetNeighboor(Direction.DOWN))) || (zone.Contains(node.GetNeighboor(Direction.LEFT)) && zone.Contains(node.GetNeighboor(Direction.RIGHT))))
			{
				return false;
			}
			return true;
		}

		private bool FenceAvailible(GraphNode node, ushort houseId)
		{
			if (node == null || (node.Tag != 0 && node.Tag != 3) || node.area == -1 || !AreaManager.GetUnlocked(node.area) || ((bool)node.mapObject && node.mapObject.data.Entity.ID != houseId && node.mapObject.data.Entity.EntityData.Category != EntityCategory.Decoration) || (CheckNodeHasFence(node, ref houseId) && (bool)node.mapObject && node.mapObject.data.Entity.ID != houseId))
			{
				return false;
			}
			return true;
		}

		private bool IsEntrace(FenceTile fence)
		{
			switch (fence.Direction)
			{
			case Direction.DOWN:
			{
				GraphNode neighboor3 = fence.Node.GetNeighboor(Direction.DOWN);
				if (fence.Node.Tag == 3 && neighboor3.Tag == 3)
				{
					return true;
				}
				break;
			}
			case Direction.RIGHT:
			{
				GraphNode neighboor2 = fence.Node.GetNeighboor(Direction.RIGHT);
				if (fence.Node.Tag == 3 && neighboor2.Tag == 3)
				{
					return true;
				}
				break;
			}
			case Direction.UP:
			{
				GraphNode neighboor4 = fence.Node.GetNeighboor(Direction.UP);
				if (fence.Node.Tag == 3 && neighboor4.Tag == 3)
				{
					return true;
				}
				break;
			}
			case Direction.LEFT:
			{
				GraphNode neighboor = fence.Node.GetNeighboor(Direction.LEFT);
				if (fence.Node.Tag == 3 && neighboor.Tag == 3)
				{
					return true;
				}
				break;
			}
			}
			return false;
		}

		private IEnumerator CheckGate(NavAgent target, Vector3 curPoint, Vector3 nextPoint)
		{
			yield return new WaitForSeconds(1f);
			GridGraph gg = AstarPath.active.astarData.gridGraph;
			GraphNode curNode = gg.GetNodesInArea(new Bounds(curPoint, Vector3.one)).First();
			GraphNode nextNode = gg.GetNodesInArea(new Bounds(nextPoint, Vector3.one)).First();
			bool cross = false;
			ushort houseId = 0;
			if (CheckNodeHasFence(curNode, ref houseId))
			{
				foreach (FenceTile fenceTile in GetFenceByHouseID(houseId).FenceTiles)
				{
					if (fenceTile.Node == curNode && IsEntrace(fenceTile))
					{
						switch (fenceTile.Direction)
						{
						case Direction.DOWN:
							cross = curNode.GetNeighboor(Direction.DOWN) == nextNode;
							break;
						case Direction.UP:
							cross = curNode.GetNeighboor(Direction.UP) == nextNode;
							break;
						case Direction.LEFT:
							cross = curNode.GetNeighboor(Direction.LEFT) == nextNode;
							break;
						case Direction.RIGHT:
							cross = curNode.GetNeighboor(Direction.RIGHT) == nextNode;
							break;
						}
						break;
					}
				}
			}
			if (cross)
			{
				StartCoroutine(OpenGate(houseId, nextNode));
			}
			cross = false;
			if (CheckNodeHasFence(nextNode, ref houseId))
			{
				foreach (FenceTile fenceTile2 in GetFenceByHouseID(houseId).FenceTiles)
				{
					if (fenceTile2.Node == nextNode && IsEntrace(fenceTile2))
					{
						switch (fenceTile2.Direction)
						{
						case Direction.DOWN:
							cross = nextNode.GetNeighboor(Direction.DOWN) == curNode;
							break;
						case Direction.UP:
							cross = nextNode.GetNeighboor(Direction.UP) == curNode;
							break;
						case Direction.LEFT:
							cross = nextNode.GetNeighboor(Direction.LEFT) == curNode;
							break;
						case Direction.RIGHT:
							cross = nextNode.GetNeighboor(Direction.RIGHT) == curNode;
							break;
						}
						break;
					}
				}
			}
			if (cross)
			{
				StartCoroutine(OpenGate(houseId, nextNode));
			}
			target.WaitForGateCheck = false;
		}

		public void OnMobMove(NavAgent target, Vector3 curPoint, Vector3 nextPoint)
		{
			if (!target.WaitForGateCheck)
			{
				StartCoroutine(CheckGate(target, curPoint, nextPoint));
				target.WaitForGateCheck = true;
			}
		}

		private IEnumerator OpenGate(ushort houseID, GraphNode gateNode)
		{
			HouseFence houseFence = GetFenceByHouseID(houseID);
			FenceView gateTile = null;
			foreach (FenceTile fenceTile in houseFence.FenceTiles)
			{
				if (fenceTile.Node.NodeIndex == gateNode.NodeIndex)
				{
					gateTile = fenceTile.View;
					break;
				}
			}
			if (gateTile != null && (bool)gateTile.GetComponent<Animator>() && gateTile.GetComponent<Animator>().enabled)
			{
				gateTile.GetComponent<Animator>().CrossFade("openGate", 0f);
				yield return new WaitForSeconds(2f);
				if (gateTile != null)
				{
					gateTile.GetComponent<Animator>().CrossFade("closedGate", 0f);
				}
			}
		}

		public HouseFence GetHouseFenceByTile(FenceView go)
		{
			return (!(go != null) || go.Tile == null) ? null : go.Tile.Fence;
		}

		public JsonObject Serialize(Player player)
		{
			JsonArray jsonArray = new JsonArray(fences.Count);
			int num = 0;
			JsonObject jsonObject;
			foreach (HouseFence fence in fences)
			{
				int fenceID = fence.FenceID;
				jsonObject = new JsonObject();
				jsonObject.Add("eId", fenceID);
				jsonObject.Add("houseID", fence.HouseId);
				JsonObject item = jsonObject;
				jsonArray.Add(item);
				num++;
			}
			jsonObject = new JsonObject();
			jsonObject.Add("fence", jsonArray);
			return jsonObject;
		}

		private void Clear()
		{
			foreach (HouseFence fence in fences)
			{
				foreach (FenceTile fenceTile in fence.FenceTiles)
				{
					UnityEngine.Object.Destroy(fenceTile.go);
				}
			}
			fences.Clear();
		}

		public void Deserialize(Player player, JsonObject _data)
		{
			Clear();
			if (DeleteButton != null)
			{
				DeleteButton.gameObject.SetActive(false);
			}
			JsonArray jsonArray = _data.Get<JsonArray>("fence");
			if (jsonArray != null)
			{
				foreach (JsonObject item2 in jsonArray)
				{
					ushort houseId = item2.Get("houseID", (ushort)0);
					int fenceID = item2.Get("eId", 0);
					HouseFence houseFence = new HouseFence();
					houseFence.FenceID = fenceID;
					houseFence.HouseId = houseId;
					HouseFence item = houseFence;
					fences.Add(item);
				}
			}
			else
			{
				fences.AddRange(InitFences);
			}
			UnSuscribe();
			Suscribe();
		}
	}
}
