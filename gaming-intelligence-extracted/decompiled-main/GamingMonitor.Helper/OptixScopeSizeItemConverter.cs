using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.TabPage.Profile;
using MonitorControlLibrary;

namespace GamingMonitor.Helper;

internal class OptixScopeSizeItemConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			int currentModel = DeviceCoordinator.GetInstance().GetCurrentModel();
			int uARTVersion = DeviceCoordinator.GetInstance().GetUARTVersion();
			OptixScopeItemConverter.OptixScopeSizeList((MonitorFactory.ModelType)currentModel, uARTVersion);
			_ = string.Empty;
			return OptixScopeItemConverter.ValueConvertToSizeItem((int)value);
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
			OptixScopeItemConverter.OptixScopeSizeList((MonitorFactory.ModelType)currentModel, uARTVersion);
			return OptixScopeItemConverter.SizeItemConvertToValue((string)value);
		}
		catch
		{
			return Binding.DoNothing;
		}
	}
}
