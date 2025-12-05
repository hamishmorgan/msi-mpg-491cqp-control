using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class ProfileBtnConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = System.Convert.ToInt32((string)value);
		if (num >= 0 && num < 5)
		{
			return true;
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
