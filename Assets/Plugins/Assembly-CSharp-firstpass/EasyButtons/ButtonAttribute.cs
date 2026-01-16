using System;

namespace EasyButtons
{
	[AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
	public sealed class ButtonAttribute : Attribute
	{
		private string name;

		private ButtonMode mode;

		public string Name
		{
			get
			{
				return name;
			}
		}

		public ButtonMode Mode
		{
			get
			{
				return mode;
			}
		}

		public ButtonAttribute()
		{
		}

		public ButtonAttribute(string name)
		{
			this.name = name;
		}

		public ButtonAttribute(string name, ButtonMode mode)
		{
			this.name = name;
			this.mode = mode;
		}

		public ButtonAttribute(ButtonMode mode)
		{
			this.mode = mode;
		}
	}
}
