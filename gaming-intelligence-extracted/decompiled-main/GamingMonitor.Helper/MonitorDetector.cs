using System;
using System.Threading;
using MonitorControlLibrary.Helper;

namespace GamingMonitor.Helper;

internal class MonitorDetector
{
	public delegate void dlg_Detected(bool isDetected);

	public delegate void dlg_StartupDetected(bool isDetected);

	private enum State
	{
		Running,
		Idle
	}

	private bool IsTrdRunning = true;

	private Thread TrdRun;

	private AutoResetEvent mResetEvnt = new AutoResetEvent(initialState: false);

	private object LockObj = new object();

	private object LockStateObj = new object();

	private State CurState;

	private static MonitorDetector instance;

	public event dlg_Detected OnDetected;

	public event dlg_StartupDetected OnStartupDetected;

	public static MonitorDetector GetInstance()
	{
		if (instance == null)
		{
			instance = new MonitorDetector();
		}
		return instance;
	}

	public void Start()
	{
		StartThread();
	}

	public void Dispose()
	{
		try
		{
			IsTrdRunning = false;
			if (mResetEvnt != null)
			{
				mResetEvnt.Dispose();
			}
			CloseThread();
		}
		catch (Exception)
		{
		}
	}

	public void ChangeStatus(bool isRunning)
	{
		lock (LockStateObj)
		{
			if (isRunning)
			{
				CurState = State.Running;
			}
			else
			{
				CurState = State.Idle;
			}
		}
	}

	public void DeviceChanged()
	{
		OnDeviceChanged();
	}

	private void Run()
	{
		try
		{
			MonitorHelper.Initialize();
			bool isDetected = MonitorHelper.IsDetected();
			if (this.OnStartupDetected != null)
			{
				this.OnStartupDetected(isDetected);
			}
			while (IsTrdRunning)
			{
				mResetEvnt.WaitOne();
				if (CurState == State.Running && MonitorHelper.CheckDeviceChanged())
				{
					isDetected = MonitorHelper.IsDetected();
					Console.WriteLine("On Detect Device Change");
					if (this.OnDetected != null)
					{
						this.OnDetected(isDetected);
					}
				}
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (ObjectDisposedException)
		{
		}
	}

	private void OnDeviceChanged()
	{
		lock (LockObj)
		{
			if (CurState == State.Running)
			{
				NotifyDeviceChanged();
			}
		}
	}

	private void NotifyDeviceChanged()
	{
		try
		{
			mResetEvnt.Set();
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
		TrdRun = new Thread(Run);
		TrdRun.IsBackground = false;
		TrdRun.Start();
	}

	private void CloseThread()
	{
		IsTrdRunning = false;
		if (TrdRun == null || !TrdRun.IsAlive)
		{
			return;
		}
		try
		{
			TrdRun.Abort();
		}
		catch (Exception)
		{
		}
		finally
		{
			TrdRun = null;
			Console.WriteLine("MonitorDetector Thread Close");
		}
	}
}
