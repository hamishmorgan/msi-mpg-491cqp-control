using System.Collections.Generic;
using GamingMonitor.MutilLanguage;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile;

internal class KVMItemConverter
{
	private static List<MonitorFactory.ModelType> SupportModel = new List<MonitorFactory.ModelType>();

	public static List<string> KVMItemList(MonitorFactory.ModelType model)
	{
		if (model == MonitorFactory.ModelType.MPG321UR_QD || model == MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition)
		{
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"Upstream 1",
				"Upstream 2",
				"Upstream 3",
				"Type C"
			};
		}
		return new List<string>
		{
			LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
			"Upstream",
			"Type C"
		};
	}

	public static bool CheckModelHasToConvert(MonitorFactory.ModelType model)
	{
		foreach (MonitorFactory.ModelType item in SupportModel)
		{
			if (item == model)
			{
				return true;
			}
		}
		return false;
	}

	public static int ItemConvertToValue(string item)
	{
		if (string.IsNullOrEmpty(item) || item.Equals(string.Empty))
		{
			return 0;
		}
		string text = item;
		if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Auto)))
		{
			text = "Auto";
		}
		return text switch
		{
			"Upstream" => 1, 
			"Type C" => 2, 
			"Upstream - HDMI1" => 3, 
			"Upstream - HDMI2" => 4, 
			"Upstream - DP" => 5, 
			"Upstream - Type C" => 6, 
			"Type C - HDMI1" => 7, 
			"Type C - HDMI2" => 8, 
			"Type C - DP" => 9, 
			"Type C - Type C" => 10, 
			_ => 0, 
		};
	}

	public static string ValueConvertToItem(int value)
	{
		return value switch
		{
			1 => "Upstream", 
			2 => "Type C", 
			3 => "Upstream - HDMI1", 
			4 => "Upstream - HDMI2", 
			5 => "Upstream - DP", 
			6 => "Upstream - Type C", 
			7 => "Type C - HDMI1", 
			8 => "Type C - HDMI2", 
			9 => "Type C - DP", 
			10 => "Type C - Type C", 
			_ => LanguageProvider.FindString(LanguageProvider.ResourceType.Auto), 
		};
	}
}
