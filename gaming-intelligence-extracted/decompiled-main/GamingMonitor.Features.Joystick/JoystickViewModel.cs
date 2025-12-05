using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using GamingMonitor.Features.Joystick.Command;
using GamingMonitor.Features.Joystick.Info;
using GamingMonitor.Monitor.Joystick;
using GamingMonitor.MutilLanguage;
using JoystickLibrary.Helper;
using MonitorControlLibrary;

namespace GamingMonitor.Features.Joystick;

internal class JoystickViewModel : INotifyPropertyChanged
{
	private ObservableCollection<FunctionInfo> macrokeySettings = new ObservableCollection<FunctionInfo>
	{
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.ShowOSDMenu),
			Hotkey = new ObservableCollection<ButtonInfo>
			{
				new ButtonInfo
				{
					ButtonType = 11
				},
				new ButtonInfo
				{
					ButtonType = 9
				},
				new ButtonInfo
				{
					ButtonType = 5
				}
			},
			IsSelected = false,
			MacrokeyID = 0
		},
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope) + " + " + LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance) + " " + LanguageProvider.FindString(LanguageProvider.ResourceType.ON),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 1
		},
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope) + " + " + LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance) + " " + LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 2
		},
		new FunctionInfo
		{
			Name = "HDMI CEC " + LanguageProvider.FindString(LanguageProvider.ResourceType.ON),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 3
		},
		new FunctionInfo
		{
			Name = "HDMI CEC " + LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 4
		},
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.GameModeChangeFPS),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 5
		},
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.GameModeChangeRacing),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 6
		},
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.GameModeChangeRTS),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 7
		},
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.GameModeChangeRPG),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 8
		},
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.GameModeChangeUser),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 9
		},
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.NightVisionToAI),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 10
		},
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.NightVisionToOFF),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 11
		},
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.NightVisionToStrongest),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 12
		},
		new FunctionInfo
		{
			Name = "MPRT Sync " + LanguageProvider.FindString(LanguageProvider.ResourceType.ON),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 13
		},
		new FunctionInfo
		{
			Name = "MPRT Sync " + LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 14
		},
		new FunctionInfo
		{
			Name = "Sound Tune " + LanguageProvider.FindString(LanguageProvider.ResourceType.ON),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 15
		},
		new FunctionInfo
		{
			Name = "Sound Tune " + LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 16
		},
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.ResponseTime) + " - " + LanguageProvider.FindString(LanguageProvider.ResourceType.Normal),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 17
		},
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.ResponseTime) + " - " + LanguageProvider.FindString(LanguageProvider.ResourceType.Fast),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 18
		},
		new FunctionInfo
		{
			Name = LanguageProvider.FindString(LanguageProvider.ResourceType.ResponseTime) + " - " + LanguageProvider.FindString(LanguageProvider.ResourceType.Fastest),
			Hotkey = new ObservableCollection<ButtonInfo>(),
			IsSelected = false,
			MacrokeyID = 19
		}
	};

	private ObservableCollection<ButtonInfo> buttonSet = new ObservableCollection<ButtonInfo>();

	private List<JoystickDeviceInfo> joystickDeviceList = new List<JoystickDeviceInfo>();

	private ObservableCollection<ButtonInfo> nonSavedButtonSet = new ObservableCollection<ButtonInfo>();

	private List<List<byte[]>> syncMonitorData;

	private List<List<JoystickFileInfo>> loaclFileList;

	private int macrokeyCount;

	private bool isKeyDuplicated;

	private string duplicatedMacrokeyName = string.Empty;

	private bool defaultOSDMenuButtonSetVisible = true;

	private bool refreshDevicePanelVisible;

	private bool applySettingVisible;

	private bool loadingVisible;

	private bool joystickMacrokeyEnable;

	private int selectedPort;

	private int selectedMacrokey;

	private List<string> supportList = new List<string> { "● MSI Force GC30", "● MSI Force GC20", "● Xbox One S", "● Xbox One X", "● Xbox Series S", "● Xbox Series X", "● PlayStation 4", "● PlayStation 4 Pro" };

	private JoystickSettingUpdater joystickUpdater;

	private JoystickDetector joystickDetector;

	private JoystickFileEditor joystickFileEditor;

	private DeviceCoordinator deviceCoordinator;

	private bool changeDevice;

	private List<int> sortList = new List<int>();

	private int curDevIndex;

	public ObservableCollection<FunctionInfo> MacrokeySettings
	{
		get
		{
			return macrokeySettings;
		}
		set
		{
			macrokeySettings = value;
			OnPropertyChanged("MacrokeySettings");
		}
	}

	public ObservableCollection<ButtonInfo> ButtonSet
	{
		get
		{
			return buttonSet;
		}
		set
		{
			buttonSet = value;
			OnPropertyChanged("ButtonSet");
		}
	}

	public List<JoystickDeviceInfo> JoystickDeviceList
	{
		get
		{
			return joystickDeviceList;
		}
		set
		{
			joystickDeviceList = value;
			OnPropertyChanged("JoystickDeviceList");
		}
	}

	public int MacrokeyCount
	{
		get
		{
			return macrokeyCount;
		}
		set
		{
			macrokeyCount = value;
			OnPropertyChanged("MacrokeyCount");
		}
	}

	public bool IsKeyDuplicated
	{
		get
		{
			return isKeyDuplicated;
		}
		set
		{
			isKeyDuplicated = value;
			OnPropertyChanged("IsKeyDuplicated");
		}
	}

	public string DuplicatedMacrokeyName
	{
		get
		{
			return duplicatedMacrokeyName;
		}
		set
		{
			duplicatedMacrokeyName = value;
			OnPropertyChanged("DuplicatedMacrokeyName");
		}
	}

	public bool DefaultOSDMenuButtonSetVisible
	{
		get
		{
			return defaultOSDMenuButtonSetVisible;
		}
		set
		{
			defaultOSDMenuButtonSetVisible = value;
			OnPropertyChanged("DefaultOSDMenuButtonSetVisible");
		}
	}

	public bool RefreshDevicePanelVisible
	{
		get
		{
			return refreshDevicePanelVisible;
		}
		set
		{
			refreshDevicePanelVisible = value;
			OnPropertyChanged("RefreshDevicePanelVisible");
		}
	}

	public bool ApplySettingVisible
	{
		get
		{
			return applySettingVisible;
		}
		set
		{
			applySettingVisible = value;
			OnPropertyChanged("ApplySettingVisible");
		}
	}

	public bool LoadingVisible
	{
		get
		{
			return loadingVisible;
		}
		set
		{
			loadingVisible = value;
			OnPropertyChanged("LoadingVisible");
		}
	}

	public bool JoystickMacrokeyEnable
	{
		get
		{
			return joystickMacrokeyEnable;
		}
		set
		{
			joystickMacrokeyEnable = value;
			OnPropertyChanged("JoystickMacrokeyEnable");
		}
	}

	public int SelectedPort
	{
		get
		{
			return selectedPort;
		}
		set
		{
			selectedPort = value;
			OnPropertyChanged("SelectedPort");
		}
	}

	public int SelectedMacroKey
	{
		get
		{
			return selectedMacrokey;
		}
		set
		{
			selectedMacrokey = value;
			OnPropertyChanged("SelectedMacroKey");
		}
	}

	public List<string> SupportList
	{
		get
		{
			return supportList;
		}
		set
		{
			supportList = value;
			OnPropertyChanged("SupportList");
		}
	}

	public ICommand DeviceSelected => new RelayCommand(delegate(object parameter)
	{
		if ((int)parameter >= 0)
		{
			changeDevice = true;
			Console.WriteLine("Change device start");
			if (!SyncJoystickStatus(deviceCoordinator.GetRealDeviceIndex(), SelectedPort))
			{
				SelectedPort = 0;
			}
			if (SelectedPort < 0)
			{
				SelectedPort = 0;
			}
			updateNonSaveButtonSet(MacrokeySettings[selectedMacrokey].Hotkey);
			updateUIButtonSet(MacrokeySettings[selectedMacrokey].Hotkey);
			JoystickMacrokeyEnable = JoystickDeviceList[SelectedPort].FunctionEnable;
			changeDevice = false;
			Console.WriteLine("Change device end");
		}
	});

	public ICommand MacrokeySelected => new RelayCommand(delegate(object parameter)
	{
		FunctionInfo functionInfo = (FunctionInfo)parameter;
		ObservableCollection<ButtonInfo> hotkey = functionInfo.Hotkey;
		if (functionInfo.MacrokeyID == 0)
		{
			DefaultOSDMenuButtonSetVisible = true;
		}
		else
		{
			DefaultOSDMenuButtonSetVisible = false;
		}
		updateNonSaveButtonSet(hotkey);
		updateUIButtonSet(hotkey);
		selectedMacrokey = functionInfo.MacrokeyID;
	});

	public ICommand UpdateSelectedMacrokey => new RelayCommand(delegate(object parameter)
	{
		Tuple<bool, bool> obj = (Tuple<bool, bool>)parameter;
		bool item = obj.Item1;
		if (obj.Item2 && !changeDevice)
		{
			if (item)
			{
				MacrokeyCount++;
			}
			else
			{
				MacrokeyCount--;
			}
			ApplySettingVisible = true;
			if (SelectedPort < 0)
			{
				SelectedPort = 0;
			}
			ApplyJoystickSet(SelectedPort);
			savelocalJoystickSetting(SelectedPort);
		}
	});

	public ICommand AddButton => new RelayCommand(delegate(object parameter)
	{
		int num = Convert.ToInt32((string)parameter);
		IEnumerable<ButtonInfo> source = ButtonSet.Where((ButtonInfo item) => item.IsSeleted);
		if (source.Count() != 0)
		{
			source.First().ButtonType = num;
		}
		else
		{
			foreach (ButtonInfo item in ButtonSet)
			{
				if (item.ButtonType == num)
				{
					return;
				}
			}
			if (ButtonSet.Count < 4)
			{
				ButtonSet.Add(new ButtonInfo
				{
					ButtonType = num
				});
			}
		}
		OnPropertyChanged("ButtonSet");
	});

	public ICommand RemoveButton => new RelayCommand(delegate(object parameter)
	{
		int num = (int)parameter;
		ButtonInfo item = null;
		foreach (ButtonInfo item2 in ButtonSet)
		{
			if (item2.ButtonType == num)
			{
				item = item2;
				break;
			}
		}
		ButtonSet.Remove(item);
		OnPropertyChanged("ButtonSet");
	});

	public ICommand UnSelectItem => new RelayCommand(delegate
	{
		IEnumerable<ButtonInfo> source = ButtonSet.Where((ButtonInfo item) => item.IsSeleted);
		if (source.Count() != 0)
		{
			source.First().IsSeleted = false;
		}
	});

	public ICommand RestoreButtonSet => new RelayCommand(delegate(object parameter)
	{
		FunctionInfo functionInfo = (FunctionInfo)parameter;
		updateNonSaveButtonSet(functionInfo.Hotkey);
		updateUIButtonSet(functionInfo.Hotkey);
	});

	public ICommand ClearButtonSet => new RelayCommand(delegate(object parameter)
	{
		FunctionInfo functionInfo = (FunctionInfo)parameter;
		nonSavedButtonSet.Clear();
		updateUIButtonSet(nonSavedButtonSet);
		ApplySettingVisible = true;
		updateMacrokeyDataSet(functionInfo.MacrokeyID, ButtonSet);
		if (SelectedPort < 0)
		{
			SelectedPort = 0;
		}
		ApplyJoystickSet(SelectedPort);
		savelocalJoystickSetting(SelectedPort);
	});

	public ICommand ApplyButtonSet => new RelayCommand(delegate(object parameter)
	{
		FunctionInfo functionInfo = (FunctionInfo)parameter;
		if (ButtonSet.Count == 0 || !CheckButtonDuplicated(functionInfo.MacrokeyID))
		{
			ApplySettingVisible = true;
			updateMacrokeyDataSet(functionInfo.MacrokeyID, ButtonSet);
			if (SelectedPort < 0)
			{
				SelectedPort = 0;
			}
			ApplyJoystickSet(SelectedPort);
			savelocalJoystickSetting(SelectedPort);
		}
	});

	public ICommand ReplaceDuplicatedSet => new RelayCommand(delegate(object parameter)
	{
		FunctionInfo functionInfo = (FunctionInfo)parameter;
		FunctionInfo functionInfo2 = MacrokeySettings.First((FunctionInfo k) => k.Name.Equals(DuplicatedMacrokeyName));
		if (functionInfo2 != null)
		{
			ObservableCollection<ButtonInfo> hotkey = new ObservableCollection<ButtonInfo>();
			functionInfo2.Hotkey = hotkey;
			updateMacrokeyDataSet(functionInfo.MacrokeyID, ButtonSet);
			IsKeyDuplicated = false;
			DuplicatedMacrokeyName = string.Empty;
			ApplySettingVisible = true;
			if (SelectedPort < 0)
			{
				SelectedPort = 0;
			}
			ApplyJoystickSet(SelectedPort);
			savelocalJoystickSetting(SelectedPort);
		}
	});

	public ICommand NotReplaceDuplicatedSet => new RelayCommand(delegate
	{
		IsKeyDuplicated = false;
		DuplicatedMacrokeyName = string.Empty;
	});

	public ICommand SetJoystickEnable => new RelayCommand(delegate(object parameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		CheckBox val = (CheckBox)parameter;
		if (((UIElement)val).IsMouseOver)
		{
			bool flag = false;
			if (((ToggleButton)val).IsChecked == true)
			{
				flag = true;
			}
			if (SelectedPort < 0)
			{
				SelectedPort = 0;
			}
			Console.WriteLine("Set Joystick enable start");
			joystickUpdater.SetJoystickEnable(deviceCoordinator.GetRealDeviceIndex(), JoystickDeviceList[SelectedPort].DevicePort, flag);
			JoystickDeviceList[SelectedPort].FunctionEnable = flag;
			ApplySettingVisible = true;
			Console.WriteLine("Set Joystick enable end");
		}
	});

	public ICommand RefreshJoystickDevice => new RelayCommand(delegate
	{
		joystickDetector.DetectDevice(deviceCoordinator.GetRealDeviceIndex());
	});

	public event PropertyChangedEventHandler PropertyChanged;

	public void Init()
	{
		joystickUpdater = JoystickSettingUpdater.GetInstance();
		joystickUpdater.OnSetJoystickDone += JoystickUpdater_OnSetJoystickDone;
		joystickUpdater.OnGetJoystickEnable += JoystickUpdater_OnGetJoystickEnable;
		joystickUpdater.Start();
		joystickDetector = JoystickDetector.GetInstance();
		joystickDetector.OnDetectJoystick += JoystickDetector_OnDetectJoystick;
		joystickFileEditor = JoystickFileEditor.GetInstance();
		deviceCoordinator = DeviceCoordinator.GetInstance();
	}

	private void JoystickUpdater_OnGetJoystickEnable(Dictionary<byte, bool> status)
	{
		if (status == null || status.Count <= 0)
		{
			return;
		}
		try
		{
			foreach (JoystickDeviceInfo joystickDevice in JoystickDeviceList)
			{
				if (status.ContainsKey(joystickDevice.DevicePort))
				{
					joystickDevice.FunctionEnable = status[joystickDevice.DevicePort];
				}
			}
			if (SelectedPort < 0)
			{
				SelectedPort = 0;
			}
			JoystickMacrokeyEnable = JoystickDeviceList[SelectedPort].FunctionEnable;
		}
		catch
		{
		}
	}

	private void JoystickUpdater_OnSetJoystickDone()
	{
		ApplySettingVisible = false;
	}

	private void JoystickDetector_OnDetectJoystick(List<JoystickDeviceInfo> devices, bool isChanged)
	{
		if (devices == null || devices.Count == 0)
		{
			RefreshDevicePanelVisible = true;
			StopDetectJoystick();
			JoystickDeviceList.Clear();
			if (syncMonitorData != null)
			{
				syncMonitorData.Clear();
			}
			return;
		}
		RefreshDevicePanelVisible = false;
		if (!isChanged)
		{
			return;
		}
		SelectedPort = 0;
		JoystickDeviceList.Clear();
		List<JoystickDeviceInfo> list = new List<JoystickDeviceInfo>();
		foreach (JoystickDeviceInfo device in devices)
		{
			list.Add(device);
		}
		JoystickDeviceList = list;
		LoadLocalJoystickSetting(devices);
		SelectedPort = 0;
		syncMonitorData = new List<List<byte[]>>();
		LoadingVisible = true;
		Thread.Sleep(1000);
		for (int i = 0; i < devices.Count; i++)
		{
			Console.WriteLine("Device Port:" + devices[i].DevicePort);
			syncMonitorData.Add(joystickUpdater.GetJoystickStatus(AppSetting.GetWindowHandle(), deviceCoordinator.GetRealDeviceIndex(), devices[i].DevicePort - 78));
		}
		SyncJoystickStatus(deviceCoordinator.GetRealDeviceIndex(), 0);
		List<byte> list2 = new List<byte>();
		for (int j = 0; j < devices.Count; j++)
		{
			list2.Add(devices[j].DevicePort);
		}
		joystickUpdater.GetJoystickEnable(deviceCoordinator.GetRealDeviceIndex(), list2);
		SelectedMacroKey = 0;
		LoadingVisible = false;
	}

	public void SetDeviceIndex(int index)
	{
		curDevIndex = index;
	}

	public void StopDetectJoystick()
	{
		joystickDetector.ChangeStatus(isRunning: false);
	}

	public void CheckJoystickDevice()
	{
		SetDeviceIndex(deviceCoordinator.GetRealDeviceIndex());
		joystickDetector.DetectDevice(deviceCoordinator.GetRealDeviceIndex());
	}

	public bool SyncJoystickStatus(int index, int slaveAddr)
	{
		try
		{
			if (syncMonitorData.Count == 0 || slaveAddr >= syncMonitorData.Count)
			{
				return false;
			}
			initJoystickStatus(syncMonitorData[slaveAddr], slaveAddr);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private void initJoystickStatus(List<byte[]> keys, int deviceIndex)
	{
		MacrokeyCount = 0;
		try
		{
			foreach (FunctionInfo macrokeySetting in MacrokeySettings)
			{
				if (macrokeySetting.MacrokeyID != 0)
				{
					macrokeySetting.IsSelected = false;
					macrokeySetting.Hotkey = new ObservableCollection<ButtonInfo>();
				}
			}
		}
		catch
		{
		}
		try
		{
			foreach (JoystickFileInfo locData in loaclFileList[deviceIndex])
			{
				if (locData.Type == MacrokeyInfo.MacrokeyType.None)
				{
					continue;
				}
				IEnumerable<FunctionInfo> enumerable = MacrokeySettings.Where((FunctionInfo k) => k.MacrokeyID == (int)locData.Type);
				if (enumerable == null || enumerable.Count() == 0)
				{
					continue;
				}
				ObservableCollection<ButtonInfo> observableCollection = new ObservableCollection<ButtonInfo>();
				foreach (int buttonSet in locData.ButtonSets)
				{
					observableCollection.Add(new ButtonInfo
					{
						ButtonType = buttonSet
					});
				}
				enumerable.First().Hotkey = observableCollection;
			}
		}
		catch
		{
		}
		Console.WriteLine("Joystick:" + keys.Count);
		try
		{
			foreach (byte[] key in keys)
			{
				if (key[0] == 0)
				{
					continue;
				}
				Console.WriteLine("---------------");
				int index = key[0] - 224 + 1;
				MacrokeySettings[index].IsSelected = true;
				ObservableCollection<ButtonInfo> observableCollection2 = new ObservableCollection<ButtonInfo>();
				for (int num = 1; num < key.Count(); num++)
				{
					if (key[num] != 0)
					{
						observableCollection2.Add(new ButtonInfo
						{
							ButtonType = key[num]
						});
						Console.WriteLine("Button:" + key[num]);
					}
				}
				if (!InitSyncJoystickButtonDuplicated(MacrokeySettings[index].MacrokeyID, observableCollection2))
				{
					MacrokeySettings[index].Hotkey = observableCollection2;
				}
			}
		}
		catch
		{
		}
		try
		{
			foreach (FunctionInfo macrokeySetting2 in MacrokeySettings)
			{
				if (macrokeySetting2.IsSelected)
				{
					MacrokeyCount++;
				}
			}
		}
		catch
		{
		}
	}

	private void JoystickUpdater_OnGetMacrokeys(byte[] keys)
	{
		initEnabledMacrokeys(keys);
	}

	private void JoystickUpdater_OnGetHotkeySets(List<byte[]> sets)
	{
		initFunctionHotkeySets(sets);
	}

	private void updateNonSaveButtonSet(ObservableCollection<ButtonInfo> sets)
	{
		nonSavedButtonSet.Clear();
		foreach (ButtonInfo set in sets)
		{
			nonSavedButtonSet.Add(new ButtonInfo
			{
				ButtonType = set.ButtonType,
				IsSeleted = set.IsSeleted
			});
		}
	}

	private void updateUIButtonSet(ObservableCollection<ButtonInfo> sets)
	{
		ButtonSet.Clear();
		foreach (ButtonInfo set in sets)
		{
			ButtonSet.Add(new ButtonInfo
			{
				ButtonType = set.ButtonType,
				IsSeleted = set.IsSeleted
			});
		}
		OnPropertyChanged("ButtonSet");
	}

	private void updateMacrokeyDataSet(int id, ObservableCollection<ButtonInfo> sourceSets)
	{
		ObservableCollection<ButtonInfo> observableCollection = new ObservableCollection<ButtonInfo>();
		foreach (ButtonInfo sourceSet in sourceSets)
		{
			observableCollection.Add(new ButtonInfo
			{
				ButtonType = sourceSet.ButtonType,
				IsSeleted = sourceSet.IsSeleted
			});
		}
		FunctionInfo functionInfo = MacrokeySettings.First((FunctionInfo b) => b.MacrokeyID == id);
		if (functionInfo != null)
		{
			functionInfo.Hotkey = observableCollection;
		}
	}

	private void ApplyJoystickSet(int slaveAddr)
	{
		byte[] array = new byte[8];
		byte[] array2 = new byte[40];
		Array.Clear(array, 0, array.Count());
		Array.Clear(array2, 0, array2.Count());
		int num = 0;
		syncMonitorData[slaveAddr] = new List<byte[]>();
		foreach (FunctionInfo macrokeySetting in MacrokeySettings)
		{
			if (!macrokeySetting.IsSelected)
			{
				continue;
			}
			byte[] array3 = new byte[5];
			array[num] = (byte)(224 + (macrokeySetting.MacrokeyID - 1));
			array3[0] = (byte)(224 + (macrokeySetting.MacrokeyID - 1));
			int num2 = 1;
			if (macrokeySetting.Hotkey.Count() != 0)
			{
				foreach (ButtonInfo item in macrokeySetting.Hotkey)
				{
					array2[num * 5 + num2] = (byte)item.ButtonType;
					array3[num2] = (byte)item.ButtonType;
					num2++;
				}
			}
			num++;
			syncMonitorData[slaveAddr].Add(array3);
		}
		Console.WriteLine("Apply setting start");
		joystickUpdater.SetJoystickHotkey(deviceCoordinator.GetRealDeviceIndex(), JoystickDeviceList[slaveAddr].DevicePort, array2, array);
		Console.WriteLine("Apply setting done");
	}

	public void LoadLocalJoystickSetting(List<JoystickDeviceInfo> devices)
	{
		loaclFileList = new List<List<JoystickFileInfo>>();
		foreach (JoystickDeviceInfo device in devices)
		{
			loaclFileList.Add(joystickFileEditor.LoadFile((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), device.HardwareID, device.DevicePort.ToString("X2")));
		}
	}

	public void CheckButtonSettingNonSaved()
	{
		IEnumerable<FunctionInfo> enumerable = MacrokeySettings.Where((FunctionInfo k) => k.MacrokeyID == selectedMacrokey);
		if (enumerable != null && enumerable.Count() != 0 && !CheckBottonSetChanged(enumerable.First()))
		{
			SelectedMacroKey = 0;
		}
	}

	public void Stop()
	{
	}

	public void Dispose()
	{
		joystickUpdater.Dispose();
	}

	private bool CheckButtonDuplicated(int id)
	{
		sortList.Clear();
		foreach (ButtonInfo item in ButtonSet)
		{
			sortList.Add(item.ButtonType);
		}
		sortList.Sort();
		string text = string.Join("", sortList);
		foreach (FunctionInfo macrokeySetting in MacrokeySettings)
		{
			if (macrokeySetting.MacrokeyID == id)
			{
				continue;
			}
			sortList.Clear();
			foreach (ButtonInfo item2 in macrokeySetting.Hotkey)
			{
				sortList.Add(item2.ButtonType);
			}
			sortList.Sort();
			string value = string.Join("", sortList);
			if (text.Equals(value))
			{
				IsKeyDuplicated = true;
				DuplicatedMacrokeyName = macrokeySetting.Name;
				return true;
			}
		}
		return false;
	}

	private bool CheckBottonSetChanged(FunctionInfo funInfo)
	{
		sortList.Clear();
		foreach (ButtonInfo item in ButtonSet)
		{
			sortList.Add(item.ButtonType);
		}
		sortList.Sort();
		string text = string.Join("", sortList);
		sortList.Clear();
		foreach (ButtonInfo item2 in funInfo.Hotkey)
		{
			sortList.Add(item2.ButtonType);
		}
		sortList.Sort();
		string value = string.Join("", sortList);
		if (text.Equals(value))
		{
			return true;
		}
		return false;
	}

	private bool InitSyncJoystickButtonDuplicated(int id, ObservableCollection<ButtonInfo> syncData)
	{
		try
		{
			sortList.Clear();
			foreach (ButtonInfo syncDatum in syncData)
			{
				sortList.Add(syncDatum.ButtonType);
			}
			sortList.Sort();
			string text = string.Join("", sortList);
			foreach (FunctionInfo macrokeySetting in MacrokeySettings)
			{
				if (macrokeySetting.MacrokeyID == id)
				{
					continue;
				}
				sortList.Clear();
				foreach (ButtonInfo item in macrokeySetting.Hotkey)
				{
					sortList.Add(item.ButtonType);
				}
				sortList.Sort();
				string value = string.Join("", sortList);
				if (text.Equals(value))
				{
					ObservableCollection<ButtonInfo> hotkey = new ObservableCollection<ButtonInfo>();
					macrokeySetting.Hotkey = hotkey;
					updateMacrokeyDataSet(id, syncData);
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private void initEnabledMacrokeys(byte[] keys)
	{
		for (int i = 0; i < keys.Length; i++)
		{
			int index = keys[i] - 224;
			macrokeySettings[index].IsSelected = true;
		}
	}

	private void initFunctionHotkeySets(List<byte[]> hotkeySets)
	{
		int num = 0;
		foreach (FunctionInfo macrokeySetting in macrokeySettings)
		{
			if (macrokeySetting.IsSelected)
			{
				ObservableCollection<ButtonInfo> observableCollection = new ObservableCollection<ButtonInfo>();
				byte[] array = hotkeySets[num];
				foreach (byte buttonType in array)
				{
					observableCollection.Add(new ButtonInfo
					{
						ButtonType = buttonType
					});
				}
				macrokeySetting.Hotkey = observableCollection;
				num++;
			}
		}
	}

	private void savelocalJoystickSetting(int slaveAddr)
	{
		loaclFileList[slaveAddr].Clear();
		foreach (FunctionInfo macrokeySetting in MacrokeySettings)
		{
			List<int> list = new List<int>();
			foreach (ButtonInfo item in macrokeySetting.Hotkey)
			{
				list.Add(item.ButtonType);
			}
			loaclFileList[slaveAddr].Add(new JoystickFileInfo
			{
				Type = (MacrokeyInfo.MacrokeyType)macrokeySetting.MacrokeyID,
				ButtonSets = list,
				IsSelected = macrokeySetting.IsSelected
			});
		}
		joystickFileEditor.SaveFile(loaclFileList[slaveAddr], (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), JoystickDeviceList[slaveAddr].HardwareID, JoystickDeviceList[slaveAddr].DevicePort.ToString("X2"));
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
