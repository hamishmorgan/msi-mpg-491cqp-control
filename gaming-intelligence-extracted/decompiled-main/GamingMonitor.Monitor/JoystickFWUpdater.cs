using System;
using System.IO;
using System.Threading;
using JoystickFWUpdateLibrary;
using MonitorControlLibrary;

namespace GamingMonitor.Monitor;

public class JoystickFWUpdater
{
	private enum WorkingStatus
	{
		Idle,
		Running
	}

	public delegate void dlg_OnUpdateDone(bool result);

	public enum CheckFileStatus
	{
		ReadFileFail,
		ReadFileSuccess,
		ChipVersionLateThanFile,
		ChipVersionIsLatest
	}

	private JoystickFWUpdateLibrary.DeviceUnit deviceUnit;

	private Thread fwThread;

	private AutoResetEvent fwResetEvent;

	private object fwLock = new object();

	private WorkingStatus curWorkingStatus = WorkingStatus.Running;

	private bool isUpdating;

	private object updatelock = new object();

	private bool isRunning;

	private IntPtr curHwnd = IntPtr.Zero;

	private int curDevIndex;

	private string curFilePath = string.Empty;

	private static JoystickFWUpdater instance;

	private long size;

	private int updateCount;

	private int portAVer;

	private int portBVer;

	private int curFileVersion;

	public event dlg_OnUpdateDone OnUpdateDone;

	public static JoystickFWUpdater GetInstance()
	{
		if (instance == null)
		{
			instance = new JoystickFWUpdater();
		}
		return instance;
	}

	public JoystickFWUpdater()
	{
		deviceUnit = new JoystickFWUpdateLibrary.DeviceUnit();
	}

	public bool Init(MonitorFactory.ModelType model, int index)
	{
		bool result = deviceUnit.Initialize(model, index);
		curDevIndex = index;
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

	public int GetFileSize()
	{
		return (int)size;
	}

	public int GetUpdatedDevice()
	{
		return updateCount;
	}

	public bool ReadVersion(IntPtr hWnd)
	{
		if (deviceUnit.GetFirmwareVersion(hWnd, curDevIndex, 78, ref portBVer) == 0)
		{
			return false;
		}
		if (deviceUnit.GetFirmwareVersion(hWnd, curDevIndex, 79, ref portAVer) == 0)
		{
			return false;
		}
		return true;
	}

	public int GetPortAVersion()
	{
		return portAVer;
	}

	public int GetPortBVersion()
	{
		return portBVer;
	}

	public CheckFileStatus OpenFile(string path, IntPtr hWnd)
	{
		FileInfo fileInfo = new FileInfo(path);
		size = fileInfo.Length;
		curFilePath = string.Empty;
		curFileVersion = 0;
		updateCount = 0;
		byte SlaveAddr = 0;
		if (!deviceUnit.CheckFileName(fileInfo.Name))
		{
			return CheckFileStatus.ReadFileFail;
		}
		if (deviceUnit.CheckFirmwareFile(path, curDevIndex, hWnd, ref SlaveAddr) == 1)
		{
			if (portAVer > SlaveAddr || portBVer > SlaveAddr)
			{
				return CheckFileStatus.ChipVersionLateThanFile;
			}
			if (portAVer < SlaveAddr)
			{
				updateCount++;
			}
			if (portBVer < SlaveAddr)
			{
				updateCount++;
			}
			if (updateCount != 0)
			{
				curFilePath = path;
				curFileVersion = SlaveAddr;
				updateCount *= 2;
				return CheckFileStatus.ReadFileSuccess;
			}
			return CheckFileStatus.ChipVersionIsLatest;
		}
		return CheckFileStatus.ReadFileFail;
	}

	public bool StartFWpdate(IntPtr hWnd)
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

	private bool TryUpdateFW(string filePath, int monitorIndex, IntPtr hWnd, int fileVersion)
	{
		for (int i = 78; i <= 79; i++)
		{
			int version = 0;
			deviceUnit.GetFirmwareVersion(hWnd, monitorIndex, (byte)i, ref version);
			if (version < fileVersion && deviceUnit.FirmwareUpdate(filePath, monitorIndex, hWnd, (byte)i) == 0)
			{
				return false;
			}
		}
		return true;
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
					int monitorIndex = curDevIndex;
					IntPtr hWnd = curHwnd;
					string filePath = curFilePath;
					int fileVersion = curFileVersion;
					isUpdating = true;
					bool result = TryUpdateFW(filePath, monitorIndex, hWnd, fileVersion);
					if (this.OnUpdateDone != null)
					{
						this.OnUpdateDone(result);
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
