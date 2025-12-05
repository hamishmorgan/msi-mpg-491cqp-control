using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GamingMonitor.Properties;

namespace GamingMonitor.Monitor.Display;

internal static class DisplayManager
{
	private static List<DisplaySettings> PreDisplaySettings = new List<DisplaySettings>();

	private static Dictionary<string, SafeNativeMethods.DEVMODE> DevModeDictionary = new Dictionary<string, SafeNativeMethods.DEVMODE>();

	public static DisplaySettings GetCurrentSettings()
	{
		return CreateDisplaySettingsObject(-1, GetDeviceMode(), "");
	}

	public static void ClearPreDisplaySetting()
	{
		PreDisplaySettings.Clear();
	}

	public static bool CheckDisplaySettings(string deviceName, uint rate)
	{
		try
		{
			GetDisplaySettings(deviceName, out var dSetting);
			if (dSetting.Frequency == rate)
			{
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static int GetDisplaySettingFrequency(string deviceName)
	{
		try
		{
			GetDisplaySettings(deviceName, out var dSetting);
			return dSetting.Frequency;
		}
		catch
		{
			return 60;
		}
	}

	private static string ChangeDisplaySetting(string deviceName, ref SafeNativeMethods.DEVMODE mode)
	{
		DisplayChangeResult displayChangeResult = (DisplayChangeResult)SafeNativeMethods.ChangeDisplaySettingsEx(deviceName, ref mode, IntPtr.Zero, 9u, IntPtr.Zero);
		string result = null;
		switch (displayChangeResult)
		{
		case DisplayChangeResult.BadDualView:
			result = Resources.InvalidOperation_Disp_Change_BadDualView;
			break;
		case DisplayChangeResult.BadParam:
			result = Resources.InvalidOperation_Disp_Change_BadParam;
			break;
		case DisplayChangeResult.BadFlags:
			result = Resources.InvalidOperation_Disp_Change_BadFlags;
			break;
		case DisplayChangeResult.NotUpdated:
			result = Resources.InvalidOperation_Disp_Change_NotUpdated;
			break;
		case DisplayChangeResult.BadMode:
			result = Resources.InvalidOperation_Disp_Change_BadMode;
			break;
		case DisplayChangeResult.Failed:
			result = Resources.InvalidOperation_Disp_Change_Failed;
			break;
		case DisplayChangeResult.Restart:
			result = Resources.InvalidOperation_Disp_Change_Restart;
			break;
		}
		return result;
	}

	public static bool SetDisplayRefreshrate(string devName, uint refreshrate, uint flag)
	{
		try
		{
			SafeNativeMethods.DEVMODE mode = GetDisplaySettings(devName);
			if (!DevModeDictionary.ContainsKey(devName))
			{
				DevModeDictionary.Add(devName, mode);
			}
			mode.dmDisplayFlags = flag;
			if (mode.dmDisplayFrequency == refreshrate)
			{
				return true;
			}
			mode.dmDisplayFrequency = refreshrate;
			ChangeDisplaySetting(devName, ref mode);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool RestoreDisplayRefreshRate(string devName)
	{
		try
		{
			_ = string.Empty;
			if (DevModeDictionary.ContainsKey(devName))
			{
				SafeNativeMethods.DEVMODE mode = DevModeDictionary[devName];
				ChangeDisplaySetting(devName, ref mode);
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static void ClearSavedDisplaySetting()
	{
		DevModeDictionary.Clear();
	}

	public static SafeNativeMethods.DEVMODE GetDisplaySettings(string devName)
	{
		SafeNativeMethods.DEVMODE lpDevMode = default(SafeNativeMethods.DEVMODE);
		lpDevMode.Initialize();
		SafeNativeMethods.EnumDisplaySettingsEx(devName, -1, ref lpDevMode, 0u);
		return lpDevMode;
	}

	private static string FriendNameToDeviceName(string friendName)
	{
		string result = string.Empty;
		foreach (KeyValuePair<string, string> item in DisplayUtil.Query())
		{
			if (item.Value.Equals(friendName))
			{
				result = item.Key;
			}
		}
		return result;
	}

	public static IEnumerator<DisplaySettings> GetModesEnumerator()
	{
		SafeNativeMethods.DEVMODE mode = default(SafeNativeMethods.DEVMODE);
		mode.Initialize();
		int idx = 0;
		SafeNativeMethods.DisplayDevice device = default(SafeNativeMethods.DisplayDevice);
		device.cb = Marshal.SizeOf(device);
		for (uint id = 0u; SafeNativeMethods.EnumDisplayDevices(null, id, ref device, 0u); id++)
		{
			while (SafeNativeMethods.EnumDisplaySettingsEx(device.DeviceName, idx, ref mode, 0u))
			{
				yield return CreateDisplaySettingsObject(idx++, mode, device.DeviceName);
			}
			idx = 0;
		}
	}

	public static bool GetDisplaySettings(string devName, out DisplaySettings dSetting)
	{
		dSetting = default(DisplaySettings);
		SafeNativeMethods.DEVMODE lpDevMode = default(SafeNativeMethods.DEVMODE);
		lpDevMode.Initialize();
		if (SafeNativeMethods.EnumDisplaySettingsEx(devName, -1, ref lpDevMode, 0u))
		{
			dSetting = CreateDisplaySettingsObject(-2, lpDevMode, devName);
			return true;
		}
		return false;
	}

	public static DisplaySettings CreateDisplaySettingsObject(int idx, SafeNativeMethods.DEVMODE mode, string devName)
	{
		return new DisplaySettings
		{
			Index = idx,
			Width = (int)mode.dmPelsWidth,
			Height = (int)mode.dmPelsHeight,
			Orientation = (Orientation)mode.dmDisplayOrientation,
			BitCount = (int)mode.dmBitsPerPel,
			Frequency = (int)mode.dmDisplayFrequency,
			DeviceName = devName,
			Flag = (int)mode.dmDisplayFlags
		};
	}

	private static SafeNativeMethods.DEVMODE GetDeviceMode()
	{
		SafeNativeMethods.DEVMODE lpDevMode = default(SafeNativeMethods.DEVMODE);
		lpDevMode.Initialize();
		if (SafeNativeMethods.EnumDisplaySettings(null, -1, ref lpDevMode))
		{
			return lpDevMode;
		}
		throw new InvalidOperationException(GetLastError());
	}

	private static string GetLastError()
	{
		int lastWin32Error = Marshal.GetLastWin32Error();
		if (SafeNativeMethods.FormatMessage(4864u, 2048u, (uint)lastWin32Error, 0u, out var lpBuffer, 0u, 0u) == 0)
		{
			return Resources.InvalidOperation_FatalError;
		}
		return lpBuffer;
	}
}
