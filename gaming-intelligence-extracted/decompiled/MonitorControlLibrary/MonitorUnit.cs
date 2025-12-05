using System;
using System.Collections.Generic;
using MonitorControlLibrary.Helper;
using MonitorControlLibrary.Interface;

namespace MonitorControlLibrary;

public class MonitorUnit
{
	private static IMonitor Moni;

	private static object lockObj = new object();

	private static MonitorUnit Instance;

	private static object insLock = new object();

	public event EventHandler OnInitialDone;

	public event EventHandler OnGetModelFail;

	public static MonitorUnit GetInstance()
	{
		lock (insLock)
		{
			if (Instance == null)
			{
				Instance = new MonitorUnit();
			}
		}
		return Instance;
	}

	public bool Initialize()
	{
		if (Moni != null)
		{
			Moni.OnInitialDone -= Moni_OnInitialDone;
			Moni.OnGetModelFail -= Moni_OnGetModelFail;
			Moni.Release();
		}
		Moni = MonitorFactory.newInstance();
		if (Moni != null)
		{
			Moni.OnInitialDone += Moni_OnInitialDone;
			Moni.OnGetModelFail += Moni_OnGetModelFail;
		}
		if (Moni == null)
		{
			LogHelper.ConsoleLog("MonitorUnit Initialize instance null");
			return false;
		}
		return Moni.Initialize();
	}

	private void Moni_OnGetModelFail(object sender, EventArgs e)
	{
		if (this.OnGetModelFail != null)
		{
			this.OnGetModelFail(null, null);
		}
	}

	private void Moni_OnInitialDone(object sender, EventArgs e)
	{
		if (this.OnInitialDone != null)
		{
			this.OnInitialDone(sender, e);
		}
	}

	public bool Release()
	{
		if (Moni == null)
		{
			return false;
		}
		Moni.OnInitialDone -= Moni_OnInitialDone;
		Moni.OnGetModelFail -= Moni_OnGetModelFail;
		return Moni.Release();
	}

	public void ClearSpecialCommandCount()
	{
		if (Moni != null)
		{
			Moni.ClearSpecialCommandCount();
		}
	}

	public bool SettingChanged(CommandType cmd, int value, int index)
	{
		if (Moni == null)
		{
			return false;
		}
		return Moni.SendMonitorCommand(cmd, value, index);
	}

	public bool GetMonitorStatus(CommandType cmd, int index, out int value, out byte[] cmdByte)
	{
		if (Moni == null)
		{
			value = 0;
			cmdByte = new byte[3];
			return false;
		}
		return Moni.GetMonitorCommand(cmd, index, out value, out cmdByte);
	}

	public int GetMonitors()
	{
		if (Moni == null)
		{
			return 0;
		}
		return Moni.GetMonitors();
	}

	public bool InitMonitor(int number)
	{
		if (Moni == null)
		{
			return false;
		}
		return Moni.InitMonitor(number);
	}

	public string GetBarCode(int index)
	{
		if (Moni == null)
		{
			return string.Empty;
		}
		return Moni.GetBarCode(index);
	}

	public List<int> GetMonitorModelList()
	{
		if (Moni == null)
		{
			return null;
		}
		return Moni.GetMonitorModelList();
	}

	public int GetUARTVersion(int index)
	{
		if (Moni == null)
		{
			return 0;
		}
		return Moni.GetUARTVersion(index);
	}

	public string GetPanelName(int index)
	{
		if (Moni == null)
		{
			return string.Empty;
		}
		return Moni.GetPanelName(index);
	}

	public string GetFWVersion(int index)
	{
		if (Moni == null)
		{
			return string.Empty;
		}
		return Moni.GetFWVersion(index);
	}

	public bool GetMonitorAllStatusCommand(CommandType type, int index, out byte[] cmdByte)
	{
		if (Moni == null)
		{
			cmdByte = null;
			return false;
		}
		return Moni.GetMonitorStatusCommand(type, index, out cmdByte);
	}

	public bool LongCommand(int index, ref byte[] buff, ref byte[] getBuff, ref byte[] behBuff)
	{
		if (Moni == null)
		{
			buff = null;
			getBuff = null;
			behBuff = null;
			return false;
		}
		behBuff = null;
		return Moni.LongCommand(index, ref buff, ref getBuff, ref behBuff);
	}

	public bool GetLongCommand(int index, ref byte[] Getbuff, ref byte[] Behbuff, int delayTime)
	{
		if (Moni == null)
		{
			Getbuff = null;
			return false;
		}
		return Moni.GetLongCommand(index, ref Getbuff, ref Behbuff, delayTime);
	}
}
