using System.Collections.Generic;
using JetBrains.Annotations;

namespace Foranj.SDK.Entities
{
	public interface iComponent
	{
		void OnCreate();

		void Init();

		void Update();

		void ForceUpdate();

		iComponentSettings DuplicateSettings([NotNull] iComponentSettings _setting, [NotNull] DatabaseEntry _entry);

		iComponentSettings MakeSettings([NotNull] DatabaseEntry _data, [NotNull] Database _db, [NotNull] string _categoryKey);

		void RemoveSettings(iComponentSettings _settings);

		iComponentData MakeData(EntityBase _entity);

		void Subscribe(iComponentData _data);

		void Unsubscribe(iComponentData _data);

		iComponentSettings GetDefaults();

		iComponentSettings GetDefaults(string _key);

		void ClearDefaults(string _key);

		List<iComponentSettings> GetSettings();

		List<iComponentSettings> GetSettings(string _categoryKey);

		string NameShort();

		string NameFull();
	}
}
