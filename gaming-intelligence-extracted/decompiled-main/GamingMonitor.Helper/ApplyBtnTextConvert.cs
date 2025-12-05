using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.MutilLanguage;

namespace GamingMonitor.Helper;

internal class ApplyBtnTextConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((int)value == 0)
		{
			return LanguageProvider.FindString(LanguageProvider.ResourceType.Start);
		}
		return LanguageProvider.FindString(LanguageProvider.ResourceType.Stop);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
