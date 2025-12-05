using MonitorControlLibrary;

namespace GamingMonitor.Monitor.IconOnScreen;

internal class PositionInfo
{
	public CommandType Type { get; private set; }

	public int MaximumPosX { get; private set; }

	public int MaximumPosY { get; private set; }

	public int IconSize { get; private set; }

	public PositionInfo(CommandType _type, int _mx, int _my, int _iconSize)
	{
		Type = _type;
		MaximumPosX = _mx;
		MaximumPosY = _my;
		IconSize = _iconSize;
	}
}
