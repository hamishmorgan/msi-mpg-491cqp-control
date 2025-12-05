using System.Collections.Generic;
using MonitorControlLibrary;

namespace GamingMonitor.SettingPage.ECOFriendly;

public class ECOFriendlyUnit
{
	private static Dictionary<MonitorFactory.ModelType, int> SupportList = new Dictionary<MonitorFactory.ModelType, int> { 
	{
		MonitorFactory.ModelType.MAG251RX,
		49
	} };

	public static bool CheckSupportECOFriendly(MonitorFactory.ModelType model, int version)
	{
		if (SupportList.ContainsKey(model))
		{
			if (model == MonitorFactory.ModelType.MAG251RX)
			{
				if (version < SupportList[model])
				{
					return true;
				}
			}
			else if (version >= SupportList[model])
			{
				return true;
			}
		}
		return false;
	}
}
