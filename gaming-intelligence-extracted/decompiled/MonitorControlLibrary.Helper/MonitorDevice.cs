using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace MonitorControlLibrary.Helper;

public class MonitorDevice
{
	private Guid _deviceClass;

	private string _devicePath;

	public MonitorDevice()
	{
		NativeMethod.HidD_GetHidGuid(out _deviceClass);
	}

	public List<string> GetPathList()
	{
		List<string> list = new List<string>();
		IntPtr intPtr = NativeMethod.SetupDiGetClassDevs(ref _deviceClass, null, IntPtr.Zero, 18u);
		try
		{
			NativeMethod.DeviceInterfaceData oInterfaceData = default(NativeMethod.DeviceInterfaceData);
			oInterfaceData.Size = Marshal.SizeOf(oInterfaceData);
			for (int i = 0; NativeMethod.SetupDiEnumDeviceInterfaces(intPtr, 0u, ref _deviceClass, (uint)i, ref oInterfaceData); i++)
			{
				string devicePath = GetDevicePath(intPtr, ref oInterfaceData);
				list.Add(devicePath);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			NativeMethod.SetupDiDestroyDeviceInfoList(intPtr);
		}
		return list;
	}

	public bool FindDevice(string vendorId, string productId)
	{
		string value = "vid_" + vendorId + "&pid_" + productId;
		IntPtr intPtr = NativeMethod.SetupDiGetClassDevs(ref _deviceClass, null, IntPtr.Zero, 18u);
		try
		{
			NativeMethod.DeviceInterfaceData oInterfaceData = default(NativeMethod.DeviceInterfaceData);
			oInterfaceData.Size = Marshal.SizeOf(oInterfaceData);
			for (int i = 0; NativeMethod.SetupDiEnumDeviceInterfaces(intPtr, 0u, ref _deviceClass, (uint)i, ref oInterfaceData); i++)
			{
				string devicePath = GetDevicePath(intPtr, ref oInterfaceData);
				if (!string.IsNullOrEmpty(devicePath) && devicePath.IndexOf(value) >= 0)
				{
					_devicePath = devicePath;
					return true;
				}
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			NativeMethod.SetupDiDestroyDeviceInfoList(intPtr);
		}
		return false;
	}

	private static string GetDevicePath(IntPtr hInfoSet, ref NativeMethod.DeviceInterfaceData oInterface)
	{
		uint nRequiredSize = 0u;
		if (!NativeMethod.SetupDiGetDeviceInterfaceDetail(hInfoSet, ref oInterface, IntPtr.Zero, 0u, ref nRequiredSize, IntPtr.Zero))
		{
			NativeMethod.DeviceInterfaceDetailData oDetailData = default(NativeMethod.DeviceInterfaceDetailData);
			if (IntPtr.Size == 8)
			{
				oDetailData.Size = 8;
			}
			else
			{
				oDetailData.Size = 5;
			}
			if (NativeMethod.SetupDiGetDeviceInterfaceDetail(hInfoSet, ref oInterface, ref oDetailData, nRequiredSize, ref nRequiredSize, IntPtr.Zero))
			{
				return oDetailData.DevicePath;
			}
		}
		return null;
	}
}
