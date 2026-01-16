using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using Foranj.SDK.Items;
using Foranj.SDK.Plugins;
using Foranj.SDK.SocialPlatforms;
using UnityEngine;

namespace Foranj.SDK.Quests
{
	public class AchievementManager : PlayerStored
	{
		public static AchievementManager Instance;

		[SerializeField]
		private IconBubble iconPrefab;

		[SerializeField]
		private Sprite[] achievementsIcons = new Sprite[0];

		[SerializeField]
		[Id(typeof(EntityDatabase))]
		private int achievementBuildingId;

		public int appearLevel = 7;

		[SerializeField]
		[Id(typeof(QuestDatabase))]
		private int questRequired = -1;

		[SerializeField]
		private StringLocale questCompleteMessage = "achievementQuestRequired";

		private EntityBase _achievementBuildingEntity;

		private EntityView _achievementBuildingView;

		[SerializeField]
		private AnimationClip notificationClip;

		public new const string NameShort = "ac";

		public new const string NameFull = "Achievements";

		private Transform _shine;

		[SerializeField]
		private List<Achievement> achivements;

		[HideInInspector]
		public bool achievementsLoaded;

		private Action<List<SocialManager.SocialData>> friendAchievementAction;

		private bool QuestComplete
		{
			get
			{
				return questRequired < 0 || Player.Quests.IsPlayingOrComplete(questRequired);
			}
		}

		public bool IsUnlocked
		{
			get
			{
				return Player.level >= appearLevel && QuestComplete;
			}
		}

		public EntityData AchievementBuildingType
		{
			get
			{
				return EntityDatabase.instance[achievementBuildingId];
			}
		}

		public EntityView AchievementBuilding
		{
			get
			{
				if (_achievementBuildingView != null)
				{
					return _achievementBuildingView;
				}
				if (_achievementBuildingEntity == null)
				{
					_achievementBuildingEntity = Player.Entities.GetEntity(EntityDatabase.instance[achievementBuildingId]);
					if (_achievementBuildingEntity == null)
					{
						return null;
					}
				}
				_achievementBuildingView = _achievementBuildingEntity.ViewObjectCreate();
				return _achievementBuildingView;
			}
		}

		public List<Achievement> Achivements
		{
			get
			{
				if (achivements == null)
				{
					achivements = new List<Achievement>();
				}
				return achivements;
			}
			set
			{
				achivements = value;
			}
		}

		public event Action<Achievement> OnGotReward;

		public event Action OnAchievementReady;

		public void ShowUnlockMessage()
		{
			if (!IsUnlocked)
			{
				if (Player.level < appearLevel)
				{
					SoaringText.instance.Init(appearLevel, 1f);
					return;
				}
				SoaringText.instance.Init(Language.Get(questCompleteMessage.Tag, QuestDatabase.Instance[questRequired].Title));
			}
		}

		protected void Awake()
		{
			for (int num = Achivements.Count - 1; num >= 0; num--)
			{
				Achivements[num].OnGotReward += delegate(Achievement _a)
				{
					this.OnGotReward.Execute(_a);
				};
			}
		}

		private IEnumerator Start()
		{
			if (Instance == null)
			{
				Instance = this;
				SetupAchievements();
				yield return null;
				Notification();
				Player.OnLevelUp += Notification;
			}
		}

		public void SetupAchievements()
		{
			for (int i = 0; i < Achivements.Count; i++)
			{
				if (Achivements[i] != null)
				{
					SetupAchievement(Achivements[i]);
				}
			}
			achievementsLoaded = true;
		}

