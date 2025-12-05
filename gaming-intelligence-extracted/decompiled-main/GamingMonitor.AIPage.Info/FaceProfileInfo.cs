using System.ComponentModel;
using GamingMonitor.Monitor;

namespace GamingMonitor.AIPage.Info;

internal class FaceProfileInfo : INotifyPropertyChanged
{
	private string profileName = string.Empty;

	private UserFileInfo userFileInfo;

	public string ProfileName
	{
		get
		{
			return profileName;
		}
		set
		{
			profileName = value;
			OnPropertyChanged("ProfileName");
		}
	}

	public UserFileInfo UserFileInfo
	{
		get
		{
			return userFileInfo;
		}
		set
		{
			userFileInfo = value;
			OnPropertyChanged("UserFileInfo");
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
