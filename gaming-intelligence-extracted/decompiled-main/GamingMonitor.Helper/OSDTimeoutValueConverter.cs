using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class OSDTimeoutValueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return (int)value switch
			{
				10 => 1, 
				15 => 2, 
				20 => 3, 
				25 => 4, 
				30 => 5, 
				_ => 0, 
			};
		}
		catch
		{
			return 0;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return (int)value switch
			{
				1 => 10, 
				2 => 15, 
				3 => 20, 
				4 => 25, 
				5 => 30, 
				_ => 5, 
			};
		}
		catch
		{
			return 5;
		}
	}
}
