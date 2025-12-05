using System;
using System.Globalization;
using System.Windows.Data;
using JoystickLibrary.JoystickControl.Helper;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class IntToButtonTypeConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return DeviceHelper.GetXBoxButton((int)value);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
