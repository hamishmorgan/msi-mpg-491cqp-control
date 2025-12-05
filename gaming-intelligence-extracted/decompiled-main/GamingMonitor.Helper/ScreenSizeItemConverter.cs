using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.TabPage.Profile;
using MonitorControlLibrary;

namespace GamingMonitor.Helper;

internal class ScreenSizeItemConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)DeviceCoordinator.GetInstance().GetCurrentModel();
			int uARTVersion = DeviceCoordinator.GetInstance().GetUARTVersion();
			List<string> list = GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.ScreenSizeItemList(currentModel, uARTVersion);
			string result = string.Empty;
			if (GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.CheckModelHasToConvert(currentModel, uARTVersion))
			{
				result = GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.ValueConvertToItem((int)value, currentModel);
			}
			else
			{
				int num = (int)value;
				if (num > -1 && num < list.Count)
				{
					result = list[num];
				}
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
			List<string> list = GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.ScreenSizeItemList((MonitorFactory.ModelType)currentModel, uARTVersion);
			if (GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.CheckModelHasToConvert((MonitorFactory.ModelType)currentModel, uARTVersion))
			{
				return GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.ItemConvertToValue((string)value);
			}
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
