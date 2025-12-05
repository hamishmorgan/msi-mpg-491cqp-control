using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace GamingMonitor.Features.SplitWindow.Resources.Converter;

internal class GIWindowIconImageConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			BitmapImage val = (BitmapImage)((value is BitmapImage) ? value : null);
			if (val == null)
			{
				return GetDefaultWindowIconImage("pack://application:,,,/Features/SplitWindow/Resources\\Image\\GI\\DefaultIcon.png");
			}
			return val;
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

	private BitmapImage GetDefaultWindowIconImage(string imgPath)
	{
		if (imgPath != null)
		{
			try
			{
				BitmapImage imageFromUri = getImageFromUri(new Uri(imgPath));
				((Freezable)imageFromUri).Freeze();
				return imageFromUri;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
		}
		return null;
	}

	private static BitmapImage getImageFromUri(Uri uri)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		BitmapImage val = new BitmapImage();
		val.BeginInit();
		val.UriSource = uri;
		val.CacheOption = (BitmapCacheOption)1;
		val.EndInit();
		return val;
	}
}
