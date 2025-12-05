namespace GamingMonitor.Monitor.Remote;

internal class MonitorCoodrinatior
{
	public enum ChangeCmdType
	{
		None,
		Value,
		Profile
	}

	private ChangeCmdType CurCmdsType;

	private CMDs CurCmds;

	private object CMDlock = new object();

	public void ChangeCMD(CMDs cmds, ChangeCmdType type)
	{
		lock (CMDlock)
		{
			CurCmds = cmds;
			CurCmdsType = type;
		}
	}

	public void ClearCMD()
	{
		lock (CMDlock)
		{
			CurCmds = null;
			CurCmdsType = ChangeCmdType.None;
		}
	}
}
