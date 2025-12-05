using System.ComponentModel;

namespace GamingMonitor.SettingPage;

public class BaseKey : INotifyPropertyChanged
{
	private string keyName;

	private int keyValue;

	public string KeyName
	{
		get
		{
			return keyName;
		}
		set
		{
			keyName = value;
			OnPropertyChanged("KeyName");
		}
	}

	public int KeyValue
	{
		get
		{
			return keyValue;
		}
		set
		{
			keyValue = value;
			OnPropertyChanged("KeyValue");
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
