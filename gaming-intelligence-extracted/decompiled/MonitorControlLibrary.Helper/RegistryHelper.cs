using Microsoft.Win32;

namespace MonitorControlLibrary.Helper;

internal class RegistryHelper
{
	private static string path = "Software\\MSI\\GamingMonitor";

	private static string devNameKey = "Device Name";

	public static string GetKeyValue(string path, string keyName)
	{
		string result = string.Empty;
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(path);
			if (registryKey != null)
			{
				result = registryKey.GetValue(keyName).ToString();
			}
		}
		catch
		{
		}
		return result;
	}

	public static bool SetKeyValue(string subKeyName, string keyName, string value)
	{
		bool result = true;
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(path);
			registryKey?.SetValue(keyName, value);
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool SetDeviceName(string devName)
	{
		return SetKeyValue(path, devNameKey, devName);
	}

	public static string GetDeviceName()
	{
		return GetKeyValue(path, devNameKey);
	}
}
