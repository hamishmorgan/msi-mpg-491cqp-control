using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Features.SplitWindow.Resources.Converter;

internal class DeviceNameToBooleanTypeConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		string text = ((values[0] == null) ? string.Empty : values[0].ToString());
		string text2 = ((values[1] == null) ? string.Empty : values[1].ToString());
		if (!string.IsNullOrEmpty(text2) && text2 == text)
		{
			return true;
		}
		return false;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return null;
	}
}
