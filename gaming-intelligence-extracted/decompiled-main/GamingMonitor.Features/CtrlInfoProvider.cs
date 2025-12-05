using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace GamingMonitor.Features;

internal class CtrlInfoProvider : INotifyPropertyChanged
{
	private static List<CtrlFactory.CtrlType> CtrlTypeList = new List<CtrlFactory.CtrlType>
	{
		CtrlFactory.CtrlType.SplitWindow,
		CtrlFactory.CtrlType.Setting,
		CtrlFactory.CtrlType.SplitWindowAction,
		CtrlFactory.CtrlType.OneKey,
		CtrlFactory.CtrlType.Joystick
	};

	private ObservableCollection<TabInfo> ctrlInfoList = new ObservableCollection<TabInfo>();

	public ObservableCollection<TabInfo> CtrlInfoList
	{
		get
		{
			return ctrlInfoList;
		}
		set
		{
			ctrlInfoList = value;
			RaisePropertyChanged("CtrlInfoList");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public CtrlInfoProvider()
	{
		Init();
	}

	private void Init()
	{
		UpdateCtrlInfoList();
	}

	private void UpdateCtrlInfoList()
	{
		foreach (CtrlFactory.CtrlType ctrlType in CtrlTypeList)
		{
			TabInfo item = new TabInfo(ConvertTabName(ctrlType), string.Empty, ctrlType);
			CtrlInfoList.Add(item);
		}
	}

	private string ConvertTabName(CtrlFactory.CtrlType type)
	{
		return type switch
		{
			CtrlFactory.CtrlType.Setting => "Tool / Setting", 
			CtrlFactory.CtrlType.SplitWindow => "Split Window", 
			CtrlFactory.CtrlType.OneKey => "MSI One Key", 
			CtrlFactory.CtrlType.Joystick => "Joystick", 
			_ => string.Empty, 
		};
	}

	private void RaisePropertyChanged(string propertyName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
