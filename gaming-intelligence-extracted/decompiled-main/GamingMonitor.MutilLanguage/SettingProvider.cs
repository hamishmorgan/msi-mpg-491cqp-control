using System;
using System.Collections.Generic;

namespace GamingMonitor.MutilLanguage;

internal class SettingProvider
{
	public enum Setting
	{
		None
	}

	private static object lockObj = new object();

	private static Dictionary<string, string> SettingDictionary = new Dictionary<string, string>();

	public static bool IsDefaultSetting => SettingResource.IsDefault;

	public static bool Init()
	{
		if (!SettingResource.Init())
		{
			return false;
		}
		foreach (Setting value in Enum.GetValues(typeof(Setting)))
		{
			Add(value);
		}
		return true;
	}

	public static string FindString(Setting type)
	{
		if (LanguageResource.LanguageName == "en" || string.IsNullOrEmpty(LanguageResource.LanguageName))
		{
			return string.Empty;
		}
		try
		{
			if (!SettingDictionary.ContainsKey(type.ToString()))
			{
				lock (lockObj)
				{
					SettingDictionary.Add(type.ToString(), SettingResource.FindString(type.ToString()));
				}
			}
		}
		catch (Exception)
		{
			return string.Empty;
		}
		return SettingDictionary[type.ToString()];
	}

	private static void Add(Setting setting)
	{
		try
		{
			if (!SettingDictionary.ContainsKey(setting.ToString()))
			{
				lock (lockObj)
				{
					SettingDictionary.Add(setting.ToString(), SettingResource.FindString(setting.ToString()));
					return;
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
