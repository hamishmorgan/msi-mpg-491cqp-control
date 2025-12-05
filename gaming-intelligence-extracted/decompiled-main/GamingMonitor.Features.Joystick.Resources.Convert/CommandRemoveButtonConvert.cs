using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.Features.Joystick.Info;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class CommandRemoveButtonConvert : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		int item = 0;
		FunctionInfo item2 = new FunctionInfo();
		try
		{
			item2 = (FunctionInfo)values[0];
			item = (int)values[1];
		}
		catch
		{
		}
		return new Tuple<FunctionInfo, int>(item2, item);
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return null;
	}
}
