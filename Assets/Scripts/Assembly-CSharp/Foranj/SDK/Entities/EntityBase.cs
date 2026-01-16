using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	public abstract class EntityBase : ScriptableObject, ISerializable<JsonObject>
	{
		private ushort _ID;

		protected EntityType entityType;

		private EntityData _mEntityData;

		private EntityState m_currentEntityState;

		private List<ScriptableObject> components;

		private List<iComponentData> componentData;

		private Vector3 viewObjectPosition;

		[NonSerialized]
		public EntitiesController Controller;

		private EntityBase parent;

		public new string name
		{
			get
			{
				return EntityData.name;
			}
			set
			{
				base.name = value;
			}
		}

		public ushort ID
		{
			get
			{
				return _ID;
			}
			set
			{
				_ID = value;
			}
		}

		public bool IsDefault
		{
			get
			{
				return EntityID.GetDefault(ID);
			}
		}

		public ushort IDLocal
		{
			get
			{
				return EntityID.GetID(ID);
			}
		}

		public bool IsTemporary { get; protected set; }

		[CanBeNull]
		public EntityView ViewObject { get; protected set; }

		[CanBeNull]
		public GameObject ViewGameObject
		{
			get
			{
				return (!(ViewObject != null)) ? null : ViewObject.gameObject;
			}
		}

		public Vector3 ViewObjectPosition
		{
			get
			{
				if (ViewObject != null)
				{
					return ViewObject.Transform.localPosition;
				}
				return viewObjectPosition;
			}
			set
			{
				viewObjectPosition = value;
				if (ViewObject != null)
				{
					ViewObject.Transform.localPosition = value;
				}
			}
		}

		public Vector3 ViewObjectWorldPosition
		{
			get
			{
				if (ViewObject != null)
				{
					return ViewObject.Transform.position;
				}
				return viewObjectPosition;
			}
			set
			{
				if (ViewObject != null)
				{
					ViewObject.Transform.position = value;
					viewObjectPosition = ViewObject.Transform.localPosition;
				}
			}
		}

		public Transform ViewObjectTransform
		{
			get
			{
				return (!(ViewObject != null)) ? null : ViewObject.Transform;
			}
		}

		public Transform BubbleNode
		{
			get
			{
				return (!(ViewObject != null)) ? null : ViewObject.BubbleNode;
			}
		}

		public Player Player
		{
			get
			{
				return Controller.Player;
			}
		}

		public EntityBase Parent
		{
			get
			{
				return parent;
			}
			set
			{
				parent = value;
				ViewObjectUpdateParent();
			}
		}

		public JsonObject JSONData { get; set; }

		public EntitiesController.EntityDefault Defaults { get; set; }

		public virtual EntityData EntityData
		{
			get
			{
				return _mEntityData;
			}
		}

		public EntityData EntityDataActual
		{
			get
			{
				return _mEntityData;
			}
		}

		public EntityState CurrentEntityState
		{
			get
			{
				return m_currentEntityState;
			}
			set
			{
				StateChange(value);
			}
		}

		protected bool IsInitializing { get; private set; }

		public static event Action<EntityBase> OnEntityCreate;

		public static event Action<EntityBase, bool> OnEntityDestroy;

		public static event Action<EntityView, bool> OnEntityVisibility;

		public event Func<EntityBase, bool> OnThisVisibilityConfirm;

		public event Action<bool> OnThisEntityDestroy;

		public event Action<EntityView, bool> OnThisEntityVisibility;

		public event Action<EntityBase, EntityState> OnStateChangedEvent;

		public override string ToString()
		{
			return EntityData.name + " - " + ID;
		}

		public void StateChange(EntityState _newState)
		{
			_newState = OnStateChanged(_newState);
			foreach (iComponentData componentDatum in componentData)
			{
				componentDatum.OnStateChanged((byte)_newState);
			}
			m_currentEntityState = _newState;
			OnAfterStateChanged(_newState);
			this.OnStateChangedEvent.Execute(this, m_currentEntityState);
		}

		public void StateChange(iComponentData _sender, EntityState _newState)
		{
			CurrentEntityState = _newState;
		}

		public void StateReset(iComponentData _sender)
		{
			StateChange(_sender, EntityState.NONE);
		}

		protected virtual EntityState OnStateChanged(EntityState _newState)
		{
			return _newState;
		}

		protected virtual void OnAfterStateChanged(EntityState _newState)
		{
		}

		protected virtual void OnLevelChanged(EntityLevelData _levelData)
		{
		}

		protected virtual void Init()
		{
		}

		public virtual void Start()
		{
		}

		public virtual void OnBuilt()
		{
		}

		public static EntityBase Create(EntityData _data, Vector3 _position, ushort? _id = null, EntitiesController _controller = null)
		{
			if (_data == null)
			{
				return null;
			}
			EntityBase entityBase = (EntityBase)ScriptableObject.CreateInstance(_data.GetBehaviour());
			entityBase._mEntityData = _data;
			entityBase.ID = (ushort)(_id.HasValue ? _id.Value : 0);
			if (_controller == null)
			{
				_controller = Player.Active.Entities;
			}
			_position = _controller.Transform.worldToLocalMatrix.MultiplyVector(_position);
			entityBase.ViewObjectPosition = _position;
			List<ScriptableObject> list = (entityBase.components = _data.ComponentList());
			entityBase.componentData = new List<iComponentData>(list.Count);
			foreach (iComponent item in list)
			{
				entityBase.componentData.Add(item.MakeData(entityBase));
			}
			entityBase.Controller = _controller;
			_controller.AddEntity(entityBase);
			string serializedJSON = EntitiesController.GetSerializedJSON(entityBase.ID);
			if (!string.IsNullOrEmpty(serializedJSON))
			{
				entityBase.EditorDeserialize(serializedJSON);
			}
			entityBase.Init();
			_controller.RegisterStart(entityBase);
			if (EntityBase.OnEntityCreate != null)
			{
				EntityBase.OnEntityCreate(entityBase);
			}
			return entityBase;
		}

		public static EntityBase Create(JsonObject _data, [NotNull] EntitiesController _controller)
		{
			ushort num = _data.Get("eId", (ushort)0);
			EntityBase entityBase = _controller.GetEntityByID(num);
			Vector3 vector = ((!(entityBase == null)) ? entityBase.ViewObjectPosition : Vector3.zero);
			Vector3 position = new Vector3(_data.Get("x", vector.x), vector.y, _data.Get("z", vector.z));
			if (entityBase == null)
			{
				int id = _data.Get("sId", -1);
				EntityData entityData = EntityDatabase.instance[id];
				if (entityData == null)
				{
					return null;
				}
				entityBase = Create(entityData, position, num, _controller);
			}
			else
			{
				entityBase.ViewObjectPosition = position;
			}
			entityBase.JSONData = _data;
			entityBase.Deserialize(_data);
			return entityBase;
		}

		public virtual void Destroy(bool _isClearing = false, bool _removeViewObject = true)
		{
			if (this == null)
			{
				Debug.LogError("Trying to destroy already destroyed object");
				return;
			}
			Controller.RemoveEntity(this, _isClearing);
			this.OnThisEntityDestroy.Execute(_isClearing);
			EntityBase.OnEntityDestroy.Execute(this, _isClearing);
			if (_removeViewObject)
			{
				ViewObjectDestroy();
			}
			else if (ViewObject != null)
			{
				foreach (iComponentData componentDatum in componentData)
				{
					componentDatum.OnViewDisable();
				}
				ViewObject.Entity = null;
			}
			foreach (iComponentData componentDatum2 in componentData)
			{
				componentDatum2.Destroy();
			}
			UnityEngine.Object.DestroyObject(this);
		}

		public virtual void BeforeSerialize()
		{
		}

		public virtual JsonObject Serialize()
		{
			Vector3 vector = ViewObjectPosition;
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add("eId", ID);
			JsonObject jsonObject2 = jsonObject;
			if (!IsDefault)
			{
				jsonObject2["sId"] = EntityData.id;
			}
			if (Defaults == null || vector != Defaults.Position)
			{
				jsonObject2["x"] = vector.x;
				jsonObject2["z"] = vector.z;
			}
			if (CurrentEntityState != EntityState.NONE)
			{
				jsonObject2["st"] = (byte)CurrentEntityState;
			}
			JsonObject jsonObject3 = null;
			foreach (iComponentData componentDatum in componentData)
			{
				JsonObject jsonObject4 = componentDatum.Serialize();
				if (jsonObject4 != null)
				{
					if (jsonObject3 == null)
					{
						jsonObject3 = new JsonObject();
					}
					jsonObject3[componentDatum.NameShort()] = jsonObject4;
				}
			}
			if (jsonObject3 != null)
			{
				jsonObject2["cm"] = jsonObject3;
			}
			JSONData = jsonObject2;
			return jsonObject2;
		}

		public virtual void Deserialize(JsonObject _data)
		{
			JsonObject jsonObject = _data.Get<JsonObject>("cm");
			if (jsonObject != null)
			{
				foreach (KeyValuePair<string, object> pair in jsonObject)
				{
					iComponentData iComponentData2 = componentData.Find((iComponentData t) => t.NameShort() == pair.Key);
					if (iComponentData2 != null)
					{
						iComponentData2.Deserialize((JsonObject)pair.Value);
					}
				}
			}
			CurrentEntityState = (EntityState)_data.Get("st", (byte)0);
		}

		public virtual void AfterDeserialize(JsonObject _data)
		{
		}

		public EntityView ViewObjectCreate(Vector3 _position)
		{
			ViewObjectPosition = _position;
			return ViewObjectCreate();
		}

		public EntityView ViewObjectCreate()
		{
			return ViewObjectCreate(EntityData);
		}

		public EntityView ViewObjectCreate(EntityData _entity)
		{
			if (ViewObject != null)
			{
				return ViewObject;
			}
			return ViewObjectCreate(_entity, ViewObjectCreateBase(_entity));
		}

		private EntityView ViewObjectCreateBase(EntityData _entity)
		{
			if (ViewObject != null)
			{
				return ViewObject;
			}
			if (this.OnThisVisibilityConfirm != null)
			{
				Delegate[] invocationList = this.OnThisVisibilityConfirm.GetInvocationList();
				foreach (Delegate obj in invocationList)
				{
					if (!(bool)obj.DynamicInvoke(this))
					{
						return null;
					}
				}
			}
			if (_entity == null)
			{
				Debug.LogError("EntityData is null! Cannot create object");
				return null;
			}
			IsInitializing = true;
			GameObject gameObject = ViewObjectInstantiate(_entity);
			if (gameObject == null)
			{
				return null;
			}
			gameObject.name = _entity.name;
			EntityView entityView = gameObject.GetComponent<EntityView>() ?? gameObject.AddComponent<EntityView>();
			entityView.transform.localPosition = ViewObjectPosition;
			entityView.Entity = this;
			ViewObject = entityView;
			gameObject.SetActive(true);
			ViewObjectUpdateParent();
			IsInitializing = false;
			return entityView;
		}

		private EntityView ViewObjectCreate(EntityData _entity, EntityView _view)
		{
			if (_view == null)
			{
				IsInitializing = false;
				return null;
			}
			IsInitializing = true;
			foreach (iComponentData componentDatum in componentData)
			{
				componentDatum.OnViewEnable(ViewObject);
			}
			IEntityView[] viewInterfaces = _view.ViewInterfaces;
			foreach (IEntityView entityView in viewInterfaces)
			{
				entityView.Init(this, _entity);
			}
			OnViewEnable();
			CurrentEntityState = CurrentEntityState;
			if (ViewObject == null)
			{
				Debug.LogError("View Object " + name + " got deleted during initialization event.");
				return null;
			}
			this.OnThisEntityVisibility.Execute(ViewObject, true);
			EntityBase.OnEntityVisibility.Execute(ViewObject, true);
			IsInitializing = false;
			return ViewObject;
		}

		private void ViewObjectUpdateParent()
		{
			if (ViewObject == null)
			{
				return;
			}
			Transform transform;
			if (parent != null)
			{
				if (!(parent.ViewObject != null))
				{
					EntityView entityView = parent.ViewObjectCreateBase(parent.EntityData);
					ViewObject.Transform.SetParent(entityView.ChildNode, false);
					parent.ViewObjectCreate(parent.EntityData, entityView);
					return;
				}
				transform = parent.ViewObject.ChildNode;
			}
			else
			{
				transform = Controller.Transform;
			}
			ViewObject.Transform.SetParent(transform, false);
		}

		protected virtual GameObject ViewObjectInstantiate(EntityData _entity)
		{
			_entity.prefab.SetActive(false);
			GameObject result = UnityEngine.Object.Instantiate(_entity.prefab);
			_entity.prefab.SetActive(true);
			return result;
		}

		protected virtual void OnViewEnable()
		{
		}

		public void ViewObjectDestroy()
		{
			if (ViewObject == null)
			{
				return;
			}
			ViewObjectPosition = ViewObject.Transform.position;
			this.OnThisEntityVisibility.Execute(ViewObject, false);
			EntityBase.OnEntityVisibility.Execute(ViewObject, false);
			try
			{
				foreach (iComponentData componentDatum in componentData)
				{
					componentDatum.OnViewDisable();
				}
				OnViewDisable();
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Concat(ex, "\n", ex.StackTrace));
			}
			if (ViewObject != null)
			{
				ViewObjectDestructor();
				ViewObject = null;
			}
		}

		protected virtual void ViewObjectDestructor()
		{
			UnityEngine.Object.Destroy(ViewObject.gameObject);
		}

		protected virtual void OnViewDisable()
		{
		}

		public T GetViewComponent<T>() where T : Component
		{
			if (ViewObject == null)
			{
				return (T)null;
			}
			return ViewObject.GetComponent<T>();
		}

		public T GetViewComponentInChildren<T>() where T : Component
		{
			if (ViewObject == null)
			{
				return (T)null;
			}
			return ViewObject.GetComponentInChildren<T>(true);
		}

		public List<iComponentData> GetData()
		{
			return componentData;
		}

		protected TComp GetComponent<TComp>() where TComp : ScriptableObject, iComponent
		{
			return components.Find((ScriptableObject t) => t is TComp) as TComp;
		}

		public TData GetData<TData>() where TData : class, iComponentData
		{
			return componentData.Find((iComponentData t) => t is TData) as TData;
		}

		public iComponentData GetData(Type _type)
		{
			return componentData.Find(_type.IsInstanceOfType);
		}

		public TSettings GetSettings<TSettings>() where TSettings : class, iComponentSettings
		{
			iComponentData iComponentData2 = componentData.Find((iComponentData t) => t.GetSettings is TSettings);
			return (TSettings)((iComponentData2 == null) ? null : iComponentData2.GetSettings);
		}

		public void EditorDeserialize(string _json)
		{
			JsonUtility.FromJsonOverwrite(_json, this);
		}
	}
}
