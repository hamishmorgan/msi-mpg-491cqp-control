using System;
using System.Collections.Generic;

namespace MonitorControlLibrary.Helper;

public class LogHelper
{
	private static string textStore = string.Empty;

	public const int DebugMessage = 5713;

	private static List<string> logList = new List<string>();

	private static string logFold = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\MSI";

	public static void Log(string logMessage)
	{
	}

	public static void WriteFile()
	{
	}

	public static void ConsoleLog(string logMessage)
	{
	}

	public static void WriteLogList()
	{
	}
}