		private void SetupAchievement(Achievement achievementData)
		{
			switch (achievementData.actionType)
			{
			case AchievementType.Collect:
			{
				PlayerItemsHandler playerItemsHandler = null;
				playerItemsHandler = delegate(int id, int count, StatisticTag pStatisticTag)
				{
					if (count > 0 && achievementData.itemIds.Contains(id) && achievementData.SubmitProgress(count))
					{
						Notification();
					}
				};
				Player.Current.Items.ItemsUpdatedEvent -= playerItemsHandler;
				Player.Current.Items.ItemsUpdatedEvent += playerItemsHandler;
				break;
			}
			case AchievementType.Fulfill:
			{
				Action<TaskManagerBasic, QuestInfo> action4 = null;
				action4 = delegate(TaskManagerBasic _mng, QuestInfo questType)
				{
					if (achievementData.questTypeNeeded == questType.type && achievementData.SubmitProgress())
					{
						Notification();
					}
				};
				TaskManagerBasic.OnGlobalQuestComplete -= action4;
				TaskManagerBasic.OnGlobalQuestComplete += action4;
				break;
			}
			case AchievementType.Destroy:
			{
				Func<EntityCollectable, bool, bool> func2 = null;
				func2 = delegate(EntityCollectable c, bool b)
				{
					if (achievementData.entitiesIds.Count > 0 && !achievementData.entitiesIds.Contains(c.EntityData.id))
					{
						return true;
					}
					if (!achievementData.Category.Contains(c.EntityData.Category))
					{
						return true;
					}
					if (achievementData.SubmitProgress())
					{
						Notification();
					}
					return true;
				};
				EntityCollectable.OnCollect -= func2;
				EntityCollectable.OnCollect += func2;
				break;
			}
			case AchievementType.Build:
			{
				Action<EntityBase, bool> action3 = null;
				action3 = delegate(EntityBase c, bool b)
				{
					if ((achievementData.entitiesIds.Count <= 0 || achievementData.entitiesIds.Contains(c.EntityData.id)) && achievementData.Category.Contains(c.EntityData.Category) && achievementData.SubmitProgress())
					{
						Notification();
					}
				};
				EntityBuilder.OnGlobalBuilt -= action3;
				EntityBuilder.OnGlobalBuilt += action3;
				break;
			}
			case AchievementType.CollectFrom:
			{
				Func<EntityProducer, bool> func = null;
				func = delegate(EntityProducer entityProducer)
				{
					if (!achievementData.Category.Contains(entityProducer.EntityData.Category))
					{
						return true;
					}
					if (entityProducer.GetDrop().Length == 0)
					{
						return true;
					}
					EntityDrop entityDrop = entityProducer.GetDrop().ToList().Find((EntityDrop x) => achievementData.itemIds[0] == x.AsItem.id);
					if (entityDrop == null)
					{
						return true;
					}
					if (achievementData.SubmitProgress(entityDrop.Count))
					{
						Notification();
					}
					return true;
				};
				EntityProducer.OnTryCollect -= func;
				EntityProducer.OnTryCollect += func;
				break;
			}
			case AchievementType.BuyEntity:
			{
				Action<EntityBuilder, bool> action2 = null;
				action2 = delegate(EntityBuilder entity, bool b)
				{
					if ((achievementData.entitiesIds.Count <= 0 || achievementData.entitiesIds.Contains(entity.EntityData.id)) && achievementData.Category.Contains(entity.EntityData.Category) && entity.Pack.itemType.id == achievementData.itemIds[0] && achievementData.SubmitProgress(entity.Pack.price))
					{
						Notification();
					}
				};
				EntityBuilder.OnGlobalConfirm -= action2;
				EntityBuilder.OnGlobalConfirm += action2;
				break;
			}
			case AchievementType.BuyArea:
			{
				Action<Area, bool> action = null;
				action = delegate(Area area, bool _unlocked)
				{
					if (_unlocked && achievementData.SubmitProgress())
					{
						Notification();
					}
				};
				Area.OnGlobalUnlocked -= action;
				Area.OnGlobalUnlocked += action;
				break;
			}
			case AchievementType.DayCount:
			{
				Action<Player, bool> value = delegate(Player player, bool isFirst)
				{
					EntityDaily entity = player.Entities.GetEntity<EntityDaily>();
					if (!(entity == null) && entity.BonusPosition > achievementData.progress && achievementData.SubmitProgress())
					{
						Notification();
					}
				};
				Player.OnAfterLoaded -= value;
				Player.OnAfterLoaded += value;
				break;
			}
			case AchievementType.Friend:
				friendAchievementAction = delegate(List<SocialManager.SocialData> socialData)
				{
					if (socialData.Count > achievementData.progress)
					{
						achievementData.progress = socialData.Count;
						if (achievementData.maxProgress > 0 && achievementData.progress >= achievementData.maxProgress)
						{
							Notification();
						}
					}
				};
				SocialManager.OnFriendsLoaded -= friendAchievementAction;
				SocialManager.OnFriendsLoaded += friendAchievementAction;
				break;
			}
		}

