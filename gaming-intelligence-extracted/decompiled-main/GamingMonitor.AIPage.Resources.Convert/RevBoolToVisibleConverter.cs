using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.AIPage.Resources.Convert;

internal class RevBoolToVisibleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if ((bool)value)
			{
				return (object)(Visibility)2;
			}
		}
		catch (Exception)
		{
		}
		return (object)(Visibility)0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
