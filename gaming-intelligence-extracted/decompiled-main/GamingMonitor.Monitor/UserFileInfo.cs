using System;
using System.ComponentModel;

namespace GamingMonitor.Monitor;

public class UserFileInfo : INotifyPropertyChanged
{
	private string userName = string.Empty;

	private string profileName = string.Empty;

	private string imagePath = string.Empty;

	private bool mouseOver;

	private Guid fileGuid;

	private int _ID;

	private bool addBtnVisible;

	private bool btnVisible = true;

	public string UserName
	{
		get
		{
			return userName;
		}
		set
		{
			userName = value;
			OnPropertyChanged("UserName");
		}
	}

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

	public string ImagePath
	{
		get
		{
			return imagePath;
		}
		set
		{
			imagePath = value;
			OnPropertyChanged("ImagePath");
		}
	}

	public bool MouseOver
	{
		get
		{
			return mouseOver;
		}
		set
		{
			mouseOver = value;
			OnPropertyChanged("MouseOver");
		}
	}

	public Guid FileGuid
	{
		get
		{
			return fileGuid;
		}
		set
		{
			fileGuid = value;
		}
	}

	public int ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
			OnPropertyChanged("ID");
		}
	}

	public bool AddBtnVisible
	{
		get
		{
			return addBtnVisible;
		}
		set
		{
			addBtnVisible = value;
			OnPropertyChanged("AddBtnVisible");
		}
	}

	public bool BtnVisible
	{
		get
		{
			return btnVisible;
		}
		set
		{
			btnVisible = value;
			OnPropertyChanged("BtnVisible");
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
