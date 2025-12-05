using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using GamingMonitor.Features.Joystick.Info;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class ButtonCountToVisibleConvert : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			ObservableCollection<ButtonInfo> observableCollection = (ObservableCollection<ButtonInfo>)values[0];
			string text = (string)values[1];
			if (observableCollection != null)
			{
				int count = observableCollection.Count;
				if (text == "1" && count > 1)
				{
					return (object)(Visibility)0;
				}
				if (text == "2" && count > 2)
				{
					return (object)(Visibility)0;
				}
				if (text == "3" && count > 3)
				{
					return (object)(Visibility)0;
				}
			}
		}
		catch
		{
		}
		return (object)(Visibility)2;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return null;
	}
}
