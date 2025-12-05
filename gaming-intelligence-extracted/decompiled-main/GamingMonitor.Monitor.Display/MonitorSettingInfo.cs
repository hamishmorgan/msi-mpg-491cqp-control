namespace GamingMonitor.Monitor.Display;

public class MonitorSettingInfo
{
	private DisplaySettings settings;

	private string friendlyName;

	public DisplaySettings Settings => settings;

	public string FriendlyName => friendlyName;

	public MonitorSettingInfo(DisplaySettings _settings, string _friendlyName)
	{
		settings = _settings;
		friendlyName = _friendlyName;
	}
}
