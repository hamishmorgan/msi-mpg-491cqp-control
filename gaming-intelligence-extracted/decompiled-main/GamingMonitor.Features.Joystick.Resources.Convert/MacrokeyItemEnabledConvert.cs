using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.Features.Joystick.Info;
using JoystickLibrary.JoystickControl;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class MacrokeyItemEnabledConvert : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		int num = 0;
		bool flag = false;
		try
		{
			if (((FunctionInfo)values[2]).MacrokeyID != 0)
			{
				num = (int)values[0];
				flag = (bool)values[1];
				if (num < JoystickUnit.MAXIMUMFUNCTIONCOUNT)
				{
					return true;
				}
				if (flag && num >= JoystickUnit.MAXIMUMFUNCTIONCOUNT)
				{
					return true;
				}
				if (!flag && num >= JoystickUnit.MAXIMUMFUNCTIONCOUNT)
				{
					return false;
				}
			}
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
