using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class CountToFontColorConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		if ((int)value != 8)
		{
			return (object)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)135, (byte)112, (byte)184));
		}
		return (object)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)213, (byte)39, byte.MaxValue));
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
