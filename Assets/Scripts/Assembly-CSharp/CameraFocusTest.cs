using UnityEngine;
using UnityEngine.EventSystems;

public class CameraFocusTest : MonoBehaviour, IClickable, IEventSystemHandler
{
	[SerializeField]
	private Transform ui;

	public void OnTap()
	{
		GameCamera.instance.Show(ui.GetComponent<TestFloatingUI>().menu);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Z))
		{
			OnTap();
		}
	}
}
