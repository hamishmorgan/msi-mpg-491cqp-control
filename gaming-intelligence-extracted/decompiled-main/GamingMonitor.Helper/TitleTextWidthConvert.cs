using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

public class TitleTextWidthConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return (double)value - 104.0;
		}
		catch (Exception)
		{
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
