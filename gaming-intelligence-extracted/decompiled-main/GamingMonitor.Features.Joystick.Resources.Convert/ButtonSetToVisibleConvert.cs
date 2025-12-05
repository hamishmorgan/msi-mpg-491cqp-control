using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using GamingMonitor.Features.Joystick.Info;
using JoystickLibrary.JoystickControl.Helper;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class ButtonSetToVisibleConvert : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		DeviceHelper.ButtonType buttonType = DeviceHelper.ButtonType.None;
		try
		{
			string value = (string)values[0];
			ObservableCollection<ButtonInfo> observableCollection = (ObservableCollection<ButtonInfo>)values[1];
			int num = System.Convert.ToInt32(value);
			if (observableCollection.Count > num)
			{
				buttonType = DeviceHelper.GetButtonType(observableCollection[num].ButtonType);
			}
		}
		catch
		{
		}
		if (buttonType == DeviceHelper.ButtonType.None)
		{
			return (object)(Visibility)2;
		}
		return (object)(Visibility)0;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return null;
	}
}
