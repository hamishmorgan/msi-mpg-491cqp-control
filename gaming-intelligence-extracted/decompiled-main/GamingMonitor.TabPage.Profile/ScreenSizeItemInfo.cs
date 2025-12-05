using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile;

internal class ScreenSizeItemInfo
{
	private MonitorFactory.ModelType model;

	private int uartversion;

	public MonitorFactory.ModelType Model => model;

	public int UARTVersion => uartversion;

	public ScreenSizeItemInfo(MonitorFactory.ModelType _model, int _uartversion)
	{
		model = _model;
		uartversion = _uartversion;
	}
}
