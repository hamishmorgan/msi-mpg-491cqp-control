using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace MonitorControlLibrary.Helper;

public class MonitorDeviceHelper
{
	private static MonitorDevice HidDev = new MonitorDevice();

	public static bool FindDevice(string vid, string pid)
	{
		return HidDev.FindDevice(vid, pid);
	}

	public static List<string> GetDevicePathList()
	{
		return HidDev.GetPathList();
	}

	public static bool IsDeviceChanged(ref IntPtr msg)
	{
		bool result = false;
		int num = (int)msg;
		if (num == 32768 || num == 32772)
		{
			return true;
		}
		return result;
	}

	public static void RegisterHidNotification(IntPtr hwnd)
	{
		NativeMethod.DEV_BROADCAST_DEVICEINTERFACE dEV_BROADCAST_DEVICEINTERFACE = new NativeMethod.DEV_BROADCAST_DEVICEINTERFACE();
		int cb = (dEV_BROADCAST_DEVICEINTERFACE.dbcc_size = Marshal.SizeOf(dEV_BROADCAST_DEVICEINTERFACE));
		dEV_BROADCAST_DEVICEINTERFACE.dbcc_devicetype = 5;
		dEV_BROADCAST_DEVICEINTERFACE.dbcc_reserved = 0;
		dEV_BROADCAST_DEVICEINTERFACE.dbcc_classguid = NativeMethod.GUID_DEVINTERFACE_HID;
		dEV_BROADCAST_DEVICEINTERFACE.dbcc_name = 0;
		IntPtr intPtr = Marshal.AllocHGlobal(cb);
		Marshal.StructureToPtr(dEV_BROADCAST_DEVICEINTERFACE, intPtr, fDeleteOld: true);
		NativeMethod.RegisterDeviceNotification(hwnd, intPtr, 0);
	}

	public static void UnregisterHidNotification(IntPtr hwnd)
	{
		NativeMethod.UnregisterDeviceNotification(hwnd);
	}
}
