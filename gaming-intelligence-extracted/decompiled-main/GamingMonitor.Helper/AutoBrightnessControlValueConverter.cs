using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.MutilLanguage;

namespace GamingMonitor.Helper;

internal class AutoBrightnessControlValueConverter : IValueConverter
{
	private List<string> brightnessControl = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
	};

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			int num = (int)value;
			if (num > -1 && num < 3)
			{
				return brightnessControl[num];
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
			int num = brightnessControl.FindIndex((string s) => s.ToLowerInvariant().Equals(item.ToLowerInvariant()));
			return num;
		}
		catch
		{
			return Binding.DoNothing;
		}
	}
}
