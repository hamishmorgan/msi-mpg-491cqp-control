using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using GamingMonitor.UAC;

namespace GamingMonitor.Message;

public class MsgSender
{
	public enum ToolMsg
	{
		DisplaySwitch = 1,
		OnScreenKeyBoard
	}

	public const int MonitorSelfEventMsg = 4759;

	public const int MonitorMsg = 4760;

	public const int MonitorChangeMsg = 4761;

	public const int MonitorToolMsg = 4864;

	public const string GamingMonitorName = "Gaming Intelligence";

	public const int ServerReady = 1;

	public const int ClientReady = 2;

	public static string WinDetectorName = AppSetting.APPFolder + "WindowDetector.exe";

	public const string WinDetectorTitle = "WinDetector";

	private const int WM_NCDESTROY = 130;

	private const string SWinDetectorTitle = "SWinDetector";

	public static string SWinDetectorName = AppSetting.APPFolder + "MonitorMicroKeyDetector.exe";

	public const int ProcessPathMsg = 4758;

	public const int BtnDetectMsg = 4865;

	public const int ChangeIndexMsg = 4757;

	public const int ChangeSmartRGBTypeMsg = 4756;

	public const int EnableSmartRGBMsg = 4755;

	public const int UpdateSmartRGBLocMsg = 4754;

	public const int UACCloseMsg = 4753;

	private const string WeatherDetectorTitle = "WeatherDetector";

	public static string WeatherDetectorName = AppSetting.APPFolder + "WeatherDetector.exe";

	[DllImport("User32.dll")]
	private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	[DllImport("User32.dll")]
	private static extern int PostMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

	public static void SendPanelProtectMsg(int msg, int devIndex)
	{
		try
		{
			IntPtr hWnd = FindWindow(null, "SWinDetector");
			if (!hWnd.Equals((object?)(nint)IntPtr.Zero))
			{
				PostMessage(hWnd, msg, devIndex, 0);
			}
		}
		catch
		{
		}
	}

	public static void SendUACCloseMsg(string winTitle)
	{
		IntPtr hWnd = FindWindow(null, winTitle);
		if (!hWnd.Equals((object?)(nint)IntPtr.Zero))
		{
			PostMessage(hWnd, 4753, 0, 0);
		}
	}

	public static void SendUpdateSmartRGBLocMsg()
	{
		IntPtr hWnd = FindWindow(null, "WeatherDetector");
		if (!hWnd.Equals((object?)(nint)IntPtr.Zero))
		{
			PostMessage(hWnd, 4754, 0, 0);
		}
	}

	public static void SendSwitchRGBTypeMsg(int wParam, int lParam)
	{
		IntPtr hWnd = FindWindow(null, "WeatherDetector");
		if (!hWnd.Equals((object?)(nint)IntPtr.Zero))
		{
			PostMessage(hWnd, 4756, wParam, lParam);
		}
	}

	public static void SendEnableSmartRGBMsg(int wParam, int lParam)
	{
		IntPtr hWnd = FindWindow(null, "WeatherDetector");
		if (!hWnd.Equals((object?)(nint)IntPtr.Zero))
		{
			PostMessage(hWnd, 4755, wParam, lParam);
		}
	}

	public static void SendSwitchMonitorMsg(int wParam, int lParam)
	{
		IntPtr hWnd = FindWindow(null, "SWinDetector");
		if (!hWnd.Equals((object?)(nint)IntPtr.Zero))
		{
			PostMessage(hWnd, 4757, wParam, lParam);
		}
	}

	public static void SendToSelfMsg(int wParam, int lParam)
	{
		IntPtr hWnd = FindWindow(null, "Gaming Intelligence");
		if (!hWnd.Equals((object?)(nint)IntPtr.Zero))
		{
			PostMessage(hWnd, 4759, wParam, lParam);
		}
	}

	public static void SendToolMsg(int wParam, int lParam)
	{
		IntPtr hWnd = FindWindow(null, "WinDetector");
		if (!hWnd.Equals((object?)(nint)IntPtr.Zero))
		{
			PostMessage(hWnd, 4864, wParam, lParam);
		}
	}

	public static void Send(int value)
	{
		IntPtr hWnd = FindWindow(null, "WinDetector");
		if (!hWnd.Equals((object?)(nint)IntPtr.Zero))
		{
			PostMessage(hWnd, 4760, value, 0);
		}
	}

	public static void LaunchProcess(string filepath)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo();
		processStartInfo.UseShellExecute = false;
		processStartInfo.CreateNoWindow = false;
		processStartInfo.WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory;
		processStartInfo.FileName = filepath;
		try
		{
			using (Process.Start(processStartInfo))
			{
			}
		}
		catch
		{
		}
	}

	public static void LaunchValveKeyValueParser()
	{
		try
		{
			new Task(delegate
			{
				Process process = new Process();
				process.StartInfo = new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "ValveKeyValueParser.exe")
				{
					UseShellExecute = false,
					RedirectStandardError = true
				};
				process.Start();
			}).Start();
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	public static void LaunchWinDetector()
	{
		try
		{
			if (FindWindow(null, "WinDetector").Equals((object?)(nint)IntPtr.Zero))
			{
				Process.Start(WinDetectorName);
			}
			else
			{
				Send(2);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (FindWindow(null, "SWinDetector").Equals((object?)(nint)IntPtr.Zero))
			{
				Process.Start(SWinDetectorName);
			}
			else
			{
				Send(2);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			if (UACUtility.GetInstance().GetCurrentFuncStatus() == UACUtility.AppFunction.Complete && FindWindow(null, "WeatherDetector").Equals((object?)(nint)IntPtr.Zero))
			{
				Process.Start(WeatherDetectorName);
			}
		}
		catch (Exception)
		{
		}
	}

	public static bool FindDetector()
	{
		if (!FindWindow(null, "WinDetector").Equals((object?)(nint)IntPtr.Zero))
		{
			return true;
		}
		return false;
	}

	public static bool CheckWindowExistToClose(string windowName)
	{
		IntPtr hWnd = FindWindow(null, windowName);
		if (!hWnd.Equals((object?)(nint)IntPtr.Zero))
		{
			PostMessage(hWnd, 130, 0, 0);
			return true;
		}
		return false;
	}
}
