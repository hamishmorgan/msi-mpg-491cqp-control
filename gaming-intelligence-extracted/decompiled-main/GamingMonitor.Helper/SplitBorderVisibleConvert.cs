using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class SplitBorderVisibleConvert : IMultiValueConverter
{
	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			string text = (string)value[0];
			double num = (double)value[1];
			double num2 = 1175.0;
			switch (text)
			{
			case "AIGFSplit":
			case "AISystemSettingSplit":
				if (num * 0.5 < 400.0)
				{
					return (object)(Visibility)2;
				}
				return (object)(Visibility)0;
			case "AINBorder":
				if (num * 0.5 < num2 / 2.0)
				{
					return (object)(Visibility)2;
				}
				return (object)(Visibility)0;
			case "GFSplit1":
			{
				double num4 = num * (1.0 / 3.0);
				if (num < 556.0 || num4 < 280.0)
				{
					return (object)(Visibility)2;
				}
				return (object)(Visibility)0;
			}
			case "ImageSplit1":
			case "SystemSettingSplit":
			{
				double num5 = num * (1.0 / 3.0);
				num5 -= 65.0;
				if (num < 556.0 || num5 < 265.0)
				{
					return (object)(Visibility)2;
				}
				return (object)(Visibility)0;
			}
			case "ImageSplit2":
			{
				double num3 = num * (1.0 / 3.0);
				num3 -= 65.0;
				if (num < 556.0 || num3 < 285.0)
				{
					return (object)(Visibility)2;
				}
				return (object)(Visibility)0;
			}
			default:
				return (object)(Visibility)0;
			}
		}
		catch
		{
		}
		return (object)(Visibility)0;
	}

	public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
