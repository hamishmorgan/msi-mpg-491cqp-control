using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class FilePathToIconConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return Win32Api.IconToImageSource(Icon.ExtractAssociatedIcon((string)value));
		}
		catch (Exception)
		{
			return Win32Api.IconToImageSource(SystemIcons.WinLogo);
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
