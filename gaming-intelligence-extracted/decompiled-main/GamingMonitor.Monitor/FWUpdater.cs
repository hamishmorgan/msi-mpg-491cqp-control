using System;
using System.Threading;
using FWUpdaterDll;
using FWUpdaterDll.Interface;
using MonitorControlLibrary;

namespace GamingMonitor.Monitor;

public class FWUpdater
{
	private enum WorkingStatus
	{
		Idle,
		Running
	}

	public delegate void dlg_OnUpdateFailed();

	public delegate void dlg_UpdateToolMiss();

	public delegate void dlg_OnUpdatingStatus(UpdatingStatus status);

	private enum NonSleepThreadState
	{
		NotRunning,
		Running
	}

	private FWDeviceUnit fwDevUint;

	private Thread fwThread;

	private AutoResetEvent fwResetEvent;

	private object fwLock = new object();

	private WorkingStatus curWorkingStatus = WorkingStatus.Running;

	private bool isUpdating;

	private object updatelock = new object();

	private bool isRunning;

	private IntPtr mainHwnd = IntPtr.Zero;

	private int curDevIndex;

	private static FWUpdater instance;

	private bool IsSupport;

	private UpdateType curUpdateType;

	private DeviceUpdateFunction curDevUpdateFunction;

	private MonitorFactory.ModelType curModel;

	private bool IsCheckPanelName;

	private string currPanelName = string.Empty;

	private Thread nonSleepThread;

	private bool IsNonSleepRunning;

	private NonSleepThreadState currentNonSleepState;

	public event dlg_OnUpdateFailed OnUpdateFailed;

	public event dlg_UpdateToolMiss UpdateToolMiss;

	public event dlg_OnUpdatingStatus OnUpdatingStatus;

	public void StartNonSleep()
	{
		if (nonSleepThread == null)
		{
			IsNonSleepRunning = true;
			nonSleepThread = new Thread(nonSleepRun);
			nonSleepThread.Start();
		}
	}

	public void StopNonSleep()
	{
		IsNonSleepRunning = false;
		if (nonSleepThread == null || !nonSleepThread.IsAlive)
		{
			return;
		}
		Console.WriteLine("stop non sleep FW unit thread--------------------");
		try
		{
			nonSleepThread.Abort();
		}
		catch
		{
		}
		finally
		{
			nonSleepThread = null;
		}
	}

	public void ChangeNonSleepThreadState(bool enable)
	{
		if (enable)
		{
			currentNonSleepState = NonSleepThreadState.Running;
		}
		else
		{
			currentNonSleepState = NonSleepThreadState.NotRunning;
		}
	}

	private void nonSleepRun()
	{
		while (IsNonSleepRunning)
		{
			try
			{
				NativeMethods.PreventSleep();
			}
			catch
			{
			}
			Thread.Sleep(30000);
		}
	}

	public static FWUpdater GetInstance()
	{
		if (instance == null)
		{
			instance = new FWUpdater();
		}
		return instance;
	}

	public FWUpdater()
	{
		fwDevUint = new FWDeviceUnit();
	}

	public void Init(MonitorFactory.ModelType model, string fwVersion, IntPtr hwnd)
	{
		Console.WriteLine("FW unit init--------------------");
		mainHwnd = hwnd;
		IsSupport = fwDevUint.Initialize(model, fwVersion);
		IsCheckPanelName = fwDevUint.CheckModelIsSupportCheckPanelName(model);
		fwDevUint.OnReUpdateFW -= FwDevUint_OnReUpdateFW;
		fwDevUint.OnUpdateFWFailed -= FwDevUint_OnUpdateFWFailed;
		fwDevUint.OnUpdatingStatus -= FwDevUint_OnUpdatingStatus;
		fwDevUint.UpdateToolMiss -= FwDevUint_UpdateToolMiss;
		fwDevUint.OnReUpdateFW += FwDevUint_OnReUpdateFW;
		fwDevUint.OnUpdateFWFailed += FwDevUint_OnUpdateFWFailed;
		fwDevUint.OnUpdatingStatus += FwDevUint_OnUpdatingStatus;
		fwDevUint.UpdateToolMiss += FwDevUint_UpdateToolMiss;
	}

	private void FwDevUint_UpdateToolMiss()
	{
		if (this.UpdateToolMiss != null)
		{
			this.UpdateToolMiss();
		}
	}

	public void Release()
	{
		Console.WriteLine("FW unit release--------------------");
		fwDevUint.OnReUpdateFW -= FwDevUint_OnReUpdateFW;
		fwDevUint.OnUpdateFWFailed -= FwDevUint_OnUpdateFWFailed;
		fwDevUint.OnUpdatingStatus -= FwDevUint_OnUpdatingStatus;
		fwDevUint.UpdateToolMiss -= FwDevUint_UpdateToolMiss;
		fwDevUint.Release();
		Stop();
	}

