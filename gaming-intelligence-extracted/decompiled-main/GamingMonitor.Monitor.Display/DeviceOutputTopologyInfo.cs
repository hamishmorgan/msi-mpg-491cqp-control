namespace GamingMonitor.Monitor.Display;

public class DeviceOutputTopologyInfo
{
	public DisplayUtil.DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY OutputTopology { get; }

	public string FriendlyName { get; }

	public DeviceOutputTopologyInfo(DisplayUtil.DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY _outputTopology, string _friendlyName)
	{
		OutputTopology = _outputTopology;
		FriendlyName = _friendlyName;
	}
}
