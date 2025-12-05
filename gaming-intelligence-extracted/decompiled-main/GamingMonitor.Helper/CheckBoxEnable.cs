using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.MutilLanguage;

namespace GamingMonitor.Helper;

internal class CheckBoxEnable : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if (values != null)
			{
				string text = (string)values[1];
				bool flag = (bool)values[0];
				if (text != null && text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)))
				{
					return flag;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return new object[2]
		{
			Binding.DoNothing,
			Binding.DoNothing
		};
	}
}
