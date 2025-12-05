using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.Helper;

internal class ResolutionItemConvert : IMultiValueConverter
{
	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)DeviceCoordinator.GetInstance().GetCurrentModel();
		int uARTVersion = DeviceCoordinator.GetInstance().GetUARTVersion();
		if (GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.CheckSupportResolutionType(currentModel, uARTVersion))
		{
			try
			{
				BaseCmd baseCmd = (BaseCmd)value[0];
				int num = (int)value[1];
				int num2 = (int)value[2];
				_ = (int)value[3];
				string text = (string)value[4];
				int num3 = (int)value[5];
				int num4 = (int)value[6];
				if (num == 1 && (text.Equals("16:10") || text.Equals("1:1") || text.Equals("24.5\"") || text.Equals("27\"")))
				{
					return false;
				}
				if ((num2 == 1 || num3 == 1) && text.Equals("16:10"))
				{
					return false;
				}
				if (text.Equals("1:1") && !baseCmd.Enabled)
				{
					return false;
				}
				if (currentModel == MonitorFactory.ModelType.MPG274URDFWE16M && num4 == 320 && baseCmd.CmdValue == 8 && text.Equals("24.5\""))
				{
					return false;
				}
			}
			catch
			{
			}
		}
		return true;
	}

	public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
