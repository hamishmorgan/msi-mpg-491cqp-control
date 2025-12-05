using System;
using System.Globalization;
using System.Windows;

namespace GamingMonitor.MutilLanguage;

internal class LanguageResource
{
	public const string DefaultLanguageName = "en";

	private const string FileExtention = ".xaml";

	private const string ResourcePath = "Resources\\Language\\";

	public static string LanguageName { get; private set; }

	public static void Init()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		LanguageName = currentCulture.Name;
		if (!IsResourceExist(LanguageName))
		{
			LanguageName = currentCulture.TwoLetterISOLanguageName;
			if (!IsResourceExist(LanguageName))
			{
				LanguageName = "en";
			}
		}
		ResourceDictionary val = new ResourceDictionary();
		try
		{
			val.Source = new Uri("Resources\\Language\\" + LanguageName + ".xaml", UriKind.Relative);
			if (val.Source != null)
			{
				Application.Current.Resources.MergedDictionaries.Add(val);
			}
		}
		catch (Exception)
		{
		}
	}

	private static bool IsResourceExist(string filename)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		try
		{
			new ResourceDictionary().Source = new Uri("Resources\\Language\\" + filename + ".xaml", UriKind.Relative);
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
