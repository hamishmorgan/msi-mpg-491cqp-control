using System;
using System.Windows;

namespace GamingMonitor.MutilLanguage;

internal class SettingResource
{
	private const string FileExtention = ".xaml";

	private const string ResourceFolderPath = "Resources\\Setting\\";

	private static bool IsDefaultSetting = true;

	public static bool IsDefault => IsDefaultSetting;

	public static bool Init()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		if (LanguageResource.LanguageName == "en" || string.IsNullOrEmpty(LanguageResource.LanguageName))
		{
			return false;
		}
		if (!IsResourceExist(LanguageResource.LanguageName))
		{
			return false;
		}
		ResourceDictionary val = new ResourceDictionary();
		try
		{
			val.Source = new Uri("Resources\\Setting\\" + LanguageResource.LanguageName + ".xaml", UriKind.Relative);
			if (val.Source != null)
			{
				Application.Current.Resources.MergedDictionaries.Add(val);
				IsDefaultSetting = false;
			}
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	private static bool IsResourceExist(string filename)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		try
		{
			new ResourceDictionary().Source = new Uri("Resources\\Setting\\" + filename + ".xaml", UriKind.Relative);
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	public static string FindString(string data)
	{
		string result = string.Empty;
		try
		{
			result = (string)Application.Current.FindResource((object)data);
		}
		catch (ResourceReferenceKeyNotFoundException)
		{
		}
		catch (Exception)
		{
		}
		return result;
	}
}
