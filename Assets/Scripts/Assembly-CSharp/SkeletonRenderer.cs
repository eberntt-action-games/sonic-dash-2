using System;
using System.Collections.Generic;
using Spine;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SkeletonRenderer : MonoBehaviour
{
	public delegate void SkeletonRendererDelegate(SkeletonRenderer skeletonRenderer);

	private class MeshState
	{
		public class SingleMeshState
		{
			public bool immutableTriangles;

			public bool requiresUpdate;

			public readonly ExposedList<Attachment> attachments = new ExposedList<Attachment>();

			public readonly ExposedList<bool> attachmentsFlipState = new ExposedList<bool>();

			public readonly ExposedList<AddSubmeshArguments> addSubmeshArguments = new ExposedList<AddSubmeshArguments>();

			public void UpdateAttachmentCount(int attachmentCount)
			{
				attachmentsFlipState.GrowIfNeeded(attachmentCount);
				attachmentsFlipState.Count = attachmentCount;
				attachments.GrowIfNeeded(attachmentCount);
				attachments.Count = attachmentCount;
			}
		}

		public struct AddSubmeshArguments
		{
			public Material material;

			public int startSlot;

			public int endSlot;

			public int triangleCount;

			public int firstVertex;

			public bool isLastSubmesh;

			public bool Equals(ref AddSubmeshArguments other)
			{
				return startSlot == other.startSlot && endSlot == other.endSlot && triangleCount == other.triangleCount && firstVertex == other.firstVertex;
			}
		}

		public int vertexCount;

		public readonly SingleMeshState buffer = new SingleMeshState();

		public readonly SingleMeshState stateMesh1 = new SingleMeshState();

		public readonly SingleMeshState stateMesh2 = new SingleMeshState();
	}

	public SkeletonRendererDelegate OnReset;

	public SkeletonDataAsset skeletonDataAsset;

	public string initialSkinName;

	public bool calculateNormals;

	public bool calculateTangents;

	public float zSpacing;

	public bool renderMeshes = true;

	public bool immutableTriangles;

	public bool frontFacing;

	public bool logErrors;

	[SpineSlot("", "", false)]
	public string[] submeshSeparators = new string[0];

	[HideInInspector]
	public List<Slot> submeshSeparatorSlots = new List<Slot>();

	[NonSerialized]
	public bool valid;

	[NonSerialized]
	public Skeleton skeleton;

	private MeshRenderer meshRenderer;

	private MeshFilter meshFilter;

	private Mesh mesh1;

	private Mesh mesh2;

	private bool useMesh1;

	private float[] tempVertices = new float[8];

	private Vector3[] vertices;

	private Color32[] colors;

	private Vector2[] uvs;

	private Material[] sharedMaterials = new Material[0];

	private MeshState meshState = new MeshState();

	private readonly ExposedList<Material> submeshMaterials = new ExposedList<Material>();

	private readonly ExposedList<Submesh> submeshes = new ExposedList<Submesh>();

	private SkeletonUtilitySubmeshRenderer[] submeshRenderers;

	public virtual void Awake()
	{
		if ((bool)skeletonDataAsset)
		{
			Reset();
		}
	}

	public virtual void Reset()
	{
		if (meshFilter != null)
		{
			meshFilter.sharedMesh = null;
		}
		else
		{
			meshFilter = GetComponent<MeshFilter>();
		}
		if (!meshRenderer)
		{
			meshRenderer = GetComponent<MeshRenderer>();
		}
		meshRenderer.sharedMaterial = null;
		if (mesh1 != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(mesh1);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(mesh1);
			}
		}
		if (mesh2 != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(mesh2);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(mesh2);
			}
		}
		meshState = new MeshState();
		mesh1 = null;
		mesh2 = null;
		vertices = null;
		colors = null;
		uvs = null;
		sharedMaterials = new Material[0];
		submeshMaterials.Clear();
		submeshes.Clear();
		skeleton = null;
		valid = false;
		if (!skeletonDataAsset)
		{
			if (logErrors)
			{
				Debug.LogError("Missing SkeletonData asset.", this);
			}
			return;
		}
		SkeletonData skeletonData = skeletonDataAsset.GetSkeletonData(false);
		if (skeletonData != null)
		{
			valid = true;
			mesh1 = newMesh();
			mesh2 = newMesh();
			vertices = new Vector3[0];
			skeleton = new Skeleton(skeletonData);
			if (initialSkinName != null && initialSkinName.Length > 0 && initialSkinName != "default")
			{
				skeleton.SetSkin(initialSkinName);
			}
			submeshSeparatorSlots.Clear();
			for (int i = 0; i < submeshSeparators.Length; i++)
			{
				submeshSeparatorSlots.Add(skeleton.FindSlot(submeshSeparators[i]));
			}
			CollectSubmeshRenderers();
			LateUpdate();
			if (OnReset != null)
			{
				OnReset(this);
			}
		}
	}

	public void CollectSubmeshRenderers()
	{
		submeshRenderers = GetComponentsInChildren<SkeletonUtilitySubmeshRenderer>();
	}

	public virtual void OnDestroy()
	{
		if (mesh1 != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(mesh1);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(mesh1);
			}
		}
		if (mesh2 != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(mesh2);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(mesh2);
			}
		}
		mesh1 = null;
		mesh2 = null;
	}

	private static Mesh newMesh()
	{
		Mesh mesh = new Mesh();
		mesh.name = "Skeleton Mesh";
		mesh.hideFlags = HideFlags.HideAndDontSave;
		mesh.MarkDynamic();
		return mesh;
	}

	public virtual void LateUpdate()
	{
		if (!valid || (!meshRenderer.enabled && submeshRenderers.Length == 0))
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int firstVertex = 0;
		int startSlot = 0;
		Material material = null;
		ExposedList<Slot> drawOrder = skeleton.drawOrder;
		Slot[] items = drawOrder.Items;
		int count = drawOrder.Count;
		int count2 = submeshSeparatorSlots.Count;
		bool flag = renderMeshes;
		MeshState.SingleMeshState buffer = meshState.buffer;
		ExposedList<Attachment> attachments = buffer.attachments;
		attachments.Clear();
		buffer.UpdateAttachmentCount(count);
		Attachment[] items2 = attachments.Items;
		ExposedList<bool> attachmentsFlipState = buffer.attachmentsFlipState;
		bool[] items3 = buffer.attachmentsFlipState.Items;
		ExposedList<MeshState.AddSubmeshArguments> addSubmeshArguments = buffer.addSubmeshArguments;
		addSubmeshArguments.Clear(false);
		MeshState.SingleMeshState singleMeshState = ((!useMesh1) ? meshState.stateMesh2 : meshState.stateMesh1);
		ExposedList<Attachment> attachments2 = singleMeshState.attachments;
		Attachment[] items4 = attachments2.Items;
		ExposedList<bool> attachmentsFlipState2 = singleMeshState.attachmentsFlipState;
		bool[] items5 = attachmentsFlipState2.Items;
		bool flag2 = singleMeshState.requiresUpdate || drawOrder.Count != attachments2.Count || immutableTriangles != singleMeshState.immutableTriangles;
		for (int i = 0; i < count; i++)
		{
			Slot slot = items[i];
			Bone bone = slot.bone;
			Attachment attachment = slot.attachment;
			bool flag3 = bone.worldScaleY >= 0f == bone.worldScaleX >= 0f;
			bool flag4 = (items3[i] = frontFacing && bone.worldFlipX != bone.worldFlipY == flag3);
			items2[i] = attachment;
			flag2 = flag2 || attachment != items4[i] || flag4 != items5[i];
			RegionAttachment regionAttachment = attachment as RegionAttachment;
			object rendererObject;
			int num3;
			int num4;
			if (regionAttachment != null)
			{
				rendererObject = regionAttachment.RendererObject;
				num3 = 4;
				num4 = 6;
			}
			else
			{
				if (!flag)
				{
					continue;
				}
				MeshAttachment meshAttachment = attachment as MeshAttachment;
				if (meshAttachment != null)
				{
					rendererObject = meshAttachment.RendererObject;
					num3 = meshAttachment.vertices.Length >> 1;
					num4 = meshAttachment.triangles.Length;
				}
				else
				{
					SkinnedMeshAttachment skinnedMeshAttachment = attachment as SkinnedMeshAttachment;
					if (skinnedMeshAttachment == null)
					{
						continue;
					}
					rendererObject = skinnedMeshAttachment.RendererObject;
					num3 = skinnedMeshAttachment.uvs.Length >> 1;
					num4 = skinnedMeshAttachment.triangles.Length;
				}
			}
			Material material2 = (Material)((AtlasRegion)rendererObject).page.rendererObject;
			if ((material != null && material.GetInstanceID() != material2.GetInstanceID()) || (count2 > 0 && submeshSeparatorSlots.Contains(slot)))
			{
				addSubmeshArguments.Add(new MeshState.AddSubmeshArguments
				{
					material = material,
					startSlot = startSlot,
					endSlot = i,
					triangleCount = num2,
					firstVertex = firstVertex,
					isLastSubmesh = false
				});
				num2 = 0;
				firstVertex = num;
				startSlot = i;
			}
			material = material2;
			num2 += num4;
			num += num3;
		}
		addSubmeshArguments.Add(new MeshState.AddSubmeshArguments
		{
			material = material,
			startSlot = startSlot,
			endSlot = count,
			triangleCount = num2,
			firstVertex = firstVertex,
			isLastSubmesh = true
		});
		flag2 = flag2 || sharedMaterials.Length != addSubmeshArguments.Count || CheckIfMustUpdateMeshStructure(addSubmeshArguments);
		if (!flag2)
		{
			MeshState.AddSubmeshArguments[] items6 = addSubmeshArguments.Items;
			int j = 0;
			for (int num5 = sharedMaterials.Length; j < num5; j++)
			{
				if (sharedMaterials[j] != items6[j].material)
				{
					flag2 = true;
					break;
				}
			}
		}
		if (flag2)
		{
			submeshMaterials.Clear();
			MeshState.AddSubmeshArguments[] items7 = addSubmeshArguments.Items;
			int k = 0;
			for (int count3 = addSubmeshArguments.Count; k < count3; k++)
			{
				AddSubmesh(items7[k], attachmentsFlipState);
			}
			if (submeshMaterials.Count == sharedMaterials.Length)
			{
				submeshMaterials.CopyTo(sharedMaterials);
			}
			else
			{
				sharedMaterials = submeshMaterials.ToArray();
			}
			meshRenderer.sharedMaterials = sharedMaterials;
		}
		Vector3[] array = vertices;
		bool flag5 = num > array.Length;
		if (flag5)
		{
			array = (vertices = new Vector3[num]);
			colors = new Color32[num];
			uvs = new Vector2[num];
			mesh1.Clear();
			mesh2.Clear();
			meshState.stateMesh1.requiresUpdate = true;
			meshState.stateMesh2.requiresUpdate = true;
		}
		else
		{
			Vector3 zero = Vector3.zero;
			int l = num;
			for (int vertexCount = meshState.vertexCount; l < vertexCount; l++)
			{
				array[l] = zero;
			}
		}
		meshState.vertexCount = num;
		float num6 = zSpacing;
		float[] array2 = tempVertices;
		Vector2[] array3 = uvs;
		Color32[] array4 = colors;
		int num7 = 0;
		Color32 color = Color.white;
		float num8 = skeleton.a * 255f;
		float r = skeleton.r;
		float g = skeleton.g;
		float b = skeleton.b;
		Vector3 vector = default(Vector3);
		Vector3 vector2 = default(Vector3);
		if (num == 0)
		{
			vector = new Vector3(0f, 0f, 0f);
			vector2 = new Vector3(0f, 0f, 0f);
		}
		else
		{
			vector.x = 2.1474836E+09f;
			vector.y = 2.1474836E+09f;
			vector2.x = -2.1474836E+09f;
			vector2.y = -2.1474836E+09f;
			if (num6 > 0f)
			{
				vector.z = 0f;
				vector2.z = num6 * (float)(count - 1);
			}
			else
			{
				vector.z = num6 * (float)(count - 1);
				vector2.z = 0f;
			}
			int num9 = 0;
			do
			{
				Slot slot2 = items[num9];
				Attachment attachment2 = slot2.attachment;
				RegionAttachment regionAttachment2 = attachment2 as RegionAttachment;
				if (regionAttachment2 != null)
				{
					regionAttachment2.ComputeWorldVertices(slot2.bone, array2);
					float z = (float)num9 * num6;
					float num10 = array2[0];
					float num11 = array2[1];
					float num12 = array2[2];
					float num13 = array2[3];
					float num14 = array2[4];
					float num15 = array2[5];
					float num16 = array2[6];
					float num17 = array2[7];
					array[num7].x = num10;
					array[num7].y = num11;
					array[num7].z = z;
					array[num7 + 1].x = num16;
					array[num7 + 1].y = num17;
					array[num7 + 1].z = z;
					array[num7 + 2].x = num12;
					array[num7 + 2].y = num13;
					array[num7 + 2].z = z;
					array[num7 + 3].x = num14;
					array[num7 + 3].y = num15;
					array[num7 + 3].z = z;
					color.a = (byte)(num8 * slot2.a * regionAttachment2.a);
					color.r = (byte)(r * slot2.r * regionAttachment2.r * (float)(int)color.a);
					color.g = (byte)(g * slot2.g * regionAttachment2.g * (float)(int)color.a);
					color.b = (byte)(b * slot2.b * regionAttachment2.b * (float)(int)color.a);
					if (slot2.data.blendMode == BlendMode.additive)
					{
						color.a = 0;
					}
					array4[num7] = color;
					array4[num7 + 1] = color;
					array4[num7 + 2] = color;
					array4[num7 + 3] = color;
					float[] array5 = regionAttachment2.uvs;
					array3[num7].x = array5[0];
					array3[num7].y = array5[1];
					array3[num7 + 1].x = array5[6];
					array3[num7 + 1].y = array5[7];
					array3[num7 + 2].x = array5[2];
					array3[num7 + 2].y = array5[3];
					array3[num7 + 3].x = array5[4];
					array3[num7 + 3].y = array5[5];
					if (num10 < vector.x)
					{
						vector.x = num10;
					}
					else if (num10 > vector2.x)
					{
						vector2.x = num10;
					}
					if (num12 < vector.x)
					{
						vector.x = num12;
					}
					else if (num12 > vector2.x)
					{
						vector2.x = num12;
					}
					if (num14 < vector.x)
					{
						vector.x = num14;
					}
					else if (num14 > vector2.x)
					{
						vector2.x = num14;
					}
					if (num16 < vector.x)
					{
						vector.x = num16;
					}
					else if (num16 > vector2.x)
					{
						vector2.x = num16;
					}
					if (num11 < vector.y)
					{
						vector.y = num11;
					}
					else if (num11 > vector2.y)
					{
						vector2.y = num11;
					}
					if (num13 < vector.y)
					{
						vector.y = num13;
					}
					else if (num13 > vector2.y)
					{
						vector2.y = num13;
					}
					if (num15 < vector.y)
					{
						vector.y = num15;
					}
					else if (num15 > vector2.y)
					{
						vector2.y = num15;
					}
					if (num17 < vector.y)
					{
						vector.y = num17;
					}
					else if (num17 > vector2.y)
					{
						vector2.y = num17;
					}
					num7 += 4;
				}
				else
				{
					if (!flag)
					{
						continue;
					}
					MeshAttachment meshAttachment2 = attachment2 as MeshAttachment;
					if (meshAttachment2 != null)
					{
						int num18 = meshAttachment2.vertices.Length;
						if (array2.Length < num18)
						{
							array2 = (tempVertices = new float[num18]);
						}
						meshAttachment2.ComputeWorldVertices(slot2, array2);
						color.a = (byte)(num8 * slot2.a * meshAttachment2.a);
						color.r = (byte)(r * slot2.r * meshAttachment2.r * (float)(int)color.a);
						color.g = (byte)(g * slot2.g * meshAttachment2.g * (float)(int)color.a);
						color.b = (byte)(b * slot2.b * meshAttachment2.b * (float)(int)color.a);
						if (slot2.data.blendMode == BlendMode.additive)
						{
							color.a = 0;
						}
						float[] array6 = meshAttachment2.uvs;
						float z2 = (float)num9 * num6;
						int num19 = 0;
						while (num19 < num18)
						{
							float num20 = array2[num19];
							float num21 = array2[num19 + 1];
							array[num7].x = num20;
							array[num7].y = num21;
							array[num7].z = z2;
							array4[num7] = color;
							array3[num7].x = array6[num19];
							array3[num7].y = array6[num19 + 1];
							if (num20 < vector.x)
							{
								vector.x = num20;
							}
							else if (num20 > vector2.x)
							{
								vector2.x = num20;
							}
							if (num21 < vector.y)
							{
								vector.y = num21;
							}
							else if (num21 > vector2.y)
							{
								vector2.y = num21;
							}
							num19 += 2;
							num7++;
						}
						continue;
					}
					SkinnedMeshAttachment skinnedMeshAttachment2 = attachment2 as SkinnedMeshAttachment;
					if (skinnedMeshAttachment2 == null)
					{
						continue;
					}
					int num22 = skinnedMeshAttachment2.uvs.Length;
					if (array2.Length < num22)
					{
						array2 = (tempVertices = new float[num22]);
					}
					skinnedMeshAttachment2.ComputeWorldVertices(slot2, array2);
					color.a = (byte)(num8 * slot2.a * skinnedMeshAttachment2.a);
					color.r = (byte)(r * slot2.r * skinnedMeshAttachment2.r * (float)(int)color.a);
					color.g = (byte)(g * slot2.g * skinnedMeshAttachment2.g * (float)(int)color.a);
					color.b = (byte)(b * slot2.b * skinnedMeshAttachment2.b * (float)(int)color.a);
					if (slot2.data.blendMode == BlendMode.additive)
					{
						color.a = 0;
					}
					float[] array7 = skinnedMeshAttachment2.uvs;
					float z3 = (float)num9 * num6;
					int num23 = 0;
					while (num23 < num22)
					{
						float num24 = array2[num23];
						float num25 = array2[num23 + 1];
						array[num7].x = num24;
						array[num7].y = num25;
						array[num7].z = z3;
						array4[num7] = color;
						array3[num7].x = array7[num23];
						array3[num7].y = array7[num23 + 1];
						if (num24 < vector.x)
						{
							vector.x = num24;
						}
						else if (num24 > vector2.x)
						{
							vector2.x = num24;
						}
						if (num25 < vector.y)
						{
							vector.y = num25;
						}
						else if (num25 > vector2.y)
						{
							vector2.y = num25;
						}
						num23 += 2;
						num7++;
					}
				}
			}
			while (++num9 < count);
		}
		Mesh mesh = ((!useMesh1) ? mesh2 : mesh1);
		meshFilter.sharedMesh = mesh;
		mesh.vertices = array;
		mesh.colors32 = array4;
		mesh.uv = array3;
		if (flag2)
		{
			int num26 = (mesh.subMeshCount = submeshMaterials.Count);
			for (int m = 0; m < num26; m++)
			{
				mesh.SetTriangles(submeshes.Items[m].triangles, m);
			}
			singleMeshState.requiresUpdate = false;
		}
		Vector3 vector3 = vector2 - vector;
		Vector3 center = vector + vector3 * 0.5f;
		mesh.bounds = new Bounds(center, vector3);
		if (flag5 && calculateNormals)
		{
			Vector3[] array8 = new Vector3[num];
			Vector3 vector4 = new Vector3(0f, 0f, -1f);
			for (int n = 0; n < num; n++)
			{
				array8[n] = vector4;
			}
			((!useMesh1) ? mesh1 : mesh2).vertices = array;
			mesh1.normals = array8;
			mesh2.normals = array8;
			if (calculateTangents)
			{
				Vector4[] array9 = new Vector4[num];
				Vector3 vector5 = new Vector3(0f, 0f, 1f);
				for (int num27 = 0; num27 < num; num27++)
				{
					array9[num27] = vector5;
				}
				mesh1.tangents = array9;
				mesh2.tangents = array9;
			}
		}
		singleMeshState.immutableTriangles = immutableTriangles;
		attachments2.Clear();
		attachments2.GrowIfNeeded(attachments.Capacity);
		attachments2.Count = attachments.Count;
		attachments.CopyTo(attachments2.Items);
		attachmentsFlipState2.GrowIfNeeded(attachmentsFlipState.Capacity);
		attachmentsFlipState2.Count = attachmentsFlipState.Count;
		attachmentsFlipState.CopyTo(attachmentsFlipState2.Items);
		singleMeshState.addSubmeshArguments.GrowIfNeeded(addSubmeshArguments.Capacity);
		singleMeshState.addSubmeshArguments.Count = addSubmeshArguments.Count;
		addSubmeshArguments.CopyTo(singleMeshState.addSubmeshArguments.Items);
		if (submeshRenderers.Length > 0)
		{
			for (int num28 = 0; num28 < submeshRenderers.Length; num28++)
			{
				SkeletonUtilitySubmeshRenderer skeletonUtilitySubmeshRenderer = submeshRenderers[num28];
				if (skeletonUtilitySubmeshRenderer.submeshIndex < sharedMaterials.Length)
				{
					skeletonUtilitySubmeshRenderer.SetMesh(meshRenderer, (!useMesh1) ? mesh2 : mesh1, sharedMaterials[skeletonUtilitySubmeshRenderer.submeshIndex]);
				}
				else
				{
					skeletonUtilitySubmeshRenderer.GetComponent<Renderer>().enabled = false;
				}
			}
		}
		useMesh1 = !useMesh1;
	}

	private bool CheckIfMustUpdateMeshStructure(ExposedList<MeshState.AddSubmeshArguments> workingAddSubmeshArguments)
	{
		MeshState.SingleMeshState singleMeshState = ((!useMesh1) ? meshState.stateMesh2 : meshState.stateMesh1);
		ExposedList<MeshState.AddSubmeshArguments> addSubmeshArguments = singleMeshState.addSubmeshArguments;
		int count = workingAddSubmeshArguments.Count;
		if (addSubmeshArguments.Count != count)
		{
			return true;
		}
		for (int i = 0; i < count; i++)
		{
			if (!addSubmeshArguments.Items[i].Equals(ref workingAddSubmeshArguments.Items[i]))
			{
				return true;
			}
		}
		return false;
	}

	private void AddSubmesh(MeshState.AddSubmeshArguments submeshArguments, ExposedList<bool> flipStates)
	{
		int count = submeshMaterials.Count;
		submeshMaterials.Add(submeshArguments.material);
		if (submeshes.Count <= count)
		{
			submeshes.Add(new Submesh());
		}
		else if (immutableTriangles)
		{
			return;
		}
		Submesh submesh = submeshes.Items[count];
		int[] array = submesh.triangles;
		int triangleCount = submeshArguments.triangleCount;
		int num = submeshArguments.firstVertex;
		int num2 = array.Length;
		if (submeshArguments.isLastSubmesh && num2 > triangleCount)
		{
			for (int i = triangleCount; i < num2; i++)
			{
				array[i] = 0;
			}
			submesh.triangleCount = triangleCount;
		}
		else if (num2 != triangleCount)
		{
			array = (submesh.triangles = new int[triangleCount]);
			submesh.triangleCount = 0;
		}
		if (!renderMeshes && !frontFacing)
		{
			if (submesh.firstVertex != num || submesh.triangleCount < triangleCount)
			{
				submesh.triangleCount = triangleCount;
				submesh.firstVertex = num;
				int num3 = 0;
				while (num3 < triangleCount)
				{
					array[num3] = num;
					array[num3 + 1] = num + 2;
					array[num3 + 2] = num + 1;
					array[num3 + 3] = num + 2;
					array[num3 + 4] = num + 3;
					array[num3 + 5] = num + 1;
					num3 += 6;
					num += 4;
				}
			}
			return;
		}
		Slot[] items = skeleton.DrawOrder.Items;
		bool[] items2 = flipStates.Items;
		int num4 = 0;
		int j = submeshArguments.startSlot;
		for (int endSlot = submeshArguments.endSlot; j < endSlot; j++)
		{
			Attachment attachment = items[j].attachment;
			bool flag = items2[j];
			if (attachment is RegionAttachment)
			{
				if (!flag)
				{
					array[num4] = num;
					array[num4 + 1] = num + 2;
					array[num4 + 2] = num + 1;
					array[num4 + 3] = num + 2;
					array[num4 + 4] = num + 3;
					array[num4 + 5] = num + 1;
				}
				else
				{
					array[num4] = num + 1;
					array[num4 + 1] = num + 2;
					array[num4 + 2] = num;
					array[num4 + 3] = num + 1;
					array[num4 + 4] = num + 3;
					array[num4 + 5] = num + 2;
				}
				num4 += 6;
				num += 4;
				continue;
			}
			MeshAttachment meshAttachment = attachment as MeshAttachment;
			int num5;
			int[] triangles;
			if (meshAttachment != null)
			{
				num5 = meshAttachment.vertices.Length >> 1;
				triangles = meshAttachment.triangles;
			}
			else
			{
				SkinnedMeshAttachment skinnedMeshAttachment = attachment as SkinnedMeshAttachment;
				if (skinnedMeshAttachment == null)
				{
					continue;
				}
				num5 = skinnedMeshAttachment.uvs.Length >> 1;
				triangles = skinnedMeshAttachment.triangles;
			}
			if (flag)
			{
				int num6 = 0;
				int num7 = triangles.Length;
				while (num6 < num7)
				{
					array[num4 + 2] = num + triangles[num6];
					array[num4 + 1] = num + triangles[num6 + 1];
					array[num4] = num + triangles[num6 + 2];
					num6 += 3;
					num4 += 3;
				}
			}
			else
			{
				int num8 = 0;
				int num9 = triangles.Length;
				while (num8 < num9)
				{
					array[num4] = num + triangles[num8];
					num8++;
					num4++;
				}
			}
			num += num5;
		}
	}
}
