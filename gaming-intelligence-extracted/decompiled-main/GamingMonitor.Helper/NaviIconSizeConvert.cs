using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

public class NaviIconSizeConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if ((double)value < 700.0)
			{
				return 113.0;
			}
			return 188.0;
		}
		catch (Exception)
		{
		}
		return 188.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
