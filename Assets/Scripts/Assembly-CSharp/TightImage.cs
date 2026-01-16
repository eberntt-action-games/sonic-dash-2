using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("UI/Effects/TightImage")]
public class TightImage : BaseMeshEffect
{
	[SerializeField]
	private Image spriteHolder;

	public override void ModifyMesh(VertexHelper _helper)
	{
		if (!IsActive() || _helper.currentVertCount == 0 || spriteHolder == null)
		{
			return;
		}
		Sprite sprite = spriteHolder.sprite;
		if (sprite == null || !sprite.packed || sprite.packingMode == SpritePackingMode.Rectangle)
		{
			return;
		}
		Color color = spriteHolder.color;
		Vector2[] vertices = sprite.vertices;
		Vector2[] uv = sprite.uv;
		ushort[] triangles = sprite.triangles;
		RectTransform component = GetComponent<RectTransform>();
		Rect rect = component.rect;
		if (spriteHolder.preserveAspect)
		{
			float num = 1f;
			num = sprite.rect.width / sprite.rect.height;
			Rect rect2 = new Rect(rect);
			rect2.width = rect.height * num;
			if (rect.width <= rect2.width)
			{
				rect2.width = rect.width;
				rect2.height = rect2.width / num;
			}
			float x = rect.width - rect2.width;
			float y = rect.height - rect2.height;
			rect2.center = rect.center + Vector2.Scale(new Vector2(x, y), (component.pivot - Vector2.one * 0.5f) * 1f);
			rect = rect2;
		}
		Vector2 b = new Vector2(1f / sprite.rect.width, 1f / sprite.rect.height);
		_helper.Clear();
		for (int i = 0; i < vertices.Length; i++)
		{
			Vector2 normalizedRectCoordinates = Vector2.Scale(vertices[i] * sprite.pixelsPerUnit + sprite.pivot, b);
			_helper.AddVert(Rect.NormalizedToPoint(rect, normalizedRectCoordinates), color, uv[i]);
		}
		for (int j = 0; j < triangles.Length; j += 3)
		{
			_helper.AddTriangle(triangles[j], triangles[j + 1], triangles[j + 2]);
		}
	}
}
