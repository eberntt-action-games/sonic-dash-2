using Foranj.SDK.Tools;
using UnityEngine;

namespace Foranj.SDK.Entities
{
	public class ComponentEntityIdData : ComponentDataBase<ComponentEntityId, ComponentEntityIdSettings>
	{
		[SerializeField]
		[ReadOnlyInt32("Id")]
		private int m_id;

		public int Id
		{
			get
			{
				return m_id;
			}
			set
			{
				m_id = value;
				if (value > base.Settings.maxId)
				{
					base.Settings.maxId = m_id;
				}
			}
		}

		public override JsonObject Serialize()
		{
			JsonObject jsonObject = base.Serialize();
			jsonObject.Add("id", Id);
			return jsonObject;
		}

		public override void Deserialize(JsonObject _data)
		{
			object value;
			_data.TryGetValue("id", out value);
			if (value != null)
			{
				Id = (int)value;
			}
		}
	}
}
