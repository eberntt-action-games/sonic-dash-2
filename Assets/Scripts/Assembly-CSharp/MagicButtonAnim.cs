using Foranj.SDK.GUI;
using UnityEngine;
using UnityEngine.UI;

public class MagicButtonAnim : MonoBehaviour
{
	[SerializeField]
	private Image homeIcon;

	public GameObject ShopImage;

	private Image _shopImage;

	private Animator _animator;

	private void Awake()
	{
		_shopImage = ShopImage.GetComponent<Image>();
		_animator = ShopImage.GetComponent<Animator>();
	}

	public void SetSprite(bool isCurrent)
	{
		PlayAnim(isCurrent);
		ShopImage.SetActive(isCurrent);
		homeIcon.enabled = !isCurrent;
	}

	private void OnEnable()
	{
		GUIManager.OnWindowClosed += WindowClosed;
		PlayAnim(true);
	}

	private void OnDisable()
	{
		GUIManager.OnWindowClosed -= WindowClosed;
	}

	private void WindowClosed(WindowBase wnd)
	{
		if (wnd is ShopWindow)
		{
			PlayAnim(false);
		}
	}

	public void PlayAnim(bool play)
	{
		if (_animator != null)
		{
			_animator.Play((!play) ? "end" : "start");
		}
	}
}
