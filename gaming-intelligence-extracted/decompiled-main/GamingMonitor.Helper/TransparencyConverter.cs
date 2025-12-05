using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class TransparencyConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = 0;
		try
		{
			num = Math.Abs((int)value - 5);
		}
		catch (Exception)
		{
		}
		return num;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = 0;
		try
		{
			num = Math.Abs((int)value - 5);
		}
		catch (Exception)
		{
		}
		return num;
	}
}
