using System;
using System.Collections.Generic;
using UnityEngine;

namespace Foranj.SDK.Tools
{
	public class Clocks : MonoBehaviour
	{
		private static long _sessionStartAt = 0L;

		private static long _totalTimeEx = 0L;

		private static DateTime epochStartTime = new DateTime(1970, 1, 1);

		public static long time { get; private set; }

		public static long totalTimeInGame
		{
			get
			{
				return timeSienceStartup + _totalTimeEx;
			}
			set
			{
				if (_totalTimeEx == 0)
				{
					_totalTimeEx = value;
				}
			}
		}

		public static long timeSienceStartup
		{
			get
			{
				return time - _sessionStartAt;
			}
		}

		public static long UnixTime
		{
			get
			{
				return (long)DateTime.UtcNow.Subtract(epochStartTime).TotalSeconds;
			}
		}

		public static event Action OnTick;

		private void Awake()
		{
			Update();
			_sessionStartAt = time;
		}

		private void Start()
		{
			Update();
		}

		private void Update()
		{
			time = DateTime.Now.Ticks / 10000000;
			if (Clocks.OnTick != null)
			{
				Clocks.OnTick();
			}
		}

		public static long ToTime(DateTime _time)
		{
			return _time.Ticks / 10000000;
		}

		public static string SecToTime(float sec)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(sec);
			if (timeSpan.Hours > 0 || timeSpan.Days > 0)
			{
				int num = timeSpan.Hours + timeSpan.Days * 24;
				if (timeSpan.Minutes != 0)
				{
					return string.Format(Language.Get("time_hm"), num, timeSpan.Minutes);
				}
				if (num % 10 == 1 && num / 10 != 1)
				{
					return string.Format(Language.Get("time_h1"), num);
				}
				if (num % 10 > 1 && num % 10 < 5 && num / 10 != 1)
				{
					return string.Format(Language.Get("time_h2"), num);
				}
				return string.Format(Language.Get("time_h5"), num);
			}
			if (timeSpan.Minutes == 0)
			{
				return string.Format(Language.Get("time_s"), timeSpan.Seconds);
			}
			if (timeSpan.Seconds == 0)
			{
				return string.Format(Language.Get("time_m"), timeSpan.Minutes);
			}
			return string.Format(Language.Get("time_ms"), timeSpan.Minutes, timeSpan.Seconds);
		}

		public static string SecToTimeWithoutLetters(float sec)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(sec);
			if (timeSpan.Hours > 0 || timeSpan.Days > 0)
			{
				int num = timeSpan.Hours + timeSpan.Days * 24;
				if (timeSpan.Minutes != 0)
				{
					return string.Format("{0}:{1}", num, timeSpan.Minutes);
				}
				if (num % 10 == 1 && num / 10 != 1)
				{
					return string.Format("{0}:00", num);
				}
				if (num % 10 > 1 && num % 10 < 5 && num / 10 != 1)
				{
					return string.Format("{0}:00", num);
				}
				return string.Format("{0}:00", num);
			}
			if (timeSpan.Minutes >= 10)
			{
				if (timeSpan.Seconds >= 10)
				{
					return string.Format("{0}:{1}", timeSpan.Minutes, timeSpan.Seconds);
				}
				return string.Format("{0}:0{1}", timeSpan.Minutes, timeSpan.Seconds);
			}
			if (timeSpan.Seconds >= 10)
			{
				return string.Format("0{0}:{1}", timeSpan.Minutes, timeSpan.Seconds);
			}
			return string.Format("0{0}:0{1}", timeSpan.Minutes, timeSpan.Seconds);
		}

		public static int[] SecToArray(float sec)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(sec);
			int[] array = new int[4];
			if (timeSpan.Hours > 0)
			{
				array[0] = timeSpan.Hours / 10;
				array[1] = timeSpan.Hours % 10;
				array[2] = timeSpan.Minutes / 10;
				array[3] = timeSpan.Minutes % 10;
				return array;
			}
			array[0] = timeSpan.Minutes / 10;
			array[1] = timeSpan.Minutes % 10;
			array[2] = timeSpan.Seconds / 10;
			array[3] = timeSpan.Seconds % 10;
			return array;
		}

		public static string HourToString(int hour)
		{
			hour = Mathf.Clamp(hour, 0, 23);
			if (Language.CurrentLanguage == LanguageCode.RU)
			{
				return hour + ":00";
			}
			if (hour == 12)
			{
				return "12 pm";
			}
			if (hour == 0)
			{
				return "12 am";
			}
			if (hour > 12)
			{
				return hour - 12 + " pm";
			}
			return hour + " am";
		}

		public static int GetClosestHour(IEnumerable<int> hourList)
		{
			List<int> list = new List<int>();
			list.AddRange(hourList);
			if (list.Count == 0)
			{
				return 5;
			}
			list.Sort();
			int hour = DateTime.Now.Hour;
			foreach (int item in list)
			{
				if (item > hour)
				{
					return item;
				}
			}
			return list[0];
		}
	}
}
