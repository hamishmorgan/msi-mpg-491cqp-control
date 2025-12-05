using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

public class PXPItemEnable : IMultiValueConverter
{
	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			bool flag = (bool)value[0];
			if ((int)value[1] == 1 && flag)
			{
				return true;
			}
			return false;
		}
		catch
		{
		}
		return true;
	}

	public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
