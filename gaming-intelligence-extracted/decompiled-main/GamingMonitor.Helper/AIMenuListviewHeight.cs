using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class AIMenuListviewHeight : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			double num = (double)value - 249.0;
			if (num < 0.0)
			{
				num = 0.0;
			}
			return num;
		}
		catch (Exception)
		{
			return 533.0;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
