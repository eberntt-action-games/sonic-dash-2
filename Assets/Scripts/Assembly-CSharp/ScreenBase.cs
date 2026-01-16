public class ScreenBase : GUIElement<ScreenBase>
{
	public bool IsOpened
	{
		get
		{
			return base.gameObject.activeSelf;
		}
	}

	protected virtual void Awake()
	{
	}

	public virtual void Open()
	{
		MarkOpened();
		base.gameObject.SetActive(true);
	}

	public virtual void Close()
	{
		MarkClosed();
		base.gameObject.SetActive(false);
	}
}
