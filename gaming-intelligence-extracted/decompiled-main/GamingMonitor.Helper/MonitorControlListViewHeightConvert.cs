using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class MonitorControlListViewHeightConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			double num = (double)value - 110.0;
			if (num < 0.0)
			{
				num = 0.0;
			}
			return num;
		}
		catch (Exception)
		{
			return 666.0;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
