using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.MutilLanguage;
using GamingMonitor.TabPage.Control;

namespace GamingMonitor.Helper;

public class ColorCustomizeEnable : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && ((ItemSettingInfo)value).Content.ToLowerInvariant().Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Customize).ToLowerInvariant()))
		{
			return true;
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
