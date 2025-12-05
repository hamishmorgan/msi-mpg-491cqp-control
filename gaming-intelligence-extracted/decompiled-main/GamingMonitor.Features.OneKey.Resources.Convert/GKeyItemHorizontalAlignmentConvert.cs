using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Features.OneKey.Resources.Convert;

public class GKeyItemHorizontalAlignmentConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if ((bool)value)
			{
				return (object)(HorizontalAlignment)1;
			}
		}
		catch (Exception)
		{
		}
		return (object)(HorizontalAlignment)0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
