using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.TabPage.Control.AIMenu;

namespace GamingMonitor.Helper;

internal class AIMenuInfoConvertName : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return ((AIMenuAppInfo)value).FileName;
		}
		catch (Exception)
		{
			return "Link App";
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
