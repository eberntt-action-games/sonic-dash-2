namespace Foranj.SDK.GUI
{
	public static class _WindowssHelper
	{
		public static bool IsManualCloseOnly(this WindowBase.WindowSettings _settings)
		{
			return (_settings & WindowBase.WindowSettings.ManualCloseOnly) > WindowBase.WindowSettings.Normal;
		}

		public static bool IsNoCloseallOnOpen(this WindowBase.WindowSettings _settings)
		{
			return (_settings & WindowBase.WindowSettings.NoCloseallOnOpen) > WindowBase.WindowSettings.Normal;
		}

		public static bool IsHideDarkBack(this WindowBase.WindowSettings _settings)
		{
			return (_settings & WindowBase.WindowSettings.HideDarkBack) > WindowBase.WindowSettings.Normal;
		}

		public static bool IsTransparentBack(this WindowBase.WindowSettings _settings)
		{
			return (_settings & WindowBase.WindowSettings.UseTransparentBack) > WindowBase.WindowSettings.Normal;
		}

		public static bool IsVignetteBack(this WindowBase.WindowSettings _settings)
		{
			return (_settings & WindowBase.WindowSettings.UseVignetteBack) > WindowBase.WindowSettings.Normal;
		}

		public static bool IsHideMainUI(this WindowBase.WindowSettings _settings)
		{
			return (_settings & WindowBase.WindowSettings.HideMainUI) > WindowBase.WindowSettings.Normal;
		}

		public static bool IsCloseByAnyOpen(this WindowBase.WindowSettings _settings)
		{
			return (_settings & WindowBase.WindowSettings.CloseByAnyOpen) > WindowBase.WindowSettings.Normal;
		}

		public static bool IsSecondary(this WindowBase.WindowSettings _settings)
		{
			return (_settings & WindowBase.WindowSettings.Secondary) > WindowBase.WindowSettings.Normal;
		}
	}
}
