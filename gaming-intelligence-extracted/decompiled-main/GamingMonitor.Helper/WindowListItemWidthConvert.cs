using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

public class WindowListItemWidthConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = 0.0;
		try
		{
			double num2 = (double)value;
			num = num2 / 2.0 - 20.0;
			if (num2 < 550.0)
			{
				return num2 - 20.0;
			}
		}
		catch (Exception)
		{
		}
		return num;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
