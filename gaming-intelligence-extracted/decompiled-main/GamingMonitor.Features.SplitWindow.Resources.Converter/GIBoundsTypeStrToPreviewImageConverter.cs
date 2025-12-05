using System;
using System.Globalization;
using System.Windows.Data;
using SecondScreenLibrary;

namespace GamingMonitor.Features.SplitWindow.Resources.Converter;

internal class GIBoundsTypeStrToPreviewImageConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return BoundsImage.GetImage("pack://application:,,,/Features/SplitWindow/Resources\\Image\\Bound\\", value.ToString(), SplitWindowConfig.BoundsPreviewImgDictionary);
		}
		catch
		{
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
