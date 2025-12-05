using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.FirmwareUpdate.Resource.Convert;

public class FWIntroHeightConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return (double)value / 4.0 * 3.0 - 133.0;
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
