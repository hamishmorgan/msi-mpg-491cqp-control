using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using GamingMonitor.TabPage;

namespace GamingMonitor.Helper;

internal class ModeItemVisibleConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			PageFactory.ModeType modeType = (PageFactory.ModeType)value;
			if ((uint)(modeType - 12) <= 2u)
			{
				return (object)(Visibility)2;
			}
			return (object)(Visibility)0;
		}
		catch (Exception)
		{
		}
		return (object)(Visibility)0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
