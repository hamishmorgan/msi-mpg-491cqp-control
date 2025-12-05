using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.MutilLanguage;

namespace GamingMonitor.Helper;

internal class LocationValueConverter : IValueConverter
{
	private List<string> OSDShowLocList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop),
		LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
	};

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			int num = (int)value;
			if (num > -1 && num < OSDShowLocList.Count)
			{
				return OSDShowLocList[num];
			}
			return string.Empty;
		}
		catch
		{
			return Binding.DoNothing;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			string item = (string)value;
			int num = OSDShowLocList.FindIndex((string s) => s.ToLowerInvariant().Equals(item.ToLowerInvariant()));
			return num;
		}
		catch
		{
			return Binding.DoNothing;
		}
	}
}
