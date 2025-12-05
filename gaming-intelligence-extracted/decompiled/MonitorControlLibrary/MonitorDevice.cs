namespace MonitorControlLibrary;

public class MonitorDevice
{
	public enum status
	{
		Initial,
		Release
	}

	public status DeviceStatus = status.Release;

	public int id;

	public int model = -1;

	public int uartVersion;

	public string edid = string.Empty;

	public void SetStatus(status _status)
	{
		DeviceStatus = _status;
	}

	public MonitorDevice(status curStatus, int _id, int _model, int UARTVersion)
	{
		DeviceStatus = curStatus;
		id = _id;
		model = _model;
		uartVersion = UARTVersion;
	}
}
