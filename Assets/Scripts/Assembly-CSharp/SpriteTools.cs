using System;
using Candlelight;
using UnityEngine;

public static class SpriteTools
{
	public static void Draw(this Sprite _spriteIndex, float x, float y, float image_xscale, float image_yscale)
	{
		if (!(_spriteIndex == null))
		{
			x -= (_spriteIndex.pivot.x + _spriteIndex.rect.x - _spriteIndex.textureRect.x) * image_xscale;
			y -= (_spriteIndex.pivot.y + _spriteIndex.textureRectOffset.y - _spriteIndex.rect.height) * image_yscale;
			Rect position = new Rect(x, y, _spriteIndex.textureRect.width * image_xscale, _spriteIndex.textureRect.height * image_yscale);
			Texture texture = _spriteIndex.texture;
			Rect texCoords = new Rect(_spriteIndex.textureRect.x / (float)texture.width, _spriteIndex.textureRect.y / (float)texture.height, _spriteIndex.textureRect.width / (float)texture.width, _spriteIndex.textureRect.height / (float)texture.height);
			GUI.DrawTextureWithTexCoords(position, texture, texCoords);
		}
	}

	public static void Draw(this Sprite _spriteIndex, Rect _rect)
	{
		if (!(_spriteIndex == null))
		{
			Texture texture = _spriteIndex.texture;
			Rect texCoords = _spriteIndex.UVs();
			float num = 1f;
			num = ((_spriteIndex.packed && _spriteIndex.packingMode != SpritePackingMode.Rectangle) ? (texCoords.width / texCoords.height) : (_spriteIndex.textureRect.width / _spriteIndex.textureRect.height));
			Rect position = new Rect(_rect);
			position.width = _rect.height * num;
			if (_rect.width <= position.width)
			{
				position.width = _rect.width;
				position.height = position.width / num;
			}
			position.center = _rect.center;
			GUI.DrawTextureWithTexCoords(position, texture, texCoords);
		}
	}

	public static Rect UVs(this Sprite _spriteIndex)
	{
		if (_spriteIndex == null)
		{
			return default(Rect);
		}
		Rect result;
		if (!_spriteIndex.packed || _spriteIndex.packingMode == SpritePackingMode.Rectangle)
		{
			Texture2D texture = _spriteIndex.texture;
			result = new Rect(_spriteIndex.textureRect.x / (float)texture.width, _spriteIndex.textureRect.y / (float)texture.height, _spriteIndex.textureRect.width / (float)texture.width, _spriteIndex.textureRect.height / (float)texture.height);
		}
		else
		{
			result = new Rect(1f, 1f, -1f, -1f);
			for (int num = _spriteIndex.uv.Length - 1; num >= 0; num--)
			{
				Vector2 vector = _spriteIndex.uv[num];
				result.xMin = Mathf.Min(result.xMin, vector.x);
				result.xMax = Mathf.Max(result.xMax, vector.x);
				result.yMin = Mathf.Min(result.yMin, vector.y);
				result.yMax = Mathf.Max(result.yMax, vector.y);
			}
		}
		return result;
	}

	public static Rect UVs(this Sprite _spriteIndex, Vector2 _pixelOffset)
	{
		Rect result;
		if (!_spriteIndex.packed || _spriteIndex.packingMode == SpritePackingMode.Rectangle)
		{
			Texture2D texture = _spriteIndex.texture;
			result = new Rect((_spriteIndex.textureRect.x + _pixelOffset.x) / (float)texture.width, (_spriteIndex.textureRect.y + _pixelOffset.y) / (float)texture.height, (_spriteIndex.textureRect.width - _pixelOffset.x * 2f) / (float)texture.width, (_spriteIndex.textureRect.height - _pixelOffset.y * 2f) / (float)texture.height);
		}
		else
		{
			result = new Rect(1f, 1f, -1f, -1f);
			for (int num = _spriteIndex.uv.Length - 1; num >= 0; num--)
			{
				Vector2 vector = _spriteIndex.uv[num];
				result.xMin = Mathf.Min(result.xMin, vector.x);
				result.xMax = Mathf.Max(result.xMax, vector.x);
				result.yMin = Mathf.Min(result.yMin, vector.y);
				result.yMax = Mathf.Max(result.yMax, vector.y);
			}
			result.xMin += _pixelOffset.x;
			result.yMin += _pixelOffset.y;
			result.xMax -= _pixelOffset.x;
			result.yMax -= _pixelOffset.y;
		}
		return result;
	}

	public static Rect FindTrimRect(this Texture2D _tex)
	{
		int width = _tex.width;
		int height = _tex.height;
		int num = width - 1;
		int num2 = 0;
		int num3 = height - 1;
		int num4 = 0;
		Texture2D readableCopy = _tex.GetReadableCopy();
		Color[] pixels = readableCopy.GetPixels();
		for (int num5 = pixels.Length - 1; num5 >= 0; num5--)
		{
			int val = num5 % width;
			int val2 = num5 / width;
			if (!(pixels[num5].a <= 0.008f))
			{
				num = Math.Min(val, num);
				num2 = Math.Max(val, num2);
				num3 = Math.Min(val2, num3);
				num4 = Math.Max(val2, num4);
			}
		}
		UnityEngine.Object.DestroyImmediate(readableCopy, true);
		return new Rect(num, num3, num2 - num + 1, num4 - num3 + 1);
	}

	public static Vector2 Size(this Sprite _sprite)
	{
		if (!_sprite.packed || _sprite.packingMode == SpritePackingMode.Rectangle)
		{
			return _sprite.textureRect.size;
		}
		Rect rect = _sprite.UVs();
		return new Vector2(rect.width * (float)_sprite.texture.width, rect.height * (float)_sprite.texture.height);
	}
}
