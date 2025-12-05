using MonitorControlLibrary;

namespace GamingMonitor.Monitor.IconOnScreen;

public class IconPosition
{
	private int posX;

	private int posY;

	public int PosX
	{
		get
		{
			return posX;
		}
		set
		{
			posX = value;
		}
	}

	public int PosY
	{
		get
		{
			return posY;
		}
		set
		{
			posY = value;
		}
	}

	public CommandType CmdType { get; private set; }

	public IconPosition(CommandType _cmd)
	{
		CmdType = _cmd;
	}
}
