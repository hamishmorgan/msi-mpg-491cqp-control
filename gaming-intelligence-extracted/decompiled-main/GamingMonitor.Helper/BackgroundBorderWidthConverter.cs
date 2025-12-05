using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

public class BackgroundBorderWidthConverter : IMultiValueConverter
{
	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = 0.0;
		try
		{
			double num2 = (double)value[0];
			num = (double)value[1] - num2 - 15.0;
			if (num < 0.0)
			{
				num = 0.0;
			}
		}
		catch
		{
		}
		return num;
	}

	public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
