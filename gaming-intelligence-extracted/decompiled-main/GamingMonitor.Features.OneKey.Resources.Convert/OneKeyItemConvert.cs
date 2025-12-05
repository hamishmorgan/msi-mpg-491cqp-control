using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Features.OneKey.Resources.Convert;

internal class OneKeyItemConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return ((OneKeyFuncInfo)value).FuncName;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
