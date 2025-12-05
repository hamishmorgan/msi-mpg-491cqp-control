using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class PIPPBPSwitchConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((int)value == 0)
		{
			return false;
		}
		return true;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
