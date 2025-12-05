using System.Collections.Generic;
using GamingMonitor.Interface;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.Model.MonitorType;

internal class NonType : IBehavior
{
	public List<BehaviorInfo> GetBehavior(CommandType cmd)
	{
		return null;
	}
}