	public bool CheckSupport(MonitorFactory.ModelType model)
	{
		return fwDevUint.IsSupport(model);
	}

	public bool CheckRealtekScaler(MonitorFactory.ModelType model)
	{
		return fwDevUint.IsRealtekScaler(model);
	}

	public bool InitMysticDll(int index)
	{
		return fwDevUint.InitMysticDll(index);
	}

	public bool IsModelNeedToCheckPanelName()
	{
		return IsCheckPanelName;
	}

	public int CheckFWFileCorrect(string panelName)
	{
		return fwDevUint.CheckFWFileCorrect(panelName);
	}

	public void SetCurrentPanelName(string name)
	{
		currPanelName = name;
	}

	public string GetCurrentPanelName()
	{
		return currPanelName;
	}

	public bool OpenFile(string path, int index)
	{
		return fwDevUint.OpenFWFile(path, index);
	}

	public void SetModelInfo(int modelIndex, string panelName)
	{
		fwDevUint.SetModelInfo(modelIndex, panelName);
	}

	public bool OpenEDIDFile(string path)
	{
		return fwDevUint.OpenEDIDFile(path);
	}

	public string ReceiveMessage(int wParam, int lParam)
	{
		if (wParam == 1)
		{
			return fwDevUint.GetFWSize() + "/" + lParam;
		}
		return string.Empty;
	}

	public void Start()
	{
		isRunning = true;
		if (fwThread == null)
		{
			Console.WriteLine("start FW unit thread--------------------");
			fwResetEvent = new AutoResetEvent(initialState: false);
			fwThread = new Thread(Run);
			fwThread.IsBackground = true;
			fwThread.Start();
		}
	}

	public void Stop()
	{
		isRunning = false;
		if (isUpdating || fwThread == null || !fwThread.IsAlive)
		{
			return;
		}
		Console.WriteLine("stop FW unit thread--------------------");
		try
		{
			if (fwResetEvent != null)
			{
				fwResetEvent.Dispose();
			}
		}
		catch
		{
		}
		try
		{
			fwThread.Abort();
		}
		catch
		{
		}
		finally
		{
			fwThread = null;
		}
	}

	public UpdateType GetCurUpdateType()
	{
		return curUpdateType;
	}

	public bool IsFWUpdating()
	{
		return isUpdating;
	}

	public DeviceUpdateFunction CheckSupportFunction(MonitorFactory.ModelType model)
	{
		return fwDevUint.CheckFunction(model);
	}

	public bool StartUpdateFW(int index, UpdateType type, MonitorFactory.ModelType model)
	{
		lock (updatelock)
		{
			curDevIndex = index;
			curUpdateType = type;
			curModel = model;
			if (curWorkingStatus == WorkingStatus.Running && !isUpdating)
			{
				Console.WriteLine("FW thread running:" + isRunning);
				StartNonSleep();
				NotifyThread();
				return true;
			}
			return false;
		}
	}

	public bool GetFWFileVersion(string path, int index, out int version)
	{
		return fwDevUint.GetFWFileVersion(path, index, out version);
	}

	public double GetFWSize(int value)
	{
		UpdateType updateType = curUpdateType;
		if (updateType == UpdateType.UpdateFWAndEDIDWithoutBackup || updateType == UpdateType.UpdateFWAndEDIDWithBackupColor)
		{
			return (double)value / (double)fwDevUint.GetFWSize() * 97.0;
		}
		return (double)value / (double)fwDevUint.GetFWSize() * 98.0;
	}

	public void ChangeStatus(bool isRunning)
	{
		lock (fwLock)
		{
			if (isRunning)
			{
				curWorkingStatus = WorkingStatus.Running;
			}
			else
			{
				curWorkingStatus = WorkingStatus.Idle;
			}
		}
	}

	private void NotifyThread()
	{
		try
		{
			fwResetEvent.Set();
		}
		catch (ObjectDisposedException)
		{
		}
		catch
		{
		}
	}

	private void FwDevUint_OnUpdatingStatus(UpdatingStatus status)
	{
		if (this.OnUpdatingStatus != null)
		{
			this.OnUpdatingStatus(status);
		}
	}

	private void FwDevUint_OnUpdateFWFailed()
	{
		if (this.OnUpdateFailed != null)
		{
			this.OnUpdateFailed();
		}
	}

	private void FwDevUint_OnReUpdateFW()
	{
	}

	private void Run()
	{
		while (isRunning)
		{
			fwResetEvent.WaitOne();
			try
			{
				if (curWorkingStatus != WorkingStatus.Idle && !isUpdating)
				{
					int index = curDevIndex;
					UpdateType type = curUpdateType;
					MonitorFactory.ModelType model = curModel;
					isUpdating = true;
					fwDevUint.UpdateFW(mainHwnd, index, type, model);
					isUpdating = false;
					Console.WriteLine("Update Done");
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("FW Thread crush:" + ex.Message);
			}
		}
	}
}
