using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GamingMonitor.GI;
using GamingMonitor.Helper;
using GamingMonitor.Interface;
using GamingMonitor.Message;
using GamingMonitor.Monitor.IconOnScreen;
using GamingMonitor.Monitor.Remote;
using GamingMonitor.MutilLanguage;
using GamingMonitor.SettingPage;
using GamingMonitor.SettingPage.Control;
using GamingMonitor.SettingPage.TaskScheduler;
using GamingMonitor.TabPage.Control.OSDBehavior.HDRMode;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.CombineCommand;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using GamingMonitor.ThemeSetting;
using GamingMonitor.UAC;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control;

public class PageCtrlViewModel : INotifyPropertyChanged, IMicroKey
{
	public enum ChangeCmdType
	{
		None,
		Value,
		Profile
	}

	public delegate void dlg_OneKeyChecking(bool isDone);

	public delegate void Remote_OnRemote(int Cmd, int value);

	public delegate void dlg_OnHotkeySendCMD(CommandType type, int value);

	public delegate void dlg_CheckHDRStatus(List<BaseCmd> cmds);

	public delegate void dlg_CheckSettingCMDBehavior(BaseCmd cmd);

	public delegate void dlg_SystemSettingCheckDone();

	public delegate void dlg_DelayCMDCheckDone();

	public delegate void dlg_CheckDisplaySettingCMDBehavior(BaseCmd cmd);

	public delegate void dlg_OnDeviceDetect(bool isDetected);

	public delegate void dlg_SetLongCMD(byte[] Getbuff, byte[] Behbuff, int HDRStatus);

	public delegate void dlg_OnHotkeyReceived_LongCMD(HotkeyUnit.HotkeyFunction hotkeyType);

	public delegate void dlg_AICrosshair(int icon, int color, int size);

	public delegate void dlg_OptixScopeLongCMD(int size, int ratio);

	public delegate void dlg_RemoteLongCMD(int type, int value);

	public delegate void dlg_OnMacroSendLongCMD(int type, int value);

	private string collaspeBtnText = LanguageProvider.FindString(LanguageProvider.ResourceType.Collaspeall);

