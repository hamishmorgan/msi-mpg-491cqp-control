using MonitorControlLibrary;

namespace GamingMonitor.TrueColor;

internal class SupportInfo
{
	public MonitorFactory.ModelType Model { get; }

	public DeviceCoordinator.UARTVersionType UARTVersion { get; }

	public SupportInfo(MonitorFactory.ModelType _Model, DeviceCoordinator.UARTVersionType _UARTVersion)
	{
		Model = _Model;
		UARTVersion = _UARTVersion;
	}
}
