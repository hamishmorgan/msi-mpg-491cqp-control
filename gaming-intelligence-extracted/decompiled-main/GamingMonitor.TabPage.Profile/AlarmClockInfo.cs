using System.ComponentModel;

namespace GamingMonitor.TabPage.Profile;

public class AlarmClockInfo : INotifyPropertyChanged
{
	private int id;

	private int min;

	private int sec;

	public int ID => id;

	public int Min
	{
		get
		{
			return min;
		}
		set
		{
			min = value;
			OnPropertyChanged("Min");
		}
	}

	public int Sec
	{
		get
		{
			return sec;
		}
		set
		{
			sec = value;
			OnPropertyChanged("Sec");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public AlarmClockInfo(int _id, int _min, int _sec)
	{
		id = _id;
		Min = _min;
		Sec = _sec;
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
