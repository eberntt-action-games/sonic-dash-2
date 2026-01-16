using System;
using Firebase.Analytics;
using Foranj.SDK.BannerRouter;
using Foranj.SDK.Entities;
using Foranj.SDK.IAP;
using Foranj.SDK.Items;
using Foranj.SDK.SocialPlatforms;
using Foranj.SDK.Tools;
using Foranj.SDK.Tutorial;
using UnityEngine;

namespace Foranj.SDK.Plugins
{
	public class Statistics : MonoBehaviour
	{
		public int tutorialMaxLevel = 5;

		private static string exLoadEvent = string.Empty;

		public static bool FirstSession;

		private static Statistics instance;

		private static int lastQuater;

		private static long pauseTime;

		private static bool isLegal = true;

		private bool isTutorial
		{
			get
			{
				return Player.Current == null || Player.Current.level <= tutorialMaxLevel;
			}
		}

		public static void UserStuck(string pItem)
		{
			string text = string.Format("user_stuck_{0}", pItem);
			try
			{
				FirebaseAnalytics.LogEvent(text, new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()));
			}
			catch (Exception ex)
			{
				Debug.LogError("Send event error " + ex.Message);
			}
		}

		public static void VoteRequest()
		{
			if (!IsLogEvent())
			{
				return;
			}
			string text = StatisticTag.VOTE_REQUEST.ToString();
			try
			{
				FirebaseAnalytics.LogEvent(text, new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()));
			}
			catch (Exception ex)
			{
				Debug.LogError("Send event error " + ex.Message);
			}
		}

		public static void VoteFollow()
		{
			if (!IsLogEvent())
			{
				return;
			}
			string text = StatisticTag.VOTE_FOLLOW.ToString();
			try
			{
				FirebaseAnalytics.LogEvent(text, new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()));
			}
			catch (Exception ex)
			{
				Debug.LogError("Send event error " + ex.Message);
			}
		}

		private void LevelUp(int pLevel)
		{
			if (!IsLogEvent())
			{
				return;
			}
			string text = string.Format("level_got_{0}", pLevel);
			Foranj.SDK.BannerRouter.BannerRouter.SetEvent(RouterEvent.LEVEL, Player.Current.level.ToString());
			try
			{
				FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelUp, new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()));
				FirebaseAnalytics.LogEvent(text, new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()));
				if (FirstSession)
				{
					FirebaseAnalytics.LogEvent(text + "_s1", new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()));
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Send event error " + ex.Message);
			}
		}

		public static void CityRenamed()
		{
			if (!IsLogEvent())
			{
				return;
			}
			string text = StatisticTag.TOWN_NAMED.ToString();
			try
			{
				FirebaseAnalytics.LogEvent(text, new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()));
			}
			catch (Exception ex)
			{
				Debug.LogError("Send event error " + ex.Message);
			}
		}

		public static void TrackPurchase(VirtualGood pGood)
		{
			if (!IsLogEvent())
			{
				return;
			}
			string text = string.Format("purchase_{0}", pGood._tag);
			try
			{
				FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventEcommercePurchase, new Parameter(FirebaseAnalytics.ParameterCurrency, "USD"), new Parameter(FirebaseAnalytics.ParameterLocation, UIBank.statisticTag.ToString()), new Parameter(FirebaseAnalytics.ParameterValue, pGood._price), new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()));
				FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventEcommercePurchase + "_" + Player.Current.level + "_s2", new Parameter(FirebaseAnalytics.ParameterCurrency, "USD"), new Parameter(FirebaseAnalytics.ParameterLocation, UIBank.statisticTag.ToString()), new Parameter(FirebaseAnalytics.ParameterValue, pGood._price), new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()));
				if (FirstSession)
				{
					FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventEcommercePurchase + "_" + Player.Current.level + "_s1", new Parameter(FirebaseAnalytics.ParameterCurrency, "USD"), new Parameter(FirebaseAnalytics.ParameterLocation, UIBank.statisticTag.ToString()), new Parameter(FirebaseAnalytics.ParameterValue, pGood._price), new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()));
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Send event error " + ex.Message);
			}
		}

		public static void SetAge(int pVal)
		{
		}

		public static void SetGender(string pVal)
		{
		}

		public static void SetBDate(string pVal)
		{
			string text = string.Empty;
			foreach (char c in pVal)
			{
				if (c >= '0' && c <= '9')
				{
					text += c;
					continue;
				}
				if (text.Length == 4)
				{
					int result = 0;
					if (int.TryParse(text, out result))
					{
						SetAge(DateTime.Now.Year - result);
						break;
					}
				}
				text = string.Empty;
			}
		}

		public static void SetUserFriendCount(int pCount)
		{
			try
			{
				FirebaseAnalytics.SetUserProperty("friends", pCount.ToString());
			}
			catch (Exception ex)
			{
				Debug.LogError("Send event error " + ex.Message);
			}
		}

		private void CurrencyChange(string pCurrency, int pCount, StatisticTag pTag, GameObject pObject)
		{
			if (!IsLogEvent())
			{
				return;
			}
			string text = pTag.ToString();
			if (pObject != null)
			{
				text = text + "_" + pObject.name;
			}
			text = FireBaseName(text);
			try
			{
				if (pCount > 0)
				{
					FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventEarnVirtualCurrency, new Parameter(FirebaseAnalytics.ParameterVirtualCurrencyName, pCurrency), new Parameter(FirebaseAnalytics.ParameterValue, pCount), new Parameter(FirebaseAnalytics.ParameterItemName, text), new Parameter(FirebaseAnalytics.ParameterItemId, text));
				}
				else if (pCount < 0)
				{
					FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventSpendVirtualCurrency, new Parameter(FirebaseAnalytics.ParameterVirtualCurrencyName, pCurrency), new Parameter(FirebaseAnalytics.ParameterValue, -pCount), new Parameter(FirebaseAnalytics.ParameterItemName, text), new Parameter(FirebaseAnalytics.ParameterItemId, text));
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Send event error " + ex.Message);
			}
		}

		public static void PreloaderPhase(int pNumber, int pSubNum = 0)
		{
			if (!FirstSession)
			{
				return;
			}
			string text = "loading_" + pNumber + "_s1";
			if (pSubNum > 0)
			{
				text = text + "_" + pSubNum;
			}
			if (text.Equals(exLoadEvent))
			{
				return;
			}
			exLoadEvent = text;
			try
			{
				FirebaseAnalytics.LogEvent(text);
			}
			catch (Exception ex)
			{
				Debug.LogError("Send event error " + ex.Message);
			}
		}

		private static bool IsLogEvent()
		{
			if (!isLegal)
			{
				return false;
			}
			return Player.Current != null && Player.Current.IsCurrent() && Player.Current.Loaded;
		}

		private void OnApplicationPause(bool _isPaused)
		{
			if (FirstSession)
			{
				if (_isPaused)
				{
					pauseTime = Clocks.UnixTime;
				}
				else if (pauseTime > 0 && Player.Current != null && Player.Current.Loaded && Clocks.UnixTime - pauseTime > 180)
				{
					FirstSession = false;
				}
			}
		}

		private static string FireBaseName(string pName)
		{
			string text = string.Empty;
			pName = pName.Trim().ToUpper();
			int num = pName.IndexOf('(');
			if (num > 0)
			{
				pName = pName.Substring(0, num);
			}
			string text2 = pName;
			foreach (char c in text2)
			{
				text = (((c < 'A' || c > 'Z') && (c < '0' || c > '9')) ? (text + "_") : (text + c));
			}
			while (text.IndexOf("__") > 0)
			{
				text = text.Replace("__", "_");
			}
			if (text.Length > 28)
			{
				return text.Substring(0, 28);
			}
			return text;
		}

		private void Awake()
		{
			if (instance == null)
			{
				isLegal = NativeTools.isLegal;
				instance = this;
				FirstSession = !Player.HaveSaves;
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
				if (!isLegal)
				{
					return;
				}
				Player.OnAfterLoaded += delegate(Player pPlayer, bool pIsFirstLoad)
				{
					if (pIsFirstLoad && pPlayer.IsCurrent() && IsLogEvent())
					{
						string text = string.Format("load_complete");
						try
						{
							FirebaseAnalytics.LogEvent(text, new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()));
						}
						catch (Exception ex)
						{
							Debug.LogError("Send event error " + ex.Message);
						}
						if (string.IsNullOrEmpty(SocialManager.id))
						{
							SetUserFriendCount(0);
						}
					}
				};
				Player.OnLevelUp += delegate(Player pPlayer)
				{
					LevelUp(pPlayer.level);
				};
				PlayerItems.OnGlobalStorageUp += delegate(GameObject arg1, int arg2)
				{
					string text = FireBaseName(string.Format("STORAGE_UP_{1}_{0}", (!(arg1 == null)) ? arg1.name : "STORAGE", arg2));
					if (arg2 > 20)
					{
						return;
					}
					try
					{
						FirebaseAnalytics.LogEvent(text, new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()));
					}
					catch (Exception ex)
					{
						Debug.LogError("Send event error " + ex.Message);
					}
				};
				TutorialBase.OnGlobalContinueEvent += delegate(TutorialBase arg1, int arg2)
				{
					if (!IsLogEvent() || !isTutorial)
					{
						return;
					}
					string empty = string.Empty;
					empty = ((!(arg1.Stage == null) && !string.IsNullOrEmpty(arg1.Stage.name)) ? FireBaseName("t_" + arg1.name + " " + arg2 + "_" + arg1.Stage.name) : FireBaseName("t_" + arg1.name));
					try
					{
						FirebaseAnalytics.LogEvent(empty);
						if (FirstSession)
						{
							FirebaseAnalytics.LogEvent(empty + "_s1");
						}
					}
					catch (Exception ex)
					{
						Debug.LogError("Send event error " + ex.Message);
					}
				};
				QuestActions.OnGlobalQuestActionEnd += delegate(string pName, int pStageNum)
				{
					if (!IsLogEvent())
					{
						return;
					}
					string text = string.Format("end_{0}_{1}", pName, (pStageNum < 0) ? string.Empty : pStageNum.ToString());
					try
					{
						FirebaseAnalytics.LogEvent(text);
					}
					catch (Exception ex)
					{
						Debug.LogError("Send event error " + ex.Message);
					}
				};
				PlayerItems.OnGlobalItemsUpdate += delegate(int pId, int pCount, GameObject pObject, StatisticTag pStatisticTag)
				{
					if (Player.Current != null && Player.Current.Loaded)
					{
						if (pId == ItemDatabase.instance.bankCurrencyId)
						{
							CurrencyChange(ItemDatabase.instance.bankCurrency.name, pCount, pStatisticTag, pObject);
						}
						else if (pId == ItemDatabase.instance.basicCurrencyId)
						{
							CurrencyChange(ItemDatabase.instance.basicCurrency.name, pCount, pStatisticTag, pObject);
						}
						else if (FirstSession && pId == Player.Current.Items.Experience.id)
						{
							int num = Player.Current.LevelQuater();
							if (num > 3 || num < 1)
							{
								lastQuater = num;
							}
							else if (num != lastQuater)
							{
								lastQuater = num;
								string text = string.Format("quater_{0}_{1}_s1", Player.Current.level, num);
								try
								{
									FirebaseAnalytics.LogEvent(text, new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()));
								}
								catch (Exception ex)
								{
									Debug.LogError("Send event error " + ex.Message);
								}
							}
						}
					}
				};
				EntityBuilder.OnGlobalBuilt += delegate(EntityBase pEntity, bool pBool)
				{
					if (!IsLogEvent())
					{
						return;
					}
					int entityNo = Player.Current.Entities.GetEntityNo(pEntity);
					string text = string.Format("{0}_{1}", StatisticTag.COMPLETE.ToString(), pEntity.EntityData.name);
					try
					{
						FirebaseAnalytics.LogEvent(text, new Parameter(FirebaseAnalytics.ParameterLevel, Player.Current.level.ToString()), new Parameter(Player.Current.Items.Coins.name, Player.Current.Items.Coins.Count.ToString()), new Parameter(Player.Current.Items.Gems.name, Player.Current.Items.Gems.Count.ToString()), new Parameter("Number", entityNo));
					}
					catch (Exception ex)
					{
						Debug.LogError("Send event error " + ex.Message);
					}
				};
				PlayerItems.OnGlobalPurchased = (Action<VirtualGood>)Delegate.Combine(PlayerItems.OnGlobalPurchased, (Action<VirtualGood>)delegate(VirtualGood pGood)
				{
					TrackPurchase(pGood);
				});
			}
			else
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}
}
