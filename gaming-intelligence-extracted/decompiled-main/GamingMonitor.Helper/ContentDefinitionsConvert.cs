using System;
using System.Globalization;
using System.Windows.Data;

namespace GamingMonitor.Helper;

internal class ContentDefinitionsConvert : IMultiValueConverter
{
	public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = 565.0;
		try
		{
			string text = (string)value[0];
			double num2 = (double)value[1];
			double num3 = 1175.0;
			Console.WriteLine("Name:" + text);
			Console.WriteLine("Width:" + num2);
			if (text != null)
			{
				switch (text.Length)
				{
				default:
					goto end_IL_000a;
				case 17:
					switch (text[2])
					{
					default:
						goto end_IL_000a;
					case '_':
						if (text == "AI_DualModeBorder")
						{
							break;
						}
						goto end_IL_000a;
					case 'O':
						if (text == "AIOptixScopePanel")
						{
							num = num2 * 0.5;
							num -= 50.0;
							if (num2 < 556.0 || num < 190.0)
							{
								num = 555.0;
							}
							return num;
						}
						goto end_IL_000a;
					}
					goto IL_02b6;
				case 11:
					switch (text[0])
					{
					default:
						goto end_IL_000a;
					case 'A':
						if (text == "AINFunction")
						{
							break;
						}
						goto end_IL_000a;
					case 'G':
						if (text == "GFFunctions")
						{
							num = num2 * (1.0 / 3.0);
							num -= 30.0;
							if (num2 < 556.0 || num < 200.0)
							{
								num = 555.0;
							}
							return num;
						}
						goto end_IL_000a;
					case 'I':
						if (text == "ImageSlider")
						{
							num = num2 * (1.0 / 3.0);
							num -= 65.0;
							if (num2 < 556.0 || num < 285.0)
							{
								num = 555.0;
							}
							return num;
						}
						goto end_IL_000a;
					}
					goto IL_02b6;
				case 13:
				{
					char c = text[0];
					if (c != 'A')
					{
						if (c == 'I' && text == "ImageCombobox")
						{
							break;
						}
					}
					else if (text == "AIGFFunctions")
					{
						goto IL_031e;
					}
					goto end_IL_000a;
				}
				case 21:
				{
					char c = text[0];
					if (c != 'A')
					{
						if (c == 'S' && text == "ScreenAssistancePanel")
						{
							goto IL_03f3;
						}
					}
					else if (text == "AISystemSettingSwitch")
					{
						goto IL_031e;
					}
					goto end_IL_000a;
				}
				case 19:
				{
					char c = text[1];
					if (c != 'm')
					{
						if (c == 'y' && text == "SystemSettingSwitch")
						{
							break;
						}
					}
					else if (text == "SmartCrosshairPanel")
					{
						goto IL_03f3;
					}
					goto end_IL_000a;
				}
				case 23:
					if (text == "AISystemSettingCombobox")
					{
						num = num2 * 0.5;
						num -= 50.0;
						if (num2 < 556.0 || num < 190.0)
						{
							num = 600.0;
						}
						return num;
					}
					goto end_IL_000a;
				case 15:
					if (text == "OptixScopePanel")
					{
						num = num2 * (1.0 / 3.0);
						if (num2 < 556.0)
						{
							num = 555.0;
						}
						return num;
					}
					goto end_IL_000a;
				case 8:
					if (text == "KVMPanel")
					{
						num = num2 * (1.0 / 3.0);
						num -= 100.0;
						if (num2 < 556.0 || num < 180.0)
						{
							num = 555.0;
						}
						return num;
					}
					goto end_IL_000a;
				case 12:
					if (text == "ImageSwitchs")
					{
						break;
					}
					goto end_IL_000a;
				case 16:
					if (text == "InputSourcePanel")
					{
						break;
					}
					goto end_IL_000a;
				case 20:
					if (text == "SystemSettingCombobx")
					{
						break;
					}
					goto end_IL_000a;
				case 9:
				case 10:
				case 14:
				case 18:
				case 22:
					goto end_IL_000a;
					IL_03f3:
					num = num2 * 0.5;
					Console.WriteLine("Convert:" + num);
					Console.WriteLine("Convert:" + num3 * (2.0 / 3.0));
					if (num < num3 / 2.0)
					{
						num = 555.0;
					}
					return num;
					IL_031e:
					num = num2 * 0.5;
					num -= 50.0;
					if (num2 < 556.0 || num < 190.0)
					{
						num = 555.0;
					}
					return num;
					IL_02b6:
					num = num2 * 0.2293577981651376;
					Console.WriteLine("Convert:" + num);
					Console.WriteLine("Convert:" + num3 / 4.0);
					if (num < 165.0)
					{
						num = 555.0;
					}
					return num;
				}
				num = num2 * (1.0 / 3.0);
				num -= 65.0;
				if (num2 < 556.0 || num < 265.0)
				{
					num = 555.0;
				}
				return num;
			}
			end_IL_000a:;
		}
		catch
		{
		}
		return num;
	}

	public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
