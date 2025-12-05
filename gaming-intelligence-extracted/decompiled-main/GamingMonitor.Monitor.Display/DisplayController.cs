using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MonitorControlLibrary.Helper;

namespace GamingMonitor.Monitor.Display;

public class DisplayController
{
	private Dictionary<string, DisplaySettings> MonitorSettingList = new Dictionary<string, DisplaySettings>();

	private List<string> SetDeviceNameList = new List<string>();

	private static DisplayController instance;

	private RefreshRateHandler settingMessager = RefreshRateHandler.GetInstance();

	private Dictionary<string, Tuple<int, int>> MonitorRefreshRate = new Dictionary<string, Tuple<int, int>>();

	public event EventHandler OnSet;

	public static DisplayController GetInstance()
	{
		if (instance == null)
		{
			instance = new DisplayController();
		}
		return instance;
	}

	private static List<DisplayUtil.DisplayDevice> GetDevicesFromAllScreens()
	{
		List<DisplayUtil.DisplayDevice> list = new List<DisplayUtil.DisplayDevice>();
		Screen[] allScreens = Screen.AllScreens;
		foreach (Screen obj in allScreens)
		{
			DisplayUtil.DisplayDevice matchedDevice = default(DisplayUtil.DisplayDevice);
			if (DisplayUtil.FindDevice(obj.DeviceName, ref matchedDevice))
			{
				list.Add(matchedDevice);
			}
		}
		return list;
	}

	public void OptimizeRefreshRate()
	{
		try
		{
			List<DisplayUtil.DisplayDevice> devicesFromAllScreens = GetDevicesFromAllScreens();
			Dictionary<string, string> dictionary = DisplayUtil.Query();
			default(SafeNativeMethods.DEVMODE).Initialize();
			SetDeviceNameList.Clear();
			foreach (DisplayUtil.DisplayDevice item in devicesFromAllScreens)
			{
				foreach (string item2 in MonitorHelper.MonitorModel)
				{
					if (dictionary[item.DeviceName].ToUpperInvariant().IndexOf(item2.ToUpperInvariant()) >= 0)
					{
						SetDeviceNameList.Add(item.DeviceName);
						break;
					}
				}
			}
			DisplayManager.ClearSavedDisplaySetting();
			foreach (string setDeviceName in SetDeviceNameList)
			{
				if (!DisplayManager.SetDisplayRefreshrate(setDeviceName, (uint)MonitorRefreshRate[setDeviceName.ToUpperInvariant()].Item1, (uint)MonitorRefreshRate[setDeviceName.ToUpperInvariant()].Item2))
				{
					if (this.OnSet != null)
					{
						this.OnSet(false, null);
					}
					return;
				}
			}
			if (this.OnSet != null)
			{
				this.OnSet(true, null);
			}
			settingMessager.SendRefreshRateCmd();
		}
		catch (Exception)
		{
		}
	}

	public void OnStartOptimizeRefreshRate()
	{
		try
		{
			List<DisplayUtil.DisplayDevice> devicesFromAllScreens = GetDevicesFromAllScreens();
			Dictionary<string, string> dictionary = DisplayUtil.Query();
			default(SafeNativeMethods.DEVMODE).Initialize();
			SetDeviceNameList.Clear();
			foreach (DisplayUtil.DisplayDevice item in devicesFromAllScreens)
			{
				foreach (string item2 in MonitorHelper.MonitorModel)
				{
					if (dictionary[item.DeviceName].ToUpperInvariant().IndexOf(item2.ToUpperInvariant()) >= 0)
					{
						SetDeviceNameList.Add(item.DeviceName);
						break;
					}
				}
			}
			DisplayManager.ClearSavedDisplaySetting();
			foreach (string setDeviceName in SetDeviceNameList)
			{
				if (!DisplayManager.SetDisplayRefreshrate(setDeviceName, (uint)MonitorRefreshRate[setDeviceName.ToUpperInvariant()].Item1, (uint)MonitorRefreshRate[setDeviceName.ToUpperInvariant()].Item2))
				{
					if (this.OnSet != null)
					{
						this.OnSet(false, null);
					}
					return;
				}
			}
			settingMessager.SendRefreshRateCmd();
		}
		catch (Exception)
		{
		}
	}

	public void RestoreRefreshRate()
	{
		try
		{
			foreach (string setDeviceName in SetDeviceNameList)
			{
				if (!DisplayManager.RestoreDisplayRefreshRate(setDeviceName) && this.OnSet != null)
				{
					this.OnSet(false, null);
				}
			}
			if (this.OnSet != null)
			{
				DisplayManager.ClearPreDisplaySetting();
				this.OnSet(true, null);
			}
		}
		catch (Exception)
		{
			DisplayManager.ClearPreDisplaySetting();
		}
	}

