namespace Foranj.SDK.Entities
{
	public interface iComponentData : ISerializable<JsonObject>
	{
		EntityBase Entity { get; }

		iComponent GetOwner { get; }

		iComponentSettings GetSettings { get; }

		void Init(EntityBase _entity, iComponent _component);

		void Destroy();

		void UpdateSecond(float _delta);

		void UpdateFrame();

		void OnViewEnable(EntityView _viewObject);

		void OnViewDisable();

		void OnEditorGUI();

		void OnStateChanged(byte _stateIndex);

		string NameShort();
	}
}
