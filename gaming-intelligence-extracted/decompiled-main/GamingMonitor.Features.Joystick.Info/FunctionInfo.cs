using System.Collections.ObjectModel;
using System.ComponentModel;

namespace GamingMonitor.Features.Joystick.Info;

internal class FunctionInfo : INotifyPropertyChanged
{
	private string name;

	private int macokeyID;

	private bool isSelected;

	private ObservableCollection<ButtonInfo> hotkey;

	private string hotkeySet = string.Empty;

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

	public int MacrokeyID
	{
		get
		{
			return macokeyID;
		}
		set
		{
			macokeyID = value;
			OnPropertyChanged("MacrokeyID");
		}
	}

	public bool IsSelected
	{
		get
		{
			return isSelected;
		}
		set
		{
			isSelected = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public ObservableCollection<ButtonInfo> Hotkey
	{
		get
		{
			return hotkey;
		}
		set
		{
			hotkey = value;
			OnPropertyChanged("Hotkey");
		}
	}

	public string HotkeySet
	{
		get
		{
			return hotkeySet;
		}
		set
		{
			hotkeySet = value;
			OnPropertyChanged("HotkeySet");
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
