using System.ComponentModel;
using System.Windows.Media;

namespace GamingMonitor.TabPage.Control;

public class BaseRadioBtn : INotifyPropertyChanged
{
	private bool isChecked;

	private string tag;

	private ImageBrush background;

	private string content;

	public bool IsChecked
	{
		get
		{
			return isChecked;
		}
		set
		{
			isChecked = value;
			OnPropertyChanged("IsChecked");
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

	public ImageBrush Background
	{
		get
		{
			return background;
		}
		set
		{
			background = value;
			OnPropertyChanged("Background");
		}
	}

	public string Content
	{
		get
		{
			return content;
		}
		set
		{
			content = value;
			OnPropertyChanged("Content");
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
