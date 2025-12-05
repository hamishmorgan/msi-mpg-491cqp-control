using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class PXPContextWidthConvert : IMultiValueConverter
{
	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = 0.0;
		try
		{
			double num2 = (double)value[0];
			double num3 = (double)value[1];
			num = num2 / 2.0;
			if (num2 <= num3)
			{
				num = num2;
			}
		}
		catch
		{
		}
		return num;
	}

	public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
