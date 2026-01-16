using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	public abstract class ComponentBase<TSettings, TData> : ScriptableObject, iComponent where TSettings : ScriptableObject, iComponentSettings where TData : iComponentData, new()
	{
		protected readonly List<TData> Objects = new List<TData>();

		private readonly List<TData> listUpdateSecond = new List<TData>();

		private readonly List<TData> listUpdateFrame = new List<TData>();

		private Action<TData> subscriptor;

		private Action<TData> unsubscriptor;

		[SerializeField]
		private Database owner;

		[SerializeField]
		private List<iComponentSettings> _existingSettings;

		[SerializeField]
		private ScriptableObject DefaultSettings;

		[SerializeField]
		private List<ScriptableObject> DefaultSettings_values = new List<ScriptableObject>();

		[SerializeField]
		private List<string> DefaultSettings_keys = new List<string>();

		private float timer;

		public Database Owner
		{
			get
			{
				if (owner == null)
				{
					owner = this.FindOfType<Database>();
				}
				return owner;
			}
			set
			{
				owner = value;
			}
		}

		public List<iComponentSettings> ExistingSettings
		{
			get
			{
				if (_existingSettings == null)
				{
					_existingSettings = new List<iComponentSettings>();
					IEnumerable<UnityEngine.Object> enumerable = this.FindOfTypeAll<TSettings>();
					foreach (UnityEngine.Object item in enumerable)
					{
						_existingSettings.Add((TSettings)item);
					}
				}
				return _existingSettings;
			}
		}

		protected virtual void OnInit()
		{
		}

		protected virtual void OnUpdate()
		{
		}

		public iComponentSettings GetDefaults(string _key)
		{
			int num = DefaultSettings_keys.IndexOf(_key);
			ScriptableObject scriptableObject;
			if (num < 0)
			{
				scriptableObject = (TSettings)MakeSettings(null, Owner, "def_" + _key, _key);
				DefaultSettings_values.Add(scriptableObject);
				DefaultSettings_keys.Add(_key);
				this.SetDirtySafe();
			}
			else
			{
				scriptableObject = DefaultSettings_values[num];
			}
			return (iComponentSettings)scriptableObject;
		}

		public iComponentSettings GetDefaults()
		{
			if (DefaultSettings == null)
			{
				DefaultSettings = (TSettings)MakeSettings(null, Owner, "def", "_global");
				this.SetDirtySafe();
			}
			return (iComponentSettings)DefaultSettings;
		}

		public void ClearDefaults(string _key)
		{
			int num = DefaultSettings_keys.IndexOf(_key);
			if (num >= 0)
			{
				GetDefaults(_key).Destroy();
				DefaultSettings_values.RemoveAt(num);
				DefaultSettings_keys.RemoveAt(num);
			}
		}

		public List<iComponentSettings> GetSettings()
		{
			return ExistingSettings;
		}

		public List<iComponentSettings> GetSettings(string _categoryKey)
		{
			List<iComponentSettings> list = new List<iComponentSettings>();
			foreach (iComponentSettings existingSetting in ExistingSettings)
			{
				if (existingSetting.GetCategory() == _categoryKey)
				{
					list.Add(existingSetting);
				}
			}
			return list;
		}

		public virtual void OnCreate()
		{
			Debug.Log("Component is beeing created.");
		}

		protected virtual void OnDestroy()
		{
			Debug.Log("Component is beeings destroyed.");
			for (int num = ExistingSettings.Count - 1; num >= 0; num--)
			{
				ExistingSettings[0].Destroy();
			}
		}

		public void Init()
		{
			subscriptor = (Action<TData>)Delegate.Combine(subscriptor, (Action<TData>)delegate(TData i)
			{
				Objects.Add(i);
			});
			unsubscriptor = (Action<TData>)Delegate.Combine(unsubscriptor, (Action<TData>)delegate(TData i)
			{
				Objects.Remove(i);
			});
			object[] customAttributes = GetType().GetCustomAttributes(typeof(ComponentUpdate), true);
			if (customAttributes.Length == 0)
			{
				return;
			}
			ComponentUpdate componentUpdate = (ComponentUpdate)customAttributes[0];
			if ((componentUpdate.events & UpdateEvent.PerFrame) > UpdateEvent.Noone)
			{
				subscriptor = (Action<TData>)Delegate.Combine(subscriptor, (Action<TData>)delegate(TData i)
				{
					listUpdateFrame.Add(i);
				});
				unsubscriptor = (Action<TData>)Delegate.Combine(unsubscriptor, (Action<TData>)delegate(TData i)
				{
					listUpdateFrame.Remove(i);
				});
			}
			if ((componentUpdate.events & UpdateEvent.PerSecond) > UpdateEvent.Noone)
			{
				subscriptor = (Action<TData>)Delegate.Combine(subscriptor, (Action<TData>)delegate(TData i)
				{
					listUpdateSecond.Add(i);
				});
				unsubscriptor = (Action<TData>)Delegate.Combine(unsubscriptor, (Action<TData>)delegate(TData i)
				{
					listUpdateSecond.Remove(i);
				});
			}
			OnInit();
		}

		public void Update()
		{
			for (int num = listUpdateFrame.Count - 1; num >= 0; num--)
			{
				listUpdateFrame[num].UpdateFrame();
			}
			timer += Time.deltaTime;
			if (timer >= 1f)
			{
				for (int num2 = listUpdateSecond.Count - 1; num2 >= 0; num2--)
				{
					listUpdateSecond[num2].UpdateSecond(timer);
				}
				timer = 0f;
			}
			OnUpdate();
		}

		public void ForceUpdate()
		{
			timer = 1f;
			Update();
		}

		public void Subscribe(iComponentData _data)
		{
			if (subscriptor != null)
			{
				subscriptor((TData)_data);
			}
		}

		public void Unsubscribe(iComponentData _data)
		{
			if (unsubscriptor != null)
			{
				unsubscriptor((TData)_data);
			}
		}

		private iComponentSettings InitSettings(TSettings _settings, [CanBeNull] DatabaseEntry _data, [NotNull] Database _db, string _name, [NotNull] string _categoryKey)
		{
			_settings.Init(this, _data, _categoryKey);
			_settings.name = _name + "_" + NameShort();
			_settings.hideFlags = HideFlags.HideInHierarchy;
			Debug.Log("Settings with name " + _settings.name + " created.");
			ExistingSettings.Add(_settings);
			this.SetDirtySafe();
			_settings.AddObjectToAsset(_db);
			return _settings;
		}

		private iComponentSettings MakeSettings([CanBeNull] DatabaseEntry _data, [NotNull] Database _db, string _name, [NotNull] string _categoryKey)
		{
			TSettings val = (TSettings)ScriptableObject.CreateInstance(typeof(TSettings));
			InitSettings(val, _data, _db, _name, _categoryKey);
			if (_data != null)
			{
				iComponentSettings defaults = GetDefaults(_categoryKey);
				UnityEngine.GUI.changed = true;
				defaults.OnGUIChanged();
			}
			return val;
		}

		public iComponentSettings MakeSettings([NotNull] DatabaseEntry _data, [NotNull] Database _db, [NotNull] string _categoryKey)
		{
			return MakeSettings(_data, _db, _data.id.ToString(), _categoryKey);
		}

		public iComponentSettings DuplicateSettings([NotNull] iComponentSettings _settings, [NotNull] DatabaseEntry _entry)
		{
			return MakeSettings(_entry, _entry.Owner, _entry.GetCategoryKey());
		}

		public void RemoveSettings(iComponentSettings _settings)
		{
			ExistingSettings.Remove(_settings);
			this.SetDirtySafe();
		}

		public iComponentData MakeData(EntityBase _entity)
		{
			TData val = new TData();
			val.Init(_entity, this);
			return val;
		}

		public abstract string NameShort();

		public abstract string NameFull();
	}
}
