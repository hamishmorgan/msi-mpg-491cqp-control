using System;

namespace GamingMonitor.Interface;

public interface IMonitorCmd
{
	event EventHandler OnGetMonitorStatus;

	event EventHandler OnApplySettingDone;

	event EventHandler OnOneSettingDone;

	event EventHandler OnInitialDone;

	void Start();

	void SendCommand(CMDs cmds, int index);

	void GetMonitorStatus(CMDs cmds, int index);

	void ChangeStatus(bool isRunning);

	int GetMonitors();

	void ChangeMonitor(int number);

	void Dispose();

	void Initial();

	void Release();

	bool IsDllInitial();
}
