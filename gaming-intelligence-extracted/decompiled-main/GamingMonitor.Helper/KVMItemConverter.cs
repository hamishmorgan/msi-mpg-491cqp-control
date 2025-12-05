using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.TabPage.Profile;
using MonitorControlLibrary;

namespace GamingMonitor.Helper;

internal class KVMItemConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			int currentModel = DeviceCoordinator.GetInstance().GetCurrentModel();
			List<string> list = GamingMonitor.TabPage.Profile.KVMItemConverter.KVMItemList((MonitorFactory.ModelType)currentModel);
			string result = string.Empty;
			if (GamingMonitor.TabPage.Profile.KVMItemConverter.CheckModelHasToConvert((MonitorFactory.ModelType)currentModel))
			{
				result = GamingMonitor.TabPage.Profile.KVMItemConverter.ValueConvertToItem((int)value);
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
			List<string> list = GamingMonitor.TabPage.Profile.KVMItemConverter.KVMItemList((MonitorFactory.ModelType)currentModel);
			if (GamingMonitor.TabPage.Profile.KVMItemConverter.CheckModelHasToConvert((MonitorFactory.ModelType)currentModel))
			{
				return GamingMonitor.TabPage.Profile.KVMItemConverter.ItemConvertToValue((string)value);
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
