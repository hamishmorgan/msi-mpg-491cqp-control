using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class ColorTempConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = (int)value;
		Console.WriteLine("ColorTemp Convert:" + num);
		return num switch
		{
			0 => 1, 
			1 => 0, 
			_ => num, 
		};
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		Console.WriteLine("ColorTemp back:" + (int)value);
		return DependencyProperty.UnsetValue;
	}
}
