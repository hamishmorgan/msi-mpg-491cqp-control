using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;
using GamingMonitor.Helper;
using GamingMonitor.MutilLanguage;
using GamingMonitor.SettingPage;
using MonitorControlLibrary;

namespace GamingMonitor.KeyboardHotkey;

internal class KeyboardHotkeyViewModel : INotifyPropertyChanged
{
	private HotkeyUnit hotkeyUnit;

	private DeviceCoordinator deviceCoordinator = DeviceCoordinator.GetInstance();

	private MonitorCtrlUnit monitorCtrlUnit;

	private bool hotkeyEnabled;

	private List<BaseHotkeySetting> hotkeyList;

	public bool HotkeyEnabled
	{
		get
		{
			return hotkeyEnabled;
		}
		set
		{
			hotkeyEnabled = value;
			OnPropertyChanged("HotkeyEnabled");
		}
	}

	public List<BaseHotkeySetting> HotkeyList
	{
		get
		{
			return hotkeyList;
		}
		set
		{
			hotkeyList = value;
			OnPropertyChanged("HotkeyList");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public KeyboardHotkeyViewModel()
	{
		hotkeyUnit = HotkeyUnit.newInstance();
	}

	public void Init()
	{
		monitorCtrlUnit = MonitorCtrlUnit.GetInstance();
		hotkeyUnit.InitTable((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion());
		HotkeyList = hotkeyUnit.GetFunctionList();
		HotkeyEnabled = GetHotkeyStatus();
	}

	public void InitHotkeySetting()
	{
		try
		{
			hotkeyUnit.InitTable((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion());
			HotkeyList = hotkeyUnit.GetFunctionList();
			HotkeyEnabled = GetHotkeyStatus();
			if (HotkeyEnabled)
			{
				AddHotkey();
			}
		}
		catch
		{
		}
	}

	public void SetHotkey(int index)
	{
		if (index >= 0 && index < HotkeyList.Count)
		{
			if (HotkeyList[index].VirtualKey.KeyValue != 0)
			{
				hotkeyUnit.RemoveHotkey(HotkeyList[index].HotkeyID);
			}
			hotkeyUnit.ChangeSetting(index, HotkeyList);
		}
	}

	public void SetHotkey(int index, ModifierKeys mKeys, Key key, Key sysKey)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (index >= 0 && index < HotkeyList.Count)
		{
			if (HotkeyList[index].VirtualKey.KeyValue != 0)
			{
				hotkeyUnit.RemoveHotkey(HotkeyList[index].HotkeyID);
			}
			hotkeyUnit.SetHotkey(mKeys, key, sysKey, index, HotkeyList);
		}
	}

	public void AddHotkey()
	{
		if (!HotkeyEnabled)
		{
			return;
		}
		foreach (BaseHotkeySetting hotkey in HotkeyList)
		{
			if (hotkey.VirtualKey.KeyValue == 0 || hotkey.ModifierKey.KeyValue == 0 || hotkey.Combination.Equals("None"))
			{
				hotkey.AltSelected = false;
				hotkey.CtrlSelected = false;
				hotkey.ShiftSelected = false;
				hotkey.VirtualKey.KeyValue = 0;
				hotkey.VirtualKey.KeyName = string.Empty;
				hotkey.ModifierKey.KeyValue = 0;
				hotkey.ModifierKey.KeyName = string.Empty;
				hotkey.Combination = LanguageProvider.FindString(LanguageProvider.ResourceType.None);
			}
			else if (hotkey.VirtualKey.KeyValue != 0 && hotkey.ModifierKey.KeyValue != 0)
			{
				hotkeyUnit.AddHotkey(hotkey.HotkeyID, hotkey.ModifierKey.KeyValue, hotkey.VirtualKey.KeyValue);
			}
		}
	}

	public void RemoveHotkey()
	{
		foreach (BaseHotkeySetting hotkey in HotkeyList)
		{
			if (hotkey.VirtualKey.KeyValue == 0 || hotkey.ModifierKey.KeyValue == 0 || hotkey.Combination.Equals("None"))
			{
				hotkey.AltSelected = false;
				hotkey.CtrlSelected = false;
				hotkey.ShiftSelected = false;
				hotkey.VirtualKey.KeyValue = 0;
				hotkey.VirtualKey.KeyName = string.Empty;
				hotkey.ModifierKey.KeyValue = 0;
				hotkey.ModifierKey.KeyName = string.Empty;
				hotkey.Combination = LanguageProvider.FindString(LanguageProvider.ResourceType.None);
			}
			hotkeyUnit.RemoveHotkey(hotkey.HotkeyID);
		}
	}

	public void SendHotKeyFunction(int id)
	{
		monitorCtrlUnit.SendHotkeyFunction((HotkeyUnit.HotkeyFunction)id);
	}

	public void SaveHotkeyList()
	{
		hotkeyUnit.SaveHotkey(HotkeyList);
	}

	public void RestoreHotkey()
	{
		foreach (BaseHotkeySetting hotkey in HotkeyList)
		{
			hotkeyUnit.RemoveHotkey(hotkey.HotkeyID);
		}
		for (int i = 0; i < hotkeyUnit.GetFunctionList().Count; i++)
		{
			ClearHotkeySetting(i);
		}
	}

	public void ClearHotkeySetting(int index)
	{
		HotkeyList[index].ShiftSelected = false;
		HotkeyList[index].AltSelected = false;
		HotkeyList[index].Combination = LanguageProvider.FindString(LanguageProvider.ResourceType.None);
		HotkeyList[index].CtrlSelected = false;
		HotkeyList[index].ModifierKey.KeyName = string.Empty;
		HotkeyList[index].ModifierKey.KeyValue = 0;
		HotkeyList[index].VirtualKey.KeyName = string.Empty;
		HotkeyList[index].VirtualKey.KeyValue = 0;
	}

	public void SetHotkeyStatus(bool enabled)
	{
		RegistryUnit.SetKeyValue(RegistryUnit.path, RegistryUnit.hotkeyNameKey, enabled.ToString());
	}

	private bool GetHotkeyStatus()
	{
		string keyValue = string.Empty;
		RegistryUnit.TryGetKeyValue(RegistryUnit.path, RegistryUnit.hotkeyNameKey, out keyValue);
		if (!string.IsNullOrEmpty(keyValue))
		{
			return Convert.ToBoolean(keyValue);
		}
		return false;
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
