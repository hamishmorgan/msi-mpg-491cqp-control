using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class HDRGamingFeatureVisibleConvert : IMultiValueConverter
{
	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			int num = (int)value[0];
			bool flag = (bool)value[1];
			if (num == 1 && !flag)
			{
				return (object)(Visibility)1;
			}
		}
		catch
		{
		}
		return (object)(Visibility)0;
	}

	public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
