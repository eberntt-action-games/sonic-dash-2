using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Spine
{
	public class SkeletonBinary
	{
		private struct BoneTemp
		{
			public BoneData Bone;

			public int ParentIndex;

			public BoneTemp(BoneData _bone, int _parentIndex)
			{
				Bone = _bone;
				ParentIndex = _parentIndex;
			}
		}

		public const int TIMELINE_SCALE = 0;

		public const int TIMELINE_ROTATE = 1;

		public const int TIMELINE_TRANSLATE = 2;

		public const int TIMELINE_ATTACHMENT = 3;

		public const int TIMELINE_COLOR = 4;

		public const int TIMELINE_FLIPX = 5;

		public const int TIMELINE_FLIPY = 6;

		public const int CURVE_LINEAR = 0;

		public const int CURVE_STEPPED = 1;

		public const int CURVE_BEZIER = 2;

		private AttachmentLoader attachmentLoader;

		private char[] chars = new char[32];

		private byte[] buffer = new byte[4];

		public float Scale { get; set; }

		public SkeletonBinary(params Atlas[] atlasArray)
			: this(new AtlasAttachmentLoader(atlasArray))
		{
		}

		public SkeletonBinary(AttachmentLoader attachmentLoader)
		{
			if (attachmentLoader == null)
			{
				throw new ArgumentNullException("attachmentLoader cannot be null.");
			}
			this.attachmentLoader = attachmentLoader;
			Scale = 1f;
		}

		public SkeletonData ReadSkeletonData(string path)
		{
			using (BufferedStream input = new BufferedStream(new FileStream(path, FileMode.Open)))
			{
				SkeletonData skeletonData = ReadSkeletonData(input);
				skeletonData.name = Path.GetFileNameWithoutExtension(path);
				return skeletonData;
			}
		}

		public SkeletonData ReadSkeletonData(Stream input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input cannot be null.");
			}
			float scale = Scale;
			SkeletonData skeletonData = new SkeletonData();
			bool nonessential = false;
			int num = ReadInt(input, true);
			BoneTemp[] array = new BoneTemp[num];
			for (int i = 0; i < num; i++)
			{
				string name = ReadString(input);
				int parentIndex = ReadInt(input, true) - 1;
				BoneData boneData = new BoneData(name, null);
				boneData.x = ReadFloat(input) * scale;
				boneData.y = ReadFloat(input) * scale;
				boneData.scaleX = ReadFloat(input);
				boneData.scaleY = ReadFloat(input);
				boneData.rotation = ReadFloat(input);
				boneData.length = ReadFloat(input) * scale;
				boneData.flipX = !ReadBoolean(input);
				boneData.flipY = !ReadBoolean(input);
				BoneData boneData2 = boneData;
				array[i] = new BoneTemp(boneData2, parentIndex);
				skeletonData.bones.Add(boneData2);
			}
			for (int j = 0; j < array.Length; j++)
			{
				BoneTemp boneTemp = array[j];
				if (boneTemp.ParentIndex >= 0)
				{
					boneTemp.Bone.parent = skeletonData.bones.Items[boneTemp.ParentIndex];
				}
			}
			int k = 0;
			for (int num2 = ReadInt(input, true); k < num2; k++)
			{
				string name2 = ReadString(input);
				BoneData boneData3 = skeletonData.bones.Items[ReadInt(input, true)];
				SlotData slotData = new SlotData(name2, boneData3);
				int num3 = ReadInt(input);
				slotData.r = (float)((num3 & 0xFF000000u) >> 24) / 255f;
				slotData.g = (float)((num3 & 0xFF0000) >> 16) / 255f;
				slotData.b = (float)((num3 & 0xFF00) >> 8) / 255f;
				slotData.a = (float)(num3 & 0xFF) / 255f;
				slotData.attachmentName = ReadString(input);
				slotData.blendMode = (BlendMode)ReadInt(input, true);
				skeletonData.slots.Add(slotData);
			}
			Skin skin = ReadSkin(input, "default", nonessential);
			if (skin != null)
			{
				skeletonData.defaultSkin = skin;
				skeletonData.skins.Add(skin);
			}
			int l = 0;
			for (int num4 = ReadInt(input, true); l < num4; l++)
			{
				skeletonData.skins.Add(ReadSkin(input, ReadString(input), nonessential));
			}
			int m = 0;
			for (int num5 = ReadInt(input, true); m < num5; m++)
			{
				EventData eventData = new EventData(ReadString(input));
				eventData.Int = ReadInt(input, false);
				eventData.Float = ReadFloat(input);
				eventData.String = ReadString(input);
				skeletonData.events.Add(eventData);
			}
			int n = 0;
			for (int num6 = ReadInt(input, true); n < num6; n++)
			{
				ReadAnimation(ReadString(input), input, skeletonData);
			}
			skeletonData.bones.TrimExcess();
			skeletonData.slots.TrimExcess();
			skeletonData.skins.TrimExcess();
			skeletonData.events.TrimExcess();
			skeletonData.animations.TrimExcess();
			skeletonData.ikConstraints.TrimExcess();
			return skeletonData;
		}

		private Skin ReadSkin(Stream input, string skinName, bool nonessential)
		{
			int num = ReadInt(input, true);
			if (num == 0)
			{
				return null;
			}
			Skin skin = new Skin(skinName);
			for (int i = 0; i < num; i++)
			{
				int slotIndex = ReadInt(input, true);
				int j = 0;
				for (int num2 = ReadInt(input, true); j < num2; j++)
				{
					string text = ReadString(input);
					skin.AddAttachment(slotIndex, text, ReadAttachment(input, skin, text, nonessential));
				}
			}
			return skin;
		}

		private Attachment ReadAttachment(Stream input, Skin skin, string attachmentName, bool nonessential)
		{
			float scale = Scale;
			string text = ReadString(input);
			if (text == null)
			{
				text = attachmentName;
			}
			switch ((AttachmentType)input.ReadByte())
			{
			case AttachmentType.region:
			{
				string text3 = ReadString(input);
				if (text3 == null)
				{
					text3 = text;
				}
				RegionAttachment regionAttachment = attachmentLoader.NewRegionAttachment(skin, text, text3);
				if (regionAttachment == null)
				{
					return null;
				}
				regionAttachment.Path = text3;
				regionAttachment.x = ReadFloat(input) * scale;
				regionAttachment.y = ReadFloat(input) * scale;
				regionAttachment.scaleX = ReadFloat(input);
				regionAttachment.scaleY = ReadFloat(input);
				regionAttachment.rotation = ReadFloat(input);
				regionAttachment.width = ReadFloat(input) * scale;
				regionAttachment.height = ReadFloat(input) * scale;
				int num5 = ReadInt(input);
				regionAttachment.r = (float)((num5 & 0xFF000000u) >> 24) / 255f;
				regionAttachment.g = (float)((num5 & 0xFF0000) >> 16) / 255f;
				regionAttachment.b = (float)((num5 & 0xFF00) >> 8) / 255f;
				regionAttachment.a = (float)(num5 & 0xFF) / 255f;
				regionAttachment.UpdateOffset();
				return regionAttachment;
			}
			case AttachmentType.boundingbox:
			{
				BoundingBoxAttachment boundingBoxAttachment = attachmentLoader.NewBoundingBoxAttachment(skin, text);
				if (boundingBoxAttachment == null)
				{
					return null;
				}
				boundingBoxAttachment.vertices = ReadFloatArray(input, scale);
				return boundingBoxAttachment;
			}
			case AttachmentType.mesh:
			{
				string text4 = ReadString(input);
				if (text4 == null)
				{
					text4 = text;
				}
				MeshAttachment meshAttachment = attachmentLoader.NewMeshAttachment(skin, text, text4);
				if (meshAttachment == null)
				{
					return null;
				}
				meshAttachment.Path = text4;
				meshAttachment.regionUVs = ReadFloatArray(input, 1f);
				meshAttachment.triangles = ReadShortArray(input);
				meshAttachment.vertices = ReadFloatArray(input, scale);
				meshAttachment.UpdateUVs();
				int num6 = ReadInt(input);
				meshAttachment.r = (float)((num6 & 0xFF000000u) >> 24) / 255f;
				meshAttachment.g = (float)((num6 & 0xFF0000) >> 16) / 255f;
				meshAttachment.b = (float)((num6 & 0xFF00) >> 8) / 255f;
				meshAttachment.a = (float)(num6 & 0xFF) / 255f;
				meshAttachment.HullLength = ReadInt(input, true) * 2;
				if (nonessential)
				{
					meshAttachment.Edges = ReadIntArray(input);
					meshAttachment.Width = ReadFloat(input) * scale;
					meshAttachment.Height = ReadFloat(input) * scale;
				}
				return meshAttachment;
			}
			case AttachmentType.skinnedmesh:
			{
				string text2 = ReadString(input);
				if (text2 == null)
				{
					text2 = text;
				}
				SkinnedMeshAttachment skinnedMeshAttachment = attachmentLoader.NewSkinnedMeshAttachment(skin, text, text2);
				if (skinnedMeshAttachment == null)
				{
					return null;
				}
				skinnedMeshAttachment.Path = text2;
				float[] array = ReadFloatArray(input, 1f);
				int[] triangles = ReadShortArray(input);
				int num = ReadInt(input, true);
				List<float> list = new List<float>(array.Length * 3 * 3);
				List<int> list2 = new List<int>(array.Length * 3);
				for (int i = 0; i < num; i++)
				{
					int num2 = (int)ReadFloat(input);
					list2.Add(num2);
					for (int num3 = i + num2 * 4; i < num3; i += 4)
					{
						list2.Add((int)ReadFloat(input));
						list.Add(ReadFloat(input) * scale);
						list.Add(ReadFloat(input) * scale);
						list.Add(ReadFloat(input));
					}
				}
				skinnedMeshAttachment.bones = list2.ToArray();
				skinnedMeshAttachment.weights = list.ToArray();
				skinnedMeshAttachment.triangles = triangles;
				skinnedMeshAttachment.regionUVs = array;
				skinnedMeshAttachment.UpdateUVs();
				int num4 = ReadInt(input);
				skinnedMeshAttachment.r = (float)((num4 & 0xFF000000u) >> 24) / 255f;
				skinnedMeshAttachment.g = (float)((num4 & 0xFF0000) >> 16) / 255f;
				skinnedMeshAttachment.b = (float)((num4 & 0xFF00) >> 8) / 255f;
				skinnedMeshAttachment.a = (float)(num4 & 0xFF) / 255f;
				skinnedMeshAttachment.HullLength = ReadInt(input, true) * 2;
				if (nonessential)
				{
					skinnedMeshAttachment.Edges = ReadIntArray(input);
					skinnedMeshAttachment.Width = ReadFloat(input) * scale;
					skinnedMeshAttachment.Height = ReadFloat(input) * scale;
				}
				return skinnedMeshAttachment;
			}
			default:
				return null;
			}
		}

		private float[] ReadFloatArray(Stream input, float scale)
		{
			int num = ReadInt(input, true);
			float[] array = new float[num];
			if (scale == 1f)
			{
				for (int i = 0; i < num; i++)
				{
					array[i] = ReadFloat(input);
				}
			}
			else
			{
				for (int j = 0; j < num; j++)
				{
					array[j] = ReadFloat(input) * scale;
				}
			}
			return array;
		}

		private int[] ReadShortArray(Stream input)
		{
			int num = ReadInt(input, true);
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = (input.ReadByte() << 8) + input.ReadByte();
			}
			return array;
		}

		private int[] ReadIntArray(Stream input)
		{
			int num = ReadInt(input, true);
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = ReadInt(input, true);
			}
			return array;
		}

		private void ReadAnimation(string name, Stream input, SkeletonData skeletonData)
		{
			ExposedList<Timeline> exposedList = new ExposedList<Timeline>();
			float scale = Scale;
			float num = 0f;
			int i = 0;
			for (int num2 = ReadInt(input, true); i < num2; i++)
			{
				int boneIndex = ReadInt(input, true);
				int j = 0;
				for (int num3 = ReadInt(input, true); j < num3; j++)
				{
					int num4 = input.ReadByte();
					int num5 = ReadInt(input, true);
					object obj;
					FlipXTimeline flipXTimeline;
					switch (num4)
					{
					case 1:
					{
						RotateTimeline rotateTimeline = new RotateTimeline(num5);
						rotateTimeline.boneIndex = boneIndex;
						for (int m = 0; m < num5; m++)
						{
							rotateTimeline.SetFrame(m, ReadFloat(input), ReadFloat(input));
							if (m < num5 - 1)
							{
								ReadCurve(input, m, rotateTimeline);
							}
						}
						exposedList.Add(rotateTimeline);
						num = Math.Max(num, rotateTimeline.frames[num5 * 2 - 2]);
						break;
					}
					case 0:
					case 2:
					{
						float num6 = 1f;
						TranslateTimeline translateTimeline;
						if (num4 == 0)
						{
							translateTimeline = new ScaleTimeline(num5);
						}
						else
						{
							translateTimeline = new TranslateTimeline(num5);
							num6 = scale;
						}
						translateTimeline.boneIndex = boneIndex;
						for (int l = 0; l < num5; l++)
						{
							translateTimeline.SetFrame(l, ReadFloat(input), ReadFloat(input) * num6, ReadFloat(input) * num6);
							if (l < num5 - 1)
							{
								ReadCurve(input, l, translateTimeline);
							}
						}
						exposedList.Add(translateTimeline);
						num = Math.Max(num, translateTimeline.frames[num5 * 3 - 3]);
						break;
					}
					case 5:
						obj = new FlipXTimeline(num5);
						goto IL_01b1;
					case 6:
						obj = new FlipYTimeline(num5);
						goto IL_01b1;
					default:
						{
							Debug.LogError("Bone: Unable to find timeline of kind #" + num4);
							break;
						}
						IL_01b1:
						flipXTimeline = (FlipXTimeline)obj;
						flipXTimeline.boneIndex = boneIndex;
						for (int k = 0; k < num5; k++)
						{
							flipXTimeline.SetFrame(k, ReadFloat(input), ReadBoolean(input));
						}
						exposedList.Add(flipXTimeline);
						num = Math.Max(num, flipXTimeline.frames[num5 * 2 - 2]);
						break;
					}
				}
			}
			int n = 0;
			for (int num7 = ReadInt(input, true); n < num7; n++)
			{
				int slotIndex = ReadInt(input, true);
				int num8 = 0;
				for (int num9 = ReadInt(input, true); num8 < num9; num8++)
				{
					int num10 = input.ReadByte();
					int num11 = ReadInt(input, true);
					switch (num10)
					{
					case 4:
					{
						ColorTimeline colorTimeline = new ColorTimeline(num11);
						colorTimeline.slotIndex = slotIndex;
						for (int num13 = 0; num13 < num11; num13++)
						{
							float time = ReadFloat(input);
							int num14 = ReadInt(input);
							float r = (float)((num14 & 0xFF000000u) >> 24) / 255f;
							float g = (float)((num14 & 0xFF0000) >> 16) / 255f;
							float b = (float)((num14 & 0xFF00) >> 8) / 255f;
							float a = (float)(num14 & 0xFF) / 255f;
							colorTimeline.SetFrame(num13, time, r, g, b, a);
							if (num13 < num11 - 1)
							{
								ReadCurve(input, num13, colorTimeline);
							}
						}
						exposedList.Add(colorTimeline);
						num = Math.Max(num, colorTimeline.frames[num11 * 5 - 5]);
						break;
					}
					case 3:
					{
						AttachmentTimeline attachmentTimeline = new AttachmentTimeline(num11);
						attachmentTimeline.slotIndex = slotIndex;
						for (int num12 = 0; num12 < num11; num12++)
						{
							attachmentTimeline.SetFrame(num12, ReadFloat(input), ReadString(input));
						}
						exposedList.Add(attachmentTimeline);
						num = Math.Max(num, attachmentTimeline.frames[num11 - 1]);
						break;
					}
					default:
						Debug.LogError("Slot: Unable to find timeline of kind #" + num10);
						break;
					}
				}
			}
			int num15 = ReadInt(input, true);
			if (num15 > 0)
			{
				EventTimeline eventTimeline = new EventTimeline(num15);
				for (int num16 = 0; num16 < num15; num16++)
				{
					float time2 = ReadFloat(input);
					EventData eventData = skeletonData.events.Items[ReadInt(input, true)];
					Event obj2 = new Event(eventData);
					obj2.Int = ReadInt(input, false);
					obj2.Float = ReadFloat(input);
					obj2.String = ((!ReadBoolean(input)) ? eventData.String : ReadString(input));
					eventTimeline.SetFrame(num16, time2, obj2);
				}
				exposedList.Add(eventTimeline);
				num = Math.Max(num, eventTimeline.frames[num15 - 1]);
			}
			int num17 = ReadInt(input, true);
			if (num17 > 0)
			{
				DrawOrderTimeline drawOrderTimeline = new DrawOrderTimeline(num17);
				int count = skeletonData.slots.Count;
				for (int num18 = 0; num18 < num17; num18++)
				{
					int num19 = ReadInt(input, true);
					int[] array = new int[count];
					for (int num20 = count - 1; num20 >= 0; num20--)
					{
						array[num20] = -1;
					}
					int[] array2 = new int[count - num19];
					int num21 = 0;
					int num22 = 0;
					for (int num23 = 0; num23 < num19; num23++)
					{
						int num24 = ReadInt(input, true);
						while (num21 != num24)
						{
							array2[num22++] = num21++;
						}
						array[num21 + ReadInt(input, true)] = num21++;
					}
					while (num21 < count)
					{
						array2[num22++] = num21++;
					}
					for (int num25 = count - 1; num25 >= 0; num25--)
					{
						if (array[num25] == -1)
						{
							array[num25] = array2[--num22];
						}
					}
					drawOrderTimeline.SetFrame(num18, ReadFloat(input), array);
				}
				exposedList.Add(drawOrderTimeline);
				num = Math.Max(num, drawOrderTimeline.frames[num17 - 1]);
			}
			exposedList.TrimExcess();
			skeletonData.animations.Add(new Animation(name, exposedList, num));
		}

		private void ReadCurve(Stream input, int frameIndex, CurveTimeline timeline)
		{
			switch (input.ReadByte())
			{
			case 1:
				timeline.SetStepped(frameIndex);
				break;
			case 2:
				timeline.SetCurve(frameIndex, ReadFloat(input), ReadFloat(input), ReadFloat(input), ReadFloat(input));
				break;
			}
		}

		private sbyte ReadSByte(Stream input)
		{
			int num = input.ReadByte();
			if (num == -1)
			{
				throw new EndOfStreamException();
			}
			return (sbyte)num;
		}

		private bool ReadBoolean(Stream input)
		{
			return input.ReadByte() != 0;
		}

		private float ReadFloat(Stream input)
		{
			buffer[3] = (byte)input.ReadByte();
			buffer[2] = (byte)input.ReadByte();
			buffer[1] = (byte)input.ReadByte();
			buffer[0] = (byte)input.ReadByte();
			return BitConverter.ToSingle(buffer, 0);
		}

		private int ReadInt(Stream input)
		{
			return (input.ReadByte() << 24) + (input.ReadByte() << 16) + (input.ReadByte() << 8) + input.ReadByte();
		}

		private int ReadInt(Stream input, bool optimizePositive)
		{
			int num = input.ReadByte();
			int num2 = num & 0x7F;
			if ((num & 0x80) != 0)
			{
				num = input.ReadByte();
				num2 |= (num & 0x7F) << 7;
				if ((num & 0x80) != 0)
				{
					num = input.ReadByte();
					num2 |= (num & 0x7F) << 14;
					if ((num & 0x80) != 0)
					{
						num = input.ReadByte();
						num2 |= (num & 0x7F) << 21;
						if ((num & 0x80) != 0)
						{
							num = input.ReadByte();
							num2 |= (num & 0x7F) << 28;
						}
					}
				}
			}
			return (!optimizePositive) ? ((num2 >> 1) ^ -(num2 & 1)) : num2;
		}

		private string ReadString(Stream input)
		{
			int num = ReadInt(input, true);
			switch (num)
			{
			case 0:
				return null;
			case 1:
				return string.Empty;
			default:
			{
				num--;
				char[] array = chars;
				if (array.Length < num)
				{
					array = (chars = new char[num]);
				}
				int num2 = 0;
				int num3 = 0;
				while (num2 < num)
				{
					num3 = input.ReadByte();
					if (num3 > 127)
					{
						break;
					}
					array[num2++] = (char)num3;
				}
				if (num2 < num)
				{
					ReadUtf8_slow(input, num, num2, num3);
				}
				return new string(array, 0, num);
			}
			}
		}

		private void ReadUtf8_slow(Stream input, int charCount, int charIndex, int b)
		{
			char[] array = chars;
			while (true)
			{
				switch (b >> 4)
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
					array[charIndex] = (char)b;
					break;
				case 12:
				case 13:
					array[charIndex] = (char)(((b & 0x1F) << 6) | (input.ReadByte() & 0x3F));
					break;
				case 14:
					array[charIndex] = (char)(((b & 0xF) << 12) | ((input.ReadByte() & 0x3F) << 6) | (input.ReadByte() & 0x3F));
					break;
				}
				if (++charIndex >= charCount)
				{
					break;
				}
				b = input.ReadByte() & 0xFF;
			}
		}
	}
}
