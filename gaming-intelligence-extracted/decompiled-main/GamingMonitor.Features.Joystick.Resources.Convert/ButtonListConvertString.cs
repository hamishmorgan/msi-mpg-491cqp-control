using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.Features.Joystick.Info;
using JoystickLibrary.JoystickControl.Helper;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class ButtonListConvertString : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = string.Empty;
		try
		{
			ObservableCollection<ButtonInfo> observableCollection = (ObservableCollection<ButtonInfo>)value;
			if (observableCollection.Count > 0)
			{
				text += DeviceHelper.GetXBoxButton(observableCollection[0].ButtonType);
				for (int i = 1; i < observableCollection.Count; i++)
				{
					text += " + ";
					text += DeviceHelper.GetXBoxButton(observableCollection[i].ButtonType);
				}
			}
		}
		catch (Exception)
		{
		}
		return text;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
