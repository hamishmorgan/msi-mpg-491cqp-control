using System;
using System.Windows.Threading;

namespace GamingMonitor.Monitor.Display;

internal class RefreshRateHandler
{
	private DispatcherTimer ShowRefreshRateTimer = new DispatcherTimer();

	private static RefreshRateHandler instance;

	public event EventHandler EndShowEvent;

	public event EventHandler SendRefreshRate;

	public static RefreshRateHandler GetInstance()
	{
		if (instance == null)
		{
			instance = new RefreshRateHandler();
		}
		return instance;
	}

	public void Init()
	{
	}

	public void Stop()
	{
	}

	public void SendRefreshRateCmd()
	{
		if (this.SendRefreshRate != null)
		{
			this.SendRefreshRate(null, null);
		}
	}

	private void ShowRefreshRateTimer_Tick(object sender, EventArgs e)
	{
		if (this.EndShowEvent != null)
		{
			this.EndShowEvent(null, null);
		}
	}
}
