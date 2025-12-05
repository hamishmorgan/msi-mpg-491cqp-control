using System;
using System.Threading;
using JoystickLibrary.JoystickControl;
using MonitorControlLibrary;

namespace GamingMonitor.Monitor.Joystick;

internal class JoystickLibraryUnit
{
	public enum LibraryStatus
	{
		None,
		Initial,
		Release,
		ChangeMonitor
	}

	private enum State
	{
		Running,
		Idle
	}

	private Thread TrdDll;

	private AutoResetEvent dllResetEvent;

	private bool IsTrdRunning = true;

	private JoystickUnit joystickUnit;

	private LibraryStatus curLibraryStatus;

	private State CurrentState;

	private MonitorFactory.ModelType curModelType = MonitorFactory.ModelType.None;

	private object lockObj = new object();

	private object lockStateObj = new object();

	private static JoystickLibraryUnit instance;

	public static JoystickLibraryUnit GetInstance()
	{
		if (instance == null)
		{
			instance = new JoystickLibraryUnit();
		}
		return instance;
	}

	public void Start()
	{
		joystickUnit = JoystickUnit.GetInstance();
		dllResetEvent = new AutoResetEvent(initialState: false);
		StartThread();
	}

	public void Dispose()
	{
		IsTrdRunning = false;
		if (dllResetEvent != null)
		{
			dllResetEvent.Dispose();
		}
		if (joystickUnit != null)
		{
			joystickUnit.Release();
		}
		CloseThread();
	}

	public void Init(MonitorFactory.ModelType model)
	{
		SettingChange(LibraryStatus.Initial, model);
	}

	public void ReleaseSDK()
	{
		SettingChange(LibraryStatus.Release);
	}

	public LibraryStatus GetLibraryStatus()
	{
		return curLibraryStatus;
	}

	public void SettingChange(LibraryStatus status, MonitorFactory.ModelType model)
	{
		OnSettingChanged(status, model);
	}

	public void SettingChange(LibraryStatus status)
	{
		OnSettingChanged(status);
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
			curModelType = MonitorFactory.ModelType.None;
			curLibraryStatus = LibraryStatus.None;
		}
	}

	private void OnSettingChanged(LibraryStatus status, MonitorFactory.ModelType model)
	{
		lock (lockObj)
		{
			try
			{
				curLibraryStatus = status;
				curModelType = model;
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

	private void OnSettingChanged(LibraryStatus status)
	{
		lock (lockObj)
		{
			try
			{
				curLibraryStatus = status;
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

	private void StartThread()
	{
		IsTrdRunning = true;
		TrdDll = new Thread(Run);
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

	private void Run()
	{
		try
		{
			while (IsTrdRunning)
			{
				dllResetEvent.WaitOne();
				if (CurrentState == State.Running)
				{
					LibraryStatus libraryStatus = curLibraryStatus;
					MonitorFactory.ModelType model = curModelType;
					ClearCurrentSetting();
					switch (libraryStatus)
					{
					case LibraryStatus.Initial:
						joystickUnit.Initialize(model);
						Console.WriteLine("joystickUnit.Initialize");
						break;
					case LibraryStatus.Release:
						joystickUnit.Release();
						Console.WriteLine("joystickUnit.Release");
						break;
					case LibraryStatus.ChangeMonitor:
						joystickUnit.ChangeMonitor(model);
						Console.WriteLine("joystickUnit.ChangeMonitor");
						break;
					}
				}
			}
		}
		catch
		{
		}
	}
}
