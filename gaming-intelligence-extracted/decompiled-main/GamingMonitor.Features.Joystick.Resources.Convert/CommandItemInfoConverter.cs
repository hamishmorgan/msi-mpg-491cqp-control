using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace GamingMonitor.Features.Joystick.Resources.Convert;

internal class CommandItemInfoConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		int num = 0;
		bool flag = false;
		bool flag2 = false;
		try
		{
			ListView val = (ListView)values[0];
			CheckBox val2 = (CheckBox)values[3];
			flag = (bool)values[1];
			flag2 = ((UIElement)val2).IsMouseOver;
			if (flag2 && ((FrameworkElement)val2).Tag != null && flag != (bool)((FrameworkElement)val2).Tag)
			{
				num = (int)values[2];
				((Selector)val).SelectedIndex = num;
			}
			((FrameworkElement)val2).Tag = flag;
		}
		catch
		{
		}
		return new Tuple<bool, bool>(flag, flag2);
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return null;
	}
}
