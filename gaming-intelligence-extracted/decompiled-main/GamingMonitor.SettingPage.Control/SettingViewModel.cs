using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using GamingMonitor.GI;
using GamingMonitor.Helper;
using GamingMonitor.Interface;
using GamingMonitor.Monitor;
using GamingMonitor.MutilLanguage;
using GamingMonitor.SettingPage.ECOFriendly;
using GamingMonitor.SettingPage.TaskScheduler;
using GamingMonitor.TabPage.Control;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using JoystickFWUpdateLibrary;
using MCUFWUpdateLibrary;
using MonitorControlLibrary;

namespace GamingMonitor.SettingPage.Control;

internal class SettingViewModel : INotifyPropertyChanged
{
	public delegate void dlg_CheckGlobalStatusDone();

	private MicroKeyUnit microKeyUnit;

	private HotkeyUnit hotkeyUnit;

	private MonitorCtrlUnit monitorCtrlUnit;

	private ProfileConverter pConvert;

	private int PreInputSource;

	private bool IsSettingDone = true;

	private DeviceCoordinator devCoordinator = DeviceCoordinator.GetInstance();

	public int naviup;

	public int navidown;

	public int navileft;

	public int naviright;

	private IProfileCMDSending iProfileCMDSending;

	private bool autolaunchEnable = true;

	private FWUpdater fwUpdater;

	private OSDCoordinator osdCoordinator = OSDCoordinator.GetInstance();

	private int defaultNaviup = 2;

	private int defaultNavidown = 3;

	private int defaultNavileft = 4;

	private int defaultNaviright = 5;

	private Visibility powerLEDVisible = (Visibility)2;

	private int joystickBtnTextSize = 14;

	private Visibility scalerBtnVisible = (Visibility)2;

	private Visibility mcuBtnVisible = (Visibility)2;

	private Visibility joystickFWBtnVisible = (Visibility)2;

	private Visibility giSettingVisible = (Visibility)2;

	private Visibility audioVisible = (Visibility)2;

	private string infoOnScreen;

	private Visibility ecoModeVisible = (Visibility)2;

	private Visibility hdmicecVisible = (Visibility)2;

	private Visibility ecoVisible = (Visibility)2;

	private Visibility settingPageVisible = (Visibility)2;

	private Visibility settingPageWithPowerBtnVisible = (Visibility)2;

	private Visibility audioVolumeVisible = (Visibility)2;

	private Visibility quickchargerVisible = (Visibility)2;

	private Visibility osdtimeoutVisible = (Visibility)2;

	private string mysticLightName = "SpectrumBar";

	private List<string> mysticLightList = new List<string> { "OFF", "MSI - Mystic Light", "MSI - Glow Sync" };

	private List<string> rgbBrightnessList = new List<string> { "20%", "40%", "60%", "80%", "100%" };

	private Visibility mysticLightVisible;

	private Visibility audioSelectVisible;

	private bool hotkeyEnabled;

	private GlobalSetting systemSetting = new GlobalSetting();

