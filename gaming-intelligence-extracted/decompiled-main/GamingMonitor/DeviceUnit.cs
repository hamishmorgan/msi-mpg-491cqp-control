using System;
using System.Threading;
using MonitorControlLibrary;
using MonitorControlLibrary.Helper;

namespace GamingMonitor;

public class DeviceUnit
{
	public enum DeviceStatus
	{
		None,
		Initial,
		Release,
		Select
	}

	private enum State
	{
		Running,
		Idle
	}

	private Thread TrdDll;

	private AutoResetEvent dllResetEvent;

	private bool IsTrdRunning = true;

	private object lockStateObj = new object();

	private object lockObj = new object();

	private State CurrentState;

	private DeviceStatus CurrentDevStatus;

	private DeviceStatus dllStatus;

	private int monitorIndex;

	private MonitorUnit monitorUnit;

	public event EventHandler OnInitialDone;

	public event EventHandler OnGetModelFail;

	public void InitFail()
	{
		if (this.OnGetModelFail != null)
		{
			this.OnGetModelFail(null, null);
		}
	}

	public void InitSuccess()
	{
		if (this.OnInitialDone != null)
		{
			this.OnInitialDone(null, null);
		}
	}

	public void Start()
	{
		monitorUnit = MonitorUnit.GetInstance();
		monitorUnit.OnInitialDone += monitorUnit_OnInitialDone;
		monitorUnit.OnGetModelFail += monitorUnit_OnGetModelFail;
		dllResetEvent = new AutoResetEvent(initialState: false);
		StartThread();
	}

	private void monitorUnit_OnGetModelFail(object sender, EventArgs e)
	{
		dllStatus = DeviceStatus.Release;
		if (this.OnGetModelFail != null)
		{
			this.OnGetModelFail(null, null);
		}
	}

	private void monitorUnit_OnInitialDone(object sender, EventArgs e)
	{
		dllStatus = DeviceStatus.Initial;
		if (this.OnInitialDone != null)
		{
			this.OnInitialDone(sender, e);
		}
	}

	public DeviceStatus GetDllStatus()
	{
		return dllStatus;
	}

	public void SettingChange(DeviceStatus status)
	{
		OnSettingChanged(status, 0);
	}

	public void SelectMonitor(int index)
	{
		OnSettingChanged(DeviceStatus.Select, index);
	}

	public void Dispose()
	{
		IsTrdRunning = false;
		dllResetEvent.Dispose();
		monitorUnit.Release();
		CloseThread();
	}

	public void ChangeStatus(bool isRunning)
	{
		lock (lockStateObj)
		{
			if (isRunning)
			{
				CurrentState = State.Running;
			}
			else
			{
				CurrentState = State.Idle;
			}
		}
	}

	private void ClearCurrentSetting()
	{
		lock (lockObj)
		{
			monitorIndex = 0;
			CurrentDevStatus = DeviceStatus.None;
		}
	}

	private void OnSettingChanged(DeviceStatus status, int index)
	{
		lock (lockObj)
		{
			try
			{
				CurrentDevStatus = status;
				monitorIndex = index;
				if (CurrentState == State.Running)
				{
					NotifyThread();
				}
			}
			catch
			{
			}
		}
	}

	private void NotifyThread()
	{
		try
		{
			dllResetEvent.Set();
		}
		catch (ObjectDisposedException)
		{
		}
		catch
		{
		}
	}

	private void StartThread()
	{
		IsTrdRunning = true;
		TrdDll = new Thread(RunInit);
		TrdDll.IsBackground = true;
		TrdDll.Start();
	}

	private void CloseThread()
	{
		IsTrdRunning = false;
		if (TrdDll == null || !TrdDll.IsAlive)
		{
			return;
		}
		try
		{
			TrdDll.Abort();
		}
		catch
		{
		}
		finally
		{
			TrdDll = null;
		}
	}

	private void RunInit()
	{
		try
		{
			while (IsTrdRunning)
			{
				dllResetEvent.WaitOne();
				try
				{
					LogHelper.ConsoleLog("Start Device Unit init lib:");
					if (CurrentState == State.Running)
					{
						dllStatus = DeviceStatus.Release;
						DeviceStatus currentDevStatus = CurrentDevStatus;
						int number = monitorIndex;
						ClearCurrentSetting();
						LogHelper.ConsoleLog("Inside Device Unit init lib devState:" + currentDevStatus);
						switch (currentDevStatus)
						{
						case DeviceStatus.Initial:
							monitorUnit.Initialize();
							break;
						case DeviceStatus.Release:
							monitorUnit.Release();
							break;
						case DeviceStatus.Select:
							monitorUnit.InitMonitor(number);
							break;
						}
						LogHelper.ConsoleLog("End Device Unit init lib:");
					}
				}
				catch (Exception ex)
				{
					LogHelper.ConsoleLog("Inside Device Unit init lib:" + ex.Message);
				}
			}
		}
		catch (Exception ex2)
		{
			LogHelper.ConsoleLog("Outside Device Unit init lib:" + ex2.Message);
			Console.WriteLine(ex2.Message);
		}
	}
}
