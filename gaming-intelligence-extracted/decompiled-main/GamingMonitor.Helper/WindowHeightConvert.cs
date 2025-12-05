using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

public class WindowHeightConvert : IMultiValueConverter
{
	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			double num = (double)value[0];
			double num2 = (double)value[1];
			_ = (double)value[2];
			if (num2 != 0.0)
			{
				return num - num2 - 179.0;
			}
		}
		catch
		{
		}
		return Binding.DoNothing;
	}

	public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
