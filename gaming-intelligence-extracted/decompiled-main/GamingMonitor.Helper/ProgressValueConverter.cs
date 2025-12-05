using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class ProgressValueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return value.ToString() + "%";
		}
		catch (Exception)
		{
		}
		return "";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
