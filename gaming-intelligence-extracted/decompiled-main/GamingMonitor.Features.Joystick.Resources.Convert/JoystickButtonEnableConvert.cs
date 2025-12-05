using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class JoystickButtonEnableConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = false;
		try
		{
			if (value != null)
			{
				flag = true;
			}
		}
		catch
		{
		}
		return flag;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