		public int GetDoneAchievementLevel()
		{
			int num = -1;
			for (int i = 0; i < Achivements.Count; i++)
			{
				Achievement achievement = Achivements[i];
				if (!achievement.RewardDone && achievement.done)
				{
					num = Mathf.Max(num, achievement.level);
				}
			}
			return num;
		}

		private void CheckUnlock(QuestActionsOrder _questActionsOrder)
		{
			if (Player.Active.IsCurrent())
			{
				CBQuestManager.OnQuestBegin -= CheckUnlock;
				if (_questActionsOrder.OwnerQuest.id == questRequired)
				{
					Notification();
				}
			}
		}

		public void Notification(Player _dummy = null)
		{
			if (!Player.Active.IsCurrent() || !IsUnlocked || AchievementBuilding == null)
			{
				return;
			}
			int doneAchievementLevel = GetDoneAchievementLevel();
			if (doneAchievementLevel > -1)
			{
				Bubbles.Hide(AchievementBuilding.BubbleNode);
				if (achievementsIcons.IsInRange(doneAchievementLevel))
				{
					IconBubble iconBubble = (IconBubble)((!(iconPrefab != null)) ? Bubbles.BCustom(null) : Bubbles.BPrefab(iconPrefab.gameObject));
					iconBubble.Set(achievementsIcons[doneAchievementLevel], delegate
					{
						GUIManager.Instance.OpenWindow<UIAchievementInterface>();
					});
					Bubbles.ShowCustom(AchievementBuilding.BubbleNode, 1f, iconBubble);
				}
				if (_shine == null)
				{
					_shine = UnityEngine.Object.Instantiate(Bubbles.GetShine());
					_shine.SetParent(AchievementBuilding.BubbleNode);
					_shine.localScale = new Vector3(5f, 4f, 1f);
					_shine.localPosition = new Vector3(0f, -0.3f, 0f);
					_shine.rotation = new Quaternion(0f, 0f, 0f, 0f);
				}
				_shine.gameObject.SetActive(true);
				GameObject gameObject = AchievementBuilding.gameObject;
				Animation animation = gameObject.GetComponent<Animation>();
				if (animation == null)
				{
					animation = gameObject.AddComponent<Animation>();
				}
				animation.AddClip(notificationClip, notificationClip.name);
				animation.playAutomatically = false;
				AnimationState animationState = animation[notificationClip.name];
				animationState.enabled = true;
				animation.CrossFade(notificationClip.name);
				this.OnAchievementReady.Execute();
			}
			else
			{
				Bubbles.Hide(AchievementBuilding.Transform);
				if (_shine != null)
				{
					_shine.gameObject.SetActive(false);
				}
				GameObject gameObject2 = AchievementBuilding.gameObject;
				Animation component = gameObject2.GetComponent<Animation>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
		}

		public override string GetNameShort()
		{
			return "ac";
		}

		public override string GetNameFull()
		{
			return "Achievements";
		}

		protected void OnDestroy()
		{
			Player.OnLevelUp -= Notification;
			CBQuestManager.OnQuestBegin -= CheckUnlock;
		}

		public override void BeforeDeserialize()
		{
			base.BeforeDeserialize();
			CBQuestManager.OnQuestBegin -= CheckUnlock;
		}

		public override JsonObject Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			for (int i = 0; i < Achivements.Count; i++)
			{
				jsonObject.Add(i + "_p", Achivements[i].progress);
				jsonObject.Add(i + "_l", Achivements[i].level);
				jsonObject.Add(i + "_r", Achivements[i].RewardDone);
			}
			return jsonObject;
		}

		public override void Deserialize(JsonObject _data)
		{
			if (!Player.Active.IsCurrent())
			{
				return;
			}
			for (int i = 0; i < Achivements.Count; i++)
			{
				Achivements[i].progress = _data.Get(i + "_p", 0);
				Achivements[i].level = _data.Get(i + "_l", 0);
				Achivements[i].RewardDone = _data.Get(i + "_r", false);
			}
			if (achievementsLoaded)
			{
				if (IsUnlocked)
				{
					Notification();
				}
				else if (questRequired >= 0)
				{
					CBQuestManager.OnQuestBegin += CheckUnlock;
				}
			}
		}
	}
}
