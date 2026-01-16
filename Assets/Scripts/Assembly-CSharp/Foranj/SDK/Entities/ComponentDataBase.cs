using System;
using System.Collections.Generic;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	[Serializable]
	public class ComponentDataBase<TComponent, TSettings> : iComponentData, ISerializable<JsonObject> where TComponent : iComponent where TSettings : ComponentSettingsBase
	{
		[SerializeField]
		private EntityBase entity;

		[SerializeField]
		private TComponent owner;

		[SerializeField]
		private TSettings settings;

		protected EntityView View;

		private static List<Type> RequiredComponents;

		public EntityBase Entity
		{
			get
			{
				return entity;
			}
		}

		public TComponent Owner
		{
			get
			{
				return owner;
			}
		}

		public iComponent GetOwner
		{
			get
			{
				return owner;
			}
		}

		public TSettings Settings
		{
			get
			{
				return settings;
			}
		}

		public iComponentSettings GetSettings
		{
			get
			{
				return settings;
			}
		}

		public void Init(EntityBase _entity, iComponent _component)
		{
			entity = _entity;
			owner = (TComponent)_component;
			settings = (TSettings)_entity.EntityData.GetSettings(_component);
			Owner.Subscribe(this);
			OnInit();
		}

		public void Destroy()
		{
			OnDestroy();
			Owner.Unsubscribe(this);
		}

		private List<Type> GetRequirements()
		{
			Type type = GetType();
			RequireComponent[] customAttributes = type.GetCustomAttributes<RequireComponent>(true);
			List<Type> list = new List<Type>();
			RequireComponent[] array = customAttributes;
			foreach (RequireComponent requireComponent in array)
			{
				Type[] array2 = new Type[3] { requireComponent.m_Type0, requireComponent.m_Type1, requireComponent.m_Type2 };
				Type[] array3 = array2;
				foreach (Type type2 in array3)
				{
					if (type2 != null)
					{
						list.Add(type2);
					}
				}
			}
			return list;
		}

		private void ApplyComponents()
		{
			if (RequiredComponents == null)
			{
				RequiredComponents = GetRequirements();
			}
			foreach (Type requiredComponent in RequiredComponents)
			{
				Component[] componentsInChildren = Entity.ViewObject.GetComponentsInChildren(requiredComponent, true);
				if (componentsInChildren.Length == 0)
				{
					View.gameObject.AddComponent(requiredComponent);
				}
			}
		}

		public TComp GetComponent<TComp>() where TComp : class
		{
			if (View == null)
			{
				return (TComp)null;
			}
			return View.gameObject.GetComponentInChildren<TComp>(true);
		}

		protected virtual void OnInit()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		public virtual void UpdateFrame()
		{
		}

		public virtual void UpdateSecond(float _delta)
		{
		}

		public virtual void OnViewEnable(EntityView _viewObject)
		{
			View = _viewObject;
			ApplyComponents();
		}

		public virtual void OnViewDisable()
		{
			View = null;
		}

		public virtual void OnEditorGUI()
		{
		}

		public virtual void OnStateChanged(byte _stateIndex)
		{
		}

		public virtual JsonObject Serialize()
		{
			return null;
		}

		public virtual void Deserialize(JsonObject _data)
		{
		}

		public string NameShort()
		{
			return Owner.NameShort();
		}
	}
}
