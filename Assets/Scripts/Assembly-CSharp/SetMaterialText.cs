using System;
using System.Collections.Generic;
using Candlelight;
using UnityEngine;
using UnityEngine.UI;

public class SetMaterialText : MonoBehaviour
{
	[Serializable]
	public class FontToMaterial
	{
		public Font Font;

		public Material Material;
	}

	public Material DefaultMaterial;

	public Font SetAllFontsTo;

	public List<FontToMaterial> Materials = new List<FontToMaterial>();

	[SerializeField]
	[PropertyBackingField("Apply")]
	private bool apply;

	public bool Apply
	{
		get
		{
			return apply;
		}
		set
		{
			if (value)
			{
				DoApply();
			}
		}
	}

	private void DoApply()
	{
		Text[] componentsInChildren = GetComponentsInChildren<Text>(true);
		Text[] array = componentsInChildren;
		foreach (Text target in array)
		{
			if (SetAllFontsTo != null)
			{
				target.font = SetAllFontsTo;
			}
			FontToMaterial fontToMaterial = Materials.Find((FontToMaterial t) => t.Font == target.font);
			target.material = ((fontToMaterial == null) ? DefaultMaterial : fontToMaterial.Material);
		}
	}
}
