using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class CrosshairConvert : IMultiValueConverter
{
	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if (((string)value[0]).Equals(((int)value[1]).ToString()))
			{
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
