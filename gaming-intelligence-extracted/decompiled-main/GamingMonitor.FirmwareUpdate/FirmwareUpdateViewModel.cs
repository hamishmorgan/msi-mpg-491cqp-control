using System.Collections.Generic;
using System.ComponentModel;
using GamingMonitor.Monitor;
using GamingMonitor.MutilLanguage;
using JoystickFWUpdateLibrary;
using MCUFWUpdateLibrary;
using MonitorControlLibrary;

namespace GamingMonitor.FirmwareUpdate;

internal class FirmwareUpdateViewModel : INotifyPropertyChanged
{
	private int selectedIndex;

	private List<FirmwareUpdateInfo> updateFuncList = new List<FirmwareUpdateInfo>();

	private FWUpdater fwUpdater;

	private DeviceCoordinator devCoordinator;

	public int SelectedIndex
	{
		get
		{
			return selectedIndex;
		}
		set
		{
			selectedIndex = value;
			OnPropertyChanged("SelectedIndex");
		}
	}

	public List<FirmwareUpdateInfo> UpdateFuncList
	{
		get
		{
			return updateFuncList;
		}
		set
		{
			updateFuncList = value;
			OnPropertyChanged("UpdateFuncList");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void Init()
	{
		fwUpdater = FWUpdater.GetInstance();
		devCoordinator = DeviceCoordinator.GetInstance();
	}

	public void UpdateList()
	{
		List<FirmwareUpdateInfo> list = new List<FirmwareUpdateInfo>();
		if (fwUpdater.CheckSupport((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			list.Add(new FirmwareUpdateInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.ScalerFWUpdate), 0));
		}
		if (MCUFWUpdateLibrary.DeviceFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			list.Add(new FirmwareUpdateInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.MCUFWUpdate), 1));
		}
		if (JoystickFWUpdateLibrary.DeviceFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			list.Add(new FirmwareUpdateInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.JoystickFWUpdate), 2));
		}
		UpdateFuncList = list;
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
