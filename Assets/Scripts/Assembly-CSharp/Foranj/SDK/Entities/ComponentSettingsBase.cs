using System;
using System.Collections.Generic;
using System.Reflection;
using JetBrains.Annotations;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	public class ComponentSettingsBase : ScriptableObject, iComponentSettings
	{
		[SerializeField]
		private ScriptableObject owner;

		[SerializeField]
		[CanBeNull]
		private DatabaseEntry data;

		private bool? gotDrawer;

		[SerializeField]
		private bool gotUniqueSettings;

		[SerializeField]
		private string categoryKey;

		private static readonly Dictionary<Type, FieldInfo[]> GlobalFields = new Dictionary<Type, FieldInfo[]>();

		public iComponent Owner
		{
			get
			{
				return (iComponent)owner;
			}
			private set
			{
				owner = (ScriptableObject)value;
			}
		}

		public DatabaseEntry Data
		{
			get
			{
				return data;
			}
		}

		public bool GotDrawer
		{
			get
			{
				bool? flag = gotDrawer;
				if (flag.HasValue)
				{
					return gotDrawer.Value;
				}
				gotDrawer = GetType().GetMethod("OnDatabaseGUI").DeclaringType != typeof(ComponentSettingsBase);
				return gotDrawer.Value;
			}
		}

		public bool GotUniqueSettings
		{
			get
			{
				return gotUniqueSettings && AllowUniqueSettings;
			}
			set
			{
				gotUniqueSettings = value;
			}
		}

		public virtual bool AllowUniqueSettings
		{
			get
			{
				return true;
			}
		}

		public void Init(iComponent _owner, DatabaseEntry _data, [NotNull] string _categoryKey)
		{
			Owner = _owner;
			data = _data;
			OnInit();
			categoryKey = _categoryKey;
			this.SetDirtySafe();
		}

		public string GetCategory()
		{
			if (string.IsNullOrEmpty(categoryKey))
			{
				string[] array = base.name.Split('_');
				if (array[0] == "def")
				{
					categoryKey = ((array.Length != 3) ? "_global" : array[1]);
				}
				else
				{
					int id = int.Parse(array[0]);
					EntityData entityData = EntityDatabase.instance[id];
					categoryKey = entityData.Category.ToString();
				}
			}
			return categoryKey;
		}

		public void OnGUIChanged()
		{
		}

		protected virtual void OnInit()
		{
		}

		public virtual void OnDatabaseGUI()
		{
		}

		public virtual void OnCategoryGUI()
		{
		}

		public void Destroy()
		{
			Debug.Log("Settings with name " + base.name + " destroyed.");
			Owner.RemoveSettings(this);
			UnityEngine.Object.DestroyImmediate(this, true);
		}
	}
}
