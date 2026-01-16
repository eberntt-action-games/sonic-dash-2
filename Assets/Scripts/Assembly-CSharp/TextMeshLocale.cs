using UnityEngine;

public class TextMeshLocale : LanguageReciever
{
	[SerializeField]
	private string _tag;

	[SerializeField]
	private object[] data;

	private TextMesh _text;

	public string LocaleTag
	{
		get
		{
			return _tag;
		}
	}

	public override void ChangedLanguage(LanguageCode language)
	{
		reWrite();
	}

	private void reWrite()
	{
		if (string.IsNullOrEmpty(_tag))
		{
			return;
		}
		if (_text == null)
		{
			_text = GetComponent<TextMesh>();
		}
		if (_text == null)
		{
			TextMesh[] componentsInChildren = GetComponentsInChildren<TextMesh>();
			if (componentsInChildren != null && componentsInChildren.Length > 0)
			{
				_text = componentsInChildren[0];
			}
		}
		if (_text != null)
		{
			if (data != null)
			{
				_text.text = string.Format(Language.Get(_tag), data);
			}
			else
			{
				_text.text = Language.Get(_tag);
			}
		}
	}

	public void Localize(string pTag, params object[] data)
	{
		_tag = pTag;
		this.data = data;
		reWrite();
	}

	public void UpdateData(params object[] data)
	{
		this.data = data;
		reWrite();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		reWrite();
	}
}
