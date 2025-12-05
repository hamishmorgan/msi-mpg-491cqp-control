using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class RevBoolConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((bool)value)
		{
			return false;
		}
		return true;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
