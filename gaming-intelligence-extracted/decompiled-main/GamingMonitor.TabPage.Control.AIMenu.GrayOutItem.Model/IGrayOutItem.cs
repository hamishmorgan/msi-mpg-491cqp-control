using System.Collections.Generic;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.AIMenu.GrayOutItem.Model;

public interface IGrayOutItem
{
	List<BaseCmd> GetGrayOutItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType, int value);

	bool hasGrayItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType);
}
