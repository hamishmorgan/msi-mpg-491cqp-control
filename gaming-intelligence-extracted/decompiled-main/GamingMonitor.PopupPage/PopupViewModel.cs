using System;
using System.ComponentModel;

namespace GamingMonitor.PopupPage;

internal class PopupViewModel : INotifyPropertyChanged
{
	private string popupContext;

	private MonitorCtrlUnit monitorCtrlUnit;

	public string PopupContext
	{
		get
		{
			return popupContext;
		}
		private set
		{
			popupContext = value;
			OnPropertyChanged("PopupContext");
		}
	}

	public event EventHandler ClosePinCodeWindowEvent;

	public event PropertyChangedEventHandler PropertyChanged;

	public void Init()
	{
		monitorCtrlUnit = MonitorCtrlUnit.GetInstance();
		monitorCtrlUnit.ClosePinCodeWindowsEvent += monitorCtrlUnit_ClosePinCodeWindowsEvent;
	}

	private void monitorCtrlUnit_ClosePinCodeWindowsEvent(object sender, EventArgs e)
	{
		if (this.ClosePinCodeWindowEvent != null)
		{
			this.ClosePinCodeWindowEvent(null, null);
		}
	}

	public void SetPopupContext(string text)
	{
		PopupContext = text;
	}

	public void SetPinCodeStatus(bool accepted)
	{
		monitorCtrlUnit.SetRemotePinCodeStatus(accepted);
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
