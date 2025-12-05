using System.ComponentModel;

namespace GamingMonitor.Features.Joystick.Info;

internal class JoystickDeviceInfo : INotifyPropertyChanged
{
	private string name = string.Empty;

	private string hardwareID = string.Empty;

	public bool FunctionEnable;

	public byte DevicePort;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
			OnPropertyChanged("Name");
		}
	}

	public string HardwareID
	{
		get
		{
			return hardwareID;
		}
		set
		{
			hardwareID = value;
			OnPropertyChanged("HardwareID");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
