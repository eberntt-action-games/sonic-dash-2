namespace Foranj.SDK.Entities
{
	public interface iComponentSettings
	{
		DatabaseEntry Data { get; }

		bool AllowUniqueSettings { get; }

		bool GotUniqueSettings { get; }

		void OnCategoryGUI();

		void OnDatabaseGUI();

		void OnGUIChanged();

		void Init(iComponent _owner, DatabaseEntry _data, string _categoryKey);

		void Destroy();

		string GetCategory();
	}
}
