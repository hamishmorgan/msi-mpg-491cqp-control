using System.Collections.Generic;
using MonitorControlLibrary;

namespace GamingMonitor.Monitor.IconOnScreen;

internal class SupportPosInfo
{
	public int Version { get; }

	public List<CommandType> PosType { get; }

	public SupportPosInfo(int _version, List<CommandType> _posType)
	{
		Version = _version;
		PosType = _posType;
	}
}
