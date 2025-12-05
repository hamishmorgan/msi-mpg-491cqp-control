using System;
using System.Globalization;
using System.Windows.Data;
using SecondScreenLibrary;

namespace GamingMonitor.Features.SplitWindow.Resources.Converter;

internal class ItemToActionDeviceName : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if (value is DeviceInfo deviceInfo)
			{
				return deviceInfo.FriendlyName;
			}
		}
		catch
		{
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
