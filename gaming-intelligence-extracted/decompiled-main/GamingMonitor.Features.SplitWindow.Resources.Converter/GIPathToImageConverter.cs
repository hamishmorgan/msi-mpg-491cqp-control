using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace GamingMonitor.Features.SplitWindow.Resources.Converter;

internal class GIPathToImageConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			string fileName = (string)value;
			BitmapImage pathIcon = GetPathIcon(fileName);
			if (pathIcon == null)
			{
				return GetDefaultWindowIconImage("pack://application:,,,/Features/SplitWindow/Resources\\Image\\GI\\DefaultIcon.png");
			}
			return pathIcon;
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

	private BitmapImage GetPathIcon(string FileName)
	{
		Icon val = Icon.ExtractAssociatedIcon(FileName);
		BitmapImage result = null;
		try
		{
			result = BitmapToBitmapImage(val.ToBitmap());
		}
		catch
		{
		}
		return result;
	}

	private BitmapImage BitmapToBitmapImage(Bitmap bitmap)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		BitmapImage val = new BitmapImage();
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			((Image)bitmap).Save((Stream)memoryStream, ImageFormat.Png);
			memoryStream.Position = 0L;
			val.BeginInit();
			val.StreamSource = memoryStream;
			val.CacheOption = (BitmapCacheOption)1;
			val.EndInit();
		}
		catch (Exception)
		{
		}
		return val;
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
