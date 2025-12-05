using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.MutilLanguage;

namespace GamingMonitor.Helper;

internal class KVMToolTipOpenConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			string obj = (string)value;
			string text = LanguageProvider.FindString(LanguageProvider.ResourceType.Auto);
			if (obj.ToLowerInvariant().Equals(text.ToLowerInvariant()))
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
