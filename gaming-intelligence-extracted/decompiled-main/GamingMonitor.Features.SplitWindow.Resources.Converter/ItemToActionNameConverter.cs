using System;
using System.Globalization;
using System.Windows.Data;
using SecondScreenLibrary.SplitWindowAction;

namespace GamingMonitor.Features.SplitWindow.Resources.Converter;

internal class ItemToActionNameConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if (value is ActionInfo actionInfo)
			{
				return actionInfo.ActionName;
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
