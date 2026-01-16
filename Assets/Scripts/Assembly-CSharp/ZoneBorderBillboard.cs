using System;
using System.Collections;
using UnityEngine;

public class ZoneBorderBillboard : ZoneBorderElement
{
	[Serializable]
	private class Variant
	{
		public Sprite Sprite;

		public float Scale = 1f;

		public bool RandomizeSide = true;

		public float SizeMin = 0.8f;

		public float SizeMax = 2f;

		public float PositionRandomOffset = 0.2f;
	}

	[SerializeField]
	private Variant[] Variants;

	private static double[] variantChances;

	private static double variantChancesSum;

	private static Coroutine chanceRoutine;

	private static IEnumerator RChanceRoutine(GameObject _tempOwner, int _count)
	{
		variantChances = new double[_count];
		for (int num = variantChances.Length - 1; num >= 0; num--)
		{
			variantChances[num] = 1.0;
		}
		variantChancesSum = _count;
		yield return null;
		chanceRoutine = null;
		variantChances = null;
		variantChancesSum = 0.0;
		UnityEngine.Object.DestroyImmediate(_tempOwner);
	}

	public override float Init(Side _side)
	{
		if (chanceRoutine == null)
		{
			GameObject gameObject = new GameObject();
			chanceRoutine = gameObject.AddComponent<MonoBase>().StartCoroutine(RChanceRoutine(gameObject, Variants.Length));
		}
		int num = 0;
		double num2 = (double)UnityEngine.Random.value * variantChancesSum;
		double num3 = variantChancesSum;
		for (int num4 = variantChances.Length - 1; num4 >= 0; num4--)
		{
			num3 -= variantChances[num4];
			if (num2 >= num3)
			{
				num = num4;
				break;
			}
		}
		double num5 = variantChances[num] * 0.7;
		variantChancesSum -= variantChances[num] - num5;
		variantChances[num] = num5;
		Variant variant = Variants[num];
		bool flipX = (variant.RandomizeSide ? Choose<bool>(true, false) : ((byte)_side % 2 != 0));
		Trans.localScale = Vector3.one * variant.Scale;
		Trans.Translate(Vector3.one.RandomXZ(0f - variant.PositionRandomOffset, variant.PositionRandomOffset), Space.World);
		Renderer.sprite = variant.Sprite;
		Billboard.ApplyBillboardRotation(base.transform, Camera.main);
		Renderer.flipX = flipX;
		return UnityEngine.Random.Range(variant.SizeMin, variant.SizeMax);
	}
}
