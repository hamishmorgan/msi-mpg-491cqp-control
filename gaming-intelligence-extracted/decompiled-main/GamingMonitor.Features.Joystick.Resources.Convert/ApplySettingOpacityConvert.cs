using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class ApplySettingOpacityConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((bool)value)
		{
			return 0.3;
		}
		return 1;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
