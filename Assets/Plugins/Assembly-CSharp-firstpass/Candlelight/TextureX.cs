using System;
using UnityEngine;

namespace Candlelight
{
	public static class TextureX
	{
		private static RenderTexture s_TempRenderTex;

		public static Texture2D GetReadableCopy(this Texture2D source)
		{
			if (source == null)
			{
				return null;
			}
			Texture2D texture2D = new Texture2D(source.width, source.height, source.format, false);
			texture2D.hideFlags = HideFlags.DontSave;
			s_TempRenderTex = RenderTexture.GetTemporary(source.width, source.height);
			RenderTexture.active = s_TempRenderTex;
			Graphics.Blit(source, s_TempRenderTex);
			texture2D.ReadPixels(new Rect(0f, 0f, texture2D.width, texture2D.height), 0, 0);
			RenderTexture.ReleaseTemporary(s_TempRenderTex);
			RenderTexture.active = null;
			return texture2D;
		}

		public static void FloodFill(this Texture2D texture, int x, int y, int width, int height, Color color, bool apply = true)
		{
			int num = width * height;
			Color[] array = new Color[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = color;
			}
			try
			{
				texture.SetPixels(x, y, width, height, array);
				if (apply)
				{
					texture.Apply();
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
	}
}
