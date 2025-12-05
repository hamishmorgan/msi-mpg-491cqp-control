using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class PIPPBPCheckedConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = (int)value;
		if (num > 2)
		{
			return 2;
		}
		return num;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
