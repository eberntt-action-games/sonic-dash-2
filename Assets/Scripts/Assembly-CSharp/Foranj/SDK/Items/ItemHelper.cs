using System.Collections.Generic;

namespace Foranj.SDK.Items
{
	public static class ItemHelper
	{
		public static Item[] Convert(this IList<ItemFloat> _original, float _multiplier = 1f)
		{
			Item[] array = new Item[(_original != null) ? _original.Count : 0];
			if (_original == null)
			{
				return array;
			}
			for (int num = _original.Count - 1; num >= 0; num--)
			{
				array[num] = (_original[num] * _multiplier).Round();
			}
			return array;
		}
	}
}
