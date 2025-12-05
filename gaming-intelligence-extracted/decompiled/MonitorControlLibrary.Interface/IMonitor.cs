using System;
using System.Collections.Generic;

namespace MonitorControlLibrary.Interface;

public interface IMonitor
{
	event EventHandler OnInitialDone;

	event EventHandler OnGetModelFail;

	bool SendMonitorCommand(CommandType type, int value, int index);

	bool GetMonitorCommand(CommandType type, int index, out int value, out byte[] cmdByte);

	string ConvertCmd(CommandType type);

	int GetMonitors();

	string GetBarCode(int index);

	bool InitMonitor(int number);

	List<int> GetMonitorModelList();

	int GetUARTVersion(int index);

	string GetPanelName(int index);

	bool Initialize();

	bool Release();

	void ClearSpecialCommandCount();

	string GetFWVersion(int index);

	bool GetMonitorStatusCommand(CommandType type, int index, out byte[] cmdByte);

	bool LongCommand(int index, ref byte[] buff, ref byte[] Getbuff, ref byte[] Behbuff);

	bool GetLongCommand(int index, ref byte[] Getbuff, ref byte[] Behbuff, int delayTime);
}
