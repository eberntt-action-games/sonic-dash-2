using UnityEngine;
using UnityEngine.UI;

namespace Foranj.SDK.GUI
{
	public class Preloader : MonoBehaviour
	{
		public RawImage image;

		public void Show()
		{
			base.gameObject.SetActive(true);
			if (image != null && image.texture != null)
			{
				float num = image.texture.width / image.texture.height;
				float num2 = image.rectTransform.rect.size.x / num;
				float num3 = num2 / image.rectTransform.rect.size.y;
				image.transform.localScale = ((!(num3 >= 1f)) ? new Vector3(1f / num3, 1f, 1f) : new Vector3(1f, num3, 1f));
			}
		}

		public void Hide()
		{
			base.gameObject.SetActive(false);
		}
	}
}
