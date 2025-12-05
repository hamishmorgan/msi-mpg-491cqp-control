using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class KVMSettingVisibleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			int num = (int)value;
			if (num > 0 && num < 3)
			{
				return (object)(Visibility)0;
			}
		}
		catch
		{
		}
		return (object)(Visibility)2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