	private List<string> MPG341CQRList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
		LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AudioVolume)
	};

	private List<string> MPG341CQRVList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
		LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InformationOnScreen),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AudioVolume)
	};

	private List<string> MPG343CQRList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
		LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
		LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
		LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope)
	};

	private List<string> AG321CQRList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
		LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InformationOnScreen),
		LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision)
	};

	private List<string> AG321CRList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
		LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InformationOnScreen),
		LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision)
	};

	private List<string> MAG272CList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
		LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InformationOnScreen)
	};

	private List<string> MAG2742List = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
		LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen)
	};

	private List<string> MPG27CList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
		LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate)
	};

	private List<string> MPG27CQList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
		LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate)
	};

	private List<string> fivewayList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
		LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate)
	};

	private List<string> languageList = new List<string> { "繁體中文", "English", "Français", "Deutsch", "Italiano", "Español", "한국어", "日本語", "Русский", "Português" };

	private List<BaseSetting> powerbtnList = new List<BaseSetting>
	{
		new BaseSetting
		{
			Tag = "0",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.OFF)
		},
		new BaseSetting
		{
			Tag = "1",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.Standby)
		}
	};

	private List<BaseHotkeySetting> hotkeyList;

	private List<BaseSetting> inputSourceList = new List<BaseSetting>
	{
		new BaseSetting
		{
			Tag = "0",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI1)
		},
		new BaseSetting
		{
			Tag = "1",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI2)
		},
		new BaseSetting
		{
			Tag = "2",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayPort)
		}
	};

	private List<BaseSetting> transparencyList = new List<BaseSetting>
	{
		new BaseSetting
		{
			Tag = "5",
			Content = "10%"
		},
		new BaseSetting
		{
			Tag = "4",
			Content = "20%"
		},
		new BaseSetting
		{
			Tag = "3",
			Content = "40%"
		},
		new BaseSetting
		{
			Tag = "2",
			Content = "60%"
		},
		new BaseSetting
		{
			Tag = "1",
			Content = "80%"
		},
		new BaseSetting
		{
			Tag = "0",
			Content = "100%"
		}
	};

	private List<BaseSetting> audioSourceList = new List<BaseSetting>
	{
		new BaseSetting
		{
			Tag = "0",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.Analog)
		},
		new BaseSetting
		{
			Tag = "1",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.Digital)
		}
	};

	public Visibility PowerLEDVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return powerLEDVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			powerLEDVisible = value;
			OnPropertyChanged("PowerLEDVisible");
		}
	}

	public int JoystickBtnTextSize
	{
		get
		{
			return joystickBtnTextSize;
		}
		set
		{
			joystickBtnTextSize = value;
			OnPropertyChanged("JoystickBtnTextSize");
		}
	}

	public Visibility ScalerBtnVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return scalerBtnVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			scalerBtnVisible = value;
			OnPropertyChanged("ScalerBtnVisible");
		}
	}

	public Visibility MCUBtnVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return mcuBtnVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			mcuBtnVisible = value;
			OnPropertyChanged("MCUBtnVisible");
		}
	}

	public Visibility JoystickFWBtnVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return joystickFWBtnVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			joystickFWBtnVisible = value;
			OnPropertyChanged("JoystickFWBtnVisible");
		}
	}

	public Visibility GISettingVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return giSettingVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			giSettingVisible = value;
			OnPropertyChanged("GISettingVisible");
		}
	}

	public Visibility AudioVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return audioVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			audioVisible = value;
			OnPropertyChanged("AudioVisible");
		}
	}

	public string InfoOnScreen
	{
		get
		{
			return infoOnScreen;
		}
		set
		{
			infoOnScreen = value;
			OnPropertyChanged("InfoOnScreen");
		}
	}

	public Visibility ECOModeVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ecoModeVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			ecoModeVisible = value;
			OnPropertyChanged("ECOModeVisible");
		}
	}

	public bool AutolaunchEnable
	{
		get
		{
			return autolaunchEnable;
		}
		set
		{
			autolaunchEnable = value;
			OnPropertyChanged("AutolaunchEnable");
		}
	}

	public Visibility HDMICECVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return hdmicecVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			hdmicecVisible = value;
			OnPropertyChanged("HDMICECVisible");
		}
	}

	public Visibility ECOVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return ecoVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			ecoVisible = value;
			OnPropertyChanged("ECOVisible");
		}
	}

	public Visibility SettingPageVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return settingPageVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			settingPageVisible = value;
			OnPropertyChanged("SettingPageVisible");
		}
	}

	public Visibility SettingPageWithPowerBtnVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return settingPageWithPowerBtnVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			settingPageWithPowerBtnVisible = value;
			OnPropertyChanged("SettingPageWithPowerBtnVisible");
		}
	}

	public Visibility AudioVolumeVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return audioVolumeVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			audioVolumeVisible = value;
			OnPropertyChanged("AudioVolumeVisible");
		}
	}

	public Visibility QuickChargerVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return quickchargerVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			quickchargerVisible = value;
			OnPropertyChanged("QuickChargerVisible");
		}
	}

	public Visibility OSDtimeoutVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return osdtimeoutVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			osdtimeoutVisible = value;
			OnPropertyChanged("OSDtimeoutVisible");
		}
	}

	public string MysticLightName
	{
		get
		{
			return mysticLightName;
		}
		set
		{
			mysticLightName = value;
			OnPropertyChanged("MysticLightName");
		}
	}

	public List<string> MysticLightList
	{
		get
		{
			return mysticLightList;
		}
		set
		{
			mysticLightList = value;
			OnPropertyChanged("MysticLightList");
		}
	}

	public List<string> RGBBrightnessList
	{
		get
		{
			return rgbBrightnessList;
		}
		set
		{
			rgbBrightnessList = value;
			OnPropertyChanged("RGBBrightnessList");
		}
	}

	public Visibility MysticLightVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return mysticLightVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			mysticLightVisible = value;
			OnPropertyChanged("MysticLightVisible");
		}
	}

	public Visibility AudioSelectVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return audioSelectVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			audioSelectVisible = value;
			OnPropertyChanged("AudioSelectVisible");
		}
	}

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

	public GlobalSetting SystemSetting
	{
		get
		{
			return systemSetting;
		}
		set
		{
			systemSetting = value;
			OnPropertyChanged("SystemSetting");
		}
	}

	public List<string> FivewayList
	{
		get
		{
			return fivewayList;
		}
		set
		{
			fivewayList = value;
			OnPropertyChanged("FivewayList");
		}
	}

	public List<BaseSetting> PowerBtnList
	{
		get
		{
			return powerbtnList;
		}
		set
		{
			powerbtnList = value;
			OnPropertyChanged("PowerBtnList");
		}
	}

	public List<string> LanguageList
	{
		get
		{
			return languageList;
		}
		set
		{
			languageList = value;
			OnPropertyChanged("LanguageList");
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

	public List<BaseSetting> InputSourceList
	{
		get
		{
			return inputSourceList;
		}
		set
		{
			inputSourceList = value;
			OnPropertyChanged("InputSourceList");
		}
	}

	public List<BaseSetting> TransparencyList
	{
		get
		{
			return transparencyList;
		}
		set
		{
			transparencyList = value;
			OnPropertyChanged("TransparencyList");
		}
	}

	public List<BaseSetting> AudioSourceList
	{
		get
		{
			return audioSourceList;
		}
		set
		{
			audioSourceList = value;
			OnPropertyChanged("AudioSourceList");
		}
	}

	public event EventHandler OnOneSettingDone;

	public event dlg_CheckGlobalStatusDone OnCheckGlobalStatusDone;

	public event PropertyChangedEventHandler PropertyChanged;

	public SettingViewModel()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Init();
	}

	private void Init()
	{
		microKeyUnit = MicroKeyUnit.GetInstance();
		monitorCtrlUnit = MonitorCtrlUnit.GetInstance();
		monitorCtrlUnit.OnApplySettingDone += monitorCtrlUnit_OnApplySettingDone;
		monitorCtrlUnit.OnOneSettingDone += monitorCtrlUnit_OnOneSettingDone;
		monitorCtrlUnit.OnCommandSent += MonitorCtrlUnit_OnCommandSent;
		monitorCtrlUnit.OnCheckGlobalStatus += MonitorCtrlUnit_OnCheckGlobalStatus;
		monitorCtrlUnit.OnSystemSettingResult += MonitorCtrlUnit_OnSystemSettingResult;
		hotkeyUnit = HotkeyUnit.newInstance();
		hotkeyUnit.InitTable((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion());
		pConvert = ProfileConverter.GetInstance();
		pConvert.OnConvertDone += pConvert_OnConvertDone;
		InitNaviKeyList();
		InitDefaultNavikeyValue();
		LoadHotkeySetting();
		UpdateInputSource();
		fwUpdater = FWUpdater.GetInstance();
		UpdateFWBtnUI();
	}

	private void MonitorCtrlUnit_OnSystemSettingResult(BaseCmdResult cmdResult)
	{
		if (cmdResult != null)
		{
			CMDs cMDs = new CMDs();
			cMDs.SetCMDs(SystemSetting.InputSource);
			if (cmdResult.CmdType == CommandType.InputSource)
			{
				monitorCtrlUnit.CheckSystemSettingStatus(cMDs, monitorCtrlUnit.GetMonitorIndex());
			}
		}
	}

	private void MonitorCtrlUnit_OnCheckGlobalStatus(List<BaseCmd> cmds)
	{
		foreach (BaseCmd c in cmds)
		{
			BaseCmd baseCmd = pConvert.GetSourceProfile().GetSyncGlobalSettingCMDs((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()).Find((BaseCmd p) => p.CmdType == c.CmdType);
			if (baseCmd != null && baseCmd.Enabled)
			{
				baseCmd.CmdValue = c.CmdValue;
			}
		}
		if (this.OnCheckGlobalStatusDone != null)
		{
			this.OnCheckGlobalStatusDone();
		}
	}

	public void SyncGlobalStatusWithMonitor()
	{
		List<BaseCmd> syncGlobalSettingCMDs = pConvert.GetSourceProfile().GetSyncGlobalSettingCMDs((MonitorFactory.ModelType)devCoordinator.GetCurrentModel());
		if (syncGlobalSettingCMDs != null)
		{
			CMDs cMDs = new CMDs();
			cMDs.SetCMDs(syncGlobalSettingCMDs);
			monitorCtrlUnit.SyncGlobalSettingStatus(cMDs);
		}
	}

	public void InitSettingData()
	{
		try
		{
			hotkeyUnit.InitTable((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion());
			InitNaviKeyList();
			InitDefaultNavikeyValue();
			LoadHotkeySetting();
			if (HotkeyEnabled)
			{
				AddHotkey();
			}
			UpdateInputSource();
			UpdateFWBtnUI();
		}
		catch
		{
		}
	}

	private void MonitorCtrlUnit_OnCommandSent(object sender, EventArgs e)
	{
		if (this.OnOneSettingDone != null)
		{
			this.OnOneSettingDone(null, null);
		}
	}

	private void UpdateInputSource()
	{
		switch ((MonitorFactory.ModelType)devCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MAG251RX:
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272R:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG322CR:
		case MonitorFactory.ModelType.MAG272C:
		case MonitorFactory.ModelType.MAG272:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG242RX60N:
		{
			List<BaseSetting> list = new List<BaseSetting>
			{
				new BaseSetting
				{
					Tag = "0",
					Content = LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI1)
				},
				new BaseSetting
				{
					Tag = "1",
					Content = LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI2)
				},
				new BaseSetting
				{
					Tag = "2",
					Content = LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayPort)
				},
				new BaseSetting
				{
					Tag = "3",
					Content = "Type-C"
				}
			};
			InputSourceList = list;
			break;
		}
		case MonitorFactory.ModelType.PAG304CR2:
		{
			List<BaseSetting> list = new List<BaseSetting>
			{
				new BaseSetting
				{
					Tag = "0",
					Content = "HDMI"
				},
				new BaseSetting
				{
					Tag = "1",
					Content = "DP"
				},
				new BaseSetting
				{
					Tag = "2",
					Content = "Type-C"
				}
			};
			InputSourceList = list;
			break;
		}
		default:
		{
			List<BaseSetting> list = new List<BaseSetting>
			{
				new BaseSetting
				{
					Tag = "0",
					Content = LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI1)
				},
				new BaseSetting
				{
					Tag = "1",
					Content = LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI2)
				},
				new BaseSetting
				{
					Tag = "2",
					Content = LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayPort)
				}
			};
			InputSourceList = list;
			break;
		}
		}
	}

	private void monitorCtrlUnit_OnApplySettingDone(object sender, EventArgs e)
	{
		IsSettingDone = true;
	}

	private void monitorCtrlUnit_OnOneSettingDone(object sender, EventArgs e)
	{
		BaseCmdResult baseCmdResult = sender as BaseCmdResult;
		if (!baseCmdResult.CmdResult && baseCmdResult.CmdType == CommandType.InputSource)
		{
			InputSourceList[PreInputSource].IsChecked = true;
		}
		IsSettingDone = true;
		if (this.OnOneSettingDone != null)
		{
			this.OnOneSettingDone(sender, null);
		}
	}

	private void pConvert_OnConvertDone(object sender, EventArgs e)
	{
		LoadGlobalSetting();
	}

	private void UpdateUI()
	{
		try
		{
			InputSourceList[SystemSetting.InputSource.CmdValue].IsChecked = true;
			TransparencyList[TransparencyList.Count - SystemSetting.Transparency.CmdValue - 1].IsChecked = true;
			AudioSourceList[systemSetting.AudioSelect.CmdValue].IsChecked = true;
			PowerBtnList[systemSetting.PowerButton.CmdValue].IsChecked = true;
		}
		catch
		{
		}
	}

	private void LoadHotkeySetting()
	{
		HotkeyList = hotkeyUnit.GetFunctionList();
		HotkeyEnabled = GetHotkeyStatus();
	}

	public void ChangeHotkeySetting(int index)
	{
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

	public void LoadGlobalSetting()
	{
		try
		{
			SystemSetting = pConvert.GetSourceProfile().Global;
			naviup = SystemSetting.FiveWayHotkeyUp.CmdValue;
			navidown = SystemSetting.FiveWayHotkeyDown.CmdValue;
			navileft = SystemSetting.FiveWayHotkeyLeft.CmdValue;
			naviright = SystemSetting.FiveWayHotkeyRight.CmdValue;
		}
		catch
		{
		}
		UpdateUI();
	}

	public void SendCMD(CommandType type, int value)
	{
		CheckSettingStatusCMD(new BaseCmd
		{
			CmdType = type,
			CmdValue = value
		});
	}

	public void SelectInputSource(CommandType type, int value)
	{
		PreInputSource = SystemSetting.InputSource.CmdValue;
		switch ((MonitorFactory.ModelType)devCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			if (devCoordinator.GetUARTVersion() >= 21)
			{
				CheckSettingStatusCMD(new BaseCmd
				{
					CmdType = SystemSetting.InputSource.CmdType,
					CmdValue = value,
					DelayTime = 10000
				});
			}
			else
			{
				SendCMD(type, value);
			}
			break;
		case MonitorFactory.ModelType.MPG346CQRFX24:
			CheckSettingStatusCMD(new BaseCmd
			{
				CmdType = SystemSetting.InputSource.CmdType,
				CmdValue = value,
				DelayTime = 10000
			});
			break;
		default:
			SendCMD(type, value);
			break;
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

	public bool GetHotkeyStatus()
	{
		string keyValue = string.Empty;
		RegistryUnit.TryGetKeyValue(RegistryUnit.path, RegistryUnit.hotkeyNameKey, out keyValue);
		if (!string.IsNullOrEmpty(keyValue))
		{
			return Convert.ToBoolean(keyValue);
		}
		return false;
	}

	public void RestoreDefaultNaviKey()
	{
		naviup = defaultNaviup;
		navidown = defaultNavidown;
		navileft = defaultNavileft;
		naviright = defaultNaviright;
		SystemSetting.FiveWayHotkeyUp.CmdValue = defaultNaviup;
		SystemSetting.FiveWayHotkeyDown.CmdValue = defaultNavidown;
		SystemSetting.FiveWayHotkeyLeft.CmdValue = defaultNavileft;
		SystemSetting.FiveWayHotkeyRight.CmdValue = defaultNaviright;
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(SystemSetting.FiveWayHotkeyUp);
		list.Add(SystemSetting.FiveWayHotkeyDown);
		list.Add(SystemSetting.FiveWayHotkeyLeft);
		list.Add(SystemSetting.FiveWayHotkeyRight);
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(list);
		monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	private void InitNaviKeyList()
	{
		switch ((MonitorFactory.ModelType)devCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG27C:
			FivewayList = MPG27CList;
			break;
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MAG271CQP:
			FivewayList = MPG27CQList;
			break;
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG271V:
			FivewayList = MPG27CList;
			break;
		case MonitorFactory.ModelType.MAG251RX:
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272R:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG322CR:
		case MonitorFactory.ModelType.MAG272C:
		case MonitorFactory.ModelType.MAG272:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
			FivewayList = MAG272CList;
			break;
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
			FivewayList = MPG341CQRVList;
			break;
		case MonitorFactory.ModelType.MPG343CQR:
			FivewayList = MPG343CQRList;
			break;
		case MonitorFactory.ModelType.AG321CQR:
			FivewayList = AG321CQRList;
			break;
		case MonitorFactory.ModelType.AG321CR:
			FivewayList = AG321CRList;
			break;
		case MonitorFactory.ModelType.MAG301CR3:
			FivewayList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InformationOnScreen)
			};
			break;
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			FivewayList = MAG2742List;
			break;
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			FivewayList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision)
			};
			break;
		case MonitorFactory.ModelType.PAG304CR2:
			FivewayList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InformationOnScreen)
			};
			break;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			FivewayList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.SmartCrosshair),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
				"KVM"
			};
			break;
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG242RX60N:
			FivewayList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.SmartCrosshair),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
				LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope),
				"KVM"
			};
			break;
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			FivewayList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.SmartCrosshair),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
				"KVM"
			};
			break;
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			FivewayList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
				"KVM"
			};
			break;
		case MonitorFactory.ModelType.MAG401QR:
			if (devCoordinator.GetUARTVersion() >= 52)
			{
				FivewayList = new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
					LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
					LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
					LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
					LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
					LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
					LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
					LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
					LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
					LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
					"KVM"
				};
			}
			else
			{
				FivewayList = new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
					LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
					LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
					LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
					LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
					LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
					LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
					LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
					LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
					LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
					LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope),
					"KVM"
				};
			}
			break;
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			FivewayList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.SmartCrosshair),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
				LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope),
				"KVM",
				LanguageProvider.FindString(LanguageProvider.ResourceType.AI_DualMode)
			};
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
			FivewayList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.SmartCrosshair),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
				LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AI_DualMode)
			};
			break;
		}
		SystemSetting.FiveWayHotkeyUp.CmdValue = naviup;
		SystemSetting.FiveWayHotkeyDown.CmdValue = navidown;
		SystemSetting.FiveWayHotkeyLeft.CmdValue = navileft;
		SystemSetting.FiveWayHotkeyRight.CmdValue = naviright;
	}

	private void InitDefaultNavikeyValue()
	{
		switch ((MonitorFactory.ModelType)devCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG242RX60N:
			defaultNaviup = 2;
			defaultNavidown = 3;
			defaultNavileft = 11;
			defaultNaviright = 5;
			break;
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			defaultNaviup = 2;
			defaultNavidown = 3;
			defaultNavileft = 12;
			defaultNaviright = 5;
			break;
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			defaultNaviup = 2;
			defaultNavidown = 3;
			defaultNavileft = 10;
			defaultNaviright = 5;
			break;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			defaultNaviup = 2;
			defaultNavidown = 3;
			defaultNavileft = 9;
			defaultNaviright = 5;
			break;
		case MonitorFactory.ModelType.MAG401QR:
			if (devCoordinator.GetUARTVersion() >= 52)
			{
				defaultNaviup = 2;
				defaultNavidown = 3;
				defaultNavileft = 10;
				defaultNaviright = 5;
			}
			else
			{
				defaultNaviup = 2;
				defaultNavidown = 3;
				defaultNavileft = 11;
				defaultNaviright = 5;
			}
			break;
		default:
			defaultNaviup = 2;
			defaultNavidown = 3;
			defaultNavileft = 4;
			defaultNaviright = 5;
			break;
		}
	}

	public void SetAutoStartUp(bool enabled)
	{
		if (!Unit.UpdateTaskEnabled(enabled))
		{
			Unit.CreateScheduleTask(enabled);
		}
	}

	public void CheckModelLayout()
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
		UpdateUI_AudioSource(currentModel);
		UpdateUI_ECOFriendly(currentModel);
		UpdateUI_PowerLED(currentModel);
		UpdateUI_AudioVolume(currentModel);
		UpdateUI_QuickCharger(currentModel);
		UpdateUI_SettingPage(currentModel);
		UpdateUI_HDMICEC(currentModel);
		UpdateUI_InfoOnScreen(currentModel);
		UpdateUI_AudioPanel(currentModel);
		UpdateUI_RGBLEDSetting(currentModel);
		UpdateUI_Layout();
	}

	private void UpdateUI_Layout()
	{
		if (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName == "fr")
		{
			JoystickBtnTextSize = 12;
		}
		else
		{
			JoystickBtnTextSize = 14;
		}
	}

	private void UpdateUI_AudioPanel(MonitorFactory.ModelType model)
	{
		AudioVisible = (Visibility)2;
	}

	public MonitorFactory.ModelType GetCurModel()
	{
		return (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
	}

	private void UpdateUI_InfoOnScreen(MonitorFactory.ModelType model)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			InfoOnScreen = LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen);
			break;
		default:
			InfoOnScreen = LanguageProvider.FindString(LanguageProvider.ResourceType.InformationOnScreen);
			break;
		}
	}

	private void UpdateUI_ECOMode(MonitorFactory.ModelType mode)
	{
		switch (mode)
		{
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG275R2:
			ECOModeVisible = (Visibility)0;
			break;
		default:
			ECOModeVisible = (Visibility)2;
			break;
		}
	}

	public void UpdateUI_SettingPage(MonitorFactory.ModelType model)
	{
		if (GIModelFactory.CheckGISupported(model))
		{
			SettingPageVisible = (Visibility)2;
			SettingPageWithPowerBtnVisible = (Visibility)2;
			GISettingVisible = (Visibility)0;
			return;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
			SettingPageVisible = (Visibility)2;
			SettingPageWithPowerBtnVisible = (Visibility)0;
			GISettingVisible = (Visibility)2;
			break;
		case MonitorFactory.ModelType.MAG251RX:
			if (devCoordinator.GetUARTVersion() == 49)
			{
				SettingPageVisible = (Visibility)2;
				SettingPageWithPowerBtnVisible = (Visibility)0;
			}
			else
			{
				SettingPageVisible = (Visibility)0;
				SettingPageWithPowerBtnVisible = (Visibility)2;
			}
			GISettingVisible = (Visibility)2;
			break;
		default:
			SettingPageVisible = (Visibility)0;
			SettingPageWithPowerBtnVisible = (Visibility)2;
			GISettingVisible = (Visibility)2;
			break;
		}
	}

	private void UpdateUI_AudioSource(MonitorFactory.ModelType model)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MAG271V:
		case MonitorFactory.ModelType.MAG251RX:
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272R:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG322CR:
		case MonitorFactory.ModelType.MAG272C:
		case MonitorFactory.ModelType.MAG272:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG271CQP:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			AudioSelectVisible = (Visibility)2;
			break;
		case MonitorFactory.ModelType.MPG27C:
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			AudioSelectVisible = (Visibility)0;
			break;
		case (MonitorFactory.ModelType)7:
		case (MonitorFactory.ModelType)8:
		case (MonitorFactory.ModelType)15:
		case (MonitorFactory.ModelType)25:
		case (MonitorFactory.ModelType)35:
		case (MonitorFactory.ModelType)39:
		case (MonitorFactory.ModelType)40:
		case (MonitorFactory.ModelType)46:
		case (MonitorFactory.ModelType)47:
		case (MonitorFactory.ModelType)51:
		case (MonitorFactory.ModelType)57:
		case (MonitorFactory.ModelType)59:
		case (MonitorFactory.ModelType)73:
		case (MonitorFactory.ModelType)74:
		case (MonitorFactory.ModelType)84:
		case (MonitorFactory.ModelType)85:
		case (MonitorFactory.ModelType)86:
		case (MonitorFactory.ModelType)87:
		case (MonitorFactory.ModelType)88:
		case (MonitorFactory.ModelType)89:
		case (MonitorFactory.ModelType)90:
		case (MonitorFactory.ModelType)92:
		case (MonitorFactory.ModelType)93:
		case (MonitorFactory.ModelType)102:
		case (MonitorFactory.ModelType)103:
		case (MonitorFactory.ModelType)108:
		case (MonitorFactory.ModelType)112:
		case (MonitorFactory.ModelType)113:
		case (MonitorFactory.ModelType)116:
		case (MonitorFactory.ModelType)121:
		case (MonitorFactory.ModelType)122:
		case (MonitorFactory.ModelType)133:
			break;
		}
	}

	private void UpdateUI_QuickCharger(MonitorFactory.ModelType model)
	{
		QuickChargerVisible = (Visibility)2;
	}

	private void UpdateUI_AudioVolume(MonitorFactory.ModelType model)
	{
		AudioVolumeVisible = (Visibility)2;
		OSDtimeoutVisible = (Visibility)0;
	}

	private void UpdateUI_HDMICEC(MonitorFactory.ModelType model)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
			HDMICECVisible = (Visibility)0;
			OSDtimeoutVisible = (Visibility)2;
			break;
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			if (devCoordinator.GetUARTVersion() >= 48)
			{
				HDMICECVisible = (Visibility)0;
				OSDtimeoutVisible = (Visibility)2;
			}
			else
			{
				HDMICECVisible = (Visibility)2;
				OSDtimeoutVisible = (Visibility)0;
			}
			break;
		default:
			HDMICECVisible = (Visibility)2;
			OSDtimeoutVisible = (Visibility)0;
			break;
		}
	}

	private void UpdateUI_PowerLED(MonitorFactory.ModelType model)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			PowerLEDVisible = (Visibility)0;
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			if (devCoordinator.GetUARTVersion() >= 21)
			{
				PowerLEDVisible = (Visibility)0;
			}
			else
			{
				PowerLEDVisible = (Visibility)2;
			}
			break;
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			if (devCoordinator.GetUARTVersion() >= 69)
			{
				PowerLEDVisible = (Visibility)0;
			}
			else
			{
				PowerLEDVisible = (Visibility)2;
			}
			break;
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			if (devCoordinator.GetUARTVersion() >= 59)
			{
				PowerLEDVisible = (Visibility)0;
			}
			else
			{
				PowerLEDVisible = (Visibility)2;
			}
			break;
		default:
			PowerLEDVisible = (Visibility)2;
			break;
		}
	}

	private void UpdateUI_RGBLEDSetting(MonitorFactory.ModelType model)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			MysticLightVisible = (Visibility)0;
			break;
		default:
			MysticLightVisible = (Visibility)2;
			break;
		}
		if (model == MonitorFactory.ModelType.MEG342C_QD_OLED)
		{
			MysticLightName = "SpectrumBar";
			MysticLightList = new List<string> { "OFF", "MSI - Mystic Light", "MSI - Glow Sync" };
		}
		else
		{
			MysticLightName = "RGB LED";
			MysticLightList = new List<string> { "OFF", "MSI - Mystic Light" };
		}
	}

	private void UpdateUI_ECOFriendly(MonitorFactory.ModelType model)
	{
		if (ECOFriendlyUnit.CheckSupportECOFriendly(model, devCoordinator.GetUARTVersion()))
		{
			ECOVisible = (Visibility)0;
		}
		else
		{
			ECOVisible = (Visibility)2;
		}
	}

	public void SetProfileInterface(IProfileCMDSending instance)
	{
		iProfileCMDSending = instance;
	}

	public void SendECOFriendlyCMD(int Enabled)
	{
		if (iProfileCMDSending != null)
		{
			BaseCmd cmd = new BaseCmd
			{
				CmdType = CommandType.ECOFriendly,
				CmdValue = Enabled
			};
			iProfileCMDSending.SendBehaviorCMD(cmd);
		}
	}

	private void CheckSettingStatusCMD(BaseCmd cmd)
	{
		CMDs cMDs = new CMDs();
		switch (cmd.CmdType)
		{
		case CommandType.DeepSleep:
			if (devCoordinator.GetCurrentModel() == 67)
			{
				cMDs.SetCMDs(SystemSetting.ECOMode);
			}
			else if (devCoordinator.GetUARTVersion() == 49)
			{
				cMDs.SetCMDs(SystemSetting.ECOMode);
			}
			monitorCtrlUnit.SendSettingCMD(cMDs, cmd, monitorCtrlUnit.GetMonitorIndex());
			break;
		case CommandType.Information:
			if (devCoordinator.GetCurrentModel() == 91)
			{
				cMDs.SetCMDs(SystemSetting.Information);
				monitorCtrlUnit.SendSettingCMD(cMDs, cmd, monitorCtrlUnit.GetMonitorIndex());
			}
			else
			{
				cMDs.SetCMDs(cmd);
				monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
			}
			break;
		case CommandType.InputSource:
			cMDs.SetCMDs(cmd);
			monitorCtrlUnit.SendSystemSettingCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
			break;
		default:
			cMDs.SetCMDs(cmd);
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
			break;
		}
	}

	public bool IsFWUpdateSupport()
	{
		if (fwUpdater.CheckSupport((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()) || MCUFWUpdateLibrary.DeviceFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			return true;
		}
		return false;
	}

	public void UpdateFWBtnUI()
	{
		if (fwUpdater.CheckSupport((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()) && MCUFWUpdateLibrary.DeviceFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			MCUBtnVisible = (Visibility)0;
			ScalerBtnVisible = (Visibility)0;
		}
		else if (fwUpdater.CheckSupport((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()) && !MCUFWUpdateLibrary.DeviceFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			MCUBtnVisible = (Visibility)2;
			ScalerBtnVisible = (Visibility)0;
		}
		else if (!fwUpdater.CheckSupport((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()) && MCUFWUpdateLibrary.DeviceFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			MCUBtnVisible = (Visibility)0;
			ScalerBtnVisible = (Visibility)2;
		}
		else
		{
			MCUBtnVisible = (Visibility)2;
			ScalerBtnVisible = (Visibility)2;
		}
		if (JoystickFWUpdateLibrary.DeviceFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			JoystickFWBtnVisible = (Visibility)0;
		}
		else
		{
			JoystickFWBtnVisible = (Visibility)2;
		}
	}

	public int ConvertBrightnessValueToIndex()
	{
		if (SystemSetting.RGBBrightness.CmdValue > 80 && SystemSetting.RGBBrightness.CmdValue <= 100)
		{
			return 4;
		}
		if (SystemSetting.RGBBrightness.CmdValue > 60 && SystemSetting.RGBBrightness.CmdValue <= 80)
		{
			return 3;
		}
		if (SystemSetting.RGBBrightness.CmdValue > 40 && SystemSetting.RGBBrightness.CmdValue <= 60)
		{
			return 2;
		}
		if (SystemSetting.RGBBrightness.CmdValue > 20 && SystemSetting.RGBBrightness.CmdValue <= 40)
		{
			return 1;
		}
		return 0;
	}

	public void SendRGBBrightnessCMD(int index)
	{
		int num = 0;
		num = index switch
		{
			4 => 100, 
			3 => 80, 
			2 => 60, 
			1 => 40, 
			_ => 20, 
		};
		SystemSetting.RGBBrightness.CmdValue = num;
		SendCMD(CommandType.RGBBrightness, num);
	}

	public int GetMysticLightValue()
	{
		return SystemSetting.MysticLight.CmdValue;
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
