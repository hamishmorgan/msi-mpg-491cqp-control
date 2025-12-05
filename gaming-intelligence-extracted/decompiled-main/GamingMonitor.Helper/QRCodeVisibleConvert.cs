using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class QRCodeVisibleConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if ((double)value < 1512.0)
			{
				return (object)(Visibility)2;
			}
			return (object)(Visibility)0;
		}
		catch (Exception)
		{
			return (object)(Visibility)0;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
