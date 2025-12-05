using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.MutilLanguage;

namespace GamingMonitor.Helper;

internal class ColorCustomEnableConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && ((string)value).ToLowerInvariant().Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Customization).ToLowerInvariant()))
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
