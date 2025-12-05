using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

namespace GamingMonitor.Helper;

internal class BmpHelper
{
	private BmpHelper()
	{
	}

	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(IntPtr hObject);

	public static BitmapSource CreateBitmapSourceFromBitmap(Bitmap bitmap)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		IntPtr hbitmap = bitmap.GetHbitmap();
		try
		{
			return Imaging.CreateBitmapSourceFromHBitmap(hbitmap, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
		}
		finally
		{
			DeleteObject(hbitmap);
		}
	}
}
