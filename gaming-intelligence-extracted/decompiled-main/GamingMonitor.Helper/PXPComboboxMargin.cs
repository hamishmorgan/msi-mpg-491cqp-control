using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Helper;

public class PXPComboboxMargin : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			double num = (double)value;
			double num2 = 0.0;
			if (num < 513.0)
			{
				return (object)new Thickness(20.0, 0.0, 50.0, 14.0);
			}
			if (num >= 1130.0)
			{
				return (object)new Thickness(20.0, 0.0, 170.0, 14.0);
			}
			double num3 = (num - 513.0) * num2 + 53.5;
			return (object)new Thickness(20.0, 0.0, num3, 14.0);
		}
		catch (Exception)
		{
		}
		return (object)new Thickness(20.0, 0.0, 180.0, 14.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
