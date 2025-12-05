using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.TabPage.Control.AIMenu;

namespace GamingMonitor.Helper;

internal class AIMenuItemIconConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			AIMenuAppInfo aIMenuAppInfo = (AIMenuAppInfo)value;
			if (aIMenuAppInfo.Type == AppType.SteamUrl)
			{
				return Win32Api.IconToImageSource(aIMenuAppInfo.Icon);
			}
			return Win32Api.IconToImageSource(Icon.ExtractAssociatedIcon(aIMenuAppInfo.Path));
		}
		catch (Exception)
		{
			return Win32Api.IconToImageSource(SystemIcons.WinLogo);
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
