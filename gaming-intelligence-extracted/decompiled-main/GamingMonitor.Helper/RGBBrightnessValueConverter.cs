using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class RGBBrightnessValueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return (int)value switch
			{
				40 => 1, 
				60 => 2, 
				80 => 3, 
				100 => 4, 
				_ => 0, 
			};
		}
		catch
		{
			return 4;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return (int)value switch
			{
				1 => 40, 
				2 => 60, 
				3 => 80, 
				4 => 100, 
				_ => 20, 
			};
		}
		catch
		{
			return 100;
		}
	}
}
