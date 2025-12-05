using System.ComponentModel;
using MonitorControlLibrary;

namespace GamingMonitor.SettingPage;

public class BaseHotkeySetting : INotifyPropertyChanged
{
	private CommandType osdFunction;

	private BaseKey virtualKey = new BaseKey();

	private BaseKey modifierKey = new BaseKey();

	private string combination = "None";

	private int hotkeyID;

	private bool shiftSelected;

	private bool altSelected;

	private bool ctrlSelected;

	private string functionName;

	private bool functionEnabled = true;

	public CommandType OSDFunction
	{
		get
		{
			return osdFunction;
		}
		set
		{
			osdFunction = value;
			OnPropertyChanged("OSDFunction");
		}
	}

	public BaseKey VirtualKey
	{
		get
		{
			return virtualKey;
		}
		set
		{
			virtualKey = value;
			OnPropertyChanged("VirtualKey");
		}
	}

	public BaseKey ModifierKey
	{
		get
		{
			return modifierKey;
		}
		set
		{
			modifierKey = value;
			OnPropertyChanged("ModifierKey");
		}
	}

	public string Combination
	{
		get
		{
			return combination;
		}
		set
		{
			combination = value;
			OnPropertyChanged("Combination");
		}
	}

	public int HotkeyID
	{
		get
		{
			return hotkeyID;
		}
		set
		{
			hotkeyID = value;
			OnPropertyChanged("HotkeyID");
		}
	}

	public bool ShiftSelected
	{
		get
		{
			return shiftSelected;
		}
		set
		{
			shiftSelected = value;
			OnPropertyChanged("ShiftSelected");
		}
	}

	public bool AltSelected
	{
		get
		{
			return altSelected;
		}
		set
		{
			altSelected = value;
			OnPropertyChanged("AltSelected");
		}
	}

	public bool CtrlSelected
	{
		get
		{
			return ctrlSelected;
		}
		set
		{
			ctrlSelected = value;
			OnPropertyChanged("CtrlSelected");
		}
	}

	public string FunctionName
	{
		get
		{
			return functionName;
		}
		set
		{
			functionName = value;
			OnPropertyChanged("FunctionName");
		}
	}

	public bool FunctionEnabled
	{
		get
		{
			return functionEnabled;
		}
		set
		{
			functionEnabled = value;
			OnPropertyChanged("FunctionEnabled");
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
