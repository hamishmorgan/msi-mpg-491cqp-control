using System;
using System.Runtime.InteropServices;

namespace MonitorControlLibrary.Helper;

public class NativeMethod
{
	[StructLayout(LayoutKind.Sequential)]
	public class DEV_BROADCAST_DEVICEINTERFACE
	{
		public int dbcc_size;

		public int dbcc_devicetype;

		public int dbcc_reserved;

		public Guid dbcc_classguid;

		public short dbcc_name;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct DeviceInterfaceData
	{
		public int Size;

		public Guid InterfaceClassGuid;

		public int Flags;

		public UIntPtr Reserved;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct DeviceInterfaceDetailData
	{
		public int Size;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string DevicePath;
	}

	public const int WM_DEVICECHANGE = 537;

	public const int DBT_DEVICEARRIVAL = 32768;

	public const int DBT_DEVICEREMOVECOMPLETE = 32772;

	public const int DEVICE_NOTIFY_WINDOW_HANDLE = 0;

	public const int DEVICE_NOTIFY_SERVICE_HANDLE = 1;

	public const int DBT_DEVTYP_DEVICEINTERFACE = 5;

	public static Guid GUID_DEVINTERFACE_HID = new Guid("4D1E55B2-F16F-11CF-88CB-001111000030");

	public static Guid GUID_DEVINTERFACE_USB_DEVICE = new Guid("A5DCBF10-6530-11D2-901F-00C04FB951ED");

	public static Guid GUID_DEVINTERFACE_MONITOR = new Guid("E6F07B5F-EE97-4a90-B076-33F57BF4EAA7");

	public const int DIGCF_PRESENT = 2;

	public const int DIGCF_DEVICEINTERFACE = 16;

	[DllImport("user32.dll", SetLastError = true)]
	public static extern IntPtr RegisterDeviceNotification(IntPtr hRecipient, IntPtr NotificationFilter, int Flags);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern bool UnregisterDeviceNotification(IntPtr Handle);

	[DllImport("hid.dll", SetLastError = true)]
	public static extern void HidD_GetHidGuid(out Guid gHid);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern IntPtr SetupDiGetClassDevs(ref Guid gClass, [MarshalAs(UnmanagedType.LPStr)] string strEnumerator, IntPtr hParent, uint nFlags);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern bool SetupDiEnumDeviceInterfaces(IntPtr lpDeviceInfoSet, uint nDeviceInfoData, ref Guid gClass, uint nIndex, ref DeviceInterfaceData oInterfaceData);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr lpDeviceInfoSet, ref DeviceInterfaceData oInterfaceData, IntPtr lpDeviceInterfaceDetailData, uint nDeviceInterfaceDetailDataSize, ref uint nRequiredSize, IntPtr lpDeviceInfoData);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr lpDeviceInfoSet, ref DeviceInterfaceData oInterfaceData, ref DeviceInterfaceDetailData oDetailData, uint nDeviceInterfaceDetailDataSize, ref uint nRequiredSize, IntPtr lpDeviceInfoData);

	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern int SetupDiDestroyDeviceInfoList(IntPtr lpInfoSet);

	[DllImport("kernel32.dll")]
	public static extern int GetLastError();
}
