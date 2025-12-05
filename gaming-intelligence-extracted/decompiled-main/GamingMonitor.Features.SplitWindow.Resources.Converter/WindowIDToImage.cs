using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace GamingMonitor.Features.SplitWindow.Resources.Converter;

internal class WindowIDToImage : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			string value2 = value.ToString();
			if (string.IsNullOrEmpty(value2))
			{
				value2 = "0";
			}
			int num = 0;
			num = System.Convert.ToInt32(value2);
			string imgPath = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\zero.png";
			switch (num)
			{
			case 1:
				imgPath = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\GI\\one.png";
				break;
			case 2:
				imgPath = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\GI\\two.png";
				break;
			case 3:
				imgPath = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\GI\\three.png";
				break;
			case 4:
				imgPath = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\GI\\four.png";
				break;
			case 5:
				imgPath = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\GI\\five.png";
				break;
			case 6:
				imgPath = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\six.png";
				break;
			case 7:
				imgPath = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\seven.png";
				break;
			case 8:
				imgPath = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\eight.png";
				break;
			case 9:
				imgPath = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\night.png";
				break;
			}
			return GetDefaultWindowIconImage(imgPath);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return true;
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
			catch
			{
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
