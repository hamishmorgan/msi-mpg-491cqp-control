using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class TimeConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = (int)value;
		if (num < 10)
		{
			return "0" + num;
		}
		return num.ToString();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
