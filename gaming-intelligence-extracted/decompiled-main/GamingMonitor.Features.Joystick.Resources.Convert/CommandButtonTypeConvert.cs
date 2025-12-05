using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.Features.Joystick.Info;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class CommandButtonTypeConvert : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		int item = 0;
		ObservableCollection<ButtonInfo> item2 = new ObservableCollection<ButtonInfo>();
		try
		{
			item2 = (ObservableCollection<ButtonInfo>)values[0];
			item = System.Convert.ToInt32((string)values[1]);
		}
		catch
		{
		}
		return new Tuple<ObservableCollection<ButtonInfo>, int>(item2, item);
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return null;
	}
}
