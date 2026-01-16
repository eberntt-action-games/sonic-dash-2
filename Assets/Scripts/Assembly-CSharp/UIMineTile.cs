using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIMineTile : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, IEventSystemHandler
{
	public enum HighlightType : byte
	{
		Available = 0,
		Unavailble = 1,
		Center = 2
	}

	public UIMine Owner;

	[Header("Images")]
	[Tooltip("Центр и стороны. Стороны по часовой стрелке, начиная с верха")]
	public Image[] Images;

	[Tooltip("Изображение повреждение на тайле")]
	public Image Damage;

	[Tooltip("Изображение руды на тайле")]
	public Image Ore;

	[Tooltip("Изображение теней на тайле: Начиная с левого верхнего, и далее по часовой стрелке")]
	public Image[] ShadowParts = new Image[4];

	[Header("Highlight")]
	[Tooltip("Изображение подсветки тайла")]
	public Image Highlight;

	[Tooltip("Цвет подсветки: выделенный блок")]
	public Color HighlightCenter;

	[Tooltip("Цвет подсветки: возможно применить инструмент на данный тайл")]
	public Color HighlightAvailable;

	[Tooltip("Цвет подсветки: невозможно применить инструмент на данный тайл")]
	public Color HighlightUnavailable;

	private Color[] highlightColors;

	private Coroutine highlightRoutine;

	public static UIMineTile CurrentTile;

	private static int[] Patterns;

	private static int[] BasePattern;

	private static int[,] PatternsByPart;

	public EntityMine.Tile Target { get; private set; }

	static UIMineTile()
	{
		BasePattern = new int[8] { 7, 4, 0, 4, 6, 5, 6, 5 };
		PatternsByPart = new int[4, 8];
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				int num = BasePattern[j];
				num = ((num >= 4) ? ((num - 4 + 4 * i) % 16 + 4) : ((num + i) % 4));
				PatternsByPart[i, j] = num;
			}
		}
		Patterns = new int[256];
		byte[] array = new byte[8];
		for (int k = 0; k < 256; k++)
		{
			int num2 = 0;
			for (int l = 0; l < 8; l++)
			{
				array[l] = (byte)(1 - ((k >> l) & 1));
			}
			for (int m = 0; m < 4; m++)
			{
				int num3 = 0;
				int num4 = m * 2;
				for (int n = 0; n < 3; n++)
				{
					num3 |= array[(num4 + n) % 8] << n;
				}
				num2 |= PatternsByPart[m, num3] << m * 5;
			}
			Patterns[k] = num2;
		}
	}

	private void Awake()
	{
		highlightColors = new Color[3] { HighlightAvailable, HighlightUnavailable, HighlightCenter };
	}

	public void Init(EntityMine.Tile _target)
	{
		Target = _target;
		HideHightlight(true);
		RefreshShadowMask();
		RefreshBlock();
	}

	public void Deinit()
	{
		Target = null;
	}

	public void RefreshBlock()
	{
		RefreshOre();
		if (Target.Transparent)
		{
			for (int num = Images.Length - 1; num >= 0; num--)
			{
				Images[num].enabled = false;
			}
			Ore.enabled = false;
			Damage.enabled = false;
		}
		else
		{
			RefreshMask();
			Damage.enabled = Target.HP < Target.Block.HP;
			if (Damage.enabled)
			{
				Damage.sprite = Target.Owner.Settings.DamageFrames.GetClamped(Target.Block.HP - Target.HP - 1);
			}
		}
	}

	public void RefreshMask()
	{
		if (Target.Block.Images.Length > 0)
		{
			Sprite[] images = Target.Block.Images;
			for (int num = images.Length - 1; num >= 0; num--)
			{
				Images[num].sprite = images[num];
				Images[num].enabled = num == 0 || (Target.Mask & (1 << num - 1)) == 0;
			}
		}
		else
		{
			Image[] images2 = Images;
			foreach (Image image in images2)
			{
				image.enabled = false;
			}
		}
	}

	public void RefreshShadowMask()
	{
		if (Target.IsVisible)
		{
			Image[] shadowParts = ShadowParts;
			foreach (Image image in shadowParts)
			{
				image.enabled = false;
			}
			return;
		}
		int num = Patterns[Target.ShadowMask];
		for (int num2 = ShadowParts.Length - 1; num2 >= 0; num2--)
		{
			int num3 = (num >> num2 * 5) & 0x1F;
			Image image2 = ShadowParts[num2];
			image2.enabled = true;
			image2.sprite = Owner.ShadowParts[num3];
		}
	}

	public void RefreshOre()
	{
		Ore.enabled = ((Target.Ore != null) & !Target.Transparent) && Target.IsVisible;
		if (Ore.enabled)
		{
			Ore.sprite = Target.Ore.Image;
		}
	}

	public void ShowHighlight(HighlightType _type = HighlightType.Available)
	{
		this.StartCoroutine(ShowHighlightRoutine(_type), ref highlightRoutine);
	}

	private IEnumerator ShowHighlightRoutine(HighlightType _type)
	{
		float time = 0f;
		Color clrMax = highlightColors[(uint)_type];
		Color clrDim = clrMax;
		Color clrMin = clrMax;
		clrDim.a *= 0.5f;
		clrMin.a *= 0f;
		if (!Highlight.enabled)
		{
			Highlight.color = clrMin;
			Highlight.enabled = true;
		}
		Color startColor = Highlight.color;
		while (time < 1f)
		{
			yield return null;
			Image highlight = Highlight;
			float t;
			time = (t = time + Time.deltaTime * 8f);
			highlight.color = Color.Lerp(startColor, clrMax, t);
		}
		yield return null;
		Highlight.color = clrMax;
		time = 0f;
		while (true)
		{
			yield return null;
			Image highlight2 = Highlight;
			Color b = clrDim;
			float t;
			time = (t = time + Time.deltaTime * 2f);
			highlight2.color = Color.Lerp(clrMax, b, Mathf.Abs(Mathf.Sin(t)));
		}
	}

	public void HideHightlight(bool _instant = false)
	{
		if (_instant)
		{
			this.StopCoroutine(ref highlightRoutine);
			Color color = Highlight.color;
			color.a *= 0f;
			Highlight.color = color;
			Highlight.enabled = false;
		}
		else
		{
			this.StartCoroutine(HideHightlightRoutine(), ref highlightRoutine);
		}
	}

	private IEnumerator HideHightlightRoutine()
	{
		float time = 0f;
		Color currentColor = Highlight.color;
		Color hiddenColor = currentColor;
		hiddenColor.a = 0f;
		while (time < 1f)
		{
			yield return null;
			Image highlight = Highlight;
			Color b = hiddenColor;
			float t;
			time = (t = time + Time.deltaTime * 8f);
			highlight.color = Color.Lerp(currentColor, b, t);
		}
		yield return null;
		Highlight.color = hiddenColor;
		Highlight.enabled = false;
		highlightRoutine = null;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		CurrentTile = this;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (CurrentTile == this)
		{
			CurrentTile = null;
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (Owner.IsInteractable)
		{
			EntityMine.OreItem oreItem = Owner.OreFind(Target.X, Target.Y);
			if (oreItem != null)
			{
				Owner.Target.GatherOre(oreItem);
			}
		}
	}
}
