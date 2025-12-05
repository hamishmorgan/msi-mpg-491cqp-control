using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.Helper;

internal class KVMSettingSelectConvert : IMultiValueConverter
{
	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			int num = System.Convert.ToInt32((string)value[0]);
			ProfileInfo obj = (ProfileInfo)value[1];
			int cmdValue = obj.Global.KVM.CmdValue;
			Console.WriteLine("KVM:" + cmdValue);
			foreach (BaseCmd kVMSettingCommand in obj.Global.GetKVMSettingCommands())
			{
				if (kVMSettingCommand.CmdType == (CommandType)num && kVMSettingCommand.CmdValue == cmdValue)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
