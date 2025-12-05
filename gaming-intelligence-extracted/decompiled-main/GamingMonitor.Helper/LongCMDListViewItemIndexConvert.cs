using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using GamingMonitor.MutilLanguage;
using GamingMonitor.SettingPage.Control;

namespace GamingMonitor.Helper;

public class LongCMDListViewItemIndexConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		BaseSetting baseSetting = (BaseSetting)value;
		try
		{
			if (baseSetting.Content.ToLowerInvariant().Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Customize).ToLowerInvariant()))
			{
				return (object)(Visibility)0;
			}
		}
		catch
		{
		}
		return (object)(Visibility)2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
