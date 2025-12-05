using System;
using System.Runtime.InteropServices;

namespace GamingMonitor.Helper;

internal class WtsAPI
{
	public const int NOTIFY_FOR_THIS_SESSION = 0;

	public const int NOTIFY_FOR_ALL_SESSIONS = 1;

	public const int WM_WTSSESSION_CHANGE = 689;

	public const int WTS_CONSOLE_CONNECT = 1;

	public const int WTS_CONSOLE_DISCONNECT = 2;

	public const int WTS_REMOTE_CONNECT = 3;

	public const int WTS_REMOTE_DISCONNECT = 4;

	public const int WTS_SESSION_LOGON = 5;

	public const int WTS_SESSION_LOGOFF = 6;

	public const int WTS_SESSION_LOCK = 7;

	public const int WTS_SESSION_UNLOCK = 8;

	public const int WTS_SESSION_REMOTE_CONTROL = 9;

	public const int WM_DROPFILES = 563;

	[DllImport("WtsApi32.dll")]
	public static extern bool WTSRegisterSessionNotification(IntPtr hWnd, [MarshalAs(UnmanagedType.U4)] int dwFlags);

	[DllImport("WtsApi32.dll")]
	public static extern bool WTSUnRegisterSessionNotification(IntPtr hWnd);
}
