using System.ComponentModel;
using System.Drawing;
using GamingMonitor.TabPage.Profile;

namespace GamingMonitor.TabPage.Control.AIMenu;

public class AIMenuAppInfo : INotifyPropertyChanged
{
	private string fileName = string.Empty;

	private AppType type;

	private string path = string.Empty;

	private string url = string.Empty;

	private Icon icon;

	private ProfileInfo profile;

	public string FileName
	{
		get
		{
			return fileName;
		}
		set
		{
			fileName = value;
			OnPropertyChanged("FileName");
		}
	}

	public AppType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
			OnPropertyChanged("Type");
		}
	}

	public string Path
	{
		get
		{
			return path;
		}
		set
		{
			path = value;
			OnPropertyChanged("Path");
		}
	}

	public string URL
	{
		get
		{
			return url;
		}
		set
		{
			url = value;
			OnPropertyChanged("URL");
		}
	}

	public Icon Icon
	{
		get
		{
			return icon;
		}
		set
		{
			icon = value;
			OnPropertyChanged("Icon");
		}
	}

	public ProfileInfo Profile
	{
		get
		{
			return profile;
		}
		set
		{
			profile = value;
			OnPropertyChanged("Profile");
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
