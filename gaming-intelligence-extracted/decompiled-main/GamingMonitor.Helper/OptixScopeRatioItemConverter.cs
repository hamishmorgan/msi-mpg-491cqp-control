using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.TabPage.Profile;
using MonitorControlLibrary;

namespace GamingMonitor.Helper;

internal class OptixScopeRatioItemConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)DeviceCoordinator.GetInstance().GetCurrentModel();
			int uARTVersion = DeviceCoordinator.GetInstance().GetUARTVersion();
			OptixScopeItemConverter.OptixScopeRatioList(currentModel, uARTVersion);
			_ = string.Empty;
			return OptixScopeItemConverter.ValueConvertToRatioItem((int)value, currentModel, uARTVersion);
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
			OptixScopeItemConverter.OptixScopeRatioList((MonitorFactory.ModelType)currentModel, uARTVersion);
			return OptixScopeItemConverter.RatioItemConvertToValue((string)value);
		}
		catch
		{
			return Binding.DoNothing;
		}
	}
}
