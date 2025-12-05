using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile.Info;

public class BaseCmdResult
{
	private CommandType cmdType;

	private int cmdValue;

	private bool cmdResult;

	public CommandType CmdType
	{
		get
		{
			return cmdType;
		}
		set
		{
			cmdType = value;
		}
	}

	public int CmdValue
	{
		get
		{
			return cmdValue;
		}
		set
		{
			cmdValue = value;
		}
	}

	public bool CmdResult
	{
		get
		{
			return cmdResult;
		}
		set
		{
			cmdResult = value;
		}
	}
}
