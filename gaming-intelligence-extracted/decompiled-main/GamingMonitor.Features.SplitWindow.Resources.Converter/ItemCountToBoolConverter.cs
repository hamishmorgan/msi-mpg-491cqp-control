using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Data;
using SecondScreenLibrary.SplitWindowAction;

namespace GamingMonitor.Features.SplitWindow.Resources.Converter;

internal class ItemCountToBoolConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (((ObservableCollection<ActionInfo>)value).Count > 0)
		{
			return true;
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
