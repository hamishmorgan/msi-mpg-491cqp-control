using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using GamingMonitor.Helper;
using GamingMonitor.Message;
using MonitorControlLibrary;

namespace GamingMonitor.Monitor;

internal class SmartRGBUtil
{
	public delegate void dlg_GetLocationDone(bool result);

	private static List<MonitorFactory.ModelType> supportList = new List<MonitorFactory.ModelType>
	{
		MonitorFactory.ModelType.MPG341CQR,
		MonitorFactory.ModelType.MPG341CQRV
	};

	public event dlg_GetLocationDone OnGetLocationDone;

	public static bool CheckSupport(MonitorFactory.ModelType model)
	{
		foreach (MonitorFactory.ModelType support in supportList)
		{
			if (model == support)
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateLocation()
	{
		int result = 0;
		new Task(delegate
		{
			try
			{
				using Process process = new Process();
				process.StartInfo.FileName = "C:\\Program Files\\GamingIntelligence\\LocationTool.exe";
				process.StartInfo.CreateNoWindow = true;
				process.StartInfo.UseShellExecute = false;
				process.Start();
				process.WaitForExit();
				result = process.ExitCode;
				if (result == 1)
				{
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
					{
						GamingMonitor.Message.MsgSender.SendUpdateSmartRGBLocMsg();
					});
				}
				else
				{
					string keyValue = string.Empty;
					RegistryUnit.TryGetLMKeyValue(RegistryUnit.path, RegistryUnit.locationkeyName, out keyValue);
					if (string.IsNullOrEmpty(keyValue))
					{
						result = 0;
						ShowLocationPage();
					}
				}
			}
			catch
			{
			}
			if (this.OnGetLocationDone != null)
			{
				this.OnGetLocationDone(Convert.ToBoolean(result));
			}
		}).Start();
	}

	public static void ShowLocationPage()
	{
		try
		{
			using Process process = new Process();
			process.StartInfo.FileName = "ms-settings:privacy-location";
			process.Start();
		}
		catch
		{
		}
	}

	public void ChangeSmartRGBType(int type)
	{
		RegistryUnit.SetMLKeyValue(RegistryUnit.path, RegistryUnit.SmartRGBTypeKey, type.ToString());
		GamingMonitor.Message.MsgSender.SendSwitchRGBTypeMsg(type, 0);
	}

	public void EnableSmartRGB(bool enabled)
	{
		RegistryUnit.SetMLKeyValue(RegistryUnit.path, RegistryUnit.SmartRGBEnabled, enabled.ToString());
		GamingMonitor.Message.MsgSender.SendEnableSmartRGBMsg(Convert.ToInt32(enabled), 0);
	}

	public int GetRGBType()
	{
		string keyValue = string.Empty;
		RegistryUnit.TryGetLMKeyValue(RegistryUnit.path, RegistryUnit.SmartRGBTypeKey, out keyValue);
		if (!string.IsNullOrEmpty(keyValue))
		{
			return Convert.ToInt32(keyValue);
		}
		return 0;
	}
}
