using System;
using Microsoft.Win32;

namespace GamingMonitor.Norton;

public class RegistryUnit
{
	public static string MonitorPath = "Software\\MSI\\GamingMonitor";

	public static string NortonPath = "SOFTWARE\\Norton\\{0C55C096-0F1D-4F28-AAA2-85EF591126E7}";

	public static string NortonVerstionkey = "PRODUCTVERSION";

	public static string NortonPopupKey = "IgnoreNortonPopup";

	public static bool IsNortonInstal()
	{
		return TryGetNortonRegistry();
	}

	public static bool IsIgnorePopup()
	{
		string keyValue = string.Empty;
		if (TryGetLMKeyValue(MonitorPath, NortonPopupKey, out keyValue) && !string.IsNullOrEmpty(keyValue))
		{
			try
			{
				return Convert.ToBoolean(keyValue);
			}
			catch
			{
				return true;
			}
		}
		return false;
	}

	public static void SetPopupIgnore()
	{
		SetMLKeyValue(MonitorPath, NortonPopupKey, "true");
	}

	private static bool TryGetNortonRegistry()
	{
		try
		{
			string value = string.Empty;
			RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
			registryKey = registryKey.OpenSubKey(NortonPath);
			if (registryKey != null)
			{
				value = registryKey.GetValue(NortonVerstionkey).ToString();
				registryKey.Close();
			}
			if (string.IsNullOrEmpty(value))
			{
				return false;
			}
			return true;
		}
		catch
		{
		}
		return false;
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

	public static void Test()
	{
		try
		{
			RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
			registryKey = registryKey.CreateSubKey(NortonPath);
			if (registryKey != null)
			{
				registryKey.SetValue(NortonVerstionkey, "Test");
				registryKey.Close();
			}
		}
		catch
		{
		}
	}
}
