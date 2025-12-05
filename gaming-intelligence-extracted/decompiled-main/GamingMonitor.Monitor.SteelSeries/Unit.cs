using System;
using System.Diagnostics;
using System.IO;

namespace GamingMonitor.Monitor.SteelSeries;

public class Unit
{
	private string programFiles = Environment.ExpandEnvironmentVariables("%ProgramW6432%");

	private string programFilesX86 = Environment.ExpandEnvironmentVariables("%ProgramFiles(x86)%");

	private string installPath = "\\SteelSeries\\SteelSeries Engine 3\\SteelSeriesEngine3Client.exe";

	private string mysticlightPath = AppSetting.APPFolder + "\\MysticLight\\NuLEDDEMO_Test.exe";

	private string steelseriesGGPath = "\\SteelSeries\\GG\\SteelSeries GG Launcher.lnk";

	private string currentPath = string.Empty;

	public bool CheckAppInstalled()
	{
		if (File.Exists(programFiles + installPath))
		{
			currentPath = programFiles + installPath;
			return true;
		}
		if (File.Exists(programFilesX86 + installPath))
		{
			currentPath = programFilesX86 + installPath;
			return true;
		}
		if (File.Exists(programFiles + steelseriesGGPath))
		{
			currentPath = programFiles + steelseriesGGPath;
			return true;
		}
		return false;
	}

	public void LaunchApp()
	{
		using Process process = new Process();
		process.StartInfo.FileName = currentPath;
		process.Start();
	}
}
