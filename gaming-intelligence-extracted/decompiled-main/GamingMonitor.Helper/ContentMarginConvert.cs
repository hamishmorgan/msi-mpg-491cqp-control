using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class ContentMarginConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((int)(Visibility)value == 2)
			{
				return (object)new Thickness(20.0, 30.0, 0.0, 10.0);
			}
		}
		catch (Exception)
		{
		}
		return (object)new Thickness(30.0, 0.0, 0.0, 0.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