	public bool CheckCurrentRefreshRateOptimized()
	{
		List<DisplayUtil.DisplayDevice> devicesFromAllScreens = GetDevicesFromAllScreens();
		Dictionary<string, string> dictionary = DisplayUtil.Query();
		foreach (DisplayUtil.DisplayDevice item in devicesFromAllScreens)
		{
			foreach (string item2 in MonitorHelper.MonitorModel)
			{
				if (dictionary[item.DeviceName].ToUpperInvariant().IndexOf(item2.ToUpperInvariant()) >= 0)
				{
					DisplayManager.GetDisplaySettings(item.DeviceName, out var dSetting);
					if (dSetting.Frequency != MonitorRefreshRate[item.DeviceName.ToUpperInvariant()].Item1)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool CheckOptimizedRefreshRateSupported()
	{
		List<DisplayUtil.DisplayDevice> devicesFromAllScreens = GetDevicesFromAllScreens();
		Dictionary<string, string> dictionary = DisplayUtil.Query();
		MonitorRefreshRate.Clear();
		foreach (DisplayUtil.DisplayDevice item in devicesFromAllScreens)
		{
			foreach (string item2 in MonitorHelper.MonitorModel)
			{
				if (dictionary[item.DeviceName].ToUpperInvariant().IndexOf(item2.ToUpperInvariant()) < 0)
				{
					continue;
				}
				if (!MonitorRefreshRate.ContainsKey(item.DeviceName.ToUpperInvariant()))
				{
					MonitorRefreshRate.Add(item.DeviceName.ToUpperInvariant(), new Tuple<int, int>(0, 0));
				}
				using IEnumerator<DisplaySettings> enumerator3 = DisplayManager.GetModesEnumerator();
				while (enumerator3.MoveNext())
				{
					if (enumerator3.Current.DeviceName.Equals(item.DeviceName))
					{
						SafeNativeMethods.DEVMODE displaySettings = DisplayManager.GetDisplaySettings(item.DeviceName);
						if (MonitorRefreshRate[item.DeviceName.ToUpperInvariant()].Item1 < enumerator3.Current.Frequency && displaySettings.dmPelsWidth == enumerator3.Current.Width && displaySettings.dmPelsHeight == enumerator3.Current.Height)
						{
							MonitorRefreshRate[item.DeviceName.ToUpperInvariant()] = new Tuple<int, int>(enumerator3.Current.Frequency, enumerator3.Current.Flag);
						}
					}
				}
			}
		}
		return true;
	}

	public bool CheckRefreshRateOptimized()
	{
		List<DisplayUtil.DisplayDevice> devicesFromAllScreens = GetDevicesFromAllScreens();
		Dictionary<string, string> dictionary = DisplayUtil.Query();
		foreach (DisplayUtil.DisplayDevice item in devicesFromAllScreens)
		{
			foreach (string item2 in MonitorHelper.MonitorModel)
			{
				if (dictionary[item.DeviceName].ToUpperInvariant().IndexOf(item2.ToUpperInvariant()) >= 0 && !DisplayManager.CheckDisplaySettings(item.DeviceName, 144u))
				{
					return false;
				}
			}
		}
		return true;
	}

	public int CheckRefreshRateValue()
	{
		List<DisplayUtil.DisplayDevice> devicesFromAllScreens = GetDevicesFromAllScreens();
		Dictionary<string, string> dictionary = DisplayUtil.Query();
		foreach (DisplayUtil.DisplayDevice item in devicesFromAllScreens)
		{
			foreach (string item2 in MonitorHelper.MonitorModel)
			{
				if (dictionary[item.DeviceName].ToUpperInvariant().IndexOf(item2.ToUpperInvariant()) >= 0)
				{
					return DisplayManager.GetDisplaySettingFrequency(item.DeviceName);
				}
			}
		}
		return 60;
	}

	public bool CheckMonitorSupported()
	{
		try
		{
			List<DisplayUtil.DisplayDevice> devicesFromAllScreens = GetDevicesFromAllScreens();
			Dictionary<string, string> dictionary = DisplayUtil.Query();
			foreach (DisplayUtil.DisplayDevice item in devicesFromAllScreens)
			{
				foreach (string item2 in MonitorHelper.MonitorModel)
				{
					if (dictionary[item.DeviceName].ToUpperInvariant().IndexOf(item2.ToUpperInvariant()) >= 0)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public bool CheckHasDisplayPort()
	{
		foreach (DeviceOutputTopologyInfo item in DisplayUtil.QueryOutputTopology())
		{
			if (item.OutputTopology == DisplayUtil.DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_DISPLAYPORT_EXTERNAL)
			{
				return true;
			}
		}
		return false;
	}
}
