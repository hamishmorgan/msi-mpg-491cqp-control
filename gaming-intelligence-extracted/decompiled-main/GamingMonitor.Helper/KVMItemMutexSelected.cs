using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

public class KVMItemMutexSelected : IMultiValueConverter
{
	private int HDMI1Mask = 1;

	private int HDMI2Mask = 2;

	private int DPMask = 4;

	private int TypeCMask = 8;

	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			string text = (string)value[0];
			int num = (int)value[1];
			int num2 = (int)value[2];
			if (text != null)
			{
				int length = text.Length;
				if (length == 2)
				{
					switch (text[0])
					{
					case '1':
						if (!(text == "10"))
						{
							if (!(text == "11"))
							{
								break;
							}
							if ((HDMI1Mask & num2) == HDMI1Mask)
							{
								return true;
							}
							return false;
						}
						if ((HDMI1Mask & num) == HDMI1Mask)
						{
							return true;
						}
						return false;
					case '2':
						if (!(text == "20"))
						{
							if (!(text == "21"))
							{
								break;
							}
							if ((HDMI2Mask & num2) == HDMI2Mask)
							{
								return true;
							}
							return false;
						}
						if ((HDMI2Mask & num) == HDMI2Mask)
						{
							return true;
						}
						return false;
					case '3':
						if (!(text == "30"))
						{
							if (!(text == "31"))
							{
								break;
							}
							if ((DPMask & num2) == DPMask)
							{
								return true;
							}
							return false;
						}
						if ((DPMask & num) == DPMask)
						{
							return true;
						}
						return false;
					case '4':
						if (!(text == "40"))
						{
							if (!(text == "41"))
							{
								break;
							}
							if ((TypeCMask & num2) == TypeCMask)
							{
								return true;
							}
							return false;
						}
						if ((TypeCMask & num) == TypeCMask)
						{
							return true;
						}
						return false;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
