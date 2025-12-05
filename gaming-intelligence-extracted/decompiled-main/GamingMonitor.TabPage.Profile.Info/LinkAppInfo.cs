using System.ComponentModel;

namespace GamingMonitor.TabPage.Profile.Info;

public class LinkAppInfo : INotifyPropertyChanged
{
	private bool isMouseOver;

	private string path;

	private int index = 1;

	private string fileName;

	private bool btnEnable = true;

	public bool IsMouseOver
	{
		get
		{
			return isMouseOver;
		}
		set
		{
			isMouseOver = value;
			OnPropertyChanged("IsMouseOver");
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

	public bool BtnEnable
	{
		get
		{
			return btnEnable;
		}
		set
		{
			btnEnable = value;
			OnPropertyChanged("BtnEnable");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public LinkAppInfo(string _path)
	{
		Path = _path;
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
