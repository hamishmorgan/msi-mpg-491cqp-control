using System.Collections.Generic;
using GamingMonitor.TabPage.Control;
using MonitorControlLibrary;

namespace GamingMonitor.Interface;

public interface IBehavior
{
	List<BehaviorInfo> GetBehavior(CommandType cmd);
}
