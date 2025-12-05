using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using SecondScreenLibrary;

namespace GamingMonitor.Features.SplitWindow.Resources.Converter;

internal class CommandApplyBoundsTypeConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		List<WindowInfo> item = new List<WindowInfo>();
		try
		{
			item = ((IList)values[1]).Cast<WindowInfo>().ToList();
		}
		catch
		{
		}
		return new Tuple<string, List<WindowInfo>>((string)values[0], item);
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return null;
	}
}
