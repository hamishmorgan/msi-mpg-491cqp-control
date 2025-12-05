using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using GamingMonitor.MutilLanguage;

namespace GamingMonitor.Helper;

internal class ListViewItemIndexConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = (string)value;
		try
		{
			if (text.ToLowerInvariant().Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Customize).ToLowerInvariant()))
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
