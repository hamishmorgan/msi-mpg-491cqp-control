using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace GamingMonitor.AIPage.Resources.Convert;

internal class PathToImageConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if (!string.IsNullOrEmpty(value.ToString()))
			{
				return PathToBitmap(value.ToString());
			}
			return null;
		}
		catch (Exception)
		{
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	private BitmapImage PathToBitmap(string path)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		using FileStream streamSource = File.OpenRead(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\\\MSI\\\\GamingIntelligence\\\\faces\\\\" + path);
		BitmapImage val = new BitmapImage();
		val.BeginInit();
		val.StreamSource = streamSource;
		val.CacheOption = (BitmapCacheOption)1;
		val.EndInit();
		return val;
	}
}
