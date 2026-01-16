using System.Collections.Generic;

namespace Foranj.SDK.Entities
{
	public class ComponentAnimatorSettings : ComponentSettingsBase
	{
		[SettingCategoryGlobal]
		public List<AnimState> States = new List<AnimState>();

		public AnimState? this[byte _index]
		{
			get
			{
				int num = States.FindIndex((AnimState t) => t.Index == _index);
				if (num < 0)
				{
					return null;
				}
				return States[num];
			}
		}
	}
}
