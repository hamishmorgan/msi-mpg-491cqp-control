using System.ComponentModel;
using System.Drawing;

namespace GamingMonitor.TabPage.Control.AIMenu;

public class AppItem : INotifyPropertyChanged
{
	private string fileName;

	private Icon icon;

	private string path = string.Empty;

	private AppType type;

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

	public event PropertyChangedEventHandler PropertyChanged;

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
