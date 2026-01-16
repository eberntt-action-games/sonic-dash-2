using UnityEngine;
using UnityEngine.UI;

namespace Foranj.SDK.GUI
{
	public class UILocale : LanguageReciever
	{
		[SerializeField]
		[LocaleTag]
		private string _tag;

		[SerializeField]
		private bool capital;

		[SerializeField]
		private object[] data;

		private Text _text;

		public string LocaleTag
		{
			get
			{
				return _tag;
			}
			set
			{
				_tag = value;
				reWrite();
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
				_text = GetComponent<Text>();
			}
			if (_text == null)
			{
				Text[] componentsInChildren = GetComponentsInChildren<Text>();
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
					_text.text = ((!capital) ? _tag.Localize() : _tag.CapitalLocalize());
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
}
