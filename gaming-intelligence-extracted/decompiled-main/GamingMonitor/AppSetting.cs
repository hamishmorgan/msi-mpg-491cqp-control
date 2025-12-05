using System;

namespace GamingMonitor;

public class AppSetting
{
	public static readonly string SettingFolder = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\Gaming Monitor";

	public static readonly string AppDataFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\MSI";

	public static readonly string APPFolder = AppDomain.CurrentDomain.BaseDirectory;

	public static double AppResizeFactor = 1.0;

	private static string firstBootTime = string.Empty;

	private static string barCode = string.Empty;

	public static bool OnStart = false;

	public static int OnStartIndex = -1;

	public static bool OnAutoStart = false;

	public static bool IsMSIProduct = false;

	public static bool WaitToDoRefreshRate = false;

	private static IntPtr windowHwnd = IntPtr.Zero;

	private static bool MonitorChanged = false;

	public static void SetMonitorChange(bool value)
	{
		MonitorChanged = value;
	}

	public static bool GetMonitorChange()
	{
		return MonitorChanged;
	}

	public static void SetWindowHandle(IntPtr hwnd)
	{
		windowHwnd = hwnd;
	}

	public static IntPtr GetWindowHandle()
	{
		return windowHwnd;
	}

	public static void SetBarCode(string EDID)
	{
		barCode = EDID;
	}

	public static string GetBarCode()
	{
		return barCode;
	}

	public static void SetFirstBootTime(string time)
	{
		firstBootTime = time;
	}

	public static string GetFirstBootTime()
	{
		return firstBootTime;
	}
}
