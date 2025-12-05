using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class MainWindowFuncBtnWidthConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if ((double)value < 1512.0)
			{
				return 60.0;
			}
			return 255.0;
		}
		catch (Exception)
		{
			return 255.0;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
