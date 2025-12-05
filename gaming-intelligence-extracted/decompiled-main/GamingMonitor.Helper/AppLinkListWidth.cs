using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class AppLinkListWidth : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return (double)value - 90.0;
		}
		catch (Exception)
		{
			return 1108;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
