using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class ZoneTag : MonoBehaviour
{
	[SerializeField]
	private Area owner;

	[SerializeField]
	private Text price;

	public Vector2 Position = new Vector2(0.5f, 0.5f);

	private void Start()
	{
		Apply();
	}

	private void OnEnable()
	{
		Area.OnGlobalUnlocked += OnUnlocked;
	}

	private void OnDisable()
	{
		Area.OnGlobalUnlocked -= OnUnlocked;
	}

	private void OnUnlocked(Area _area, bool _b)
	{
		if (owner != null)
		{
			Apply();
		}
	}

	public void Set(Area _area)
	{
		owner = _area;
		Apply();
	}

	private void Apply()
	{
		price.text = owner.BasicPrice.ToString();
	}
}
