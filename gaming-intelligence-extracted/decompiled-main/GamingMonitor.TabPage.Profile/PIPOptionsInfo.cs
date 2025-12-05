using System.ComponentModel;

namespace GamingMonitor.TabPage.Profile;

public class PIPOptionsInfo : INotifyPropertyChanged
{
	private string name;

	private int tag;

	public string Name => name;

	public int Tag => tag;

	public event PropertyChangedEventHandler PropertyChanged;

	public PIPOptionsInfo(string _name, int _tag)
	{
		name = _name;
		tag = _tag;
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
