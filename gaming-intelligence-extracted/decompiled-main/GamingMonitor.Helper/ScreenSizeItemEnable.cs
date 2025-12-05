using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

public class ScreenSizeItemEnable : IMultiValueConverter
{
	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			string text = (string)value[0];
			bool flag = (bool)value[1];
			bool flag2 = (bool)value[2];
			bool flag3 = (bool)value[3];
			bool flag4 = (bool)value[4];
			if (text.Equals("1:1") || text.Equals("1:1 (by pixel)"))
			{
				return flag;
			}
			if (text.Equals("16:10"))
			{
				return flag2;
			}
			if (text.Equals("24.5\"") || text.Equals("24.5\" (by size)"))
			{
				return flag3;
			}
			if (text.Equals("27\""))
			{
				return flag4;
			}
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
