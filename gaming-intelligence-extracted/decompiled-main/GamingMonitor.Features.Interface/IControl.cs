using System;
using MonitorControlLibrary;

namespace GamingMonitor.Features.Interface;

internal interface IControl
{
	event EventHandler OnControlEvent;

	void Select();

	void Unselect();

	void Close();

	void ReceiveMessage(int msg, IntPtr wParam, IntPtr lParam);

	void ChangeLayout(MonitorFactory.ModelType model);
}
