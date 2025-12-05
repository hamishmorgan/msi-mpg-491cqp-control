using System.ComponentModel;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile.Info;

public class BaseCmd : INotifyPropertyChanged
{
	private CommandType cmdType;

	private int cmdValue;

	public int DelayTime;

	private bool enabled = true;

	private bool visible = true;

	private byte[] cmdByte;

	private bool forCheck;

	public CommandType CmdType
	{
		get
		{
			return cmdType;
		}
		set
		{
			cmdType = value;
			OnPropertyChanged("CmdType");
		}
	}

	public int CmdValue
	{
		get
		{
			return cmdValue;
		}
		set
		{
			cmdValue = value;
			OnPropertyChanged("CmdValue");
		}
	}

	public bool Enabled
	{
		get
		{
			return enabled;
		}
		set
		{
			enabled = value;
			OnPropertyChanged("Enabled");
		}
	}

	public bool Visible
	{
		get
		{
			return visible;
		}
		set
		{
			visible = value;
			OnPropertyChanged("Visible");
		}
	}

	public byte[] CmdByte
	{
		get
		{
			return cmdByte;
		}
		set
		{
			cmdByte = value;
			OnPropertyChanged("CmdByte");
		}
	}

	public bool ForCheck
	{
		get
		{
			return forCheck;
		}
		set
		{
			forCheck = value;
			OnPropertyChanged("ForCheck");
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
