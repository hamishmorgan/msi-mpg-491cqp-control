using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

public class NaviKeyPanelHeightConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if ((double)value < 700.0)
			{
				return 180.0;
			}
			return 263.0;
		}
		catch (Exception)
		{
		}
		return 263.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
