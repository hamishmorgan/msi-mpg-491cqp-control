using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;

namespace GamingMonitor;

public class MouseUtilities
{
	private struct Win32Point
	{
		public int X;

		public int Y;
	}

	[DllImport("user32.dll")]
	private static extern bool GetCursorPos(ref Win32Point pt);

	[DllImport("user32.dll")]
	private static extern bool ScreenToClient(IntPtr hwnd, ref Win32Point pt);

	public static Point GetMousePosition(Visual relativeTo)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Win32Point pt = default(Win32Point);
		GetCursorPos(ref pt);
		return relativeTo.PointFromScreen(new Point((double)pt.X, (double)pt.Y));
	}
}
