using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class ScreenDetectionStartingInConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			new List<string> { "50 Sec", "100 Sec" };
			if (!(value is int num) || num == 0 || num != 1)
			{
				return "50 Sec";
			}
			return "100 Sec";
		}
		catch
		{
			return Binding.DoNothing;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			string text = (string)value;
			if (text == "50 Sec" || !(text == "100 Sec"))
			{
				return 0;
			}
			return 1;
		}
		catch
		{
			return Binding.DoNothing;
		}
	}
}
