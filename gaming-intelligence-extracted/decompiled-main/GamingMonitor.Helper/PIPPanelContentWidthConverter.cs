using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class PIPPanelContentWidthConverter : IMultiValueConverter
{
	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			double num = (double)value[0];
			if (num == 0.0)
			{
				num = 1130.0;
			}
			int num2 = System.Convert.ToInt32((string)value[1]);
			Console.WriteLine("Width:" + num);
			if (num2 != 2)
			{
				return num / 4.0;
			}
			return num * 0.0 - 50.0;
		}
		catch
		{
		}
		return 282;
	}

	public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
