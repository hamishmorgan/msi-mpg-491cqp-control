using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

public class MacroKeyListHeightConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return (double)value / 2.0 - 100.0;
		}
		catch (Exception)
		{
		}
		return Binding.DoNothing;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
