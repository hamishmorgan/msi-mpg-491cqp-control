using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class MonitorControlListViewWidthConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return (double)value - 110.0;
		}
		catch (Exception)
		{
			return 666.0;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
