using System;
using System.Linq;
using System.Threading;
using MCUFWUpdateLibrary;
using MonitorControlLibrary;

namespace GamingMonitor.Monitor;

public class MCUUpdater
{
	private enum WorkingStatus
	{
		Idle,
		Running
	}

	public enum CheckFileStatus
	{
		ReadFileFail,
		ReadFileSuccess,
		NotSupportNUC1261,
		FileFormatNotMatch
	}

	public delegate void dlg_OnUpdateDone(int result);

	private MCUFWUpdateLibrary.DeviceUnit deviceUnit;

	private Thread fwThread;

	private AutoResetEvent fwResetEvent;

	private object fwLock = new object();

	private WorkingStatus curWorkingStatus = WorkingStatus.Running;

	private bool isUpdating;

	private object updatelock = new object();

	private bool isRunning;

	private IntPtr curHwnd = IntPtr.Zero;

	private int curDevIndex;

	private int curModelIndex;

	private string curPath = string.Empty;

	private static MCUUpdater instance;

	public event dlg_OnUpdateDone OnUpdateDone;

	public static MCUUpdater GetInstance()
	{
		if (instance == null)
		{
			instance = new MCUUpdater();
		}
		return instance;
	}

	public MCUUpdater()
	{
		deviceUnit = new MCUFWUpdateLibrary.DeviceUnit();
	}

	public bool Init(MonitorFactory.ModelType model, int index)
	{
		bool result = deviceUnit.Initialize(model, index);
		curDevIndex = index;
		curModelIndex = (int)model;
		return result;
	}

	public void Release()
	{
		deviceUnit.Release();
	}

	public bool IsFWUpdating()
	{
		return isUpdating;
	}

	public string GetVersion()
	{
		try
		{
			string source = deviceUnit.GetMCUVersion(curDevIndex).ToString("X2");
			string text = string.Empty;
			for (int i = 0; i < source.ToArray().Length; i++)
			{
				text = ((i >= source.ToArray().Length - 1) ? (text + source.ToArray()[i]) : (text + source.ToArray()[i] + "."));
			}
			return text;
		}
		catch (Exception)
		{
			return "Unknow";
		}
	}

	public CheckFileStatus OpenFile(string path)
	{
		if ((deviceUnit.GetMCUPartNumber(curDevIndex) & 0xFFFFFF00u) == 18895360 && !deviceUnit.CheckFile(path))
		{
			return CheckFileStatus.NotSupportNUC1261;
		}
		if (!deviceUnit.CheckFile(path))
		{
			return CheckFileStatus.ReadFileFail;
		}
		if (deviceUnit.IsCheckModel(curModelIndex) && !deviceUnit.CheckModelIndexInFile(path, curModelIndex + 48))
		{
			return CheckFileStatus.FileFormatNotMatch;
		}
		curPath = path;
		return CheckFileStatus.ReadFileSuccess;
	}

	public bool StartMCUUpdate(IntPtr hWnd)
	{
		lock (updatelock)
		{
			curHwnd = hWnd;
			if (curWorkingStatus == WorkingStatus.Running && !isUpdating)
			{
				Console.WriteLine("FW thread running:" + isRunning);
				NotifyThread();
				return true;
			}
			return false;
		}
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
					IntPtr hWnd = curHwnd;
					string path = curPath;
					int num = 0;
					isUpdating = true;
					num = deviceUnit.UpdateFW(path, hWnd, index);
					if (this.OnUpdateDone != null)
					{
						this.OnUpdateDone(num);
					}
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
