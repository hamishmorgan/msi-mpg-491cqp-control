using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.Features.Joystick.Info;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class ListItemToSourceConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		ObservableCollection<ButtonInfo> result = new ObservableCollection<ButtonInfo>();
		try
		{
			result = ((FunctionInfo)value).Hotkey;
		}
		catch
		{
		}
		return result;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
