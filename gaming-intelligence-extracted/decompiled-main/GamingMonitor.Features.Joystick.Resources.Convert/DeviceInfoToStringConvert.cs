using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.Features.Joystick.Info;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class DeviceInfoToStringConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if (value != null)
			{
				return ((JoystickDeviceInfo)value).Name;
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
