using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GamingMonitor.GI;
using GamingMonitor.Monitor.IconOnScreen;
using GamingMonitor.Monitor.Remote;
using GamingMonitor.MutilLanguage;
using GamingMonitor.SettingPage.Control;
using GamingMonitor.TabPage.Control.AIMenu.GrayOutItem;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.CombineCommand;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using GamingMonitor.ThemeSetting;
using MonitorControlLibrary;
using SteamGameWatcherLibrary;

namespace GamingMonitor.TabPage.Control.AIMenu;

internal class AIMenuViewModel : INotifyPropertyChanged
{
	public delegate void dlg_SetLongCMD();

	public enum ImportFileStatus
	{
		NotProfile,
		Exist,
		NotExist
	}

	private string collaspeBtnText = LanguageProvider.FindString(LanguageProvider.ResourceType.Collaspeall);

	private List<ItemSettingInfo> longCMDColorTemperatureList = new List<ItemSettingInfo>
	{
		new ItemSettingInfo
		{
			Tag = "0",
			Content = "5000K"
		},
		new ItemSettingInfo
		{
			Tag = "1",
			Content = "6500K"
		},
		new ItemSettingInfo
		{
			Tag = "2",
			Content = "7500K"
		},
		new ItemSettingInfo
		{
			Tag = "3",
			Content = "9300K"
		},
		new ItemSettingInfo
		{
			Tag = "4",
			Content = "10000K"
		},
		new ItemSettingInfo
		{
			Tag = "5",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
		}
	};

