using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class PositionModeToEnabledConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if ((int)value == 4)
			{
				return true;
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
