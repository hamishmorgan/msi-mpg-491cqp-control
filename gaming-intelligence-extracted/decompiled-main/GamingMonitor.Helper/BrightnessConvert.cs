using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class BrightnessConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (int)value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			int num = (int)value;
			if (num < 20)
			{
				num = 20;
			}
			return num;
		}
		catch
		{
			return value;
		}
	}
}
