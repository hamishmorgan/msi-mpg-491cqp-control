using System.ComponentModel;

namespace GamingMonitor.Features.OneKey;

public class OneKeyFuncInfo : INotifyPropertyChanged
{
	private int funcID;

	private string funcName = string.Empty;

	private bool enabled = true;

	private bool enableWithAdmin = true;

	public int FuncID
	{
		get
		{
			return funcID;
		}
		set
		{
			funcID = value;
			OnPropertyChanged("FuncID");
		}
	}

	public string FuncName
	{
		get
		{
			return funcName;
		}
		set
		{
			funcName = value;
			OnPropertyChanged("FuncName");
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

	public bool EnableWithAdmin
	{
		get
		{
			return enableWithAdmin;
		}
		set
		{
			enableWithAdmin = value;
			OnPropertyChanged("EnableWithAdmin");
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
