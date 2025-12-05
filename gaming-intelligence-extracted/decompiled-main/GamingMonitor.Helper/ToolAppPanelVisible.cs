using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace GamingMonitor.Helper;

public class ToolAppPanelVisible : IMultiValueConverter
{
	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		try
		{
			Visibility val = (Visibility)value[0];
			Visibility val2 = (Visibility)value[1];
			if ((int)val == 2 && (int)val2 == 2)
			{
				return (object)(Visibility)2;
			}
		}
		catch
		{
		}
		return (object)(Visibility)0;
	}

	public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
