using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using GamingMonitor.UAC;

namespace GamingMonitor.Helper;

internal class UACTypeToBoolConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if ((UACUtility.AppFunction)value == UACUtility.AppFunction.Complete)
			{
				return true;
			}
			return false;
		}
		catch (Exception)
		{
		}
		return (object)(Visibility)2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
