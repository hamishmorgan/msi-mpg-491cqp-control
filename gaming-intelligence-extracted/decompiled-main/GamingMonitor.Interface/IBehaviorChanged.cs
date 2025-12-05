using GamingMonitor.TabPage.Control.OSDBehavior;
using GamingMonitor.TabPage.Profile;
using MonitorControlLibrary;

namespace GamingMonitor.Interface;

public interface IBehaviorChanged
{
	BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version);
}
