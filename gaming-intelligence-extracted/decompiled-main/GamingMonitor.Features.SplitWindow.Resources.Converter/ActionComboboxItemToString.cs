using System;
using System.Globalization;
using System.Windows.Data;
using SecondScreenLibrary.SplitWindowAction;

namespace GamingMonitor.Features.SplitWindow.Resources.Converter;

internal class ActionComboboxItemToString : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if (value == null)
			{
				return null;
			}
			return (value as ActionInfo).ActionName;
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
