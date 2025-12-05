using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Features.OneKey.Resources.Convert;

internal class FuncEnabledConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if (((OneKeyFuncInfo)value).EnableWithAdmin)
			{
				return (object)(Visibility)2;
			}
			return (object)(Visibility)0;
		}
		catch (Exception)
		{
			return (object)(Visibility)2;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
