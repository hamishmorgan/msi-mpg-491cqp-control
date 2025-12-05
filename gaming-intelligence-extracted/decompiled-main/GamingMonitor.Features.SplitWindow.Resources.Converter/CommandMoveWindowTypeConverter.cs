using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Features.SplitWindow.Resources.Converter;

internal class CommandMoveWindowTypeConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		return new Tuple<string, string>((string)values[0], (values[1] == null) ? "" : values[1].ToString());
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return null;
	}
}
