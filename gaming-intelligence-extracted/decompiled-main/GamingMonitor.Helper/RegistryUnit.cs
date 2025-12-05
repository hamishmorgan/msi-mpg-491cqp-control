using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GamingMonitor.Monitor;
using Microsoft.Win32;

namespace GamingMonitor.Helper;

internal class RegistryUnit
{
	private static string devNameKey = "Device Name";

	public static string hotkeyNameKey = "Hotkey Enabled";

	public static string standardModeKey = "Standard Mode";

	public static string remoteKey = "Remote Enabled";

	public static string registerKey = "MNT Online Register Enabled";

	public static string path = "Software\\MSI\\GamingMonitor";

	public static string EDIDPath = "Software\\MSI\\GamingMonitor\\EDID";

	public static string autoStartUpKey = "Auto start up";

	public static string MysticLight3Path = "Software\\MSI\\MysticLight2";

	public static string MysticLight3DirKey = "WorkDir";

	public static string DragonCenterWithMY3Path = "Software\\MSI\\DragonCenter";

	public static string DragonCenterWithMY3Key = "WorkDir";

	public static string MicroKeyPath = "Software\\MSI\\GamingMonitor\\MicroKey";

	public static string FaceRecPath = "Software\\MSI\\GamingMonitor\\Face";

	public static string FaceRecIndex = "Index";

	public static string FaceRecLoginKey = "Login";

	public static string FaceGDPRKey = "GPDR";

	public static string SmartRGBTypeKey = "RGBType";

	public static string SmartRGBEnabled = "SmartRGB";

	public static string locationkeyName = "Location";

	public static string ECOFriendlyKey = "ECOFriendlyChecked";

	public static string ShowOptimizedRefreshRate = "AllowShowOptimzedRefreshRate";

	public static string TrueColorInstallKey = "InstallTrueColor";

	public static string ThemeSettingKeyPath = "Software\\MSI\\GamingMonitor\\Theme";

	public static string MysticLightPath = "Software\\MSI\\MonitorMysticLight";

	public static string MysticLightDeviceIndexKey = "IndexOfDevice";

	public static string MouseSensitivityPath = "Control Panel\\Mouse";

	public static string MouseSensitivityKey = "MouseSensitivity";

	public static void SetAllowShowRefreshRate(bool enable)
	{
		SetKeyValue(path, ShowOptimizedRefreshRate, enable.ToString());
	}

	public static bool CheckAllowShowOptimizedRefresh()
	{
		string keyValue = string.Empty;
		bool result = true;
		TryGetKeyValue(path, ShowOptimizedRefreshRate, out keyValue);
		if (!string.IsNullOrEmpty(keyValue))
		{
			try
			{
				return Convert.ToBoolean(keyValue);
			}
			catch
			{
			}
		}
		return result;
	}

	public static void SetECOFriendlyChecked()
	{
		SetKeyValue(path, ECOFriendlyKey, "true");
	}

	public static bool GetECOFriendlyCheckedStatus()
	{
		string keyValue = string.Empty;
		bool result = false;
		TryGetKeyValue(path, ECOFriendlyKey, out keyValue);
		if (!string.IsNullOrEmpty(keyValue))
		{
			try
			{
				return Convert.ToBoolean(keyValue);
			}
			catch
			{
			}
		}
		return result;
	}

	public static void SetGDPRCheck()
	{
		SetKeyValue(FaceRecPath, FaceGDPRKey, "true");
	}

	public static bool GetFaceGDPRChecked()
	{
		string keyValue = string.Empty;
		TryGetKeyValue(FaceRecPath, FaceGDPRKey, out keyValue);
		if (!string.IsNullOrEmpty(keyValue))
		{
			try
			{
				return Convert.ToBoolean(keyValue);
			}
			catch
			{
			}
		}
		return false;
	}

