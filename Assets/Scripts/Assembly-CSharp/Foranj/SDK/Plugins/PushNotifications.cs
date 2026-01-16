using System;
using System.Collections.Generic;
using Foranj.SDK.Config;
using Foranj.SDK.Entities;
using Foranj.SDK.Tools;
using UnityEngine;

namespace Foranj.SDK.Plugins
{
	public class PushNotifications : MonoBehaviour
	{
		public class Message
		{
			public string Key;

			public long TimeLeft;

			public string MessageTag;

			public string[] MessageTagArguments;

			public Message(string _key, long _secondsTillEvent, string _tag, params string[] _tagArguments)
			{
				Key = _key;
				TimeLeft = _secondsTillEvent;
				MessageTag = _tag;
				MessageTagArguments = _tagArguments;
			}
		}

		public interface ISender
		{
			Message PushMessage();
		}

		public class TimeState
		{
			public long TimeTillEvent;

			public string Message;

			public TimeState(string _message, long _timeTillEvent)
			{
				Message = _message;
				TimeTillEvent = _timeTillEvent;
			}
		}

		public static int nextSec;

		private int minNextTime = 14400;

		private readonly Dictionary<string, TimeState> states = new Dictionary<string, TimeState>();

		private uint keylessCounter;

		private void GenPushes()
		{
			clearLocalNotifications();
			ChargeNotification.SendParams(3600L, Language.Get("power_up_title"), Language.Get("power_up_text"), Language.Get("power_up_sticker"), 1, 1, 1, string.Empty, "notify_icon_small", 0);
			states.Clear();
			long time = Clocks.time;
			List<EntityBase> entities = Player.Current.Entities.GetEntities();
			foreach (EntityBase item in entities)
			{
				ISender sender = item as ISender;
				if (sender != null)
				{
					Message message = sender.PushMessage();
					if (message != null)
					{
						NotificationPush(message.Key, message.TimeLeft, message.MessageTag, message.MessageTagArguments);
					}
					continue;
				}
				ComponentJobQueueData data = item.GetData<ComponentJobQueueData>();
				if (data != null && data.GotJob())
				{
					EntityJob currentJob = data.GetCurrentJob();
					if (item.EntityData.Category != EntityCategory.None)
					{
						string text = item.EntityData.Category.ToString();
						NotificationPush(text, currentJob.endingTime - time, "NOTIF_" + text);
					}
				}
			}
			for (int i = 1; i < 14; i++)
			{
				NotificationPush(i * 24 * 60 * 60, "NOTIF_DAY" + i);
			}
			DateTime now = DateTime.Now;
			List<TimeState> list = states.Values.ToList();
			list.Sort(CompByTime);
			states.Clear();
			keylessCounter = 0u;
			int num = 1;
			long num2 = 0L;
			TimeState timeState = null;
			foreach (TimeState item2 in list)
			{
				if (num2 == 0 && timeState != null && item2.TimeTillEvent - num2 > minNextTime && SetNotif(timeState, num))
				{
					num2 = item2.TimeTillEvent;
					num++;
				}
				if (item2.TimeTillEvent - num2 > minNextTime)
				{
					if (SetNotif(item2, num))
					{
						num2 = item2.TimeTillEvent;
						num++;
					}
				}
				else
				{
					timeState = item2;
				}
			}
		}

		private bool NotificationPush(string _key, long _timeTillEvent, string _messageTag, params string[] _tagValues)
		{
			TimeState value;
			if (states.TryGetValue(_key, out value))
			{
				if (_timeTillEvent > value.TimeTillEvent)
				{
					value.TimeTillEvent = _timeTillEvent;
					value.Message = Language.Get(_messageTag, _tagValues);
					return true;
				}
				return false;
			}
			states.Add(_key, new TimeState(Language.Get(_messageTag, _tagValues), _timeTillEvent));
			return true;
		}

		private void NotificationPush(long _timeTillEvent, string _messageTag, params string[] _tagValues)
		{
			states.Add(keylessCounter++.ToString(), new TimeState(Language.Get(_messageTag, _tagValues), _timeTillEvent));
		}

		private bool SetNotif(TimeState _notif, int _pId)
		{
			scheduleLocalNotification(_notif.Message, _notif.TimeTillEvent, _pId);
			return true;
		}

		public static int CompByTime(TimeState x, TimeState y)
		{
			return Math.Sign(x.TimeTillEvent - y.TimeTillEvent);
		}

		private void OnApplicationPause(bool p)
		{
			if (!p)
			{
				clearLocalNotifications();
			}
			else
			{
				GenPushes();
			}
		}

		private void Start()
		{
			OnApplicationPause(false);
		}

		public void clearLocalNotifications()
		{
			for (int i = 0; i < 10; i++)
			{
				LocalNotification.CancelNotification(i);
			}
		}

		public void scheduleLocalNotification(string message, long seconds, int ID)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				LocalNotification.SendNotification(ID, seconds, CurrentBundle.name, message, Color.gray);
			}
		}
	}
}
