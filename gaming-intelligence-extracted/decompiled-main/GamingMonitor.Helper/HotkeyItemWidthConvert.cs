using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

public class HotkeyItemWidthConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			double num = (double)value;
			double num2 = (num - 48.0) / 2.0;
			if (num2 < 492.0)
			{
				return num - 48.0;
			}
			return num2;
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
