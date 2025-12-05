using System.Collections.Generic;
using GamingMonitor.MutilLanguage;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile;

internal class OptixScopeItemConverter
{
	public static List<string> OptixScopeSizeList(MonitorFactory.ModelType model, int UARTVersion)
	{
		List<string> list = new List<string>();
		if (model == MonitorFactory.ModelType.MPG341CQPX_QD_OLED || model == MonitorFactory.ModelType.MPG346CQRFX24)
		{
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.SmallSize),
				LanguageProvider.FindString(LanguageProvider.ResourceType.MediumSize)
			};
		}
		return new List<string>
		{
			LanguageProvider.FindString(LanguageProvider.ResourceType.SmallSize),
			LanguageProvider.FindString(LanguageProvider.ResourceType.MediumSize),
			LanguageProvider.FindString(LanguageProvider.ResourceType.LargeSize)
		};
	}

	public static List<string> OptixScopeRatioList(MonitorFactory.ModelType model, int UARTVersion)
	{
		List<string> list = new List<string>();
		switch (model)
		{
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			return new List<string> { "x1.5", "x2.0", "x2.5", "x3" };
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG346CQRFX24:
			return new List<string> { "x1.5", "x2", "x3" };
		default:
			return new List<string> { "x1.5", "x2", "x4" };
		}
	}

	public static int SizeItemConvertToValue(string item)
	{
		string text = item;
		if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.SmallSize)))
		{
			text = "Small";
		}
		else if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.MediumSize)))
		{
			text = "Medium";
		}
		else if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.LargeSize)))
		{
			text = "Large";
		}
		return text switch
		{
			"Medium" => 1, 
			"Large" => 2, 
			_ => 0, 
		};
	}

	public static int RatioItemConvertToValue(string item)
	{
		switch (item)
		{
		default:
			return 0;
		case "x2":
			return 1;
		case "x3":
		case "x4":
			return 2;
		}
	}

	public static string ValueConvertToSizeItem(int value)
	{
		return value switch
		{
			1 => LanguageProvider.FindString(LanguageProvider.ResourceType.MediumSize), 
			2 => LanguageProvider.FindString(LanguageProvider.ResourceType.LargeSize), 
			_ => LanguageProvider.FindString(LanguageProvider.ResourceType.SmallSize), 
		};
	}

	public static string ValueConvertToRatioItem(int value, MonitorFactory.ModelType model, int UARTVersion)
	{
		switch (value)
		{
		default:
			return "x1.5";
		case 1:
			return "x2";
		case 2:
			switch (model)
			{
			case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
			case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				return "x3";
			default:
				return "x4";
			}
		}
	}
}
