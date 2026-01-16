using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Candlelight
{
	public static class StringX
	{
		private delegate bool ParseEnumCallback(string value, out object parsedValue);

		public struct StringBuilderScope : IDisposable
		{
			private StringBuilder m_StringBuilder;

			public StringBuilder StringBuilder
			{
				get
				{
					StringBuilder obj = m_StringBuilder ?? s_StringBuilderPool.Get();
					StringBuilder result = obj;
					m_StringBuilder = obj;
					return result;
				}
			}

			public void Dispose()
			{
				if (m_StringBuilder != null)
				{
					s_StringBuilderPool.Release(m_StringBuilder);
				}
			}
		}

		private static readonly Dictionary<Type, ParseEnumCallback> s_EnumParsers = new Dictionary<Type, ParseEnumCallback>
		{
			{
				typeof(byte),
				delegate(string s, out object parsedValue)
				{
					byte result2;
					bool result = byte.TryParse(s, out result2);
					parsedValue = result2;
					return result;
				}
			},
			{
				typeof(int),
				delegate(string s, out object parsedValue)
				{
					int result2;
					bool result = int.TryParse(s, out result2);
					parsedValue = result2;
					return result;
				}
			},
			{
				typeof(long),
				delegate(string s, out object parsedValue)
				{
					long result2;
					bool result = long.TryParse(s, out result2);
					parsedValue = result2;
					return result;
				}
			},
			{
				typeof(sbyte),
				delegate(string s, out object parsedValue)
				{
					sbyte result2;
					bool result = sbyte.TryParse(s, out result2);
					parsedValue = result2;
					return result;
				}
			},
			{
				typeof(short),
				delegate(string s, out object parsedValue)
				{
					short result2;
					bool result = short.TryParse(s, out result2);
					parsedValue = result2;
					return result;
				}
			},
			{
				typeof(uint),
				delegate(string s, out object parsedValue)
				{
					uint result2;
					bool result = uint.TryParse(s, out result2);
					parsedValue = result2;
					return result;
				}
			},
			{
				typeof(ulong),
				delegate(string s, out object parsedValue)
				{
					ulong result2;
					bool result = ulong.TryParse(s, out result2);
					parsedValue = result2;
					return result;
				}
			},
			{
				typeof(ushort),
				delegate(string s, out object parsedValue)
				{
					ushort result2;
					bool result = ushort.TryParse(s, out result2);
					parsedValue = result2;
					return result;
				}
			}
		};

		private static readonly Regex s_MatchBaseName = new Regex("(?<name>.*?)(?<number>\\d*$)");

		private static readonly int s_MatchBaseNameNameGroup = 1;

		private static readonly int s_MatchBaseNameNumberGroup = 2;

		private static readonly ObjectPool<StringBuilder> s_StringBuilderPool = new ObjectPool<StringBuilder>(null, delegate(StringBuilder sb)
		{
			sb.Remove(0, sb.Length);
		});

		private static readonly TextInfo s_TitleCaseTextInfo = new CultureInfo("en-US").TextInfo;

		public static bool ContainsLowercase(this string str)
		{
			for (int i = 0; i < str.Length; i++)
			{
				if (char.IsLower(str[i]))
				{
					return true;
				}
			}
			return false;
		}

		public static bool ContainsUppercase(this string str)
		{
			for (int i = 0; i < str.Length; i++)
			{
				if (char.IsUpper(str[i]))
				{
					return true;
				}
			}
			return false;
		}

		public static string GetUniqueName(this string baseName, IList<string> existingNames)
		{
			using (HashPool<string>.Scope scope = default(HashPool<string>.Scope))
			{
				if (existingNames != null)
				{
					for (int i = 0; i < existingNames.Count; i++)
					{
						scope.HashSet.Add(existingNames[i]);
					}
				}
				return baseName.GetUniqueName(scope.HashSet);
			}
		}

		public static string GetUniqueName(this string baseName, HashSet<string> existingNames)
		{
			if (existingNames == null || existingNames.Count == 0 || !existingNames.Contains(baseName))
			{
				return baseName;
			}
			int result = 1;
			string text = baseName;
			if (s_MatchBaseName.IsMatch(baseName))
			{
				baseName = s_MatchBaseName.Match(baseName).Groups[s_MatchBaseNameNameGroup].Value;
				result = ((!int.TryParse(s_MatchBaseName.Match(baseName).Groups[s_MatchBaseNameNumberGroup].Value, out result)) ? 1 : (result + 1));
			}
			for (int i = result; i >= 0; i++)
			{
				text = string.Format("{0}{1}", baseName, i);
				if (!existingNames.Contains(text))
				{
					break;
				}
			}
			return text;
		}

		public static string Join(this string separator, IEnumerable<string> strings)
		{
			return string.Join(separator, strings.ToArray());
		}

		public static string Range(this string str, int start, int end = -1, int skip = 1)
		{
			end = ((end < 0) ? (str.Length + end) : Mathf.Min(end, str.Length));
			using (ListPool<char>.Scope scope = default(ListPool<char>.Scope))
			{
				for (int i = start; i < end; i += skip)
				{
					scope.List.Add(str[i]);
				}
				return new string(scope.List.ToArray());
			}
		}

		public static string ToFeetInchesString(this float meters)
		{
			float num = meters * 39.37008f;
			int num2 = (int)(num * (1f / 12f));
			num -= (float)(num2 * 12);
			return string.Format("{0}' {1:0}\"", num2, num);
		}

		public static string ToHexString(this Color color)
		{
			return string.Format("#{0}{1}{2}{3}", ((int)(color.r * 255f)).ToString("X2"), ((int)(color.g * 255f)).ToString("X2"), ((int)(color.b * 255f)).ToString("X2"), ((int)(color.a * 255f)).ToString("X2"));
		}

		public static string ToTimeString(this float time)
		{
			return string.Format("{0}:{1:00.00}", (int)(time % 3600f) / 60, time % 60f);
		}

		public static string ToTitleCase(this string words)
		{
			return s_TitleCaseTextInfo.ToTitleCase(words);
		}

		public static string ToWords(this string camelCase)
		{
			string text = Regex.Replace(camelCase, "(\\B[A-Z])", " $1");
			return string.Format("{0}{1}", text[0].ToString().ToUpper(), text.Substring(1));
		}

		public static bool TryParseNumberStringAsEnum(Type enumType, string numberString, out object enumValue)
		{
			if (string.IsNullOrEmpty(numberString))
			{
				enumValue = Activator.CreateInstance(enumType);
				return false;
			}
			enumValue = null;
			Type underlyingType = Enum.GetUnderlyingType(enumType);
			if (!s_EnumParsers[underlyingType](numberString, out enumValue) || !Enum.IsDefined(enumType, enumValue))
			{
				enumValue = Activator.CreateInstance(enumType);
				return false;
			}
			enumValue = Enum.ToObject(enumType, enumValue);
			return true;
		}

		[Obsolete("Use StringX.StringBuilderScope", true)]
		public static StringBuilder GetStringBuilder()
		{
			return s_StringBuilderPool.Get();
		}

		[Obsolete("Use StringX.StringBuilderScope", true)]
		public static void ReleaseStringBuilder(StringBuilder stringBuilder)
		{
			s_StringBuilderPool.Release(stringBuilder);
		}
	}
}