	private List<string> pipRatioList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
		LanguageProvider.FindString(LanguageProvider.ResourceType.FullScreen)
	};

	private List<ItemSettingInfo> longCMDInputSourceList = new List<ItemSettingInfo>
	{
		new ItemSettingInfo
		{
			Tag = "0",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI1)
		},
		new ItemSettingInfo
		{
			Tag = "1",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI2)
		},
		new ItemSettingInfo
		{
			Tag = "2",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayPort)
		},
		new ItemSettingInfo
		{
			Tag = "3",
			Content = "Type C"
		}
	};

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

	private List<BaseSetting> longCMDLocList = new List<BaseSetting>
	{
		new BaseSetting
		{
			Tag = "0",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop)
		},
		new BaseSetting
		{
			Tag = "1",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop)
		},
		new BaseSetting
		{
			Tag = "2",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom)
		},
		new BaseSetting
		{
			Tag = "3",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom)
		},
		new BaseSetting
		{
			Tag = "4",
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

	private List<string> osdRotateList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.ZeroDegree),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Native90Degree),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Postive90Degree)
	};

	private List<string> autoDIMControlStartingSpeed = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Slow),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Fast)
	};

	private List<string> autoDIMControlReducingLevel = new List<string> { "1", "2", "3", "4", "5", "6" };

	private List<PIPOptionsInfo> pxpList = new List<PIPOptionsInfo>
	{
		new PIPOptionsInfo("PIP", 0),
		new PIPOptionsInfo("PBP", 1)
	};

	private List<string> aiCareSensorActiveModeList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.SystemMode),
		LanguageProvider.FindString(LanguageProvider.ResourceType.MonitorMode)
	};

	private List<string> aiVisionList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level1),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level2),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Level3)
	};

	private bool crosshairPositionVisible = true;

	private double pxpWarpWidth;

	private bool pxpWarp;

	private bool ainWarp;

	private bool gfWarp;

	private bool gfWarp2;

	private bool gfWarp3;

	private bool imageWarp;

	private bool imageWarp2 = true;

	private bool sysWarp;

	private bool oledWarp;

	private bool oledWarp2;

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

	private Visibility oledCareVisible = (Visibility)2;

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

	private List<BaseSetting> powerButtonList = new List<BaseSetting>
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

	private List<BaseRadioBtn> kvmSettingList = new List<BaseRadioBtn>
	{
		new BaseRadioBtn
		{
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI1),
			Tag = Convert.ToString(131)
		},
		new BaseRadioBtn
		{
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI2),
			Tag = Convert.ToString(132)
		},
		new BaseRadioBtn
		{
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayPort),
			Tag = Convert.ToString(133)
		},
		new BaseRadioBtn
		{
			Content = "Type C",
			Tag = Convert.ToString(134)
		}
	};

	public static Dictionary<MonitorFactory.ModelType, string> freesyncNameDictionary = new Dictionary<MonitorFactory.ModelType, string>
	{
		{
			MonitorFactory.ModelType.MPG341CQRV,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG272,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG272C,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG272R,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG272CR,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG272QP,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG272QR,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG272CQR,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG271QR,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG322CQR,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG322CR,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG322C,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG272CRX,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG270CR,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG251RX,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG240CR,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG301CR,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG273,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG273R,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG274,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MAG274R,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MAG271VCR,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG274QRF,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.AG321CQR,
			"AdaptiveSync"
		},
		{
			MonitorFactory.ModelType.AG321CR,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MAG272CQP,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG322CQP,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MPG343CQR,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.PAG304CR2,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MAG245R,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MAG275R,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG301CR3,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MAG274R2,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG2742,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG273R2,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG2732,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG301RF,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG323CQR,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG273CQR,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG341QR,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG324CP,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MAG245R2,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MPG321QRF_QD,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG321QR,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG274CP,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MAG275R2,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MPG321UR_QD,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG281URV,
			"FreeSync"
		},
		{
			MonitorFactory.ModelType.MAG281URF,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG273CQRX_QD,
			"FreeSync Premium Pro"
		},
		{
			MonitorFactory.ModelType.MAG274QRX,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG273CQR_QD,
			"FreeSync Premium Pro"
		},
		{
			MonitorFactory.ModelType.MAG273CQR,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MAG401QR,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG321QR_QD,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MEG342C_QD_OLED,
			"FreeSync Premium Pro"
		},
		{
			MonitorFactory.ModelType.MAG325CQRF_QD,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MAG275CQRF_QD,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG274UPF,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG325CQRXF,
			"FreeSync Premium"
		},
		{
			MonitorFactory.ModelType.MAG275CQRXF,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG323UPF,
			"FreeSync Premium Pro"
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD_E2,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG341CQP_QD_OLED,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG491CQP_QD_OLED,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG322UPF,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG274URF_QD,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG271QRX_QD_OLED,
			"FreeSync Premium Pro"
		},
		{
			MonitorFactory.ModelType.MPG321URX_QD_OLED,
			"FreeSync Premium Pro"
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD_E2_MH,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG341CQPX_QD_OLED,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG275CQRXF,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG275CQRF_QD_E2,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG345CQR_QD,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG325CQRF_QD_E2,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG325CQRXF,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG321CURX_QD_OLED,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG491CQPX_QD_OLED,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG321URXW_QD_OLED,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG322URX_QD_OLED,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG272URX_QD_OLED,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG272URDFE16,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MAG322URDFE16,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG274URDFWE16M,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG346CQRFX24,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG242RX60N,
			"Adaptive-Sync"
		},
		{
			MonitorFactory.ModelType.MPG271QR_QD_OLED_X50,
			"Adaptive-Sync"
		}
	};

	private string freesyncText = "Adaptive Sync";

	private List<string> hdmiFunctionList = new List<string> { "4K 120Hz - Console", "4K 144Hz - PC" };

	private List<ItemSettingInfo> brightnessControl = new List<ItemSettingInfo>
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

	private List<string> autobrightnessList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
	};

	private List<string> ratioList = new List<string> { "x1.5", "x2", "x4" };

	private bool sRGBBtnEnabled = true;

	private bool adodeRGBBtnEnabled = true;

	private bool displayP3BtnEnabled = true;

	private List<string> optixSizeList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.SmallSize),
		LanguageProvider.FindString(LanguageProvider.ResourceType.MediumSize),
		LanguageProvider.FindString(LanguageProvider.ResourceType.LargeSize)
	};

	private List<string> usbTypeList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
		"Upstream",
		"Type C"
	};

	private List<string> smartcrosshairList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.White),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Red),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AutoColor)
	};

	private bool crosshairPositionIsOpen;

	private bool refreshratePositionIsOpen;

	private bool alarmclockPositionIsOpen;

	private bool colorTemperatureCustomIsOpen;

	private bool onPopupCtrlCommandSending;

	private int panelProtectButtonWidth = 90;

	private int popupOLEDTextSize;

	private bool onPositionSetting;

	public int PreScreenAssistancePosX;

	public int PreScreenAssistancePosY;

	public int PreOSDMemuPosX;

	public int PreOSDMemuPosY;

	public int PreRefreshRatePosX;

	public int PreRefreshRatePosY;

	public int PreAlarmClockPosX;

	public int PreAlarmClockPosY;

	public int PrePIPPosX;

	public int PrePIPPosY;

	private bool ecoModeVisible;

	private bool audioEnable;

	private int standardBtnHeight = 63;

	private bool hdrVisible;

	private bool pipEnabled = true;

	private bool pbpEnabled = true;

	private bool displayP3Enable;

	private bool adobeRGBEnable;

	private bool disableWithUser;

	private string crosshairBtnText = LanguageProvider.FindString(LanguageProvider.ResourceType.Start);

	private List<string> nightvisionList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Normal),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Strong),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Strongest),
		"A.I."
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

	private List<string> screenSize34List = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
		"4:3",
		"16:9",
		"21:9",
		"1:1"
	};

	private List<string> screenSizeList = new List<string> { "19\"", "24\"", "4:3", "16:9" };

	private Dictionary<string, int> AspectRatioDictionary = new Dictionary<string, int>
	{
		{ "4:3", 1 },
		{ "16:9", 0 }
	};

	private List<string> aspectRatioList = new List<string> { "4:3", "16:9" };

	private List<string> colorTemperatureList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.NormalColor),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Cool),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Warm),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Customization)
	};

	private List<string> osdShowLocList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop),
		LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom)
	};

	private List<string> pipShowLocList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop),
		LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom)
	};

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

	private List<string> minList;

	private List<string> secList;

	private ProfileInfo curProfile;

	private List<BaseRadioBtn> crosshairs;

	private List<string> pipSizeList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.SmallSize),
		LanguageProvider.FindString(LanguageProvider.ResourceType.MediumSize),
		LanguageProvider.FindString(LanguageProvider.ResourceType.LargeSize)
	};

	private List<string> pbpModeList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Mode1),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Mode2)
	};

	private List<string> displayHDRList = new List<string>
	{
		"True Black 400",
		LanguageProvider.FindString(LanguageProvider.ResourceType.Peak1000Nits)
	};

	private List<string> pixelShiftList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Slow),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Normal),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Fast)
	};

	private List<string> startingInList = new List<string> { "50 Sec", "100 Sec" };

	private List<string> timeRequiredList = new List<string> { "120 Sec", "240 Sec" };

	private List<string> reducingLevelList = new List<string> { "1", "2", "3", "4", "5", "6", "7" };

	private List<string> multilogodetectionreducingLevelList = new List<string> { "1", "2" };

	private List<string> taskbardetectionreducingLevelList = new List<string> { "1", "2", "3" };

	private List<string> protectnoticelist = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Usage24)
	};

	private MonitorCtrlUnit monitorCtrlUnit;

	private ProfileConverter pConvert;

	private int BaseColorValue = 1000;

	private int BaseTimerValue = 100;

	private int ModeCount = 8;

	private int GamingModeCount = 4;

	private bool IsApplying;

	private DeviceCoordinator deviceCoordinator;

	private PageUnit pageUnit;

	private OSDCoordinator osdCoordinator;

	private ChangeCmdType CurCmdsType;

	private CMDs CurCmds;

	private object CMDlock = new object();

	private ChangeCmdType RemoteCmdsType;

	private CMDs RemoteCmds;

	private object RemoteCMDlock = new object();

	private MonitorDetector monitorDetector;

	private object preCMDLock = new object();

	private CMDs preCMD;

	private object preRemoteCMDLock = new object();

	private CMDs preRemoteCMD;

	private UACUtility uacUtility;

	private MicroKeyUnit microKeyUnit;

	private int modeMaxNumber;

	private int HDMI1Mask = 1;

	private int HDMI2Mask = 2;

	private int DPMask = 4;

	private int TypeCMask = 8;

	private int tempKVMTypeB;

	private int tempKVMTypeC;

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

	public List<ItemSettingInfo> LongCMDInputSourceList
	{
		get
		{
			return longCMDInputSourceList;
		}
		set
		{
			longCMDInputSourceList = value;
			OnPropertyChanged("LongCMDInputSourceList");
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

	public List<BaseSetting> LongCMDLocList
	{
		get
		{
			return longCMDLocList;
		}
		set
		{
			longCMDLocList = value;
			OnPropertyChanged("LongCMDLocList");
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

	public List<string> AutoDIMControlStartingSpeed
	{
		get
		{
			return autoDIMControlStartingSpeed;
		}
		set
		{
			autoDIMControlStartingSpeed = value;
			OnPropertyChanged("AutoDIMControlStartingSpeed");
		}
	}

	public List<string> AutoDIMControlReducingLevel
	{
		get
		{
			return autoDIMControlReducingLevel;
		}
		set
		{
			autoDIMControlReducingLevel = value;
			OnPropertyChanged("AutoDIMControlReducingLevel");
		}
	}

	public List<PIPOptionsInfo> PXPList
	{
		get
		{
			return pxpList;
		}
		set
		{
			pxpList = value;
			OnPropertyChanged("PXPList");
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

	public bool CrosshairPositionVisible
	{
		get
		{
			return crosshairPositionVisible;
		}
		set
		{
			crosshairPositionVisible = value;
			OnPropertyChanged("CrosshairPositionVisible");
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

	public bool GFWarp2
	{
		get
		{
			return gfWarp2;
		}
		set
		{
			gfWarp2 = value;
			OnPropertyChanged("GFWarp2");
		}
	}

	public bool GFWarp3
	{
		get
		{
			return gfWarp3;
		}
		set
		{
			gfWarp3 = value;
			OnPropertyChanged("GFWarp3");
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

	public bool OLEDWarp
	{
		get
		{
			return oledWarp;
		}
		set
		{
			oledWarp = value;
			OnPropertyChanged("OLEDWarp");
		}
	}

	public bool OLEDWarp2
	{
		get
		{
			return oledWarp2;
		}
		set
		{
			oledWarp2 = value;
			OnPropertyChanged("OLEDWarp2");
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

	public Visibility OLEDCareVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return oledCareVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			oledCareVisible = value;
			OnPropertyChanged("OLEDCareVisible");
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

	public List<BaseSetting> PowerButtonList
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

	public List<BaseRadioBtn> KVMSettingList
	{
		get
		{
			return kvmSettingList;
		}
		set
		{
			OnPropertyChanged("KVMSettingList");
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

	public List<ItemSettingInfo> BrightnessControl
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

	public List<string> AutoBrightnessList
	{
		get
		{
			return autobrightnessList;
		}
		set
		{
			autobrightnessList = value;
			OnPropertyChanged("AutoBrightnessList");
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

	public bool SRGBBtnEnabled
	{
		get
		{
			return sRGBBtnEnabled;
		}
		set
		{
			sRGBBtnEnabled = value;
			OnPropertyChanged("SRGBBtnEnabled");
		}
	}

	public bool AdobeRGBBtnEnabled
	{
		get
		{
			return adodeRGBBtnEnabled;
		}
		set
		{
			adodeRGBBtnEnabled = value;
			OnPropertyChanged("AdobeRGBBtnEnabled");
		}
	}

	public bool DisplayP3BtnEnabled
	{
		get
		{
			return displayP3BtnEnabled;
		}
		set
		{
			displayP3BtnEnabled = value;
			OnPropertyChanged("DisplayP3BtnEnabled");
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

	public bool OnPopupCtrlCommandSending
	{
		get
		{
			return onPopupCtrlCommandSending;
		}
		set
		{
			onPopupCtrlCommandSending = value;
			OnPropertyChanged("OnPopupCtrlCommandSending");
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

	public bool OnPositionSetting
	{
		get
		{
			return onPositionSetting;
		}
		set
		{
			onPositionSetting = value;
			OnPropertyChanged("OnPositionSetting");
		}
	}

	public bool ScreenAssistancePosEnable => monitorCtrlUnit.IsCustomPositionSupport((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), CommandType.ScreenAssistancePosition);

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

	public int ScreenAssistancePosX
	{
		get
		{
			return monitorCtrlUnit.GetIconPosX(CurProfile, CommandType.ScreenAssistancePosition);
		}
		set
		{
			monitorCtrlUnit.SetIconPosX(CurProfile, CommandType.ScreenAssistancePosition, value);
			CurProfile.Gaming.ScreenAssistancePX = value;
			OnPropertyChanged("ScreenAssistancePosX");
		}
	}

	public int ScreenAssistancePosY
	{
		get
		{
			return monitorCtrlUnit.GetIconPosY(CurProfile, CommandType.ScreenAssistancePosition);
		}
		set
		{
			monitorCtrlUnit.SetIconPosY(CurProfile, CommandType.ScreenAssistancePosition, value);
			CurProfile.Gaming.ScreenAssistancePY = value;
			OnPropertyChanged("ScreenAssistancePosY");
		}
	}

	public bool OSDMemuPosEnable => monitorCtrlUnit.IsCustomPositionSupport((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), CommandType.OSDPosition);

	public int OSDMemuPosXMax => monitorCtrlUnit.IconPosXMaximum(CommandType.OSDPosition, 0);

	public int OSDMemuPosYMax => monitorCtrlUnit.IconPosYMaximum(CommandType.OSDPosition, 0);

	public int OSDMemuPosX
	{
		get
		{
			return monitorCtrlUnit.GetIconPosX(CurProfile, CommandType.OSDPosition);
		}
		set
		{
			monitorCtrlUnit.SetIconPosX(CurProfile, CommandType.OSDPosition, value);
			CurProfile.Global.OSDPositionX = value;
			OnPropertyChanged("OSDMemuPosX");
		}
	}

	public int OSDMemuPosY
	{
		get
		{
			return monitorCtrlUnit.GetIconPosY(CurProfile, CommandType.OSDPosition);
		}
		set
		{
			monitorCtrlUnit.SetIconPosY(CurProfile, CommandType.OSDPosition, value);
			CurProfile.Global.OSDPositionY = value;
			OnPropertyChanged("OSDMemuPosY");
		}
	}

	public bool RefreshRatePosEnable => monitorCtrlUnit.IsCustomPositionSupport((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), CommandType.RefreshRateCustomPosition);

	public int RefreshRatePosXMax => monitorCtrlUnit.IconPosXMaximum(CommandType.RefreshRateCustomPosition, 0);

	public int RefreshRatePosYMax => monitorCtrlUnit.IconPosYMaximum(CommandType.RefreshRateCustomPosition, 0);

	public int RefreshRatePosX
	{
		get
		{
			return monitorCtrlUnit.GetIconPosX(CurProfile, CommandType.RefreshRateCustomPosition);
		}
		set
		{
			monitorCtrlUnit.SetIconPosX(CurProfile, CommandType.RefreshRateCustomPosition, value);
			CurProfile.Gaming.RefreshRatePX = value;
			OnPropertyChanged("RefreshRatePosX");
		}
	}

	public int RefreshRatePosY
	{
		get
		{
			return monitorCtrlUnit.GetIconPosY(CurProfile, CommandType.RefreshRateCustomPosition);
		}
		set
		{
			monitorCtrlUnit.SetIconPosY(CurProfile, CommandType.RefreshRateCustomPosition, value);
			CurProfile.Gaming.RefreshRatePY = value;
			OnPropertyChanged("RefreshRatePosY");
		}
	}

	public bool AlarmClockPosEnable => monitorCtrlUnit.IsCustomPositionSupport((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), CommandType.AlarmClockCustomPosition);

	public int AlarmClockPosXMax => monitorCtrlUnit.IconPosXMaximum(CommandType.AlarmClockCustomPosition, 0);

	public int AlarmClockPosYMax => monitorCtrlUnit.IconPosYMaximum(CommandType.AlarmClockCustomPosition, 0);

	public int AlarmClockPosX
	{
		get
		{
			return monitorCtrlUnit.GetIconPosX(CurProfile, CommandType.AlarmClockCustomPosition);
		}
		set
		{
			monitorCtrlUnit.SetIconPosX(CurProfile, CommandType.AlarmClockCustomPosition, value);
			CurProfile.Gaming.AlarmClockPX = value;
			OnPropertyChanged("AlarmClockPosX");
		}
	}

	public int AlarmClockPosY
	{
		get
		{
			return monitorCtrlUnit.GetIconPosY(CurProfile, CommandType.AlarmClockCustomPosition);
		}
		set
		{
			monitorCtrlUnit.SetIconPosY(CurProfile, CommandType.AlarmClockCustomPosition, value);
			CurProfile.Gaming.AlarmClockPY = value;
			OnPropertyChanged("AlarmClockPosY");
		}
	}

	public bool PIPPosEnable => monitorCtrlUnit.IsCustomPositionSupport((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), CommandType.PIPCustomPosition);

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

	public int PIPPosX
	{
		get
		{
			return monitorCtrlUnit.GetIconPosX(CurProfile, CommandType.PIPCustomPosition);
		}
		set
		{
			monitorCtrlUnit.SetIconPosX(CurProfile, CommandType.PIPCustomPosition, value);
			CurProfile.PIPPBP.PIPPX = value;
			OnPropertyChanged("PIPPosX");
		}
	}

	public int PIPPosY
	{
		get
		{
			return monitorCtrlUnit.GetIconPosY(CurProfile, CommandType.PIPCustomPosition);
		}
		set
		{
			monitorCtrlUnit.SetIconPosY(CurProfile, CommandType.PIPCustomPosition, value);
			CurProfile.PIPPBP.PIPPY = value;
			OnPropertyChanged("PIPPosY");
		}
	}

	public bool ECOModeVisible
	{
		get
		{
			return ecoModeVisible;
		}
		set
		{
			ecoModeVisible = value;
			OnPropertyChanged("ECOModeVisible");
		}
	}

	public bool AudioEnable
	{
		get
		{
			return audioEnable;
		}
		set
		{
			audioEnable = value;
			OnPropertyChanged("AudioEnable");
		}
	}

	public int StandardBtnHeight
	{
		get
		{
			return standardBtnHeight;
		}
		set
		{
			standardBtnHeight = value;
			OnPropertyChanged("StandardBtnHeight");
		}
	}

	public bool HDRVisible
	{
		get
		{
			return hdrVisible;
		}
		set
		{
			hdrVisible = value;
			OnPropertyChanged("HDRVisible");
		}
	}

	public bool PIPEnabled
	{
		get
		{
			return pipEnabled;
		}
		set
		{
			pipEnabled = value;
			OnPropertyChanged("PIPEnabled");
		}
	}

	public bool PBPEnabled
	{
		get
		{
			return pbpEnabled;
		}
		set
		{
			pbpEnabled = value;
			OnPropertyChanged("PBPEnabled");
		}
	}

	public bool FreeSyncEnabled
	{
		get
		{
			return monitorCtrlUnit.GetFreeSyncEnabled();
		}
		set
		{
			monitorCtrlUnit.SetFreeSyncEnabled(value);
			OnPropertyChanged("FreeSyncEnabled");
		}
	}

	public bool DisplayP3Enable
	{
		get
		{
			return displayP3Enable;
		}
		set
		{
			displayP3Enable = value;
			OnPropertyChanged("DisplayP3Enable");
		}
	}

	public bool AdobeRGBEnable
	{
		get
		{
			return adobeRGBEnable;
		}
		set
		{
			adobeRGBEnable = value;
			OnPropertyChanged("AdobeRGBEnable");
		}
	}

	public bool DisableWithUser
	{
		get
		{
			return disableWithUser;
		}
		set
		{
			disableWithUser = value;
			OnPropertyChanged("DisableWithUser");
		}
	}

	public string CrosshairBtnText
	{
		get
		{
			return crosshairBtnText;
		}
		set
		{
			crosshairBtnText = value;
			OnPropertyChanged("CrosshairBtnText");
		}
	}

	public List<string> NightvisionList => nightvisionList;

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

	public List<string> AspectRatioList
	{
		get
		{
			return aspectRatioList;
		}
		set
		{
			aspectRatioList = value;
			OnPropertyChanged("AspectRatioList");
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

	public List<BaseRadioBtn> Crosshairs
	{
		get
		{
			return crosshairs;
		}
		set
		{
			crosshairs = value;
			OnPropertyChanged("Crosshairs");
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

	public List<string> PixelShiftList
	{
		get
		{
			return pixelShiftList;
		}
		set
		{
			pixelShiftList = value;
			OnPropertyChanged("PixelShiftList");
		}
	}

	public List<string> StartingInList
	{
		get
		{
			return startingInList;
		}
		set
		{
			startingInList = value;
			OnPropertyChanged("StartingInList");
		}
	}

	public List<string> TimeRequiredList
	{
		get
		{
			return timeRequiredList;
		}
		set
		{
			timeRequiredList = value;
			OnPropertyChanged("TimeRequiredList");
		}
	}

	public List<string> ReducingLevelList
	{
		get
		{
			return reducingLevelList;
		}
		set
		{
			reducingLevelList = value;
			OnPropertyChanged("ReducingLevelList");
		}
	}

	public List<string> MultiLogoDetectionReducingLevelList
	{
		get
		{
			return multilogodetectionreducingLevelList;
		}
		set
		{
			multilogodetectionreducingLevelList = value;
			OnPropertyChanged("MultiLogoDetectionReducingLevelList");
		}
	}

	public List<string> TaskbarDetectionReducingLevelList
	{
		get
		{
			return taskbardetectionreducingLevelList;
		}
		set
		{
			taskbardetectionreducingLevelList = value;
			OnPropertyChanged("TaskbarDetectionReducingLevelList");
		}
	}

	public List<string> ProtectNoticeList
	{
		get
		{
			return protectnoticelist;
		}
		set
		{
			protectnoticelist = value;
			OnPropertyChanged("ProtectNoticeList");
		}
	}

	public event EventHandler OnApplySettingDone;

	public event EventHandler OnGetMonitorStatus;

	public event EventHandler OnOneSettingDone;

	public event EventHandler OnHotkeySwitchMode;

	public event EventHandler OnHotkeyCrosshair;

	public event EventHandler OnCheckMonitorStatus;

	public event EventHandler OnCheckInputSource;

	public event EventHandler OnSendAdaptiveSync;

	public event EventHandler OnCheckFreeSycnStatus;

	public event EventHandler OnRemoteApplySettingDone;

	public event EventHandler OnRemoteCheckMonitorStatus;

	public event EventHandler OnRemoteCheckInputSource;

	public event EventHandler OnRemoteSendAdaptiveSync;

	public event EventHandler OnRemoteCheckFreeSyncStatus;

	public event EventHandler OnCommandSent;

	public event EventHandler OnDisplayFrequencyChange;

	public event EventHandler OnAfterCheckingProfileSetting;

	public event EventHandler OnAfterCheckingCommandSetting;

	public event EventHandler OnRemoteAfterCheckingProfileSetting;

	public event EventHandler OnRemoteAfterCheckingCommandSetting;

	public event EventHandler OnHotkeyChangeOSDFunction;

	public event EventHandler OnHotkeyCheckOSDFunction;

	public event EventHandler OnECOModeChangeSetting;

	public event EventHandler OnSystemSettingChange;

	public event EventHandler OnHotkeyChangeOptixScopeStatus;

	public event EventHandler OnOSDFunctionUpdateStatus;

	public event EventHandler OnClosePBPModeCustomziePanel;

	public event dlg_OneKeyChecking OnOneKeyChecking;

	public event Remote_OnRemote OnRemote;

	public event dlg_OnHotkeySendCMD OnHotkeySendCMD;

	public event dlg_CheckHDRStatus OnCheckHDRStatus;

	public event dlg_CheckSettingCMDBehavior OnCheckSettingCMDBehavior;

	public event dlg_SystemSettingCheckDone OnSystemSettingCheckDone;

	public event dlg_CheckDisplaySettingCMDBehavior OnCheckDisplaySettingDone;

	public event dlg_OnDeviceDetect OnDeviceDetect;

	public event EventHandler OnMacrokeySendCMD;

	public event dlg_SetLongCMD OnSetLongCMD;

	public event dlg_OnHotkeyReceived_LongCMD OnHotkeyReceived_LongCMD;

	public event dlg_AICrosshair OnMicroKeySendAICrosshair;

	public event dlg_OptixScopeLongCMD OnMicroKeySendOptixScopeLongCMD;

	public event dlg_RemoteLongCMD OnRemoteLongCMD;

	public event dlg_OnMacroSendLongCMD OnMacroSendLongCMD;

	public event EventHandler OnSetPIPPBPWithHDR;

	public event EventHandler OnSetPIPPBPWithWrongMode;

	public event PropertyChangedEventHandler PropertyChanged;

	public PageCtrlViewModel()
	{
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f68: Expected O, but got Unknown
		//IL_0f63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6d: Expected O, but got Unknown
		//IL_0f8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f98: Expected O, but got Unknown
		//IL_0f93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9d: Expected O, but got Unknown
		//IL_0fbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc8: Expected O, but got Unknown
		//IL_0fc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcd: Expected O, but got Unknown
		//IL_0fee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff8: Expected O, but got Unknown
		//IL_0ff3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffd: Expected O, but got Unknown
		//IL_101e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1028: Expected O, but got Unknown
		//IL_1023: Unknown result type (might be due to invalid IL or missing references)
		//IL_102d: Expected O, but got Unknown
		//IL_104e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1058: Expected O, but got Unknown
		//IL_1053: Unknown result type (might be due to invalid IL or missing references)
		//IL_105d: Expected O, but got Unknown
		//IL_107e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1088: Expected O, but got Unknown
		//IL_1083: Unknown result type (might be due to invalid IL or missing references)
		//IL_108d: Expected O, but got Unknown
		//IL_10ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b8: Expected O, but got Unknown
		//IL_10b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bd: Expected O, but got Unknown
		//IL_10de: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e8: Expected O, but got Unknown
		//IL_10e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ed: Expected O, but got Unknown
		//IL_110e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1118: Expected O, but got Unknown
		//IL_1113: Unknown result type (might be due to invalid IL or missing references)
		//IL_111d: Expected O, but got Unknown
		//IL_113e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1148: Expected O, but got Unknown
		//IL_1143: Unknown result type (might be due to invalid IL or missing references)
		//IL_114d: Expected O, but got Unknown
		//IL_116e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1178: Expected O, but got Unknown
		//IL_1173: Unknown result type (might be due to invalid IL or missing references)
		//IL_117d: Expected O, but got Unknown
		deviceCoordinator = DeviceCoordinator.GetInstance();
		monitorDetector = MonitorDetector.GetInstance();
		uacUtility = UACUtility.GetInstance();
		microKeyUnit = MicroKeyUnit.GetInstance();
	}

	public void Init()
	{
		monitorCtrlUnit = MonitorCtrlUnit.GetInstance();
		monitorCtrlUnit.OnApplySettingDone += monitorCtrlUnit_OnApplySettingDone;
		monitorCtrlUnit.OnOneSettingDone += monitorCtrlUnit_OnOneSettingDone;
		monitorCtrlUnit.OnCheckMonitorStatus += monitorCtrlUnit_OnCheckMonitorStatus;
		monitorCtrlUnit.OnCheckInputSource += monitorCtrlUnit_OnCheckInputSource;
		monitorCtrlUnit.OnSendAdaptiveSync += monitorCtrlUnit_OnSendAdaptiveSync;
		monitorCtrlUnit.OnCheckFreeSyncStatus += monitorCtrlUnit_OnCheckFreeSyncStatus;
		monitorCtrlUnit.OnRemoteApplySettingDone += monitorCtrlUnit_OnRemoteApplySettingDone;
		monitorCtrlUnit.OnRemoteCheckInputSource += monitorCtrlUnit_OnRemoteCheckInputSource;
		monitorCtrlUnit.OnRemoteCheckMonitorStatus += monitorCtrlUnit_OnRemoteCheckMonitorStatus;
		monitorCtrlUnit.OnRemoteSendAdaptiveSync += monitorCtrlUnit_OnRemoteSendAdaptiveSync;
		monitorCtrlUnit.OnRemoteCheckFreeSyncStatus += monitorCtrlUnit_OnRemoteCheckFreeSyncStatus;
		monitorCtrlUnit.OnRemote += monitorCtrlUnit_OnRemote;
		monitorCtrlUnit.OnCommandSent += monitorCtrlUnit_OnCommandSent;
		monitorCtrlUnit.OnAfterCheckingCommandSetting += monitorCtrlUnit_OnAfterCheckingCommandSetting;
		monitorCtrlUnit.OnAfterCheckingProfileSetting += monitorCtrlUnit_OnAfterCheckingProfileSetting;
		monitorCtrlUnit.OnRemoteAfterCheckingCommandSetting += monitorCtrlUnit_OnRemoteAfterCheckingCommandSetting;
		monitorCtrlUnit.OnRemoteAfterCheckingProfileSetting += monitorCtrlUnit_OnRemoteAfterCheckingProfileSetting;
		monitorCtrlUnit.OnCheckAudioDipslayStatus += monitorCtrlUnit_OnCheckAudioDipslayStatus;
		monitorCtrlUnit.OnMacroKeySetPIPPBPMode += MonitorCtrlUnit_OnMacroKeySetPIPPBPMode;
		monitorCtrlUnit.OnOneKeyChecking += MonitorCtrlUnit_OnOneKeyChecking;
		monitorCtrlUnit.OnHotkeySendCMD += MonitorCtrlUnit_OnHotkeySendCMD;
		monitorCtrlUnit.OnGetOSDFunctionStatus += MonitorCtrlUnit_OnGetOSDFunctionStatus;
		monitorCtrlUnit.OnHotkeyChangeOSDFunction += MonitorCtrlUnit_OnHotkeyChangeOSDFunction;
		monitorCtrlUnit.OnECOModeChangeSetting += MonitorCtrlUnit_OnECOModeChangeSetting;
		monitorCtrlUnit.OnSystemSettingChange += MonitorCtrlUnit_OnSystemSettingChange;
		if (CurProfile.FileName.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Standard)))
		{
			monitorCtrlUnit.OnHotkeySwitchMode += monitorCtrlUnit_OnHotkeySwitchMode;
		}
		monitorCtrlUnit.OnHotkeyCrosshair += monitorCtrlUnit_OnHotkeyCrosshair;
		monitorCtrlUnit.OnDisplayFrequencyChange += monitorCtrlUnit_OnDisplayFrequencyChange;
		monitorCtrlUnit.OnCheckHDRStatus += MonitorCtrlUnit_OnCheckHDRStatus;
		monitorCtrlUnit.OnSettingCMDWithOSDBehavior += MonitorCtrlUnit_OnSettingCMDWithOSDBehavior;
		monitorCtrlUnit.OnClosePBPModeCustomziePanel += MonitorCtrlUnit_OnClosePBPModeCustomziePanel;
		monitorCtrlUnit.OnSystemSettingChecked += MonitorCtrlUnit_OnSystemSettingChecked;
		monitorCtrlUnit.OnDelayCMDChecked += MonitorCtrlUnit_OnDelayCMDChecked;
		monitorCtrlUnit.OnCheckDisplaySettingStatus += MonitorCtrlUnit_OnCheckDisplaySettingStatus;
		monitorCtrlUnit.OnSetLongCMD += MonitorCtrlUnit_OnSetLongCMD;
		monitorCtrlUnit.OnHotkeyReceived_LongCMD += MonitorCtrlUnit_OnHotkeyReceived_LongCMD;
		monitorCtrlUnit.OnMicroKeySendAICrosshair += MonitorCtrlUnit_OnMicroKeySendAICrosshair;
		monitorCtrlUnit.OnLongCMDReceiveRemote += MonitorCtrlUnit_OnLongCMDReceiveRemote;
		monitorCtrlUnit.OnLongCMDSendMacroInputSource += MonitorCtrlUnit_OnLongCMDSendMacroInputSource;
		monitorCtrlUnit.InitModeConverter();
		pConvert = ProfileConverter.GetInstance();
		pConvert.OnConvertDone += pConvert_OnConvertDone;
		monitorDetector.OnDetected += MonitorDetector_OnDetected;
		pageUnit = PageUnit.GetInstance();
		osdCoordinator = OSDCoordinator.GetInstance();
		UpdateUI();
		microKeyUnit.RemoveKeyFunction(this);
		microKeyUnit.AddKeyFunction(this);
	}

	private void MonitorCtrlUnit_OnLongCMDSendMacroInputSource(MicroKeyUnit.FuncActive CMDType, int CMDValue)
	{
		if (CMDType == MicroKeyUnit.FuncActive.InputSource && this.OnMacroSendLongCMD != null)
		{
			this.OnMacroSendLongCMD((int)CurProfile.Global.InputSource.CmdType, CMDValue);
		}
	}

	private void MonitorCtrlUnit_OnLongCMDReceiveRemote(int CMDType, int CMDValue)
	{
		if (this.OnRemoteLongCMD != null)
		{
			this.OnRemoteLongCMD(CMDType, CMDValue);
		}
	}

	private void MonitorCtrlUnit_OnMicroKeySendAICrosshair(int icon, int color, int size)
	{
		if (this.OnMicroKeySendAICrosshair != null)
		{
			this.OnMicroKeySendAICrosshair(icon, color, size);
		}
	}

	private void MonitorCtrlUnit_OnHotkeyReceived_LongCMD(HotkeyUnit.HotkeyFunction hotkeyType)
	{
		if (this.OnHotkeyReceived_LongCMD != null)
		{
			this.OnHotkeyReceived_LongCMD(hotkeyType);
		}
	}

	private void MonitorCtrlUnit_OnSetLongCMD(byte[] buff, byte[] Getbuff, byte[] Behbuff, int HDRStatus)
	{
		if (this.OnSetLongCMD != null)
		{
			this.OnSetLongCMD(Getbuff, Behbuff, HDRStatus);
		}
	}

	private void MonitorCtrlUnit_OnCheckDisplaySettingStatus(List<BaseCmd> cmds)
	{
		if (cmds == null || cmds.Count <= 0)
		{
			return;
		}
		foreach (BaseCmd cmd in cmds)
		{
			UpdateBehavior(cmd.CmdType, cmd.CmdValue);
		}
	}

	private void MonitorCtrlUnit_OnDelayCMDChecked(List<BaseCmd> cmdResult)
	{
		if (cmdResult != null && cmdResult.Count > 0)
		{
			UpdateBehavior(cmdResult.First().CmdType, cmdResult.First().CmdValue);
		}
		if (this.OnAfterCheckingCommandSetting != null)
		{
			this.OnAfterCheckingCommandSetting(null, null);
		}
	}

	private void MonitorCtrlUnit_OnSystemSettingChecked(List<BaseCmd> cmdResult)
	{
		if (cmdResult != null && cmdResult.Count > 0)
		{
			CommandType cmdType = cmdResult.First().CmdType;
			if (cmdType == CommandType.InputSource)
			{
				UpdateSendingCmds(cmdType, cmdResult.First().CmdValue, CurProfile);
			}
		}
		if (this.OnSystemSettingCheckDone != null)
		{
			this.OnSystemSettingCheckDone();
		}
	}

	private void MonitorCtrlUnit_OnClosePBPModeCustomziePanel(object sender, EventArgs e)
	{
		if (this.OnClosePBPModeCustomziePanel != null)
		{
			this.OnClosePBPModeCustomziePanel(null, null);
		}
	}

	private void MonitorCtrlUnit_OnSettingCMDWithOSDBehavior(BaseCmd cmd)
	{
		if (this.OnCheckSettingCMDBehavior != null)
		{
			this.OnCheckSettingCMDBehavior(cmd);
		}
	}

	private void MonitorCtrlUnit_OnCheckHDRStatus(List<BaseCmd> cmds)
	{
		if (this.OnCheckHDRStatus != null)
		{
			this.OnCheckHDRStatus(cmds);
		}
	}

	private void MonitorCtrlUnit_OnSystemSettingChange(object sender, EventArgs e)
	{
		if (this.OnSystemSettingChange != null)
		{
			this.OnSystemSettingChange(sender, e);
		}
	}

	public void RemoveEvent()
	{
		try
		{
			monitorCtrlUnit.OnApplySettingDone -= monitorCtrlUnit_OnApplySettingDone;
			monitorCtrlUnit.OnOneSettingDone -= monitorCtrlUnit_OnOneSettingDone;
			monitorCtrlUnit.OnCheckMonitorStatus -= monitorCtrlUnit_OnCheckMonitorStatus;
			monitorCtrlUnit.OnCheckInputSource -= monitorCtrlUnit_OnCheckInputSource;
			monitorCtrlUnit.OnSendAdaptiveSync -= monitorCtrlUnit_OnSendAdaptiveSync;
			monitorCtrlUnit.OnCheckFreeSyncStatus -= monitorCtrlUnit_OnCheckFreeSyncStatus;
			monitorCtrlUnit.OnRemoteApplySettingDone -= monitorCtrlUnit_OnRemoteApplySettingDone;
			monitorCtrlUnit.OnRemoteCheckInputSource -= monitorCtrlUnit_OnRemoteCheckInputSource;
			monitorCtrlUnit.OnRemoteCheckMonitorStatus -= monitorCtrlUnit_OnRemoteCheckMonitorStatus;
			monitorCtrlUnit.OnRemoteSendAdaptiveSync -= monitorCtrlUnit_OnRemoteSendAdaptiveSync;
			monitorCtrlUnit.OnRemoteCheckFreeSyncStatus -= monitorCtrlUnit_OnRemoteCheckFreeSyncStatus;
			monitorCtrlUnit.OnRemote -= monitorCtrlUnit_OnRemote;
			monitorCtrlUnit.OnCommandSent -= monitorCtrlUnit_OnCommandSent;
			monitorCtrlUnit.OnAfterCheckingCommandSetting -= monitorCtrlUnit_OnAfterCheckingCommandSetting;
			monitorCtrlUnit.OnAfterCheckingProfileSetting -= monitorCtrlUnit_OnAfterCheckingProfileSetting;
			monitorCtrlUnit.OnRemoteAfterCheckingCommandSetting -= monitorCtrlUnit_OnRemoteAfterCheckingCommandSetting;
			monitorCtrlUnit.OnRemoteAfterCheckingProfileSetting -= monitorCtrlUnit_OnRemoteAfterCheckingProfileSetting;
			monitorCtrlUnit.OnCheckAudioDipslayStatus -= monitorCtrlUnit_OnCheckAudioDipslayStatus;
			monitorCtrlUnit.OnMacroKeySetPIPPBPMode -= MonitorCtrlUnit_OnMacroKeySetPIPPBPMode;
			monitorCtrlUnit.OnOneKeyChecking -= MonitorCtrlUnit_OnOneKeyChecking;
			monitorCtrlUnit.OnHotkeySendCMD -= MonitorCtrlUnit_OnHotkeySendCMD;
			monitorCtrlUnit.OnGetOSDFunctionStatus -= MonitorCtrlUnit_OnGetOSDFunctionStatus;
			monitorCtrlUnit.OnHotkeyChangeOSDFunction -= MonitorCtrlUnit_OnHotkeyChangeOSDFunction;
			monitorCtrlUnit.OnECOModeChangeSetting -= MonitorCtrlUnit_OnECOModeChangeSetting;
			monitorCtrlUnit.OnSystemSettingChange -= MonitorCtrlUnit_OnSystemSettingChange;
			monitorCtrlUnit.OnCheckHDRStatus -= MonitorCtrlUnit_OnCheckHDRStatus;
			monitorCtrlUnit.OnSettingCMDWithOSDBehavior -= MonitorCtrlUnit_OnSettingCMDWithOSDBehavior;
			if (CurProfile.FileName.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Standard)))
			{
				monitorCtrlUnit.OnHotkeySwitchMode -= monitorCtrlUnit_OnHotkeySwitchMode;
			}
			monitorCtrlUnit.OnHotkeyCrosshair -= monitorCtrlUnit_OnHotkeyCrosshair;
			monitorCtrlUnit.OnDisplayFrequencyChange -= monitorCtrlUnit_OnDisplayFrequencyChange;
			pConvert.OnConvertDone -= pConvert_OnConvertDone;
			monitorDetector.OnDetected -= MonitorDetector_OnDetected;
		}
		catch
		{
		}
	}

	public MicroKeyUnit.FunctionType GetMicroKeyType()
	{
		return MicroKeyUnit.FunctionType.ProfileFunction;
	}

	public void onMicroKeyPressed(MicroKeyUnit.FuncActive act, int value)
	{
		if (GetSending())
		{
			return;
		}
		if (LongCMDFactory.IsSupportModel(GetCurentModel()))
		{
			switch (act)
			{
			case MicroKeyUnit.FuncActive.PIP:
				if (this.OnMacroSendLongCMD != null)
				{
					this.OnMacroSendLongCMD((int)CurProfile.PIPPBP.PIPSwitch.CmdType, 0);
				}
				break;
			case MicroKeyUnit.FuncActive.PBP:
				if (this.OnMacroSendLongCMD != null)
				{
					this.OnMacroSendLongCMD((int)CurProfile.PIPPBP.PBPSwitch.CmdType, 0);
				}
				break;
			}
			return;
		}
		CMDs cMDs = new CMDs();
		switch (act)
		{
		case MicroKeyUnit.FuncActive.KVM:
			if (this.OnMacrokeySendCMD != null)
			{
				this.OnMacrokeySendCMD(null, null);
			}
			CurProfile.Global.KVM.CmdValue = value;
			ChangePreCMD((int)CurProfile.Global.KVM.CmdType, CurProfile.Global.KVM.CmdValue);
			cMDs.SetCMDs(CurProfile.Global.KVM);
			ChangeCMD(cMDs, ChangeCmdType.Value);
			CheckFreeSyncStatus();
			break;
		case MicroKeyUnit.FuncActive.SoundTune:
		{
			PageFactory.ModeType type = CurProfile.Type;
			if ((uint)(type - 12) > 2u)
			{
				if (this.OnMacrokeySendCMD != null)
				{
					this.OnMacrokeySendCMD(null, null);
				}
				if (CurProfile.Global.SoundTune.CmdValue == 1)
				{
					CurProfile.Global.SoundTune.CmdValue = 0;
				}
				else
				{
					CurProfile.Global.SoundTune.CmdValue = 1;
				}
				ChangePreCMD((int)CurProfile.Global.SoundTune.CmdType, CurProfile.Global.SoundTune.CmdValue);
				cMDs.SetCMDs(CurProfile.Global.SoundTune);
				ChangeCMD(cMDs, ChangeCmdType.Value);
				CheckFreeSyncStatus();
			}
			break;
		}
		case MicroKeyUnit.FuncActive.AutoBrightnessControl:
		{
			PageFactory.ModeType type = CurProfile.Type;
			if ((uint)(type - 12) > 2u)
			{
				if (this.OnMacrokeySendCMD != null)
				{
					this.OnMacrokeySendCMD(null, null);
				}
				CurProfile.Global.AutoBrightnessControl.CmdValue = value;
				ChangePreCMD((int)CurProfile.Global.AutoBrightnessControl.CmdType, CurProfile.Global.AutoBrightnessControl.CmdValue);
				cMDs.SetCMDs(CurProfile.Global.AutoBrightnessControl);
				ChangeCMD(cMDs, ChangeCmdType.Value);
				CheckFreeSyncStatus();
			}
			break;
		}
		case MicroKeyUnit.FuncActive.AmbientRGBLight:
		{
			PageFactory.ModeType type = CurProfile.Type;
			if ((uint)(type - 12) > 2u)
			{
				if (this.OnMacrokeySendCMD != null)
				{
					this.OnMacrokeySendCMD(null, null);
				}
				if (CurProfile.Global.AmbientRGBLight.CmdValue == 1)
				{
					CurProfile.Global.AmbientRGBLight.CmdValue = 0;
				}
				else
				{
					CurProfile.Global.AmbientRGBLight.CmdValue = 1;
				}
				ChangePreCMD((int)CurProfile.Global.AmbientRGBLight.CmdType, CurProfile.Global.AmbientRGBLight.CmdValue);
				cMDs.SetCMDs(CurProfile.Global.AmbientRGBLight);
				ChangeCMD(cMDs, ChangeCmdType.Value);
				CheckFreeSyncStatus();
			}
			break;
		}
		case MicroKeyUnit.FuncActive.OptixScope:
			if (this.OnMacrokeySendCMD != null)
			{
				this.OnMacrokeySendCMD(null, null);
			}
			ChangeOptixScopeStatus();
			break;
		case MicroKeyUnit.FuncActive.PIP:
		case MicroKeyUnit.FuncActive.PBP:
			if (this.OnMacrokeySendCMD != null)
			{
				this.OnMacrokeySendCMD(null, null);
			}
			if (CurProfile.PIPPBP.PIPPBPOff.CmdValue > 0)
			{
				ClosePIPPBP();
				break;
			}
			switch (act)
			{
			case MicroKeyUnit.FuncActive.PIP:
				CurProfile.PIPPBP.PIPPBPOff.CmdValue = 1;
				break;
			case MicroKeyUnit.FuncActive.PBP:
				CurProfile.PIPPBP.PIPPBPOff.CmdValue = 2;
				break;
			}
			StartPIPPBP();
			break;
		case MicroKeyUnit.FuncActive.InputSource:
		case MicroKeyUnit.FuncActive.AmbientLight:
		case MicroKeyUnit.FuncActive.SmartProfile:
		case MicroKeyUnit.FuncActive.RefreshRate:
		case MicroKeyUnit.FuncActive.SmartCrosshair:
			break;
		}
	}

	public void onMultiKeyValueFunctionAct(MicroKeyUnit.FuncActive act, List<int> value)
	{
		if (act != MicroKeyUnit.FuncActive.OptixScope)
		{
			return;
		}
		if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel()))
		{
			if (this.OnMicroKeySendOptixScopeLongCMD != null)
			{
				this.OnMicroKeySendOptixScopeLongCMD(value[0], value[1]);
			}
			return;
		}
		if (this.OnMacrokeySendCMD != null)
		{
			this.OnMacrokeySendCMD(null, null);
		}
		if (CurProfile.Gaming.OptixScope.CmdValue == 0)
		{
			CurProfile.Gaming.OptixScopeSize.CmdValue = value[0];
			CurProfile.Gaming.OptixScopeRatio.CmdValue = value[1];
		}
		ChangeOptixScopeStatus();
	}

	public List<string> GetKeySubValues(MicroKeyUnit.FuncActive act)
	{
		return act switch
		{
			MicroKeyUnit.FuncActive.KVM => USBTypeList, 
			MicroKeyUnit.FuncActive.AutoBrightnessControl => AutoBrightnessList, 
			_ => new List<string>(), 
		};
	}

	private void MonitorCtrlUnit_OnECOModeChangeSetting(object sender, EventArgs e)
	{
		if (this.OnECOModeChangeSetting != null)
		{
			this.OnECOModeChangeSetting(null, null);
		}
	}

	private void MonitorCtrlUnit_OnHotkeyChangeOSDFunction(object sender, EventArgs e)
	{
		HotkeyUnit.HotkeyFunction hotkeyFunction = (HotkeyUnit.HotkeyFunction)sender;
		Console.WriteLine("Re Hotkey");
		switch (hotkeyFunction)
		{
		case HotkeyUnit.HotkeyFunction.GameTimerOn:
			if (this.OnHotkeyChangeOSDFunction != null)
			{
				this.OnHotkeyChangeOSDFunction(hotkeyFunction, null);
			}
			StartGameTimer();
			SettingSyncAlarmClock();
			break;
		case HotkeyUnit.HotkeyFunction.GameTimerOff:
			if (this.OnHotkeyChangeOSDFunction != null)
			{
				this.OnHotkeyChangeOSDFunction(hotkeyFunction, null);
			}
			CloseGameTimer();
			SettingSyncAlarmClock();
			break;
		case HotkeyUnit.HotkeyFunction.SmartCrosshair:
			if (this.OnHotkeyChangeOSDFunction != null)
			{
				this.OnHotkeyChangeOSDFunction(hotkeyFunction, null);
			}
			ChangeCrosshair();
			break;
		case HotkeyUnit.HotkeyFunction.OptixScope:
			if (this.OnHotkeyChangeOSDFunction != null)
			{
				this.OnHotkeyChangeOSDFunction(hotkeyFunction, null);
			}
			HotkeyChangeOptixScopeStatus();
			SettingSyncOptixScope();
			break;
		case HotkeyUnit.HotkeyFunction.OptixScopeRatio:
			if (this.OnHotkeyChangeOSDFunction != null)
			{
				this.OnHotkeyChangeOSDFunction(hotkeyFunction, null);
			}
			HotkeyChangeScopeRatioStatus(1);
			SettingSyncOptixScope();
			break;
		case HotkeyUnit.HotkeyFunction.OptixScopeSize:
			if (this.OnHotkeyChangeOSDFunction != null)
			{
				this.OnHotkeyChangeOSDFunction(hotkeyFunction, null);
			}
			HotkeyChangeScopeSizeStatus(1);
			SettingSyncOptixScope();
			break;
		case HotkeyUnit.HotkeyFunction.GamingMode:
		{
			if (this.OnHotkeyChangeOSDFunction != null)
			{
				this.OnHotkeyChangeOSDFunction(hotkeyFunction, null);
			}
			monitorCtrlUnit.ChangeHotkeyCmd(hotkeyFunction);
			CMDs cMDs = new CMDs();
			List<BaseCmd> list = new List<BaseCmd>();
			list.Add(CurProfile.Global.ECOMode);
			cMDs.SetCMDs(list);
			monitorCtrlUnit.CheckOSDFunctionStatus(cMDs, monitorCtrlUnit.GetMonitorIndex(), 0);
			break;
		}
		}
	}

	private void MonitorCtrlUnit_OnGetOSDFunctionStatus(List<BaseCmd> getCmdValues, int setValue)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		foreach (BaseCmd getCmdValue in getCmdValues)
		{
			if (getCmdValue.CmdType == CommandType.HDR)
			{
				CurProfile.HDRStatus.CmdValue = getCmdValue.CmdValue;
			}
			if (getCmdValue.CmdType == CommandType.ECOMode)
			{
				CurProfile.Global.ECOMode.CmdValue = getCmdValue.CmdValue;
			}
			if (getCmdValue.CmdType == CommandType.RefreshRateHz)
			{
				CurProfile.RefreshRateHz.CmdValue = getCmdValue.CmdValue;
			}
		}
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MPG341QR:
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
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
		{
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			if (CurProfile.HDRStatus.CmdValue == 1)
			{
				if (this.OnCommandSent != null)
				{
					this.OnCommandSent(null, null);
				}
				if (getCmdValues.Count <= 1)
				{
					break;
				}
				{
					foreach (BaseCmd getCmdValue2 in getCmdValues)
					{
						switch (getCmdValue2.CmdType)
						{
						case CommandType.OptixScopeRatio:
						case CommandType.HotkeyOptixScopeRatio:
							CurProfile.Gaming.OptixScopeRatio.CmdValue = getCmdValue2.CmdValue;
							if (this.OnOSDFunctionUpdateStatus != null)
							{
								this.OnOSDFunctionUpdateStatus(null, null);
							}
							if (this.OnAfterCheckingCommandSetting != null)
							{
								this.OnAfterCheckingCommandSetting(null, null);
							}
							break;
						case CommandType.OptixScopeSize:
						case CommandType.HotkeyOptixScopeSize:
							CurProfile.Gaming.OptixScopeSize.CmdValue = getCmdValue2.CmdValue;
							if (this.OnOSDFunctionUpdateStatus != null)
							{
								this.OnOSDFunctionUpdateStatus(null, null);
							}
							if (this.OnAfterCheckingCommandSetting != null)
							{
								this.OnAfterCheckingCommandSetting(null, null);
							}
							break;
						}
					}
					break;
				}
			}
			if (getCmdValues.Count <= 1)
			{
				break;
			}
			CMDs cMDs = new CMDs();
			{
				foreach (BaseCmd getCmdValue3 in getCmdValues)
				{
					switch (getCmdValue3.CmdType)
					{
					case CommandType.HotkeyOptixScope:
						if (getCmdValue3.CmdValue == 0)
						{
							CurProfile.Gaming.OptixScope.CmdValue = 1;
						}
						else
						{
							CurProfile.Gaming.OptixScope.CmdValue = 0;
						}
						CurProfile.Gaming.OptixScope.DelayTime = 0;
						list.Add(CurProfile.Gaming.OptixScope);
						cMDs.SetCMDs(list);
						monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
						SettingSyncOptixScope();
						UpdateBehavior(CommandType.OptixScope, CurProfile.Gaming.OptixScope.CmdValue);
						break;
					case CommandType.HotkeyOptixScopeRatio:
						if (setValue != 0)
						{
							if (getCmdValue3.CmdValue == RatioList.Count() - 1)
							{
								CurProfile.Gaming.OptixScopeRatio.CmdValue = 0;
							}
							else
							{
								if (getCmdValue3.CmdValue < 0)
								{
									getCmdValue3.CmdValue = 0;
								}
								CurProfile.Gaming.OptixScopeRatio.CmdValue = getCmdValue3.CmdValue + setValue;
							}
						}
						Console.WriteLine(CurProfile.FileName + " Hotkey ScopeRatio Get:" + getCmdValue3.CmdValue);
						CurProfile.Gaming.OptixScopeRatio.DelayTime = 0;
						list.Add(CurProfile.Gaming.OptixScopeRatio);
						cMDs.SetCMDs(list);
						monitorCtrlUnit.AfterCheckingSendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
						SettingSyncOptixScope();
						UpdateBehavior(CommandType.OptixScope, CurProfile.Gaming.OptixScope.CmdValue);
						if (this.OnHotkeyChangeOptixScopeStatus != null)
						{
							this.OnHotkeyChangeOptixScopeStatus(getCmdValue3, null);
						}
						break;
					case CommandType.HotkeyOptixScopeSize:
						if (setValue != 0)
						{
							if (getCmdValue3.CmdValue == OptixSizeList.Count() - 1)
							{
								CurProfile.Gaming.OptixScopeSize.CmdValue = 0;
							}
							else
							{
								if (getCmdValue3.CmdValue < 0)
								{
									getCmdValue3.CmdValue = 0;
								}
								CurProfile.Gaming.OptixScopeSize.CmdValue = getCmdValue3.CmdValue + setValue;
							}
						}
						CurProfile.Gaming.OptixScopeSize.DelayTime = 0;
						list.Add(CurProfile.Gaming.OptixScopeSize);
						cMDs.SetCMDs(list);
						monitorCtrlUnit.AfterCheckingSendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
						Console.WriteLine("GetOptixScopeSize:" + getCmdValue3.CmdValue);
						Console.WriteLine("OptixScopeSize:" + CurProfile.Gaming.OptixScopeSize.CmdValue);
						SettingSyncOptixScope();
						UpdateBehavior(CommandType.OptixScope, CurProfile.Gaming.OptixScope.CmdValue);
						if (this.OnHotkeyChangeOptixScopeStatus != null)
						{
							this.OnHotkeyChangeOptixScopeStatus(getCmdValue3, null);
						}
						break;
					case CommandType.OptixScope:
						if (getCmdValue3.CmdValue == 0)
						{
							CurProfile.Gaming.OptixScopeSize.DelayTime = 0;
							CurProfile.Gaming.OptixScopeRatio.DelayTime = 2000;
							list.Add(CurProfile.Gaming.OptixScopeSize);
							list.Add(CurProfile.Gaming.OptixScopeRatio);
							CurProfile.Gaming.OptixScope.CmdValue = 1;
						}
						else
						{
							CurProfile.Gaming.OptixScope.CmdValue = 0;
						}
						CurProfile.Gaming.OptixScope.DelayTime = 2000;
						list.Add(CurProfile.Gaming.OptixScope);
						cMDs.SetCMDs(list);
						monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
						SettingSyncOptixScope();
						UpdateBehavior(CommandType.OptixScope, CurProfile.Gaming.OptixScope.CmdValue);
						break;
					case CommandType.OptixScopeRatio:
						if (setValue != 0)
						{
							if (getCmdValue3.CmdValue == 2)
							{
								CurProfile.Gaming.OptixScopeRatio.CmdValue = 0;
							}
							else
							{
								if (getCmdValue3.CmdValue < 0)
								{
									getCmdValue3.CmdValue = 0;
								}
								CurProfile.Gaming.OptixScopeRatio.CmdValue = getCmdValue3.CmdValue + setValue;
							}
						}
						Console.WriteLine(CurProfile.FileName + " Hotkey ScopeRatio Get:" + getCmdValue3.CmdValue);
						CurProfile.Gaming.OptixScopeRatio.DelayTime = 1000;
						CurProfile.Gaming.OptixScope.DelayTime = 2000;
						CurProfile.Gaming.OptixScope.CmdValue = 1;
						list.Add(CurProfile.Gaming.OptixScopeRatio);
						if (setValue != 0)
						{
							list.Add(CurProfile.Gaming.OptixScope);
						}
						cMDs.SetCMDs(list);
						monitorCtrlUnit.AfterCheckingSendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
						SettingSyncOptixScope();
						UpdateBehavior(CommandType.OptixScope, CurProfile.Gaming.OptixScope.CmdValue);
						if (this.OnHotkeyChangeOptixScopeStatus != null)
						{
							this.OnHotkeyChangeOptixScopeStatus(getCmdValue3, null);
						}
						break;
					case CommandType.OptixScopeSize:
						if (setValue != 0)
						{
							if (getCmdValue3.CmdValue == 2)
							{
								CurProfile.Gaming.OptixScopeSize.CmdValue = 0;
							}
							else
							{
								if (getCmdValue3.CmdValue < 0)
								{
									getCmdValue3.CmdValue = 0;
								}
								CurProfile.Gaming.OptixScopeSize.CmdValue = getCmdValue3.CmdValue + setValue;
							}
						}
						CurProfile.Gaming.OptixScopeSize.DelayTime = 1000;
						CurProfile.Gaming.OptixScope.DelayTime = 2000;
						CurProfile.Gaming.OptixScope.CmdValue = 1;
						list.Add(CurProfile.Gaming.OptixScopeSize);
						if (setValue != 0)
						{
							list.Add(CurProfile.Gaming.OptixScope);
						}
						cMDs.SetCMDs(list);
						monitorCtrlUnit.AfterCheckingSendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
						Console.WriteLine("GetOptixScopeSize:" + getCmdValue3.CmdValue);
						Console.WriteLine("OptixScopeSize:" + CurProfile.Gaming.OptixScopeSize.CmdValue);
						SettingSyncOptixScope();
						UpdateBehavior(CommandType.OptixScope, CurProfile.Gaming.OptixScope.CmdValue);
						if (this.OnHotkeyChangeOptixScopeStatus != null)
						{
							this.OnHotkeyChangeOptixScopeStatus(getCmdValue3, null);
						}
						break;
					}
				}
				break;
			}
		}
		default:
			if (this.OnHotkeyCheckOSDFunction != null)
			{
				this.OnHotkeyCheckOSDFunction(getCmdValues, null);
			}
			break;
		}
	}

	private void MonitorCtrlUnit_OnHotkeySendCMD(CommandType type, int value)
	{
		IEnumerable<BaseCmd> enumerable = from c in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion())
			where c.CmdType == type
			select c;
		if (enumerable != null && enumerable.Count() != 0)
		{
			ChangePreCMD((int)enumerable.First().CmdType, enumerable.First().CmdValue);
			enumerable.First().CmdValue = value;
			if (this.OnHotkeySendCMD != null)
			{
				this.OnHotkeySendCMD(enumerable.First().CmdType, enumerable.First().CmdValue);
			}
		}
		if (type == CommandType.KVM)
		{
			SettingSyncKVM();
		}
	}

	private void MonitorDetector_OnDetected(bool isDetected)
	{
		if (this.OnDeviceDetect != null)
		{
			this.OnDeviceDetect(isDetected);
		}
	}

	private void MonitorCtrlUnit_OnOneKeyChecking(bool isDone)
	{
		if (this.OnOneKeyChecking != null)
		{
			this.OnOneKeyChecking(isDone);
		}
	}

	private void MonitorCtrlUnit_OnMacroKeySetPIPPBPMode(object sender, EventArgs e)
	{
		foreach (BaseCmd item in (List<BaseCmd>)sender)
		{
			if (item.CmdType == CommandType.InputSource)
			{
				CurProfile.Global.InputSource.CmdValue = item.CmdValue;
				monitorCtrlUnit.SetInputSourceStatus(item.CmdValue);
			}
			if (item.CmdType == CommandType.HDR)
			{
				CurProfile.HDRStatus.CmdValue = item.CmdValue;
			}
		}
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MPG341QR:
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
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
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
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			if (CurProfile.HDRStatus.CmdValue == 1)
			{
				CurProfile.PIPPBP.PIPPBPOff.CmdValue = 0;
				AudioAndDisplayEnable();
				return;
			}
			break;
		}
		AudioAndDisplayEnable();
	}

	private void monitorCtrlUnit_OnCheckAudioDipslayStatus(object sender, EventArgs e)
	{
		List<BaseCmd> list = (List<BaseCmd>)sender;
		foreach (BaseCmd item in list)
		{
			switch (item.CmdType)
			{
			case CommandType.InputSource:
				CurProfile.Global.InputSource.CmdValue = item.CmdValue;
				monitorCtrlUnit.SetInputSourceStatus(item.CmdValue);
				break;
			case CommandType.HDR:
			{
				CurProfile.HDRStatus.CmdValue = item.CmdValue;
				if (CurProfile.HDRStatus.CmdValue != 1)
				{
					break;
				}
				if (CheckModeNeedReLoadMonitor(CurProfile.CurMode.CmdValue))
				{
					if (this.OnSetPIPPBPWithHDR != null)
					{
						this.OnSetPIPPBPWithHDR(item.CmdValue, null);
					}
					return;
				}
				BaseCmd baseCmd = list.Find((BaseCmd c) => c.CmdType == CommandType.CurMode);
				if (baseCmd != null && baseCmd.CmdValue != CurProfile.CurMode.CmdValue)
				{
					if (this.OnSetPIPPBPWithWrongMode != null)
					{
						this.OnSetPIPPBPWithWrongMode(null, null);
					}
					return;
				}
				break;
			}
			case CommandType.DSC:
				CurProfile.Gaming.DSC.CmdValue = item.CmdValue;
				if (CurProfile.Gaming.DSC.CmdValue == 1)
				{
					CurProfile.PIPPBP.PIPPBPOff.CmdValue = 0;
					UpdateBehavior(CurProfile.Gaming.DSC.CmdType, CurProfile.Gaming.DSC.CmdValue);
					AudioAndDisplayEnable();
					if (this.OnCommandSent != null)
					{
						this.OnCommandSent(null, null);
					}
					return;
				}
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
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MPG341QR:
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
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			if (CurProfile.HDRStatus.CmdValue == 1)
			{
				CurProfile.PIPPBP.PIPPBPOff.CmdValue = 0;
				AudioAndDisplayEnable();
				if (this.OnCommandSent != null)
				{
					this.OnCommandSent(null, null);
				}
				return;
			}
			break;
		}
		AudioAndDisplayEnable();
		List<BaseCmd> list2 = new List<BaseCmd>();
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG341CQR:
			list2.AddRange(CurProfile.BuildPBPX4SpecialCMD());
			break;
		case MonitorFactory.ModelType.MAG321CURV:
			if (CurProfile.Image.ScreenSize.CmdValue < 2)
			{
				CurProfile.Image.ScreenSize.CmdValue = 3;
				list2.Add(CurProfile.Image.ScreenSize);
			}
			list2.AddRange(CurProfile.BuildPIPSpecialCMD(5000));
			break;
		case MonitorFactory.ModelType.MAG322CQRV:
			if (CurProfile.Image.ScreenSize.CmdValue == 3)
			{
				CurProfile.Image.ScreenSize.CmdValue = 0;
				list2.Add(CurProfile.Image.ScreenSize);
			}
			list2.AddRange(CurProfile.BuildPIPSpecialCMD(5000));
			break;
		case MonitorFactory.ModelType.MPG341CQRV:
			if (CurProfile.Image.ScreenSize.CmdValue == 4)
			{
				CurProfile.Image.ScreenSize.CmdValue = 0;
				list2.Add(CurProfile.Image.ScreenSize);
			}
			list2.AddRange(CurProfile.BuildPIPSpecialCMD(5000));
			break;
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			list2.AddRange(CurProfile.BuildPIPSpecialCMD_Mstar((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel()));
			break;
		case MonitorFactory.ModelType.MPG341QR:
			if (CurProfile.PIPPBP.PIPPBPOff.CmdValue > 1)
			{
				list2.Add(CurProfile.PIPPBP.PBPMode);
			}
			else if (CurProfile.PIPPBP.PIPPBPOff.CmdValue == 1)
			{
				UpdatePIPPosMaxValue();
				list2.AddRange(CurProfile.BuildPIPCustomPositionCMD(PIPPosX, PIPPosY, 0));
			}
			list2.AddRange(CurProfile.BuildPIPSpecialCMD(5000));
			break;
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			list2.AddRange(CurProfile.BuildPIPSpecialCMDWithPBPSource12(1000));
			if (CurProfile.PIPPBP.PIPPBPOff.CmdValue > 1)
			{
				list2.Add(new BaseCmd
				{
					CmdType = CommandType.PBPMode,
					CmdValue = CurProfile.PIPPBP.PBPMode.CmdValue,
					DelayTime = 5000
				});
			}
			else if (CurProfile.PIPPBP.PIPPBPOff.CmdValue == 1)
			{
				UpdatePIPPosMaxValue();
				list2.AddRange(CurProfile.BuildPIPCustomPositionCMD(PIPPosX, PIPPosY, 5000));
			}
			break;
		case MonitorFactory.ModelType.MAG273CQR:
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
			list2.AddRange(CurProfile.BuildPIPSpecialCMD_PBPSource12((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), 5000));
			if (CurProfile.PIPPBP.PIPPBPOff.CmdValue == 1 && CurProfile.PIPPBP.PIPLoc.CmdValue == 4)
			{
				UpdatePIPPosMaxValue();
				list2.AddRange(CurProfile.BuildPIPCustomPositionCMD(PIPPosX, PIPPosY, 5000));
			}
			break;
		case MonitorFactory.ModelType.MAG401QR:
			if (GetUARTVersion() >= 52)
			{
				list2.AddRange(CurProfile.BuildPIPSpecialCMD_PBPSource12((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), 1000));
				break;
			}
			list2.AddRange(CurProfile.BuildPIPSpecialCMD_PBPSource12((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), 1000));
			if (CurProfile.PIPPBP.PIPPBPOff.CmdValue == 1 && CurProfile.PIPPBP.PIPLoc.CmdValue == 4)
			{
				UpdatePIPPosMaxValue();
				list2.AddRange(CurProfile.BuildPIPCustomPositionCMD(PIPPosX, PIPPosY, 5000));
			}
			break;
		default:
			if (CurProfile.Image.ScreenSize.CmdValue < 2)
			{
				CurProfile.Image.ScreenSize.CmdValue = 3;
				list2.Add(CurProfile.Image.ScreenSize);
			}
			list2.AddRange(CurProfile.BuildPIPSpecialCMD(5000));
			break;
		}
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(list2);
		monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
		UpdateBehavior(CommandType.PIPPBPOff, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
	}

	private void monitorCtrlUnit_OnRemoteAfterCheckingProfileSetting(object sender, EventArgs e)
	{
		IsApplying = false;
		SyncFreeSyncStatus();
		monitorCtrlUnit.SetProfileApplying(IsApplying);
		if (this.OnRemoteAfterCheckingProfileSetting != null)
		{
			this.OnRemoteAfterCheckingProfileSetting(null, null);
		}
	}

	private void monitorCtrlUnit_OnRemoteAfterCheckingCommandSetting(object sender, EventArgs e)
	{
		if (this.OnRemoteAfterCheckingCommandSetting != null)
		{
			this.OnRemoteAfterCheckingCommandSetting(null, null);
		}
	}

	private void monitorCtrlUnit_OnAfterCheckingProfileSetting(object sender, EventArgs e)
	{
		Console.WriteLine("After Check Apply " + IsApplying);
		SyncFreeSyncStatus();
		IsApplying = false;
		monitorCtrlUnit.SetProfileApplying(IsApplying);
		if (this.OnAfterCheckingProfileSetting != null)
		{
			this.OnAfterCheckingProfileSetting(null, null);
		}
		Console.WriteLine("After Check Apply " + IsApplying);
	}

	private void monitorCtrlUnit_OnAfterCheckingCommandSetting(object sender, EventArgs e)
	{
		if (deviceCoordinator.GetCurrentModel() == 117)
		{
			if ((sender as BaseCmdResult).CmdType == CommandType.HDMI2_1 && deviceCoordinator.GetUARTVersion() >= 21)
			{
				CMDs cMDs = new CMDs();
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.DSC,
					DelayTime = 5000
				});
				monitorCtrlUnit.CheckDelayCMDStatus(cMDs, monitorCtrlUnit.GetMonitorIndex());
			}
			else if (this.OnAfterCheckingCommandSetting != null)
			{
				this.OnAfterCheckingCommandSetting(null, null);
			}
		}
		else if (this.OnAfterCheckingCommandSetting != null)
		{
			this.OnAfterCheckingCommandSetting(null, null);
		}
	}

	private void monitorCtrlUnit_OnRemoteCheckFreeSyncStatus(object sender, EventArgs e)
	{
		if (this.OnRemoteCheckFreeSyncStatus != null)
		{
			this.OnRemoteCheckFreeSyncStatus(sender, null);
		}
	}

	private void monitorCtrlUnit_OnCheckFreeSyncStatus(object sender, EventArgs e)
	{
		if (this.OnCheckFreeSycnStatus != null)
		{
			this.OnCheckFreeSycnStatus(sender, null);
		}
	}

	private void monitorCtrlUnit_OnDisplayFrequencyChange(object sender, EventArgs e)
	{
		if (this.OnDisplayFrequencyChange != null)
		{
			this.OnDisplayFrequencyChange(null, null);
		}
	}

	public void ChangeDeviceStatus(MonitorCtrlUnit.PageInitStatus status)
	{
		monitorCtrlUnit.ChangeInitStatus(status);
	}

	public MonitorCtrlUnit.PageInitStatus CheckDeviceStatus()
	{
		return monitorCtrlUnit.CheckInitStatus();
	}

	private void monitorCtrlUnit_OnCommandSent(object sender, EventArgs e)
	{
		if (this.OnCommandSent != null)
		{
			this.OnCommandSent(null, null);
		}
	}

	private void monitorCtrlUnit_OnRemoteSendAdaptiveSync(object sender, EventArgs e)
	{
		if (this.OnRemoteSendAdaptiveSync != null)
		{
			this.OnRemoteSendAdaptiveSync(null, null);
		}
	}

	private void monitorCtrlUnit_OnRemoteCheckMonitorStatus(object sender, EventArgs e)
	{
		foreach (BaseCmd item in sender as List<BaseCmd>)
		{
			foreach (BaseCmd item2 in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
			{
				if (item.CmdType == item2.CmdType)
				{
					item2.CmdValue = item.CmdValue;
					break;
				}
			}
		}
		if (this.OnRemoteCheckMonitorStatus != null)
		{
			this.OnRemoteCheckMonitorStatus(sender, null);
		}
	}

	private void monitorCtrlUnit_OnRemoteCheckInputSource(object sender, EventArgs e)
	{
		foreach (BaseCmd item in sender as List<BaseCmd>)
		{
			foreach (BaseCmd item2 in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
			{
				if (item.CmdType == item2.CmdType)
				{
					if (item.CmdValue > 0)
					{
						item2.CmdValue = item.CmdValue;
					}
					break;
				}
			}
		}
		if (this.OnRemoteCheckInputSource != null)
		{
			this.OnRemoteCheckInputSource(sender, null);
		}
	}

	private void monitorCtrlUnit_OnRemoteApplySettingDone(object sender, EventArgs e)
	{
		if (this.OnRemoteApplySettingDone != null)
		{
			this.OnRemoteApplySettingDone(null, null);
		}
		IsApplying = false;
		monitorCtrlUnit.SetProfileApplying(IsApplying);
	}

	private void monitorCtrlUnit_OnRemote(int Cmd, int value)
	{
		if (!IsApplying && this.OnRemote != null)
		{
			this.OnRemote(Cmd, value);
		}
	}

	private void monitorCtrlUnit_OnSendAdaptiveSync(object sender, EventArgs e)
	{
		if (this.OnSendAdaptiveSync != null)
		{
			this.OnSendAdaptiveSync(null, null);
		}
	}

	private void monitorCtrlUnit_OnCheckInputSource(object sender, EventArgs e)
	{
		foreach (BaseCmd item in sender as List<BaseCmd>)
		{
			foreach (BaseCmd item2 in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
			{
				if (item.CmdType == item2.CmdType)
				{
					item2.CmdValue = item.CmdValue;
					break;
				}
			}
		}
		if (this.OnCheckInputSource != null)
		{
			this.OnCheckInputSource(sender, null);
		}
	}

	private void monitorCtrlUnit_OnCheckMonitorStatus(object sender, EventArgs e)
	{
		foreach (BaseCmd item in sender as List<BaseCmd>)
		{
			foreach (BaseCmd item2 in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
			{
				if (item.CmdType == item2.CmdType)
				{
					if (item.CmdValue > 0)
					{
						item2.CmdValue = item.CmdValue;
					}
					break;
				}
			}
		}
		if (this.OnCheckMonitorStatus != null)
		{
			this.OnCheckMonitorStatus(sender, null);
		}
	}

	private void monitorCtrlUnit_OnHotkeyCrosshair(object sender, EventArgs e)
	{
		if (this.OnHotkeyCrosshair != null)
		{
			this.OnHotkeyCrosshair(CurProfile.Gaming.CrosshairEnable.CmdValue, null);
		}
	}

	private void monitorCtrlUnit_OnHotkeySwitchMode(object sender, EventArgs e)
	{
		HotkeySwitchMode();
	}

	public void AfterCheckOSDStatusHotkeySending()
	{
		monitorCtrlUnit.AfterCheckOSDStatusSendingHotkey();
	}

	public void HotkeySwitchMode()
	{
		if (IsApplying)
		{
			return;
		}
		int num = 0;
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel();
		if ((uint)(currentModel - 63) <= 1u || (uint)(currentModel - 66) <= 1u || currentModel == MonitorFactory.ModelType.MAG2732)
		{
			if (CurProfile.Global.ECOMode.CmdValue == 0)
			{
				num = monitorCtrlUnit.ConvertModeToHotkey(CurProfile.Type);
			}
		}
		else
		{
			num = monitorCtrlUnit.ConvertModeToHotkey(CurProfile.Type);
		}
		switch (currentModel)
		{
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
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG2732:
			modeMaxNumber = ModeCount;
			num = ((num < ModeCount) ? (num + 1) : 0);
			break;
		case MonitorFactory.ModelType.MPG343CQR:
			modeMaxNumber = 0;
			if (deviceCoordinator.GetUARTVersion() >= 51)
			{
				modeMaxNumber = ModeCount + 1;
			}
			else
			{
				modeMaxNumber = ModeCount;
			}
			num = ((num < modeMaxNumber) ? (num + 1) : 0);
			break;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			modeMaxNumber = ModeCount + 1;
			num = ((num < ModeCount + 1) ? (num + 1) : 0);
			break;
		case MonitorFactory.ModelType.MPG242RX60N:
			modeMaxNumber = ModeCount;
			num = ((num < modeMaxNumber) ? (num + 1) : 0);
			break;
		case MonitorFactory.ModelType.MAG272URDFE16:
			if (GetUARTVersion() >= 21)
			{
				modeMaxNumber = ModeCount;
			}
			else
			{
				modeMaxNumber = ModeCount + 1;
			}
			num = ((num < modeMaxNumber) ? (num + 1) : 0);
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
			modeMaxNumber = ModeCount + 1;
			num = ((num < modeMaxNumber) ? (num + 1) : 0);
			break;
		case MonitorFactory.ModelType.MAG281URF:
			modeMaxNumber = ModeCount + 2;
			num = ((num < ModeCount + 2) ? (num + 1) : 0);
			break;
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			modeMaxNumber = 0;
			if (deviceCoordinator.GetUARTVersion() >= 56)
			{
				modeMaxNumber = ModeCount + 7;
			}
			else
			{
				modeMaxNumber = ModeCount + 3;
			}
			num = ((num < modeMaxNumber) ? (num + 1) : 0);
			break;
		case MonitorFactory.ModelType.MAG274QRX:
			modeMaxNumber = ModeCount + 3;
			num = ((num < ModeCount + 3) ? (num + 1) : 0);
			break;
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MAG321QR_QD:
			modeMaxNumber = 0;
			if (deviceCoordinator.GetUARTVersion() >= 56)
			{
				modeMaxNumber = ModeCount + 7;
			}
			else
			{
				modeMaxNumber = ModeCount + 6;
			}
			num = ((num < modeMaxNumber) ? (num + 1) : 0);
			break;
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			if (deviceCoordinator.GetUARTVersion() >= 48)
			{
				modeMaxNumber = ModeCount;
				num = ((num < ModeCount) ? (num + 1) : 0);
			}
			else
			{
				modeMaxNumber = ModeCount - 1;
				num = ((num < ModeCount - 1) ? (num + 1) : 0);
			}
			break;
		case MonitorFactory.ModelType.MAG274QRF:
			if (deviceCoordinator.GetUARTVersion() >= 48)
			{
				modeMaxNumber = ModeCount + 1;
				num = ((num < ModeCount + 1) ? (num + 1) : 0);
			}
			else
			{
				modeMaxNumber = ModeCount - 1;
				num = ((num < ModeCount - 1) ? (num + 1) : 0);
			}
			break;
		case MonitorFactory.ModelType.MAG274QRF_QD:
			if (deviceCoordinator.GetUARTVersion() >= 56)
			{
				modeMaxNumber = ModeCount + 3;
				num = ((num < ModeCount + 3) ? (num + 1) : 0);
			}
			else if (deviceCoordinator.GetUARTVersion() < 56 && deviceCoordinator.GetUARTVersion() >= 48)
			{
				modeMaxNumber = ModeCount + 2;
				num = ((num < ModeCount + 2) ? (num + 1) : 0);
			}
			else
			{
				modeMaxNumber = ModeCount - 1;
				num = ((num < ModeCount - 1) ? (num + 1) : 0);
			}
			break;
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			modeMaxNumber = 0;
			modeMaxNumber = ModeCount + 4;
			num = ((num < modeMaxNumber) ? (num + 1) : 0);
			break;
		default:
			num = ((num < ModeCount - 1) ? (num + 1) : 0);
			break;
		}
		if (CheckModelHasHDRGrayOutMode() && CurProfile.HDRStatus.CmdValue == 1)
		{
			num = ChangeHotkeySwitchModeCount(num, modeMaxNumber);
		}
		if (this.OnHotkeySwitchMode != null)
		{
			this.OnHotkeySwitchMode(monitorCtrlUnit.ConvertHotkeyValueToModeType(num), null);
		}
	}

	private void monitorCtrlUnit_OnOneSettingDone(object sender, EventArgs e)
	{
		if (this.OnOneSettingDone != null)
		{
			this.OnOneSettingDone(sender, null);
		}
	}

	private void monitorCtrlUnit_OnGetMonitorStatus(object sender, EventArgs e)
	{
	}

	private void pConvert_OnConvertDone(object sender, EventArgs e)
	{
	}

	private void monitorCtrlUnit_OnApplySettingDone(object sender, EventArgs e)
	{
		Console.WriteLine("Apply profile " + IsApplying);
		IsApplying = false;
		monitorCtrlUnit.SetProfileApplying(IsApplying);
		if (this.OnApplySettingDone != null)
		{
			this.OnApplySettingDone(null, null);
		}
		Console.WriteLine("Apply profile " + IsApplying);
	}

	private void UpdateUI()
	{
		UpdateTimeList();
		UpdateUI_ScreenSize();
		UpdateUI_PIPPBPSource();
		UpdateUI_OSDLocation();
		UpdateUI_FreeSync();
		UpdateUI_EnableFuncWithAdmin();
		UpdateUI_PIPPBPSetting();
		UpdateUI_Crosshair();
		UpdateUI_USBType();
		UpdateUI_PBPMode();
		UpdateUI_HDMI_2_1List();
		UpdateUI_OptixScopeItem();
		UpdateUI_OLEDCareItem();
		UpdateUI_DisplayHDR();
		UpdateUI_MonitorMode();
		UpdateUI_MysticLightName();
		UpdateUI_ImageEnhancement();
		UpdateUI_ColorTemperature();
		UpdateUI_Gamma();
		UpdateUI_LocalDimming();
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

	private void UpdateUI_ColorTemperature()
	{
		if (deviceCoordinator.GetCurrentModel() == 135)
		{
			ColorTemperatureList = new List<string>
			{
				"5000K",
				"6500K",
				"7500K",
				"9300K",
				"10000K",
				LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
			};
		}
		else
		{
			ColorTemperatureList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.NormalColor),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Cool),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Warm),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Customization)
			};
		}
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

	private void UpdateUI_MonitorMode()
	{
		MonitorModeList = PageFactory.GetModeList(GetCurentModel(), GetUARTVersion());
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

	private void UpdateUI_OLEDCareItem()
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel();
		if (currentModel == MonitorFactory.ModelType.MPG272URX_QD_OLED || currentModel == MonitorFactory.ModelType.MPG271QR_QD_OLED_X50)
		{
			MultiLogoDetectionReducingLevelList = new List<string> { "1", "2", "3", "4" };
			TaskbarDetectionReducingLevelList = new List<string> { "1", "2", "3", "4" };
		}
		else
		{
			MultiLogoDetectionReducingLevelList = new List<string> { "1", "2" };
			TaskbarDetectionReducingLevelList = new List<string> { "1", "2", "3" };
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
		case MonitorFactory.ModelType.MPG346CQRFX24:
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
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			PBPModeList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Mode1),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Mode2),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
			};
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG242RX60N:
			PBPModeList = new List<string> { LanguageProvider.FindString(LanguageProvider.ResourceType.Customize) };
			break;
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			PBPModeList = new List<string>
			{
				"1:1",
				"3:1",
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

	private void UpdateUI_USBType()
	{
		USBTypeList = GamingMonitor.TabPage.Profile.KVMItemConverter.KVMItemList((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel());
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

	private void UpdateUI_Crosshair()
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
		//IL_1256: Unknown result type (might be due to invalid IL or missing references)
		//IL_1260: Expected O, but got Unknown
		//IL_125b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1265: Expected O, but got Unknown
		//IL_1286: Unknown result type (might be due to invalid IL or missing references)
		//IL_1290: Expected O, but got Unknown
		//IL_128b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1295: Expected O, but got Unknown
		//IL_12b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c0: Expected O, but got Unknown
		//IL_12bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c5: Expected O, but got Unknown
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
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef6: Expected O, but got Unknown
		//IL_0ef1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efb: Expected O, but got Unknown
		//IL_0f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2c: Expected O, but got Unknown
		//IL_0f27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f31: Expected O, but got Unknown
		//IL_0f58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f62: Expected O, but got Unknown
		//IL_0f5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f67: Expected O, but got Unknown
		//IL_0f8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f98: Expected O, but got Unknown
		//IL_0f93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9d: Expected O, but got Unknown
		//IL_0fc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fce: Expected O, but got Unknown
		//IL_0fc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd3: Expected O, but got Unknown
		//IL_0ffa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1004: Expected O, but got Unknown
		//IL_0fff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1009: Expected O, but got Unknown
		//IL_1030: Unknown result type (might be due to invalid IL or missing references)
		//IL_103a: Expected O, but got Unknown
		//IL_1035: Unknown result type (might be due to invalid IL or missing references)
		//IL_103f: Expected O, but got Unknown
		//IL_1066: Unknown result type (might be due to invalid IL or missing references)
		//IL_1070: Expected O, but got Unknown
		//IL_106b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1075: Expected O, but got Unknown
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel();
		switch (currentModel)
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
		{
			string keyValue = string.Empty;
			string empty = string.Empty;
			RegistryUnit.TryGetKeyValue(RegistryUnit.ThemeSettingKeyPath, "Type", out keyValue);
			switch (keyValue)
			{
			default:
				empty = "pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/";
				break;
			case "MAG":
			case "MEG":
			case "MPG":
				empty = "pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/MPG/";
				break;
			}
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
			break;
		}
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
		if (LongCMDFactory.IsSupportModel(currentModel))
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

	private void UpdateUI_PIPPBPSetting()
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

	private void UpdateUI_EnableFuncWithAdmin()
	{
		if (uacUtility.GetCurrentFuncStatus() == UACUtility.AppFunction.Incomplete)
		{
			DisableWithUser = true;
		}
		else
		{
			DisableWithUser = false;
		}
	}

	private void UpdateUI_FreeSync()
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel();
		if (freesyncNameDictionary.ContainsKey(currentModel))
		{
			FreeSyncText = freesyncNameDictionary[currentModel];
		}
		else
		{
			FreeSyncText = "Adaptive Sync";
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

	private void UpdateUI_ScreenSize()
	{
		ScreenSizeList = GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.ScreenSizeItemList((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion());
		AspectRatioList = GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.AspectRatioItemList((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion());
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

	public MonitorCtrlUnit.ControlSource GetCurrentControlSource()
	{
		return monitorCtrlUnit.GetControlSource();
	}

	public MonitorFactory.ModelType GetCurentModel()
	{
		return (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel();
	}

	public void ChangeProfileValue(CommandType type, int value)
	{
		CMDs cMDs = new CMDs();
		foreach (BaseCmd item in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
		{
			if (item.CmdType != type)
			{
				continue;
			}
			if (!item.Enabled)
			{
				break;
			}
			if (type == CommandType.GameTimer)
			{
				if (value != 0)
				{
					CurProfile.Gaming.GameTimerEnabled = 1;
					CurProfile.Gaming.GameTimerSelectedIndex = value;
				}
				else
				{
					CurProfile.Gaming.GameTimerEnabled = 0;
				}
			}
			item.CmdValue = value;
			cMDs.SetCMDs(item);
			break;
		}
		if (cMDs.GetCMDs().Count != 0)
		{
			monitorCtrlUnit.SendRemoteCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
		}
	}

	public void SendCMD(CommandType type, int value)
	{
		Console.WriteLine("start SendCMD: IsApply " + IsApplying);
		if (IsApplying)
		{
			return;
		}
		Console.WriteLine("end SendCMD: IsApply " + IsApplying);
		CMDs cMDs = new CMDs();
		foreach (BaseCmd item in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
		{
			if (item.CmdType == type)
			{
				item.CmdValue = value;
				cMDs.SetCMDs(item);
				break;
			}
		}
		monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public CMDs GetModeSetting()
	{
		Console.WriteLine("ChangeMode");
		IsApplying = true;
		monitorCtrlUnit.SetProfileApplying(IsApplying);
		List<BaseCmd> list = new List<BaseCmd>();
		monitorCtrlUnit.ResetProfileModeIndex(CurProfile.Type, CurProfile);
		deviceCoordinator.GetCurrentModel();
		list = CurProfile.BuildSpecialCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion(), monitorCtrlUnit.ConvertModeTypeToModeIndex(CurProfile.Type), monitorCtrlUnit.ConvertModeTypeToCmd(CurProfile.Type));
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(list);
		monitorCtrlUnit.StopShowRefreshRate();
		return cMDs;
	}

	public void ApplyModeSetting()
	{
		IsApplying = true;
		monitorCtrlUnit.SetProfileApplying(IsApplying);
		List<BaseCmd> list = new List<BaseCmd>();
		monitorCtrlUnit.ResetProfileModeIndex(CurProfile.Type, CurProfile);
		list = CurProfile.BuildSpecialCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion(), monitorCtrlUnit.ConvertModeTypeToModeIndex(CurProfile.Type), monitorCtrlUnit.ConvertModeTypeToCmd(CurProfile.Type));
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(list);
		monitorCtrlUnit.StopShowRefreshRate();
		if (GetCurrentControlSource() == MonitorCtrlUnit.ControlSource.Local)
		{
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
		}
		else
		{
			monitorCtrlUnit.SendRemoteCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
		}
	}

	public void ApplyProfileSetting()
	{
		IsApplying = true;
		monitorCtrlUnit.SetProfileApplying(IsApplying);
		List<BaseCmd> list = new List<BaseCmd>();
		list.AddRange(CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()));
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(list);
		monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public void RestoreDefault()
	{
		ProfileInfo profileInfo = pageUnit.GetProfileInfo(CurProfile.Type, CurProfile.FileName);
		profileInfo.Tag = "0";
		profileInfo.Image.ScreenSize.CmdValue = CurProfile.Image.ScreenSize.CmdValue;
		foreach (BaseCmd d in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
		{
			try
			{
				BaseCmd baseCmd = profileInfo.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()).Find((BaseCmd x) => x.CmdType == d.CmdType);
				BaseCmd baseCmd2 = profileInfo.Global.GetNonGIProfileCMDs((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()).Find((BaseCmd x) => x.CmdType == d.CmdType);
				if (baseCmd != null && baseCmd2 == null)
				{
					d.CmdValue = baseCmd.CmdValue;
					d.CmdByte = baseCmd.CmdByte;
				}
			}
			catch
			{
			}
		}
		GettingSyncAlarmClock();
		GettingSyncDPOverClocking();
		GettingSyncKVM();
		GettingSyncOptixScope();
		GettingSyncGlobalSetting();
		ScreenAssistancePosX = monitorCtrlUnit.GetMidScreenAssistancePosXWithSize(GetCurentModel(), CurProfile.Gaming.AICrosshairIconSize.CmdValue);
		ScreenAssistancePosY = monitorCtrlUnit.GetMidScreenAssistancePosYWithSize(GetCurentModel(), CurProfile.Gaming.AICrosshairIconSize.CmdValue);
		OSDMemuPosX = monitorCtrlUnit.GetDefaultOSDPositionPosX(GetCurentModel());
		OSDMemuPosY = monitorCtrlUnit.GetDefaultOSDPositionPosY(GetCurentModel());
		RefreshRatePosX = 0;
		RefreshRatePosY = 0;
		int[] array = HundredNumberIn(profileInfo.Image.ColorAll.CmdValue).ToArray();
		if (array.Count() <= 2)
		{
			CurProfile.Image.ColorR.CmdValue = 0;
		}
		else
		{
			CurProfile.Image.ColorR.CmdValue = array[2];
		}
		if (array.Count() <= 1)
		{
			CurProfile.Image.ColorG.CmdValue = 0;
		}
		else
		{
			CurProfile.Image.ColorG.CmdValue = array[1];
		}
		if (array.Count() <= 0)
		{
			CurProfile.Image.ColorB.CmdValue = 0;
		}
		else
		{
			CurProfile.Image.ColorB.CmdValue = array[0];
		}
	}

	public void SetFreeSyncEnabled(int value)
	{
		if (deviceCoordinator.GetUARTVersion() < 19)
		{
			if (value == 2)
			{
				CurProfile.Gaming.AdaptiveSync.Enabled = true;
				return;
			}
			CurProfile.Gaming.AdaptiveSync.CmdValue = 1;
			CurProfile.Gaming.AdaptiveSync.Enabled = false;
		}
		else
		{
			CurProfile.Gaming.AdaptiveSync.Enabled = true;
		}
	}

	public void SetColorTemperauter(int index)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		CurProfile.Image.ColorTemperauter.CmdValue = index;
		if (index == 3)
		{
			switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
			{
			case MonitorFactory.ModelType.MPG341CQR:
			case MonitorFactory.ModelType.MAG270CR:
			case MonitorFactory.ModelType.MAG240CR:
			case MonitorFactory.ModelType.MAG271VCR:
			case MonitorFactory.ModelType.MAG273CQR:
			case MonitorFactory.ModelType.MPG343CQR:
			case MonitorFactory.ModelType.AG321CR:
			case MonitorFactory.ModelType.AG321CQR:
			case MonitorFactory.ModelType.PAG304CR2:
			case MonitorFactory.ModelType.MAG401QR:
				list.Add(CurProfile.Image.ColorTemperauter);
				list.Add(CurProfile.Image.ColorAll);
				break;
			default:
				list.Add(CurProfile.Image.ColorAll);
				break;
			}
		}
		else
		{
			list.Add(CurProfile.Image.ColorTemperauter);
		}
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(list);
		ChangeCMD(cMDs, ChangeCmdType.Value);
		CheckFreeSyncStatus();
	}

	public bool CheckColorValueChanged(int R, int G, int B)
	{
		if ((int)((double)R * Math.Pow(BaseColorValue, 2.0) + (double)G * Math.Pow(BaseColorValue, 1.0) + (double)B * Math.Pow(BaseColorValue, 0.0)) != CurProfile.Image.ColorAll.CmdValue)
		{
			return true;
		}
		return false;
	}

	public void SetColorValue(int R, int G, int B)
	{
		int num = (int)((double)R * Math.Pow(BaseColorValue, 2.0) + (double)G * Math.Pow(BaseColorValue, 1.0) + (double)B * Math.Pow(BaseColorValue, 0.0));
		if (num != CurProfile.Image.ColorAll.CmdValue)
		{
			ChangePreCMD((int)CurProfile.Image.ColorAll.CmdType, CurProfile.Image.ColorAll.CmdValue);
			CurProfile.Image.ColorAll.CmdValue = num;
			CMDs cMDs = new CMDs();
			cMDs.SetCMDs(CurProfile.Image.ColorAll);
			ChangeCMD(cMDs, ChangeCmdType.Value);
			CheckFreeSyncStatus();
		}
	}

	public int ConvertAspectRatioValue(string key)
	{
		if (AspectRatioDictionary.ContainsKey(key))
		{
			CurProfile.Image.AspectRatio.CmdValue = AspectRatioDictionary[key];
			return AspectRatioDictionary[key];
		}
		return 0;
	}

	public int ConvertBackAspectRatio()
	{
		if (CurProfile.Image.AspectRatio.CmdValue == 0)
		{
			return 1;
		}
		_ = CurProfile.Image.AspectRatio.CmdValue;
		_ = 1;
		return 0;
	}

	public void SetMode()
	{
		ApplyModeSetting();
	}

	public void UpdateProfile()
	{
		monitorCtrlUnit.SetProfile(CurProfile);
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

	public void CloseGameTimer()
	{
		SendCMD(CommandType.GameTimer, 0);
	}

	public void SetFPSCounter(bool isEnabled)
	{
		CurProfile.Gaming.FPSCounter.CmdValue = Convert.ToInt32(isEnabled);
		List<BaseCmd> list = new List<BaseCmd>();
		CMDs cMDs = new CMDs();
		if (CurProfile.Gaming.FPSCounterLoc.CmdValue == 4 && isEnabled)
		{
			if (deviceCoordinator.GetCurrentModel() == 81)
			{
				list.AddRange(BuildPositionCMD(CommandType.RefreshRateCustomPosition, 1000));
			}
			else
			{
				list.AddRange(BuildPositionCMD(CommandType.RefreshRateCustomPosition));
			}
		}
		list.Add(CurProfile.Gaming.FPSCounter);
		cMDs.SetCMDs(list);
		if (GetCurentModel() == MonitorFactory.ModelType.MAG401QR)
		{
			ChangeCMD(cMDs, ChangeCmdType.Value);
			CheckFreeSyncStatus();
		}
		else
		{
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
		}
	}

	public void ShowRefreshRate()
	{
		if (CurProfile.Gaming.FPSCounter.CmdValue == 0)
		{
			SetFPSCounter(isEnabled: true);
		}
	}

	public void SetCrosshair(string id)
	{
		Convert.ToInt32(id);
		CurProfile.Gaming.Crosshair.CmdValue = Convert.ToInt32(id);
		StopCrosshair();
	}

	public void SetCrosshair(bool isChecked)
	{
		if (!isChecked)
		{
			SendCMD(CommandType.CrosshairEnable, CurProfile.Gaming.CrosshairEnable.CmdValue);
		}
		else if (CurProfile.Gaming.Crosshair.CmdValue == 0)
		{
			if (CurProfile.Gaming.Crosshair.CmdValue == 0)
			{
				CurProfile.Gaming.Crosshair.CmdValue = 1;
			}
			SendCMD(CommandType.Crosshair, CurProfile.Gaming.Crosshair.CmdValue);
		}
		else
		{
			SendCMD(CommandType.Crosshair, CurProfile.Gaming.Crosshair.CmdValue);
		}
	}

	public void SetSelectedGameTimer(int index)
	{
		CurProfile.Gaming.GameTimerSelectedIndex = index;
	}

	public void StartGameTimer()
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(CurProfile.Gaming.GameTimerCounterLoc);
		if (CurProfile.Gaming.GameTimerCounterLoc.CmdValue == 4)
		{
			if (deviceCoordinator.GetCurrentModel() == 81)
			{
				list.AddRange(BuildPositionCMD(CommandType.AlarmClockCustomPosition, 1000));
			}
			else
			{
				list.AddRange(BuildPositionCMD(CommandType.AlarmClockCustomPosition));
			}
		}
		CurProfile.Gaming.GameTimer.CmdValue = CurProfile.Gaming.GameTimerSelectedIndex;
		list.AddRange(CurProfile.BuildSpecialGameTimerCMD());
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(list);
		if (GetCurentModel() == MonitorFactory.ModelType.MAG401QR)
		{
			ChangeCMD(cMDs, ChangeCmdType.Value);
			CheckFreeSyncStatus();
		}
		else
		{
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
		}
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

	public void StartPBPX4()
	{
		CMDs cMDs = new CMDs();
		List<BaseCmd> list = new List<BaseCmd>();
		if (deviceCoordinator.GetCurrentModel() == 14)
		{
			list.Add(CurProfile.HDRStatus);
		}
		SendStatusMessageToClient(GamingMonitor.Monitor.Remote.Unit.RemoteStatus.Check, Package.ConnectType.ServerWaitPIPPBPModeChanged, CommandType.None, "");
		list.Add(CurProfile.Global.InputSource);
		cMDs.SetCMDs(list);
		monitorCtrlUnit.CheckAudioDisplayStatus(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public void StartPIPPBP()
	{
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MPG341QR:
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
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			if (CurProfile.PIPPBP.PIPPBPOff.CmdValue == 1)
			{
				CurProfile.PIPPBP.P2Source.CmdValue = CurProfile.PIPPBP.PIPSource.CmdValue;
			}
			else if (CurProfile.PIPPBP.PIPPBPOff.CmdValue >= 2)
			{
				CurProfile.PIPPBP.P2Source.CmdValue = CurProfile.PIPPBP.PBPSource.CmdValue;
			}
			break;
		}
		CMDs cMDs = new CMDs();
		List<BaseCmd> list = new List<BaseCmd>();
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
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
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			list.Add(CurProfile.HDRStatus);
			list.Add(CurProfile.CurMode);
			break;
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			list.Add(CurProfile.HDRStatus);
			list.Add(CurProfile.CurMode);
			list.Add(CurProfile.Gaming.DSC);
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			list.Add(CurProfile.HDRStatus);
			list.Add(CurProfile.CurMode);
			if (GetUARTVersion() >= 21)
			{
				list.Add(CurProfile.Gaming.DSC);
			}
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			list.Add(CurProfile.HDRStatus);
			list.Add(CurProfile.CurMode);
			list.Add(CurProfile.Gaming.DSC);
			break;
		}
		SendStatusMessageToClient(GamingMonitor.Monitor.Remote.Unit.RemoteStatus.Check, Package.ConnectType.ServerWaitPIPPBPModeChanged, CommandType.None, "");
		list.Add(CurProfile.Global.InputSource);
		list.Add(CurProfile.PIPPBP.PIPSize);
		cMDs.SetCMDs(list);
		monitorCtrlUnit.CheckAudioDisplayStatus(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public void AudioAndDisplayEnable()
	{
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG341CQR:
			Console.WriteLine("PIPPBPONOFF:" + CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			Console.WriteLine("IntputSource:" + CurProfile.Global.InputSource.CmdValue);
			Console.WriteLine("P1Source:" + CurProfile.PIPPBP.P1Source.CmdValue);
			Console.WriteLine("P2Source:" + CurProfile.PIPPBP.P1Source.CmdValue);
			Console.WriteLine("P3Source:" + CurProfile.PIPPBP.P1Source.CmdValue);
			Console.WriteLine("P4Source:" + CurProfile.PIPPBP.P1Source.CmdValue);
			if (CurProfile.PIPPBP.PIPPBPOff.CmdValue > 0)
			{
				if (CurProfile.PIPPBP.PIPPBPOff.CmdValue == 1 && CurProfile.PIPPBP.P2Source.CmdValue == CurProfile.Global.InputSource.CmdValue)
				{
					CurProfile.PIPPBP.AudioSwitch.Enabled = false;
					CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
					AudioEnable = false;
				}
				else if (CurProfile.PIPPBP.PIPPBPOff.CmdValue >= 2)
				{
					CurProfile.PIPPBP.AudioSwitch.Enabled = true;
					CurProfile.PIPPBP.DisplaySwitch.Enabled = true;
					AudioEnable = true;
					switch (CurProfile.PIPPBP.PIPPBPOff.CmdValue)
					{
					case 2:
						if (CurProfile.PIPPBP.P1Source.CmdValue == CurProfile.PIPPBP.P2Source.CmdValue)
						{
							CurProfile.PIPPBP.AudioSwitch.Enabled = false;
							CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
							AudioEnable = false;
						}
						break;
					case 3:
						if (CurProfile.PIPPBP.P1Source.CmdValue == CurProfile.PIPPBP.P2Source.CmdValue && CurProfile.PIPPBP.P1Source.CmdValue == CurProfile.PIPPBP.P3Source.CmdValue)
						{
							CurProfile.PIPPBP.AudioSwitch.Enabled = false;
							CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
							AudioEnable = false;
						}
						break;
					case 4:
						if (CurProfile.PIPPBP.P1Source.CmdValue == CurProfile.PIPPBP.P2Source.CmdValue && CurProfile.PIPPBP.P1Source.CmdValue == CurProfile.PIPPBP.P3Source.CmdValue && CurProfile.PIPPBP.P1Source.CmdValue == CurProfile.PIPPBP.P4Source.CmdValue)
						{
							CurProfile.PIPPBP.AudioSwitch.Enabled = false;
							CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
							AudioEnable = false;
						}
						break;
					}
				}
				else
				{
					CurProfile.PIPPBP.AudioSwitch.Enabled = true;
					CurProfile.PIPPBP.DisplaySwitch.Enabled = true;
					AudioEnable = true;
				}
			}
			else
			{
				CurProfile.PIPPBP.AudioSwitch.Enabled = false;
				CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
				AudioEnable = false;
			}
			return;
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			if (CurProfile.PIPPBP.PIPPBPOff.CmdValue > 0)
			{
				if (CurProfile.PIPPBP.PIPPBPOff.CmdValue == 1 && CurProfile.PIPPBP.P2Source.CmdValue == CurProfile.Global.InputSource.CmdValue)
				{
					CurProfile.PIPPBP.AudioSwitch.Enabled = false;
					CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
					AudioEnable = false;
					Console.WriteLine("PIPSource same disable");
				}
				else if (CurProfile.PIPPBP.PIPPBPOff.CmdValue >= 2 && CurProfile.PIPPBP.P2Source.CmdValue == CurProfile.Global.InputSource.CmdValue)
				{
					CurProfile.PIPPBP.AudioSwitch.Enabled = false;
					CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
					AudioEnable = false;
					Console.WriteLine("PBPSource same disable");
				}
				else
				{
					CurProfile.PIPPBP.AudioSwitch.Enabled = true;
					CurProfile.PIPPBP.DisplaySwitch.Enabled = true;
					AudioEnable = true;
					Console.WriteLine("no source same enable");
				}
			}
			else
			{
				CurProfile.PIPPBP.AudioSwitch.Enabled = false;
				CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
				AudioEnable = false;
				Console.WriteLine("Stop PIPPBP disable");
			}
			return;
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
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
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			if (CurProfile.PIPPBP.PIPPBPOff.CmdValue > 0)
			{
				if (CurProfile.PIPPBP.PIPPBPOff.CmdValue == 1 && CurProfile.PIPPBP.PIPSource.CmdValue == CurProfile.Global.InputSource.CmdValue)
				{
					CurProfile.PIPPBP.AudioSwitch.Enabled = false;
					CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
					AudioEnable = false;
					Console.WriteLine("PIPSource same disable");
				}
				else if (CurProfile.PIPPBP.PIPPBPOff.CmdValue == 2 && CurProfile.PIPPBP.PBPSource1.CmdValue == CurProfile.PIPPBP.PBPSource2.CmdValue)
				{
					CurProfile.PIPPBP.AudioSwitch.Enabled = false;
					CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
					AudioEnable = false;
					Console.WriteLine("PBPSource same disable");
				}
				else
				{
					CurProfile.PIPPBP.AudioSwitch.Enabled = true;
					CurProfile.PIPPBP.DisplaySwitch.Enabled = true;
					AudioEnable = true;
					Console.WriteLine("no source same enable");
				}
			}
			else
			{
				CurProfile.PIPPBP.AudioSwitch.Enabled = false;
				CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
				AudioEnable = false;
				Console.WriteLine("Stop PIPPBP disable");
			}
			return;
		}
		if (CurProfile.PIPPBP.PIPPBPOff.CmdValue > 0)
		{
			if (CurProfile.PIPPBP.PIPPBPOff.CmdValue == 1 && CurProfile.PIPPBP.PIPSource.CmdValue == CurProfile.Global.InputSource.CmdValue)
			{
				CurProfile.PIPPBP.AudioSwitch.Enabled = false;
				CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
				AudioEnable = false;
				Console.WriteLine("PIPSource same disable");
			}
			else if (CurProfile.PIPPBP.PIPPBPOff.CmdValue == 2 && CurProfile.PIPPBP.PBPSource.CmdValue == CurProfile.Global.InputSource.CmdValue)
			{
				CurProfile.PIPPBP.AudioSwitch.Enabled = false;
				CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
				AudioEnable = false;
				Console.WriteLine("PBPSource same disable");
			}
			else
			{
				CurProfile.PIPPBP.AudioSwitch.Enabled = true;
				CurProfile.PIPPBP.DisplaySwitch.Enabled = true;
				AudioEnable = true;
				Console.WriteLine("no source same enable");
			}
		}
		else
		{
			CurProfile.PIPPBP.AudioSwitch.Enabled = false;
			CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
			AudioEnable = false;
			Console.WriteLine("Stop PIPPBP disable");
		}
	}

	public void ChangeCrosshair()
	{
		if (CurProfile.Gaming.CrosshairEnable.CmdValue == 0)
		{
			StartCrosshair();
		}
		else
		{
			StopCrosshair();
		}
	}

	public void StartCrosshair()
	{
		CurProfile.Gaming.CrosshairEnable.CmdValue = 1;
		List<BaseCmd> list = new List<BaseCmd>();
		CMDs cMDs = new CMDs();
		if (IconPositionFactory.IsSupported((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
		{
			if (deviceCoordinator.GetCurrentModel() == 81)
			{
				list.AddRange(BuildPositionCMD(CommandType.ScreenAssistancePosition, 1000));
			}
			else
			{
				list.AddRange(BuildPositionCMD(CommandType.ScreenAssistancePosition));
			}
		}
		int index = 0;
		if (CurProfile.Gaming.Crosshair.CmdValue > 0)
		{
			index = CurProfile.Gaming.Crosshair.CmdValue - 1;
		}
		int cmdValue = 0;
		try
		{
			cmdValue = Convert.ToInt32(CrosshairList[index].Tag);
		}
		catch
		{
		}
		switch (GetCurentModel())
		{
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
			list.Add(CurProfile.Gaming.SmartCrosshairColor);
			break;
		case MonitorFactory.ModelType.MAG281URV:
			list.Add(new BaseCmd
			{
				CmdType = CommandType.SmartCrosshairColor,
				CmdValue = CurProfile.Gaming.SmartCrosshairColor.CmdValue,
				DelayTime = 1000
			});
			break;
		}
		list.Add(new BaseCmd
		{
			CmdType = CommandType.Crosshair,
			CmdValue = cmdValue,
			DelayTime = 200
		});
		cMDs.SetCMDs(list);
		if (GetCurentModel() == MonitorFactory.ModelType.MAG401QR)
		{
			if (CurProfile.Gaming.Crosshair.CmdValue == 0)
			{
				CurProfile.Gaming.Crosshair.CmdValue = 1;
			}
			ChangeCMD(cMDs, ChangeCmdType.Value);
			CheckFreeSyncStatus();
		}
		else
		{
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
		}
	}

	public void StopCrosshair()
	{
		if (CurProfile.Gaming.CrosshairEnable.CmdValue != 0)
		{
			CurProfile.Gaming.CrosshairEnable.CmdValue = 0;
			SendCMD(CommandType.CrosshairEnable, CurProfile.Gaming.CrosshairEnable.CmdValue);
		}
	}

	public void SetPIPPBP(int value)
	{
		CurProfile.PIPPBP.PIPPBPOff.CmdValue = value;
	}

	public void ClosePIPPBP()
	{
		SendStatusMessageToClient(GamingMonitor.Monitor.Remote.Unit.RemoteStatus.Check, Package.ConnectType.ServerWaitPIPPBPModeChanged, CommandType.None, "");
		CurProfile.PIPPBP.AudioSwitch.Enabled = false;
		CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
		CurProfile.PIPPBP.PIPPBPOff.CmdValue = 0;
		UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
		CurProfile.PIPPBP.PIPPBPOff.DelayTime = 5000;
		SendCMD(CommandType.PIPPBPOff, 0);
		SyncPIPPBPStatus();
		AudioAndDisplayEnable();
	}

	public void SetDisplaySwitch()
	{
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(new BaseCmd
		{
			CmdType = CommandType.PIPDisplaySwitch,
			CmdValue = 1
		});
		monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public void SetAudioSwitch()
	{
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(new BaseCmd
		{
			CmdType = CommandType.PIPAudioSwitch,
			CmdValue = 1
		});
		monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public void SetFourSourceAudioSwitch()
	{
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(new BaseCmd
		{
			CmdType = CommandType.PIPAudioSwitch,
			CmdValue = CurProfile.PIPPBP.AudioSwitch.CmdValue
		});
		monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public bool CheckGameTimerValue()
	{
		if (CurProfile.Gaming.GameTimer.CmdValue == 0)
		{
			return false;
		}
		return true;
	}

	public bool CheckFPSCounterValue()
	{
		if (CurProfile.Gaming.FPSCounter.CmdValue == 0)
		{
			return false;
		}
		return true;
	}

	private void UpdateTimeList()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		string empty = string.Empty;
		for (int i = 0; i <= 100; i++)
		{
			empty = ((i >= 10) ? i.ToString() : ("0" + i));
			list.Add(empty);
			if (i <= 60)
			{
				list2.Add(empty);
			}
		}
		MinList = list;
		SecList = list2;
	}

	public int CheckPIPPBPEnabled()
	{
		if (CurProfile.PIPPBP.PIPPBPOff.CmdValue == 1)
		{
			CurProfile.PIPPBP.PIPEnabled = true;
			CurProfile.PIPPBP.PBPEnabled = false;
		}
		else if (CurProfile.PIPPBP.PIPPBPOff.CmdValue == 2)
		{
			CurProfile.PIPPBP.PIPEnabled = false;
			CurProfile.PIPPBP.PBPEnabled = true;
		}
		return CurProfile.PIPPBP.PIPPBPOff.CmdValue;
	}

	public void CheckPIPPBPSelected()
	{
		if (CurProfile.PIPPBP.PIPEnabled && !CurProfile.PIPPBP.PBPEnabled)
		{
			CurProfile.PIPPBP.PIPPBPOff.CmdValue = 1;
		}
		else
		{
			CurProfile.PIPPBP.PIPPBPOff.CmdValue = 2;
		}
	}

	public void AddAppLink(string path, string fileName)
	{
		if (!monitorCtrlUnit.CheckAppExist(path))
		{
			CurProfile.LinkAppList.Add(new LinkAppInfo(path)
			{
				Index = CurProfile.LinkAppList.Count + 1,
				FileName = fileName
			});
			monitorCtrlUnit.AddAppLink(path, CurProfile.FileName);
			if (CurProfile.LinkAppList.Count >= 12)
			{
				CurProfile.LinkAppList.First().BtnEnable = false;
			}
		}
	}

	public void RemoveAppLink(int index)
	{
		monitorCtrlUnit.RemoveAppLink(CurProfile.LinkAppList[index - 1].Path);
		CurProfile.LinkAppList.RemoveAt(index - 1);
		for (int i = 0; i < CurProfile.LinkAppList.Count; i++)
		{
			CurProfile.LinkAppList[i].Index = i + 1;
		}
		if (CurProfile.LinkAppList.Count < 12)
		{
			CurProfile.LinkAppList.First().BtnEnable = true;
		}
	}

	public void RemoveAllAppLink()
	{
		foreach (LinkAppInfo linkApp in CurProfile.LinkAppList)
		{
			if (!string.IsNullOrEmpty(linkApp.FileName))
			{
				monitorCtrlUnit.RemoveAppLink(linkApp.Path);
			}
		}
	}

	public void ReNameAppLink(string newName, string oldName)
	{
		monitorCtrlUnit.UpdateProfileNameWithAppLink(newName, oldName);
	}

	public bool CheckProfileNameExist(string newName)
	{
		return monitorCtrlUnit.CheckProfileNameExist(CurProfile, newName);
	}

	public bool CheckDefaultProfileNameExist(string name)
	{
		return monitorCtrlUnit.CheckDefaultProfileNameExist(name);
	}

	public void GetEDID()
	{
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(new BaseCmd
		{
			CmdType = CommandType.EDID
		});
		monitorCtrlUnit.GetMonitorStatus(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public bool ShowFHD_FW16Layout()
	{
		if (monitorCtrlUnit.GetUARTVersion() < 16)
		{
			return false;
		}
		return true;
	}

	public void RemoteSendFreeSync()
	{
		switch (GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MPG341QR:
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
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
		{
			CurProfile.PIPPBP.AudioSwitch.Enabled = false;
			CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
			AudioEnable = false;
			CMDs cMDs = new CMDs();
			cMDs.SetCMDs(CurProfile.Gaming.AdaptiveSync);
			ChangeCMD(cMDs, ChangeCmdType.Value);
			RemoteCheckInputSourceStatus();
			return;
		}
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
		{
			CMDs cMDs2 = new CMDs();
			cMDs2.SetCMDs(CurProfile.Gaming.AdaptiveSync);
			ChangeCMD(cMDs2, ChangeCmdType.Value);
			RemoteCheckInputSourceStatus();
			return;
		}
		}
		List<BaseCmd> list = new List<BaseCmd>();
		switch (GetCurentModel())
		{
		default:
			if (deviceCoordinator.GetUARTVersion() >= 17)
			{
				if (CurProfile.FreeSyncStatus.CmdValue == 0)
				{
					if (CurProfile.PIPPBP.PIPPBPOff.CmdValue != 0)
					{
						list.Add(new BaseCmd
						{
							CmdType = CommandType.PIPPBPOff,
							CmdValue = 0
						});
					}
					if (CurProfile.Image.ScreenSize.CmdValue != 3)
					{
						list.Add(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							CmdValue = 3
						});
					}
				}
			}
			else if (CurProfile.Gaming.AdaptiveSync.CmdValue == 0)
			{
				if (CurProfile.PIPPBP.PIPPBPOff.CmdValue != 0)
				{
					list.Add(new BaseCmd
					{
						CmdType = CommandType.PIPPBPOff,
						CmdValue = 0
					});
				}
				if (CurProfile.Image.ScreenSize.CmdValue != 3)
				{
					list.Add(new BaseCmd
					{
						CmdType = CommandType.ScreenSize,
						CmdValue = 3
					});
				}
			}
			break;
		case MonitorFactory.ModelType.MAG322CQRV:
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
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG272CQP:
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
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			break;
		}
		list.Add(CurProfile.Gaming.AdaptiveSync);
		CMDs cMDs3 = new CMDs();
		cMDs3.SetCMDs(list);
		ChangeRemoteCMD(cMDs3, ChangeCmdType.Value);
		RemoteCheckInputSourceStatus();
	}

	public void SendFreeSync()
	{
		switch (GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MPG341QR:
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
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
		{
			CurProfile.PIPPBP.AudioSwitch.Enabled = false;
			CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
			AudioEnable = false;
			CMDs cMDs = new CMDs();
			cMDs.SetCMDs(CurProfile.Gaming.AdaptiveSync);
			ChangeCMD(cMDs, ChangeCmdType.Value);
			CheckInputSourceStatus();
			return;
		}
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
		{
			CMDs cMDs2 = new CMDs();
			cMDs2.SetCMDs(CurProfile.Gaming.AdaptiveSync);
			ChangeCMD(cMDs2, ChangeCmdType.Value);
			CheckInputSourceStatus();
			return;
		}
		}
		List<BaseCmd> list = new List<BaseCmd>();
		switch (GetCurentModel())
		{
		default:
			if (deviceCoordinator.GetUARTVersion() >= 17)
			{
				if (CurProfile.FreeSyncStatus.CmdValue == 0)
				{
					if (CurProfile.PIPPBP.PIPPBPOff.CmdValue != 0)
					{
						list.Add(new BaseCmd
						{
							CmdType = CommandType.PIPPBPOff,
							CmdValue = 0
						});
					}
					if (CurProfile.Image.ScreenSize.CmdValue != 3)
					{
						list.Add(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							CmdValue = 3
						});
					}
				}
			}
			else if (CurProfile.Gaming.AdaptiveSync.CmdValue == 0)
			{
				if (CurProfile.PIPPBP.PIPPBPOff.CmdValue != 0)
				{
					list.Add(new BaseCmd
					{
						CmdType = CommandType.PIPPBPOff,
						CmdValue = 0
					});
				}
				if (CurProfile.Image.ScreenSize.CmdValue != 3)
				{
					list.Add(new BaseCmd
					{
						CmdType = CommandType.ScreenSize,
						CmdValue = 3
					});
				}
			}
			break;
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MAG251RX:
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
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
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG324CP:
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
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			break;
		}
		list.Add(CurProfile.Gaming.AdaptiveSync);
		CMDs cMDs3 = new CMDs();
		cMDs3.SetCMDs(list);
		ChangeCMD(cMDs3, ChangeCmdType.Value);
		CheckInputSourceStatus();
	}

	public void SendFreeSync_FHD()
	{
		List<BaseCmd> list = new List<BaseCmd>();
		if (CurProfile.Gaming.AdaptiveSync.CmdValue == 1)
		{
			CurProfile.Gaming.AdaptiveSync.CmdValue = 0;
		}
		else
		{
			CurProfile.Gaming.AdaptiveSync.CmdValue = 1;
		}
		list.Add(CurProfile.Gaming.AdaptiveSync);
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(list);
		monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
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
				if (CurProfile.Type == ConvertModeType(value))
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

	public void UpdateSendingCmds(CommandType type, int value, ProfileInfo profile)
	{
		osdCoordinator.GetDefaultSetting(type, value, profile, (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion());
	}

	public void RemoteCheckInputSourceStatus()
	{
		List<BaseCmd> cMDs = CheckInputSourceCMDs();
		CMDs cMDs2 = new CMDs();
		cMDs2.SetCMDs(cMDs);
		monitorCtrlUnit.RemoteCheckInputSendCMD(cMDs2, monitorCtrlUnit.GetMonitorIndex());
	}

	public void CheckInputSourceStatus()
	{
		List<BaseCmd> cMDs = CheckInputSourceCMDs();
		CMDs cMDs2 = new CMDs();
		cMDs2.SetCMDs(cMDs);
		monitorCtrlUnit.CheckInputSendCMD(cMDs2, monitorCtrlUnit.GetMonitorIndex());
	}

	private List<BaseCmd> CheckInputSourceCMDs()
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.InputSource
			},
			new BaseCmd
			{
				CmdType = CommandType.AdaptiveSync
			}
		};
	}

	public void RemoteCheckFreeSyncStatus()
	{
		CMDs cMDs = new CMDs();
		List<BaseCmd> cMDs2 = AddCheckCommand(RemoteCmds);
		cMDs.SetCMDs(cMDs2);
		monitorCtrlUnit.RemoteCheckMonitorStatus(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public void CheckDisplaySettingStatus()
	{
		if (GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.CheckSupportResolutionType((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), GetUARTVersion()))
		{
			CMDs cMDs = new CMDs();
			List<BaseCmd> list = new List<BaseCmd>();
			list.Add(new BaseCmd
			{
				CmdType = CommandType.PanelResolutionType,
				DelayTime = 3000
			});
			list.Add(new BaseCmd
			{
				CmdType = CommandType.ScreenSize,
				DelayTime = 300
			});
			cMDs.SetCMDs(list);
			monitorCtrlUnit.CheckDisplaySettingStatus(cMDs, monitorCtrlUnit.GetMonitorIndex());
		}
	}

	public void CheckFreeSyncStatus()
	{
		CMDs cMDs = new CMDs();
		List<BaseCmd> cMDs2 = AddCheckCommand(CurCmds);
		cMDs.SetCMDs(cMDs2);
		monitorCtrlUnit.CheckMonitorStatus(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	private List<BaseCmd> AddCheckCommand(CMDs tempCMDs)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		CurProfile.FreeSyncStatus.DelayTime = 0;
		CurProfile.RefreshRateHz.DelayTime = 0;
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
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
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Image.ScreenSize);
			}
			break;
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG2732:
			CurProfile.Gaming.AdaptiveSync.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			list.Add(CurProfile.Global.ECOMode);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Image.ScreenSize);
			}
			break;
		case MonitorFactory.ModelType.MAG301RF:
			CurProfile.Gaming.AdaptiveSync.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Image.ScreenSize);
			}
			break;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
			CurProfile.Gaming.AdaptiveSync.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Image.ScreenSize);
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.KVM);
			}
			break;
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			CurProfile.Gaming.AdaptiveSync.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Image.ScreenSize);
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.DPOverClocking);
				list.Add(CurProfile.Global.TypeCPDCharge);
				list.Add(CurProfile.Global.KVM);
			}
			break;
		case MonitorFactory.ModelType.MPG273CQR_QD:
		{
			CurProfile.Gaming.AdaptiveSync.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			PageFactory.ModeType type = CurProfile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			else
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.Gaming.AdaptiveSync);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Gaming.AdaptiveSync);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Gaming.AdaptiveSync);
					}
				}
				list.Add(CurProfile.RefreshRateHz);
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.KVM);
			}
			break;
		}
		case MonitorFactory.ModelType.MAG321QR_QD:
		{
			CurProfile.Gaming.AdaptiveSync.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			PageFactory.ModeType type = CurProfile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			else
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.Gaming.AdaptiveSync);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Gaming.AdaptiveSync);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Gaming.AdaptiveSync);
					}
				}
				list.Add(CurProfile.RefreshRateHz);
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.DPOverClocking);
				list.Add(CurProfile.Global.KVM);
			}
			break;
		}
		case MonitorFactory.ModelType.MAG301CR3:
			CurProfile.Gaming.AdaptiveSync.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			list.Add(CurProfile.Global.ECOMode);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Image.ScreenSize);
			}
			break;
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			CurProfile.Gaming.AdaptiveSync.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Image.ScreenSize);
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.DPOverClocking);
			}
			break;
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.Global.ECOMode);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Image.ScreenSize);
			}
			break;
		case MonitorFactory.ModelType.MAG251RX:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (deviceCoordinator.GetUARTVersion() == 49)
			{
				list.Add(CurProfile.Global.ECOMode);
			}
			else if (tempCMDs.GetCMDs().First().CmdType != CommandType.ECOFriendly)
			{
				list.Add(CurProfile.Global.ECOFriendly);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Image.ScreenSize);
			}
			break;
		case MonitorFactory.ModelType.MPG341CQRV:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree && tempCMDs.GetCMDs().First().CmdType != CommandType.AdaptiveSync && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree && tempCMDs.GetCMDs().First().CmdType != CommandType.AdaptiveSync)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			break;
		case MonitorFactory.ModelType.MPG341CQR:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.FreeSyncStatus);
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.Perfessional.HDCR);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree)
			{
				list.Add(CurProfile.Image.ScreenSize);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree)
			{
				list.Add(CurProfile.PIPPBP.PIPPBPOff);
			}
			break;
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Global.TypeCPDCharge);
			}
			break;
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.LocalDimming && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.Image.LocalDimming);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.HDMI2_1);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Global.TypeCPDCharge);
			}
			break;
		case MonitorFactory.ModelType.MAG274UPF:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.HDMI2_1);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Global.TypeCPDCharge);
			}
			break;
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Global.TypeCPDCharge);
			}
			break;
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Gaming.AI_Vision);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Global.TypeCPDCharge);
			}
			break;
		case MonitorFactory.ModelType.MAG281URF:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.HDMI2_1);
				list.Add(CurProfile.Global.KVM);
			}
			break;
		case MonitorFactory.ModelType.MAG274QRX:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.KVM);
			}
			break;
		case MonitorFactory.ModelType.MPG321QRF_QD:
		{
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			PageFactory.ModeType type = CurProfile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
				{
					list.Add(CurProfile.Global.InputSource);
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope && tempCMDs.GetCMDs().First().CmdType != CommandType.DPOverClocking)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			else
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				list.Add(CurProfile.RefreshRateHz);
				if (deviceCoordinator.GetUARTVersion() >= 54)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.AutoBrightnessControl && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
						{
							list.Add(CurProfile.Perfessional.HDCR);
						}
						else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
						{
							list.Add(CurProfile.Perfessional.HDCR);
						}
						else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
						{
							list.Add(CurProfile.Perfessional.HDCR);
						}
					}
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.LocalDimming && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.Image.LocalDimming);
					}
				}
				else if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.AutoBrightnessControl && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.Perfessional.HDCR);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Perfessional.HDCR);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Perfessional.HDCR);
					}
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.Image.ScreenSize);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Image.ScreenSize);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Image.ScreenSize);
					}
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
				{
					list.Add(CurProfile.Global.InputSource);
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope && tempCMDs.GetCMDs().First().CmdType != CommandType.DPOverClocking)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.PIPPBP.PIPPBPOff);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.PIPPBP.PIPPBPOff);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.PIPPBP.PIPPBPOff);
					}
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.Gaming.OptixScope);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Gaming.OptixScope);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Gaming.OptixScope);
					}
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.DPOverClocking);
				list.Add(CurProfile.Global.KVM);
			}
			break;
		}
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		{
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			PageFactory.ModeType type = CurProfile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
				{
					list.Add(CurProfile.Global.InputSource);
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			else
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				list.Add(CurProfile.RefreshRateHz);
				if (deviceCoordinator.GetUARTVersion() >= 54)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.AutoBrightnessControl && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
						{
							list.Add(CurProfile.Perfessional.HDCR);
						}
						else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
						{
							list.Add(CurProfile.Perfessional.HDCR);
						}
						else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
						{
							list.Add(CurProfile.Perfessional.HDCR);
						}
					}
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.LocalDimming && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.Image.LocalDimming);
					}
				}
				else if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.AutoBrightnessControl && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.Perfessional.HDCR);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Perfessional.HDCR);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Perfessional.HDCR);
					}
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.Image.ScreenSize);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Image.ScreenSize);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Image.ScreenSize);
					}
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
				{
					list.Add(CurProfile.Global.InputSource);
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.PIPPBP.PIPPBPOff);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.PIPPBP.PIPPBPOff);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.PIPPBP.PIPPBPOff);
					}
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.Gaming.OptixScope);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Gaming.OptixScope);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Gaming.OptixScope);
					}
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.HDMI2_1);
				list.Add(CurProfile.Global.KVM);
			}
			break;
		}
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Image.DisplayHDR);
				list.Add(CurProfile.Global.HDMI2_1);
				list.Add(CurProfile.Global.TypeCPDCharge);
				list.Add(CurProfile.MSIOLEDCare.PixelShift);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetection);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionStartin);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionTimerequired);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionReducingLevel);
			}
			break;
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Image.DisplayHDR);
				list.Add(CurProfile.Global.HDMI2_1);
				list.Add(CurProfile.Global.TypeCPDCharge);
				list.Add(CurProfile.MSIOLEDCare.PixelShift);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetection);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionStartin);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionTimerequired);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetection);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetection);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetection);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetectionReducingLevel);
			}
			break;
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Gaming.AI_Vision);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Image.DisplayHDR);
				list.Add(CurProfile.Global.HDMI2_1);
				list.Add(CurProfile.Global.TypeCPDCharge);
				list.Add(CurProfile.MSIOLEDCare.PixelShift);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetection);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionStartin);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionTimerequired);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetection);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetection);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetection);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.ProtectNotice);
			}
			break;
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (GetUARTVersion() >= 21 && tempCMDs.GetCMDs().First().CmdType != CommandType.DSC && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Gaming.DSC);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Gaming.AI_Vision);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Image.DisplayHDR);
				list.Add(CurProfile.Global.TypeCPDCharge);
				list.Add(CurProfile.MSIOLEDCare.PixelShift);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetection);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionStartin);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionTimerequired);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetection);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetection);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetection);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.ProtectNotice);
				if (GetUARTVersion() >= 21)
				{
					list.Add(CurProfile.Global.HDMI2_1);
				}
			}
			break;
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.CurMode);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.DSC && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Gaming.DSC);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Gaming.AI_Vision);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Image.DisplayHDR);
				list.Add(CurProfile.Global.TypeCPDCharge);
				list.Add(CurProfile.MSIOLEDCare.PixelShift);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetection);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionStartin);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionTimerequired);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetection);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetection);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetection);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.ProtectNotice);
				list.Add(CurProfile.Global.HDMI2_1);
			}
			break;
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.CurMode);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.DSC && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Gaming.DSC);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Gaming.AI_Vision);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Image.DisplayHDR);
				list.Add(CurProfile.Global.TypeCPDCharge);
				list.Add(CurProfile.MSIOLEDCare.PixelShift);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetection);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionStartin);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionTimerequired);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetection);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetection);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetection);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.ProtectNotice);
			}
			break;
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			list.Add(CurProfile.PanelResolutionType);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.CurMode);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.DSC && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Gaming.DSC);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Gaming.AI_Vision);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Image.DisplayHDR);
				list.Add(CurProfile.Global.TypeCPDCharge);
				list.Add(CurProfile.MSIOLEDCare.PixelShift);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetection);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionStartin);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionTimerequired);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetection);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetection);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetection);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.ProtectNotice);
			}
			break;
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			list.Add(CurProfile.PanelResolutionType);
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.CurMode);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.AI_Vision && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.ImageAntiBlur);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.ImageAntiBlur);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.ImageAntiBlur);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.DSC && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.AIDualMode)
			{
				list.Add(CurProfile.Gaming.DSC);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.AI_Vision && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AI_Vision);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AI_Vision);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AI_Vision);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.AIDualMode && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.DSC)
			{
				list.Add(CurProfile.Global.AI_DualMode);
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Image.DisplayHDR);
				list.Add(CurProfile.Global.TypeCPDCharge);
				list.Add(CurProfile.Image.LocalDimming);
				list.Add(CurProfile.Image.HaloDimming);
				list.Add(CurProfile.Image.BrightnessUniformity);
			}
			break;
		case MonitorFactory.ModelType.MPG242RX60N:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			list.Add(CurProfile.PanelResolutionType);
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.CurMode);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.AI_Vision && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.ImageAntiBlur);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.ImageAntiBlur);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.ImageAntiBlur);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.DSC && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Gaming.DSC);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ECOFriendly)
			{
				list.Add(CurProfile.Global.ECOFriendly);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.AI_Vision && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AI_Vision);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AI_Vision);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AI_Vision);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Global.TypeCPDCharge);
			}
			break;
		case MonitorFactory.ModelType.MPG346CQRFX24:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			list.Add(CurProfile.PanelResolutionType);
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.CurMode);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.AI_Vision && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.ImageAntiBlur);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.ImageAntiBlur);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.ImageAntiBlur);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.DSC && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Gaming.DSC);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDMI2_1)
			{
				list.Add(CurProfile.Global.HDMI2_1);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.AI_Vision && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AI_Vision);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AI_Vision);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AI_Vision);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Global.TypeCPDCharge);
			}
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			list.Add(CurProfile.PanelResolutionType);
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.CurMode);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.AI_Vision && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.ImageAntiBlur);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.ImageAntiBlur);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.ImageAntiBlur);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.DSC && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.AIDualMode)
			{
				list.Add(CurProfile.Gaming.DSC);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.AI_Vision && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AI_Vision);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AI_Vision);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AI_Vision);
				}
			}
			switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
			{
			case MonitorFactory.ModelType.MAG322URDFE16:
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ECOFriendly)
				{
					list.Add(CurProfile.Global.ECOFriendly);
				}
				break;
			case MonitorFactory.ModelType.MAG272URDFE16:
				if (GetUARTVersion() >= 21 && tempCMDs.GetCMDs().First().CmdType != CommandType.ECOFriendly)
				{
					list.Add(CurProfile.Global.ECOFriendly);
				}
				break;
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.AIDualMode && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.DSC)
			{
				list.Add(CurProfile.Global.AI_DualMode);
			}
			break;
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			list.Add(CurProfile.PanelResolutionType);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.CurMode);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.DSC && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Gaming.DSC);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Gaming.AI_Vision);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Image.DisplayHDR);
				list.Add(CurProfile.Global.TypeCPDCharge);
				list.Add(CurProfile.MSIOLEDCare.PixelShift);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetection);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionStartin);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionTimerequired);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetection);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetection);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetection);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.V_SplitDetection);
				list.Add(CurProfile.MSIOLEDCare.V_SplitDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.ProtectNotice);
			}
			break;
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			list.Add(CurProfile.PanelResolutionType);
			if (GetUARTVersion() >= 22 && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.CurMode);
			}
			list.Add(CurProfile.PanelResolutionType);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (GetUARTVersion() >= 21 && tempCMDs.GetCMDs().First().CmdType != CommandType.DSC && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Gaming.DSC);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Gaming.AI_Vision);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Image.DisplayHDR);
				list.Add(CurProfile.Global.TypeCPDCharge);
				list.Add(CurProfile.MSIOLEDCare.PixelShift);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetection);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionStartin);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionTimerequired);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetection);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetection);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetection);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.ProtectNotice);
			}
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (GetUARTVersion() >= 22 && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.CurMode);
			}
			list.Add(CurProfile.PanelResolutionType);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			if (GetUARTVersion() >= 21 && tempCMDs.GetCMDs().First().CmdType != CommandType.DSC && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Gaming.DSC);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Gaming.AI_Vision);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Image.DisplayHDR);
				list.Add(CurProfile.Global.TypeCPDCharge);
				list.Add(CurProfile.MSIOLEDCare.PixelShift);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetection);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionStartin);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionTimerequired);
				list.Add(CurProfile.MSIOLEDCare.StaticScreenDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetection);
				list.Add(CurProfile.MSIOLEDCare.MultiLogoDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetection);
				list.Add(CurProfile.MSIOLEDCare.TaskbarDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetection);
				list.Add(CurProfile.MSIOLEDCare.BoundaryDetectionReducingLevel);
				list.Add(CurProfile.MSIOLEDCare.ProtectNotice);
				if (deviceCoordinator.GetUARTVersion() >= 21)
				{
					list.Add(CurProfile.Global.HDMI2_1);
				}
			}
			break;
		case MonitorFactory.ModelType.MAG401QR:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (GetUARTVersion() <= 51 && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.DPOverClocking)
			{
				CurProfile.Global.DPOverClocking.ForCheck = true;
				list.Add(CurProfile.Global.DPOverClocking);
			}
			else
			{
				CurProfile.Global.DPOverClocking.ForCheck = false;
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.KVM);
			}
			break;
		case MonitorFactory.ModelType.MAG273CQR:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.DPOverClocking);
				list.Add(CurProfile.Global.KVM);
			}
			break;
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		{
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			PageFactory.ModeType type = CurProfile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
				{
					list.Add(CurProfile.Global.InputSource);
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			else
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				list.Add(CurProfile.RefreshRateHz);
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.AutoBrightnessControl && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.Perfessional.HDCR);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Perfessional.HDCR);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Perfessional.HDCR);
					}
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.Image.ScreenSize);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Image.ScreenSize);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Image.ScreenSize);
					}
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
				{
					list.Add(CurProfile.Global.InputSource);
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.PIPPBP.PIPPBPOff);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.PIPPBP.PIPPBPOff);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.PIPPBP.PIPPBPOff);
					}
				}
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.Gaming.OptixScope);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Gaming.OptixScope);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.Gaming.OptixScope);
					}
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.KVM);
			}
			break;
		}
		case MonitorFactory.ModelType.MPG341QR:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.AutoBrightnessControl && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Global.KVM);
			}
			break;
		case MonitorFactory.ModelType.MPG343CQR:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (monitorCtrlUnit.GetUARTVersion() > 16)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
				{
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
					{
						list.Add(CurProfile.FreeSyncStatus);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.FreeSyncStatus);
					}
					else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						list.Add(CurProfile.FreeSyncStatus);
					}
				}
			}
			else if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			break;
		case MonitorFactory.ModelType.PAG304CR2:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			break;
		case MonitorFactory.ModelType.AG321CQR:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0 && CurProfile.Gaming.LatencyFree.CmdValue == 1)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0 && CurProfile.Gaming.LatencyFree.CmdValue == 1)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.Perfessional.HDCR);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree)
			{
				list.Add(CurProfile.Image.ScreenSize);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree)
			{
				list.Add(CurProfile.PIPPBP.PIPPBPOff);
			}
			break;
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GameLatencyFree)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0 && CurProfile.Gaming.LatencyFree.CmdValue == 1)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0 && CurProfile.Gaming.LatencyFree.CmdValue == 1)
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.Perfessional.HDCR);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Image.ScreenSize);
			}
			break;
		case MonitorFactory.ModelType.MAG322CQRV:
			list.Add(CurProfile.FreeSyncStatus);
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				list.Add(CurProfile.Image.ScreenSize);
			}
			list.Add(CurProfile.PIPPBP.PIPPBPOff);
			break;
		case MonitorFactory.ModelType.MPG274URF_QD:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Gaming.AI_Vision);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Global.TypeCPDCharge);
			}
			break;
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.CurMode);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Gaming.AI_Vision);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Global.TypeCPDCharge);
			}
			break;
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			CurProfile.FreeSyncStatus.DelayTime = 0;
			CurProfile.RefreshRateHz.DelayTime = 0;
			list.Add(CurProfile.HDRStatus);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				list.Add(CurProfile.CurMode);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.AdaptiveSync);
				}
			}
			list.Add(CurProfile.RefreshRateHz);
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.HDCR && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Perfessional.HDCR);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Image.ScreenSize);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
			{
				list.Add(CurProfile.Global.InputSource);
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.OptixScope)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType != CommandType.ImageAntiBlur && tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize && tempCMDs.GetCMDs().First().CmdType != CommandType.PIPPBPOff)
			{
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.GamingMode && tempCMDs.GetCMDs().First().CmdType != CommandType.Perfessional)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
				else if (tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 0)
				{
					list.Add(CurProfile.Gaming.OptixScope);
				}
			}
			if (tempCMDs.GetCMDs().First().CmdType == CommandType.GamingMode || tempCMDs.GetCMDs().First().CmdType == CommandType.Perfessional)
			{
				list.Add(CurProfile.Gaming.AI_Vision);
				list.Add(CurProfile.Global.KVM);
				list.Add(CurProfile.Global.TypeCPDCharge);
			}
			break;
		default:
			if (deviceCoordinator.GetUARTVersion() >= 17)
			{
				CurProfile.FreeSyncStatus.DelayTime = 0;
				CurProfile.RefreshRateHz.DelayTime = 0;
				if (tempCMDs.GetCMDs().First().CmdType != CommandType.InputSource)
				{
					list.Add(CurProfile.Global.InputSource);
				}
				if (deviceCoordinator.GetCurrentModel() == 11)
				{
					list.Add(CurProfile.HDRStatus);
				}
				else
				{
					list.Add(CurProfile.FreeSyncStatus);
				}
				list.Add(CurProfile.RefreshRateHz);
				switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
				{
				case MonitorFactory.ModelType.MPG27CQ:
				case MonitorFactory.ModelType.MAG271CQR:
				case MonitorFactory.ModelType.MPG27CQ2:
				case MonitorFactory.ModelType.MAG321CQR:
				case MonitorFactory.ModelType.MAG321CURV:
				case MonitorFactory.ModelType.MAG322CQRV:
				case MonitorFactory.ModelType.MAG271CQP:
					list.Add(CurProfile.PIPPBP.PIPPBPOff);
					if (tempCMDs.GetCMDs().First().CmdType != CommandType.ScreenSize)
					{
						list.Add(CurProfile.Image.ScreenSize);
					}
					break;
				}
				list.Add(CurProfile.Gaming.GameTimer);
			}
			else
			{
				list.Add(CurProfile.Gaming.AdaptiveSync);
			}
			break;
		}
		foreach (BaseCmd item in list)
		{
			item.DelayTime = 200;
		}
		return list;
	}

	public void CheckFreeSyncStatusByFreeSyncSwitch()
	{
		CMDs cMDs = new CMDs();
		List<BaseCmd> list = new List<BaseCmd>();
		if (deviceCoordinator.GetCurrentModel() == 67)
		{
			list.Add(new BaseCmd
			{
				CmdType = CommandType.AdaptiveSync,
				DelayTime = 5000
			});
			list.Add(CurProfile.Global.ECOMode);
			list.Add(CurProfile.RefreshRateHz);
			cMDs.SetCMDs(list);
		}
		else if (deviceCoordinator.GetUARTVersion() == 49)
		{
			list.Add(new BaseCmd
			{
				CmdType = CommandType.AdaptiveSync,
				DelayTime = 5000
			});
			list.Add(CurProfile.Global.ECOMode);
			list.Add(CurProfile.RefreshRateHz);
			cMDs.SetCMDs(list);
		}
		else if (deviceCoordinator.GetUARTVersion() >= 17 && deviceCoordinator.GetUARTVersion() < 49)
		{
			switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
			{
			case MonitorFactory.ModelType.MPG273CQR:
			case MonitorFactory.ModelType.MPG273CQRX_QD:
			case MonitorFactory.ModelType.MPG323CQR:
			case MonitorFactory.ModelType.MAG301RF:
			case MonitorFactory.ModelType.MPG341QR:
			case MonitorFactory.ModelType.MPG321QRF_QD:
			case MonitorFactory.ModelType.MPG321UR_QD:
			case MonitorFactory.ModelType.MAG274QRX:
			case MonitorFactory.ModelType.MAG281URF:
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
				list.Add(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					DelayTime = 5000
				});
				break;
			default:
				list.Add(new BaseCmd
				{
					CmdType = CommandType.FreeSyncStatus,
					DelayTime = 5000
				});
				break;
			}
			list.Add(CurProfile.RefreshRateHz);
			cMDs.SetCMDs(list);
		}
		else if (deviceCoordinator.GetUARTVersion() > 49)
		{
			list.Add(new BaseCmd
			{
				CmdType = CommandType.AdaptiveSync,
				DelayTime = 5000
			});
			list.Add(CurProfile.RefreshRateHz);
			cMDs.SetCMDs(list);
		}
		else
		{
			cMDs.SetCMDs(CurProfile.Gaming.AdaptiveSync);
		}
		monitorCtrlUnit.SendAdaptiveSyncAfterCheckMonitorStatus(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public void RemoteCheckFreeSyncStatusByFreeSyncSwitch()
	{
		CMDs cMDs = new CMDs();
		if (deviceCoordinator.GetUARTVersion() >= 17)
		{
			List<BaseCmd> list = new List<BaseCmd>();
			list.Add(new BaseCmd
			{
				CmdType = CommandType.FreeSyncStatus,
				DelayTime = 5000
			});
			list.Add(CurProfile.RefreshRateHz);
			cMDs.SetCMDs(list);
		}
		else
		{
			cMDs.SetCMDs(CurProfile.Gaming.AdaptiveSync);
		}
		monitorCtrlUnit.SendAdaptiveSyncAfterCheckMonitorStatus(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public void ChangeCMD(CMDs cmds, ChangeCmdType type)
	{
		lock (CMDlock)
		{
			CurCmds = cmds;
			CurCmdsType = type;
			Console.WriteLine("ChangeCMD:" + type);
		}
	}

	public void ClearCMD()
	{
		lock (CMDlock)
		{
			CurCmds = null;
			CurCmdsType = ChangeCmdType.None;
		}
	}

	public void ChangeRemoteCMD(CMDs cmds, ChangeCmdType type)
	{
		IEnumerable<BaseCmd> enumerable = from c in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion())
			where c.CmdType == cmds.GetCMDs().First().CmdType
			select c;
		if (enumerable != null && enumerable.Count() != 0)
		{
			ChangePreRemoteCMD((int)enumerable.First().CmdType, enumerable.First().CmdValue);
		}
		lock (RemoteCMDlock)
		{
			RemoteCmds = cmds;
			RemoteCmdsType = type;
		}
	}

	public void ClearRemoteCMD()
	{
		ClearPreRemoteCMD();
		lock (RemoteCMDlock)
		{
			RemoteCmds = null;
			RemoteCmdsType = ChangeCmdType.None;
		}
	}

	public bool CheckSendingCmdStatus(List<BaseCmd> checkCMDs)
	{
		if (CurCmds != null)
		{
			if (CurCmdsType == ChangeCmdType.Profile)
			{
				CMDs cMDs = new CMDs();
				List<BaseCmd> list = new List<BaseCmd>();
				if (deviceCoordinator.GetCurrentModel() == 67)
				{
					BaseCmd baseCmd = checkCMDs.Find((BaseCmd c) => c.CmdType == CommandType.ECOMode);
					if (baseCmd != null && baseCmd.CmdValue == 1)
					{
						list.Add(new BaseCmd
						{
							CmdType = CommandType.ECOMode,
							CmdValue = 0,
							DelayTime = 2000
						});
					}
				}
				else if (deviceCoordinator.GetUARTVersion() == 49)
				{
					BaseCmd baseCmd2 = checkCMDs.Find((BaseCmd c) => c.CmdType == CommandType.ECOMode);
					if (baseCmd2 != null && baseCmd2.CmdValue == 1)
					{
						list.Add(new BaseCmd
						{
							CmdType = CommandType.ECOMode,
							CmdValue = 0,
							DelayTime = 2000
						});
					}
				}
				MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel();
				switch (currentModel)
				{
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
					list.AddRange(BuildPositionCMD(CommandType.ScreenAssistancePosition));
					if (CurProfile.Gaming.GameTimerEnabled == 1 && CurProfile.Gaming.GameTimerCounterLoc.CmdValue == 4)
					{
						list.AddRange(BuildPositionCMD(CommandType.AlarmClockCustomPosition));
					}
					if (CurProfile.Gaming.FPSCounter.CmdValue == 1 && CurProfile.Gaming.FPSCounterLoc.CmdValue == 4)
					{
						list.AddRange(BuildPositionCMD(CommandType.RefreshRateCustomPosition));
					}
					break;
				case MonitorFactory.ModelType.MAG281URV:
					list.AddRange(BuildPositionCMD(CommandType.ScreenAssistancePosition, 1000));
					if (CurProfile.Gaming.GameTimerEnabled == 1 && CurProfile.Gaming.GameTimerCounterLoc.CmdValue == 4)
					{
						list.AddRange(BuildPositionCMD(CommandType.AlarmClockCustomPosition, 1000));
					}
					if (CurProfile.Gaming.FPSCounter.CmdValue == 1 && CurProfile.Gaming.FPSCounterLoc.CmdValue == 4)
					{
						list.AddRange(BuildPositionCMD(CommandType.RefreshRateCustomPosition, 1000));
					}
					break;
				}
				monitorCtrlUnit.ResetProfileModeIndex(CurProfile.Type, CurProfile);
				list.AddRange(CurProfile.BuildSpecialCMD(currentModel, deviceCoordinator.GetUARTVersion(), monitorCtrlUnit.ConvertModeTypeToModeIndex(CurProfile.Type), monitorCtrlUnit.ConvertModeTypeToCmd(CurProfile.Type)));
				cMDs.SetCMDs(list);
				ChangeCMD(cMDs, ChangeCmdType.Profile);
			}
			switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
			{
			case MonitorFactory.ModelType.MAG270CR:
			case MonitorFactory.ModelType.MAG240CR:
			case MonitorFactory.ModelType.MAG271VCR:
			case MonitorFactory.ModelType.AG321CR:
			case MonitorFactory.ModelType.MAG245R:
			case MonitorFactory.ModelType.MAG275R:
			case MonitorFactory.ModelType.MAG301CR3:
			case MonitorFactory.ModelType.MAG245R2:
			case MonitorFactory.ModelType.MAG275R2:
				foreach (BaseCmd data3 in CurCmds.GetCMDs())
				{
					if (data3.CmdType != CommandType.ECOMode)
					{
						IEnumerable<BaseCmd> enumerable3 = from c in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion())
							where c.CmdType == data3.CmdType
							select c;
						if (enumerable3 != null && enumerable3.Count() != 0)
						{
							data3.CmdValue = enumerable3.First().CmdValue;
							data3.Enabled = enumerable3.First().Enabled;
						}
					}
				}
				break;
			case MonitorFactory.ModelType.MPG341CQR:
			case MonitorFactory.ModelType.MPG343CQR:
			case MonitorFactory.ModelType.AG321CQR:
			case MonitorFactory.ModelType.PAG304CR2:
				foreach (BaseCmd data2 in CurCmds.GetCMDs())
				{
					if (data2.CmdType != CommandType.ECOMode)
					{
						IEnumerable<BaseCmd> enumerable2 = from c in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion())
							where c.CmdType == data2.CmdType
							select c;
						if (enumerable2 != null && enumerable2.Count() != 0)
						{
							data2.CmdValue = enumerable2.First().CmdValue;
							data2.Enabled = enumerable2.First().Enabled;
						}
						if ((CurCmds.GetCMDs().First().CmdType == CommandType.ImageAntiBlur || CurCmds.GetCMDs().First().CmdType == CommandType.GameLatencyFree) && CurCmds.GetCMDs().First().CmdValue == 1)
						{
							CurProfile.PIPPBP.AudioSwitch.Enabled = false;
							CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
							AudioEnable = false;
						}
					}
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
			case MonitorFactory.ModelType.MAG272QP:
			case MonitorFactory.ModelType.MAG272CR:
			case MonitorFactory.ModelType.MAG322C:
			case MonitorFactory.ModelType.MAG301CR:
			case MonitorFactory.ModelType.MAG273:
			case MonitorFactory.ModelType.MAG273R:
			case MonitorFactory.ModelType.MAG274:
			case MonitorFactory.ModelType.MAG274R:
			case MonitorFactory.ModelType.MPG273CQR:
			case MonitorFactory.ModelType.MPG273CQRX_QD:
			case MonitorFactory.ModelType.MPG323CQR:
			case MonitorFactory.ModelType.MAG273CQR:
			case MonitorFactory.ModelType.MAG274QRF:
			case MonitorFactory.ModelType.MAG274QRF_QD:
			case MonitorFactory.ModelType.MAG324CP:
			case MonitorFactory.ModelType.MAG272CQP:
			case MonitorFactory.ModelType.MAG322CQP:
			case MonitorFactory.ModelType.MAG301RF:
			case MonitorFactory.ModelType.MPG341QR:
			case MonitorFactory.ModelType.MAG273R2:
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
				foreach (BaseCmd data in CurCmds.GetCMDs())
				{
					if (data.CmdType == CommandType.ECOMode)
					{
						continue;
					}
					IEnumerable<BaseCmd> enumerable = from c in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion())
						where c.CmdType == data.CmdType
						select c;
					if (enumerable == null || enumerable.Count() == 0)
					{
						continue;
					}
					if (CurProfile.HDRStatus.CmdValue == 1)
					{
						switch (enumerable.First().CmdType)
						{
						case CommandType.HDCR:
						case CommandType.EyeCare:
						case CommandType.ImageAntiBlur:
						case CommandType.Brightness:
						case CommandType.Contrast:
						case CommandType.Nightvision:
						case CommandType.AutoBrightnessCustom:
						case CommandType.AI_Vision:
							if (preCMD != null && enumerable.First().CmdType == preCMD.GetCMDs().First().CmdType)
							{
								data.CmdValue = preCMD.GetCMDs().First().CmdValue;
							}
							data.Enabled = enumerable.First().Enabled;
							Console.WriteLine("Check Pre command");
							break;
						case CommandType.ColorTemperature:
							if (preCMD != null && enumerable.First().CmdType == preCMD.GetCMDs().First().CmdType)
							{
								if (preCMD.GetCMDs().First().CmdValue == 0)
								{
									data.CmdValue = 1;
								}
								else if (preCMD.GetCMDs().First().CmdValue == 1)
								{
									data.CmdValue = 0;
								}
								else
								{
									data.CmdValue = preCMD.GetCMDs().First().CmdValue;
								}
							}
							data.Enabled = enumerable.First().Enabled;
							break;
						case CommandType.Color:
							if (preCMD != null && enumerable.First().CmdType == preCMD.GetCMDs().First().CmdType)
							{
								int[] array = HundredNumberIn(preCMD.GetCMDs().First().CmdValue).ToArray();
								if (array.Count() <= 2)
								{
									CurProfile.Image.ColorR.CmdValue = 0;
								}
								else
								{
									CurProfile.Image.ColorR.CmdValue = array[2];
								}
								if (array.Count() <= 1)
								{
									CurProfile.Image.ColorG.CmdValue = 0;
								}
								else
								{
									CurProfile.Image.ColorG.CmdValue = array[1];
								}
								if (array.Count() <= 0)
								{
									CurProfile.Image.ColorB.CmdValue = 0;
								}
								else
								{
									CurProfile.Image.ColorB.CmdValue = array[0];
								}
								data.CmdValue = preCMD.GetCMDs().First().CmdValue;
								data.Enabled = enumerable.First().Enabled;
							}
							break;
						default:
							data.CmdValue = enumerable.First().CmdValue;
							data.Enabled = enumerable.First().Enabled;
							break;
						case CommandType.ECOFriendly:
							break;
						}
						continue;
					}
					switch (enumerable.First().CmdType)
					{
					case CommandType.ResponseTime:
						if (preCMD != null && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 1 && enumerable.First().CmdType == preCMD.GetCMDs().First().CmdType)
						{
							data.CmdValue = preCMD.GetCMDs().First().CmdValue;
						}
						else
						{
							data.CmdValue = enumerable.First().CmdValue;
						}
						data.Enabled = enumerable.First().Enabled;
						break;
					default:
						data.CmdValue = enumerable.First().CmdValue;
						data.Enabled = enumerable.First().Enabled;
						break;
					case CommandType.ECOFriendly:
						break;
					}
					if (CurCmds.GetCMDs().First().CmdType == CommandType.ScreenSize)
					{
						string text = GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.ValueConvertToItem(CurCmds.GetCMDs().First().CmdValue);
						if ((text.Equals("24.5\"") || text.Equals("27\"")) && CurProfile.PIPPBP.PIPPBPOff.CmdValue != 0)
						{
							CurCmds.GetCMDs().First().CmdValue = CurProfile.Image.ScreenSize.CmdValue;
							CurCmds.GetCMDs().First().Enabled = false;
						}
					}
				}
				break;
			}
			monitorCtrlUnit.AfterCheckingSendCMD(CurCmds, monitorCtrlUnit.GetMonitorIndex());
			foreach (BaseCmd cMD in CurCmds.GetCMDs())
			{
				UpdateBehavior(cMD.CmdType, cMD.CmdValue);
			}
			return true;
		}
		return false;
	}

	public void CheckRemoteSendingCmdStatus(List<BaseCmd> checkCMDs)
	{
		if (RemoteCmds == null)
		{
			return;
		}
		if (RemoteCmdsType == ChangeCmdType.Profile)
		{
			CMDs cMDs = new CMDs();
			List<BaseCmd> list = new List<BaseCmd>();
			BaseCmd baseCmd = checkCMDs.Find((BaseCmd c) => c.CmdType == CommandType.ECOMode);
			if (deviceCoordinator.GetCurrentModel() == 67)
			{
				if (baseCmd != null && baseCmd.CmdValue == 1)
				{
					list.Add(new BaseCmd
					{
						CmdType = CommandType.ECOMode,
						CmdValue = 0,
						DelayTime = 2000
					});
				}
			}
			else if (deviceCoordinator.GetUARTVersion() == 49 && baseCmd != null && baseCmd.CmdValue == 1)
			{
				list.Add(new BaseCmd
				{
					CmdType = CommandType.ECOMode,
					CmdValue = 0,
					DelayTime = 2000
				});
			}
			MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel();
			switch (currentModel)
			{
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
				list.AddRange(BuildPositionCMD(CommandType.ScreenAssistancePosition));
				if (CurProfile.Gaming.GameTimerEnabled == 1 && CurProfile.Gaming.GameTimerCounterLoc.CmdValue == 4)
				{
					list.AddRange(BuildPositionCMD(CommandType.AlarmClockCustomPosition));
				}
				if (CurProfile.Gaming.FPSCounter.CmdValue == 1 && CurProfile.Gaming.FPSCounterLoc.CmdValue == 4)
				{
					list.AddRange(BuildPositionCMD(CommandType.RefreshRateCustomPosition));
				}
				break;
			case MonitorFactory.ModelType.MAG281URV:
				list.AddRange(BuildPositionCMD(CommandType.ScreenAssistancePosition, 1000));
				if (CurProfile.Gaming.GameTimerEnabled == 1 && CurProfile.Gaming.GameTimerCounterLoc.CmdValue == 4)
				{
					list.AddRange(BuildPositionCMD(CommandType.AlarmClockCustomPosition, 1000));
				}
				if (CurProfile.Gaming.FPSCounter.CmdValue == 1 && CurProfile.Gaming.FPSCounterLoc.CmdValue == 4)
				{
					list.AddRange(BuildPositionCMD(CommandType.RefreshRateCustomPosition, 1000));
				}
				break;
			}
			monitorCtrlUnit.ResetProfileModeIndex(CurProfile.Type, CurProfile);
			list.AddRange(CurProfile.BuildSpecialCMD(currentModel, deviceCoordinator.GetUARTVersion(), monitorCtrlUnit.ConvertModeTypeToModeIndex(CurProfile.Type), monitorCtrlUnit.ConvertModeTypeToCmd(CurProfile.Type)));
			cMDs.SetCMDs(list);
			ChangeRemoteCMD(cMDs, ChangeCmdType.Profile);
		}
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			foreach (BaseCmd data3 in RemoteCmds.GetCMDs())
			{
				IEnumerable<BaseCmd> enumerable3 = from c in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion())
					where c.CmdType == data3.CmdType
					select c;
				if (enumerable3 != null && enumerable3.Count() != 0 && !enumerable3.First().Enabled)
				{
					data3.CmdValue = enumerable3.First().CmdValue;
					data3.Enabled = enumerable3.First().Enabled;
				}
			}
			break;
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			foreach (BaseCmd data2 in RemoteCmds.GetCMDs())
			{
				IEnumerable<BaseCmd> enumerable2 = from c in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion())
					where c.CmdType == data2.CmdType
					select c;
				if (enumerable2 != null && enumerable2.Count() != 0 && !enumerable2.First().Enabled)
				{
					data2.CmdValue = enumerable2.First().CmdValue;
					data2.Enabled = enumerable2.First().Enabled;
				}
				if ((RemoteCmds.GetCMDs().First().CmdType == CommandType.ImageAntiBlur || RemoteCmds.GetCMDs().First().CmdType == CommandType.GameLatencyFree) && RemoteCmds.GetCMDs().First().CmdValue == 1)
				{
					CurProfile.PIPPBP.AudioSwitch.Enabled = false;
					CurProfile.PIPPBP.DisplaySwitch.Enabled = false;
					AudioEnable = false;
				}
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
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG273R2:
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
			foreach (BaseCmd data in RemoteCmds.GetCMDs())
			{
				IEnumerable<BaseCmd> enumerable = from c in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion())
					where c.CmdType == data.CmdType
					select c;
				if (enumerable == null || enumerable.Count() == 0 || enumerable.First().Enabled)
				{
					continue;
				}
				if (CurProfile.HDRStatus.CmdValue == 1)
				{
					switch (enumerable.First().CmdType)
					{
					case CommandType.HDCR:
					case CommandType.EyeCare:
					case CommandType.ImageAntiBlur:
					case CommandType.Brightness:
					case CommandType.Contrast:
					case CommandType.ColorTemperature:
					case CommandType.Nightvision:
					case CommandType.AutoBrightnessCustom:
						if (preRemoteCMD != null && enumerable.First().CmdType == preRemoteCMD.GetCMDs().First().CmdType)
						{
							data.CmdValue = preRemoteCMD.GetCMDs().First().CmdValue;
						}
						data.Enabled = enumerable.First().Enabled;
						break;
					default:
						data.CmdValue = enumerable.First().CmdValue;
						data.Enabled = enumerable.First().Enabled;
						break;
					case CommandType.ECOFriendly:
						break;
					}
					continue;
				}
				switch (enumerable.First().CmdType)
				{
				case CommandType.ResponseTime:
					if (preRemoteCMD != null && CurProfile.Perfessional.ImageAntiBlur.CmdValue == 1 && enumerable.First().CmdType == preRemoteCMD.GetCMDs().First().CmdType)
					{
						data.CmdValue = preRemoteCMD.GetCMDs().First().CmdValue;
					}
					else
					{
						data.CmdValue = enumerable.First().CmdValue;
					}
					data.Enabled = enumerable.First().Enabled;
					break;
				default:
					data.CmdValue = enumerable.First().CmdValue;
					data.Enabled = enumerable.First().Enabled;
					break;
				case CommandType.ECOFriendly:
					break;
				}
				if (RemoteCmds.GetCMDs().First().CmdType == CommandType.ScreenSize)
				{
					string text = GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.ValueConvertToItem(RemoteCmds.GetCMDs().First().CmdValue);
					if ((text.Equals("24.5\"") || text.Equals("27\"")) && CurProfile.PIPPBP.PIPPBPOff.CmdValue != 0)
					{
						RemoteCmds.GetCMDs().First().CmdValue = CurProfile.Image.ScreenSize.CmdValue;
						RemoteCmds.GetCMDs().First().Enabled = false;
					}
				}
			}
			break;
		}
		monitorCtrlUnit.RemoteAfterCheckingSendCMD(RemoteCmds, monitorCtrlUnit.GetMonitorIndex());
		foreach (BaseCmd cMD in RemoteCmds.GetCMDs())
		{
			UpdateBehavior(cMD.CmdType, cMD.CmdValue);
		}
	}

	public bool CheckSendingAdaptiveSync()
	{
		CMDs cMDs = new CMDs();
		switch (GetCurentModel())
		{
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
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
			if (CurProfile.Gaming.AdaptiveSync.CmdValue == 1)
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 0,
					DelayTime = 2000
				});
			}
			else
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 1,
					DelayTime = 2000
				});
			}
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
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
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
			if (CurProfile.Gaming.AdaptiveSync.CmdValue == 1)
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 0
				});
			}
			else
			{
				CurProfile.Gaming.LatencyFree.Enabled = true;
				CurProfile.Gaming.LatencyFree.CmdValue = 1;
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 1
				});
			}
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
			break;
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG2732:
			if (CurProfile.Gaming.AdaptiveSync.CmdValue == 1)
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 0,
					DelayTime = 1000
				});
			}
			else
			{
				CurProfile.Gaming.LatencyFree.Enabled = true;
				CurProfile.Gaming.LatencyFree.CmdValue = 1;
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 1,
					DelayTime = 1000
				});
			}
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
			break;
		default:
			if (CurProfile.Gaming.AdaptiveSync.CmdValue == 1)
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 0
				});
			}
			else
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 1
				});
			}
			if (deviceCoordinator.GetUARTVersion() < 19)
			{
				if (CurProfile.Global.InputSource.CmdValue == 2)
				{
					monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
					return true;
				}
				return false;
			}
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
			return true;
		}
		return true;
	}

	public bool CheckRemoteSendingAdaptiveSync()
	{
		CMDs cMDs = new CMDs();
		switch (GetCurentModel())
		{
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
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
			if (CurProfile.Gaming.AdaptiveSync.CmdValue == 1)
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 0,
					DelayTime = 2000
				});
			}
			else
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 1,
					DelayTime = 2000
				});
			}
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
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
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
			if (CurProfile.Gaming.AdaptiveSync.CmdValue == 1)
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 0
				});
			}
			else
			{
				CurProfile.Gaming.LatencyFree.Enabled = true;
				CurProfile.Gaming.LatencyFree.CmdValue = 1;
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 1
				});
			}
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
			break;
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG2732:
			if (CurProfile.Gaming.AdaptiveSync.CmdValue == 1)
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 0,
					DelayTime = 1000
				});
			}
			else
			{
				CurProfile.Gaming.LatencyFree.Enabled = true;
				CurProfile.Gaming.LatencyFree.CmdValue = 1;
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 1,
					DelayTime = 1000
				});
			}
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
			break;
		default:
			if (CurProfile.Gaming.AdaptiveSync.CmdValue == 1)
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 0
				});
			}
			else
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.AdaptiveSync,
					CmdValue = 1
				});
			}
			if (deviceCoordinator.GetUARTVersion() < 19)
			{
				if (CurProfile.Global.InputSource.CmdValue == 2)
				{
					monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
					return true;
				}
				return false;
			}
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
			return true;
		}
		return true;
	}

	public void SyncGetCommandValue(List<BaseCmd> cmds)
	{
		foreach (BaseCmd cmd in cmds)
		{
			foreach (BaseCmd item in CurProfile.BuildAllCMD((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
			{
				if (item.CmdType != cmd.CmdType)
				{
					continue;
				}
				if (cmd.CmdType == CommandType.CurMode)
				{
					if (CurProfile.Type == ConvertModeType(cmd.CmdValue))
					{
						item.CmdValue = cmd.CmdValue;
					}
				}
				else
				{
					item.CmdValue = cmd.CmdValue;
				}
				break;
			}
		}
	}

	public bool CheckFreeSyncEnabled(CommandType type, int value)
	{
		switch (GetCurentModel())
		{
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
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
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
			UpdateBehavior(type, value);
			return true;
		default:
			if (deviceCoordinator.GetUARTVersion() >= 17)
			{
				UpdateBehavior(type, value);
				return true;
			}
			if (type == CommandType.AdaptiveSync)
			{
				UpdateBehavior(type, value);
				return true;
			}
			return false;
		}
	}

	public void SyncFreeSyncStatus()
	{
		switch (GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG321QRF_QD:
		{
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			PageFactory.ModeType type = CurProfile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
				UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
				UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
				UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
				UpdateBehavior(CurProfile.Global.DPOverClocking.CmdType, CurProfile.Global.DPOverClocking.CmdValue);
				break;
			}
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Global.AutoBrightnessControl.CmdType, CurProfile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(CurProfile.Global.AmbientRGBLight.CmdType, CurProfile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(CurProfile.Global.DPOverClocking.CmdType, CurProfile.Global.DPOverClocking.CmdValue);
			if (deviceCoordinator.GetUARTVersion() >= 54)
			{
				UpdateBehavior(CurProfile.Image.LocalDimming.CmdType, CurProfile.Image.LocalDimming.CmdValue);
			}
			break;
		}
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		{
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			PageFactory.ModeType type = CurProfile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
				UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
				UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
				UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
				break;
			}
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Global.AutoBrightnessControl.CmdType, CurProfile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(CurProfile.Global.AmbientRGBLight.CmdType, CurProfile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			if (deviceCoordinator.GetUARTVersion() >= 54)
			{
				UpdateBehavior(CurProfile.Image.LocalDimming.CmdType, CurProfile.Image.LocalDimming.CmdValue);
			}
			break;
		}
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Global.AutoBrightnessControl.CmdType, CurProfile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(CurProfile.Global.AmbientRGBLight.CmdType, CurProfile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AI_Vision.CmdType, CurProfile.Gaming.AI_Vision.CmdValue);
			if (GetUARTVersion() >= 21)
			{
				UpdateBehavior(CurProfile.Gaming.DSC.CmdType, CurProfile.Gaming.DSC.CmdValue);
				UpdateBehavior(CurProfile.Global.HDMI2_1.CmdType, CurProfile.Global.HDMI2_1.CmdValue);
			}
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AI_Vision.CmdType, CurProfile.Gaming.AI_Vision.CmdValue);
			if (GetUARTVersion() >= 21)
			{
				UpdateBehavior(CurProfile.Gaming.DSC.CmdType, CurProfile.Gaming.DSC.CmdValue);
				UpdateBehavior(CurProfile.Global.HDMI2_1.CmdType, CurProfile.Global.HDMI2_1.CmdValue);
			}
			UpdateBehavior(CurProfile.PanelResolutionType.CmdType, CurProfile.PanelResolutionType.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AI_Vision.CmdType, CurProfile.Gaming.AI_Vision.CmdValue);
			if (GetUARTVersion() >= 21)
			{
				UpdateBehavior(CurProfile.Gaming.DSC.CmdType, CurProfile.Gaming.DSC.CmdValue);
			}
			UpdateBehavior(CurProfile.PanelResolutionType.CmdType, CurProfile.PanelResolutionType.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AI_Vision.CmdType, CurProfile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(CurProfile.Gaming.DSC.CmdType, CurProfile.Gaming.DSC.CmdValue);
			UpdateBehavior(CurProfile.Global.HDMI2_1.CmdType, CurProfile.Global.HDMI2_1.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AI_Vision.CmdType, CurProfile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(CurProfile.Gaming.DSC.CmdType, CurProfile.Gaming.DSC.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AI_Vision.CmdType, CurProfile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(CurProfile.Gaming.DSC.CmdType, CurProfile.Gaming.DSC.CmdValue);
			UpdateBehavior(CurProfile.PanelResolutionType.CmdType, CurProfile.PanelResolutionType.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG401QR:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			if (GetUARTVersion() <= 51)
			{
				UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			}
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Global.DPOverClocking.CmdType, CurProfile.Global.DPOverClocking.CmdValue);
			UpdateBehavior(CurProfile.Gaming.Crosshair.CmdType, CurProfile.Gaming.Crosshair.CmdValue);
			UpdateBehavior(CurProfile.Gaming.GameTimer.CmdType, CurProfile.Gaming.GameTimer.CmdValue);
			UpdateBehavior(CurProfile.Gaming.FPSCounter.CmdType, CurProfile.Gaming.FPSCounter.CmdValue);
			UpdateBehavior(CurProfile.Global.Information.CmdType, CurProfile.Global.Information.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG273CQR:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		{
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			PageFactory.ModeType type = CurProfile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
				UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
				UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
				UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
				break;
			}
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Global.AutoBrightnessControl.CmdType, CurProfile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(CurProfile.Global.AmbientRGBLight.CmdType, CurProfile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			break;
		}
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AdaptiveSync.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG321QR_QD:
		{
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			PageFactory.ModeType type = CurProfile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
				UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
				break;
			}
			UpdateBehavior(CurProfile.Gaming.AdaptiveSync.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			break;
		}
		case MonitorFactory.ModelType.MPG273CQR_QD:
		{
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			PageFactory.ModeType type = CurProfile.Type;
			if ((uint)(type - 12) <= 2u)
			{
				UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
				break;
			}
			UpdateBehavior(CurProfile.Gaming.AdaptiveSync.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Global.AutoBrightnessControl.CmdType, CurProfile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(CurProfile.Global.AmbientRGBLight.CmdType, CurProfile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			break;
		}
		case MonitorFactory.ModelType.MPG341QR:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Global.AutoBrightnessControl.CmdType, CurProfile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(CurProfile.Global.AmbientRGBLight.CmdType, CurProfile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AI_Vision.CmdType, CurProfile.Gaming.AI_Vision.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AI_Vision.CmdType, CurProfile.Gaming.AI_Vision.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG343CQR:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.FreeSyncStatus.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Gaming.LatencyFree.CmdType, CurProfile.Gaming.LatencyFree.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.PAG304CR2:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.FreeSyncStatus.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Gaming.LatencyFree.CmdType, CurProfile.Gaming.LatencyFree.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.AG321CQR:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.FreeSyncStatus.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Gaming.LatencyFree.CmdType, CurProfile.Gaming.LatencyFree.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG341CQRV:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Gaming.LatencyFree.CmdType, CurProfile.Gaming.LatencyFree.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG321CURV:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG322CQRV:
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.FreeSyncStatus.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Gaming.LatencyFree.CmdType, CurProfile.Gaming.LatencyFree.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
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
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			if (deviceCoordinator.GetUARTVersion() >= 48)
			{
				UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			}
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG2732:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Global.ECOMode.CmdType, CurProfile.Global.ECOMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG281URV:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG301CR3:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AdaptiveSync.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Global.AutoBrightnessControl.CmdType, CurProfile.Global.AutoBrightnessControl.CmdValue);
			UpdateBehavior(CurProfile.Global.AmbientRGBLight.CmdType, CurProfile.Global.AmbientRGBLight.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
			UpdateBehavior(CurProfile.Gaming.AdaptiveSync.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Global.ECOMode.CmdType, CurProfile.Global.ECOMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			UpdateBehavior(CurProfile.Gaming.AdaptiveSync.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG251RX:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			if (deviceCoordinator.GetUARTVersion() < 49)
			{
				UpdateBehavior(CurProfile.Global.ECOFriendly.CmdType, CurProfile.Global.ECOFriendly.CmdValue);
			}
			break;
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.FreeSyncStatus.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Gaming.LatencyFree.CmdType, CurProfile.Gaming.LatencyFree.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AI_Vision.CmdType, CurProfile.Gaming.AI_Vision.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG242RX60N:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AI_Vision.CmdType, CurProfile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(CurProfile.Gaming.DSC.CmdType, CurProfile.Gaming.DSC.CmdValue);
			UpdateBehavior(CurProfile.PanelResolutionType.CmdType, CurProfile.PanelResolutionType.CmdValue);
			UpdateBehavior(CurProfile.Global.ECOFriendly.CmdType, CurProfile.Global.ECOFriendly.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG346CQRFX24:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AI_Vision.CmdType, CurProfile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(CurProfile.Gaming.DSC.CmdType, CurProfile.Gaming.DSC.CmdValue);
			UpdateBehavior(CurProfile.PanelResolutionType.CmdType, CurProfile.PanelResolutionType.CmdValue);
			UpdateBehavior(CurProfile.Global.InputSource.CmdType, CurProfile.Global.InputSource.CmdValue);
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AI_Vision.CmdType, CurProfile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(CurProfile.Gaming.DSC.CmdType, CurProfile.Gaming.DSC.CmdValue);
			UpdateBehavior(CurProfile.PanelResolutionType.CmdType, CurProfile.PanelResolutionType.CmdValue);
			UpdateBehavior(CurProfile.Global.AI_DualMode.CmdType, CurProfile.Global.AI_DualMode.CmdValue);
			break;
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			UpdateBehavior(CurProfile.HDRStatus.CmdType, CurProfile.HDRStatus.CmdValue);
			UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			UpdateBehavior(CurProfile.Image.ScreenSize.CmdType, CurProfile.Image.ScreenSize.CmdValue);
			UpdateBehavior(CurProfile.RefreshRateHz.CmdType, CurProfile.RefreshRateHz.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.ImageAntiBlur.CmdType, CurProfile.Perfessional.ImageAntiBlur.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.HDCR.CmdType, CurProfile.Perfessional.HDCR.CmdValue);
			UpdateBehavior(CurProfile.PIPPBP.PIPPBPOff.CmdType, CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			UpdateBehavior(CurProfile.Gaming.OptixScope.CmdType, CurProfile.Gaming.OptixScope.CmdValue);
			UpdateBehavior(CurProfile.CurMode.CmdType, CurProfile.CurMode.CmdValue);
			UpdateBehavior(CurProfile.Perfessional.EyeCare.CmdType, CurProfile.Perfessional.EyeCare.CmdValue);
			UpdateBehavior(CurProfile.Gaming.AI_Vision.CmdType, CurProfile.Gaming.AI_Vision.CmdValue);
			UpdateBehavior(CurProfile.Gaming.DSC.CmdType, CurProfile.Gaming.DSC.CmdValue);
			UpdateBehavior(CurProfile.PanelResolutionType.CmdType, CurProfile.PanelResolutionType.CmdValue);
			UpdateBehavior(CurProfile.Global.AI_DualMode.CmdType, CurProfile.Global.AI_DualMode.CmdValue);
			UpdateBehavior(CurProfile.Image.LocalDimming.CmdType, CurProfile.Image.LocalDimming.CmdValue);
			break;
		default:
			if (deviceCoordinator.GetUARTVersion() >= 17)
			{
				UpdateBehavior(CurProfile.Global.InputSource.CmdType, CurProfile.Global.InputSource.CmdValue);
				UpdateBehavior(CurProfile.FreeSyncStatus.CmdType, CurProfile.FreeSyncStatus.CmdValue);
			}
			else
			{
				UpdateBehavior(CurProfile.Global.InputSource.CmdType, CurProfile.Global.InputSource.CmdValue);
				UpdateBehavior(CurProfile.Gaming.AdaptiveSync.CmdType, CurProfile.Gaming.AdaptiveSync.CmdValue);
			}
			break;
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			break;
		}
	}

	public void SendMessageToClient(Package.ConnectType connectType, CommandType commandType, string commandValue)
	{
		monitorCtrlUnit.SendMessageToClient(connectType, commandType, commandValue);
	}

	public void ChangeRemoteCheckStatus(GamingMonitor.Monitor.Remote.Unit.RemoteStatus status)
	{
		monitorCtrlUnit.ChangeRemoteCheckStatus(status);
	}

	public void SendStatusMessageToClient(GamingMonitor.Monitor.Remote.Unit.RemoteStatus status, Package.ConnectType connectType, CommandType commandType, string commandValue)
	{
		monitorCtrlUnit.ChangeRemoteCheckStatus(status);
		monitorCtrlUnit.SendMessageToClient(connectType, commandType, commandValue);
	}

	public void SetRefreshRateValue(int value)
	{
		monitorCtrlUnit.SetRefreshRateValue(value);
	}

	public int GetRefreshRateValue()
	{
		return monitorCtrlUnit.GetRefreshRateValue();
	}

	public void SetScreenAssistanceStatus(int value)
	{
		if (value != 0)
		{
			CurProfile.Gaming.CrosshairEnable.CmdValue = 1;
		}
		else
		{
			CurProfile.Gaming.CrosshairEnable.CmdValue = 0;
		}
	}

	public void RemoteStopCrosshair()
	{
		if (CurProfile.Gaming.CrosshairEnable.CmdValue != 0)
		{
			CurProfile.Gaming.CrosshairEnable.CmdValue = 0;
			CMDs cMDs = new CMDs();
			cMDs.SetCMDs(CurProfile.Gaming.CrosshairEnable);
			monitorCtrlUnit.SendRemoteCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
		}
	}

	public bool EnableOSDBehavior_FW17()
	{
		if (monitorCtrlUnit.GetUARTVersion() < 17)
		{
			return false;
		}
		return true;
	}

	public void ClearHDRStatus(ProfileInfo profile)
	{
		MonitorFactory.ModelType curentModel = GetCurentModel();
		switch (curentModel)
		{
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
			profile.HDRStatus.CmdValue = 0;
			{
				foreach (BaseCmd item in profile.BuildAllCMD(curentModel, deviceCoordinator.GetUARTVersion()))
				{
					item.Visible = true;
				}
				break;
			}
		}
	}

	public void CheckProfileData(ProfileInfo profile)
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel();
		switch (currentModel)
		{
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
			profile.HDRStatus.CmdValue = 0;
			break;
		}
		foreach (BaseCmd item in profile.BuildGetCommand(currentModel, deviceCoordinator.GetUARTVersion()))
		{
			item.Visible = true;
			item.Enabled = true;
			if (item.CmdValue < 0)
			{
				item.CmdValue = 0;
			}
		}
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

	public void SetHDRVisible(bool enable)
	{
		HDRVisible = enable;
	}

	public void SetStandardBtnHeight(int value)
	{
		StandardBtnHeight = value;
	}

	public void SetECOModeVisible(bool enable)
	{
		ECOModeVisible = enable;
	}

	public void SyncPIPPBPStatus()
	{
		monitorCtrlUnit.SetPIPPBP(CurProfile.PIPPBP, CurProfile.Global.InputSource.CmdValue);
	}

	public void SyncPIPPosValue()
	{
		PIPPosX = CurProfile.PIPPBP.PIPPX;
		PIPPosY = CurProfile.PIPPBP.PIPPY;
	}

	public void GetPIPPBPStatus()
	{
		CurProfile.PIPPBP.PIPPBPOff.CmdValue = monitorCtrlUnit.GetPIPPBP().PIPPBPOff.CmdValue;
		CurProfile.PIPPBP.PIPSource.CmdValue = monitorCtrlUnit.GetPIPPBP().PIPSource.CmdValue;
		CurProfile.PIPPBP.PBPSource.CmdValue = monitorCtrlUnit.GetPIPPBP().PBPSource.CmdValue;
		CurProfile.PIPPBP.P1Source.CmdValue = monitorCtrlUnit.GetPIPPBP().P1Source.CmdValue;
		CurProfile.PIPPBP.P2Source.CmdValue = monitorCtrlUnit.GetPIPPBP().P2Source.CmdValue;
		CurProfile.PIPPBP.P3Source.CmdValue = monitorCtrlUnit.GetPIPPBP().P3Source.CmdValue;
		CurProfile.PIPPBP.P4Source.CmdValue = monitorCtrlUnit.GetPIPPBP().P4Source.CmdValue;
		CurProfile.PIPPBP.PIPLoc.CmdValue = monitorCtrlUnit.GetPIPPBP().PIPLoc.CmdValue;
		CurProfile.PIPPBP.PIPSize.CmdValue = monitorCtrlUnit.GetPIPPBP().PIPSize.CmdValue;
		CurProfile.PIPPBP.PBPMode.CmdValue = monitorCtrlUnit.GetPIPPBP().PBPMode.CmdValue;
		CurProfile.PIPPBP.PIPPX = monitorCtrlUnit.GetPIPPBP().PIPPX;
		CurProfile.PIPPBP.PIPPY = monitorCtrlUnit.GetPIPPBP().PIPPY;
		PIPPosX = monitorCtrlUnit.GetPIPPBP().PIPPX;
		PIPPosY = monitorCtrlUnit.GetPIPPBP().PIPPY;
		CurProfile.Global.InputSource.CmdValue = monitorCtrlUnit.GetInputSourceStatus();
		CurProfile.PIPPBP.PBPSource1.CmdValue = monitorCtrlUnit.GetPIPPBP().PBPSource1.CmdValue;
		CurProfile.PIPPBP.PBPSource2.CmdValue = monitorCtrlUnit.GetPIPPBP().PBPSource2.CmdValue;
	}

	public bool GetSending()
	{
		return monitorCtrlUnit.GetSending();
	}

	public void OnLoadIconPos(Dictionary<string, List<IconPosition>> datas)
	{
		monitorCtrlUnit.LoadModelIconPosData(datas);
	}

	public Dictionary<string, List<IconPosition>> OnSaveIconPos()
	{
		return monitorCtrlUnit.GetModeIconPosDatas();
	}

	public void UpdateIconPos()
	{
		if (CurProfile != null)
		{
			ScreenAssistancePosX = monitorCtrlUnit.GetIconPosX(CurProfile, CommandType.ScreenAssistancePosition);
			ScreenAssistancePosY = monitorCtrlUnit.GetIconPosY(CurProfile, CommandType.ScreenAssistancePosition);
			AlarmClockPosX = monitorCtrlUnit.GetIconPosX(CurProfile, CommandType.AlarmClockCustomPosition);
			AlarmClockPosY = monitorCtrlUnit.GetIconPosY(CurProfile, CommandType.AlarmClockCustomPosition);
			RefreshRatePosX = monitorCtrlUnit.GetIconPosX(CurProfile, CommandType.RefreshRateCustomPosition);
			RefreshRatePosY = monitorCtrlUnit.GetIconPosY(CurProfile, CommandType.RefreshRateCustomPosition);
			PIPPosX = monitorCtrlUnit.GetIconPosX(CurProfile, CommandType.PIPCustomPosition);
			PIPPosY = monitorCtrlUnit.GetIconPosY(CurProfile, CommandType.PIPCustomPosition);
			OSDMemuPosX = monitorCtrlUnit.GetIconPosX(CurProfile, CommandType.OSDPosition);
			OSDMemuPosY = monitorCtrlUnit.GetIconPosY(CurProfile, CommandType.OSDPosition);
			PreScreenAssistancePosX = ScreenAssistancePosX;
			PreScreenAssistancePosY = ScreenAssistancePosY;
			PreAlarmClockPosX = AlarmClockPosX;
			PreAlarmClockPosY = AlarmClockPosY;
			PreRefreshRatePosX = RefreshRatePosX;
			PreRefreshRatePosY = RefreshRatePosY;
			PrePIPPosX = PIPPosX;
			PrePIPPosY = PIPPosY;
			PreOSDMemuPosX = OSDMemuPosX;
			PreOSDMemuPosY = OSDMemuPosY;
		}
	}

	public void OnSetIconPosX(int _value, CommandType type)
	{
		switch (type)
		{
		case CommandType.OSDPosition:
			OSDMemuPosX += _value;
			if (OSDMemuPosX < 0)
			{
				OSDMemuPosX = 0;
			}
			if (OSDMemuPosX > OSDMemuPosXMax)
			{
				OSDMemuPosX = OSDMemuPosXMax;
			}
			break;
		case CommandType.ScreenAssistancePosition:
			ScreenAssistancePosX += _value;
			if (ScreenAssistancePosX < 0)
			{
				ScreenAssistancePosX = 0;
			}
			if (ScreenAssistancePosX > ScreenAssistancePosXMax)
			{
				ScreenAssistancePosX = ScreenAssistancePosXMax;
			}
			break;
		case CommandType.AlarmClockCustomPosition:
			AlarmClockPosX += _value;
			if (AlarmClockPosX < 0)
			{
				AlarmClockPosX = 0;
			}
			if (AlarmClockPosX > AlarmClockPosXMax)
			{
				AlarmClockPosX = AlarmClockPosXMax;
			}
			break;
		case CommandType.RefreshRateCustomPosition:
			RefreshRatePosX += _value;
			if (RefreshRatePosX < 0)
			{
				RefreshRatePosX = 0;
			}
			if (RefreshRatePosX > RefreshRatePosXMax)
			{
				RefreshRatePosX = RefreshRatePosXMax;
			}
			break;
		case CommandType.PIPCustomPosition:
			PIPPosX += _value;
			if (PIPPosX < 0)
			{
				PIPPosX = 0;
			}
			if (PIPPosX > PIPPosXMax)
			{
				PIPPosX = PIPPosXMax;
			}
			break;
		}
	}

	public void OnSetIconPosY(int _value, CommandType type)
	{
		switch (type)
		{
		case CommandType.OSDPosition:
			OSDMemuPosY += _value;
			if (OSDMemuPosY < 0)
			{
				OSDMemuPosY = 0;
			}
			if (OSDMemuPosY > OSDMemuPosYMax)
			{
				OSDMemuPosY = OSDMemuPosYMax;
			}
			break;
		case CommandType.ScreenAssistancePosition:
			ScreenAssistancePosY += _value;
			if (ScreenAssistancePosY < 0)
			{
				ScreenAssistancePosY = 0;
			}
			if (ScreenAssistancePosY > ScreenAssistancePosYMax)
			{
				ScreenAssistancePosY = ScreenAssistancePosYMax;
			}
			break;
		case CommandType.AlarmClockCustomPosition:
			AlarmClockPosY += _value;
			if (AlarmClockPosY < 0)
			{
				AlarmClockPosY = 0;
			}
			if (AlarmClockPosY > AlarmClockPosYMax)
			{
				AlarmClockPosY = AlarmClockPosYMax;
			}
			break;
		case CommandType.RefreshRateCustomPosition:
			RefreshRatePosY += _value;
			if (RefreshRatePosY < 0)
			{
				RefreshRatePosY = 0;
			}
			if (RefreshRatePosY > RefreshRatePosYMax)
			{
				RefreshRatePosY = RefreshRatePosYMax;
			}
			break;
		case CommandType.PIPCustomPosition:
			PIPPosY += _value;
			if (PIPPosY < 0)
			{
				PIPPosY = 0;
			}
			if (PIPPosY > PIPPosYMax)
			{
				PIPPosY = PIPPosYMax;
			}
			break;
		}
	}

	public void SendPositionCMD(CommandType type)
	{
		OnPositionSetting = true;
		List<BaseCmd> list = new List<BaseCmd>();
		switch (type)
		{
		case CommandType.OSDPosition:
			PreOSDMemuPosX = OSDMemuPosX;
			PreOSDMemuPosY = OSDMemuPosY;
			break;
		case CommandType.ScreenAssistancePosition:
			PreScreenAssistancePosX = ScreenAssistancePosX;
			PreScreenAssistancePosY = ScreenAssistancePosY;
			list.AddRange(CurProfile.BuildScreenAssistancePositionCMD(ScreenAssistancePosX, ScreenAssistancePosY));
			break;
		case CommandType.RefreshRateCustomPosition:
			PreRefreshRatePosX = RefreshRatePosX;
			PreRefreshRatePosY = RefreshRatePosY;
			list.AddRange(CurProfile.BuildRefreshRatePositionCMD(RefreshRatePosX, RefreshRatePosY));
			break;
		case CommandType.AlarmClockCustomPosition:
			PreAlarmClockPosX = AlarmClockPosX;
			PreAlarmClockPosY = AlarmClockPosY;
			list.AddRange(CurProfile.BuildAlarmClockPositionCMD(AlarmClockPosX, AlarmClockPosY));
			break;
		case CommandType.PIPCustomPosition:
			PrePIPPosX = PIPPosX;
			PrePIPPosY = PIPPosY;
			list.AddRange(CurProfile.BuildPIPCustomPositionCMD(PIPPosX, PIPPosY, 0));
			break;
		}
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(list);
		monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public List<BaseCmd> BuildPositionCMD(CommandType type)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		switch (type)
		{
		case CommandType.OSDPosition:
			PreOSDMemuPosX = OSDMemuPosX;
			PreOSDMemuPosY = OSDMemuPosY;
			break;
		case CommandType.ScreenAssistancePosition:
			PreScreenAssistancePosX = ScreenAssistancePosX;
			PreScreenAssistancePosY = ScreenAssistancePosY;
			list.AddRange(CurProfile.BuildScreenAssistancePositionCMD(ScreenAssistancePosX, ScreenAssistancePosY));
			break;
		case CommandType.RefreshRateCustomPosition:
			PreRefreshRatePosX = RefreshRatePosX;
			PreRefreshRatePosY = RefreshRatePosY;
			list.AddRange(CurProfile.BuildRefreshRatePositionCMD(RefreshRatePosX, RefreshRatePosY));
			break;
		case CommandType.AlarmClockCustomPosition:
			PreAlarmClockPosX = AlarmClockPosX;
			PreAlarmClockPosY = AlarmClockPosY;
			list.AddRange(CurProfile.BuildAlarmClockPositionCMD(AlarmClockPosX, AlarmClockPosY));
			break;
		case CommandType.PIPCustomPosition:
			PrePIPPosX = PIPPosX;
			PrePIPPosY = PIPPosY;
			list.AddRange(CurProfile.BuildPIPCustomPositionCMD(PIPPosX, PIPPosY, 0));
			break;
		}
		return list;
	}

	public List<BaseCmd> BuildPositionCMD(CommandType type, int delay)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		switch (type)
		{
		case CommandType.OSDPosition:
			PreOSDMemuPosX = OSDMemuPosX;
			PreOSDMemuPosY = OSDMemuPosY;
			break;
		case CommandType.ScreenAssistancePosition:
			PreScreenAssistancePosX = ScreenAssistancePosX;
			PreScreenAssistancePosY = ScreenAssistancePosY;
			list.AddRange(CurProfile.BuildScreenAssistancePositionCMD(ScreenAssistancePosX, ScreenAssistancePosY, delay));
			break;
		case CommandType.RefreshRateCustomPosition:
			PreRefreshRatePosX = RefreshRatePosX;
			PreRefreshRatePosY = RefreshRatePosY;
			list.AddRange(CurProfile.BuildRefreshRatePositionCMD(RefreshRatePosX, RefreshRatePosY, delay));
			break;
		case CommandType.AlarmClockCustomPosition:
			PreAlarmClockPosX = AlarmClockPosX;
			PreAlarmClockPosY = AlarmClockPosY;
			list.AddRange(CurProfile.BuildAlarmClockPositionCMD(AlarmClockPosX, AlarmClockPosY, delay));
			break;
		case CommandType.PIPCustomPosition:
			PrePIPPosX = PIPPosX;
			PrePIPPosY = PIPPosY;
			list.AddRange(CurProfile.BuildPIPCustomPositionCMD(PIPPosX, PIPPosY, delay));
			break;
		}
		return list;
	}

	public void ResetScreenAssistancePos()
	{
		ScreenAssistancePosX = monitorCtrlUnit.GetMidScreenAssistancePosXWithSize(GetCurentModel(), CurProfile.Gaming.AICrosshairIconSize.CmdValue);
		ScreenAssistancePosY = monitorCtrlUnit.GetMidScreenAssistancePosYWithSize(GetCurentModel(), CurProfile.Gaming.AICrosshairIconSize.CmdValue);
		SendPositionCMD(CommandType.ScreenAssistancePosition);
	}

	public void ResetScreenAssistancePos_LongCMD()
	{
		ScreenAssistancePosX = monitorCtrlUnit.GetMidScreenAssistancePosXWithSize(GetCurentModel(), CurProfile.Gaming.AICrosshairIconSize.CmdValue);
		ScreenAssistancePosY = monitorCtrlUnit.GetMidScreenAssistancePosYWithSize(GetCurentModel(), CurProfile.Gaming.AICrosshairIconSize.CmdValue);
	}

	public void ResetOSDMenuPos()
	{
		OSDMemuPosX = monitorCtrlUnit.GetDefaultOSDPositionPosX(GetCurentModel());
		OSDMemuPosY = monitorCtrlUnit.GetDefaultOSDPositionPosY(GetCurentModel());
		CurProfile.Global.OSDPositionX = monitorCtrlUnit.GetDefaultOSDPositionPosX(GetCurentModel());
		CurProfile.Global.OSDPositionY = monitorCtrlUnit.GetDefaultOSDPositionPosY(GetCurentModel());
	}

	public bool SetPositionXValue(CommandType type, int value)
	{
		switch (type)
		{
		case CommandType.ScreenAssistancePosition:
			if (ScreenAssistancePosX == value)
			{
				return false;
			}
			ScreenAssistancePosX = value;
			break;
		case CommandType.AlarmClockCustomPosition:
			if (AlarmClockPosX == value)
			{
				return false;
			}
			AlarmClockPosX = value;
			break;
		case CommandType.RefreshRateCustomPosition:
			if (RefreshRatePosX == value)
			{
				return false;
			}
			RefreshRatePosX = value;
			break;
		}
		return true;
	}

	public bool SetPositionYValue(CommandType type, int value)
	{
		switch (type)
		{
		case CommandType.OSDPosition:
			if (OSDMemuPosY == value)
			{
				return false;
			}
			OSDMemuPosY = value;
			break;
		case CommandType.ScreenAssistancePosition:
			if (ScreenAssistancePosY == value)
			{
				return false;
			}
			ScreenAssistancePosY = value;
			break;
		case CommandType.AlarmClockCustomPosition:
			if (AlarmClockPosY == value)
			{
				return false;
			}
			AlarmClockPosY = value;
			break;
		case CommandType.RefreshRateCustomPosition:
			if (RefreshRatePosY == value)
			{
				return false;
			}
			RefreshRatePosY = value;
			break;
		}
		return true;
	}

	public void OnSetPBPMode(int mode)
	{
		monitorCtrlUnit.SetPBPModeValue(mode);
	}

	public void SetLocPosition(CommandType type, int value)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		CMDs cMDs = new CMDs();
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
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
			if (value == 4)
			{
				switch (type)
				{
				case CommandType.FPSCounterLoc:
					list.AddRange(BuildPositionCMD(CommandType.RefreshRateCustomPosition));
					break;
				case CommandType.GameTimerCounterLoc:
					list.AddRange(BuildPositionCMD(CommandType.AlarmClockCustomPosition));
					break;
				case CommandType.PIPLoc:
					list.AddRange(BuildPositionCMD(CommandType.PIPCustomPosition));
					break;
				}
			}
			break;
		case MonitorFactory.ModelType.MAG281URV:
			if (value == 4)
			{
				switch (type)
				{
				case CommandType.FPSCounterLoc:
					list.AddRange(BuildPositionCMD(CommandType.RefreshRateCustomPosition, 1000));
					break;
				case CommandType.GameTimerCounterLoc:
					list.AddRange(BuildPositionCMD(CommandType.AlarmClockCustomPosition, 1000));
					break;
				case CommandType.PIPLoc:
					list.AddRange(BuildPositionCMD(CommandType.PIPCustomPosition, 1000));
					break;
				}
			}
			break;
		}
		list.Add(new BaseCmd
		{
			CmdType = type,
			CmdValue = value
		});
		cMDs.SetCMDs(list);
		monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public void ChangePreCMD(int type, int value)
	{
		lock (preCMDLock)
		{
			CMDs cMDs = new CMDs();
			cMDs.SetCMDs(new BaseCmd
			{
				CmdType = (CommandType)type,
				CmdValue = value
			});
			preCMD = cMDs;
			Console.WriteLine("ChangePreCMD:" + type);
		}
	}

	public void ClearPreCMD()
	{
		lock (preCMDLock)
		{
			preCMD = null;
			Console.WriteLine("ClearPreCMD");
		}
	}

	public void ChangePreRemoteCMD(int type, int value)
	{
		lock (preRemoteCMDLock)
		{
			CMDs cMDs = new CMDs();
			cMDs.SetCMDs(new BaseCmd
			{
				CmdType = (CommandType)type,
				CmdValue = value
			});
			preRemoteCMD = cMDs;
		}
	}

	public void ClearPreRemoteCMD()
	{
		lock (preRemoteCMDLock)
		{
			preRemoteCMD = null;
		}
	}

	public void ChangeNameWithPos(string name)
	{
		monitorCtrlUnit.ChangeNameWithPosData(CurProfile, name);
	}

	public void ChangePIPCustomLocMaxValue()
	{
		PIPPosXMax = monitorCtrlUnit.IconPosXMaximum(CommandType.PIPCustomPosition, CurProfile.PIPPBP.PIPSize.CmdValue);
		PIPPosYMax = monitorCtrlUnit.IconPosYMaximum(CommandType.PIPCustomPosition, CurProfile.PIPPBP.PIPSize.CmdValue);
	}

	public void ChangeCrosshairCustomLocMaxValue(int previewSize)
	{
		ScreenAssistancePosXMax = monitorCtrlUnit.IconPosXMaximum(CommandType.ScreenAssistancePosition, CurProfile.Gaming.AICrosshairIconSize.CmdValue);
		ScreenAssistancePosYMax = monitorCtrlUnit.IconPosYMaximum(CommandType.ScreenAssistancePosition, CurProfile.Gaming.AICrosshairIconSize.CmdValue);
		ScreenAssistancePosX = monitorCtrlUnit.ConvertScreenAssistancePosXWithSize((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), CurProfile.Gaming.AICrosshairIconSize.CmdValue, previewSize, ScreenAssistancePosX);
		ScreenAssistancePosY = monitorCtrlUnit.ConvertScreenAssistancePosYWithSize((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), CurProfile.Gaming.AICrosshairIconSize.CmdValue, previewSize, ScreenAssistancePosY);
	}

	public void ChangeToPIPCustomLocation()
	{
		Console.WriteLine("start SendCMD: IsApply " + IsApplying);
		if (!IsApplying)
		{
			Console.WriteLine("end SendCMD: IsApply " + IsApplying);
			CMDs cMDs = new CMDs();
			List<BaseCmd> list = new List<BaseCmd>();
			list.Add(CurProfile.PIPPBP.PIPLoc);
			list.Add(CurProfile.PIPPBP.PIPSize);
			list.AddRange(CurProfile.BuildPIPCustomPositionCMD(PIPPosX, PIPPosY, 0));
			cMDs.SetCMDs(list);
			monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
		}
	}

	public void HotkeyChangeOptixScopeStatus()
	{
		CMDs cMDs = new CMDs();
		List<BaseCmd> list = new List<BaseCmd>();
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MPG341QR:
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
			list.Add(CurProfile.HDRStatus);
			break;
		}
		list.Add(new BaseCmd
		{
			CmdType = CommandType.HotkeyOptixScope,
			CmdValue = CurProfile.Gaming.OptixScope.CmdValue
		});
		cMDs.SetCMDs(list);
		monitorCtrlUnit.CheckOSDFunctionStatus(cMDs, monitorCtrlUnit.GetMonitorIndex(), 0);
	}

	private void HotkeyChangeScopeSizeStatus(int scopeSize)
	{
		CMDs cMDs = new CMDs();
		List<BaseCmd> list = new List<BaseCmd>();
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MPG341QR:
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
			list.Add(CurProfile.HDRStatus);
			break;
		}
		list.Add(new BaseCmd
		{
			CmdType = CommandType.HotkeyOptixScopeSize,
			CmdValue = CurProfile.Gaming.OptixScopeSize.CmdValue
		});
		cMDs.SetCMDs(list);
		monitorCtrlUnit.CheckOSDFunctionStatus(cMDs, monitorCtrlUnit.GetMonitorIndex(), scopeSize);
	}

	private void HotkeyChangeScopeRatioStatus(int scopeRatio)
	{
		CMDs cMDs = new CMDs();
		List<BaseCmd> list = new List<BaseCmd>();
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MPG341QR:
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
			list.Add(CurProfile.HDRStatus);
			break;
		}
		list.Add(new BaseCmd
		{
			CmdType = CommandType.HotkeyOptixScopeRatio,
			CmdValue = CurProfile.Gaming.OptixScopeRatio.CmdValue
		});
		cMDs.SetCMDs(list);
		monitorCtrlUnit.CheckOSDFunctionStatus(cMDs, monitorCtrlUnit.GetMonitorIndex(), scopeRatio);
	}

	public void ChangeOptixScopeStatus()
	{
		CMDs cMDs = new CMDs();
		List<BaseCmd> list = new List<BaseCmd>();
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MPG341QR:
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
			list.Add(CurProfile.HDRStatus);
			break;
		}
		list.Add(CurProfile.RefreshRateHz);
		list.Add(CurProfile.Gaming.OptixScope);
		cMDs.SetCMDs(list);
		monitorCtrlUnit.CheckOSDFunctionStatus(cMDs, monitorCtrlUnit.GetMonitorIndex(), 0);
	}

	private void ChangeScopeSizeStatus(int scopeSize)
	{
		CMDs cMDs = new CMDs();
		List<BaseCmd> list = new List<BaseCmd>();
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MPG341QR:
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
			list.Add(CurProfile.HDRStatus);
			break;
		}
		list.Add(CurProfile.Gaming.OptixScopeSize);
		cMDs.SetCMDs(list);
		monitorCtrlUnit.CheckOSDFunctionStatus(cMDs, monitorCtrlUnit.GetMonitorIndex(), scopeSize);
	}

	private void ChangeScopeRatioStatus(int scopeRatio)
	{
		CMDs cMDs = new CMDs();
		List<BaseCmd> list = new List<BaseCmd>();
		switch ((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MPG341QR:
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
			list.Add(CurProfile.HDRStatus);
			break;
		}
		list.Add(CurProfile.Gaming.OptixScopeRatio);
		cMDs.SetCMDs(list);
		monitorCtrlUnit.CheckOSDFunctionStatus(cMDs, monitorCtrlUnit.GetMonitorIndex(), scopeRatio);
	}

	public bool CheckOptixScopeSizeChange(int value)
	{
		if (value != CurProfile.Gaming.OptixScopeSize.CmdValue)
		{
			CurProfile.Gaming.OptixScopeSize.CmdValue = value;
		}
		if (CurProfile.Gaming.OptixScope.CmdValue == 1)
		{
			return true;
		}
		return false;
	}

	public bool CheckOptixScopeRatioChange(int value)
	{
		if (value != CurProfile.Gaming.OptixScopeRatio.CmdValue)
		{
			CurProfile.Gaming.OptixScopeRatio.CmdValue = value;
		}
		if (CurProfile.Gaming.OptixScope.CmdValue == 1)
		{
			return true;
		}
		return false;
	}

	public void ChangeOptixScopeSize()
	{
		ChangeScopeSizeStatus(0);
	}

	public void ChangeOptixScopeRatio()
	{
		ChangeScopeRatioStatus(0);
	}

	public void SyncECOModeValue(int value)
	{
		monitorCtrlUnit.SyncECOMode(value);
	}

	public void SetApplying(bool enable)
	{
		IsApplying = enable;
		monitorCtrlUnit.SetProfileApplying(enable);
	}

	public void SetECOMode(bool enable)
	{
		int num = 0;
		num = (enable ? 1 : 0);
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(new BaseCmd
		{
			CmdType = CommandType.ECOMode,
			CmdValue = num,
			DelayTime = 1000
		});
		monitorCtrlUnit.SendECOMode(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public bool EnableECOMode()
	{
		if (deviceCoordinator.GetCurrentModel() == 67)
		{
			return true;
		}
		if (monitorCtrlUnit.GetUARTVersion() == 49)
		{
			return true;
		}
		return false;
	}

	public int ConvertModeTypeToValue(PageFactory.ModeType mode)
	{
		return monitorCtrlUnit.ConvertModeTypeToValue(mode);
	}

	public PageFactory.ModeType ConvertCmdToModeType(byte[] cmd)
	{
		return monitorCtrlUnit.ConvertCmdToModeType(cmd);
	}

	public PageFactory.ModeType ConvertTagValueToModeType(int value)
	{
		return monitorCtrlUnit.ConvertTagValueToModeType(value);
	}

	public void ResetProfileModeIndex(ProfileInfo data)
	{
		monitorCtrlUnit.ResetProfileModeIndex(data.Type, data);
	}

	public string GetFunctionPosX(CommandType type)
	{
		return type switch
		{
			CommandType.OSDPosition => OSDMemuPosX.ToString(), 
			CommandType.ScreenAssistancePosition => ScreenAssistancePosX.ToString(), 
			CommandType.AlarmClockCustomPosition => AlarmClockPosX.ToString(), 
			CommandType.RefreshRateCustomPosition => RefreshRatePosX.ToString(), 
			CommandType.PIPCustomPosition => PIPPosX.ToString(), 
			_ => string.Empty, 
		};
	}

	public string GetFunctionPosY(CommandType type)
	{
		return type switch
		{
			CommandType.OSDPosition => OSDMemuPosY.ToString(), 
			CommandType.ScreenAssistancePosition => ScreenAssistancePosY.ToString(), 
			CommandType.AlarmClockCustomPosition => AlarmClockPosY.ToString(), 
			CommandType.RefreshRateCustomPosition => RefreshRatePosY.ToString(), 
			CommandType.PIPCustomPosition => PIPPosY.ToString(), 
			_ => string.Empty, 
		};
	}

	public int GetFunctionPrePosX(CommandType type)
	{
		return type switch
		{
			CommandType.OSDPosition => PreOSDMemuPosX, 
			CommandType.ScreenAssistancePosition => PreScreenAssistancePosX, 
			CommandType.RefreshRateCustomPosition => PreRefreshRatePosX, 
			CommandType.AlarmClockCustomPosition => PreAlarmClockPosX, 
			CommandType.PIPCustomPosition => PrePIPPosX, 
			_ => 0, 
		};
	}

	public int GetFunctionPrePosY(CommandType type)
	{
		return type switch
		{
			CommandType.OSDPosition => PreOSDMemuPosY, 
			CommandType.ScreenAssistancePosition => PreScreenAssistancePosY, 
			CommandType.RefreshRateCustomPosition => PreRefreshRatePosY, 
			CommandType.AlarmClockCustomPosition => PreAlarmClockPosY, 
			CommandType.PIPCustomPosition => PrePIPPosY, 
			_ => 0, 
		};
	}

	public void SavePositionX(int value, CommandType type)
	{
		switch (type)
		{
		case CommandType.OSDPosition:
			if (OSDMemuPosX != value)
			{
				OSDMemuPosX = value;
			}
			break;
		case CommandType.ScreenAssistancePosition:
			if (ScreenAssistancePosX != value)
			{
				ScreenAssistancePosX = value;
			}
			break;
		case CommandType.AlarmClockCustomPosition:
			if (AlarmClockPosX != value)
			{
				AlarmClockPosX = value;
			}
			break;
		case CommandType.RefreshRateCustomPosition:
			if (RefreshRatePosX != value)
			{
				RefreshRatePosX = value;
			}
			break;
		case CommandType.PIPCustomPosition:
			if (PIPPosX != value)
			{
				PIPPosX = value;
			}
			break;
		}
	}

	public void SavePositionY(int value, CommandType type)
	{
		switch (type)
		{
		case CommandType.OSDPosition:
			if (OSDMemuPosY != value)
			{
				OSDMemuPosY = value;
			}
			break;
		case CommandType.ScreenAssistancePosition:
			if (ScreenAssistancePosY != value)
			{
				ScreenAssistancePosY = value;
			}
			break;
		case CommandType.AlarmClockCustomPosition:
			if (AlarmClockPosY != value)
			{
				AlarmClockPosY = value;
			}
			break;
		case CommandType.RefreshRateCustomPosition:
			if (RefreshRatePosY != value)
			{
				RefreshRatePosY = value;
			}
			break;
		case CommandType.PIPCustomPosition:
			if (PIPPosY != value)
			{
				PIPPosY = value;
			}
			break;
		}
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

	public void SettingSyncAlarmClock()
	{
		monitorCtrlUnit.SetAlarmClock(CurProfile.Gaming.GameTimerEnabled, CurProfile.Gaming.GameTimerSelectedIndex, CurProfile.Gaming.GameMinTime1, CurProfile.Gaming.GameSecTime1, CurProfile.Gaming.GameMinTime2, CurProfile.Gaming.GameSecTime2, CurProfile.Gaming.GameMinTime3, CurProfile.Gaming.GameSecTime3, CurProfile.Gaming.GameMinTime4, CurProfile.Gaming.GameSecTime4, CurProfile.Gaming.GameTimerCounterLoc.CmdValue, CurProfile.Gaming.AlarmClockPX, CurProfile.Gaming.AlarmClockPY, CurProfile.Gaming.GameTimer.CmdValue);
	}

	public void GettingSyncAlarmClock()
	{
		int enable = 0;
		int index = 0;
		int min = 0;
		int sec = 0;
		int min2 = 0;
		int sec2 = 0;
		int min3 = 0;
		int sec3 = 0;
		int min4 = 0;
		int sec4 = 0;
		int loc = 0;
		int x = 0;
		int y = 0;
		int cmdValue = 0;
		monitorCtrlUnit.GetAlarmClock(out enable, out index, out min, out sec, out min2, out sec2, out min3, out sec3, out min4, out sec4, out loc, out x, out y, out cmdValue);
		CurProfile.Gaming.GameTimerSelectedIndex = index;
		CurProfile.Gaming.GameTimerEnabled = enable;
		CurProfile.Gaming.GameMinTime1 = min;
		CurProfile.Gaming.GameSecTime1 = sec;
		CurProfile.Gaming.GameMinTime2 = min2;
		CurProfile.Gaming.GameSecTime2 = sec2;
		CurProfile.Gaming.GameMinTime3 = min3;
		CurProfile.Gaming.GameSecTime3 = sec3;
		CurProfile.Gaming.GameMinTime4 = min4;
		CurProfile.Gaming.GameSecTime4 = sec4;
		CurProfile.Gaming.GameTimerCounterLoc.CmdValue = loc;
		CurProfile.Gaming.AlarmClockPX = x;
		CurProfile.Gaming.AlarmClockPY = y;
		AlarmClockPosX = x;
		AlarmClockPosY = y;
		CurProfile.Gaming.GameTimer.CmdValue = cmdValue;
	}

	public void LoadAlarmClockSelectIndex()
	{
		if (CurProfile.Gaming.GameTimerEnabled == 1)
		{
			CurProfile.Gaming.GameTimerSelectedIndex = CurProfile.Gaming.GameTimer.CmdValue;
		}
		else
		{
			CurProfile.Gaming.GameTimerSelectedIndex = 1;
		}
	}

	public void SettingSyncDPOverClocking()
	{
		monitorCtrlUnit.SetDPOverClocking(CurProfile.Global.DPOverClocking.CmdValue);
	}

	public void GettingSyncDPOverClocking()
	{
		CurProfile.Global.DPOverClocking.CmdValue = monitorCtrlUnit.GetDPOverClocking();
	}

	public void SettingSyncKVM()
	{
		monitorCtrlUnit.SetKVM(CurProfile.Global.KVM.CmdValue);
	}

	public void GettingSyncKVM()
	{
		CurProfile.Global.KVM.CmdValue = monitorCtrlUnit.GetKVM();
	}

	public void SettingSyncOptixScope()
	{
		monitorCtrlUnit.SetOptixScope(CurProfile.Gaming.OptixScope.CmdValue, CurProfile.Gaming.OptixScopeSize.CmdValue, CurProfile.Gaming.OptixScopeRatio.CmdValue);
	}

	public void GettingSyncOptixScope()
	{
		int value = 0;
		int size = 0;
		int ratio = 0;
		monitorCtrlUnit.GetOptixScope(out value, out size, out ratio);
		CurProfile.Gaming.OptixScope.CmdValue = value;
		if (size < OptixSizeList.Count)
		{
			CurProfile.Gaming.OptixScopeSize.CmdValue = size;
		}
		else
		{
			CurProfile.Gaming.OptixScopeSize.CmdValue = 0;
		}
		if (ratio < RatioList.Count)
		{
			CurProfile.Gaming.OptixScopeRatio.CmdValue = ratio;
		}
		else
		{
			CurProfile.Gaming.OptixScopeRatio.CmdValue = 0;
		}
	}

	private void GettingSyncGlobalSetting()
	{
		if (pConvert.GetSourceProfile() != null)
		{
			CurProfile.Global.PowerButton = pConvert.GetSourceProfile().Global.PowerButton;
			CurProfile.Global.HDMI2_1 = pConvert.GetSourceProfile().Global.HDMI2_1;
			CurProfile.Global.HDMICEC = pConvert.GetSourceProfile().Global.HDMICEC;
			CurProfile.Global.Information = pConvert.GetSourceProfile().Global.Information;
			CurProfile.Global.TypeCPDCharge = pConvert.GetSourceProfile().Global.TypeCPDCharge;
			CurProfile.Image.DisplayHDR = pConvert.GetSourceProfile().Image.DisplayHDR;
			CurProfile.MSIOLEDCare = pConvert.GetSourceProfile().MSIOLEDCare;
			CurProfile.Gaming.DSC = pConvert.GetSourceProfile().Gaming.DSC;
			CurProfile.Gaming.AI_Vision = pConvert.GetSourceProfile().Gaming.AI_Vision;
		}
	}

	public int GetUARTVersion()
	{
		return deviceCoordinator.GetUARTVersion();
	}

	public void SetDisplayP3Enable(bool enable)
	{
		DisplayP3Enable = enable;
	}

	public void SetAdobeRGBEnable(bool enable)
	{
		AdobeRGBEnable = enable;
	}

	public void UpdatePIPPosMaxValue()
	{
		ChangePIPCustomLocMaxValue();
		if (PIPPosX > PIPPosXMax)
		{
			PIPPosX = PIPPosXMax;
		}
		if (PIPPosY > PIPPosYMax)
		{
			PIPPosY = PIPPosYMax;
		}
		PrePIPPosX = PIPPosX;
		PrePIPPosY = PIPPosY;
	}

	public int ModeTagToUIIndex(PageFactory.ModeType model)
	{
		return monitorCtrlUnit.ConvertModeToHotkey(model);
	}

	public void CheckHDRStatus()
	{
		CMDs cMDs = new CMDs();
		CMDs cMDs2 = new CMDs();
		cMDs2.SetCMDs(new BaseCmd
		{
			CmdType = CommandType.None
		});
		List<BaseCmd> cMDs3 = AddCheckCommand(cMDs2);
		cMDs.SetCMDs(cMDs3);
		monitorCtrlUnit.CheckMonitorHDRStatus(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public int RatioItemToIndex(string item)
	{
		int num = RatioList.FindIndex((string s) => s.ToLowerInvariant().Equals(item.ToLowerInvariant()));
		if (num > -1 && num < RatioList.Count)
		{
			return num;
		}
		return 0;
	}

	public int SizeItemToIndex(string item)
	{
		int num = OptixSizeList.FindIndex((string s) => s.ToLowerInvariant().Equals(item.ToLowerInvariant()));
		if (num > -1 && num < OptixSizeList.Count)
		{
			return num;
		}
		return 0;
	}

	private Stack<int> HundredNumberIn(int value)
	{
		if (value == 0)
		{
			return new Stack<int>();
		}
		Stack<int> stack = HundredNumberIn(value / 1000);
		stack.Push(value % 1000);
		return stack;
	}

	public int ConvertScreenSizeItemValue(int value, string item)
	{
		if (GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.CheckModelHasToConvert(GetCurentModel(), GetUARTVersion()))
		{
			return GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.ItemConvertToValue(item);
		}
		return value;
	}

	public int ConvertKVMItemValue(int value, string item)
	{
		if (GamingMonitor.TabPage.Profile.KVMItemConverter.CheckModelHasToConvert(GetCurentModel()))
		{
			return GamingMonitor.TabPage.Profile.KVMItemConverter.ItemConvertToValue(item);
		}
		return value;
	}

	public void GetCrosshairPos()
	{
		int x = 0;
		int y = 0;
		monitorCtrlUnit.GetCrosshairPos(out x, out y);
		CurProfile.Gaming.ScreenAssistancePX = x;
		CurProfile.Gaming.ScreenAssistancePY = y;
		ScreenAssistancePosX = x;
		ScreenAssistancePosY = y;
	}

	public void SetCrosshairPos()
	{
		monitorCtrlUnit.SetCrosshairPos(CurProfile.Gaming.ScreenAssistancePX, CurProfile.Gaming.ScreenAssistancePY);
	}

	public void SendSpecialStaticScreenDetectionCMD()
	{
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(CurProfile.BuildSpecialStaticScreenDetectionCMD(200));
		monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	public void SendPanelProtectShortTimeMsg()
	{
		GamingMonitor.Message.MsgSender.SendPanelProtectMsg(4949, monitorCtrlUnit.GetMonitorIndex());
	}

	public void SendPanelProtectLongTimeMsg()
	{
		GamingMonitor.Message.MsgSender.SendPanelProtectMsg(4950, monitorCtrlUnit.GetMonitorIndex());
	}

	public bool IsAdministrator()
	{
		if (uacUtility.GetCurrentFuncStatus() == UACUtility.AppFunction.Complete)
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

	public int SetKVMSetting(int type, bool isChecked)
	{
		BaseCmd baseCmd = CurProfile.Global.GetKVMSettingCommands().Find((BaseCmd c) => c.CmdType == (CommandType)type);
		if (baseCmd != null)
		{
			if (isChecked)
			{
				baseCmd.CmdValue = CurProfile.Global.KVM.CmdValue;
			}
			else
			{
				baseCmd.CmdValue = Math.Abs(CurProfile.Global.KVM.CmdValue - USBTypeList.Count);
			}
		}
		return baseCmd.CmdValue;
	}

	public bool CheckModelHasHDRGrayOutMode()
	{
		if (GamingMonitor.TabPage.Control.OSDBehavior.HDRMode.Unit.CheckModelSupport(GetCurentModel(), GetUARTVersion()))
		{
			return true;
		}
		return false;
	}

	public bool CheckModeNeedReLoadMonitor(int cmdValue)
	{
		if (GamingMonitor.TabPage.Control.OSDBehavior.HDRMode.Unit.CheckModeReLoadMonitorStatus(GetCurentModel(), ConvertModeType(cmdValue)))
		{
			return true;
		}
		return false;
	}

	private bool CheckIsHDRGrayOutMode(PageFactory.ModeType type)
	{
		if (GamingMonitor.TabPage.Control.OSDBehavior.HDRMode.Unit.CheckModeReLoadMonitorStatus(GetCurentModel(), type))
		{
			return true;
		}
		return false;
	}

	private int ChangeHotkeySwitchModeCount(int count, int maxCount)
	{
		int num = count;
		if (CheckIsHDRGrayOutMode(monitorCtrlUnit.ConvertHotkeyValueToModeType(count)))
		{
			num = ((num < maxCount) ? (num + 1) : 0);
			return ChangeHotkeySwitchModeCount(num, maxCount);
		}
		return num;
	}

	public PageFactory.ModeType ConvertModeType(int cmdValue)
	{
		return ConvertFactory.GetInstance().ConvertCmdValueToModeType(cmdValue, GetUARTVersion());
	}

	public void SetCurrentProfileName()
	{
		monitorCtrlUnit.SetCurrentProfileName("LocalConrolProf");
	}

	public bool CheckApplyStandardProfile()
	{
		if (monitorCtrlUnit.GetCurrenAIProfileName().Equals("LocalConrolProf"))
		{
			return false;
		}
		return true;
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
				ChangePreCMD((int)CurProfile.Image.SaturationRGB.CmdType, CurProfile.Image.SaturationRGB.CmdValue);
				CurProfile.Image.SaturationRGB.CmdValue = num;
				CMDs cMDs4 = new CMDs();
				cMDs4.SetCMDs(CurProfile.Image.SaturationRGB);
				ChangeCMD(cMDs4, ChangeCmdType.Value);
				CheckFreeSyncStatus();
			}
			break;
		case CommandType.SaturationCMY:
			num = (int)((double)CurProfile.Image.SaturationC * Math.Pow(BaseColorValue, 2.0) + (double)CurProfile.Image.SaturationM * Math.Pow(BaseColorValue, 1.0) + (double)CurProfile.Image.SaturationY * Math.Pow(BaseColorValue, 0.0));
			if (num != CurProfile.Image.SaturationCMY.CmdValue)
			{
				ChangePreCMD((int)CurProfile.Image.SaturationCMY.CmdType, CurProfile.Image.SaturationCMY.CmdValue);
				CurProfile.Image.SaturationCMY.CmdValue = num;
				CMDs cMDs2 = new CMDs();
				cMDs2.SetCMDs(CurProfile.Image.SaturationCMY);
				ChangeCMD(cMDs2, ChangeCmdType.Value);
				CheckFreeSyncStatus();
			}
			break;
		case CommandType.HueRGB:
			num = (int)((double)CurProfile.Image.HueR * Math.Pow(BaseColorValue, 2.0) + (double)CurProfile.Image.HueG * Math.Pow(BaseColorValue, 1.0) + (double)CurProfile.Image.HueB * Math.Pow(BaseColorValue, 0.0));
			if (num != CurProfile.Image.HueRGB.CmdValue)
			{
				ChangePreCMD((int)CurProfile.Image.HueRGB.CmdType, CurProfile.Image.HueRGB.CmdValue);
				CurProfile.Image.HueRGB.CmdValue = num;
				CMDs cMDs3 = new CMDs();
				cMDs3.SetCMDs(CurProfile.Image.HueRGB);
				ChangeCMD(cMDs3, ChangeCmdType.Value);
				CheckFreeSyncStatus();
			}
			break;
		case CommandType.HueCMY:
			num = (int)((double)CurProfile.Image.HueC * Math.Pow(BaseColorValue, 2.0) + (double)CurProfile.Image.HueM * Math.Pow(BaseColorValue, 1.0) + (double)CurProfile.Image.HueY * Math.Pow(BaseColorValue, 0.0));
			if (num != CurProfile.Image.HueCMY.CmdValue)
			{
				ChangePreCMD((int)CurProfile.Image.HueCMY.CmdType, CurProfile.Image.HueCMY.CmdValue);
				CurProfile.Image.HueCMY.CmdValue = num;
				CMDs cMDs = new CMDs();
				cMDs.SetCMDs(CurProfile.Image.HueCMY);
				ChangeCMD(cMDs, ChangeCmdType.Value);
				CheckFreeSyncStatus();
			}
			break;
		case CommandType.Hue:
			break;
		}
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

	public void SetAutoStartUp(bool enabled)
	{
		if (!GamingMonitor.SettingPage.TaskScheduler.Unit.UpdateTaskEnabled(enabled))
		{
			GamingMonitor.SettingPage.TaskScheduler.Unit.CreateScheduleTask(enabled);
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

	public PageFactory.ModeType ConvertUARTToMode(byte value)
	{
		return monitorCtrlUnit.ConvertUARTToMode(value);
	}

	public int ConvertModeTypeToIndex(PageFactory.ModeType mode)
	{
		return monitorCtrlUnit.ConvertModeTypeToIndex(mode);
	}

	public void LongCMDResetProfileModeIndex(ProfileInfo data)
	{
		int cmdValue = monitorCtrlUnit.ConvertModeTypeToIndex(data.Type);
		data.CurMode.CmdValue = cmdValue;
	}

	public void LongCommand_AIMenu(ProfileInfo profile)
	{
		profile.Global.InputSource.CmdValue = CurProfile.Global.InputSource.CmdValue;
		profile.Global.Autoscan.CmdValue = CurProfile.Global.Autoscan.CmdValue;
		profile.Gaming.KVM_TypeC.CmdValue = CurProfile.Gaming.KVM_TypeC.CmdValue;
		profile.Gaming.KVM_Upstream.CmdValue = CurProfile.Gaming.KVM_Upstream.CmdValue;
		monitorCtrlUnit.SendLongCMDByOtherDevice(profile, monitorCtrlUnit.GetMonitorIndex(), 0);
	}

	public void LongCommand_AIMenu(ProfileInfo profile, HotkeyUnit.HotkeyFunction hotkeyType, int delayTime)
	{
		if (hotkeyType != HotkeyUnit.HotkeyFunction.InputSource && (uint)(hotkeyType - 37) > 3u)
		{
			profile.Global.InputSource.CmdValue = CurProfile.Global.InputSource.CmdValue;
		}
		profile.Global.Autoscan.CmdValue = CurProfile.Global.Autoscan.CmdValue;
		profile.Gaming.KVM_TypeC.CmdValue = CurProfile.Gaming.KVM_TypeC.CmdValue;
		profile.Gaming.KVM_Upstream.CmdValue = CurProfile.Gaming.KVM_Upstream.CmdValue;
		monitorCtrlUnit.SendLongCMDByOtherDevice(profile, monitorCtrlUnit.GetMonitorIndex(), delayTime);
	}

	public void LongCommand_AIMenu(ProfileInfo profile, CommandType type, int value, int delayTime)
	{
		Converter.UpdateBehavior(profile, type, MonitorModeList, value);
		if (type != CommandType.InputSource)
		{
			profile.Global.InputSource.CmdValue = CurProfile.Global.InputSource.CmdValue;
		}
		profile.Global.Autoscan.CmdValue = CurProfile.Global.Autoscan.CmdValue;
		profile.Gaming.KVM_TypeC.CmdValue = CurProfile.Gaming.KVM_TypeC.CmdValue;
		profile.Gaming.KVM_Upstream.CmdValue = CurProfile.Gaming.KVM_Upstream.CmdValue;
		monitorCtrlUnit.SendLongCMDByOtherDevice(profile, monitorCtrlUnit.GetMonitorIndex(), delayTime);
	}

	public void LongCommand()
	{
		SetCurrentControlType();
		monitorCtrlUnit.SendLongCMD(CurProfile, monitorCtrlUnit.GetMonitorIndex(), 0);
	}

	public void LongCommand(int delayTime)
	{
		SetCurrentControlType();
		monitorCtrlUnit.SendLongCMD(CurProfile, monitorCtrlUnit.GetMonitorIndex(), delayTime);
	}

	public void LongCommand_ChangeProfile()
	{
		SetCurrentControlType();
		monitorCtrlUnit.SendLongCMD(CurProfile, monitorCtrlUnit.GetMonitorIndex(), 5000);
	}

	public void LongCommand(CommandType type, int value, int delayTime)
	{
		SetCurrentControlType();
		Converter.UpdateBehavior(CurProfile, type, MonitorModeList, value);
		UpdateColorTemperatureEnableStatus();
		monitorCtrlUnit.SendLongCMD(CurProfile, monitorCtrlUnit.GetMonitorIndex(), delayTime);
	}

	private void UpdateColorTemperatureEnableStatus()
	{
		ItemSettingInfo itemSettingInfo = LongCMDColorTemperatureList.Find((ItemSettingInfo c) => c.Content.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)));
		if (itemSettingInfo != null)
		{
			itemSettingInfo.Enabled = CurProfile.Image.ColorTemperatureCustomEnable;
		}
	}

	public void SyncProfileBehavior()
	{
		Converter.UpdateAllBehavior(CurProfile, MonitorModeList);
		UpdateColorTemperatureEnableStatus();
	}

	public void UpdateBehavior_LongCommand()
	{
		foreach (BaseCmd longCMD in Converter.GetLongCMDList(CurProfile))
		{
			osdCoordinator.UpdateSetting(longCMD.CmdType, longCMD.CmdValue, CurProfile, (MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion());
		}
	}

	public void RestoreDefaultLongCMD()
	{
		ProfileInfo profileInfo = pageUnit.GetProfileInfo(CurProfile.Type, CurProfile.FileName);
		profileInfo.Tag = "0";
		profileInfo.Image.ScreenSize = CurProfile.Image.ScreenSize;
		profileInfo.Gaming.DSC = CurProfile.Gaming.DSC;
		profileInfo.Gaming.AI_Vision = CurProfile.Gaming.AI_Vision;
		profileInfo.Gaming.AICrosshairSwitch = CurProfile.Gaming.AICrosshairSwitch;
		profileInfo.Gaming.AICrosshairIconSize = CurProfile.Gaming.AICrosshairIconSize;
		profileInfo.Gaming.AICrosshairColor = CurProfile.Gaming.AICrosshairColor;
		profileInfo.Gaming.AICrosshairColorR = CurProfile.Gaming.AICrosshairColorR;
		profileInfo.Gaming.AICrosshairColorG = CurProfile.Gaming.AICrosshairColorG;
		profileInfo.Gaming.AICrosshairColorB = CurProfile.Gaming.AICrosshairColorB;
		profileInfo.Gaming.Crosshair.CmdValue = CurProfile.Gaming.Crosshair.CmdValue;
		profileInfo.Gaming.KVM_Upstream = CurProfile.Gaming.KVM_Upstream;
		profileInfo.Gaming.KVM_TypeC = CurProfile.Gaming.KVM_TypeC;
		profileInfo.Gaming.OptixScope = CurProfile.Gaming.OptixScope;
		profileInfo.Gaming.OptixScopeRatio = CurProfile.Gaming.OptixScopeRatio;
		profileInfo.Gaming.AdaptiveSync = CurProfile.Gaming.AdaptiveSync;
		profileInfo.Gaming.GameTimer = CurProfile.Gaming.GameTimer;
		profileInfo.Gaming.GameTimerSelectedIndex = CurProfile.Gaming.GameTimerSelectedIndex;
		profileInfo.Gaming.GameMinTime1 = CurProfile.Gaming.GameMinTime1;
		profileInfo.Gaming.GameMinTime2 = CurProfile.Gaming.GameMinTime2;
		profileInfo.Gaming.GameMinTime3 = CurProfile.Gaming.GameMinTime3;
		profileInfo.Gaming.GameMinTime4 = CurProfile.Gaming.GameMinTime4;
		profileInfo.Gaming.GameSecTime1 = CurProfile.Gaming.GameSecTime1;
		profileInfo.Gaming.GameSecTime2 = CurProfile.Gaming.GameSecTime2;
		profileInfo.Gaming.GameSecTime3 = CurProfile.Gaming.GameSecTime3;
		profileInfo.Gaming.GameSecTime4 = CurProfile.Gaming.GameSecTime4;
		profileInfo.Gaming.GameTimerCounterLoc = CurProfile.Gaming.GameTimerCounterLoc;
		profileInfo.PIPPBP = CurProfile.PIPPBP;
		profileInfo.MSIOLEDCare = CurProfile.MSIOLEDCare;
		profileInfo.Global = CurProfile.Global;
		profileInfo.Image.DisplayHDR = CurProfile.Image.DisplayHDR;
		profileInfo.PanelResolutionType = CurProfile.PanelResolutionType;
		CurProfile = profileInfo;
	}

	public void SetInitKVMValue()
	{
		if (CurProfile.Gaming.KVM_Upstream.CmdValue > 15)
		{
			CurProfile.Gaming.KVM_Upstream.CmdValue = 15;
		}
		CurProfile.Gaming.KVM_TypeC.CmdValue = Math.Abs(CurProfile.Gaming.KVM_Upstream.CmdValue - 15);
		tempKVMTypeB = CurProfile.Gaming.KVM_Upstream.CmdValue;
		tempKVMTypeC = CurProfile.Gaming.KVM_TypeC.CmdValue;
	}

	public bool KVMMutexConvert(string item, bool isSelected)
	{
		switch (item)
		{
		case "10":
			if (isSelected)
			{
				CurProfile.Gaming.KVM_Upstream.CmdValue = CurProfile.Gaming.KVM_Upstream.CmdValue + HDMI1Mask;
				CurProfile.Gaming.KVM_TypeC.CmdValue = Math.Abs(15 - CurProfile.Gaming.KVM_Upstream.CmdValue);
			}
			break;
		case "11":
			if (isSelected)
			{
				CurProfile.Gaming.KVM_Upstream.CmdValue = CurProfile.Gaming.KVM_Upstream.CmdValue - HDMI1Mask;
				CurProfile.Gaming.KVM_TypeC.CmdValue = Math.Abs(15 - CurProfile.Gaming.KVM_Upstream.CmdValue);
			}
			break;
		case "20":
			if (isSelected)
			{
				CurProfile.Gaming.KVM_Upstream.CmdValue = CurProfile.Gaming.KVM_Upstream.CmdValue + HDMI2Mask;
				CurProfile.Gaming.KVM_TypeC.CmdValue = Math.Abs(15 - CurProfile.Gaming.KVM_Upstream.CmdValue);
			}
			break;
		case "21":
			if (isSelected)
			{
				CurProfile.Gaming.KVM_Upstream.CmdValue = CurProfile.Gaming.KVM_Upstream.CmdValue - HDMI2Mask;
				CurProfile.Gaming.KVM_TypeC.CmdValue = Math.Abs(15 - CurProfile.Gaming.KVM_Upstream.CmdValue);
			}
			break;
		case "30":
			if (isSelected)
			{
				CurProfile.Gaming.KVM_Upstream.CmdValue = CurProfile.Gaming.KVM_Upstream.CmdValue + DPMask;
				CurProfile.Gaming.KVM_TypeC.CmdValue = Math.Abs(15 - CurProfile.Gaming.KVM_Upstream.CmdValue);
			}
			break;
		case "31":
			if (isSelected)
			{
				CurProfile.Gaming.KVM_Upstream.CmdValue = CurProfile.Gaming.KVM_Upstream.CmdValue - DPMask;
				CurProfile.Gaming.KVM_TypeC.CmdValue = Math.Abs(15 - CurProfile.Gaming.KVM_Upstream.CmdValue);
			}
			break;
		case "40":
			if (isSelected)
			{
				CurProfile.Gaming.KVM_Upstream.CmdValue = CurProfile.Gaming.KVM_Upstream.CmdValue + TypeCMask;
				CurProfile.Gaming.KVM_TypeC.CmdValue = Math.Abs(15 - CurProfile.Gaming.KVM_Upstream.CmdValue);
			}
			break;
		case "41":
			if (isSelected)
			{
				CurProfile.Gaming.KVM_Upstream.CmdValue = CurProfile.Gaming.KVM_Upstream.CmdValue - TypeCMask;
				CurProfile.Gaming.KVM_TypeC.CmdValue = Math.Abs(15 - CurProfile.Gaming.KVM_Upstream.CmdValue);
			}
			break;
		}
		if (tempKVMTypeB == CurProfile.Gaming.KVM_Upstream.CmdValue)
		{
			return false;
		}
		return true;
	}

	public void SyncNaviKeyData(GlobalSetting data)
	{
		CurProfile.Global.FiveWayHotkeyUp.CmdValue = data.FiveWayHotkeyUp.CmdValue;
		CurProfile.Global.FiveWayHotkeyDown.CmdValue = data.FiveWayHotkeyDown.CmdValue;
		CurProfile.Global.FiveWayHotkeyLeft.CmdValue = data.FiveWayHotkeyLeft.CmdValue;
		CurProfile.Global.FiveWayHotkeyRight.CmdValue = data.FiveWayHotkeyRight.CmdValue;
	}

	public void LongCMDDisplaySwitch()
	{
		int num = -1;
		if (CurProfile.PIPPBP.PIPSwitch.CmdValue == 1)
		{
			num = CurProfile.PIPPBP.PIPSource.CmdValue;
			CurProfile.PIPPBP.PIPSource.CmdValue = CurProfile.Global.InputSource.CmdValue;
			CurProfile.Global.InputSource.CmdValue = num;
		}
		else if (CurProfile.PIPPBP.PBPSwitch.CmdValue == 1)
		{
			num = CurProfile.PIPPBP.PBPSource.CmdValue;
			CurProfile.PIPPBP.PBPSource.CmdValue = CurProfile.Global.InputSource.CmdValue;
			CurProfile.Global.InputSource.CmdValue = num;
		}
	}

	public void UpdatePrePositionValue(CommandType type)
	{
		OnPositionSetting = true;
		switch (type)
		{
		case CommandType.OSDPosition:
			PreOSDMemuPosX = OSDMemuPosX;
			PreOSDMemuPosY = OSDMemuPosY;
			break;
		case CommandType.ScreenAssistancePosition:
			PreScreenAssistancePosX = ScreenAssistancePosX;
			PreScreenAssistancePosY = ScreenAssistancePosY;
			break;
		case CommandType.RefreshRateCustomPosition:
			PreRefreshRatePosX = RefreshRatePosX;
			PreRefreshRatePosY = RefreshRatePosY;
			break;
		case CommandType.AlarmClockCustomPosition:
			PreAlarmClockPosX = AlarmClockPosX;
			PreAlarmClockPosY = AlarmClockPosY;
			break;
		case CommandType.PIPCustomPosition:
			PrePIPPosX = PIPPosX;
			PrePIPPosY = PIPPosY;
			break;
		}
	}

	public void SetCurrentControlType()
	{
		SetCurrentProfileName();
		monitorCtrlUnit.SetCurrentControlType(MonitorCtrlUnit.ControlType.MonitorControl);
	}

	public MonitorCtrlUnit.ControlType GetCurrentControlType()
	{
		return monitorCtrlUnit.GetCurrentControlType();
	}

	public ProfileInfo GetAIMenuProfile()
	{
		return monitorCtrlUnit.GetAIMenuProfile();
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
