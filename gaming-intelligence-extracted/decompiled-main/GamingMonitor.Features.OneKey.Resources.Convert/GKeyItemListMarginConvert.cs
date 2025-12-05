using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Features.OneKey.Resources.Convert;

public class GKeyItemListMarginConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((bool)value)
			{
				return (object)new Thickness(0.0, 45.0, 0.0, 0.0);
			}
		}
		catch (Exception)
		{
		}
		return (object)new Thickness(61.0, 45.0, 0.0, 0.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
