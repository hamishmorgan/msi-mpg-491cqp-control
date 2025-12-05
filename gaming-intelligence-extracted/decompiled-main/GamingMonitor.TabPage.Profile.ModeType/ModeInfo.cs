using System.ComponentModel;

namespace GamingMonitor.TabPage.Profile.ModeType;

public class ModeInfo : INotifyPropertyChanged
{
	private string name;

	private PageFactory.ModeType type;

	private bool enabled = true;

	public string Name => name;

	public PageFactory.ModeType Type => type;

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

	public event PropertyChangedEventHandler PropertyChanged;

	public ModeInfo(string _name, PageFactory.ModeType _type)
	{
		name = _name;
		type = _type;
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
