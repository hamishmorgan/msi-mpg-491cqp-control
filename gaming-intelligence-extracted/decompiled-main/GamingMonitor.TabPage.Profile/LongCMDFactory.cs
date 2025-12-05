using System.Collections.Generic;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile;

public class LongCMDFactory
{
	private static List<MonitorFactory.ModelType> ModelList = new List<MonitorFactory.ModelType> { MonitorFactory.ModelType.MPG271QR_QD_OLED_X50 };

	public static bool IsSupportModel(MonitorFactory.ModelType model)
	{
		foreach (MonitorFactory.ModelType model2 in ModelList)
		{
			if (model2 == model)
			{
				return true;
			}
		}
		return false;
	}
}
