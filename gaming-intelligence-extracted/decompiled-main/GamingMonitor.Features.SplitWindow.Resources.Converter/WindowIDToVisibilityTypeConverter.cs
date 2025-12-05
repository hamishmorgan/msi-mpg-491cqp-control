using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Features.SplitWindow.Resources.Converter;

internal class WindowIDToVisibilityTypeConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			string value2 = value.ToString();
			if (string.IsNullOrEmpty(value2))
			{
				return (object)(Visibility)2;
			}
			if (System.Convert.ToInt32(value2) > 0)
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)(Visibility)value == 0)
		{
			return true;
		}
		return false;
	}
}
