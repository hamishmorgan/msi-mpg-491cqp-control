using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class AIMenuPXPWidth : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (double)value - 100.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
