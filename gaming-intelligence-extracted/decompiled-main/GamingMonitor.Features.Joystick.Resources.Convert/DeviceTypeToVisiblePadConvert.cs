using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using GamingMonitor.Features.Joystick.Info;
using JoystickLibrary.JoystickControl.Helper;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class DeviceTypeToVisiblePadConvert : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			JoystickDeviceInfo joystickDeviceInfo = (JoystickDeviceInfo)values[0];
			string value = (string)values[1];
			if (joystickDeviceInfo != null)
			{
				int num = System.Convert.ToInt32(value);
				DeviceHelper.JoystickType deviceType = DeviceHelper.GetDeviceType(joystickDeviceInfo.HardwareID);
				if (deviceType == (DeviceHelper.JoystickType)num)
				{
					return (object)(Visibility)0;
				}
				if (deviceType == DeviceHelper.JoystickType.None && num == 1)
				{
					return (object)(Visibility)0;
				}
			}
			return (object)(Visibility)2;
		}
		catch
		{
		}
		return true;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return null;
	}
}
