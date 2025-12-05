using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

public class JoystickListItemContentWidthConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = 0.0;
		try
		{
			double num2 = (double)value;
			num = num2 / 2.0 - 45.0;
			if (num2 < 1000.0)
			{
				return num2 - 80.0;
			}
			return num - 26.0;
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