	private List<string> osdRotateList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.ZeroDegree),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Native90Degree),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Postive90Degree)
	};

	private bool sysWarp;

	private List<string> pipRatioList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
		LanguageProvider.FindString(LanguageProvider.ResourceType.FullScreen)
	};

	private List<ItemSettingInfo> aiBrightnessList = new List<ItemSettingInfo>
	{
		new ItemSettingInfo
		{
			Tag = "0",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.OFF)
		},
		new ItemSettingInfo
		{
			Tag = "1",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.Auto)
		},
		new ItemSettingInfo
		{
			Tag = "2",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
		}
	};

	private List<string> aiVisionList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level1),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level2),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level3)
	};

	private List<string> aiCareSensorActiveModeList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.SystemMode),
		LanguageProvider.FindString(LanguageProvider.ResourceType.MonitorMode)
	};

	private List<BaseSetting> crosshairColorList = new List<BaseSetting>
	{
		new BaseSetting
		{
			Tag = "0",
			Content = "Adaptive"
		},
		new BaseSetting
		{
			Tag = "1",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
		}
	};

	private List<BaseSetting> crosshairIconSizeList = new List<BaseSetting>
	{
		new BaseSetting
		{
			Tag = "0",
			Content = "x0.5"
		},
		new BaseSetting
		{
			Tag = "1",
			Content = "x1.0"
		},
		new BaseSetting
		{
			Tag = "2",
			Content = "x1.5"
		}
	};

	private List<string> brightnessControl = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
	};

	private double pxpWarpWidth;

	private bool pxpWarp;

	private bool nonAppPanelVisible;

	private bool ainWarp;

	private bool gfWarp;

	private bool imageWarp;

	private bool imageWarp2 = true;

	private List<ModeInfo> monitorModeList = new List<ModeInfo>
	{
		new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), PageFactory.ModeType.User),
		new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), PageFactory.ModeType.FPS),
		new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), PageFactory.ModeType.Racing),
		new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), PageFactory.ModeType.RTS),
		new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), PageFactory.ModeType.RPG),
		new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), PageFactory.ModeType.Reader),
		new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), PageFactory.ModeType.Cinema),
		new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), PageFactory.ModeType.Designer)
	};

	private List<BaseSetting> dualModeList = new List<BaseSetting>
	{
		new BaseSetting
		{
			Tag = "0",
			Content = "UHD"
		},
		new BaseSetting
		{
			Tag = "1",
			Content = "FHD"
		}
	};

	private List<BaseSetting> rgbBrightnessList = new List<BaseSetting>
	{
		new BaseSetting
		{
			Tag = "20",
			Content = "20%"
		},
		new BaseSetting
		{
			Tag = "40",
			Content = "40%"
		},
		new BaseSetting
		{
			Tag = "60",
			Content = "60%"
		},
		new BaseSetting
		{
			Tag = "80",
			Content = "80%"
		},
		new BaseSetting
		{
			Tag = "100",
			Content = "100%"
		}
	};

	private string mysticLightName = "SpectrumBar";

	private List<string> mysticLightList = new List<string> { "OFF", "MSI - Mystic Light", "MSI - Glow Sync" };

	private List<BaseSetting> osdTimeOutList = new List<BaseSetting>
	{
		new BaseSetting
		{
			Tag = "5",
			Content = "5 " + LanguageProvider.FindString(LanguageProvider.ResourceType.Sec)
		},
		new BaseSetting
		{
			Tag = "10",
			Content = "10 " + LanguageProvider.FindString(LanguageProvider.ResourceType.Sec)
		},
		new BaseSetting
		{
			Tag = "15",
			Content = "15 " + LanguageProvider.FindString(LanguageProvider.ResourceType.Sec)
		},
		new BaseSetting
		{
			Tag = "20",
			Content = "20 " + LanguageProvider.FindString(LanguageProvider.ResourceType.Sec)
		},
		new BaseSetting
		{
			Tag = "25",
			Content = "25 " + LanguageProvider.FindString(LanguageProvider.ResourceType.Sec)
		},
		new BaseSetting
		{
			Tag = "30",
			Content = "30 " + LanguageProvider.FindString(LanguageProvider.ResourceType.Sec)
		}
	};

	private List<BaseSetting> transparencyList = new List<BaseSetting>
	{
		new BaseSetting
		{
			Tag = "0",
			Content = "0"
		},
		new BaseSetting
		{
			Tag = "1",
			Content = "1"
		},
		new BaseSetting
		{
			Tag = "2",
			Content = "2"
		},
		new BaseSetting
		{
			Tag = "3",
			Content = "3"
		},
		new BaseSetting
		{
			Tag = "4",
			Content = "4"
		},
		new BaseSetting
		{
			Tag = "5",
			Content = "5"
		}
	};

	private List<string> powerButtonList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Standby)
	};

	private ObservableCollection<PIPOptionsInfo> pipOptionsList = new ObservableCollection<PIPOptionsInfo>
	{
		new PIPOptionsInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.OFF), 0),
		new PIPOptionsInfo("PIP", 1),
		new PIPOptionsInfo("PBP", 2)
	};

	private ObservableCollection<AlarmClockInfo> alarmClockList = new ObservableCollection<AlarmClockInfo>
	{
		new AlarmClockInfo(1, 15, 0),
		new AlarmClockInfo(2, 30, 0),
		new AlarmClockInfo(3, 45, 0),
		new AlarmClockInfo(4, 60, 0)
	};

	private bool changePosition;

	private List<string> gammaList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level1),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level2),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level3),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level4),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level5)
	};

	private List<string> localDimmingList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level1),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level2),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level3)
	};

	private Thickness modeMargin = new Thickness(0.0, 0.0, 0.0, 0.0);

	private bool isProfileValueChange;

	private List<string> smartcrosshairList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.White),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Red),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AutoColor)
	};

	private List<string> displayHDRList = new List<string>
	{
		"True Black 400",
		LanguageProvider.FindString(LanguageProvider.ResourceType.Peak1000Nits)
	};

	private List<string> pipSizeList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.SmallSize),
		LanguageProvider.FindString(LanguageProvider.ResourceType.MediumSize),
		LanguageProvider.FindString(LanguageProvider.ResourceType.LargeSize)
	};

	private List<string> contrastEnhanceList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Weak),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Medium),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Strong),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Strongest)
	};

	private List<string> responseTimeList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Normal),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Fast),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Fastest)
	};

	private List<string> colorTemperatureList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.NormalColor),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Cool),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Warm),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Customization)
	};

	private List<string> nightvisionList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Normal),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Strong),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Strongest),
		"A.I."
	};

	private List<string> hdmiFunctionList = new List<string> { "4K 120Hz - Console", "4K 144Hz - PC" };

	private List<string> optixSizeList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.SmallSize),
		LanguageProvider.FindString(LanguageProvider.ResourceType.MediumSize),
		LanguageProvider.FindString(LanguageProvider.ResourceType.LargeSize)
	};

	private List<string> ratioList = new List<string> { "x1.5", "x2", "x4" };

	private List<string> pbpModeList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Mode1),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Mode2)
	};

	private List<string> usbTypeList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
		"Upstream",
		"Type C"
	};

	private ObservableCollection<BaseRadioBtn> crosshairList = new ObservableCollection<BaseRadioBtn>
	{
		new BaseRadioBtn
		{
			Tag = "1",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_1_red.png")))
		},
		new BaseRadioBtn
		{
			Tag = "2",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_2_red.png")))
		},
		new BaseRadioBtn
		{
			Tag = "3",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_3_red.png")))
		},
		new BaseRadioBtn
		{
			Tag = "4",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_4_red.png")))
		},
		new BaseRadioBtn
		{
			Tag = "5",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_5_red.png")))
		},
		new BaseRadioBtn
		{
			Tag = "6",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_6_red.png")))
		},
		new BaseRadioBtn
		{
			Tag = "7",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_1_white.png")))
		},
		new BaseRadioBtn
		{
			Tag = "8",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_2_white.png")))
		},
		new BaseRadioBtn
		{
			Tag = "9",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_3_white.png")))
		},
		new BaseRadioBtn
		{
			Tag = "10",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_4_white.png")))
		},
		new BaseRadioBtn
		{
			Tag = "11",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_5_white.png")))
		},
		new BaseRadioBtn
		{
			Tag = "12",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_6_white.png")))
		}
	};

	private int popupOLEDTextSize;

	private int panelProtectButtonWidth = 90;

	private bool crosshairPositionIsOpen;

	private bool refreshratePositionIsOpen;

	private bool alarmclockPositionIsOpen;

	private bool colorTemperatureCustomIsOpen;

	private List<string> minList;

	private List<string> secList;

	private List<string> screenSizeList = new List<string> { "19\"", "24\"", "4:3", "16:9" };

	private List<string> inputSourceList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI1),
		LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI2),
		LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayPort)
	};

	private List<string> pbpSourceList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI1),
		LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI2),
		LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayPort)
	};

	private List<string> osdShowLocList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop),
		LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom)
	};

	private string freesyncText = "Adaptive Sync";

	private List<string> pipShowLocList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop),
		LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom)
	};

	private List<AIMenuAppInfo> localProfileList = new List<AIMenuAppInfo>();

	private ObservableCollection<AIMenuAppInfo> savedProfileList = new ObservableCollection<AIMenuAppInfo>();

	private string linkAppName = string.Empty;

	private ProfileInfo curProfile;

	private ObservableCollection<AIMenuAppInfo> profileList = new ObservableCollection<AIMenuAppInfo>();

	private MonitorCtrlUnit monitorCtrlUnit;

	private DeviceCoordinator deviceCoordinator;

	private OSDCoordinator osdCoordinator;

	private PageUnit pageUnit;

	private NamedPipeClient namedPipe;

	private ProfileEditor profileEditor;

	private ProfileConverter pConvert;

	private Thread detectAppThread;

	private AutoResetEvent resetEvent;

	private SteamAppModel steamAppModel;

	private ConvertFactory convertFactory;

	private CheckGrayOutConverter grayOutItemConverter;

	private object AILockobj = new object();

	private string appName = string.Empty;

	private string savedAppName = string.Empty;

	private bool IsTrdRunning;

	private bool isDetected;

	private int BaseTimerValue = 100;

	private int BaseColorValue = 1000;

	public string CollaspeBtnText
	{
		get
		{
			return collaspeBtnText;
		}
		set
		{
			collaspeBtnText = value;
			OnPropertyChanged("CollaspeBtnText");
		}
	}

	public List<ItemSettingInfo> LongCMDColorTemperatureList
	{
		get
		{
			return longCMDColorTemperatureList;
		}
		set
		{
			longCMDColorTemperatureList = value;
			OnPropertyChanged("LongCMDColorTemperatureList");
		}
	}

	public List<string> OSDRotateList
	{
		get
		{
			return osdRotateList;
		}
		set
		{
			osdRotateList = value;
			OnPropertyChanged("OSDRotateList");
		}
	}

	public bool SysWarp
	{
		get
		{
			return sysWarp;
		}
		set
		{
			sysWarp = value;
			OnPropertyChanged("SysWarp");
		}
	}

	public List<string> PIPRatioList
	{
		get
		{
			return pipRatioList;
		}
		set
		{
			pipRatioList = value;
			OnPropertyChanged("PIPRatioList");
		}
	}

	public List<ItemSettingInfo> AIBrightnessList
	{
		get
		{
			return aiBrightnessList;
		}
		set
		{
			aiBrightnessList = value;
			OnPropertyChanged("AIBrightnessList");
		}
	}

	public List<string> AIVisionList
	{
		get
		{
			return aiVisionList;
		}
		set
		{
			aiVisionList = value;
			OnPropertyChanged("AIVisionList");
		}
	}

	public List<string> AICareSensorActiveModeList
	{
		get
		{
			return aiCareSensorActiveModeList;
		}
		set
		{
			aiCareSensorActiveModeList = value;
			OnPropertyChanged("AICareSensorActiveModeList");
		}
	}

	public List<BaseSetting> CrosshairColorList
	{
		get
		{
			return crosshairColorList;
		}
		set
		{
			crosshairColorList = value;
			OnPropertyChanged("CrosshairColorList");
		}
	}

	public List<BaseSetting> CrosshairIconSizeList
	{
		get
		{
			return crosshairIconSizeList;
		}
		set
		{
			crosshairIconSizeList = value;
			OnPropertyChanged("CrosshairIconSizeList");
		}
	}

	public List<string> BrightnessControl
	{
		get
		{
			return brightnessControl;
		}
		set
		{
			brightnessControl = value;
			OnPropertyChanged("BrightnessControl");
		}
	}

	public double PXPWarpWidth
	{
		get
		{
			return pxpWarpWidth;
		}
		set
		{
			pxpWarpWidth = value;
			OnPropertyChanged("PXPWarpWidth");
		}
	}

	public bool PXPWarp
	{
		get
		{
			return pxpWarp;
		}
		set
		{
			pxpWarp = value;
			OnPropertyChanged("PXPWarp");
		}
	}

	public bool NonAppPanelVisible
	{
		get
		{
			return nonAppPanelVisible;
		}
		set
		{
			nonAppPanelVisible = value;
			OnPropertyChanged("NonAppPanelVisible");
		}
	}

	public bool AINWarp
	{
		get
		{
			return ainWarp;
		}
		set
		{
			ainWarp = value;
			OnPropertyChanged("AINWarp");
		}
	}

	public bool GFWarp
	{
		get
		{
			return gfWarp;
		}
		set
		{
			gfWarp = value;
			OnPropertyChanged("GFWarp");
		}
	}

	public bool ImageWarp
	{
		get
		{
			return imageWarp;
		}
		set
		{
			imageWarp = value;
			OnPropertyChanged("ImageWarp");
		}
	}

	public bool ImageWarp2
	{
		get
		{
			return imageWarp2;
		}
		set
		{
			imageWarp2 = value;
			OnPropertyChanged("ImageWarp2");
		}
	}

	public List<ModeInfo> MonitorModeList
	{
		get
		{
			return monitorModeList;
		}
		set
		{
			monitorModeList = value;
			OnPropertyChanged("MonitorModeList");
		}
	}

	public List<BaseSetting> DualModeList
	{
		get
		{
			return dualModeList;
		}
		set
		{
			dualModeList = value;
			OnPropertyChanged("DualModeList");
		}
	}

	public List<BaseSetting> RGBBrightnessList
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

	public List<BaseSetting> OSDTimeOutList
	{
		get
		{
			return osdTimeOutList;
		}
		set
		{
			osdTimeOutList = value;
			OnPropertyChanged("OSDTimeOutList");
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

	public List<string> PowerButtonList
	{
		get
		{
			return powerButtonList;
		}
		set
		{
			powerButtonList = value;
			OnPropertyChanged("PowerButtonList");
		}
	}

	public ObservableCollection<PIPOptionsInfo> PIPOptionsList
	{
		get
		{
			return pipOptionsList;
		}
		set
		{
			pipOptionsList = value;
			OnPropertyChanged("PIPOptionsList");
		}
	}

	public ObservableCollection<AlarmClockInfo> AlarmClockList
	{
		get
		{
			return alarmClockList;
		}
		set
		{
			alarmClockList = value;
			OnPropertyChanged("AlarmClockList");
		}
	}

	public bool ChangePosition
	{
		get
		{
			return changePosition;
		}
		set
		{
			changePosition = value;
			OnPropertyChanged("ChangePosition");
		}
	}

	public List<string> GammaList
	{
		get
		{
			return gammaList;
		}
		set
		{
			gammaList = value;
			OnPropertyChanged("GammaList");
		}
	}

	public List<string> LocalDimmingList
	{
		get
		{
			return localDimmingList;
		}
		set
		{
			localDimmingList = value;
			OnPropertyChanged("LocalDimmingList");
		}
	}

	public Thickness ModeMargin
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return modeMargin;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			modeMargin = value;
			OnPropertyChanged("ModeMargin");
		}
	}

	public bool IsProfileValueChange
	{
		get
		{
			return isProfileValueChange;
		}
		set
		{
			isProfileValueChange = value;
			OnPropertyChanged("IsProfileValueChange");
		}
	}

	public List<string> SmartCrosshairList
	{
		get
		{
			return smartcrosshairList;
		}
		set
		{
			smartcrosshairList = value;
			OnPropertyChanged("SmartCrosshairList");
		}
	}

	public List<string> DisplayHDRList
	{
		get
		{
			return displayHDRList;
		}
		set
		{
			displayHDRList = value;
			OnPropertyChanged("DisplayHDRList");
		}
	}

	public List<string> PIPSizeList
	{
		get
		{
			return pipSizeList;
		}
		set
		{
			pipSizeList = value;
			OnPropertyChanged("PIPSizeList");
		}
	}

	public List<string> ContrastEnhanceList
	{
		get
		{
			return contrastEnhanceList;
		}
		set
		{
			contrastEnhanceList = value;
			OnPropertyChanged("ContrastEnhanceList");
		}
	}

	public List<string> ResponseTimeList
	{
		get
		{
			return responseTimeList;
		}
		set
		{
			responseTimeList = value;
			OnPropertyChanged("ResponseTimeList");
		}
	}

	public List<string> ColorTemperatureList
	{
		get
		{
			return colorTemperatureList;
		}
		set
		{
			colorTemperatureList = value;
			OnPropertyChanged("ColorTemperatureList");
		}
	}

	public List<string> NightvisionList => nightvisionList;

	public List<string> HDMIFunctionList
	{
		get
		{
			return hdmiFunctionList;
		}
		set
		{
			hdmiFunctionList = value;
			OnPropertyChanged("HDMIFunctionList");
		}
	}

	public List<string> OptixSizeList
	{
		get
		{
			return optixSizeList;
		}
		set
		{
			optixSizeList = value;
			OnPropertyChanged("OptixSizeList");
		}
	}

	public List<string> RatioList
	{
		get
		{
			return ratioList;
		}
		set
		{
			ratioList = value;
			OnPropertyChanged("RatioList");
		}
	}

	public List<string> PBPModeList
	{
		get
		{
			return pbpModeList;
		}
		set
		{
			pbpModeList = value;
			OnPropertyChanged("PBPModeList");
		}
	}

	public List<string> USBTypeList
	{
		get
		{
			return usbTypeList;
		}
		set
		{
			usbTypeList = value;
			OnPropertyChanged("USBTypeList");
		}
	}

	public ObservableCollection<BaseRadioBtn> CrosshairList
	{
		get
		{
			return crosshairList;
		}
		set
		{
			crosshairList = value;
			OnPropertyChanged("CrosshairList");
		}
	}

	public int PopupOLEDTextSize
	{
		get
		{
			return popupOLEDTextSize;
		}
		set
		{
			popupOLEDTextSize = value;
			OnPropertyChanged("PopupOLEDTextSize");
		}
	}

	public int PanelProtectButtonWidth
	{
		get
		{
			return panelProtectButtonWidth;
		}
		set
		{
			panelProtectButtonWidth = value;
			OnPropertyChanged("PanelProtectButtonWidth");
		}
	}

	public int OSDMemuPosXMax => monitorCtrlUnit.IconPosXMaximum(CommandType.OSDPosition, 0);

	public int OSDMemuPosYMax => monitorCtrlUnit.IconPosYMaximum(CommandType.OSDPosition, 0);

	public int ScreenAssistancePosXMax
	{
		get
		{
			return monitorCtrlUnit.IconPosXMaximum(CommandType.ScreenAssistancePosition, CurProfile.Gaming.AICrosshairIconSize.CmdValue);
		}
		set
		{
			OnPropertyChanged("ScreenAssistancePosXMax");
		}
	}

	public int ScreenAssistancePosYMax
	{
		get
		{
			return monitorCtrlUnit.IconPosYMaximum(CommandType.ScreenAssistancePosition, CurProfile.Gaming.AICrosshairIconSize.CmdValue);
		}
		set
		{
			OnPropertyChanged("ScreenAssistancePosYMax");
		}
	}

	public int RefreshRatePosXMax => monitorCtrlUnit.IconPosXMaximum(CommandType.RefreshRateCustomPosition, 0);

	public int RefreshRatePosYMax => monitorCtrlUnit.IconPosYMaximum(CommandType.RefreshRateCustomPosition, 0);

	public int AlarmClockPosXMax => monitorCtrlUnit.IconPosXMaximum(CommandType.AlarmClockCustomPosition, 0);

	public int AlarmClockPosYMax => monitorCtrlUnit.IconPosYMaximum(CommandType.AlarmClockCustomPosition, 0);

	public int PIPPosXMax
	{
		get
		{
			return monitorCtrlUnit.IconPosXMaximum(CommandType.PIPCustomPosition, CurProfile.PIPPBP.PIPSize.CmdValue);
		}
		set
		{
			OnPropertyChanged("PIPPosXMax");
		}
	}

	public int PIPPosYMax
	{
		get
		{
			return monitorCtrlUnit.IconPosYMaximum(CommandType.PIPCustomPosition, CurProfile.PIPPBP.PIPSize.CmdValue);
		}
		set
		{
			OnPropertyChanged("PIPPosYMax");
		}
	}

	public bool CrosshairPositionIsOpen
	{
		get
		{
			return crosshairPositionIsOpen;
		}
		set
		{
			crosshairPositionIsOpen = value;
			OnPropertyChanged("CrosshairPositionIsOpen");
		}
	}

	public bool RefreshRatePositionIsOpen
	{
		get
		{
			return refreshratePositionIsOpen;
		}
		set
		{
			refreshratePositionIsOpen = value;
			OnPropertyChanged("RefreshRatePositionIsOpen");
		}
	}

	public bool AlarmClockPositionIsOpen
	{
		get
		{
			return alarmclockPositionIsOpen;
		}
		set
		{
			alarmclockPositionIsOpen = value;
			OnPropertyChanged("AlarmClockPositionIsOpen");
		}
	}

	public bool ColorTemperatureCustomIsOpen
	{
		get
		{
			return colorTemperatureCustomIsOpen;
		}
		set
		{
			colorTemperatureCustomIsOpen = value;
			OnPropertyChanged("ColorTemperatureCustomIsOpen");
		}
	}

	public List<string> MinList
	{
		get
		{
			return minList;
		}
		set
		{
			minList = value;
			OnPropertyChanged("MinList");
		}
	}

	public List<string> SecList
	{
		get
		{
			return secList;
		}
		set
		{
			secList = value;
			OnPropertyChanged("SecList");
		}
	}

	public List<string> ScreenSizeList
	{
		get
		{
			return screenSizeList;
		}
		set
		{
			screenSizeList = value;
			OnPropertyChanged("ScreenSizeList");
		}
	}

	public List<string> InputSourceList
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

	public List<string> PBPSourceList
	{
		get
		{
			return pbpSourceList;
		}
		set
		{
			pbpSourceList = value;
			OnPropertyChanged("PBPSourceList");
		}
	}

	public List<string> OSDShowLocList
	{
		get
		{
			return osdShowLocList;
		}
		set
		{
			osdShowLocList = value;
			OnPropertyChanged("OSDShowLocList");
		}
	}

	public string FreeSyncText
	{
		get
		{
			return freesyncText;
		}
		set
		{
			freesyncText = value;
			OnPropertyChanged("FreeSyncText");
		}
	}

	public List<string> PIPShowLocList
	{
		get
		{
			return pipShowLocList;
		}
		set
		{
			pipShowLocList = value;
			OnPropertyChanged("PIPShowLocList");
		}
	}

	public ObservableCollection<AIMenuAppInfo> SavedProfileList
	{
		get
		{
			return savedProfileList;
		}
		set
		{
			savedProfileList = value;
			OnPropertyChanged("SavedProfileList");
		}
	}

	public string LinkAppName
	{
		get
		{
			return linkAppName;
		}
		set
		{
			linkAppName = value;
			OnPropertyChanged("LinkAppName");
		}
	}

	public ProfileInfo CurProfile
	{
		get
		{
			return curProfile;
		}
		set
		{
			curProfile = value;
			OnPropertyChanged("CurProfile");
		}
	}

	public ObservableCollection<AIMenuAppInfo> ProfileList
	{
		get
		{
			return profileList;
		}
		set
		{
			profileList = value;
			OnPropertyChanged("ProfileList");
		}
	}

	public event EventHandler OnMenuProfileApplyDone;

	public event EventHandler OnAppDetected;

	public event dlg_SetLongCMD OnSetLongCMD;

	public event PropertyChangedEventHandler PropertyChanged;

	public AIMenuViewModel()
	{
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b03: Expected O, but got Unknown
		//IL_0afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b08: Expected O, but got Unknown
		//IL_0b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b33: Expected O, but got Unknown
		//IL_0b2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b38: Expected O, but got Unknown
		//IL_0b59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b63: Expected O, but got Unknown
		//IL_0b5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b68: Expected O, but got Unknown
		//IL_0b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b93: Expected O, but got Unknown
		//IL_0b8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b98: Expected O, but got Unknown
		//IL_0bb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc3: Expected O, but got Unknown
		//IL_0bbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc8: Expected O, but got Unknown
		//IL_0be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf3: Expected O, but got Unknown
		//IL_0bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf8: Expected O, but got Unknown
		//IL_0c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c23: Expected O, but got Unknown
		//IL_0c1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c28: Expected O, but got Unknown
		//IL_0c49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c53: Expected O, but got Unknown
		//IL_0c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c58: Expected O, but got Unknown
		//IL_0c79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c83: Expected O, but got Unknown
		//IL_0c7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c88: Expected O, but got Unknown
		//IL_0ca9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb3: Expected O, but got Unknown
		//IL_0cae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb8: Expected O, but got Unknown
		//IL_0cd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce3: Expected O, but got Unknown
		//IL_0cde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce8: Expected O, but got Unknown
		//IL_0d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d13: Expected O, but got Unknown
		//IL_0d0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d18: Expected O, but got Unknown
		try
		{
			steamAppModel = new SteamAppModel();
		}
		catch
		{
		}
		deviceCoordinator = DeviceCoordinator.GetInstance();
		monitorCtrlUnit = MonitorCtrlUnit.GetInstance();
		monitorCtrlUnit.OnAIMenuApplyDone += MonitorCtrlUnit_OnAIMenuApplyDone;
		monitorCtrlUnit.OnAIMenuSending += MonitorCtrlUnit_OnAIMenuSending;
		monitorCtrlUnit.OnCheckAIMenuStatus += MonitorCtrlUnit_OnCheckAIMenuStatus;
		monitorCtrlUnit.OnSetLongCMD += MonitorCtrlUnit_OnSetLongCMD;
		osdCoordinator = OSDCoordinator.GetInstance();
		pageUnit = PageUnit.GetInstance();
		profileEditor = ProfileEditor.GetInstance();
		pConvert = ProfileConverter.GetInstance();
		grayOutItemConverter = CheckGrayOutConverter.GetInstance();
		convertFactory = ConvertFactory.GetInstance();
		convertFactory.Init((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel());
		StartThread();
		namedPipe = NamedPipeClient.GetInstance();
		namedPipe.OnReceiveMessage += NamedPipe_OnReceiveMessage;
		CurProfile = pageUnit.GetProfileInfo(PageFactory.ModeType.User, "InitProfile");
		ResetScreenAssistancePos();
		SyncFreeSyncStatus(CurProfile);
	}

	private void MonitorCtrlUnit_OnSetLongCMD(byte[] buff, byte[] Getbuff, byte[] Behbuff, int HDRStatus)
	{
		if (this.OnSetLongCMD != null)
		{
			this.OnSetLongCMD();
		}
	}

	private void MonitorCtrlUnit_OnCheckAIMenuStatus(List<BaseCmd> cmds, string detectedApp)
	{
		CMDs cmds2 = null;
		new CMDs().SetCMDs(cmds);
		foreach (AIMenuAppInfo p in localProfileList)
		{
			Console.WriteLine("+++++++++++11");
			if (p.Path.ToLowerInvariant().Equals(detectedApp.ToLowerInvariant()))
			{
				SyncFreeSyncStatus(p.Profile);
				cmds2 = GetProfileCMDs(p.Profile, cmds);
				break;
			}
			if (steamAppModel == null)
			{
				continue;
			}
			Console.WriteLine("+++++++++++12");
			if (steamAppModel.LinkApps == null)
			{
				continue;
			}
			Console.WriteLine("+++++++++++13");
			AppInfo appInfo = steamAppModel.LinkApps.Find((AppInfo s) => s.SteamUrl.ToLowerInvariant().Equals(p.URL.ToLowerInvariant()));
			if (appInfo != null)
			{
				Console.WriteLine("+++++++++++14");
				if (appInfo.Executables != null && appInfo.Executables.Find((string s) => s.ToLowerInvariant().Equals(detectedApp.ToLowerInvariant())) != null)
				{
					Console.WriteLine("+++++++++++15");
					cmds2 = GetProfileCMDs(p.Profile, cmds);
					break;
				}
			}
		}
		Console.WriteLine("+++++++++++3");
		if (monitorCtrlUnit.ApplyAIMenuProfile(cmds2))
		{
			monitorCtrlUnit.SetCurrentProfileName(detectedApp);
			if (this.OnAppDetected != null)
			{
				this.OnAppDetected(null, null);
			}
			if (detectedApp.Equals(appName))
			{
				appName = string.Empty;
			}
			isDetected = false;
		}
		else if (!monitorCtrlUnit.GetCurrenAIProfileName().Equals(detectedApp))
		{
			monitorCtrlUnit.SetCurrentProfileName("WaitSending");
			isDetected = true;
		}
		Console.WriteLine("+++++++++++4");
	}

	private void SteamAppModel_OnNotifyAppInfoState(AppInfo appInfo, AppInfo.AppState appState)
	{
	}

	private void MonitorCtrlUnit_OnAIMenuSending(object sender, EventArgs e)
	{
		Console.WriteLine("Profile Sending:");
		if (this.OnAppDetected != null)
		{
			this.OnAppDetected(null, null);
		}
	}

	private void MonitorCtrlUnit_OnAIMenuApplyDone(object sender, EventArgs e)
	{
		Console.WriteLine("Apply Done:" + appName);
		if (this.OnMenuProfileApplyDone != null)
		{
			this.OnMenuProfileApplyDone(null, null);
		}
	}

	private void NamedPipe_OnReceiveMessage(object sender, EventArgs e)
	{
		try
		{
			string text = (string)sender;
			Console.WriteLine("Detected:" + text);
			OnDetected(text);
		}
		catch (Exception)
		{
		}
	}

	public void SendStatusMessageToClient(Unit.RemoteStatus status, Package.ConnectType connectType, CommandType commandType, string commandValue)
	{
		monitorCtrlUnit.ChangeRemoteCheckStatus(status);
		monitorCtrlUnit.SendMessageToClient(connectType, commandType, commandValue);
	}

	private void applyProfile(string detectedApp)
	{
		CMDs cMDs = new CMDs();
		bool flag = false;
		if (monitorCtrlUnit.GetCurrenAIProfileName().Equals(detectedApp))
		{
			appName = string.Empty;
			isDetected = false;
			return;
		}
		if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel()))
		{
			ProfileInfo profileInfo = null;
			foreach (AIMenuAppInfo p in localProfileList)
			{
				Console.WriteLine("+++++++++++11");
				if (p.Path.ToLowerInvariant().Equals(detectedApp.ToLowerInvariant()))
				{
					profileInfo = p.Profile;
					flag = true;
					break;
				}
				if (steamAppModel == null)
				{
					continue;
				}
				Console.WriteLine("+++++++++++12");
				if (steamAppModel.LinkApps == null)
				{
					continue;
				}
				Console.WriteLine("+++++++++++13");
				AppInfo appInfo = steamAppModel.LinkApps.Find((AppInfo s) => s.SteamUrl.ToLowerInvariant().Equals(p.URL.ToLowerInvariant()));
				if (appInfo != null)
				{
					Console.WriteLine("+++++++++++14");
					if (appInfo.Executables != null && appInfo.Executables.Find((string s) => s.ToLowerInvariant().Equals(detectedApp.ToLowerInvariant())) != null)
					{
						Console.WriteLine("+++++++++++15");
						profileInfo = p.Profile;
						flag = true;
						break;
					}
				}
			}
			Console.WriteLine("+++++++++++2");
			if (flag)
			{
				SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerProfileChanged, CommandType.None, "");
				AIMenu_LongCommand(profileInfo);
				SetProfile(profileInfo);
				SetControlType();
				monitorCtrlUnit.SetCurrentProfileName(detectedApp);
				if (this.OnAppDetected != null)
				{
					this.OnAppDetected(null, null);
				}
				if (detectedApp.Equals(appName))
				{
					appName = string.Empty;
				}
				isDetected = false;
			}
			else
			{
				appName = string.Empty;
				isDetected = false;
			}
			return;
		}
		Console.WriteLine("+++++++++++1");
		foreach (AIMenuAppInfo p2 in localProfileList)
		{
			Console.WriteLine("+++++++++++11");
			if (p2.Path.ToLowerInvariant().Equals(detectedApp.ToLowerInvariant()))
			{
				SyncFreeSyncStatus(p2.Profile);
				cMDs.SetCMDs(p2.Profile.GetAIMenuStatus(GetCurentModel(), GetUARTVersion()));
				flag = true;
				break;
			}
			if (steamAppModel == null)
			{
				continue;
			}
			Console.WriteLine("+++++++++++12");
			if (steamAppModel.LinkApps == null)
			{
				continue;
			}
			Console.WriteLine("+++++++++++13");
			AppInfo appInfo2 = steamAppModel.LinkApps.Find((AppInfo s) => s.SteamUrl.ToLowerInvariant().Equals(p2.URL.ToLowerInvariant()));
			if (appInfo2 != null)
			{
				Console.WriteLine("+++++++++++14");
				if (appInfo2.Executables != null && appInfo2.Executables.Find((string s) => s.ToLowerInvariant().Equals(detectedApp.ToLowerInvariant())) != null)
				{
					Console.WriteLine("+++++++++++15");
					cMDs.SetCMDs(p2.Profile.GetAIMenuStatus(GetCurentModel(), GetUARTVersion()));
					flag = true;
					break;
				}
			}
		}
		Console.WriteLine("+++++++++++2");
		if (flag)
		{
			SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerProfileChanged, CommandType.None, "");
			monitorCtrlUnit.CheckAIMenuProfile(cMDs, detectedApp);
		}
		else
		{
			appName = string.Empty;
			isDetected = false;
		}
	}

	private void StartThread()
	{
		IsTrdRunning = true;
		if (detectAppThread == null)
		{
			resetEvent = new AutoResetEvent(initialState: false);
			detectAppThread = new Thread(Run);
			detectAppThread.IsBackground = true;
			detectAppThread.Start();
		}
	}

	private void CloseThread()
	{
		IsTrdRunning = false;
		if (detectAppThread == null || !detectAppThread.IsAlive)
		{
			return;
		}
		try
		{
			detectAppThread.Abort();
		}
		catch
		{
		}
		finally
		{
			detectAppThread = null;
		}
	}

	private void OnDetected(string name)
	{
		lock (AILockobj)
		{
			try
			{
				appName = name;
				isDetected = true;
				resetEvent.Set();
			}
			catch (ObjectDisposedException)
			{
			}
			catch (Exception)
			{
			}
		}
	}

	public void Run()
	{
		while (IsTrdRunning)
		{
			if (string.IsNullOrEmpty(appName))
			{
				Console.WriteLine("NoDetect");
				resetEvent.WaitOne();
				continue;
			}
			Console.WriteLine("Detect wait sending");
			Thread.Sleep(1000);
			try
			{
				string detectedApp = appName;
				applyProfile(detectedApp);
			}
			catch (Exception ex)
			{
				Console.WriteLine("AI Menu apply fail:" + ex.Message);
			}
		}
	}

	public void ProfileChange(bool isChange)
	{
		IsProfileValueChange = isChange;
	}

	public void ProfileChange(CommandType type, int value)
	{
		if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel()))
		{
			AIMenuAppInfo aIMenuAppInfo = localProfileList.Find((AIMenuAppInfo p) => p.Path.Equals(CurProfile.FileName));
			if (aIMenuAppInfo != null)
			{
				BaseCmd baseCmd = Converter.GetLongCMDList(aIMenuAppInfo.Profile).Find((BaseCmd c) => c.CmdType == type);
				if (baseCmd != null && baseCmd.CmdValue != value)
				{
					IsProfileValueChange = true;
				}
			}
			return;
		}
		AIMenuAppInfo aIMenuAppInfo2 = localProfileList.Find((AIMenuAppInfo p) => p.Path.Equals(CurProfile.FileName));
		if (aIMenuAppInfo2 != null)
		{
			BaseCmd baseCmd2 = aIMenuAppInfo2.Profile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()).Find((BaseCmd c) => c.CmdType == type);
			if (baseCmd2 != null && baseCmd2.CmdValue != value)
			{
				IsProfileValueChange = true;
			}
		}
	}

	public void CheckGameTimerEnabledChange()
	{
		AIMenuAppInfo aIMenuAppInfo = localProfileList.Find((AIMenuAppInfo p) => p.Path.Equals(CurProfile.FileName));
		if (aIMenuAppInfo != null && aIMenuAppInfo.Profile.Gaming.GameTimerEnabled != CurProfile.Gaming.GameTimerEnabled)
		{
			IsProfileValueChange = true;
		}
	}

	public void CheckGameTimerSelectedChange()
	{
		AIMenuAppInfo aIMenuAppInfo = localProfileList.Find((AIMenuAppInfo p) => p.Path.Equals(CurProfile.FileName));
		if (aIMenuAppInfo != null && aIMenuAppInfo.Profile.Gaming.GameTimerSelectedIndex != CurProfile.Gaming.GameTimerSelectedIndex)
		{
			IsProfileValueChange = true;
		}
	}

	public void CheckGameTimeChange(int type)
	{
		AIMenuAppInfo aIMenuAppInfo = localProfileList.Find((AIMenuAppInfo p) => p.Path.Equals(CurProfile.FileName));
		if (aIMenuAppInfo == null)
		{
			return;
		}
		switch (type)
		{
		case 11:
			if (aIMenuAppInfo.Profile.Gaming.GameMinTime1 != CurProfile.Gaming.GameMinTime1)
			{
				IsProfileValueChange = true;
			}
			break;
		case 12:
			if (aIMenuAppInfo.Profile.Gaming.GameSecTime1 != CurProfile.Gaming.GameSecTime1)
			{
				IsProfileValueChange = true;
			}
			break;
		case 21:
			if (aIMenuAppInfo.Profile.Gaming.GameMinTime2 != CurProfile.Gaming.GameMinTime2)
			{
				IsProfileValueChange = true;
			}
			break;
		case 22:
			if (aIMenuAppInfo.Profile.Gaming.GameSecTime2 != CurProfile.Gaming.GameSecTime2)
			{
				IsProfileValueChange = true;
			}
			break;
		case 31:
			if (aIMenuAppInfo.Profile.Gaming.GameMinTime3 != CurProfile.Gaming.GameMinTime3)
			{
				IsProfileValueChange = true;
			}
			break;
		case 32:
			if (aIMenuAppInfo.Profile.Gaming.GameSecTime3 != CurProfile.Gaming.GameSecTime3)
			{
				IsProfileValueChange = true;
			}
			break;
		case 41:
			if (aIMenuAppInfo.Profile.Gaming.GameMinTime4 != CurProfile.Gaming.GameMinTime4)
			{
				IsProfileValueChange = true;
			}
			break;
		case 42:
			if (aIMenuAppInfo.Profile.Gaming.GameSecTime4 != CurProfile.Gaming.GameSecTime4)
			{
				IsProfileValueChange = true;
			}
			break;
		}
		if (aIMenuAppInfo.Profile.Gaming.GameTimerSelectedIndex != CurProfile.Gaming.GameTimerSelectedIndex)
		{
			IsProfileValueChange = true;
		}
	}

	public void SavePositionX(int value, CommandType type)
	{
		switch (type)
		{
		case CommandType.ScreenAssistancePosition:
			CurProfile.Gaming.ScreenAssistancePX = value;
			break;
		case CommandType.AlarmClockCustomPosition:
			CurProfile.Gaming.AlarmClockPX = value;
			break;
		case CommandType.RefreshRateCustomPosition:
			CurProfile.Gaming.RefreshRatePX = value;
			break;
		case CommandType.PIPCustomPosition:
			CurProfile.PIPPBP.PIPPX = value;
			break;
		}
	}

	public void SavePositionY(int value, CommandType type)
	{
		switch (type)
		{
		case CommandType.ScreenAssistancePosition:
			CurProfile.Gaming.ScreenAssistancePY = value;
			break;
		case CommandType.AlarmClockCustomPosition:
			CurProfile.Gaming.AlarmClockPY = value;
			break;
		case CommandType.RefreshRateCustomPosition:
			CurProfile.Gaming.RefreshRatePY = value;
			break;
		case CommandType.PIPCustomPosition:
			CurProfile.PIPPBP.PIPPY = value;
			break;
		}
	}

	public void CheckCustomPositionXChange(CommandType type)
	{
		AIMenuAppInfo aIMenuAppInfo = localProfileList.Find((AIMenuAppInfo p) => p.Path.Equals(CurProfile.FileName));
		if (aIMenuAppInfo == null)
		{
			return;
		}
		switch (type)
		{
		case CommandType.OSDPosition:
			if (aIMenuAppInfo.Profile.Global.OSDPositionX != CurProfile.Global.OSDPositionX)
			{
				IsProfileValueChange = true;
			}
			break;
		case CommandType.ScreenAssistancePosition:
			if (aIMenuAppInfo.Profile.Gaming.ScreenAssistancePX != CurProfile.Gaming.ScreenAssistancePX)
			{
				IsProfileValueChange = true;
			}
			break;
		case CommandType.AlarmClockCustomPosition:
			if (aIMenuAppInfo.Profile.Gaming.AlarmClockPX != CurProfile.Gaming.AlarmClockPX)
			{
				IsProfileValueChange = true;
			}
			break;
		case CommandType.RefreshRateCustomPosition:
			if (aIMenuAppInfo.Profile.Gaming.RefreshRatePX != CurProfile.Gaming.RefreshRatePX)
			{
				IsProfileValueChange = true;
			}
			break;
		case CommandType.PIPCustomPosition:
			if (aIMenuAppInfo.Profile.PIPPBP.PIPPX != CurProfile.PIPPBP.PIPPX)
			{
				IsProfileValueChange = true;
			}
			break;
		}
	}

	public void CheckCustomPositionYChange(CommandType type)
	{
		AIMenuAppInfo aIMenuAppInfo = localProfileList.Find((AIMenuAppInfo p) => p.Path.Equals(CurProfile.FileName));
		if (aIMenuAppInfo == null)
		{
			return;
		}
		switch (type)
		{
		case CommandType.OSDPosition:
			if (aIMenuAppInfo.Profile.Global.OSDPositionY != CurProfile.Global.OSDPositionY)
			{
				IsProfileValueChange = true;
			}
			break;
		case CommandType.ScreenAssistancePosition:
			if (aIMenuAppInfo.Profile.Gaming.ScreenAssistancePY != CurProfile.Gaming.ScreenAssistancePY)
			{
				IsProfileValueChange = true;
			}
			break;
		case CommandType.AlarmClockCustomPosition:
			if (aIMenuAppInfo.Profile.Gaming.AlarmClockPY != CurProfile.Gaming.AlarmClockPY)
			{
				IsProfileValueChange = true;
			}
			break;
		case CommandType.RefreshRateCustomPosition:
			if (aIMenuAppInfo.Profile.Gaming.RefreshRatePY != CurProfile.Gaming.RefreshRatePY)
			{
				IsProfileValueChange = true;
			}
			break;
		case CommandType.PIPCustomPosition:
			if (aIMenuAppInfo.Profile.PIPPBP.PIPPY != CurProfile.PIPPBP.PIPPY)
			{
				IsProfileValueChange = true;
			}
			break;
		}
	}

	public bool GetProfileStatus()
	{
		if (SavedProfileList.Count > 0)
		{
			return IsProfileValueChange;
		}
		return false;
	}

	public void Dispose()
	{
		try
		{
			IsTrdRunning = false;
			if (resetEvent != null)
			{
				resetEvent.Dispose();
			}
			CloseThread();
		}
		catch
		{
		}
	}

	private CMDs GetProfileCMDs(ProfileInfo profile, List<BaseCmd> cmds)
	{
		Console.WriteLine("ChangeMode");
		monitorCtrlUnit.SetProfileApplying(applying: true);
		List<BaseCmd> list = new List<BaseCmd>();
		monitorCtrlUnit.ResetProfileModeIndex(profile.Type, profile);
		list = profile.BuildAIMenuCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion(), monitorCtrlUnit.ConvertModeTypeToModeIndex(profile.Type), monitorCtrlUnit.ConvertModeTypeToCmd(profile.Type), grayOutItemConverter, cmds);
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(list);
		monitorCtrlUnit.StopShowRefreshRate();
		return cMDs;
	}

	public void Init()
	{
		LoadProfileList();
		UpdateUI();
		SyncFreeSyncStatus(CurProfile);
		grayOutItemConverter.Init(GetCurentModel());
	}

	public void CheckProfileData()
	{
		foreach (BaseCmd item in CurProfile.BuildGetCommand((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
		{
			if (item.CmdValue < 0)
			{
				item.CmdValue = 0;
			}
		}
		if (GetCurentModel() == MonitorFactory.ModelType.MAG321CURV)
		{
			CurProfile.Gaming.ResponseTime.Enabled = true;
		}
	}

	public ProfileInfo CreateProfile(PageFactory.ModeType mode, string name)
	{
		return pageUnit.GetProfileInfo(mode, name);
	}

	public void LoadModeTemplate(PageFactory.ModeType mode)
	{
		ProfileInfo profileInfo = profileEditor.GetStandardProfiles().Find((ProfileInfo p) => p.Type == mode);
		if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel()))
		{
			List<BaseCmd> longCMDList = Converter.GetLongCMDList(profileInfo);
			List<BaseCmd> longCMDList2 = Converter.GetLongCMDList(CurProfile);
			CurProfile.Type = mode;
			{
				foreach (BaseCmd data in longCMDList)
				{
					BaseCmd baseCmd = longCMDList2.Find((BaseCmd c) => c.CmdType == data.CmdType);
					if (baseCmd != null)
					{
						baseCmd.CmdValue = data.CmdValue;
						baseCmd.DelayTime = data.DelayTime;
						baseCmd.Enabled = data.Enabled;
					}
				}
				return;
			}
		}
		foreach (BaseCmd cmd in profileInfo.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
		{
			IEnumerable<BaseCmd> enumerable = from c in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion())
				where c.CmdType == cmd.CmdType
				select c;
			try
			{
				BaseCmd baseCmd2 = pConvert.GetSourceProfile().GetGlobalSyncItem((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel()).Find((BaseCmd _c) => _c.CmdType == cmd.CmdType);
				if (baseCmd2 != null)
				{
					enumerable.First().CmdValue = baseCmd2.CmdValue;
					enumerable.First().Enabled = baseCmd2.Enabled;
					enumerable.First().DelayTime = baseCmd2.DelayTime;
					continue;
				}
			}
			catch
			{
			}
			if (enumerable != null && enumerable.Count() != 0)
			{
				enumerable.First().CmdValue = cmd.CmdValue;
				enumerable.First().Enabled = cmd.Enabled;
				enumerable.First().DelayTime = cmd.DelayTime;
			}
		}
		convertFactory.ResetProfileModeIndex(mode, CurProfile, deviceCoordinator.GetUARTVersion());
	}

	public void LoadModeDefaultTemplate(PageFactory.ModeType mode)
	{
		if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel()))
		{
			List<BaseCmd> longCMDList = Converter.GetLongCMDList(CreateProfile(mode, CurProfile.FileName));
			List<BaseCmd> longCMDList2 = Converter.GetLongCMDList(CurProfile);
			{
				foreach (BaseCmd data in longCMDList)
				{
					BaseCmd baseCmd = longCMDList2.Find((BaseCmd baseCmd3) => baseCmd3.CmdType == data.CmdType);
					if (baseCmd != null)
					{
						baseCmd.CmdValue = data.CmdValue;
						baseCmd.DelayTime = data.DelayTime;
						baseCmd.Enabled = data.Enabled;
					}
				}
				return;
			}
		}
		List<BaseCmd> list = CreateProfile(mode, CurProfile.FileName).BuildAllCMD(GetCurentModel(), GetUARTVersion());
		foreach (BaseCmd c in CurProfile.BuildAllCMD(GetCurentModel(), GetUARTVersion()))
		{
			BaseCmd baseCmd2 = list.Find((BaseCmd _c) => _c.CmdType == c.CmdType);
			try
			{
				if (pConvert.GetSourceProfile().GetGlobalSyncItem((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel()).Find((BaseCmd _c) => _c.CmdType == c.CmdType) != null)
				{
					continue;
				}
			}
			catch
			{
			}
			if (baseCmd2 != null)
			{
				c.CmdValue = baseCmd2.CmdValue;
				c.Enabled = baseCmd2.Enabled;
				c.DelayTime = baseCmd2.DelayTime;
			}
		}
	}

	public void AddNewProfile(ProfileInfo _profile)
	{
		foreach (BaseCmd cmd in profileEditor.GetStandardProfiles().Find((ProfileInfo p) => p.Type == PageFactory.ModeType.User).BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
		{
			IEnumerable<BaseCmd> enumerable = from c in _profile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion())
				where c.CmdType == cmd.CmdType
				select c;
			if (enumerable != null && enumerable.Count() != 0)
			{
				enumerable.First().CmdValue = cmd.CmdValue;
				enumerable.First().Enabled = cmd.Enabled;
				enumerable.First().DelayTime = cmd.DelayTime;
			}
		}
		convertFactory.ResetProfileModeIndex(PageFactory.ModeType.User, _profile, deviceCoordinator.GetUARTVersion());
	}

	public void InitNonAppProfile()
	{
		if (ProfileList.Count == 0)
		{
			CurProfile = pageUnit.GetProfileInfo(PageFactory.ModeType.User, "InitProfile");
		}
	}

	public void SyncLocalProfile()
	{
		foreach (AIMenuAppInfo p in localProfileList)
		{
			try
			{
				AIMenuAppInfo aIMenuAppInfo = savedProfileList.First((AIMenuAppInfo sp) => sp.Path.Equals(p.Path));
				if (aIMenuAppInfo == null)
				{
					continue;
				}
				aIMenuAppInfo.Profile.Type = p.Profile.Type;
				aIMenuAppInfo.Profile.Gaming.GameTimerEnabled = p.Profile.Gaming.GameTimerEnabled;
				aIMenuAppInfo.Profile.Gaming.GameTimerSelectedIndex = p.Profile.Gaming.GameTimerSelectedIndex;
				aIMenuAppInfo.Profile.Gaming.GameMinTime1 = p.Profile.Gaming.GameMinTime1;
				aIMenuAppInfo.Profile.Gaming.GameMinTime2 = p.Profile.Gaming.GameMinTime2;
				aIMenuAppInfo.Profile.Gaming.GameMinTime3 = p.Profile.Gaming.GameMinTime3;
				aIMenuAppInfo.Profile.Gaming.GameMinTime4 = p.Profile.Gaming.GameMinTime4;
				aIMenuAppInfo.Profile.Gaming.GameSecTime1 = p.Profile.Gaming.GameSecTime1;
				aIMenuAppInfo.Profile.Gaming.GameSecTime2 = p.Profile.Gaming.GameSecTime2;
				aIMenuAppInfo.Profile.Gaming.GameSecTime3 = p.Profile.Gaming.GameSecTime3;
				aIMenuAppInfo.Profile.Gaming.GameSecTime4 = p.Profile.Gaming.GameSecTime4;
				aIMenuAppInfo.Profile.Image.ColorR.CmdValue = p.Profile.Image.ColorR.CmdValue;
				aIMenuAppInfo.Profile.Image.ColorG.CmdValue = p.Profile.Image.ColorG.CmdValue;
				aIMenuAppInfo.Profile.Image.ColorB.CmdValue = p.Profile.Image.ColorB.CmdValue;
				aIMenuAppInfo.Profile.Gaming.ScreenAssistancePX = p.Profile.Gaming.ScreenAssistancePX;
				aIMenuAppInfo.Profile.Gaming.ScreenAssistancePY = p.Profile.Gaming.ScreenAssistancePY;
				aIMenuAppInfo.Profile.Gaming.AlarmClockPX = p.Profile.Gaming.AlarmClockPX;
				aIMenuAppInfo.Profile.Gaming.AlarmClockPY = p.Profile.Gaming.AlarmClockPY;
				aIMenuAppInfo.Profile.Gaming.RefreshRatePX = p.Profile.Gaming.RefreshRatePX;
				aIMenuAppInfo.Profile.Gaming.RefreshRatePY = p.Profile.Gaming.RefreshRatePY;
				aIMenuAppInfo.Profile.PIPPBP.PIPPX = p.Profile.PIPPBP.PIPPX;
				aIMenuAppInfo.Profile.PIPPBP.PIPPY = p.Profile.PIPPBP.PIPPY;
				if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel()))
				{
					aIMenuAppInfo.Profile.Global.OSDPositionX = p.Profile.Global.OSDPositionX;
					aIMenuAppInfo.Profile.Global.OSDPositionY = p.Profile.Global.OSDPositionY;
					List<BaseCmd> longCMDList = Converter.GetLongCMDList(p.Profile);
					List<BaseCmd> longCMDList2 = Converter.GetLongCMDList(aIMenuAppInfo.Profile);
					foreach (BaseCmd data in longCMDList)
					{
						BaseCmd baseCmd = longCMDList2.Find((BaseCmd c) => c.CmdType == data.CmdType);
						if (baseCmd != null)
						{
							baseCmd.CmdValue = data.CmdValue;
							baseCmd.DelayTime = data.DelayTime;
							baseCmd.Enabled = data.Enabled;
						}
					}
					continue;
				}
				foreach (BaseCmd cmd in p.Profile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
				{
					IEnumerable<BaseCmd> enumerable = from c in aIMenuAppInfo.Profile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion())
						where c.CmdType == cmd.CmdType
						select c;
					if (enumerable != null && enumerable.Count() != 0)
					{
						enumerable.First().CmdValue = cmd.CmdValue;
						enumerable.First().Enabled = cmd.Enabled;
						enumerable.First().DelayTime = cmd.DelayTime;
					}
				}
			}
			catch
			{
			}
		}
	}

	public void SaveProfileList()
	{
		localProfileList.Clear();
		List<ProfileInfo> list = new List<ProfileInfo>();
		if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel()))
		{
			foreach (AIMenuAppInfo savedProfile in SavedProfileList)
			{
				ProfileInfo profileInfo = new ProfileInfo(savedProfile.Profile.Type);
				profileInfo.FileName = savedProfile.Path;
				profileInfo.Version = savedProfile.Profile.Version;
				profileInfo.ModelIndex = savedProfile.Profile.ModelIndex;
				profileInfo.ModeVersion = savedProfile.Profile.ModeVersion;
				profileInfo.Gaming.GameTimerEnabled = savedProfile.Profile.Gaming.GameTimerEnabled;
				profileInfo.Gaming.GameTimerSelectedIndex = savedProfile.Profile.Gaming.GameTimerSelectedIndex;
				profileInfo.Gaming.GameMinTime1 = savedProfile.Profile.Gaming.GameMinTime1;
				profileInfo.Gaming.GameMinTime2 = savedProfile.Profile.Gaming.GameMinTime2;
				profileInfo.Gaming.GameMinTime3 = savedProfile.Profile.Gaming.GameMinTime3;
				profileInfo.Gaming.GameMinTime4 = savedProfile.Profile.Gaming.GameMinTime4;
				profileInfo.Gaming.GameSecTime1 = savedProfile.Profile.Gaming.GameSecTime1;
				profileInfo.Gaming.GameSecTime2 = savedProfile.Profile.Gaming.GameSecTime2;
				profileInfo.Gaming.GameSecTime3 = savedProfile.Profile.Gaming.GameSecTime3;
				profileInfo.Gaming.GameSecTime4 = savedProfile.Profile.Gaming.GameSecTime4;
				profileInfo.Image.ColorR.CmdValue = savedProfile.Profile.Image.ColorR.CmdValue;
				profileInfo.Image.ColorG.CmdValue = savedProfile.Profile.Image.ColorG.CmdValue;
				profileInfo.Image.ColorB.CmdValue = savedProfile.Profile.Image.ColorB.CmdValue;
				profileInfo.Gaming.ScreenAssistancePX = savedProfile.Profile.Gaming.ScreenAssistancePX;
				profileInfo.Gaming.ScreenAssistancePY = savedProfile.Profile.Gaming.ScreenAssistancePY;
				profileInfo.Gaming.AlarmClockPX = savedProfile.Profile.Gaming.AlarmClockPX;
				profileInfo.Gaming.AlarmClockPY = savedProfile.Profile.Gaming.AlarmClockPY;
				profileInfo.Gaming.RefreshRatePX = savedProfile.Profile.Gaming.RefreshRatePX;
				profileInfo.Gaming.RefreshRatePY = savedProfile.Profile.Gaming.RefreshRatePY;
				profileInfo.PIPPBP.PIPPX = savedProfile.Profile.PIPPBP.PIPPX;
				profileInfo.PIPPBP.PIPPY = savedProfile.Profile.PIPPBP.PIPPY;
				profileInfo.Global.OSDPositionX = savedProfile.Profile.Global.OSDPositionX;
				profileInfo.Global.OSDPositionY = savedProfile.Profile.Global.OSDPositionY;
				List<BaseCmd> longCMDList = Converter.GetLongCMDList(savedProfile.Profile);
				List<BaseCmd> longCMDList2 = Converter.GetLongCMDList(profileInfo);
				foreach (BaseCmd data in longCMDList)
				{
					BaseCmd baseCmd = longCMDList2.Find((BaseCmd c) => c.CmdType == data.CmdType);
					if (baseCmd != null)
					{
						baseCmd.CmdValue = data.CmdValue;
						baseCmd.DelayTime = data.DelayTime;
						baseCmd.Enabled = data.Enabled;
					}
				}
				list.Add(profileInfo);
				localProfileList.Add(new AIMenuAppInfo
				{
					FileName = savedProfile.FileName,
					Path = savedProfile.Path,
					Icon = savedProfile.Icon,
					Type = savedProfile.Type,
					Profile = profileInfo,
					URL = savedProfile.URL
				});
			}
		}
		else
		{
			foreach (AIMenuAppInfo savedProfile2 in SavedProfileList)
			{
				ProfileInfo profileInfo2 = new ProfileInfo(savedProfile2.Profile.Type);
				profileInfo2.FileName = savedProfile2.Path;
				profileInfo2.Version = savedProfile2.Profile.Version;
				profileInfo2.ModelIndex = savedProfile2.Profile.ModelIndex;
				profileInfo2.ModeVersion = savedProfile2.Profile.ModeVersion;
				profileInfo2.Gaming.GameTimerEnabled = savedProfile2.Profile.Gaming.GameTimerEnabled;
				profileInfo2.Gaming.GameTimerSelectedIndex = savedProfile2.Profile.Gaming.GameTimerSelectedIndex;
				profileInfo2.Gaming.GameMinTime1 = savedProfile2.Profile.Gaming.GameMinTime1;
				profileInfo2.Gaming.GameMinTime2 = savedProfile2.Profile.Gaming.GameMinTime2;
				profileInfo2.Gaming.GameMinTime3 = savedProfile2.Profile.Gaming.GameMinTime3;
				profileInfo2.Gaming.GameMinTime4 = savedProfile2.Profile.Gaming.GameMinTime4;
				profileInfo2.Gaming.GameSecTime1 = savedProfile2.Profile.Gaming.GameSecTime1;
				profileInfo2.Gaming.GameSecTime2 = savedProfile2.Profile.Gaming.GameSecTime2;
				profileInfo2.Gaming.GameSecTime3 = savedProfile2.Profile.Gaming.GameSecTime3;
				profileInfo2.Gaming.GameSecTime4 = savedProfile2.Profile.Gaming.GameSecTime4;
				profileInfo2.Image.ColorR.CmdValue = savedProfile2.Profile.Image.ColorR.CmdValue;
				profileInfo2.Image.ColorG.CmdValue = savedProfile2.Profile.Image.ColorG.CmdValue;
				profileInfo2.Image.ColorB.CmdValue = savedProfile2.Profile.Image.ColorB.CmdValue;
				profileInfo2.Gaming.ScreenAssistancePX = savedProfile2.Profile.Gaming.ScreenAssistancePX;
				profileInfo2.Gaming.ScreenAssistancePY = savedProfile2.Profile.Gaming.ScreenAssistancePY;
				profileInfo2.Gaming.AlarmClockPX = savedProfile2.Profile.Gaming.AlarmClockPX;
				profileInfo2.Gaming.AlarmClockPY = savedProfile2.Profile.Gaming.AlarmClockPY;
				profileInfo2.Gaming.RefreshRatePX = savedProfile2.Profile.Gaming.RefreshRatePX;
				profileInfo2.Gaming.RefreshRatePY = savedProfile2.Profile.Gaming.RefreshRatePY;
				profileInfo2.PIPPBP.PIPPX = savedProfile2.Profile.PIPPBP.PIPPX;
				profileInfo2.PIPPBP.PIPPY = savedProfile2.Profile.PIPPBP.PIPPY;
				foreach (BaseCmd cmd in savedProfile2.Profile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
				{
					IEnumerable<BaseCmd> enumerable = from c in profileInfo2.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion())
						where c.CmdType == cmd.CmdType
						select c;
					if (enumerable != null && enumerable.Count() != 0)
					{
						enumerable.First().CmdValue = cmd.CmdValue;
						enumerable.First().Enabled = cmd.Enabled;
						enumerable.First().DelayTime = cmd.DelayTime;
					}
				}
				list.Add(profileInfo2);
				localProfileList.Add(new AIMenuAppInfo
				{
					FileName = savedProfile2.FileName,
					Path = savedProfile2.Path,
					Icon = savedProfile2.Icon,
					Type = savedProfile2.Type,
					Profile = profileInfo2,
					URL = savedProfile2.URL
				});
			}
		}
		profileEditor.SaveAIMenuFile((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion(), list);
		monitorCtrlUnit.SetCurrentProfileName(string.Empty);
	}

	public void LoadProfileList()
	{
		SavedProfileList.Clear();
		ProfileList.Clear();
		foreach (AIMenuAppInfo localProfile in localProfileList)
		{
			if (localProfile.Type == AppType.SteamUrl)
			{
				RemoveSteamApp(localProfile.FileName);
			}
		}
		localProfileList.Clear();
		foreach (ProfileInfo item in profileEditor.LoadAIMenuFile((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
		{
			string text = item.FileName.Split(new char[1] { Path.DirectorySeparatorChar }).Last();
			string oldValue = Path.GetExtension(item.FileName).ToLowerInvariant();
			string fileName = text.Replace(oldValue, string.Empty);
			AppType type = AppType.ExeFile;
			Icon icon = null;
			string uRL = string.Empty;
			if (AddSteamApp(item.FileName))
			{
				AppInfo appInfo = GetSteamLinkApps().Last();
				if (appInfo != null)
				{
					type = AppType.SteamUrl;
					fileName = appInfo.Name;
					icon = appInfo.GameIcon;
					uRL = appInfo.SteamUrl;
				}
			}
			ProfileInfo profile = CreateProfile(item);
			ProfileInfo profile2 = CreateProfile(item);
			ProfileList.Add(new AIMenuAppInfo
			{
				FileName = fileName,
				Path = item.FileName,
				Type = type,
				Icon = icon,
				URL = uRL
			});
			SavedProfileList.Add(new AIMenuAppInfo
			{
				FileName = fileName,
				Path = item.FileName,
				Profile = profile,
				Type = type,
				Icon = icon,
				URL = uRL
			});
			localProfileList.Add(new AIMenuAppInfo
			{
				FileName = fileName,
				Path = item.FileName,
				Profile = profile2,
				Type = type,
				Icon = icon,
				URL = uRL
			});
		}
		if (ProfileList.Count == 0)
		{
			CurProfile = pageUnit.GetProfileInfo(PageFactory.ModeType.User, "InitProfile");
		}
		CheckSaveProfleCount();
	}

	private ProfileInfo CreateProfile(ProfileInfo p)
	{
		ProfileInfo profileInfo = new ProfileInfo(p.Type);
		profileInfo.FileName = p.FileName;
		profileInfo.Version = p.Version;
		profileInfo.ModelIndex = p.ModelIndex;
		profileInfo.ModeVersion = p.ModeVersion;
		profileInfo.Gaming.GameTimerEnabled = p.Gaming.GameTimerEnabled;
		profileInfo.Gaming.GameTimerSelectedIndex = p.Gaming.GameTimerSelectedIndex;
		profileInfo.Gaming.GameMinTime1 = p.Gaming.GameMinTime1;
		profileInfo.Gaming.GameMinTime2 = p.Gaming.GameMinTime2;
		profileInfo.Gaming.GameMinTime3 = p.Gaming.GameMinTime3;
		profileInfo.Gaming.GameMinTime4 = p.Gaming.GameMinTime4;
		profileInfo.Gaming.GameSecTime1 = p.Gaming.GameSecTime1;
		profileInfo.Gaming.GameSecTime2 = p.Gaming.GameSecTime2;
		profileInfo.Gaming.GameSecTime3 = p.Gaming.GameSecTime3;
		profileInfo.Gaming.GameSecTime4 = p.Gaming.GameSecTime4;
		profileInfo.Image.ColorR.CmdValue = p.Image.ColorR.CmdValue;
		profileInfo.Image.ColorG.CmdValue = p.Image.ColorG.CmdValue;
		profileInfo.Image.ColorB.CmdValue = p.Image.ColorB.CmdValue;
		profileInfo.Gaming.ScreenAssistancePX = p.Gaming.ScreenAssistancePX;
		profileInfo.Gaming.ScreenAssistancePY = p.Gaming.ScreenAssistancePY;
		profileInfo.Gaming.AlarmClockPX = p.Gaming.AlarmClockPX;
		profileInfo.Gaming.AlarmClockPY = p.Gaming.AlarmClockPY;
		profileInfo.Gaming.RefreshRatePX = p.Gaming.RefreshRatePX;
		profileInfo.Gaming.RefreshRatePY = p.Gaming.RefreshRatePY;
		profileInfo.PIPPBP.PIPPX = p.PIPPBP.PIPPX;
		profileInfo.PIPPBP.PIPPY = p.PIPPBP.PIPPY;
		if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel()))
		{
			profileInfo.Global.OSDPositionX = p.Global.OSDPositionX;
			profileInfo.Global.OSDPositionY = p.Global.OSDPositionY;
			List<BaseCmd> longCMDList = Converter.GetLongCMDList(p);
			List<BaseCmd> longCMDList2 = Converter.GetLongCMDList(profileInfo);
			foreach (BaseCmd data in longCMDList)
			{
				BaseCmd baseCmd = longCMDList2.Find((BaseCmd c) => c.CmdType == data.CmdType);
				if (baseCmd != null)
				{
					baseCmd.CmdValue = data.CmdValue;
					baseCmd.DelayTime = data.DelayTime;
					baseCmd.Enabled = data.Enabled;
				}
			}
			try
			{
				profileInfo.Global.InputSource.CmdValue = pConvert.GetSourceProfile().Global.InputSource.CmdValue;
				profileInfo.Global.Autoscan.CmdValue = pConvert.GetSourceProfile().Global.Autoscan.CmdValue;
				profileInfo.Gaming.KVM_TypeC.CmdValue = pConvert.GetSourceProfile().Gaming.KVM_TypeC.CmdValue;
				profileInfo.Gaming.KVM_Upstream.CmdValue = pConvert.GetSourceProfile().Gaming.KVM_Upstream.CmdValue;
			}
			catch (Exception ex)
			{
				Console.WriteLine("Init AIMenu Profile" + ex.Message);
			}
		}
		else
		{
			foreach (BaseCmd cmd in p.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
			{
				IEnumerable<BaseCmd> enumerable = from c in profileInfo.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion())
					where c.CmdType == cmd.CmdType
					select c;
				if (enumerable != null && enumerable.Count() != 0)
				{
					enumerable.First().CmdValue = cmd.CmdValue;
					enumerable.First().Enabled = cmd.Enabled;
					enumerable.First().DelayTime = cmd.DelayTime;
				}
			}
		}
		return profileInfo;
	}

	public ImportFileStatus CheckImportFile(string path, out ProfileInfo existProfile)
	{
		ProfileInfo pTemp = profileEditor.ImportProfile(path);
		if (pTemp != null)
		{
			try
			{
				string text = pTemp.FileName.Split(new char[1] { Path.DirectorySeparatorChar }).Last();
				string oldValue = Path.GetExtension(pTemp.FileName).ToLowerInvariant();
				text.Replace(oldValue, string.Empty);
			}
			catch
			{
				existProfile = null;
				return ImportFileStatus.NotProfile;
			}
			existProfile = pTemp;
			IEnumerable<AIMenuAppInfo> enumerable = SavedProfileList.Where((AIMenuAppInfo f) => f.Path.Equals(pTemp.FileName));
			if (enumerable != null && enumerable.Count() != 0)
			{
				return ImportFileStatus.Exist;
			}
			ImportProfile(pTemp);
			return ImportFileStatus.NotExist;
		}
		existProfile = null;
		return ImportFileStatus.NotProfile;
	}

	private void ImportProfile(ProfileInfo pTemp)
	{
		string text = pTemp.FileName.Split(new char[1] { Path.DirectorySeparatorChar }).Last();
		string oldValue = Path.GetExtension(pTemp.FileName).ToLowerInvariant();
		string fileName = text.Replace(oldValue, string.Empty);
		AppType type = AppType.ExeFile;
		Icon icon = null;
		string uRL = string.Empty;
		if (AddSteamApp(pTemp.FileName))
		{
			AppInfo appInfo = GetSteamLinkApps().Last();
			if (appInfo != null)
			{
				type = AppType.SteamUrl;
				fileName = appInfo.Name;
				icon = appInfo.GameIcon;
				uRL = appInfo.SteamUrl;
			}
		}
		ProfileInfo profile = CreateProfile(pTemp);
		ProfileInfo profile2 = CreateProfile(pTemp);
		ProfileList.Add(new AIMenuAppInfo
		{
			FileName = fileName,
			Path = pTemp.FileName,
			Type = type,
			Icon = icon,
			URL = uRL
		});
		SavedProfileList.Add(new AIMenuAppInfo
		{
			FileName = fileName,
			Path = pTemp.FileName,
			Profile = profile,
			Type = type,
			Icon = icon,
			URL = uRL
		});
		localProfileList.Add(new AIMenuAppInfo
		{
			FileName = fileName,
			Path = pTemp.FileName,
			Profile = profile2,
			Type = type,
			Icon = icon,
			URL = uRL
		});
	}

	public void OverrideProfile(ProfileInfo pTemp)
	{
		IEnumerable<AIMenuAppInfo> enumerable = localProfileList.Where((AIMenuAppInfo f) => f.Path.Equals(pTemp.FileName));
		if (enumerable != null && enumerable.Count() > 0)
		{
			RemoveSteamApp(enumerable.First().FileName);
			localProfileList.Remove(enumerable.First());
		}
		IEnumerable<AIMenuAppInfo> enumerable2 = SavedProfileList.Where((AIMenuAppInfo f) => f.Path.Equals(pTemp.FileName));
		if (enumerable2 != null && enumerable2.Count() > 0)
		{
			SavedProfileList.Remove(enumerable2.First());
		}
		IEnumerable<AIMenuAppInfo> enumerable3 = ProfileList.Where((AIMenuAppInfo f) => f.Path.Equals(pTemp.FileName));
		if (enumerable3 != null && enumerable3.Count() > 0)
		{
			ProfileList.Remove(enumerable3.First());
		}
		ImportProfile(pTemp);
	}

	public void ExportProfile(string path)
	{
		profileEditor.ExportProfile(path, CurProfile);
	}

	public void UpdateBehavior(CommandType type, int value)
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel();
		if ((uint)(currentModel - 124) <= 4u && type == CommandType.DSC && CurProfile.PIPPBP.PIPPBPOff.CmdValue != 0)
		{
			value = 0;
		}
		foreach (BaseCmd item in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
		{
			if (item.CmdType != type)
			{
				continue;
			}
			if (type == CommandType.CurMode)
			{
				if (CurProfile.Type == ConvertFactory.GetInstance().ConvertCmdValueToModeType(value, GetUARTVersion()))
				{
					item.CmdValue = value;
				}
			}
			else
			{
				item.CmdValue = value;
			}
			break;
		}
		osdCoordinator.GetDefaultSetting(type, value, CurProfile, (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion());
	}

	public void UpdateBehavior(ProfileInfo profile, CommandType type, int value)
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel();
		if ((uint)(currentModel - 124) <= 4u && type == CommandType.DSC && profile.PIPPBP.PIPPBPOff.CmdValue != 0)
		{
			value = 0;
		}
		foreach (BaseCmd item in profile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
		{
			if (item.CmdType != type)
			{
				continue;
			}
			if (type == CommandType.CurMode)
			{
				if (profile.Type == ConvertFactory.GetInstance().ConvertCmdValueToModeType(value, GetUARTVersion()))
				{
					item.CmdValue = value;
				}
			}
			else
			{
				item.CmdValue = value;
			}
			break;
		}
		osdCoordinator.GetDefaultSetting(type, value, profile, (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion());
	}

	public void SyncFreeSyncStatus(ProfileInfo profile)
	{
		switch (GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			SyncProfileBehavior(profile);
			break;
		case MonitorFactory.ModelType.MPG321QRF_QD:
		{
			UpdateBehavior(profile.HDRStatus.CmdType, 0);
			PageFactory.ModeType type = profile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
				UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
				UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
				UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
				UpdateBehavior(profile, profile.Global.DPOverClocking.CmdType, profile.Global.DPOverClocking.CmdValue);
				break;
			}
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Global.AutoBrightnessControl.CmdType, profile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(profile, profile.Global.AmbientRGBLight.CmdType, profile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(profile, profile.Global.DPOverClocking.CmdType, profile.Global.DPOverClocking.CmdValue);
			if (deviceCoordinator.GetUARTVersion() >= 54)
			{
				UpdateBehavior(profile, profile.Image.LocalDimming.CmdType, profile.Image.LocalDimming.CmdValue);
			}
			break;
		}
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		{
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			PageFactory.ModeType type = profile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
				UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
				UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
				UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
				break;
			}
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Global.AutoBrightnessControl.CmdType, profile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(profile, profile.Global.AmbientRGBLight.CmdType, profile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			if (deviceCoordinator.GetUARTVersion() >= 54)
			{
				UpdateBehavior(profile, profile.Image.LocalDimming.CmdType, profile.Image.LocalDimming.CmdValue);
			}
			break;
		}
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Global.AutoBrightnessControl.CmdType, profile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(profile, profile.Global.AmbientRGBLight.CmdType, profile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(profile, profile.Gaming.AI_Vision.CmdType, profile.Gaming.AI_Vision.CmdValue);
			if (GetUARTVersion() >= 21)
			{
				UpdateBehavior(profile, profile.Gaming.DSC.CmdType, profile.Gaming.DSC.CmdValue);
				UpdateBehavior(profile, profile.Global.HDMI2_1.CmdType, profile.Global.HDMI2_1.CmdValue);
			}
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(profile, profile.Gaming.AI_Vision.CmdType, profile.Gaming.AI_Vision.CmdValue);
			if (GetUARTVersion() >= 21)
			{
				UpdateBehavior(profile, profile.Gaming.DSC.CmdType, profile.Gaming.DSC.CmdValue);
				UpdateBehavior(profile, profile.Global.HDMI2_1.CmdType, profile.Global.HDMI2_1.CmdValue);
			}
			break;
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(profile, profile.Gaming.AI_Vision.CmdType, profile.Gaming.AI_Vision.CmdValue);
			if (GetUARTVersion() >= 21)
			{
				UpdateBehavior(profile, profile.Gaming.DSC.CmdType, profile.Gaming.DSC.CmdValue);
			}
			break;
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(profile, profile.Gaming.AI_Vision.CmdType, profile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(profile, profile.Gaming.DSC.CmdType, profile.Gaming.DSC.CmdValue);
			UpdateBehavior(profile, profile.Global.HDMI2_1.CmdType, profile.Global.HDMI2_1.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(profile, profile.Gaming.AI_Vision.CmdType, profile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(profile, profile.Gaming.DSC.CmdType, profile.Gaming.DSC.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(profile, profile.Gaming.AI_Vision.CmdType, profile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(profile, profile.Gaming.DSC.CmdType, profile.Gaming.DSC.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG401QR:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			if (GetUARTVersion() <= 51)
			{
				UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			}
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Global.DPOverClocking.CmdType, profile.Global.DPOverClocking.CmdValue);
			UpdateBehavior(profile, profile.Gaming.Crosshair.CmdType, profile.Gaming.Crosshair.CmdValue);
			UpdateBehavior(profile, profile.Gaming.GameTimer.CmdType, profile.Gaming.GameTimer.CmdValue);
			UpdateBehavior(profile, profile.Gaming.FPSCounter.CmdType, profile.Gaming.FPSCounter.CmdValue);
			UpdateBehavior(profile, profile.Global.Information.CmdType, profile.Global.Information.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG273CQR:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		{
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			PageFactory.ModeType type = profile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
				UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
				UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
				UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
				break;
			}
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Global.AutoBrightnessControl.CmdType, profile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(profile, profile.Global.AmbientRGBLight.CmdType, profile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			break;
		}
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.Gaming.AdaptiveSync.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG321QR_QD:
		{
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			PageFactory.ModeType type = profile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
				UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
				break;
			}
			UpdateBehavior(profile, profile.Gaming.AdaptiveSync.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			break;
		}
		case MonitorFactory.ModelType.MPG273CQR_QD:
		{
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			PageFactory.ModeType type = profile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
				break;
			}
			UpdateBehavior(profile, profile.Gaming.AdaptiveSync.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Global.AutoBrightnessControl.CmdType, profile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(profile, profile.Global.AmbientRGBLight.CmdType, profile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			break;
		}
		case MonitorFactory.ModelType.MPG341QR:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Global.AutoBrightnessControl.CmdType, profile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(profile, profile.Global.AmbientRGBLight.CmdType, profile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG242RX60N:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, 200);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Gaming.AI_Vision.CmdType, profile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(profile, profile.Gaming.DSC.CmdType, profile.Gaming.DSC.CmdValue);
			UpdateBehavior(profile, profile.Global.ECOFriendly.CmdType, profile.Global.ECOFriendly.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG346CQRFX24:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, 200);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Gaming.AI_Vision.CmdType, profile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(profile, profile.Gaming.DSC.CmdType, profile.Gaming.DSC.CmdValue);
			UpdateBehavior(profile, profile.Global.HDMI2_1.CmdType, profile.Global.HDMI2_1.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, 200);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Gaming.AI_Vision.CmdType, profile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(profile, profile.Gaming.DSC.CmdType, profile.Gaming.DSC.CmdValue);
			UpdateBehavior(profile, profile.Global.AI_DualMode.CmdType, profile.Global.AI_DualMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, 200);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Gaming.AI_Vision.CmdType, profile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(profile, profile.Gaming.DSC.CmdType, profile.Gaming.DSC.CmdValue);
			UpdateBehavior(profile, profile.Global.AI_DualMode.CmdType, profile.Global.AI_DualMode.CmdValue);
			UpdateBehavior(profile, profile.Image.LocalDimming.CmdType, profile.Image.LocalDimming.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Gaming.AI_Vision.CmdType, profile.Gaming.AI_Vision.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Gaming.AI_Vision.CmdType, profile.Gaming.AI_Vision.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG343CQR:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.FreeSyncStatus.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Gaming.LatencyFree.CmdType, profile.Gaming.LatencyFree.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Gaming.OptixScope.CmdType, profile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.PAG304CR2:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.FreeSyncStatus.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Gaming.LatencyFree.CmdType, profile.Gaming.LatencyFree.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.AG321CQR:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.FreeSyncStatus.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Gaming.LatencyFree.CmdType, profile.Gaming.LatencyFree.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG341CQRV:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Gaming.LatencyFree.CmdType, profile.Gaming.LatencyFree.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG321CURV:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG322CQRV:
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.FreeSyncStatus.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Gaming.LatencyFree.CmdType, profile.Gaming.LatencyFree.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			break;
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
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			if (deviceCoordinator.GetUARTVersion() >= 48)
			{
				UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			}
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG2732:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Global.ECOMode.CmdType, profile.Global.ECOMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG281URV:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG301CR3:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.Gaming.AdaptiveSync.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Global.AutoBrightnessControl.CmdType, profile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(profile, profile.Global.AmbientRGBLight.CmdType, profile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.EyeCare.CmdType, profile.Perfessional.EyeCare.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
			UpdateBehavior(profile, profile.Gaming.AdaptiveSync.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Global.ECOMode.CmdType, profile.Global.ECOMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			UpdateBehavior(profile, profile.Gaming.AdaptiveSync.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG251RX:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			if (deviceCoordinator.GetUARTVersion() < 49)
			{
				UpdateBehavior(profile, profile.Global.ECOFriendly.CmdType, profile.Global.ECOFriendly.CmdValue);
			}
			break;
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.FreeSyncStatus.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Gaming.LatencyFree.CmdType, profile.Gaming.LatencyFree.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			UpdateBehavior(profile, profile.HDRStatus.CmdType, 0);
			UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(profile, profile.RefreshRateHz.CmdType, profile.RefreshRateHz.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.ImageAntiBlur.CmdType, profile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(profile, profile.Perfessional.HDCR.CmdType, profile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(profile, profile.Image.ScreenSize.CmdType, profile.Image.ScreenSize.CmdValue);
			UpdateBehavior(profile, profile.PIPPBP.PIPPBPOff.CmdType, profile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(profile, profile.CurMode.CmdType, profile.CurMode.CmdValue);
			UpdateBehavior(profile, profile.Gaming.AI_Vision.CmdType, profile.Gaming.AI_Vision.CmdValue);
			break;
		default:
			if (deviceCoordinator.GetUARTVersion() >= 17)
			{
				UpdateBehavior(profile, profile.Global.InputSource.CmdType, profile.Global.InputSource.CmdValue);
				UpdateBehavior(profile, profile.FreeSyncStatus.CmdType, profile.FreeSyncStatus.CmdValue);
			}
			else
			{
				UpdateBehavior(profile, profile.Global.InputSource.CmdType, profile.Global.InputSource.CmdValue);
				UpdateBehavior(profile, profile.Gaming.AdaptiveSync.CmdType, profile.Gaming.AdaptiveSync.CmdValue);
			}
			break;
		}
	}

	public void SetColorValue(int R, int G, int B)
	{
		int num = (int)((double)R * Math.Pow(BaseColorValue, 2.0) + (double)G * Math.Pow(BaseColorValue, 1.0) + (double)B * Math.Pow(BaseColorValue, 0.0));
		if (num != CurProfile.Image.ColorAll.CmdValue)
		{
			CurProfile.Image.ColorAll.CmdValue = num;
		}
	}

	public void SetGameTimer(int index)
	{
		int num = 0;
		switch (index)
		{
		case 1:
			num = CurProfile.Gaming.GameMinTime1 * BaseTimerValue + CurProfile.Gaming.GameSecTime1;
			CurProfile.Gaming.GameTimerCounter1.CmdValue = num;
			_ = CurProfile.Gaming.GameTimerCounter1.CmdType;
			break;
		case 2:
			num = CurProfile.Gaming.GameMinTime2 * BaseTimerValue + CurProfile.Gaming.GameSecTime2;
			CurProfile.Gaming.GameTimerCounter2.CmdValue = num;
			_ = CurProfile.Gaming.GameTimerCounter2.CmdType;
			break;
		case 3:
			num = CurProfile.Gaming.GameMinTime3 * BaseTimerValue + CurProfile.Gaming.GameSecTime3;
			CurProfile.Gaming.GameTimerCounter3.CmdValue = num;
			_ = CurProfile.Gaming.GameTimerCounter3.CmdType;
			break;
		case 4:
			num = CurProfile.Gaming.GameMinTime4 * BaseTimerValue + CurProfile.Gaming.GameSecTime4;
			CurProfile.Gaming.GameTimerCounter4.CmdValue = num;
			_ = CurProfile.Gaming.GameTimerCounter4.CmdType;
			break;
		}
		CurProfile.Gaming.GameTimerSettingSelection.CmdValue = index;
	}

	public void CheckMinizeAlarmClock()
	{
		foreach (AlarmClockInfo alarmClock in AlarmClockList)
		{
			if (alarmClock.Min == 0 && alarmClock.Sec == 0)
			{
				alarmClock.Sec = 1;
			}
		}
	}

	public void OnSetIconPosX(int _value, CommandType type)
	{
		switch (type)
		{
		case CommandType.OSDPosition:
			CurProfile.Global.OSDPositionX += _value;
			if (CurProfile.Global.OSDPositionX < 0)
			{
				CurProfile.Global.OSDPositionX = 0;
			}
			if (CurProfile.Global.OSDPositionX > OSDMemuPosXMax)
			{
				CurProfile.Global.OSDPositionX = OSDMemuPosXMax;
			}
			break;
		case CommandType.ScreenAssistancePosition:
			CurProfile.Gaming.ScreenAssistancePX += _value;
			if (CurProfile.Gaming.ScreenAssistancePX < 0)
			{
				CurProfile.Gaming.ScreenAssistancePX = 0;
			}
			if (CurProfile.Gaming.ScreenAssistancePX > ScreenAssistancePosXMax)
			{
				CurProfile.Gaming.ScreenAssistancePX = ScreenAssistancePosXMax;
			}
			break;
		case CommandType.AlarmClockCustomPosition:
			CurProfile.Gaming.AlarmClockPX += _value;
			if (CurProfile.Gaming.AlarmClockPX < 0)
			{
				CurProfile.Gaming.AlarmClockPX = 0;
			}
			if (CurProfile.Gaming.AlarmClockPX > AlarmClockPosXMax)
			{
				CurProfile.Gaming.AlarmClockPX = AlarmClockPosXMax;
			}
			break;
		case CommandType.RefreshRateCustomPosition:
			CurProfile.Gaming.RefreshRatePX += _value;
			if (CurProfile.Gaming.RefreshRatePX < 0)
			{
				CurProfile.Gaming.RefreshRatePX = 0;
			}
			if (CurProfile.Gaming.RefreshRatePX > RefreshRatePosXMax)
			{
				CurProfile.Gaming.RefreshRatePX = RefreshRatePosXMax;
			}
			break;
		case CommandType.PIPCustomPosition:
			CurProfile.PIPPBP.PIPPX += _value;
			if (CurProfile.PIPPBP.PIPPX < 0)
			{
				CurProfile.PIPPBP.PIPPX = 0;
			}
			if (CurProfile.PIPPBP.PIPPX > PIPPosXMax)
			{
				CurProfile.PIPPBP.PIPPX = PIPPosXMax;
			}
			break;
		}
	}

	public void OnSetIconPosY(int _value, CommandType type)
	{
		switch (type)
		{
		case CommandType.OSDPosition:
			CurProfile.Global.OSDPositionY += _value;
			if (CurProfile.Global.OSDPositionY < 0)
			{
				CurProfile.Global.OSDPositionY = 0;
			}
			if (CurProfile.Global.OSDPositionY > OSDMemuPosYMax)
			{
				CurProfile.Global.OSDPositionY = OSDMemuPosYMax;
			}
			break;
		case CommandType.ScreenAssistancePosition:
			CurProfile.Gaming.ScreenAssistancePY += _value;
			if (CurProfile.Gaming.ScreenAssistancePY < 0)
			{
				CurProfile.Gaming.ScreenAssistancePY = 0;
			}
			if (CurProfile.Gaming.ScreenAssistancePY > ScreenAssistancePosYMax)
			{
				CurProfile.Gaming.ScreenAssistancePY = ScreenAssistancePosYMax;
			}
			break;
		case CommandType.AlarmClockCustomPosition:
			CurProfile.Gaming.AlarmClockPY += _value;
			if (CurProfile.Gaming.AlarmClockPY < 0)
			{
				CurProfile.Gaming.AlarmClockPY = 0;
			}
			if (CurProfile.Gaming.AlarmClockPY > AlarmClockPosYMax)
			{
				CurProfile.Gaming.AlarmClockPY = AlarmClockPosYMax;
			}
			break;
		case CommandType.RefreshRateCustomPosition:
			CurProfile.Gaming.RefreshRatePY += _value;
			if (CurProfile.Gaming.RefreshRatePY < 0)
			{
				CurProfile.Gaming.RefreshRatePY = 0;
			}
			if (CurProfile.Gaming.RefreshRatePY > RefreshRatePosYMax)
			{
				CurProfile.Gaming.RefreshRatePY = RefreshRatePosYMax;
			}
			break;
		case CommandType.PIPCustomPosition:
			CurProfile.PIPPBP.PIPPY += _value;
			if (CurProfile.PIPPBP.PIPPY < 0)
			{
				CurProfile.PIPPBP.PIPPY = 0;
			}
			if (CurProfile.PIPPBP.PIPPY > PIPPosYMax)
			{
				CurProfile.PIPPBP.PIPPY = PIPPosYMax;
			}
			break;
		}
	}

	public string GetFunctionPosX(CommandType type)
	{
		return type switch
		{
			CommandType.ScreenAssistancePosition => CurProfile.Gaming.ScreenAssistancePX.ToString(), 
			CommandType.AlarmClockCustomPosition => CurProfile.Gaming.AlarmClockPX.ToString(), 
			CommandType.RefreshRateCustomPosition => CurProfile.Gaming.RefreshRatePX.ToString(), 
			CommandType.PIPCustomPosition => CurProfile.PIPPBP.PIPPX.ToString(), 
			_ => string.Empty, 
		};
	}

	public string GetFunctionPosY(CommandType type)
	{
		return type switch
		{
			CommandType.ScreenAssistancePosition => CurProfile.Gaming.ScreenAssistancePY.ToString(), 
			CommandType.AlarmClockCustomPosition => CurProfile.Gaming.AlarmClockPY.ToString(), 
			CommandType.RefreshRateCustomPosition => CurProfile.Gaming.RefreshRatePY.ToString(), 
			CommandType.PIPCustomPosition => CurProfile.PIPPBP.PIPPY.ToString(), 
			_ => string.Empty, 
		};
	}

	public void ChangeCrosshairCustomLocMaxValue(int previewSize)
	{
		ScreenAssistancePosXMax = monitorCtrlUnit.IconPosXMaximum(CommandType.ScreenAssistancePosition, CurProfile.Gaming.AICrosshairIconSize.CmdValue);
		ScreenAssistancePosYMax = monitorCtrlUnit.IconPosYMaximum(CommandType.ScreenAssistancePosition, CurProfile.Gaming.AICrosshairIconSize.CmdValue);
		CurProfile.Gaming.ScreenAssistancePX = monitorCtrlUnit.ConvertScreenAssistancePosXWithSize((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), CurProfile.Gaming.AICrosshairIconSize.CmdValue, previewSize, CurProfile.Gaming.ScreenAssistancePX);
		CurProfile.Gaming.ScreenAssistancePY = monitorCtrlUnit.ConvertScreenAssistancePosYWithSize((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), CurProfile.Gaming.AICrosshairIconSize.CmdValue, previewSize, CurProfile.Gaming.ScreenAssistancePY);
	}

	public void ResetScreenAssistancePos()
	{
		CurProfile.Gaming.ScreenAssistancePX = monitorCtrlUnit.GetMidScreenAssistancePosXWithSize(GetCurentModel(), CurProfile.Gaming.AICrosshairIconSize.CmdValue);
		CurProfile.Gaming.ScreenAssistancePY = monitorCtrlUnit.GetMidScreenAssistancePosYWithSize(GetCurentModel(), CurProfile.Gaming.AICrosshairIconSize.CmdValue);
	}

	public void ResetOSDMenuPos(ProfileInfo p)
	{
		p.Global.OSDPositionX = monitorCtrlUnit.GetDefaultOSDPositionPosX(GetCurentModel());
		p.Global.OSDPositionY = monitorCtrlUnit.GetDefaultOSDPositionPosY(GetCurentModel());
	}

	public void ResetScreenAssistancePos(ProfileInfo p)
	{
		p.Gaming.ScreenAssistancePX = monitorCtrlUnit.GetMidScreenAssistancePosXWithSize(GetCurentModel(), p.Gaming.AICrosshairIconSize.CmdValue);
		p.Gaming.ScreenAssistancePY = monitorCtrlUnit.GetMidScreenAssistancePosYWithSize(GetCurentModel(), p.Gaming.AICrosshairIconSize.CmdValue);
	}

	private void UpdateTimeList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		string empty = string.Empty;
		for (int i = 0; i < 100; i++)
		{
			empty = ((i >= 10) ? i.ToString() : ("0" + i));
			list.Add(empty);
			if (i < 60)
			{
				list2.Add(empty);
			}
		}
		MinList = list;
		SecList = list2;
	}

	public bool CheckColorValueChanged(int R, int G, int B)
	{
		if ((int)((double)R * Math.Pow(BaseColorValue, 2.0) + (double)G * Math.Pow(BaseColorValue, 1.0) + (double)B * Math.Pow(BaseColorValue, 0.0)) != CurProfile.Image.ColorAll.CmdValue)
		{
			return true;
		}
		return false;
	}

	public bool AddSteamApp(string path)
	{
		if (steamAppModel != null && steamAppModel.UpdateLinkApps(path))
		{
			return true;
		}
		return false;
	}

	public void RemoveSteamApp(string name)
	{
		if (steamAppModel != null)
		{
			steamAppModel.RemoveLinkApp(name);
		}
	}

	public List<AppInfo> GetSteamLinkApps()
	{
		if (steamAppModel != null)
		{
			return steamAppModel.LinkApps;
		}
		return null;
	}

	public MonitorFactory.ModelType GetCurentModel()
	{
		return (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel();
	}

	public int GetUARTVersion()
	{
		return deviceCoordinator.GetUARTVersion();
	}

	public void CheckGIFunctionVisible()
	{
		List<CommandType> functionList = GIModelFactory.GetFunctionList(GetCurentModel(), deviceCoordinator.GetUARTVersion());
		if (functionList == null)
		{
			return;
		}
		foreach (BaseCmd cmd in CurProfile.GetGIFunction())
		{
			if (functionList.Find((CommandType c) => c.Equals(cmd.CmdType)) != CommandType.None)
			{
				cmd.Visible = true;
			}
			else
			{
				cmd.Visible = false;
			}
		}
	}

	public bool CheckGIFunctionVisible(CommandType type)
	{
		List<CommandType> functionList = GIModelFactory.GetFunctionList(GetCurentModel(), deviceCoordinator.GetUARTVersion());
		if (functionList != null && functionList.Find((CommandType c) => c.Equals(type)) != CommandType.None)
		{
			return true;
		}
		return false;
	}

	public void ChangeLayoutSettingByMutilLangeage()
	{
		switch (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName)
		{
		case "ru":
			PopupOLEDTextSize = 10;
			break;
		case "id":
		case "it":
			PopupOLEDTextSize = 12;
			break;
		default:
			PopupOLEDTextSize = 14;
			break;
		}
		switch (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName)
		{
		case "es":
		case "it":
			PanelProtectButtonWidth = 130;
			break;
		case "pt":
		case "id":
		case "fr":
		case "de":
			PanelProtectButtonWidth = 114;
			break;
		default:
			PanelProtectButtonWidth = 90;
			break;
		}
	}

	private void UpdateUI_ScreenSize()
	{
		ScreenSizeList = ScreenSizeItemConverter.ScreenSizeItemList((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion());
	}

	private void UpdateUI_PIPPBPSource()
	{
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRXF:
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
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
		{
			List<string> list = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI1),
				LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI2),
				LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayPort),
				"Type-C"
			};
			InputSourceList = list;
			break;
		}
		case MonitorFactory.ModelType.PAG304CR2:
		{
			List<string> list = new List<string> { "HDMI", "DP", "Type-C" };
			InputSourceList = list;
			break;
		}
		default:
		{
			List<string> list = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI1),
				LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI2),
				LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayPort)
			};
			InputSourceList = list;
			break;
		}
		}
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRXF:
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
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			PBPSourceList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI1),
				LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI2),
				LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayPort),
				"Type-C"
			};
			break;
		case MonitorFactory.ModelType.PAG304CR2:
			PBPSourceList = new List<string> { "HDMI", "DP", "Type-C" };
			break;
		default:
			PBPSourceList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI1),
				LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI2),
				LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayPort)
			};
			break;
		}
	}

	private void UpdateUI_OSDLocation()
	{
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG341CQR:
			if (IconPositionFactory.IsSupported(MonitorFactory.ModelType.MPG341CQR, deviceCoordinator.GetUARTVersion()))
			{
				OSDShowLocList = new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop),
					LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop),
					LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom),
					LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom),
					LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
				};
			}
			else
			{
				OSDShowLocList = new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop),
					LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop),
					LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom),
					LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom)
				};
			}
			break;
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
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG2732:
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
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			OSDShowLocList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop),
				LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
			};
			break;
		default:
			OSDShowLocList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop),
				LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom)
			};
			break;
		}
	}

	private void UpdateUI_FreeSync()
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel();
		if (PageCtrlViewModel.freesyncNameDictionary.ContainsKey(currentModel))
		{
			FreeSyncText = PageCtrlViewModel.freesyncNameDictionary[currentModel];
		}
		else
		{
			FreeSyncText = "Adaptive Sync";
		}
	}

	private void UpdateUI_PIPPBPLocation()
	{
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.AG321CQR:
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
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			PIPShowLocList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop),
				LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
			};
			break;
		case MonitorFactory.ModelType.MAG401QR:
			if (GetUARTVersion() >= 52)
			{
				PIPShowLocList = new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop),
					LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop),
					LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom),
					LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom)
				};
			}
			else
			{
				PIPShowLocList = new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop),
					LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop),
					LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom),
					LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom),
					LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
				};
			}
			break;
		default:
			PIPShowLocList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop),
				LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom)
			};
			break;
		}
	}

	public void UpdateUI_CrosshairForStyleChange(ThemeType themeType)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected O, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected O, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected O, but got Unknown
		if (GetCurentModel() == MonitorFactory.ModelType.MPG271QR_QD_OLED_X50)
		{
			string empty = string.Empty;
			empty = ((themeType != ThemeType.GI && (uint)(themeType - 1) <= 2u) ? "pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/MPG/" : "pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/");
			CrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "1",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon1.png")))
				},
				new BaseRadioBtn
				{
					Tag = "2",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon2.png")))
				},
				new BaseRadioBtn
				{
					Tag = "3",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon3.png")))
				},
				new BaseRadioBtn
				{
					Tag = "4",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon4.png")))
				},
				new BaseRadioBtn
				{
					Tag = "5",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon6.png")))
				},
				new BaseRadioBtn
				{
					Tag = "6",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon5.png")))
				},
				new BaseRadioBtn
				{
					Tag = "7",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon7.png")))
				},
				new BaseRadioBtn
				{
					Tag = "8",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon8.png")))
				}
			};
		}
	}

	private void UpdateUI_ChangeScreenAssistanceIcon()
	{
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected O, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected O, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected O, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected O, but got Unknown
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Expected O, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected O, but got Unknown
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Expected O, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected O, but got Unknown
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Expected O, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected O, but got Unknown
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Expected O, but got Unknown
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected O, but got Unknown
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Expected O, but got Unknown
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Expected O, but got Unknown
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Expected O, but got Unknown
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Expected O, but got Unknown
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Expected O, but got Unknown
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Expected O, but got Unknown
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Expected O, but got Unknown
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Expected O, but got Unknown
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Expected O, but got Unknown
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Expected O, but got Unknown
		//IL_0d56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d60: Expected O, but got Unknown
		//IL_0d5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d65: Expected O, but got Unknown
		//IL_0d86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d90: Expected O, but got Unknown
		//IL_0d8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d95: Expected O, but got Unknown
		//IL_0db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc0: Expected O, but got Unknown
		//IL_0dbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc5: Expected O, but got Unknown
		//IL_0de6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df0: Expected O, but got Unknown
		//IL_0deb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df5: Expected O, but got Unknown
		//IL_0e16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e20: Expected O, but got Unknown
		//IL_0e1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e25: Expected O, but got Unknown
		//IL_0e46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e50: Expected O, but got Unknown
		//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e55: Expected O, but got Unknown
		//IL_1016: Unknown result type (might be due to invalid IL or missing references)
		//IL_1020: Expected O, but got Unknown
		//IL_101b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1025: Expected O, but got Unknown
		//IL_1046: Unknown result type (might be due to invalid IL or missing references)
		//IL_1050: Expected O, but got Unknown
		//IL_104b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1055: Expected O, but got Unknown
		//IL_1076: Unknown result type (might be due to invalid IL or missing references)
		//IL_1080: Expected O, but got Unknown
		//IL_107b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1085: Expected O, but got Unknown
		//IL_10a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b0: Expected O, but got Unknown
		//IL_10ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b5: Expected O, but got Unknown
		//IL_10d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e0: Expected O, but got Unknown
		//IL_10db: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e5: Expected O, but got Unknown
		//IL_1106: Unknown result type (might be due to invalid IL or missing references)
		//IL_1110: Expected O, but got Unknown
		//IL_110b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1115: Expected O, but got Unknown
		//IL_1136: Unknown result type (might be due to invalid IL or missing references)
		//IL_1140: Expected O, but got Unknown
		//IL_113b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1145: Expected O, but got Unknown
		//IL_1166: Unknown result type (might be due to invalid IL or missing references)
		//IL_1170: Expected O, but got Unknown
		//IL_116b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1175: Expected O, but got Unknown
		//IL_1196: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a0: Expected O, but got Unknown
		//IL_119b: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a5: Expected O, but got Unknown
		//IL_11c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d0: Expected O, but got Unknown
		//IL_11cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d5: Expected O, but got Unknown
		//IL_11f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1200: Expected O, but got Unknown
		//IL_11fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1205: Expected O, but got Unknown
		//IL_1226: Unknown result type (might be due to invalid IL or missing references)
		//IL_1230: Expected O, but got Unknown
		//IL_122b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1235: Expected O, but got Unknown
		//IL_0b06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b10: Expected O, but got Unknown
		//IL_0b0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b15: Expected O, but got Unknown
		//IL_0b36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Expected O, but got Unknown
		//IL_0b3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b45: Expected O, but got Unknown
		//IL_0b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b70: Expected O, but got Unknown
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b75: Expected O, but got Unknown
		//IL_0b96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba0: Expected O, but got Unknown
		//IL_0b9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba5: Expected O, but got Unknown
		//IL_0bc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd0: Expected O, but got Unknown
		//IL_0bcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd5: Expected O, but got Unknown
		//IL_0bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c00: Expected O, but got Unknown
		//IL_0bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c05: Expected O, but got Unknown
		//IL_0c26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c30: Expected O, but got Unknown
		//IL_0c2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c35: Expected O, but got Unknown
		//IL_0c56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c60: Expected O, but got Unknown
		//IL_0c5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c65: Expected O, but got Unknown
		//IL_0c86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c90: Expected O, but got Unknown
		//IL_0c8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c95: Expected O, but got Unknown
		//IL_0cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc0: Expected O, but got Unknown
		//IL_0cbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc5: Expected O, but got Unknown
		//IL_0ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf0: Expected O, but got Unknown
		//IL_0ceb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf5: Expected O, but got Unknown
		//IL_0d16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d20: Expected O, but got Unknown
		//IL_0d1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d25: Expected O, but got Unknown
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Expected O, but got Unknown
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c5: Expected O, but got Unknown
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Expected O, but got Unknown
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f5: Expected O, but got Unknown
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_0920: Expected O, but got Unknown
		//IL_091b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Expected O, but got Unknown
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Expected O, but got Unknown
		//IL_094b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0955: Expected O, but got Unknown
		//IL_0976: Unknown result type (might be due to invalid IL or missing references)
		//IL_0980: Expected O, but got Unknown
		//IL_097b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0985: Expected O, but got Unknown
		//IL_09a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Expected O, but got Unknown
		//IL_09ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b5: Expected O, but got Unknown
		//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e0: Expected O, but got Unknown
		//IL_09db: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e5: Expected O, but got Unknown
		//IL_0a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Expected O, but got Unknown
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a15: Expected O, but got Unknown
		//IL_0a36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Expected O, but got Unknown
		//IL_0a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a45: Expected O, but got Unknown
		//IL_0a66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a70: Expected O, but got Unknown
		//IL_0a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a75: Expected O, but got Unknown
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa0: Expected O, but got Unknown
		//IL_0a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Expected O, but got Unknown
		//IL_0ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad0: Expected O, but got Unknown
		//IL_0acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad5: Expected O, but got Unknown
		//IL_0e86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e90: Expected O, but got Unknown
		//IL_0e8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e95: Expected O, but got Unknown
		//IL_0eb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec0: Expected O, but got Unknown
		//IL_0ebb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec5: Expected O, but got Unknown
		//IL_0ee6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef0: Expected O, but got Unknown
		//IL_0eeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef5: Expected O, but got Unknown
		//IL_0f16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Expected O, but got Unknown
		//IL_0f1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f25: Expected O, but got Unknown
		//IL_0f46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f50: Expected O, but got Unknown
		//IL_0f4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f55: Expected O, but got Unknown
		//IL_0f76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f80: Expected O, but got Unknown
		//IL_0f7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f85: Expected O, but got Unknown
		//IL_0fa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb0: Expected O, but got Unknown
		//IL_0fab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb5: Expected O, but got Unknown
		//IL_0fd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe0: Expected O, but got Unknown
		//IL_0fdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe5: Expected O, but got Unknown
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Expected O, but got Unknown
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0675: Expected O, but got Unknown
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Expected O, but got Unknown
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Expected O, but got Unknown
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Expected O, but got Unknown
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Expected O, but got Unknown
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Expected O, but got Unknown
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Expected O, but got Unknown
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Expected O, but got Unknown
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Expected O, but got Unknown
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Expected O, but got Unknown
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0765: Expected O, but got Unknown
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Expected O, but got Unknown
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Expected O, but got Unknown
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Expected O, but got Unknown
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c5: Expected O, but got Unknown
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Expected O, but got Unknown
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f5: Expected O, but got Unknown
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Expected O, but got Unknown
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Expected O, but got Unknown
		//IL_0846: Unknown result type (might be due to invalid IL or missing references)
		//IL_0850: Expected O, but got Unknown
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Expected O, but got Unknown
		//IL_0876: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Expected O, but got Unknown
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Expected O, but got Unknown
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Expected O, but got Unknown
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Expected O, but got Unknown
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Expected O, but got Unknown
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Expected O, but got Unknown
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Expected O, but got Unknown
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Expected O, but got Unknown
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Expected O, but got Unknown
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Expected O, but got Unknown
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Expected O, but got Unknown
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Expected O, but got Unknown
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Expected O, but got Unknown
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0515: Expected O, but got Unknown
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Expected O, but got Unknown
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Expected O, but got Unknown
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Expected O, but got Unknown
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Expected O, but got Unknown
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Expected O, but got Unknown
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Expected O, but got Unknown
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Expected O, but got Unknown
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Expected O, but got Unknown
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Expected O, but got Unknown
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Expected O, but got Unknown
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Expected O, but got Unknown
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Expected O, but got Unknown
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			CrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "1",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "2",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "3",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "4",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "5",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "6",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "7",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "8",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "9",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "10",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "11",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "12",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_white.png")))
				}
			};
			break;
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
			if (deviceCoordinator.GetUARTVersion() >= 48)
			{
				CrosshairList = new ObservableCollection<BaseRadioBtn>
				{
					new BaseRadioBtn
					{
						Tag = "1",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "2",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "3",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "4",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "5",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "6",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "7",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "8",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "9",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "10",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "11",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "12",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_white.png")))
					}
				};
			}
			else
			{
				CrosshairList = new ObservableCollection<BaseRadioBtn>
				{
					new BaseRadioBtn
					{
						Tag = "1",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_1_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "2",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_2_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "3",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_3_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "4",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_4_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "5",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_5_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "6",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_6_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "7",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_1_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "8",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_2_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "9",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_3_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "10",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_4_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "11",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_5_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "12",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_6_white.png")))
					}
				};
			}
			break;
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			CrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "1",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "2",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "3",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "4",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "5",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "6",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "7",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "8",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "9",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "10",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "11",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "12",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_white.png")))
				}
			};
			break;
		case MonitorFactory.ModelType.AG321CR:
			CrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "1",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "2",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "3",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "4",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "5",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "11",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "6",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "7",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "8",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "9",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "10",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "12",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_white.png")))
				}
			};
			break;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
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
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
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
			CrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "1",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/crosshair_v2_icon_1_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "2",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/crosshair_v2_icon_2_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "3",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/crosshair_v2_icon_3_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "4",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/crosshair_v2_icon_4_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "5",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/crosshair_v2_icon_6_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "6",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/crosshair_v2_icon_5_white.png")))
				}
			};
			break;
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			CrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "1",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/MPG/crosshair_btn_icon1.png")))
				},
				new BaseRadioBtn
				{
					Tag = "2",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/MPG/crosshair_btn_icon2.png")))
				},
				new BaseRadioBtn
				{
					Tag = "3",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/MPG/crosshair_btn_icon3.png")))
				},
				new BaseRadioBtn
				{
					Tag = "4",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/MPG/crosshair_btn_icon4.png")))
				},
				new BaseRadioBtn
				{
					Tag = "5",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/MPG/crosshair_btn_icon6.png")))
				},
				new BaseRadioBtn
				{
					Tag = "6",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/MPG/crosshair_btn_icon5.png")))
				},
				new BaseRadioBtn
				{
					Tag = "7",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/MPG/crosshair_btn_icon7.png")))
				},
				new BaseRadioBtn
				{
					Tag = "8",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/MPG/crosshair_btn_icon8.png")))
				}
			};
			break;
		default:
			CrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "1",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_1_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "2",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_2_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "3",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_3_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "4",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_4_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "5",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_5_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "6",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_6_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "7",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_1_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "8",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_2_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "9",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_3_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "10",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_4_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "11",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_5_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "12",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_6_white.png")))
				}
			};
			break;
		}
		if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel()))
		{
			SmartCrosshairList = new List<string>
			{
				"Adaptive",
				LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
			};
		}
		else
		{
			SmartCrosshairList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.White),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Red),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AutoColor)
			};
		}
	}

	private void UpdateUI_USBType()
	{
		USBTypeList = KVMItemConverter.KVMItemList((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel());
	}

	private void UpdateUI_PBPMode()
	{
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
			PBPModeList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Mode1),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Mode2),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Mode3)
			};
			break;
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			PBPModeList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Mode1),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Mode2),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
			};
			break;
		default:
			PBPModeList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Mode1),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Mode2)
			};
			break;
		}
	}

	private void UpdateUI_OptixScopeItem()
	{
		RatioList = OptixScopeItemConverter.OptixScopeRatioList((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion());
		OptixSizeList = OptixScopeItemConverter.OptixScopeSizeList((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion());
	}

	private void UpdateUI_HDMI_2_1List()
	{
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			HDMIFunctionList = new List<string> { "Console", "PC" };
			break;
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			HDMIFunctionList = new List<string> { "PC", "Console" };
			break;
		default:
			HDMIFunctionList = new List<string> { "4K 120Hz - Console", "4K 144Hz - PC" };
			break;
		}
	}

	private void UpdateUI()
	{
		UpdateTimeList();
		UpdateUI_ScreenSize();
		UpdateUI_PIPPBPSource();
		UpdateUI_OSDLocation();
		UpdateUI_FreeSync();
		UpdateUI_PIPPBPLocation();
		UpdateUI_ChangeScreenAssistanceIcon();
		UpdateUI_USBType();
		UpdateUI_PBPMode();
		UpdateUI_HDMI_2_1List();
		UpdateUI_OptixScopeItem();
		UpdateUI_DisplayHDR();
		UpdateUI_MysticLightName();
		UpdateUI_MonitorMode();
		UpdateUI_LocalDimming();
		UpdateUI_ImageEnhancement();
		UpdateUI_Gamma();
	}

	private void UpdateUI_ImageEnhancement()
	{
		if (deviceCoordinator.GetCurrentModel() == 135)
		{
			ContrastEnhanceList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Level1),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Level2),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Level3),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Level4),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Level5)
			};
		}
		else
		{
			ContrastEnhanceList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Weak),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Medium),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Strong),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Strongest)
			};
		}
	}

	private void UpdateUI_Gamma()
	{
		if (deviceCoordinator.GetCurrentModel() == 135)
		{
			GammaList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Native),
				"1.8",
				"2.0",
				"2.2",
				"2.4",
				"2.6"
			};
		}
		else
		{
			GammaList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Level1),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Level2),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Level3),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Level4),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Level5)
			};
		}
	}

	private void UpdateUI_LocalDimming()
	{
		if (deviceCoordinator.GetCurrentModel() == 132)
		{
			if (deviceCoordinator.GetUARTVersion() >= 21)
			{
				LocalDimmingList = new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
					LanguageProvider.FindString(LanguageProvider.ResourceType.Level1),
					LanguageProvider.FindString(LanguageProvider.ResourceType.Level2),
					LanguageProvider.FindString(LanguageProvider.ResourceType.Level3),
					LanguageProvider.FindString(LanguageProvider.ResourceType.Customization)
				};
			}
			else
			{
				LocalDimmingList = new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
					LanguageProvider.FindString(LanguageProvider.ResourceType.Level1),
					LanguageProvider.FindString(LanguageProvider.ResourceType.Level2),
					LanguageProvider.FindString(LanguageProvider.ResourceType.Level3)
				};
			}
		}
		else
		{
			LocalDimmingList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Level1),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Level2),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Level3)
			};
		}
	}

	private void UpdateUI_MysticLightName()
	{
		if (deviceCoordinator.GetCurrentModel() == 96)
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

	private void UpdateUI_DisplayHDR()
	{
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			DisplayHDRList = new List<string>
			{
				"True Black 500",
				LanguageProvider.FindString(LanguageProvider.ResourceType.Peak1000Nits),
				LanguageProvider.FindString(LanguageProvider.ResourceType.EOTFBoost)
			};
			break;
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
			if (GetUARTVersion() >= 21)
			{
				DisplayHDRList = new List<string>
				{
					"True Black 400",
					LanguageProvider.FindString(LanguageProvider.ResourceType.Peak1000Nits),
					LanguageProvider.FindString(LanguageProvider.ResourceType.EOTFBoost)
				};
			}
			else
			{
				DisplayHDRList = new List<string>
				{
					"True Black 400",
					LanguageProvider.FindString(LanguageProvider.ResourceType.Peak1000Nits)
				};
			}
			break;
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			DisplayHDRList = new List<string> { "400 nits", "1000 nits" };
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			if (GetUARTVersion() >= 23)
			{
				DisplayHDRList = new List<string>
				{
					"True Black 400",
					LanguageProvider.FindString(LanguageProvider.ResourceType.Peak1000Nits),
					LanguageProvider.FindString(LanguageProvider.ResourceType.EOTFBoost)
				};
			}
			else
			{
				DisplayHDRList = new List<string>
				{
					"True Black 400",
					LanguageProvider.FindString(LanguageProvider.ResourceType.Peak1000Nits)
				};
			}
			break;
		default:
			DisplayHDRList = new List<string>
			{
				"True Black 400",
				LanguageProvider.FindString(LanguageProvider.ResourceType.Peak1000Nits)
			};
			break;
		}
	}

	public bool CheckColorSettingsValueChanged(CommandType type)
	{
		switch (type)
		{
		case CommandType.SaturationRGB:
			if ((int)((double)CurProfile.Image.SaturationR * Math.Pow(BaseColorValue, 2.0) + (double)CurProfile.Image.SaturationG * Math.Pow(BaseColorValue, 1.0) + (double)CurProfile.Image.SaturationB * Math.Pow(BaseColorValue, 0.0)) != CurProfile.Image.SaturationRGB.CmdValue)
			{
				return true;
			}
			return false;
		case CommandType.SaturationCMY:
			if ((int)((double)CurProfile.Image.SaturationC * Math.Pow(BaseColorValue, 2.0) + (double)CurProfile.Image.SaturationM * Math.Pow(BaseColorValue, 1.0) + (double)CurProfile.Image.SaturationY * Math.Pow(BaseColorValue, 0.0)) != CurProfile.Image.SaturationCMY.CmdValue)
			{
				return true;
			}
			return false;
		case CommandType.HueRGB:
			if ((int)((double)CurProfile.Image.HueR * Math.Pow(BaseColorValue, 2.0) + (double)CurProfile.Image.HueG * Math.Pow(BaseColorValue, 1.0) + (double)CurProfile.Image.HueB * Math.Pow(BaseColorValue, 0.0)) != CurProfile.Image.HueRGB.CmdValue)
			{
				return true;
			}
			return false;
		case CommandType.HueCMY:
			if ((int)((double)CurProfile.Image.HueC * Math.Pow(BaseColorValue, 2.0) + (double)CurProfile.Image.HueM * Math.Pow(BaseColorValue, 1.0) + (double)CurProfile.Image.HueY * Math.Pow(BaseColorValue, 0.0)) != CurProfile.Image.HueCMY.CmdValue)
			{
				return true;
			}
			return false;
		default:
			return false;
		}
	}

	public void SetColorSettingsValue(CommandType type)
	{
		int num = 0;
		switch (type)
		{
		case CommandType.SaturationRGB:
			num = (int)((double)CurProfile.Image.SaturationR * Math.Pow(BaseColorValue, 2.0) + (double)CurProfile.Image.SaturationG * Math.Pow(BaseColorValue, 1.0) + (double)CurProfile.Image.SaturationB * Math.Pow(BaseColorValue, 0.0));
			if (num != CurProfile.Image.SaturationRGB.CmdValue)
			{
				CurProfile.Image.SaturationRGB.CmdValue = num;
			}
			break;
		case CommandType.SaturationCMY:
			num = (int)((double)CurProfile.Image.SaturationC * Math.Pow(BaseColorValue, 2.0) + (double)CurProfile.Image.SaturationM * Math.Pow(BaseColorValue, 1.0) + (double)CurProfile.Image.SaturationY * Math.Pow(BaseColorValue, 0.0));
			if (num != CurProfile.Image.SaturationCMY.CmdValue)
			{
				CurProfile.Image.SaturationCMY.CmdValue = num;
			}
			break;
		case CommandType.HueRGB:
			num = (int)((double)CurProfile.Image.HueR * Math.Pow(BaseColorValue, 2.0) + (double)CurProfile.Image.HueG * Math.Pow(BaseColorValue, 1.0) + (double)CurProfile.Image.HueB * Math.Pow(BaseColorValue, 0.0));
			if (num != CurProfile.Image.HueRGB.CmdValue)
			{
				CurProfile.Image.HueRGB.CmdValue = num;
			}
			break;
		case CommandType.HueCMY:
			num = (int)((double)CurProfile.Image.HueC * Math.Pow(BaseColorValue, 2.0) + (double)CurProfile.Image.HueM * Math.Pow(BaseColorValue, 1.0) + (double)CurProfile.Image.HueY * Math.Pow(BaseColorValue, 0.0));
			if (num != CurProfile.Image.HueCMY.CmdValue)
			{
				CurProfile.Image.HueCMY.CmdValue = num;
			}
			break;
		}
		ProfileChange(type, num);
	}

	public void SetAlarmClockInfo()
	{
		CurProfile.Gaming.GameMinTime1 = AlarmClockList[0].Min;
		CurProfile.Gaming.GameSecTime1 = AlarmClockList[0].Sec;
		CurProfile.Gaming.GameMinTime2 = AlarmClockList[1].Min;
		CurProfile.Gaming.GameSecTime2 = AlarmClockList[1].Sec;
		CurProfile.Gaming.GameMinTime3 = AlarmClockList[2].Min;
		CurProfile.Gaming.GameSecTime3 = AlarmClockList[2].Sec;
		CurProfile.Gaming.GameMinTime4 = AlarmClockList[3].Min;
		CurProfile.Gaming.GameSecTime4 = AlarmClockList[3].Sec;
	}

	public void GetAlarmClockInfo()
	{
		AlarmClockList[0].Min = CurProfile.Gaming.GameMinTime1;
		AlarmClockList[0].Sec = CurProfile.Gaming.GameSecTime1;
		AlarmClockList[1].Min = CurProfile.Gaming.GameMinTime2;
		AlarmClockList[1].Sec = CurProfile.Gaming.GameSecTime2;
		AlarmClockList[2].Min = CurProfile.Gaming.GameMinTime3;
		AlarmClockList[2].Sec = CurProfile.Gaming.GameSecTime3;
		AlarmClockList[3].Min = CurProfile.Gaming.GameMinTime4;
		AlarmClockList[3].Sec = CurProfile.Gaming.GameSecTime4;
	}

	private void UpdateUI_MonitorMode()
	{
		MonitorModeList = PageFactory.GetModeList(GetCurentModel(), GetUARTVersion());
	}

	public void CheckSaveProfleCount()
	{
		if (SavedProfileList.Count > 0)
		{
			NonAppPanelVisible = false;
		}
		else
		{
			NonAppPanelVisible = true;
		}
	}

	private void UpdateColorTemperatureEnableStatus(ProfileInfo profile)
	{
		ItemSettingInfo itemSettingInfo = LongCMDColorTemperatureList.Find((ItemSettingInfo c) => c.Content.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)));
		if (itemSettingInfo != null)
		{
			itemSettingInfo.Enabled = profile.Image.ColorTemperatureCustomEnable;
		}
	}

	private void UpdateColorTemperatureEnableStatus()
	{
		ItemSettingInfo itemSettingInfo = LongCMDColorTemperatureList.Find((ItemSettingInfo c) => c.Content.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)));
		if (itemSettingInfo != null)
		{
			itemSettingInfo.Enabled = CurProfile.Image.ColorTemperatureCustomEnable;
		}
	}

	public void SyncProfileBehavior(ProfileInfo profile)
	{
		Converter.UpdateAllBehavior(profile, MonitorModeList);
		UpdateColorTemperatureEnableStatus(profile);
	}

	public void SyncProfileBehavior()
	{
		Converter.UpdateAllBehavior(CurProfile, MonitorModeList);
		UpdateColorTemperatureEnableStatus();
	}

	public void LongCommand_Behavior(CommandType type, int value)
	{
		Converter.UpdateBehavior(CurProfile, type, MonitorModeList, value);
		UpdateColorTemperatureEnableStatus();
	}

	public void AIMenu_LongCommand(ProfileInfo p)
	{
		monitorCtrlUnit.AIMenuSendLongCMD(p, monitorCtrlUnit.GetMonitorIndex());
	}

	public void SetControlType()
	{
		monitorCtrlUnit.SetCurrentControlType(MonitorCtrlUnit.ControlType.AIMenu);
	}

	public void SetProfile(ProfileInfo profile)
	{
		ProfileInfo profileInfo = new ProfileInfo(profile.Type);
		List<BaseCmd> longCMDList = Converter.GetLongCMDList(profile);
		List<BaseCmd> longCMDList2 = Converter.GetLongCMDList(profileInfo);
		foreach (BaseCmd data in longCMDList)
		{
			BaseCmd baseCmd = longCMDList2.Find((BaseCmd c) => c.CmdType == data.CmdType);
			if (baseCmd != null)
			{
				baseCmd.CmdValue = data.CmdValue;
				baseCmd.DelayTime = data.DelayTime;
				baseCmd.Enabled = data.Enabled;
			}
		}
		profileInfo.Gaming.ScreenAssistancePX = profile.Gaming.ScreenAssistancePX;
		profileInfo.Gaming.ScreenAssistancePY = profile.Gaming.ScreenAssistancePY;
		profileInfo.Gaming.RefreshRatePX = profile.Gaming.RefreshRatePX;
		profileInfo.Gaming.RefreshRatePY = profile.Gaming.RefreshRatePY;
		profileInfo.Gaming.AlarmClockPX = profile.Gaming.AlarmClockPX;
		profileInfo.Gaming.AlarmClockPY = profile.Gaming.AlarmClockPY;
		profileInfo.PIPPBP.PIPPX = profile.PIPPBP.PIPPX;
		profileInfo.PIPPBP.PIPPY = profile.PIPPBP.PIPPY;
		profileInfo.Global.OSDPositionX = profile.Global.OSDPositionX;
		profileInfo.Global.OSDPositionY = profile.Global.OSDPositionY;
		monitorCtrlUnit.SetAIMenuProfile(profileInfo);
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
