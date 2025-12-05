using System.ComponentModel;

namespace GamingMonitor.Features.Joystick.Info;

internal class ButtonInfo : INotifyPropertyChanged
{
	private int buttonType;

	private bool isSelected;

	public int ButtonType
	{
		get
		{
			return buttonType;
		}
		set
		{
			buttonType = value;
			OnPropertyChanged("buttonType");
		}
	}

	public bool IsSeleted
	{
		get
		{
			return isSelected;
		}
		set
		{
			isSelected = value;
			OnPropertyChanged("IsSeleted");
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