	public static string GetDragonCenterPath()
	{
		try
		{
			string keyValue = string.Empty;
			if (TryGetLMKeyValue(DragonCenterWithMY3Path, DragonCenterWithMY3Key, out keyValue))
			{
				return keyValue;
			}
			return string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	public static string GetMysticLight3Path()
	{
		try
		{
			string keyValue = string.Empty;
			if (TryGetLMKeyValue(MysticLight3Path, MysticLight3DirKey, out keyValue))
			{
				return keyValue;
			}
			return string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	public static List<UserFileInfo> GetFaceUserFiles(List<string> datfiles)
	{
		_ = string.Empty;
		List<UserFileInfo> list = new List<UserFileInfo>();
		foreach (string datfile in datfiles)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(datfile);
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(FaceRecPath + "\\" + fileNameWithoutExtension);
			if (registryKey == null)
			{
				continue;
			}
			try
			{
				string profileName = string.Empty;
				string userName = string.Empty;
				string[] valueNames = registryKey.GetValueNames();
				for (int i = 0; i < valueNames.Count(); i++)
				{
					if (!valueNames[i].Equals(FaceRecIndex))
					{
						userName = valueNames[i];
						profileName = registryKey.GetValue(valueNames[i]).ToString();
					}
				}
				list.Add(new UserFileInfo
				{
					FileGuid = Guid.Parse(fileNameWithoutExtension),
					UserName = userName,
					ProfileName = profileName,
					ImagePath = fileNameWithoutExtension + ".bmp"
				});
			}
			catch
			{
			}
		}
		_ = list.Count;
		return list;
	}

	public static bool TryGetKeyValue(string subKeyName, string keyName, out string keyValue)
	{
		bool result = true;
		keyValue = string.Empty;
		using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(subKeyName))
		{
			if (registryKey != null)
			{
				try
				{
					keyValue = registryKey.GetValue(keyName).ToString();
				}
				catch
				{
					result = false;
				}
			}
		}
		if (keyValue == string.Empty)
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetLMKeyValue(string subKeyName, string keyName, out string keyValue)
	{
		bool result = true;
		keyValue = string.Empty;
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(subKeyName))
		{
			if (registryKey != null)
			{
				try
				{
					keyValue = registryKey.GetValue(keyName).ToString();
				}
				catch
				{
					result = false;
				}
			}
		}
		if (keyValue == string.Empty)
		{
			result = false;
		}
		return result;
	}

	public static bool SetMLKeyValue(string subKeyName, string keyName, string value)
	{
		bool result = true;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(subKeyName);
			registryKey?.SetValue(keyName, value);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			result = false;
		}
		return result;
	}

	public static bool SetKeyValue(string subKeyName, string keyName, string value)
	{
		bool result = true;
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(subKeyName);
			registryKey?.SetValue(keyName, value);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			result = false;
		}
		return result;
	}

	public static bool SetRegisterEnabled()
	{
		return SetKeyValue(path, registerKey, "true");
	}

	public static bool GetRegisterEnabled()
	{
		try
		{
			string keyValue = string.Empty;
			if (TryGetKeyValue(path, registerKey, out keyValue))
			{
				return Convert.ToBoolean(keyValue);
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static bool SetEDIDReg(string EDID)
	{
		return SetKeyValue(EDIDPath, EDID, "");
	}

	public static bool GetEDIDReg(string EDID)
	{
		using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(EDIDPath))
		{
			if (registryKey != null)
			{
				try
				{
					string[] valueNames = registryKey.GetValueNames();
					for (int i = 0; i < valueNames.Length; i++)
					{
						if (valueNames[i].ToLower().Equals(EDID.ToLower()))
						{
							return true;
						}
					}
				}
				catch
				{
					return false;
				}
			}
		}
		return false;
	}

	public static string GetDeviceName()
	{
		using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(path))
		{
			if (registryKey != null)
			{
				try
				{
					return registryKey.GetValue(devNameKey).ToString();
				}
				catch
				{
					return string.Empty;
				}
			}
		}
		return string.Empty;
	}
}
