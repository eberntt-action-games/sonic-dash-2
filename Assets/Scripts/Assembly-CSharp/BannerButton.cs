using Foranj.SDK.BannerRouter;
using Foranj.SDK.Networking;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BannerButton : Button
{
	private LoadedFile myFile;

	public RawImage img;

	public void init(LoadedFile pFile)
	{
		myFile = pFile;
		if (img == null)
		{
			img = GetComponent<RawImage>();
			if (img == null)
			{
				img = GetComponentsInChildren<RawImage>(true)[0];
			}
		}
		img.texture = myFile.asTexture;
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		ClickAction();
	}

	public void ClickAction()
	{
		BannerRouter.click(myFile);
	}
}
