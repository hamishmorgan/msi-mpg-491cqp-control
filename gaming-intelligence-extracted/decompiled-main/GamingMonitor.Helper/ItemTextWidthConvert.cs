using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

public class ItemTextWidthConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = 0.0;
		try
		{
			num = (double)value - 122.0;
			if (num < 0.0)
			{
				return Binding.DoNothing;
			}
			return num;
		}
		catch (Exception)
		{
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
