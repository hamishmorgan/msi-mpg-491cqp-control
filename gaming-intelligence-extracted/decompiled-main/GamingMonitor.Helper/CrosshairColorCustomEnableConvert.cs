using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.MutilLanguage;
using GamingMonitor.SettingPage.Control;

namespace GamingMonitor.Helper;

public class CrosshairColorCustomEnableConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			try
			{
				if (((BaseSetting)value).Content.ToLowerInvariant().Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Customize).ToLowerInvariant()))
				{
					return true;
				}
			}
			catch
			{
			}
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
