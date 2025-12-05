using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class ReverseBoolToVisibleConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((bool)value)
		{
			return (object)(Visibility)2;
		}
		return (object)(Visibility)0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
