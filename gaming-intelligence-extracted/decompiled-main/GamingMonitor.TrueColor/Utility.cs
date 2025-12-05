using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using GamingMonitor.Helper;
using MonitorControlLibrary;

namespace GamingMonitor.TrueColor;

internal class Utility
{
	private static List<SupportInfo> supportList = new List<SupportInfo>
	{
		new SupportInfo(MonitorFactory.ModelType.MPG273CQR_QD, DeviceCoordinator.UARTVersionType.PremiumColor_56),
		new SupportInfo(MonitorFactory.ModelType.MPG273CQRX_QD, DeviceCoordinator.UARTVersionType.PremiumColor_56),
		new SupportInfo(MonitorFactory.ModelType.MPG321UR_QD, DeviceCoordinator.UARTVersionType.PremiumColor_56),
		new SupportInfo(MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition, DeviceCoordinator.UARTVersionType.PremiumColor_56),
		new SupportInfo(MonitorFactory.ModelType.MPG321QRF_QD, DeviceCoordinator.UARTVersionType.PremiumColor_56),
		new SupportInfo(MonitorFactory.ModelType.MAG321QR_QD, DeviceCoordinator.UARTVersionType.PremiumColor_56)
	};

	private static string programFiles = Environment.ExpandEnvironmentVariables("%ProgramW6432%");

	private static string installPath = "\\Portrait Displays\\True Color Calibration\\TrueColorCalibration.exe";

	public static bool CheckSupport(MonitorFactory.ModelType model, int uartVersion)
	{
		foreach (SupportInfo support in supportList)
		{
			if (model == support.Model && uartVersion >= (int)support.UARTVersion)
			{
				return true;
			}
		}
		return false;
	}

	private static bool CheckTrueColorInstalled()
	{
		string keyValue = string.Empty;
		try
		{
			if (RegistryUnit.TryGetLMKeyValue(RegistryUnit.path, RegistryUnit.TrueColorInstallKey, out keyValue))
			{
				return Convert.ToBoolean(keyValue);
			}
		}
		catch
		{
		}
		return false;
	}

	public static bool CheckAppInstall()
	{
		if (!CheckTrueColorInstalled() || !File.Exists(programFiles + installPath))
		{
			return false;
		}
		return true;
	}

	public static void SetAppInstalledRegistryKey()
	{
		RegistryUnit.SetMLKeyValue(RegistryUnit.path, RegistryUnit.TrueColorInstallKey, "true");
	}

	public static bool InstallApp()
	{
		try
		{
			Console.WriteLine("Install True Color start " + DateTime.Now);
			using (Process process = new Process())
			{
				process.StartInfo.FileName = AppDomain.CurrentDomain.BaseDirectory + "MSD__MSI_Tue_Color_Calibration_setup.exe";
				process.StartInfo.UseShellExecute = true;
				process.StartInfo.RedirectStandardOutput = false;
				process.StartInfo.RedirectStandardInput = false;
				process.StartInfo.Arguments = "/S";
				process.Start();
				process.WaitForExit();
				_ = process.ExitCode;
			}
			Console.WriteLine("Install True Color end " + DateTime.Now);
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static void LaunchApp()
	{
		using Process process = new Process();
		process.StartInfo.FileName = programFiles + installPath;
		process.Start();
	}

	public static string GetAppPath()
	{
		if (File.Exists(programFiles + installPath))
		{
			return programFiles + installPath;
		}
		return null;
	}
}
