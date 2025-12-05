using System;
using System.Collections.Generic;
using System.Text;
using MonitorControlLibrary.Interface;

namespace MonitorControlLibrary;

internal class MonitorControl : IMonitor
{
	private Nuvoton nuvoton;

	public event EventHandler OnInitialDone;

	public event EventHandler OnGetModelFail;

	public MonitorControl()
	{
		nuvoton = new Nuvoton();
		nuvoton.OnInitialDone += fintek_OnInitialDone;
		nuvoton.OnGetModelFail += nuvoton_OnGetModelFail;
	}

	private void nuvoton_OnGetModelFail(object sender, EventArgs e)
	{
		if (this.OnGetModelFail != null)
		{
			this.OnGetModelFail(null, null);
		}
	}

	private void fintek_OnInitialDone(object sender, EventArgs e)
	{
		if (this.OnInitialDone != null)
		{
			this.OnInitialDone(sender, e);
		}
	}

	public bool Initialize()
	{
		return nuvoton.Init();
	}

	public bool Release()
	{
		return nuvoton.Release();
	}

	public void ClearSpecialCommandCount()
	{
		nuvoton.ClearSpecialCommandCount();
	}

	public bool SendMonitorCommand(CommandType type, int value, int index)
	{
		return nuvoton.SendUartCommand(type, value, index);
	}

	public bool GetMonitorCommand(CommandType type, int index, out int value, out byte[] cmdByte)
	{
		return nuvoton.GetUartCommand(type, index, out value, out cmdByte);
	}

	public string ConvertCmd(CommandType type)
	{
		return Encoding.Default.GetString(nuvoton.SetCmdDictionary[type]);
	}

	public int GetMonitors()
	{
		return nuvoton.GetMonitorNumber();
	}

	public bool InitMonitor(int number)
	{
		return nuvoton.InitMonitor(number);
	}

	public string GetBarCode(int index)
	{
		return nuvoton.GetEDID(index);
	}

	public List<int> GetMonitorModelList()
	{
		return nuvoton.GetMonitorModelList();
	}

	public int GetUARTVersion(int index)
	{
		return nuvoton.GetUARTVersion(index);
	}

	public string GetPanelName(int index)
	{
		return nuvoton.GetPanelName(index);
	}

	public string GetFWVersion(int index)
	{
		return nuvoton.GetFWVersion(index);
	}

	public bool GetMonitorStatusCommand(CommandType type, int index, out byte[] cmdByte)
	{
		return nuvoton.GetAllValueUartCommand(type, index, out cmdByte);
	}

	public bool LongCommand(int index, ref byte[] buff, ref byte[] Getbuff, ref byte[] Behbuff)
	{
		return nuvoton.LongCMD(index, ref buff, ref Getbuff, ref Behbuff);
	}

	public bool GetLongCommand(int index, ref byte[] Getbuff, ref byte[] Behbuff, int delayTime)
	{
		return nuvoton.GetLongCMD(index, ref Getbuff, ref Behbuff, delayTime);
	}
}
