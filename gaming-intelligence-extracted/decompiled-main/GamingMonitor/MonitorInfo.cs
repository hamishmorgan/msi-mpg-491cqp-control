using System.ComponentModel;

namespace GamingMonitor;

public class MonitorInfo : INotifyPropertyChanged
{
	private string id;

	private int index;

	public string ID
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
			OnPropertyChanged("ID");
		}
	}

	public int Index
	{
		get
		{
			return index;
		}
		set
		{
			index = value;
			OnPropertyChanged("Index");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public MonitorInfo(int _index, string _id)
	{
		index = _index;
		id = _id;
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
