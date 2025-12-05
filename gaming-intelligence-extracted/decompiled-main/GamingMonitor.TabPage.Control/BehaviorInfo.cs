using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control;

public class BehaviorInfo
{
	private CommandType cmdType;

	private CommandType relatedCmd;

	private bool isKeyCmd;

	public CommandType CmdType => cmdType;

	public CommandType RelatedCmd => relatedCmd;

	public bool IsKeyCmd => isKeyCmd;

	public BehaviorInfo(CommandType _cmdType, CommandType _nextRelatedCmd, bool _isKeyCmd)
	{
		cmdType = _cmdType;
		relatedCmd = _nextRelatedCmd;
		isKeyCmd = _isKeyCmd;
	}
}
