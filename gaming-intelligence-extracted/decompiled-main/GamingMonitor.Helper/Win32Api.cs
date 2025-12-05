using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GamingMonitor.Helper;

internal class Win32Api
{
	public enum KeyModifiers
	{
		None = 0,
		MOD_ALT = 1,
		MOD_CONTROL = 2,
		MOD_SHIFT = 4,
		MOD_WIN = 8
	}

	private const int SWP_NOACTIVATE = 16;

	public const int ASFW_ANY = -1;

	public const uint SPI_GETFOREGROUNDLOCKTIMEOUT = 8192u;

	public const uint SPI_SETFOREGROUNDLOCKTIMEOUT = 8193u;

	public const uint SPIF_SENDWININICHANGE = 2u;

	public const uint SPIF_UPDATEINIFILE = 1u;

	public const int SWP_NOSIZE = 1;

	public const int SWP_NOMOVE = 2;

	public const int SWP_SHOWWINDOW = 64;

	public const int WS_EX_TOPMOST = 8;

	public const int HWND_BOTTOM = 1;

	public const int HWND_TOP = 0;

	public const int ShowWindowMsg = 4752;

	private const int MouseEvent_Move = 1;

	private const int HWND_BROADCAST = 65535;

	private int HWND_TOPMOST = -1;

	private int HWND_NOTOPMOST = -2;

	private const int SC_MONITORPOWER = 61808;

	private const int WM_SYSCOMMAND = 274;

	private const int MONITOR_ON = -1;

	private const int MONITOR_OFF = 2;

	private const int MONITOR_STANBY = 1;

	public const int WM_HOTKEY = 786;

	private const uint WS_MINIMIZE = 536870912u;

	private const uint SW_SHOW = 5u;

	private const uint SW_MINIMIZE = 6u;

	private const uint SW_RESTORE = 9u;

	private const int GWL_STYLE = -16;

	[DllImport("kernel32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool AllocConsole();

	[DllImport("kernel32.dll")]
	private static extern IntPtr GetConsoleWindow();

	[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
	private static extern bool FreeConsole();

	[DllImport("user32.dll")]
	public static extern bool AllowSetForegroundWindow(int dwProcessId);

	[DllImport("user32.dll")]
	public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, ref uint pvParam, uint fWinIni);

	[DllImport("user32.dll")]
	public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

	[DllImport("kernel32.dll")]
	public static extern uint GetCurrentThreadId();

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("User32.dll")]
	private static extern bool SetForegroundWindow(IntPtr hWnd);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	[DllImport("User32.dll")]
	public static extern int SetWindowPos(IntPtr hWnd, int hWndInsertAfter, int x, int y, int Width, int Height, int flags);

	[DllImport("User32.dll")]
	public static extern int PostMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vlc);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

	[DllImport("user32.dll")]
	private static extern void mouse_event(int dwDlags, int dx, int dy, int dwData, UIntPtr dwExtraInfo);

	[DllImport("user32.dll")]
	private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr hWnd, uint nCmdShow);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool BringWindowToTop(IntPtr hWnd);

	public static void FocusWindow(IntPtr focusOnWindowHandle)
	{
		if (((ulong)GetWindowLong(focusOnWindowHandle, -16) & 0x20000000uL) == 536870912)
		{
			ShowWindow(focusOnWindowHandle, 9u);
		}
		uint lpdwProcessId = 0u;
		uint windowThreadProcessId = GetWindowThreadProcessId(GetForegroundWindow(), out lpdwProcessId);
		uint currentThreadId = GetCurrentThreadId();
		if (windowThreadProcessId != currentThreadId)
		{
			AttachThreadInput(windowThreadProcessId, currentThreadId, fAttach: true);
			BringWindowToTop(focusOnWindowHandle);
			ShowWindow(focusOnWindowHandle, 5u);
			AttachThreadInput(windowThreadProcessId, currentThreadId, fAttach: false);
		}
		else
		{
			BringWindowToTop(focusOnWindowHandle);
			ShowWindow(focusOnWindowHandle, 5u);
		}
	}

	public static void SetForegroundWindowInternal(IntPtr hWnd)
	{
		try
		{
			IntPtr foregroundWindow = GetForegroundWindow();
			uint lpdwProcessId = 0u;
			uint currentThreadId = GetCurrentThreadId();
			uint windowThreadProcessId = GetWindowThreadProcessId(foregroundWindow, out lpdwProcessId);
			if (currentThreadId != windowThreadProcessId)
			{
				AttachThreadInput(currentThreadId, windowThreadProcessId, fAttach: true);
				AllowSetForegroundWindow(-1);
			}
			SetForegroundWindow(hWnd);
			if (currentThreadId != windowThreadProcessId)
			{
				AttachThreadInput(currentThreadId, windowThreadProcessId, fAttach: false);
			}
		}
		catch
		{
		}
	}

	public static ImageSource IconToImageSource(Icon icon)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		return (ImageSource)(object)Imaging.CreateBitmapSourceFromHIcon(icon.Handle, new Int32Rect(0, 0, icon.Width, icon.Height), BitmapSizeOptions.FromEmptyOptions());
	}

	public static void CloseMonitor()
	{
		SendMessage(MainWindow.handle, 274u, (IntPtr)61808, (IntPtr)2);
	}

	public static void OpenMonitor()
	{
		try
		{
			wake();
		}
		catch (Exception)
		{
		}
	}

	public static void PrepareSetForeground(IntPtr window)
	{
		AllocConsole();
		SetWindowPos(GetConsoleWindow(), 0, 0, 0, 0, 0, 16);
		FreeConsole();
	}

	private static void wake()
	{
		SetForegroundWindow(MainWindow.handle);
		Thread.Sleep(200);
		mouse_event(1, 0, 100, 0, UIntPtr.Zero);
		Thread.Sleep(500);
		mouse_event(1, 0, -100, 0, UIntPtr.Zero);
	}
}
