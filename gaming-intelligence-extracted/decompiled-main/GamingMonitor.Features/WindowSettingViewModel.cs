using System.Collections.Generic;
using System.ComponentModel;
using GamingMonitor.MutilLanguage;

namespace GamingMonitor.Features;

public class WindowSettingViewModel : INotifyPropertyChanged
{
	private int selectedFunc;

	private List<string> splitWindowList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Window),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Application)
	};

	public int SelectedFunc
	{
		get
		{
			return selectedFunc;
		}
		set
		{
			selectedFunc = value;
			OnPropertyChanged("SelectedFunc");
		}
	}

	public List<string> SplitWindowList
	{
		get
		{
			return splitWindowList;
		}
		set
		{
			splitWindowList = value;
			OnPropertyChanged("SplitWindowList");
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
