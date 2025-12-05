using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class AIMenuScrollMarginConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((int)(Visibility)value == 0)
			{
				return (object)new Thickness(-8.0, 0.0, 0.0, 0.0);
			}
		}
		catch (Exception)
		{
		}
		return (object)new Thickness(0.0, 0.0, 0.0, 0.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
