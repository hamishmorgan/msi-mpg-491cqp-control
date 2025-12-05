using System;
using System.Diagnostics;
using System.IO;
using GamingMonitor.Helper;
using GamingMonitor.UAC;

namespace GamingMonitor.Monitor.MysticLight;

internal class Unit
{
	private static string path = AppSetting.SettingFolder ?? "";

	private static string appName = AppSetting.APPFolder + "\\MonitorMysticLight.exe";

	private static string controllerName = AppSetting.APPFolder + "\\MysticLightController.exe";

	private static string LEDRegistryPath = "Software\\MSI\\MonitorMysticLight";

	private static string LEDDeviceCount = "DeviceCount";

	private static string LEDDeviceIndex = "IndexOfDevice";

	private static string LEDMode = "LEDMode";

	private Sender ledSender = Sender.GetInstance();

	private static Unit instance;

	public static Unit GetInstance()
	{
		if (instance == null)
		{
			instance = new Unit();
		}
		return instance;
	}

	public bool CheckAppInstalled()
	{
		if (File.Exists(appName))
		{
			return true;
		}
		return false;
	}

	public void LaunchAppAsCurrentUser(string path)
	{
		try
		{
			ProcessExtensions.RunAsDesktopUser(path);
		}
		catch
		{
		}
	}

	public void LaunchApp()
	{
		try
		{
			IntPtr intPtr = Win32Api.FindWindow(null, "Monitor MysticLight");
			if (intPtr == IntPtr.Zero)
			{
				if (UACUtility.GetInstance().GetCurrentAppStatus() != UACUtility.AppPrivilegeStatus.UserToAdministrator)
				{
					using (Process process = new Process())
					{
						process.StartInfo.FileName = appName;
						process.Start();
						return;
					}
				}
				LaunchAppAsCurrentUser(appName);
			}
			else
			{
				Win32Api.PostMessage(intPtr, 4752, 0, 0);
			}
		}
		catch
		{
		}
	}

	public void CheckMysticLightController()
	{
		if (Win32Api.FindWindow(null, "MSI MysticLight Controller") == IntPtr.Zero)
		{
			using (Process process = new Process())
			{
				process.StartInfo.FileName = controllerName;
				process.Start();
			}
		}
	}

	public string ConvertLEDDeviceNumber()
	{
		_ = string.Empty;
		string empty = string.Empty;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		num = ledSender.GetLEDDeviceCount();
		num2 = ledSender.GetLEDDeviceIndex();
		return string.Concat(str1: Convert.ToByte(ledSender.GetLEDMode()).ToString("X2"), str0: string.Concat(empty + Convert.ToByte(num).ToString("X2"), Convert.ToByte(num2).ToString("X2")));
	}
}
