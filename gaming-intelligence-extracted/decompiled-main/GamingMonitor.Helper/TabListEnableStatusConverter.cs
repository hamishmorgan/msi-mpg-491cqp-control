using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class TabListEnableStatusConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = (bool)values[0];
		if ((string)values[1] == "0")
		{
			return true;
		}
		return flag;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
