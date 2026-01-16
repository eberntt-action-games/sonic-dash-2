using System.Runtime.CompilerServices;

namespace Exyll
{
	public class BaseEncoder
	{
		private const char PaddingChar = '=';

		private readonly byte[] Map;

		public readonly char[] CharacterSet;

		public readonly bool PaddingEnabled;

		public BaseEncoder(char[] characterSet, bool paddingEnabled)
		{
			PaddingEnabled = paddingEnabled;
			CharacterSet = characterSet;
			Map = Create(CharacterSet);
		}

		public unsafe string ToBase(byte[] data)
		{
			//IL_002b->IL0032: Incompatible stack types: I vs Ref
			//IL_0052->IL005e: Incompatible stack types: I vs Ref
			//IL_00a3->IL00ab: Incompatible stack types: I vs Ref
			int num;
			if (data == null || (num = data.Length) == 0)
			{
				return string.Empty;
			}
			fixed (byte* ptr = &(data != null && data.Length != 0 ? ref data[0] : ref *(byte*)null))
			{
				fixed (char* ptr2 = &(CharacterSet != null && CharacterSet.Length != 0 ? ref CharacterSet[0] : ref *(char*)null))
				{
					byte* ptr3 = ptr;
					int num2 = num % 3;
					if (num2 > 0)
					{
						num2 = 3 - num2;
					}
					int num3 = (num - 1) / 3 + 1;
					int num4 = num3 * 4;
					char[] array = new char[num4];
					fixed (char* ptr4 = &(array != null && array.Length != 0 ? ref array[0] : ref *(char*)null))
					{
						char* ptr5 = ptr4;
						byte b;
						byte b2;
						byte b3;
						for (int i = 1; i < num3; i++)
						{
							b = *(ptr3++);
							b2 = *(ptr3++);
							b3 = *(ptr3++);
							*(ptr5++) = System.Runtime.CompilerServices.Unsafe.Add(ref *ptr2, (b & 0xFC) >> 2);
							*(ptr5++) = System.Runtime.CompilerServices.Unsafe.Add(ref *ptr2, ((b2 & 0xF0) >> 4) | ((b & 3) << 4));
							*(ptr5++) = System.Runtime.CompilerServices.Unsafe.Add(ref *ptr2, ((b3 & 0xC0) >> 6) | ((b2 & 0xF) << 2));
							*(ptr5++) = System.Runtime.CompilerServices.Unsafe.Add(ref *ptr2, b3 & 0x3F);
						}
						bool flag = num2 == 2;
						bool flag2 = num2 > 0;
						b = *(ptr3++);
						b2 = (byte)((!flag) ? (*(ptr3++)) : 0);
						b3 = (byte)((!flag2) ? (*(ptr3++)) : 0);
						*(ptr5++) = System.Runtime.CompilerServices.Unsafe.Add(ref *ptr2, (b & 0xFC) >> 2);
						*(ptr5++) = System.Runtime.CompilerServices.Unsafe.Add(ref *ptr2, ((b2 & 0xF0) >> 4) | ((b & 3) << 4));
						*(ptr5++) = ((!flag) ? System.Runtime.CompilerServices.Unsafe.Add(ref *ptr2, ((b3 & 0xC0) >> 6) | ((b2 & 0xF) << 2)) : '=');
						*(ptr5++) = ((!flag2) ? System.Runtime.CompilerServices.Unsafe.Add(ref *ptr2, b3 & 0x3F) : '=');
						if (!PaddingEnabled)
						{
							if (flag)
							{
								num4--;
							}
							if (flag2)
							{
								num4--;
							}
						}
					}
					return new string(array, 0, num4);
				}
			}
		}

		public unsafe byte[] FromBase(string data)
		{
			//IL_003c->IL0043: Incompatible stack types: I vs Ref
			//IL_00b9->IL00c1: Incompatible stack types: I vs Ref
			int num = ((data != null) ? data.Length : 0);
			if (num == 0)
			{
				return new byte[0];
			}
			char[] array;
			fixed (char* ptr = &((array = data.ToCharArray()) != null && array.Length != 0 ? ref array[0] : ref *(char*)null))
			{
				char* ptr2 = ptr;
				int num2 = (num - 1) / 4 + 1;
				int num3 = num2 * 3;
				int num4 = num2 * 4 - num;
				if (num > 2 && ptr2[num - 2] == '=')
				{
					num4 = 2;
				}
				else if (num > 1 && ptr2[num - 1] == '=')
				{
					num4 = 1;
				}
				byte[] array2 = new byte[num3 - num4];
				fixed (byte* ptr3 = &(array2 != null && array2.Length != 0 ? ref array2[0] : ref *(byte*)null))
				{
					byte* ptr4 = ptr3;
					byte b;
					byte b2;
					for (int i = 1; i < num2; i++)
					{
						b = Map[(uint)(*(ptr2++))];
						b2 = Map[(uint)(*(ptr2++))];
						*(ptr4++) = (byte)((b << 2) | ((b2 & 0x30) >> 4));
						b = Map[(uint)(*(ptr2++))];
						*(ptr4++) = (byte)(((b & 0x3C) >> 2) | ((b2 & 0xF) << 4));
						b2 = Map[(uint)(*(ptr2++))];
						*(ptr4++) = (byte)(((b & 3) << 6) | b2);
					}
					b = Map[(uint)(*(ptr2++))];
					b2 = Map[(uint)(*(ptr2++))];
					*(ptr4++) = (byte)((b << 2) | ((b2 & 0x30) >> 4));
					b = Map[(uint)(*(ptr2++))];
					if (num4 != 2)
					{
						*(ptr4++) = (byte)(((b & 0x3C) >> 2) | ((b2 & 0xF) << 4));
					}
					b2 = Map[(uint)(*(ptr2++))];
					if (num4 == 0)
					{
						*(ptr4++) = (byte)(((b & 3) << 6) | b2);
					}
				}
				return array2;
			}
		}

		private static byte[] Create(char[] characterSet)
		{
			byte[] array = new byte[123];
			for (byte b = 0; b < characterSet.Length; b++)
			{
				array[(byte)characterSet[b]] = b;
			}
			return array;
		}
	}
}
