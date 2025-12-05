using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.Features.Joystick.Info;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class ButtonStatusConvert : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		int num = 0;
		try
		{
			ObservableCollection<ButtonInfo> obj = (ObservableCollection<ButtonInfo>)values[0];
			num = System.Convert.ToInt32((string)values[1]);
			foreach (ButtonInfo item in obj)
			{
				if (item.ButtonType == num)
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
