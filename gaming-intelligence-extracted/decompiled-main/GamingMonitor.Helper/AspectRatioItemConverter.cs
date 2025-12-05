using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.TabPage.Profile;
using MonitorControlLibrary;

namespace GamingMonitor.Helper;

internal class AspectRatioItemConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			int currentModel = DeviceCoordinator.GetInstance().GetCurrentModel();
			int uARTVersion = DeviceCoordinator.GetInstance().GetUARTVersion();
			List<string> list = GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.AspectRatioItemList((MonitorFactory.ModelType)currentModel, uARTVersion);
			string result = string.Empty;
			int num = (int)value;
			if (num > -1 && num < list.Count)
			{
				result = list[num];
			}
			return result;
		}
		catch
		{
			return Binding.DoNothing;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			int currentModel = DeviceCoordinator.GetInstance().GetCurrentModel();
			int uARTVersion = DeviceCoordinator.GetInstance().GetUARTVersion();
			List<string> list = GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.AspectRatioItemList((MonitorFactory.ModelType)currentModel, uARTVersion);
			string item = (string)value;
			int num = list.FindIndex((string s) => s.ToLowerInvariant().Equals(item.ToLowerInvariant()));
			if (num > -1 && num <= list.Count)
			{
				return num;
			}
			return 0;
		}
		catch
		{
			return Binding.DoNothing;
		}
	}
}
