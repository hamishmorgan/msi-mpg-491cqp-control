using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Features.OneKey.Resources.Convert;

internal class CrosshairSelecedtIndexConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = (int)value;
		if (num > 0)
		{
			return num - 1;
		}
		return num;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (int)value + 1;
	}
}
