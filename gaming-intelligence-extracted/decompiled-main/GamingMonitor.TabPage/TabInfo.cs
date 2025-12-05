using System.ComponentModel;
using GamingMonitor.TabPage.Profile;

namespace GamingMonitor.TabPage;

public class TabInfo : INotifyPropertyChanged
{
	private PageFactory.PageType type;

	private ProfileInfo info;

	private string tag;

	private bool tabSelected;

	private bool isEnabled = true;

	public PageFactory.PageType Type => type;

	public ProfileInfo Info
	{
		get
		{
			return info;
		}
		set
		{
			info = value;
			OnPropertyChanged("Info");
		}
	}

	public string Tag
	{
		get
		{
			return tag;
		}
		set
		{
			tag = value;
			OnPropertyChanged("Tag");
		}
	}

	public bool TabSelected
	{
		get
		{
			return tabSelected;
		}
		set
		{
			tabSelected = value;
			OnPropertyChanged("TabSelected");
		}
	}

	public bool IsEnabled
	{
		get
		{
			return isEnabled;
		}
		set
		{
			isEnabled = value;
			OnPropertyChanged("IsEnabled");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public TabInfo(bool _tabSelected, PageFactory.PageType _type, ProfileInfo _info, string _tag)
	{
		Info = _info;
		type = _type;
		TabSelected = _tabSelected;
		Tag = _tag;
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
