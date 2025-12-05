using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using FWUpdaterDll;
using FWUpdaterDll.Interface;
using GamingMonitor.Helper;
using GamingMonitor.Interface;
using GamingMonitor.Message;
using GamingMonitor.Monitor;
using GamingMonitor.Monitor.Display;
using GamingMonitor.Monitor.FunctionKey;
using GamingMonitor.Monitor.Joystick;
using GamingMonitor.Monitor.MysticLight;
using GamingMonitor.Monitor.Remote;
using GamingMonitor.Monitor.SteelSeries;
using GamingMonitor.MutilLanguage;
using GamingMonitor.Norton;
using GamingMonitor.TabPage;
using GamingMonitor.TabPage.Control.OSDBehavior.HDRMode;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.CombineCommand;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using GamingMonitor.TrueColor;
using GamingMonitor.UAC;
using GamingOSDLiteLibrary.Helper;
using MonitorControlLibrary;
using MonitorControlLibrary.Helper;
using MysticLightLibrary;

namespace GamingMonitor;

public class WindowViewModel : INotifyPropertyChanged, IMicroKey
{
	public delegate void dlg_OnCheckTrueColorSupported();

	public delegate void dlg_OnCheckMonitorPanelName(string name);

	public delegate void dlg_OnLoadMonitorValue();

	public delegate void dlg_RemoteSetGlobalSetting();

	public delegate void dlg_InitGetLongCMD(byte[] Getbuff, byte[] Behbuff, int HDRStatus);

	public delegate void dlg_OnFaceRecInitFailed();

	public enum FunctionStatus
	{
		Main,
		SplitWindow,
		Tool,
		OneKey,
		Joystick
	}

	public delegate void dlg_OnUpdateMCUDone(int result);

	public delegate void dlg_OnUpdateJoystickFWDone(bool result);

	public delegate void dlg_OnUpdateFWDone();

	public delegate void dlg_OnUpdateFWFailed();

	public delegate void dlg_OnDeleteFaceFile(int idx);

	public delegate void del_OnOneKeyProfileSwitch();

	public delegate void dlg_onRecognizeTaskFinished();

	public delegate void dlg_onAmbientLightTaskFinished();

	public delegate void dlg_onEditFunction(MicroKeyUnit.FuncActive func);

	private MonitorInfo monitorDeviceSelectItem;

	private bool aiMenuVisible;

	private int preMonitorDeviceIndex;

	private int monitorDeviceIndex;

	private ObservableCollection<TabInfo> tabCollection = new ObservableCollection<TabInfo>();

	private List<MonitorInfo> monitorList = new List<MonitorInfo>();

	private PageUnit pageUnit;

	private string displaySettingCountText = "15 " + LanguageProvider.FindString(LanguageProvider.ResourceType.Second);

	private Visibility microkeyVisible = (Visibility)2;

	private Visibility joystickVisible = (Visibility)2;

	private Visibility firmwareVisible = (Visibility)2;

	private string qrCodeFWVersion = string.Empty;

	private string qrCodeBarCode = string.Empty;

	private List<ModeInfo> monitorModeList = new List<ModeInfo>();

	private string fwVersion = string.Empty;

	private bool spectrumBarEnable = true;

	private bool nortonBtnEnable = true;

	private bool nortonBtnVisible;

	private bool disablePanelVisible;

	private string checkPanelNamePopupContext = string.Empty;

	private string firmwareUpdateTitle = string.Empty;

	private string mcuVersion = string.Empty;

	private string mcuFWFIleStatus = string.Empty;

	private string joystickFWFIleStatus = string.Empty;

	private string joystickChipA = string.Empty;

	private string joystickChipB = string.Empty;

	private bool edidItemVisible = true;

	private Visibility trueColorVisible = (Visibility)2;

	private Visibility steelSeriesVisible = (Visibility)2;

	private Visibility mysticLightVisible = (Visibility)2;

	private bool customProfileButtonDisable = true;

	private string smartBrightnessText1 = string.Empty;

	private string smartBrightnessText2 = string.Empty;

	public bool OnStartRefreshRateSetDone;

	private bool ambientLightEnabled;

	private bool onekeyCheckDone;

	private FunctionStatus currentFuncStatus;

	private string onRecognization2Text = "Please wait";

	private string onRecognization1Text = LanguageProvider.FindString(LanguageProvider.ResourceType.FaceRecognizing);

	private bool faceRecEnable;

	private bool ambientlightEnable;

	private bool onekeyEnable;

	private Visibility optimizeVisibe = (Visibility)2;

	private bool enableFuncWithAdmin = true;

	private int updateFileFontSize = 14;

	private string updateSucceedText = string.Empty;

	private string updateFailedText = string.Empty;

	private string edidFilesText = string.Empty;

	private string fwFileText = string.Empty;

	private bool isProgressVisible;

	private bool fwButtonVisible = true;

	private bool isReadyToUpdate;

	private string fwDeviceName = string.Empty;

	private bool checkFWPanelVisible;

	private string devModel = string.Empty;

	private string fwStatusText = string.Empty;

	private int progressMaxValue = 100;

	private int progressValue;

	private string testString = string.Empty;

	private Dictionary<MonitorFactory.ModelType, int> MonitorRefreshRate = new Dictionary<MonitorFactory.ModelType, int>
	{
		{
			MonitorFactory.ModelType.MAG271R,
			165
		},
		{
			MonitorFactory.ModelType.MAG271V,
			165
		},
		{
			MonitorFactory.ModelType.MAG321CURV,
			60
		},
		{
			MonitorFactory.ModelType.MAG241C,
			144
		},
		{
			MonitorFactory.ModelType.MAG241CR,
			144
		},
		{
			MonitorFactory.ModelType.MAG271C,
			144
		},
		{
			MonitorFactory.ModelType.MAG271CQR,
			144
		},
		{
			MonitorFactory.ModelType.MAG271CR,
			144
		},
		{
			MonitorFactory.ModelType.MAG321CQR,
			144
		},
		{
			MonitorFactory.ModelType.MPG27C,
			144
		},
		{
			MonitorFactory.ModelType.MPG27CQ,
			144
		},
		{
			MonitorFactory.ModelType.MPG27CQ2,
			144
		},
		{
			MonitorFactory.ModelType.MAG322CQRV,
			144
		},
		{
			MonitorFactory.ModelType.MPG341CQR,
			144
		},
		{
			MonitorFactory.ModelType.MAG271CQP,
			144
		},
		{
			MonitorFactory.ModelType.MAG272C,
			165
		},
		{
			MonitorFactory.ModelType.MAG272CR,
			165
		},
		{
			MonitorFactory.ModelType.MPG341CQRV,
			120
		},
		{
			MonitorFactory.ModelType.MAG272,
			165
		},
		{
			MonitorFactory.ModelType.MAG272QP,
			165
		},
		{
			MonitorFactory.ModelType.MAG272QR,
			165
		},
		{
			MonitorFactory.ModelType.MAG272R,
			165
		},
		{
			MonitorFactory.ModelType.MAG272CQR,
			165
		},
		{
			MonitorFactory.ModelType.MAG271QR,
			165
		},
		{
			MonitorFactory.ModelType.MAG272CRX,
			240
		},
		{
			MonitorFactory.ModelType.MAG322CQR,
			165
		},
		{
			MonitorFactory.ModelType.MAG322CR,
			180
		},
		{
			MonitorFactory.ModelType.MAG322C,
			165
		},
		{
			MonitorFactory.ModelType.MAG270CR,
			165
		},
		{
			MonitorFactory.ModelType.MAG251RX,
			240
		},
		{
			MonitorFactory.ModelType.MAG240CR,
			165
		},
		{
			MonitorFactory.ModelType.MAG301CR,
			200
		},
		{
			MonitorFactory.ModelType.MAG273,
			144
		},
		{
			MonitorFactory.ModelType.MAG273R,
			144
		},
		{
			MonitorFactory.ModelType.MAG274,
			144
		},
		{
			MonitorFactory.ModelType.MAG274R,
			144
		},
		{
			MonitorFactory.ModelType.MAG271VCR,
			165
		},
		{
			MonitorFactory.ModelType.MAG274QRF,
			165
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD,
			165
		},
		{
			MonitorFactory.ModelType.MPG343CQR,
			165
		},
		{
			MonitorFactory.ModelType.AG321CQR,
			165
		},
		{
			MonitorFactory.ModelType.AG321CR,
			165
		},
		{
			MonitorFactory.ModelType.MAG272CQP,
			165
		},
		{
			MonitorFactory.ModelType.MAG322CQP,
			165
		},
		{
			MonitorFactory.ModelType.PAG304CR2,
			200
		},
		{
			MonitorFactory.ModelType.MAG245R,
			144
		},
		{
			MonitorFactory.ModelType.MAG275R,
			144
		},
		{
			MonitorFactory.ModelType.MAG301CR3,
			200
		},
		{
			MonitorFactory.ModelType.MAG274R2,
			165
		},
		{
			MonitorFactory.ModelType.MAG2742,
			165
		},
		{
			MonitorFactory.ModelType.MAG273R2,
			165
		},
		{
			MonitorFactory.ModelType.MAG2732,
			165
		},
		{
			MonitorFactory.ModelType.MAG301RF,
			200
		},
		{
			MonitorFactory.ModelType.MPG323CQR,
			165
		},
		{
			MonitorFactory.ModelType.MPG273CQR,
			165
		},
		{
			MonitorFactory.ModelType.MPG341QR,
			144
		},
		{
			MonitorFactory.ModelType.MAG324CP,
			165
		},
		{
			MonitorFactory.ModelType.MAG245R2,
			170
		},
		{
			MonitorFactory.ModelType.MPG321QRF_QD,
			175
		},
		{
			MonitorFactory.ModelType.MAG321QR,
			165
		},
		{
			MonitorFactory.ModelType.MAG274CP,
			165
		},
		{
			MonitorFactory.ModelType.MAG275R2,
			170
		},
		{
			MonitorFactory.ModelType.MPG321UR_QD,
			144
		},
		{
			MonitorFactory.ModelType.MAG281URF,
			144
		},
		{
			MonitorFactory.ModelType.MAG281URV,
			60
		},
		{
			MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition,
			144
		},
		{
			MonitorFactory.ModelType.MPG273CQRX_QD,
			240
		},
		{
			MonitorFactory.ModelType.MAG274QRX,
			240
		},
		{
			MonitorFactory.ModelType.MPG273CQR_QD,
			165
		},
		{
			MonitorFactory.ModelType.MAG273CQR,
			165
		},
		{
			MonitorFactory.ModelType.MAG401QR,
			155
		},
		{
			MonitorFactory.ModelType.MAG321QR_QD,
			170
		},
		{
			MonitorFactory.ModelType.MEG342C_QD_OLED,
			175
		},
		{
			MonitorFactory.ModelType.MAG325CQRF_QD,
			170
		},
		{
			MonitorFactory.ModelType.MAG275CQRF_QD,
			170
		},
		{
			MonitorFactory.ModelType.MAG274UPF,
			144
		},
		{
			MonitorFactory.ModelType.MAG325CQRXF,
			240
		},
		{
			MonitorFactory.ModelType.MAG275CQRXF,
			240
		},
		{
			MonitorFactory.ModelType.MAG323UPF,
			160
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD_E2,
			180
		},
		{
			MonitorFactory.ModelType.MAG341CQP_QD_OLED,
			175
		},
		{
			MonitorFactory.ModelType.MPG491CQP_QD_OLED,
			144
		},
		{
			MonitorFactory.ModelType.MAG322UPF,
			160
		},
		{
			MonitorFactory.ModelType.MPG274URF_QD,
			160
		},
		{
			MonitorFactory.ModelType.MPG271QRX_QD_OLED,
			360
		},
		{
			MonitorFactory.ModelType.MPG321URX_QD_OLED,
			240
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD_E2_MH,
			180
		},
		{
			MonitorFactory.ModelType.MPG341CQPX_QD_OLED,
			240
		},
		{
			MonitorFactory.ModelType.MPG275CQRXF,
			240
		},
		{
			MonitorFactory.ModelType.MAG275CQRF_QD_E2,
			180
		},
		{
			MonitorFactory.ModelType.MPG345CQR_QD,
			180
		},
		{
			MonitorFactory.ModelType.MAG325CQRF_QD_E2,
			180
		},
		{
			MonitorFactory.ModelType.MPG325CQRXF,
			280
		},
		{
			MonitorFactory.ModelType.MPG321CURX_QD_OLED,
			240
		},
		{
			MonitorFactory.ModelType.MPG491CQPX_QD_OLED,
			240
		},
		{
			MonitorFactory.ModelType.MPG321URXW_QD_OLED,
			240
		},
		{
			MonitorFactory.ModelType.MPG322URX_QD_OLED,
			240
		},
		{
			MonitorFactory.ModelType.MPG272URX_QD_OLED,
			240
		},
		{
			MonitorFactory.ModelType.MAG272URDFE16,
			160
		},
		{
			MonitorFactory.ModelType.MAG322URDFE16,
			160
		},
		{
			MonitorFactory.ModelType.MPG274URDFWE16M,
			160
		},
		{
			MonitorFactory.ModelType.MPG346CQRFX24,
			240
		},
		{
			MonitorFactory.ModelType.MPG242RX60N,
			600
		}
	};

	private List<MonitorFactory.ModelType> SpectumBarSupportList = new List<MonitorFactory.ModelType> { MonitorFactory.ModelType.MEG342C_QD_OLED };

	private List<string> splitWindowFuncList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.Window),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Application)
	};

	private string refreshrateText;

	private string refreshrateTagText;

	private Visibility smartRGBVisible = (Visibility)2;

	private UserControl curCtrl;

	private NamedPipeClient namedPipeClient;

	private MonitorDetector monitorDetector;

	private ProfileManager profileMagr;

	private MonitorCtrlUnit monitorCtrlUnit = MonitorCtrlUnit.GetInstance();

	private int selectedTempMode = -1;

	private ProfileConverter pConverter;

	private string deleteProfileName = string.Empty;

	private GamingMonitor.Monitor.SteelSeries.Unit SteelSeriesUnit;

	private DeviceCoordinator devCoordinator;

	private DisplayController displayController;

	private GamingMonitor.Monitor.Remote.Unit RemoteUnit;

	private Receiver LEDReceiver;

	private GamingMonitor.Monitor.MysticLight.Unit LEDUnit;

	private MicroKeyUnit microKeyUnit;

	private AmbientLightUnit ambientLightUnit;

	public dlg_onRecognizeTaskFinished OnRecognizeTaskFinished;

	public dlg_onAmbientLightTaskFinished OnAmbientLightTaskFinished;

	public dlg_onEditFunction OnEditFunction;

	private UACUtility uacUtility;

	private FWUpdater fwUpdater;

	private JoystickLibraryUnit joystickLibraryUnit;

	private JoystickDetector JoystickDetector;

	private MCUUpdater mcuUpdater;

	private JoystickFWUpdater joystickFWUpdater;

	private InstallUnit nortonInstallUnit;

	private bool leftButtonEnable;

	private bool rightButtonEnable = true;

	private int curSelecedMonitor;

	private string curMonitorTitle = string.Empty;

	private int countJ;

	private string curFWVersion = string.Empty;

	private int pValue;

	private int tempPValue;

	public MonitorInfo MonitorDeviceSelectItem
	{
		get
		{
			return monitorDeviceSelectItem;
		}
		set
		{
			monitorDeviceSelectItem = value;
			OnPropertyChanged("MonitorDeviceSelectItem");
		}
	}

	public bool AIMenuVisible
	{
		get
		{
			return aiMenuVisible;
		}
		set
		{
			aiMenuVisible = value;
			OnPropertyChanged("AIMenuVisible");
		}
	}

	public int MonitorDeviceIndex
	{
		get
		{
			return monitorDeviceIndex;
		}
		set
		{
			if (value < 0)
			{
				monitorDeviceIndex = preMonitorDeviceIndex;
			}
			else
			{
				monitorDeviceIndex = value;
			}
			OnPropertyChanged("MonitorDeviceIndex");
		}
	}

	public List<MonitorInfo> MonitorList
	{
		get
		{
			return monitorList;
		}
		set
		{
			monitorList = value;
			OnPropertyChanged("MonitorList");
		}
	}

	public Visibility MicrokeyVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return microkeyVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			microkeyVisible = value;
			OnPropertyChanged("MicrokeyVisible");
		}
	}

	public Visibility JoystickVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return joystickVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			joystickVisible = value;
			OnPropertyChanged("JoystickVisible");
		}
	}

	public Visibility FirmwareVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return firmwareVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			firmwareVisible = value;
			OnPropertyChanged("FirmwareVisible");
		}
	}

	public string QRCodeFWVersion
	{
		get
		{
			return qrCodeFWVersion;
		}
		set
		{
			qrCodeFWVersion = value;
			OnPropertyChanged("QRCodeFWVersion");
		}
	}

	public string QRCodeBarCode
	{
		get
		{
			return qrCodeBarCode;
		}
		set
		{
			qrCodeBarCode = value;
			OnPropertyChanged("QRCodeBarCode");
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

	public string FWVersion
	{
		get
		{
			return fwVersion;
		}
		set
		{
			fwVersion = value;
			OnPropertyChanged("FWVersion");
		}
	}

	public bool SpectrumBarEnable
	{
		get
		{
			return spectrumBarEnable;
		}
		set
		{
			spectrumBarEnable = value;
			OnPropertyChanged("SpectrumBarEnable");
		}
	}

	public bool NortonBtnEnable
	{
		get
		{
			return nortonBtnEnable;
		}
		set
		{
			nortonBtnEnable = value;
			OnPropertyChanged("NortonBtnEnable");
		}
	}

	public bool NortonBtnVisible
	{
		get
		{
			return nortonBtnVisible;
		}
		set
		{
			nortonBtnVisible = value;
			OnPropertyChanged("NortonBtnVisible");
		}
	}

	public bool DisablePanelVisible
	{
		get
		{
			return disablePanelVisible;
		}
		set
		{
			disablePanelVisible = value;
			OnPropertyChanged("DisablePanelVisible");
		}
	}

	public string CheckPanelNamePopupContext
	{
		get
		{
			return checkPanelNamePopupContext;
		}
		set
		{
			checkPanelNamePopupContext = value;
			OnPropertyChanged("CheckPanelNamePopupContext");
		}
	}

	public string FirmwareUpdateTitle
	{
		get
		{
			return firmwareUpdateTitle;
		}
		set
		{
			firmwareUpdateTitle = value;
			OnPropertyChanged("FirmwareUpdateTitle");
		}
	}

	public string MCUVersion
	{
		get
		{
			return mcuVersion;
		}
		set
		{
			mcuVersion = value;
			OnPropertyChanged("MCUVersion");
		}
	}

	public string MCUFWFileStatus
	{
		get
		{
			return mcuFWFIleStatus;
		}
		set
		{
			mcuFWFIleStatus = value;
			OnPropertyChanged("MCUFWFileStatus");
		}
	}

	public string JoystickFWFileStatus
	{
		get
		{
			return joystickFWFIleStatus;
		}
		set
		{
			joystickFWFIleStatus = value;
			OnPropertyChanged("JoystickFWFileStatus");
		}
	}

	public string JoystickChipA
	{
		get
		{
			return joystickChipA;
		}
		set
		{
			joystickChipA = value;
			OnPropertyChanged("JoystickChipA");
		}
	}

	public string JoystickChipB
	{
		get
		{
			return joystickChipB;
		}
		set
		{
			joystickChipB = value;
			OnPropertyChanged("JoystickChipB");
		}
	}

	public bool EDIDItemVisible
	{
		get
		{
			return edidItemVisible;
		}
		set
		{
			edidItemVisible = value;
			OnPropertyChanged("EDIDItemVisible");
		}
	}

	public Visibility TrueColorVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return trueColorVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			trueColorVisible = value;
			OnPropertyChanged("TrueColorVisible");
		}
	}

	public Visibility SteelSeriesVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return steelSeriesVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			steelSeriesVisible = value;
			OnPropertyChanged("SteelSeriesVisible");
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

	public bool CustomProfileButtomDisable
	{
		get
		{
			return customProfileButtonDisable;
		}
		set
		{
			customProfileButtonDisable = value;
			OnPropertyChanged("CustomProfileButtomDisable");
		}
	}

	public string SmartBrightnessText1
	{
		get
		{
			return smartBrightnessText1;
		}
		set
		{
			smartBrightnessText1 = value;
			OnPropertyChanged("SmartBrightnessText1");
		}
	}

	public string SmartBrightnessText2
	{
		get
		{
			return smartBrightnessText2;
		}
		set
		{
			smartBrightnessText2 = value;
			OnPropertyChanged("SmartBrightnessText2");
		}
	}

	public bool AmbientLightEnabled
	{
		get
		{
			return ambientLightEnabled;
		}
		set
		{
			ambientLightEnabled = value;
			OnPropertyChanged("AmbientLightEnabled");
		}
	}

	public bool OneKeyCheckDone
	{
		get
		{
			return onekeyCheckDone;
		}
		set
		{
			onekeyCheckDone = value;
			OnPropertyChanged("OneKeyCheckDone");
		}
	}

	public string OnRecognization2Text
	{
		get
		{
			return onRecognization2Text;
		}
		set
		{
			onRecognization2Text = value;
			OnPropertyChanged("OnRecognization2Text");
		}
	}

	public string OnRecognization1Text
	{
		get
		{
			return onRecognization1Text;
		}
		set
		{
			onRecognization1Text = value;
			OnPropertyChanged("OnRecognization1Text");
		}
	}

	public bool FaceRecEnable
	{
		get
		{
			return faceRecEnable;
		}
		set
		{
			faceRecEnable = value;
			OnPropertyChanged("FaceRecEnable");
		}
	}

	public bool AmbientLightEnable
	{
		get
		{
			return ambientlightEnable;
		}
		set
		{
			ambientlightEnable = value;
			OnPropertyChanged("AmbientLightEnable");
		}
	}

	public bool OneKeyEnable
	{
		get
		{
			return onekeyEnable;
		}
		set
		{
			onekeyEnable = value;
			OnPropertyChanged("OneKeyEnable");
		}
	}

	public Visibility OptimizeVisibe
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return optimizeVisibe;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			optimizeVisibe = value;
			OnPropertyChanged("OptimizeVisibe");
		}
	}

	public bool EnableFuncWithAdmin
	{
		get
		{
			return enableFuncWithAdmin;
		}
		set
		{
			enableFuncWithAdmin = value;
			OnPropertyChanged("EnableFuncWithAdmin");
		}
	}

	public int UpdateFileFontSize
	{
		get
		{
			return updateFileFontSize;
		}
		set
		{
			updateFileFontSize = value;
			OnPropertyChanged("UpdateFileFontSize");
		}
	}

	public string UpdateSucceedText
	{
		get
		{
			return updateSucceedText;
		}
		set
		{
			updateSucceedText = value;
			OnPropertyChanged("UpdateSucceedText");
		}
	}

	public string UpdateFailedText
	{
		get
		{
			return updateFailedText;
		}
		set
		{
			updateFailedText = value;
			OnPropertyChanged("UpdateFailedText");
		}
	}

	public string EDIDFilesText
	{
		get
		{
			return edidFilesText;
		}
		set
		{
			edidFilesText = value;
			OnPropertyChanged("EDIDFilesText");
		}
	}

	public string FWFileText
	{
		get
		{
			return fwFileText;
		}
		set
		{
			fwFileText = value;
			OnPropertyChanged("FWFileText");
		}
	}

	public bool IsProgressVisible
	{
		get
		{
			return isProgressVisible;
		}
		set
		{
			isProgressVisible = value;
			OnPropertyChanged("IsProgressVisible");
		}
	}

	public bool FWButtonVisible
	{
		get
		{
			return fwButtonVisible;
		}
		set
		{
			fwButtonVisible = value;
			OnPropertyChanged("FWButtonVisible");
		}
	}

	public bool IsReadyToUpdate
	{
		get
		{
			return isReadyToUpdate;
		}
		set
		{
			isReadyToUpdate = value;
			OnPropertyChanged("IsReadyToUpdate");
		}
	}

	public string FWDeviceName
	{
		get
		{
			return fwDeviceName;
		}
		set
		{
			fwDeviceName = value;
			OnPropertyChanged("FWDeviceName");
		}
	}

	public bool CheckFWPanelVisible
	{
		get
		{
			return checkFWPanelVisible;
		}
		set
		{
			checkFWPanelVisible = value;
			OnPropertyChanged("CheckFWPanelVisible");
		}
	}

	public string DevModel
	{
		get
		{
			return devModel;
		}
		set
		{
			devModel = value;
			OnPropertyChanged("DevModel");
		}
	}

	public string FWStatusText
	{
		get
		{
			return fwStatusText;
		}
		set
		{
			fwStatusText = value;
			OnPropertyChanged("FWStatusText");
		}
	}

	public int ProgressMaxValue
	{
		get
		{
			return progressMaxValue;
		}
		set
		{
			progressMaxValue = value;
			OnPropertyChanged("ProgressMaxValue");
		}
	}

	public int ProgressValue
	{
		get
		{
			return progressValue;
		}
		set
		{
			progressValue = value;
			OnPropertyChanged("ProgressValue");
		}
	}

	public string TestString
	{
		get
		{
			return testString;
		}
		set
		{
			testString = value;
			OnPropertyChanged("TestString");
		}
	}

	public List<string> SplitWindowFuncList => splitWindowFuncList;

	public string RefreshRateText
	{
		get
		{
			return refreshrateText;
		}
		set
		{
			refreshrateText = value;
			OnPropertyChanged("RefreshRateText");
		}
	}

	public string RefreshRateTagText
	{
		get
		{
			return refreshrateTagText;
		}
		set
		{
			refreshrateTagText = value;
			OnPropertyChanged("RefreshRateTagText");
		}
	}

	public string DisplaySettingCountText
	{
		get
		{
			return displaySettingCountText;
		}
		set
		{
			displaySettingCountText = value;
			OnPropertyChanged("DisplaySettingCountText");
		}
	}

	public Visibility SmartRGBVisible
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return smartRGBVisible;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			smartRGBVisible = value;
			OnPropertyChanged("SmartRGBVisible");
		}
	}

	public UserControl CurCtrl
	{
		get
		{
			return curCtrl;
		}
		set
		{
			curCtrl = value;
			OnPropertyChanged("CurCtrl");
		}
	}

	public bool LeftButtonEnable
	{
		get
		{
			return leftButtonEnable;
		}
		set
		{
			leftButtonEnable = value;
			OnPropertyChanged("LeftButtonEnable");
		}
	}

	public bool RightButtonEnable
	{
		get
		{
			return rightButtonEnable;
		}
		set
		{
			rightButtonEnable = value;
			OnPropertyChanged("RightButtonEnable");
		}
	}

	public int CurSelectedMonitor
	{
		get
		{
			return curSelecedMonitor;
		}
		set
		{
			ChangeDeviceStatus(MonitorCtrlUnit.PageInitStatus.Init);
			curSelecedMonitor = value;
			devCoordinator.SelectMonitor(curSelecedMonitor);
			OnPropertyChanged("CurSelectedMonitor");
		}
	}

	public string CurMonitorTitle
	{
		get
		{
			return curMonitorTitle;
		}
		set
		{
			curMonitorTitle = value;
			OnPropertyChanged("CurMonitorTitle");
		}
	}

	public ObservableCollection<TabInfo> TabCollection
	{
		get
		{
			return tabCollection;
		}
		set
		{
			tabCollection = value;
			OnPropertyChanged("TabCollection");
		}
	}

	public string CurFWVersion => curFWVersion;

	public event dlg_OnCheckTrueColorSupported OnCheckTrueColorSupported;

	public event dlg_OnCheckMonitorPanelName OnCheckPanelName;

	public event dlg_OnLoadMonitorValue OnLoadMonitorValue;

	public event dlg_RemoteSetGlobalSetting OnRemoteSetGlobalSetting;

	public event EventHandler OnExportProfile;

	public event EventHandler OnImportProfile;

	public event EventHandler OnFileFormatError;

	public event dlg_InitGetLongCMD OnInitGetLongCMD;

	public event EventHandler OnOSDFunctionChange;

	public event dlg_OnFaceRecInitFailed OnFaceRecInitFailed;

	public event dlg_OnUpdateMCUDone OnUpdateMCUDone;

	public event dlg_OnUpdateJoystickFWDone OnUpdateJoystickFWDone;

	public event dlg_OnUpdateFWDone OnUpdateFWDone;

	public event dlg_OnUpdateFWFailed OnUpdateFWFailed;

	public event EventHandler OnGetMonitorStatus;

	public event EventHandler OnLoadProfileDone;

	public event EventHandler OnApplySetting;

	public event EventHandler OnSettingDone;

	public event EventHandler OnInitialDone;

	public event EventHandler OnDeviceChanged;

	public event EventHandler OnDeleteProfile;

	public event EventHandler OnStartDeviceDetect;

	public event EventHandler OnGetModelFail;

	public event EventHandler OnDisplaySetting;

	public event EventHandler OnFreeSyncChange;

	public event EventHandler OnRemote;

	public event EventHandler ShowPinCodeEvent;

	public event EventHandler RemotePowerOn;

	public event EventHandler RemoteDeviceChange;

	public event EventHandler OnSettingRGBLED;

	public event EventHandler OnInitGetMonitorStatusDone;

	public event EventHandler OnCheckMonitor;

	public event EventHandler OnAfterCheckCommandDone;

	public event EventHandler OnSystemSettingDone;

	public event dlg_OnDeleteFaceFile OnDeleteFaceFile;

	public event del_OnOneKeyProfileSwitch OnOneKeyProfileSwitch;

	public event EventHandler OnMicroKeyPressedEvent;

	public event PropertyChangedEventHandler PropertyChanged;

	public void SetFunctionStatus(FunctionStatus status)
	{
		currentFuncStatus = status;
	}

	public FunctionStatus GetCurrentFuncStatus()
	{
		return currentFuncStatus;
	}

	private bool CheckIsSupportSpectumBar(MonitorFactory.ModelType model)
	{
		foreach (MonitorFactory.ModelType spectumBarSupport in SpectumBarSupportList)
		{
			if (spectumBarSupport == model)
			{
				return true;
			}
		}
		return false;
	}

	public void SetMysticLightStatus(int value)
	{
		if (CheckIsSupportSpectumBar((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			if (value == 1)
			{
				SpectrumBarEnable = true;
			}
			else
			{
				SpectrumBarEnable = false;
			}
		}
		else
		{
			SpectrumBarEnable = true;
		}
	}

	public void UpdateUI_RefreshText()
	{
		int num = 0;
		foreach (int mode in devCoordinator.GetModeList())
		{
			if (MonitorRefreshRate.ContainsKey((MonitorFactory.ModelType)mode) && num < MonitorRefreshRate[(MonitorFactory.ModelType)mode])
			{
				num = MonitorRefreshRate[(MonitorFactory.ModelType)mode];
			}
		}
		RefreshRateText = num.ToString();
		RefreshRateTagText = num + " Hz";
		if (num < 100)
		{
			OptimizeVisibe = (Visibility)2;
		}
		else
		{
			OptimizeVisibe = (Visibility)0;
		}
	}

	public bool CheckModelOnStartRefreshRateShowing()
	{
		int num = 0;
		foreach (int mode in devCoordinator.GetModeList())
		{
			if (MonitorRefreshRate.ContainsKey((MonitorFactory.ModelType)mode) && num < MonitorRefreshRate[(MonitorFactory.ModelType)mode])
			{
				num = MonitorRefreshRate[(MonitorFactory.ModelType)mode];
			}
		}
		if (num < 100)
		{
			return false;
		}
		return true;
	}

	public void ChangeDeviceStatus(MonitorCtrlUnit.PageInitStatus status)
	{
		monitorCtrlUnit.ChangeInitStatus(status);
	}

	public MicroKeyUnit.FunctionType GetMicroKeyType()
	{
		return MicroKeyUnit.FunctionType.ShowWindow;
	}

	public void onMicroKeyPressed(MicroKeyUnit.FuncActive act, int value)
	{
		if (this.OnMicroKeyPressedEvent != null)
		{
			this.OnMicroKeyPressedEvent(act, null);
		}
	}

	public void onMultiKeyValueFunctionAct(MicroKeyUnit.FuncActive act, List<int> value)
	{
	}

	public List<string> GetKeySubValues(MicroKeyUnit.FuncActive act)
	{
		return null;
	}

	public void AddTabItem(ProfileInfo info, bool isImport)
	{
		foreach (TabInfo item in TabCollection)
		{
			item.TabSelected = false;
		}
		if (isImport)
		{
			monitorCtrlUnit.ConvertAddProfileMode(info);
		}
		info.LinkAppList = monitorCtrlUnit.ModifyAppList(info.LinkAppList, info);
		TabCollection.Add(PageUnit.CreateTabInfo(PageFactory.PageType.Custom, info, TabCollection.Count));
		monitorCtrlUnit.AddNewPorifleWithIconPos(isImport);
		TabCollection.Last().TabSelected = true;
		ProfileChanged(null, null);
	}

	public void RemoveTabItem(string tabName)
	{
		TabInfo tabInfo = null;
		foreach (TabInfo item in TabCollection)
		{
			if (item.Info.FileName.Equals(tabName))
			{
				tabInfo = item;
				break;
			}
		}
		if (tabInfo != null)
		{
			TabCollection.Remove(tabInfo);
		}
	}

	public UserControl GetTabContent(string tabName, object monitorData, object monitorBehavior, int HDRStatus)
	{
		foreach (TabInfo item in TabCollection)
		{
			if (item.Info.FileName.Equals(tabName))
			{
				if (curCtrl != null)
				{
					Console.WriteLine("Remove page");
					((ITabPage)curCtrl).OnDelect -= DeleteTab;
					((ITabPage)curCtrl).OnChangeProfile -= ProfileChanged;
					((ITabPage)curCtrl).OnLoadProfileDone -= LoadProfileDone;
					((ITabPage)curCtrl).OnApplySetting -= WindowViewModel_OnApplySetting;
					((ITabPage)curCtrl).OnSettingDone -= WindowViewModel_OnSettingDone;
					((ITabPage)curCtrl).OnFreeSyncChange -= WindowViewModel_OnFreeSyncChange;
					((ITabPage)curCtrl).OnCheckMonitor -= WindowViewModel_OnCheckMonitor;
					((ITabPage)curCtrl).OnAfterCheckCommandDone -= WindowViewModel_OnAfterCheckCommandDone;
					((ITabPage)curCtrl).OnOSDFunctionChange -= WindowViewModel_OnOSDFunctionChange;
					((ITabPage)curCtrl).OnOSDFunctionChangeLayout -= WindowViewModel_OnOSDFunctionChangeLayout;
					((ITabPage)curCtrl).OnSystemSettingDone -= WindowViewModel_OnSystemSettingDone;
					((ITabPage)curCtrl).OnHDRGrayOutModeToReloadMonitor -= WindowViewModel_OnHDRGrayOutModeToReloadMonitor;
					((ITabPage)curCtrl).OnLoadMonitorUpdateProfileHDRStatus -= WindowViewModel_OnLoadMonitorUpdateProfileHDRStatus;
					((ITabPage)curCtrl).OnChangeStreamTypeWithWrongMode -= WindowViewModel_OnChangeStreamTypeWithWrongMode;
					((ITabPage)curCtrl).OnExportProfile -= WindowViewModel_OnExportProfile;
					((ITabPage)curCtrl).OnImportProfile -= WindowViewModel_OnImportProfile;
					((ITabPage)curCtrl).OnFileFormatError -= WindowViewModel_OnFileFormatError;
				}
				curCtrl = PageFactory.newInstance(item.Type, GetCurModelType());
				if (curCtrl != null)
				{
					Console.WriteLine("Add page");
					item.Info.Tag = item.Tag;
					((FrameworkElement)curCtrl).DataContext = item.Info;
					((ITabPage)curCtrl).Init_UpdateUI();
					((ITabPage)curCtrl).OnDelect += DeleteTab;
					((ITabPage)curCtrl).OnChangeProfile += ProfileChanged;
					((ITabPage)curCtrl).OnLoadProfileDone += LoadProfileDone;
					((ITabPage)curCtrl).OnApplySetting += WindowViewModel_OnApplySetting;
					((ITabPage)curCtrl).OnSettingDone += WindowViewModel_OnSettingDone;
					((ITabPage)curCtrl).OnFreeSyncChange += WindowViewModel_OnFreeSyncChange;
					((ITabPage)curCtrl).OnCheckMonitor += WindowViewModel_OnCheckMonitor;
					((ITabPage)curCtrl).OnAfterCheckCommandDone += WindowViewModel_OnAfterCheckCommandDone;
					((ITabPage)curCtrl).OnOSDFunctionChange += WindowViewModel_OnOSDFunctionChange;
					((ITabPage)curCtrl).OnOSDFunctionChangeLayout += WindowViewModel_OnOSDFunctionChangeLayout;
					((ITabPage)curCtrl).OnSystemSettingDone += WindowViewModel_OnSystemSettingDone;
					((ITabPage)curCtrl).OnHDRGrayOutModeToReloadMonitor += WindowViewModel_OnHDRGrayOutModeToReloadMonitor;
					((ITabPage)curCtrl).OnLoadMonitorUpdateProfileHDRStatus += WindowViewModel_OnLoadMonitorUpdateProfileHDRStatus;
					((ITabPage)curCtrl).OnChangeStreamTypeWithWrongMode += WindowViewModel_OnChangeStreamTypeWithWrongMode;
					((ITabPage)curCtrl).OnExportProfile += WindowViewModel_OnExportProfile;
					((ITabPage)curCtrl).OnImportProfile += WindowViewModel_OnImportProfile;
					((ITabPage)curCtrl).OnFileFormatError += WindowViewModel_OnFileFormatError;
					((ITabPage)curCtrl).LoadMonitorStatus(monitorData, monitorBehavior, HDRStatus);
					return curCtrl;
				}
			}
		}
		return null;
	}

	public UserControl GetTabContent(string tabName, object monitorData)
	{
		foreach (TabInfo item in TabCollection)
		{
			if (item.Info.FileName.Equals(tabName))
			{
				if (curCtrl != null)
				{
					Console.WriteLine("Remove page");
					((ITabPage)curCtrl).OnDelect -= DeleteTab;
					((ITabPage)curCtrl).OnChangeProfile -= ProfileChanged;
					((ITabPage)curCtrl).OnLoadProfileDone -= LoadProfileDone;
					((ITabPage)curCtrl).OnApplySetting -= WindowViewModel_OnApplySetting;
					((ITabPage)curCtrl).OnSettingDone -= WindowViewModel_OnSettingDone;
					((ITabPage)curCtrl).OnFreeSyncChange -= WindowViewModel_OnFreeSyncChange;
					((ITabPage)curCtrl).OnCheckMonitor -= WindowViewModel_OnCheckMonitor;
					((ITabPage)curCtrl).OnAfterCheckCommandDone -= WindowViewModel_OnAfterCheckCommandDone;
					((ITabPage)curCtrl).OnOSDFunctionChange -= WindowViewModel_OnOSDFunctionChange;
					((ITabPage)curCtrl).OnOSDFunctionChangeLayout -= WindowViewModel_OnOSDFunctionChangeLayout;
					((ITabPage)curCtrl).OnSystemSettingDone -= WindowViewModel_OnSystemSettingDone;
					((ITabPage)curCtrl).OnHDRGrayOutModeToReloadMonitor -= WindowViewModel_OnHDRGrayOutModeToReloadMonitor;
					((ITabPage)curCtrl).OnLoadMonitorUpdateProfileHDRStatus -= WindowViewModel_OnLoadMonitorUpdateProfileHDRStatus;
					((ITabPage)curCtrl).OnChangeStreamTypeWithWrongMode -= WindowViewModel_OnChangeStreamTypeWithWrongMode;
					((ITabPage)curCtrl).OnExportProfile -= WindowViewModel_OnExportProfile;
					((ITabPage)curCtrl).OnImportProfile -= WindowViewModel_OnImportProfile;
					((ITabPage)curCtrl).OnFileFormatError -= WindowViewModel_OnFileFormatError;
				}
				curCtrl = PageFactory.newInstance(item.Type, GetCurModelType());
				if (curCtrl != null)
				{
					Console.WriteLine("Add page");
					item.Info.Tag = item.Tag;
					((FrameworkElement)curCtrl).DataContext = item.Info;
					((ITabPage)curCtrl).Init_UpdateUI();
					((ITabPage)curCtrl).OnDelect += DeleteTab;
					((ITabPage)curCtrl).OnChangeProfile += ProfileChanged;
					((ITabPage)curCtrl).OnLoadProfileDone += LoadProfileDone;
					((ITabPage)curCtrl).OnApplySetting += WindowViewModel_OnApplySetting;
					((ITabPage)curCtrl).OnSettingDone += WindowViewModel_OnSettingDone;
					((ITabPage)curCtrl).OnFreeSyncChange += WindowViewModel_OnFreeSyncChange;
					((ITabPage)curCtrl).OnCheckMonitor += WindowViewModel_OnCheckMonitor;
					((ITabPage)curCtrl).OnAfterCheckCommandDone += WindowViewModel_OnAfterCheckCommandDone;
					((ITabPage)curCtrl).OnOSDFunctionChange += WindowViewModel_OnOSDFunctionChange;
					((ITabPage)curCtrl).OnOSDFunctionChangeLayout += WindowViewModel_OnOSDFunctionChangeLayout;
					((ITabPage)curCtrl).OnSystemSettingDone += WindowViewModel_OnSystemSettingDone;
					((ITabPage)curCtrl).OnHDRGrayOutModeToReloadMonitor += WindowViewModel_OnHDRGrayOutModeToReloadMonitor;
					((ITabPage)curCtrl).OnLoadMonitorUpdateProfileHDRStatus += WindowViewModel_OnLoadMonitorUpdateProfileHDRStatus;
					((ITabPage)curCtrl).OnChangeStreamTypeWithWrongMode += WindowViewModel_OnChangeStreamTypeWithWrongMode;
					((ITabPage)curCtrl).OnExportProfile += WindowViewModel_OnExportProfile;
					((ITabPage)curCtrl).OnImportProfile += WindowViewModel_OnImportProfile;
					((ITabPage)curCtrl).OnFileFormatError += WindowViewModel_OnFileFormatError;
					((ITabPage)curCtrl).LoadMonitorStatus(monitorData);
					return curCtrl;
				}
			}
		}
		return null;
	}

	private void WindowViewModel_OnFileFormatError(object sender, EventArgs e)
	{
		if (this.OnFileFormatError != null)
		{
			this.OnFileFormatError(null, null);
		}
	}

	private void WindowViewModel_OnImportProfile(object sender, EventArgs e)
	{
		if (this.OnImportProfile != null)
		{
			this.OnImportProfile(sender, null);
		}
	}

	private void WindowViewModel_OnExportProfile(object sender, EventArgs e)
	{
		if (this.OnExportProfile != null)
		{
			this.OnExportProfile(null, null);
		}
	}

	public UserControl GetTabContentByIndex(string index, object monitorData)
	{
		foreach (TabInfo item in TabCollection)
		{
			if (item.Tag.Equals(index))
			{
				if (curCtrl != null)
				{
					Console.WriteLine("Remove page");
					((ITabPage)curCtrl).OnDelect -= DeleteTab;
					((ITabPage)curCtrl).OnChangeProfile -= ProfileChanged;
					((ITabPage)curCtrl).OnLoadProfileDone -= LoadProfileDone;
					((ITabPage)curCtrl).OnApplySetting -= WindowViewModel_OnApplySetting;
					((ITabPage)curCtrl).OnSettingDone -= WindowViewModel_OnSettingDone;
					((ITabPage)curCtrl).OnFreeSyncChange -= WindowViewModel_OnFreeSyncChange;
					((ITabPage)curCtrl).OnCheckMonitor -= WindowViewModel_OnCheckMonitor;
					((ITabPage)curCtrl).OnAfterCheckCommandDone -= WindowViewModel_OnAfterCheckCommandDone;
					((ITabPage)curCtrl).OnOSDFunctionChange -= WindowViewModel_OnOSDFunctionChange;
					((ITabPage)curCtrl).OnOSDFunctionChangeLayout -= WindowViewModel_OnOSDFunctionChangeLayout;
					((ITabPage)curCtrl).OnSystemSettingDone -= WindowViewModel_OnSystemSettingDone;
					((ITabPage)curCtrl).OnHDRGrayOutModeToReloadMonitor -= WindowViewModel_OnHDRGrayOutModeToReloadMonitor;
					((ITabPage)curCtrl).OnLoadMonitorUpdateProfileHDRStatus -= WindowViewModel_OnLoadMonitorUpdateProfileHDRStatus;
					((ITabPage)curCtrl).OnChangeStreamTypeWithWrongMode -= WindowViewModel_OnChangeStreamTypeWithWrongMode;
					((ITabPage)curCtrl).OnExportProfile -= WindowViewModel_OnExportProfile;
					((ITabPage)curCtrl).OnImportProfile -= WindowViewModel_OnImportProfile;
					((ITabPage)curCtrl).OnFileFormatError -= WindowViewModel_OnFileFormatError;
				}
				curCtrl = PageFactory.newInstance(item.Type, GetCurModelType());
				if (curCtrl != null)
				{
					Console.WriteLine("add page");
					item.Info.Tag = item.Tag;
					((FrameworkElement)curCtrl).DataContext = item.Info;
					((ITabPage)curCtrl).Init_UpdateUI();
					((ITabPage)curCtrl).OnDelect += DeleteTab;
					((ITabPage)curCtrl).OnChangeProfile += ProfileChanged;
					((ITabPage)curCtrl).OnLoadProfileDone += LoadProfileDone;
					((ITabPage)curCtrl).OnApplySetting += WindowViewModel_OnApplySetting;
					((ITabPage)curCtrl).OnSettingDone += WindowViewModel_OnSettingDone;
					((ITabPage)curCtrl).OnFreeSyncChange += WindowViewModel_OnFreeSyncChange;
					((ITabPage)curCtrl).OnCheckMonitor += WindowViewModel_OnCheckMonitor;
					((ITabPage)curCtrl).OnAfterCheckCommandDone += WindowViewModel_OnAfterCheckCommandDone;
					((ITabPage)curCtrl).OnOSDFunctionChange += WindowViewModel_OnOSDFunctionChange;
					((ITabPage)curCtrl).OnOSDFunctionChangeLayout += WindowViewModel_OnOSDFunctionChangeLayout;
					((ITabPage)curCtrl).OnSystemSettingDone += WindowViewModel_OnSystemSettingDone;
					((ITabPage)curCtrl).OnHDRGrayOutModeToReloadMonitor += WindowViewModel_OnHDRGrayOutModeToReloadMonitor;
					((ITabPage)curCtrl).OnLoadMonitorUpdateProfileHDRStatus += WindowViewModel_OnLoadMonitorUpdateProfileHDRStatus;
					((ITabPage)curCtrl).OnChangeStreamTypeWithWrongMode += WindowViewModel_OnChangeStreamTypeWithWrongMode;
					((ITabPage)curCtrl).OnExportProfile += WindowViewModel_OnExportProfile;
					((ITabPage)curCtrl).OnImportProfile += WindowViewModel_OnImportProfile;
					((ITabPage)curCtrl).OnFileFormatError += WindowViewModel_OnFileFormatError;
					((ITabPage)curCtrl).LoadMonitorStatus(monitorData);
					return curCtrl;
				}
			}
		}
		return null;
	}

	private void WindowViewModel_OnChangeStreamTypeWithWrongMode(object sender, EventArgs e)
	{
		TabCollection[0].TabSelected = true;
		LoadMonitorStatus();
	}

	private void WindowViewModel_OnLoadMonitorUpdateProfileHDRStatus(object sender, EventArgs e)
	{
		if ((int)sender == 1)
		{
			SetPreProfile(TabCollection[0].Info.FileName);
			{
				foreach (TabInfo item in TabCollection)
				{
					if (GamingMonitor.TabPage.Control.OSDBehavior.HDRMode.Unit.CheckModeReLoadMonitorStatus(GetCurModelType(), item.Info.Type) && item.IsEnabled && !item.Tag.Equals("0"))
					{
						item.IsEnabled = false;
					}
				}
				return;
			}
		}
		foreach (TabInfo item2 in TabCollection)
		{
			if (GamingMonitor.TabPage.Control.OSDBehavior.HDRMode.Unit.CheckModeReLoadMonitorStatus(GetCurModelType(), item2.Info.Type) && !item2.IsEnabled)
			{
				item2.IsEnabled = true;
			}
		}
	}

	private void WindowViewModel_OnHDRGrayOutModeToReloadMonitor(object sender, EventArgs e)
	{
		if ((int)sender == 1)
		{
			bool flag = false;
			foreach (TabInfo item in TabCollection)
			{
				if (item.TabSelected && GamingMonitor.TabPage.Control.OSDBehavior.HDRMode.Unit.CheckModeReLoadMonitorStatus(GetCurModelType(), item.Info.Type))
				{
					flag = true;
					break;
				}
			}
			foreach (TabInfo item2 in TabCollection)
			{
				if (GamingMonitor.TabPage.Control.OSDBehavior.HDRMode.Unit.CheckModeReLoadMonitorStatus(GetCurModelType(), item2.Info.Type) && item2.IsEnabled && !item2.Tag.Equals("0"))
				{
					item2.IsEnabled = false;
				}
			}
			if (flag)
			{
				TabCollection[0].TabSelected = true;
				Console.WriteLine("WindowViewModel_OnOSDFunctionChange");
				LoadMonitorStatus();
			}
			return;
		}
		foreach (TabInfo item3 in TabCollection)
		{
			if (GamingMonitor.TabPage.Control.OSDBehavior.HDRMode.Unit.CheckModeReLoadMonitorStatus(GetCurModelType(), item3.Info.Type) && !item3.IsEnabled)
			{
				item3.IsEnabled = true;
			}
		}
	}

	private void WindowViewModel_OnSystemSettingDone(object sender, EventArgs e)
	{
		if (this.OnSystemSettingDone != null)
		{
			this.OnSystemSettingDone(null, null);
		}
	}

	private void WindowViewModel_OnOSDFunctionChangeLayout(object sender, EventArgs e)
	{
		BaseCmd baseCmd = sender as BaseCmd;
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
		if (((uint)(currentModel - 63) <= 1u || (uint)(currentModel - 66) <= 1u || currentModel == MonitorFactory.ModelType.MAG2732) && baseCmd.CmdType == CommandType.ECOMode)
		{
			if (baseCmd.CmdValue == 1)
			{
				CustomProfileButtomDisable = false;
			}
			else
			{
				CustomProfileButtomDisable = true;
			}
		}
	}

	private void WindowViewModel_OnOSDFunctionChange(object sender, EventArgs e)
	{
		switch ((MonitorFactory.ModelType)devCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			if (this.OnOSDFunctionChange != null)
			{
				this.OnOSDFunctionChange(null, null);
			}
			TabCollection[0].TabSelected = true;
			Console.WriteLine("WindowViewModel_OnOSDFunctionChange");
			LoadMonitorStatus();
			break;
		}
	}

	private void WindowViewModel_OnAfterCheckCommandDone(object sender, EventArgs e)
	{
		if (this.OnAfterCheckCommandDone != null)
		{
			this.OnAfterCheckCommandDone(null, null);
		}
	}

	private void WindowViewModel_OnCheckMonitor(object sender, EventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			this.OnCheckMonitor(null, null);
		}
	}

	private void WindowViewModel_OnFreeSyncChange(object sender, EventArgs e)
	{
		if (this.OnFreeSyncChange != null)
		{
			this.OnFreeSyncChange(sender, null);
		}
	}

	private void WindowViewModel_OnSettingDone(object sender, EventArgs e)
	{
		if (devCoordinator.IsDllInitial() && this.OnSettingDone != null)
		{
			this.OnSettingDone(null, null);
		}
	}

	private void WindowViewModel_OnApplySetting(object sender, EventArgs e)
	{
		if (this.OnApplySetting != null)
		{
			this.OnApplySetting(null, null);
		}
	}

	public void TCPStop()
	{
		RemoteUnit.Stop();
	}

	public void Close()
	{
		devCoordinator.Dispose();
		monitorCtrlUnit.Dispose();
		monitorDetector.Dispose();
		if (namedPipeClient != null)
		{
			namedPipeClient.Close();
		}
		RemoteUnit.Stop();
		RemoteUnit.Close();
		fwUpdater.StopNonSleep();
		fwUpdater.Release();
		joystickLibraryUnit.Dispose();
		nortonInstallUnit.StopThread();
		GamingMonitor.Message.MsgSender.SendUACCloseMsg("WinDetector");
	}

	public void SessionChange(bool isChanged)
	{
		devCoordinator.ChangeStatus(isChanged);
		monitorCtrlUnit.ChangeStatus(isChanged);
		monitorDetector.ChangeStatus(isChanged);
		namedPipeClient.ChangeStatus(isChanged);
		ChangeRemoteStatus(isChanged);
		fwUpdater.ChangeStatus(isChanged);
	}

	private void ChangeRemoteStatus(bool isChanged)
	{
		if (CheckRemoteEnabled())
		{
			if (isChanged)
			{
				RemoteUnit.Start();
			}
			else
			{
				RemoteUnit.Stop();
			}
		}
	}

	public bool SupportMonitors()
	{
		if (MonitorList.Count > 1)
		{
			return true;
		}
		return false;
	}

	public int GetMonitorNumber()
	{
		return MonitorList.Count;
	}

	public bool SelectMonitor(int value)
	{
		if (monitorList.Count > value && value >= 0)
		{
			CurSelectedMonitor = value;
			preMonitorDeviceIndex = value;
			MonitorDeviceSelectItem = MonitorList[value];
			ChangeRemoteCheckStatus(GamingMonitor.Monitor.Remote.Unit.RemoteStatus.Check);
			SendMessageToClient(Package.ConnectType.ServerDeviceChanged, CommandType.None, "");
			CurMonitorTitle = monitorList[value].ID;
			ChangeMonitor(CurSelectedMonitor);
			GamingMonitor.Message.MsgSender.SendSwitchMonitorMsg(CurSelectedMonitor, 0);
			return true;
		}
		return false;
	}

	public bool RemoteSelectMonitor(int value)
	{
		int num = CurSelectedMonitor + value;
		if (num >= 0 && num < MonitorList.Count)
		{
			ChangeRemoteCheckStatus(GamingMonitor.Monitor.Remote.Unit.RemoteStatus.Check);
			CurSelectedMonitor = num;
			preMonitorDeviceIndex = num;
			SetMysticLightDeviceIndex(CurSelectedMonitor);
			CurMonitorTitle = monitorList[CurSelectedMonitor].ID;
			devCoordinator.RemoteChangeMonitor(CurSelectedMonitor);
			GamingMonitor.Message.MsgSender.SendSwitchMonitorMsg(CurSelectedMonitor, 0);
			return true;
		}
		return false;
	}

	public void MonitorDeviceChange()
	{
		monitorDetector.DeviceChanged();
	}

	public void CheckAppLinkStatus()
	{
		monitorCtrlUnit.CheckAppLinkQueue();
	}

	public void SendMessageToClient(Package.ConnectType connectType, CommandType commandType, string commandValue)
	{
		monitorCtrlUnit.SendMessageToClient(connectType, commandType, commandValue);
	}

	public void ChangeRemoteCheckStatus(GamingMonitor.Monitor.Remote.Unit.RemoteStatus status)
	{
		monitorCtrlUnit.ChangeRemoteCheckStatus(status);
	}

	public void Init()
	{
		uacUtility = UACUtility.GetInstance();
		devCoordinator = DeviceCoordinator.GetInstance();
		devCoordinator.OnInitialDone += devCoordinator_OnInitialDone;
		devCoordinator.OnGetModelFail += devCoordinator_OnGetModelFail;
		devCoordinator.Init();
		profileMagr = new ProfileManager();
		monitorDetector = MonitorDetector.GetInstance();
		monitorDetector.OnStartupDetected += monitorDetector_OnStartupDetected;
		monitorDetector.OnDetected += monitorDetector_OnDetected;
		monitorDetector.Start();
		displayController = DisplayController.GetInstance();
		displayController.OnSet += displayController_OnSet;
		SteelSeriesUnit = new GamingMonitor.Monitor.SteelSeries.Unit();
		monitorCtrlUnit.RemotePowerOn += monitorCtrlUnit_RemotePowerOn;
		monitorCtrlUnit.RemoteDeviceChange += monitorCtrlUnit_RemoteDeviceChange;
		monitorCtrlUnit.OnSettingRGBLED += monitorCtrlUnit_OnSettingRGBLED;
		monitorCtrlUnit.OnGetMonitorStatus += monitorCtrlUnit_OnGetMonitorStatus;
		monitorCtrlUnit.OnInitGetMonitorStatusDone += monitorCtrlUnit_OnInitGetMonitorStatusDone;
		monitorCtrlUnit.OnOneKeySwitchProfile += MonitorCtrlUnit_OnOneKeySwitchProfile;
		monitorCtrlUnit.OnOneKeyStartAmbientLight += MonitorCtrlUnit_OnOneKeyStartAmbientLight;
		monitorCtrlUnit.OnOneKeyChecking += monitorCtrlUnit_OnOneChecking;
		MonitorCtrlUnit obj = monitorCtrlUnit;
		obj.OnECOModeChange = (MonitorCtrlUnit.dlg_ECOModeChange)Delegate.Combine(obj.OnECOModeChange, new MonitorCtrlUnit.dlg_ECOModeChange(monitorCtrlUnit_OnECOModeChange));
		monitorCtrlUnit.OnGetPanelName += MonitorCtrlUnit_OnGetPanelName;
		monitorCtrlUnit.OnRemoteSetGlobalSetting += MonitorCtrlUnit_OnRemoteSetGlobalSetting;
		monitorCtrlUnit.OnInitGetLongCMD += MonitorCtrlUnit_OnInitGetLongCMD;
		RemoteUnit = GamingMonitor.Monitor.Remote.Unit.GetInstance();
		RemoteUnit.OnRemote += RemoteUnit_OnRemote;
		RemoteUnit.ShowPinCodeEvent += RemoteUnit_ShowPinCodeEvent;
		RemoteUnit.Init();
		LEDReceiver = Receiver.GetInstance();
		LEDUnit = GamingMonitor.Monitor.MysticLight.Unit.GetInstance();
		if (CheckRemoteEnabled())
		{
			RemoteUnit.Start();
		}
		microKeyUnit = MicroKeyUnit.GetInstance();
		microKeyUnit.AddKeyFunction(this);
		microKeyUnit.OnEditKeyFunction += MicroKeyUnit_OnEditKeyFunction;
		ambientLightUnit = AmbientLightUnit.GetInstance();
		fwUpdater = FWUpdater.GetInstance();
		fwUpdater.OnUpdatingStatus += FwUpdater_OnUpdatingStatus;
		fwUpdater.OnUpdateFailed += FwUpdater_OnUpdateFailed;
		fwUpdater.UpdateToolMiss += FwUpdater_UpdateToolMiss;
		fwUpdater.Start();
		joystickLibraryUnit = JoystickLibraryUnit.GetInstance();
		JoystickDetector = JoystickDetector.GetInstance();
		mcuUpdater = MCUUpdater.GetInstance();
		mcuUpdater.OnUpdateDone += McuUpdater_OnUpdateDone;
		mcuUpdater.Start();
		joystickFWUpdater = JoystickFWUpdater.GetInstance();
		joystickFWUpdater.OnUpdateDone += JoystickFWUpdater_OnUpdateDone;
		joystickFWUpdater.Start();
		nortonInstallUnit = InstallUnit.GetInstance();
		nortonInstallUnit.OnInstallDone += NortonInstallUnit_OnInstallDone;
		nortonInstallUnit.OnInstallStart += NortonInstallUnit_OnInstallStart;
	}

	private void MonitorCtrlUnit_OnInitGetLongCMD(byte[] Getbuff, byte[] Behbuff, int HDRStatus)
	{
		UpdateBarCodeText();
		UpdateFWVersionText();
		checkNortonIsInstall();
		if (this.OnInitGetLongCMD != null)
		{
			this.OnInitGetLongCMD(Getbuff, Behbuff, HDRStatus);
		}
	}

	public void UpdateFWVersionText()
	{
		QRCodeFWVersion = LanguageProvider.FindString(LanguageProvider.ResourceType.FWVersion) + devCoordinator.GetFWVersion();
	}

	public void UpdateBarCodeText()
	{
		QRCodeBarCode = LanguageProvider.FindString(LanguageProvider.ResourceType.SerialNumber) + devCoordinator.GetBarCode();
	}

	private void FwUpdater_UpdateToolMiss()
	{
		UpdateFailedText = "Not found update tool";
		if (this.OnUpdateFWFailed != null)
		{
			this.OnUpdateFWFailed();
		}
		IsProgressVisible = false;
		FWButtonVisible = true;
		ProgressValue = 0;
		pValue = 0;
	}

	private void MonitorCtrlUnit_OnRemoteSetGlobalSetting()
	{
		if (this.OnRemoteSetGlobalSetting != null)
		{
			this.OnRemoteSetGlobalSetting();
		}
	}

	public void CheckFaceRecEngine()
	{
	}

	private void NortonInstallUnit_OnInstallStart()
	{
		NortonBtnVisible = true;
		NortonBtnEnable = false;
	}

	private void NortonInstallUnit_OnInstallDone(bool result)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		bool checkInstall = false;
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			nortonInstallUnit.ClearThreadRef();
			if (GamingMonitor.Norton.RegistryUnit.IsNortonInstal())
			{
				checkInstall = true;
				NortonBtnVisible = false;
				NortonBtnEnable = true;
			}
			else
			{
				NortonBtnEnable = true;
				NortonBtnVisible = true;
			}
		});
		if (!checkInstall && nortonInstallUnit.CheckNortonSetupRunning())
		{
			MessageBox.Show(LanguageProvider.FindString(LanguageProvider.ResourceType.AnotherInstallationRunning));
		}
	}

	private void MonitorCtrlUnit_OnGetPanelName(string name)
	{
		fwUpdater.SetCurrentPanelName(name);
		if (this.OnCheckPanelName != null)
		{
			this.OnCheckPanelName(name);
		}
	}

	private void JoystickFWUpdater_OnUpdateDone(bool result)
	{
		IsProgressVisible = false;
		if (!result)
		{
			UpdateFailedText = LanguageProvider.FindString(LanguageProvider.ResourceType.FirmwareUpdateFailed);
		}
		else
		{
			UpdateSucceedText = LanguageProvider.FindString(LanguageProvider.ResourceType.FirmwareUpdateSucceed);
		}
		if (this.OnUpdateJoystickFWDone != null)
		{
			this.OnUpdateJoystickFWDone(result);
		}
	}

	private void McuUpdater_OnUpdateDone(int result)
	{
		IsProgressVisible = false;
		if (result == 0)
		{
			UpdateFailedText = LanguageProvider.FindString(LanguageProvider.ResourceType.FirmwareUpdateFailed);
		}
		else
		{
			UpdateSucceedText = LanguageProvider.FindString(LanguageProvider.ResourceType.FirmwareUpdateSucceed);
		}
		if (this.OnUpdateMCUDone != null)
		{
			this.OnUpdateMCUDone(result);
		}
	}

	private void monitorCtrlUnit_OnECOModeChange()
	{
		if (this.OnOSDFunctionChange != null)
		{
			this.OnOSDFunctionChange(null, null);
		}
		TabCollection[0].TabSelected = true;
		Console.WriteLine("monitorCtrlUnit_OnECOModeChange");
		LoadMonitorStatus();
	}

	private void FwUpdater_OnUpdateFailed()
	{
		switch (fwUpdater.GetCurUpdateType())
		{
		case UpdateType.UpdateEDID:
			UpdateFailedText = LanguageProvider.FindString(LanguageProvider.ResourceType.EDIDUpadteFailed);
			break;
		case UpdateType.UpdateFWAndEDIDWithoutBackup:
		case UpdateType.UpdateFWAndEDIDWithBackupColor:
			UpdateFailedText = LanguageProvider.FindString(LanguageProvider.ResourceType.FirmwareAndEDIDUpdateFailed);
			break;
		case UpdateType.UpdateFWWithBackupEDIDAndColor:
		case UpdateType.UpdateFW:
			UpdateFailedText = LanguageProvider.FindString(LanguageProvider.ResourceType.FirmwareUpdateFailed);
			break;
		}
		if (this.OnUpdateFWFailed != null)
		{
			this.OnUpdateFWFailed();
		}
		IsProgressVisible = false;
		FWButtonVisible = true;
		ProgressValue = 0;
		pValue = 0;
	}

	private void FwUpdater_OnUpdatingStatus(UpdatingStatus status)
	{
		switch (status)
		{
		case UpdatingStatus.EnableISP:
		case UpdatingStatus.EEPROM_WP:
		case UpdatingStatus.ScalerErase:
			ProgressValue++;
			break;
		case UpdatingStatus.Done:
			switch (fwUpdater.GetCurUpdateType())
			{
			case UpdateType.UpdateEDID:
				UpdateSucceedText = LanguageProvider.FindString(LanguageProvider.ResourceType.EDIDUpdateSucceed);
				break;
			case UpdateType.UpdateFWAndEDIDWithoutBackup:
			case UpdateType.UpdateFWAndEDIDWithBackupColor:
				UpdateSucceedText = LanguageProvider.FindString(LanguageProvider.ResourceType.FirmwareAndEDIDUpdateSucceed);
				break;
			case UpdateType.UpdateFWWithBackupEDIDAndColor:
			case UpdateType.UpdateFW:
				UpdateSucceedText = LanguageProvider.FindString(LanguageProvider.ResourceType.FirmwareUpdateSucceed);
				break;
			}
			if (this.OnUpdateFWDone != null)
			{
				this.OnUpdateFWDone();
			}
			IsProgressVisible = false;
			FWButtonVisible = true;
			ProgressValue = 0;
			pValue = 0;
			break;
		case UpdatingStatus.DisableISP:
		case UpdatingStatus.ScalerProgram:
			break;
		}
	}

	private void monitorCtrlUnit_OnOneChecking(bool isDone)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			OneKeyCheckDone = !isDone;
		});
	}

	private void FaceRecUnit_OnDeleteFaceFile(int idx)
	{
		if (this.OnDeleteFaceFile != null)
		{
			this.OnDeleteFaceFile(idx);
		}
	}

	private void MicroKeyUnit_OnEditKeyFunction(MicroKeyUnit.FuncActive func)
	{
		if (OnEditFunction != null)
		{
			OnEditFunction(func);
		}
	}

	private void MonitorCtrlUnit_OnOneKeyStartAmbientLight()
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			AmbientLightEnabled = true;
			StartAmbientLightDetection();
		});
	}

	private void MonitorCtrlUnit_OnOneKeySwitchProfile()
	{
		if (this.OnOneKeyProfileSwitch != null)
		{
			this.OnOneKeyProfileSwitch();
		}
	}

	private void AmbientLightUnit_onTaskFinished()
	{
		if (ambientLightUnit.TaskResult())
		{
			microKeyUnit.ReceiveKey(MicroKeyUnit.FuncActive.Brightness, ambientLightUnit.GetBrightness());
		}
		else if (ambientLightUnit.GetWebcamNotAvailable())
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				SmartBrightnessText1 = LanguageProvider.FindString(LanguageProvider.ResourceType.WebCamAlarm);
				SmartBrightnessText2 = string.Empty;
			});
			Thread.Sleep(1500);
		}
		if (OnAmbientLightTaskFinished != null)
		{
			OnAmbientLightTaskFinished();
		}
		ambientLightUnit.onTaskFinished -= AmbientLightUnit_onTaskFinished;
	}

	private void FaceRecUnit_onTaskFinished()
	{
	}

	private void FaceRecUnit_onInitFailed()
	{
	}

	public bool OnCheckExistFaceFile()
	{
		return false;
	}

	public bool OnCheckFaceLoginEnabled()
	{
		return false;
	}

	public bool OnCheckLoginDone()
	{
		return false;
	}

	public void OnSetLoginDone()
	{
	}

	public void StartUserRecognization()
	{
	}

	public void StopUserRecognization()
	{
	}

	public bool GetFaceRecInitFailed()
	{
		return false;
	}

	public void StartAmbientLightDetection()
	{
		SmartBrightnessText1 = LanguageProvider.FindString(LanguageProvider.ResourceType.SmartBrightnessDetecting);
		SmartBrightnessText2 = LanguageProvider.FindString(LanguageProvider.ResourceType.PleaseWait);
		ambientLightUnit.onTaskFinished += AmbientLightUnit_onTaskFinished;
		ambientLightUnit.onAmbientDetection();
	}

	public bool RecognizeUsingStatus()
	{
		return false;
	}

	private void monitorCtrlUnit_OnInitGetMonitorStatusDone(object sender, EventArgs e)
	{
		UpdateBarCodeText();
		UpdateFWVersionText();
		checkNortonIsInstall();
		CustomProfileButtomDisable = true;
		if (this.OnInitGetMonitorStatusDone != null)
		{
			this.OnInitGetMonitorStatusDone(sender, null);
		}
	}

	private void monitorCtrlUnit_OnSettingRGBLED(object sender, EventArgs e)
	{
		if (this.OnSettingRGBLED != null)
		{
			this.OnSettingRGBLED(null, null);
		}
	}

	private void monitorCtrlUnit_RemoteDeviceChange(object sender, EventArgs e)
	{
		int value = (int)sender;
		bool flag = RemoteSelectMonitor(value);
		if (this.RemoteDeviceChange != null)
		{
			this.RemoteDeviceChange(flag, null);
		}
	}

	private void monitorCtrlUnit_RemotePowerOn(object sender, EventArgs e)
	{
		if (this.RemotePowerOn != null)
		{
			this.RemotePowerOn(null, null);
		}
	}

	private void RemoteUnit_ShowPinCodeEvent(object sender, EventArgs e)
	{
		if (this.ShowPinCodeEvent != null)
		{
			this.ShowPinCodeEvent(sender, e);
		}
	}

	private void RemoteUnit_OnRemote(int Cmd, int value)
	{
		if (!CheckFWOnUpdating() && this.OnRemote != null)
		{
			this.OnRemote(null, null);
		}
	}

	private static bool CheckRemoteEnabled()
	{
		return true;
	}

	private void displayController_OnSet(object sender, EventArgs e)
	{
		if (this.OnDisplaySetting != null)
		{
			this.OnDisplaySetting(sender, e);
		}
	}

	private void devCoordinator_OnGetModelFail(object sender, EventArgs e)
	{
		if (this.OnGetModelFail != null)
		{
			this.OnGetModelFail(null, null);
		}
	}

	private void devCoordinator_OnInitialDone(object sender, EventArgs e)
	{
		MonitorControlLibrary.Helper.LogHelper.ConsoleLog("devCoordinator_OnInitialDone start");
		monitorCtrlUnit.Start();
		pageUnit = PageUnit.GetInstance();
		pConverter = ProfileConverter.GetInstance();
		TabCollection = pageUnit.LoadTabList(GetCurModelType());
		monitorCtrlUnit.InitProfileCollection(TabCollection);
		Console.WriteLine("devCoordinator_OnInitialDone LoadTabDone");
		LoadAllAppLinkList();
		namedPipeClient = NamedPipeClient.GetInstance();
		namedPipeClient.OnReceiveMessage += namedPipeClient_OnReceiveMessage;
		namedPipeClient.OnDisconnect += namedPipeClient_OnDisconnect;
		namedPipeClient.Start();
		UpdateMonitors();
		LoadMonitorStatus();
		joystickLibraryUnit?.Dispose();
		joystickLibraryUnit?.Start();
		joystickLibraryUnit?.Init((MonitorFactory.ModelType)devCoordinator.GetCurrentModel());
		JoystickDetector?.Dispose();
		JoystickDetector?.Start();
		MonitorControlLibrary.Helper.LogHelper.ConsoleLog("devCoordinator_OnInitialDone end");
	}

	private void namedPipeClient_OnReceiveMessage(object sender, EventArgs e)
	{
	}

	public bool CheckSteelSeriesInstalled()
	{
		return SteelSeriesUnit.CheckAppInstalled();
	}

	public void LaunchSteelSeries()
	{
		SteelSeriesUnit.LaunchApp();
	}

	public bool CheckMysticLightInstalled()
	{
		return LEDUnit.CheckAppInstalled();
	}

	public void LaunchMysticLight()
	{
		string dragonCenterPath = GamingMonitor.Helper.RegistryUnit.GetDragonCenterPath();
		if (!File.Exists(dragonCenterPath + "\\Mystic_Light\\LEDKeeper2.exe"))
		{
			string mysticLight3Path = GamingMonitor.Helper.RegistryUnit.GetMysticLight3Path();
			if (string.IsNullOrEmpty(mysticLight3Path))
			{
				if (!CheckIsSupportSpectumBar((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
				{
					SetRGBLEDOn();
				}
				LEDUnit.LaunchApp();
				return;
			}
			try
			{
				using Process process = new Process();
				process.StartInfo.FileName = mysticLight3Path + "\\SMysticLight.exe";
				process.Start();
				return;
			}
			catch
			{
				return;
			}
		}
		try
		{
			using Process process2 = new Process();
			process2.StartInfo.FileName = dragonCenterPath + "\\DragonCenter.exe";
			process2.Start();
		}
		catch
		{
		}
	}

	private void monitorDetector_OnStartupDetected(bool isDetected)
	{
		if (isDetected)
		{
			devCoordinator.InitialSDK();
		}
		else if (this.OnStartDeviceDetect != null)
		{
			this.OnStartDeviceDetect(null, null);
		}
	}

	private void monitorCtrlUnit_OnGetMonitorStatus(object sender, EventArgs e)
	{
		if (this.OnGetMonitorStatus != null)
		{
			this.OnGetMonitorStatus(sender, null);
		}
	}

	private void monitorDetector_OnDetected(bool isDetected)
	{
		if (devCoordinator != null)
		{
			devCoordinator.SetDevInitRefreshStatus(DeviceCoordinator.DeviceInitRefreshStatus.Refresh);
		}
		if (this.OnDeviceChanged != null)
		{
			this.OnDeviceChanged(isDetected, null);
		}
		if (TabCollection.Count != 0 && isDetected)
		{
			CurSelectedMonitor = 0;
			preMonitorDeviceIndex = 0;
		}
		if (!isDetected)
		{
			Console.WriteLine("Joystick UnDetected start:" + isDetected);
			JoystickDetector?.Dispose();
			joystickLibraryUnit?.ReleaseSDK();
			joystickLibraryUnit?.Dispose();
			Console.WriteLine("UnDetected done:" + isDetected);
		}
		Thread.Sleep(500);
		if (isDetected)
		{
			Console.WriteLine("Detected start:" + isDetected);
			devCoordinator.InitialSDK();
			if (CheckRemoteEnabled())
			{
				ChangeRemoteCheckStatus(GamingMonitor.Monitor.Remote.Unit.RemoteStatus.Check);
				SendMessageToClient(Package.ConnectType.ServerDeviceChanged, CommandType.None, "");
			}
			OnStartRefreshRateSetDone = false;
			Console.WriteLine("Detected Done:" + isDetected);
		}
		else
		{
			Console.WriteLine("UnDetected start:" + isDetected);
			devCoordinator.ReleaseSDK();
			if (CheckRemoteEnabled())
			{
				ChangeRemoteCheckStatus(GamingMonitor.Monitor.Remote.Unit.RemoteStatus.Check);
				SendMessageToClient(Package.ConnectType.ServerNonDeviceActive, CommandType.None, "");
				SetRemoteStatus(enabled: false);
			}
			Console.WriteLine("UnDetected Done:" + isDetected);
		}
	}

	private void namedPipeClient_OnDisconnect(object sender, EventArgs e)
	{
		namedPipeClient.Close();
	}

	private void DeleteTab(object sender, EventArgs e)
	{
		if (this.OnDeleteProfile != null)
		{
			this.OnDeleteProfile(sender, null);
		}
		string text = sender as string;
		deleteProfileName = text;
	}

	public void DeleteProfile()
	{
		int num = 0;
		((ITabPage)curCtrl).Delete();
		foreach (TabInfo item in TabCollection)
		{
			if (item.Info.FileName.Equals(deleteProfileName))
			{
				TabCollection.Remove(item);
				break;
			}
		}
		foreach (TabInfo item2 in TabCollection)
		{
			item2.Tag = num.ToString();
			item2.Info.Tag = num.ToString();
			num++;
		}
		TabCollection.First().TabSelected = true;
		ProfileChanged(null, null);
	}

	public void ProfileChanged(object sender, EventArgs e)
	{
		for (int i = 0; i < TabCollection.Count; i++)
		{
			TabCollection[i].Tag = i.ToString();
			TabCollection[i].Info.Tag = i.ToString();
		}
		profileMagr.SetProfiles(TabCollection);
		profileMagr.StartSaveTimer();
	}

	private void LoadProfileDone(object sender, EventArgs e)
	{
		if (this.OnLoadProfileDone != null)
		{
			this.OnLoadProfileDone(null, null);
		}
		ChangeRemoteCheckStatus(GamingMonitor.Monitor.Remote.Unit.RemoteStatus.Check);
		if (devCoordinator.GetDeviceSelectStatus() == DeviceCoordinator.DeviceSelectStatus.Local)
		{
			SendMessageToClient(Package.ConnectType.ServerDeviceChangeDone, CommandType.None, "");
			Console.WriteLine("LoadProfileDone ServerDeviceChangeDone");
		}
		else if (devCoordinator.GetDeviceSelectStatus() == DeviceCoordinator.DeviceSelectStatus.Remote)
		{
			SendMessageToClient(Package.ConnectType.RemoteServerDeviceChangeDone, CommandType.None, "");
			Console.WriteLine("LoadProfileDone RemoteServerDeviceChangeDone");
			devCoordinator.ClearDeviceSelectStatus();
		}
	}

	private void UpdateMonitors()
	{
		MonitorList.Clear();
		List<MonitorInfo> list = new List<MonitorInfo>();
		LanguageProvider.FindString(LanguageProvider.ResourceType.Monitor);
		UpdateUI_SelectMonitor(CurSelectedMonitor);
		for (int i = 0; i < devCoordinator.GetMonitors(); i++)
		{
			MonitorFactory.ModelType selectedModeType = GetSelectedModeType(i);
			if (selectedModeType >= MonitorFactory.ModelType.MPG27C)
			{
				list.Add(new MonitorInfo(i, ConvertModelName(selectedModeType)));
			}
		}
		MonitorList = list;
		try
		{
			if (monitorList != null)
			{
				Console.WriteLine("Update monitor list");
				CurMonitorTitle = monitorList[monitorCtrlUnit.GetSelectedMonitorIndex()].ID;
			}
		}
		catch
		{
		}
	}

	private void UpdateUI_SelectMonitor(int index)
	{
		if (index == 0)
		{
			LeftButtonEnable = false;
			RightButtonEnable = true;
		}
		else if (0 < index && index < MonitorList.Count - 1)
		{
			LeftButtonEnable = true;
			RightButtonEnable = true;
		}
		else if (index == MonitorList.Count - 1)
		{
			LeftButtonEnable = true;
			RightButtonEnable = false;
		}
	}

	public void ChangeMonitor(int number)
	{
		devCoordinator.ChangeMonitor(number);
	}

	private void LoadMonitorStatus()
	{
		if (this.OnLoadMonitorValue != null)
		{
			this.OnLoadMonitorValue();
		}
		if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			monitorCtrlUnit.SendGetStatusLongCMD(Converter.GettingLongCMD(), Converter.GettingBehaviorLongCMD(), devCoordinator.GetRealDeviceIndex());
			return;
		}
		CMDs cMDs = new CMDs();
		List<BaseCmd> list = new List<BaseCmd>();
		if (devCoordinator.GetCurrentModel() == 67)
		{
			list.Add(new BaseCmd
			{
				CmdType = CommandType.ECOMode,
				CmdValue = 0,
				DelayTime = 2000
			});
		}
		else if (devCoordinator.GetUARTVersion() == 49)
		{
			list.Add(new BaseCmd
			{
				CmdType = CommandType.ECOMode,
				CmdValue = 0,
				DelayTime = 2000
			});
		}
		list.AddRange(TabCollection[0].Info.BuildGetCommand(GetCurModelType(), devCoordinator.GetUARTVersion()));
		list.AddRange(TabCollection[0].Info.Global.GetCmds(GetCurModelType(), devCoordinator.GetUARTVersion()));
		foreach (BaseCmd item in list)
		{
			item.DelayTime = 200;
		}
		cMDs.SetCMDs(list);
		monitorCtrlUnit.StopShowRefreshRate();
		monitorCtrlUnit.InitMonitorStatus(cMDs, devCoordinator.GetRealDeviceIndex());
	}

	private void LoadAllAppLinkList()
	{
		for (int i = 1; i < TabCollection.Count; i++)
		{
			for (int j = 1; j < TabCollection[i].Info.LinkAppList.Count(); j++)
			{
				monitorCtrlUnit.AddAppLink(TabCollection[i].Info.LinkAppList[j].Path, TabCollection[i].Info.FileName);
			}
		}
	}

	public void SetOptimizeRefreshRate()
	{
		displayController.OptimizeRefreshRate();
	}

	public void OnStartSetOptimizeRefreshRate()
	{
		displayController.OnStartOptimizeRefreshRate();
	}

	public void RestoreRefreshRate()
	{
		displayController.RestoreRefreshRate();
	}

	public void ChangeSettingStatus(bool isSent)
	{
		monitorCtrlUnit.SetSendStatus(isSent);
	}

	public bool CheckDisplaySetting()
	{
		return displayController.CheckRefreshRateOptimized();
	}

	public bool CheckMonitorOptimized()
	{
		return displayController.CheckCurrentRefreshRateOptimized();
	}

	public bool CheckOptimizeSupported()
	{
		return displayController.CheckOptimizedRefreshRateSupported();
	}

	public bool CheckRefreshRateTipShowing()
	{
		return GamingMonitor.Helper.RegistryUnit.CheckAllowShowOptimizedRefresh();
	}

	public bool IsSupportedMonitor()
	{
		return displayController.CheckMonitorSupported();
	}

	public void SetRemoteStatus(bool enabled)
	{
		monitorCtrlUnit.SetRemoteStatus(enabled);
	}

	public void CheckRefreshRateValue()
	{
		monitorCtrlUnit.SetRefreshRateValue(displayController.CheckRefreshRateValue());
	}

	public MonitorFactory.ModelType GetCurModelType()
	{
		return (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
	}

	public MonitorFactory.ModelType GetSelectedModeType(int index)
	{
		return (MonitorFactory.ModelType)devCoordinator.GetSupportDeviceIndex(index);
	}

	public void SetRGBLEDOn()
	{
		if (this.OnSettingRGBLED != null)
		{
			this.OnSettingRGBLED(null, null);
		}
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(new BaseCmd
		{
			CmdType = CommandType.RGBLED,
			CmdValue = 1
		});
		monitorCtrlUnit.SendCMD(cMDs, devCoordinator.GetRealDeviceIndex());
	}

	public void SetPenDriverOff()
	{
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(new BaseCmd
		{
			CmdType = CommandType.PenDriverSwitch,
			CmdValue = 0
		});
		monitorCtrlUnit.SendCMD(cMDs, devCoordinator.GetRealDeviceIndex());
	}

	public void ReceiveLEDMsg(int msg, int value)
	{
		LEDReceiver.Receive(msg, value);
	}

	public void SetPreProfile(string name)
	{
		monitorCtrlUnit.SetPreProfile(name);
	}

	public void AddEvent()
	{
		((ITabPage)curCtrl).AddEvent();
	}

	public void SendSwitchMainPanelMsg()
	{
		GamingMonitor.Message.MsgSender.SendToSelfMsg(0, 0);
	}

	public void SetOnFaceRecText(string text1, string text2)
	{
		OnRecognization1Text = text1;
		OnRecognization2Text = text2;
	}

	public bool CheckExistModelSupportFace()
	{
		return false;
	}

	public int GetFirstSupportFaceModelIndex()
	{
		for (int i = 0; i < devCoordinator.GetModeList().Count; i++)
		{
			if (WebcamFactory.CheckSupprtModel((MonitorFactory.ModelType)devCoordinator.GetModeList()[i]))
			{
				return i;
			}
		}
		return -1;
	}

	public bool ChangedMonitorForFaceRec()
	{
		return false;
	}

	public void OnDeleteFaceFileResult(bool result, int idx)
	{
	}

	public void IsSupportFaceRec()
	{
		FaceRecEnable = false;
	}

	public void IsSupportAmbientLight()
	{
		if (WebcamFactory.IsSupportAmbientLight(GetCurModelType()))
		{
			AmbientLightEnable = true;
		}
		else
		{
			AmbientLightEnable = false;
		}
	}

	public bool IsSupportOneKey()
	{
		if (ModelFactory.IsSupportOneKey(GetCurModelType()) && !ModelFactory.IsOneFunKey(GetCurModelType()))
		{
			return true;
		}
		return false;
	}

	public void OpenPolicyFile()
	{
		using Process process = new Process();
		try
		{
			process.StartInfo.FileName = "C:\\Program Files\\GamingIntelligence\\About MSI App\\02-MSI Privacy Policy - English MSFT EULA Page.docx";
			process.Start();
		}
		catch
		{
		}
	}

	public void OpenTermsFile()
	{
		using Process process = new Process();
		try
		{
			process.StartInfo.FileName = "C:\\Program Files\\GamingIntelligence\\About MSI App\\Gaming OSD Facial Recognition EULA.docx";
			process.Start();
		}
		catch
		{
		}
	}

	public void NavigateToLink()
	{
		try
		{
			Process.Start(new ProcessStartInfo("https://ai.arcsoft.com.cn/service.html"));
		}
		catch
		{
			Process.Start("IExplore.exe", "https://ai.arcsoft.com.cn/service.html");
		}
	}

	public bool GetFaceMacroKeyStatus()
	{
		return false;
	}

	public void SetFaceMacroKeyStatus(bool enable)
	{
	}

	public void UpdateUI_SmartRGB()
	{
		if (OSVersionHelper.IsWindows10OrGreater && SmartRGBUtil.CheckSupport(GetCurModelType()))
		{
			SmartRGBVisible = (Visibility)0;
		}
		else
		{
			SmartRGBVisible = (Visibility)2;
		}
	}

	public void UpdateUI_FuncWithUser()
	{
		if (uacUtility.GetCurrentFuncStatus() == UACUtility.AppFunction.Incomplete)
		{
			EnableFuncWithAdmin = false;
		}
		else
		{
			EnableFuncWithAdmin = true;
		}
	}

	public void OnStartCheckRefreshRate()
	{
		OnStartRefreshRateSetDone = true;
		AppSetting.WaitToDoRefreshRate = false;
		microKeyUnit.ReceiveKey(MicroKeyUnit.FuncActive.RefreshRate, string.Empty);
	}

	public void RefreshDll()
	{
		devCoordinator.InitialSDK();
	}

	public bool CheckECOFriendlyStatus(object data)
	{
		if (data != null)
		{
			foreach (BaseCmd item in data as List<BaseCmd>)
			{
				if (item.CmdType == CommandType.ECOFriendly && item.CmdValue == 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void ECOFriendlyOff()
	{
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(new BaseCmd
		{
			CmdType = CommandType.ECOFriendly,
			CmdValue = 0
		});
		monitorCtrlUnit.SendCMD(cMDs, devCoordinator.GetMonitorIndex());
	}

	public void AllowShowOptimizedRefreshRate(bool enable)
	{
		GamingMonitor.Helper.RegistryUnit.SetAllowShowRefreshRate(enable);
	}

	public bool InitJoystickFWUpdateStatus()
	{
		try
		{
			joystickFWUpdater.Init((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetMonitorIndex());
			if (!joystickFWUpdater.ReadVersion(AppSetting.GetWindowHandle()))
			{
				return false;
			}
			ProgressValue = 0;
			pValue = 0;
			countJ = 0;
			int num = Math.Min(joystickFWUpdater.GetPortAVersion(), joystickFWUpdater.GetPortBVersion());
			string text = ConvertModelName(GetCurModelType());
			FWDeviceName = " " + text;
			try
			{
				JoystickChipA = LanguageProvider.FindString(LanguageProvider.ResourceType.JoystickFWVersion) + " v" + num.ToString("X2");
			}
			catch (Exception)
			{
				JoystickChipA = LanguageProvider.FindString(LanguageProvider.ResourceType.JoystickFWVersion);
			}
			IsReadyToUpdate = false;
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool OpenJoystickFWFile(string path, IntPtr hWnd)
	{
		JoystickFWUpdater.CheckFileStatus checkFileStatus = joystickFWUpdater.OpenFile(path, hWnd);
		switch (checkFileStatus)
		{
		case JoystickFWUpdater.CheckFileStatus.ChipVersionIsLatest:
			JoystickFWFileStatus = LanguageProvider.FindString(LanguageProvider.ResourceType.JoystickFWIsLastest);
			break;
		case JoystickFWUpdater.CheckFileStatus.ChipVersionLateThanFile:
			JoystickFWFileStatus = LanguageProvider.FindString(LanguageProvider.ResourceType.JoystickFWNotLastest);
			break;
		case JoystickFWUpdater.CheckFileStatus.ReadFileFail:
			JoystickFWFileStatus = LanguageProvider.FindString(LanguageProvider.ResourceType.FWNotSupport);
			break;
		}
		if (checkFileStatus == JoystickFWUpdater.CheckFileStatus.ReadFileSuccess)
		{
			return true;
		}
		return false;
	}

	public bool StartJoystickFWUpdate(IntPtr hWnd)
	{
		if (joystickFWUpdater.StartFWpdate(hWnd))
		{
			IsProgressVisible = true;
			return true;
		}
		return false;
	}

	public void ReceiveJoystickFWUpdateMessage(int wParam, int lParam)
	{
		switch (wParam)
		{
		case 0:
			pValue = (lParam + 1) * (100 / joystickFWUpdater.GetUpdatedDevice()) / joystickFWUpdater.GetFileSize();
			ProgressValue = pValue + 100 / joystickFWUpdater.GetUpdatedDevice() * countJ;
			if (pValue == 100 / joystickFWUpdater.GetUpdatedDevice())
			{
				countJ++;
			}
			break;
		case 1:
			pValue = (lParam + 1) * (100 / joystickFWUpdater.GetUpdatedDevice()) / joystickFWUpdater.GetFileSize();
			ProgressValue = pValue + 100 / joystickFWUpdater.GetUpdatedDevice() * countJ;
			if (pValue == 100 / joystickFWUpdater.GetUpdatedDevice())
			{
				countJ++;
			}
			break;
		case 2:
		case 3:
			break;
		}
	}

	public bool InitMCUStatus()
	{
		try
		{
			mcuUpdater.Init((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetMonitorIndex());
			ProgressValue = 0;
			pValue = 0;
			string text = ConvertModelName(GetCurModelType());
			FWDeviceName = " " + text;
			MCUVersion = LanguageProvider.FindString(LanguageProvider.ResourceType.MCUFWVersion) + " v" + mcuUpdater.GetVersion();
			IsReadyToUpdate = false;
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public bool OpenMCUFile(string path)
	{
		MCUUpdater.CheckFileStatus checkFileStatus = mcuUpdater.OpenFile(path);
		if (checkFileStatus == MCUUpdater.CheckFileStatus.ReadFileFail || (uint)(checkFileStatus - 2) <= 1u)
		{
			MCUFWFileStatus = LanguageProvider.FindString(LanguageProvider.ResourceType.FWNotSupport);
		}
		if (checkFileStatus == MCUUpdater.CheckFileStatus.ReadFileSuccess)
		{
			return true;
		}
		return false;
	}

	public bool StartMCUUpdate(IntPtr hWnd)
	{
		if (mcuUpdater.StartMCUUpdate(hWnd))
		{
			IsProgressVisible = true;
			return true;
		}
		return false;
	}

	public void InitFWStatus()
	{
		curFWVersion = devCoordinator.GetFWVersion();
		fwUpdater.Init((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), CurFWVersion, AppSetting.GetWindowHandle());
		fwUpdater.InitMysticDll(devCoordinator.GetRealDeviceIndex());
		ProgressValue = 0;
		pValue = 0;
		string text = ConvertModelName(GetCurModelType());
		FWDeviceName = " " + text;
		IsReadyToUpdate = false;
	}

	public bool IsFWUpdateSupport()
	{
		return fwUpdater.CheckSupport((MonitorFactory.ModelType)devCoordinator.GetCurrentModel());
	}

	public bool OpenFWFile(string path)
	{
		return fwUpdater.OpenFile(path, devCoordinator.GetRealDeviceIndex());
	}

	public bool IsModelNeedToCheckPanelName()
	{
		return fwUpdater.IsModelNeedToCheckPanelName();
	}

	public bool CheckScalerFWFileCorrect()
	{
		if (fwUpdater.CheckFWFileCorrect(fwUpdater.GetCurrentPanelName()) == 1)
		{
			return true;
		}
		CheckPanelNamePopupContext = LanguageProvider.FindString(LanguageProvider.ResourceType.FWNotSupport);
		return false;
	}

	public bool CheckIsRealtekScaler()
	{
		return fwUpdater.CheckRealtekScaler(GetCurModelType());
	}

	public bool InitMysticDll()
	{
		return fwUpdater.InitMysticDll(devCoordinator.GetRealDeviceIndex());
	}

	public bool StartFWUpdate()
	{
		bool num = fwUpdater.StartUpdateFW(devCoordinator.GetRealDeviceIndex(), selectUpdateFunction(), (MonitorFactory.ModelType)devCoordinator.GetCurrentModel());
		if (num)
		{
			IsProgressVisible = true;
			FWButtonVisible = false;
		}
		return num;
	}

	public void ReceiveFWUpdatingMsg(int wParam, int lParam)
	{
		switch (wParam)
		{
		default:
			_ = 8;
			break;
		case 0:
			Console.WriteLine("MSG_UPDATEEND_STATUS: " + lParam);
			break;
		case 1:
		{
			double fWSize = fwUpdater.GetFWSize(lParam);
			Console.WriteLine(fWSize);
			if ((int)fWSize - pValue == 1)
			{
				if (ProgressValue + 1 >= 99)
				{
					ProgressValue = 99;
					pValue = 0;
				}
				else
				{
					ProgressValue++;
				}
				pValue = (int)fWSize;
				Console.WriteLine("Progress:" + ProgressValue);
			}
			break;
		}
		case 4:
			if (!fwUpdater.IsFWUpdating())
			{
				ProgressValue = lParam;
			}
			break;
		case 2:
		case 3:
			break;
		}
	}

	public void ReceiveFWUpdatingMsg_NT68500(int wParam, int lParam, int msg)
	{
		switch (msg)
		{
		case 32778:
		{
			if (DeviceFactory.GetDeviceUpdateFunctionType(GetCurModelType()) == DeviceUpdateFunction.SupportFirmwareUpdate_Realtek)
			{
				ProgressValue = wParam;
				Console.WriteLine("Progress:" + ProgressValue);
				break;
			}
			double num = (double)wParam / (double)lParam * 100.0;
			if ((int)num - pValue == 1)
			{
				if (ProgressValue + 1 >= 99)
				{
					ProgressValue = 99;
					pValue = 0;
				}
				else
				{
					ProgressValue++;
				}
				pValue = (int)num;
				Console.WriteLine("Progress:" + ProgressValue);
			}
			break;
		}
		case 32779:
			if (ProgressValue < 99)
			{
				ProgressValue++;
				tempPValue = ProgressValue;
			}
			break;
		case 32780:
			break;
		}
	}

	public bool CheckFWOnUpdating()
	{
		if (fwUpdater.IsFWUpdating() || mcuUpdater.IsFWUpdating() || joystickFWUpdater.IsFWUpdating())
		{
			return true;
		}
		return false;
	}

	public void SetCheckFWPanelVisible(bool isVisible)
	{
		CheckFWPanelVisible = isVisible;
	}

	public bool OpenEDIDFiles(string path)
	{
		return fwUpdater.OpenEDIDFile(path);
	}

	private UpdateType selectUpdateFunction()
	{
		DeviceUpdateFunction deviceUpdateFunction = DeviceUpdateFunction.None;
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
		switch ((!DeviceFactory.ModelHasDiffScaler(currentModel)) ? fwUpdater.CheckSupportFunction(currentModel) : DeviceFactory.GetModelScalerUpdateFunctionWithFWVersion(currentModel, CurFWVersion))
		{
		case DeviceUpdateFunction.SupportFirmwareUpdate_NT68500:
		case DeviceUpdateFunction.SupportFirmwareUpdate_Realtek:
			fwUpdater.SetModelInfo(devCoordinator.GetCurrentModel(), devCoordinator.GetPanelName());
			return UpdateType.UpdateFW;
		case DeviceUpdateFunction.SupportFirmwareUpdateAndBackup:
			if (!string.IsNullOrEmpty(FWFileText) && !string.IsNullOrEmpty(EDIDFilesText))
			{
				return UpdateType.UpdateFWAndEDIDWithBackupColor;
			}
			if (!string.IsNullOrEmpty(FWFileText) && string.IsNullOrEmpty(EDIDFilesText))
			{
				return UpdateType.UpdateFWWithBackupEDIDAndColor;
			}
			if (string.IsNullOrEmpty(FWFileText) && !string.IsNullOrEmpty(EDIDFilesText))
			{
				return UpdateType.UpdateEDID;
			}
			break;
		case DeviceUpdateFunction.SupportFirmwareUpdateButNotSupportBackup:
			if (!string.IsNullOrEmpty(FWFileText) && !string.IsNullOrEmpty(EDIDFilesText))
			{
				return UpdateType.UpdateFWAndEDIDWithoutBackup;
			}
			break;
		}
		return UpdateType.None;
	}

	public void CheckReadyToUpdate()
	{
		UpdateType updateType = selectUpdateFunction();
		if ((uint)(updateType - 1) <= 4u)
		{
			IsReadyToUpdate = true;
		}
		else
		{
			IsReadyToUpdate = false;
		}
	}

	public void SetStartUpdateBtnEnabled(bool enable)
	{
		IsReadyToUpdate = enable;
	}

	public bool CheckCurrentModelHasDPPort()
	{
		if (fwUpdater.CheckSupportFunction((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()) == DeviceUpdateFunction.None)
		{
			return false;
		}
		return displayController.CheckHasDisplayPort();
	}

	public void ChangeLayoutByCulture()
	{
		switch (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName)
		{
		case "es":
		case "ru":
		case "tr":
			UpdateFileFontSize = 12;
			break;
		case "fr":
		case "ja":
			UpdateFileFontSize = 13;
			break;
		default:
			UpdateFileFontSize = 14;
			break;
		}
	}

	public bool SendOSDFunctionChanged(BaseCmdResult result)
	{
		MonitorFactory.ModelType curModelType = GetCurModelType();
		if (((uint)(curModelType - 63) <= 1u || (uint)(curModelType - 66) <= 1u || curModelType == MonitorFactory.ModelType.MAG2732) && result.CmdType == CommandType.Transparency)
		{
			return true;
		}
		return false;
	}

	public int GetUARTVersion()
	{
		return devCoordinator.GetUARTVersion();
	}

	public void UpdateFWUpdateUI()
	{
		EDIDItemVisible = DeviceFactory.IsSupportEDIDUpdate((MonitorFactory.ModelType)devCoordinator.GetCurrentModel());
	}

	public void UpdateUI_TrueColor()
	{
		if (Utility.CheckSupport(GetCurModelType(), devCoordinator.GetUARTVersion()))
		{
			if (Utility.CheckAppInstall())
			{
				TrueColorVisible = (Visibility)0;
			}
			else
			{
				TrueColorVisible = (Visibility)2;
			}
		}
	}

	public void CheckTrueColorSupport()
	{
		if (Utility.CheckSupport(GetCurModelType(), devCoordinator.GetUARTVersion()))
		{
			if (!Utility.CheckAppInstall())
			{
				new Thread((ThreadStart)delegate
				{
					if (uacUtility.GetCurrentFuncStatus() != UACUtility.AppFunction.Incomplete)
					{
						if (Utility.InstallApp())
						{
							Utility.SetAppInstalledRegistryKey();
						}
						if (this.OnCheckTrueColorSupported != null)
						{
							this.OnCheckTrueColorSupported();
						}
					}
				}).Start();
			}
			else
			{
				TrueColorVisible = (Visibility)0;
			}
		}
		else
		{
			TrueColorVisible = (Visibility)2;
		}
	}

	public void UpdateFirmwareUpdateTitle(string subTitle)
	{
		FirmwareUpdateTitle = LanguageProvider.FindString(LanguageProvider.ResourceType.FirmwareUpdate) + " - " + subTitle;
	}

	private string ConvertModelName(MonitorFactory.ModelType model)
	{
		return model switch
		{
			MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition => "MPG321UR-QD Xbox Edition", 
			MonitorFactory.ModelType.MEG342C_QD_OLED => "MEG 342C QD-OLED", 
			MonitorFactory.ModelType.MAG325CQRF_QD => "MAG 325CQRF-QD", 
			MonitorFactory.ModelType.MAG275CQRF_QD => "MAG 275CQRF-QD", 
			MonitorFactory.ModelType.MAG274UPF => "MAG 274UPF", 
			MonitorFactory.ModelType.MAG325CQRXF => "MAG 325CQRXF", 
			MonitorFactory.ModelType.MAG275CQRXF => "MAG 275CQRXF", 
			MonitorFactory.ModelType.MAG323UPF => "MAG 323UPF", 
			MonitorFactory.ModelType.MAG274QRF_QD_E2 => "MAG 274QRF QD E2", 
			MonitorFactory.ModelType.MAG341CQP_QD_OLED => "MAG 341CQP QD-OLED", 
			MonitorFactory.ModelType.MPG491CQP_QD_OLED => "MPG 491CQP QD-OLED", 
			MonitorFactory.ModelType.MAG322UPF => "MAG 322UPF", 
			MonitorFactory.ModelType.MPG274URF_QD => "MPG 274URF QD", 
			MonitorFactory.ModelType.MPG271QRX_QD_OLED => "MPG 271QRX QD-OLED", 
			MonitorFactory.ModelType.MPG321URX_QD_OLED => "MPG 321URX QD-OLED", 
			MonitorFactory.ModelType.MAG274QRF_QD_E2_MH => "MAG 274QRF QD E2 MONSTER HUNTER EDITION", 
			MonitorFactory.ModelType.MPG341CQPX_QD_OLED => "MPG 341CQPX QD-OLED", 
			MonitorFactory.ModelType.MPG275CQRXF => "MPG 275CQRXF", 
			MonitorFactory.ModelType.MAG275CQRF_QD_E2 => "MAG 275CQRF QD E2", 
			MonitorFactory.ModelType.MPG345CQR_QD => "MPG 345CQR QD", 
			MonitorFactory.ModelType.MAG325CQRF_QD_E2 => "MAG 325CQRF QD E2", 
			MonitorFactory.ModelType.MPG325CQRXF => "MPG 325CQRXF", 
			MonitorFactory.ModelType.MPG321CURX_QD_OLED => "MPG 321CURX QD-OLED", 
			MonitorFactory.ModelType.MPG491CQPX_QD_OLED => "MPG 491CQPX QD-OLED", 
			MonitorFactory.ModelType.MPG321URXW_QD_OLED => "MPG 321URXW QD-OLED", 
			MonitorFactory.ModelType.MPG322URX_QD_OLED => "MPG 322URX QD-OLED", 
			MonitorFactory.ModelType.MPG272URX_QD_OLED => "MPG 272URX QD-OLED", 
			MonitorFactory.ModelType.MAG272URDFE16 => "MAG 272URDF E16", 
			MonitorFactory.ModelType.MAG322URDFE16 => "MAG 322URDF E16", 
			MonitorFactory.ModelType.MPG274URDFWE16M => "MPG 274URDFW E16M", 
			MonitorFactory.ModelType.MPG346CQRFX24 => "MPG 346CQRF X24", 
			MonitorFactory.ModelType.MPG242RX60N => "MPG 242R X60N", 
			_ => model.ToString().Replace('_', '-'), 
		};
	}

	public void CheckMonitorPanelName()
	{
		monitorCtrlUnit.GetMonitorPanelName(devCoordinator.GetRealDeviceIndex());
	}

	public void ShowGetPanelNameFail()
	{
		CheckPanelNamePopupContext = "Get Panel name fail";
	}

	public void StopNonSleepForUpdateDone()
	{
		fwUpdater.StopNonSleep();
	}

	private void checkNortonIsInstall()
	{
		try
		{
			if (uacUtility.GetCurrentFuncStatus() == UACUtility.AppFunction.Complete && nortonInstallUnit.GetInstallStatus() == InstallUnit.InstallStatus.NonRunning)
			{
				if (GamingMonitor.Norton.RegistryUnit.IsNortonInstal())
				{
					NortonBtnVisible = false;
					NortonBtnEnable = true;
				}
				else
				{
					NortonBtnVisible = true;
					NortonBtnEnable = true;
				}
			}
		}
		catch
		{
		}
	}

	public void StartNortonInstall()
	{
		if (GamingMonitor.Norton.RegistryUnit.IsNortonInstal())
		{
			NortonBtnVisible = false;
		}
		else
		{
			nortonInstallUnit.InstallNorton();
		}
	}

	public void ClearOldProfile()
	{
		pConverter.ClearOldProfileSource();
	}

	public void SetDevInitRefreshDone()
	{
		devCoordinator.SetDevInitRefreshStatus(DeviceCoordinator.DeviceInitRefreshStatus.None);
	}

	public DeviceCoordinator.DeviceInitRefreshStatus GetDevInfoRefreshStatus()
	{
		return devCoordinator.GetDevInitRefreshStatus();
	}

	public bool GetFWFileVersion(string path, out int version)
	{
		bool result = false;
		int tempVersion = 0;
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			result = fwUpdater.GetFWFileVersion(path, devCoordinator.GetRealDeviceIndex(), out tempVersion);
		});
		version = tempVersion;
		return result;
	}

	public bool CompareFWVersion(int version)
	{
		int num = Convert.ToInt32(CurFWVersion) / 100;
		if (num != version)
		{
			FWVersion = LanguageProvider.FindString(LanguageProvider.ResourceType.WrongFWVersion1) + num + "XX" + LanguageProvider.FindString(LanguageProvider.ResourceType.WrongFWVersion2);
			return false;
		}
		return true;
	}

	public bool IsCheckFWFileName()
	{
		return DeviceFactory.IsSupportFWFileNameCheck((MonitorFactory.ModelType)devCoordinator.GetCurrentModel());
	}

	public bool CompareFileNameWithVersion(string fileName, out string curFWName)
	{
		string text = DeviceFactory.FWFileNameDictionary[(MonitorFactory.ModelType)devCoordinator.GetCurrentModel()];
		string text2 = (curFWName = CurFWVersion);
		if (fileName.IndexOf(text) == 0)
		{
			string text3 = fileName.Replace(text, "").Split(new char[1] { '_' })[0];
			if (!string.IsNullOrEmpty(text2) && text3.ToCharArray()[0] == text2.ToCharArray()[0])
			{
				return true;
			}
		}
		FWVersion = LanguageProvider.FindString(LanguageProvider.ResourceType.WrongFWVersion1) + text2.ToCharArray()[0] + "XX" + LanguageProvider.FindString(LanguageProvider.ResourceType.WrongFWVersion2);
		return false;
	}

	public void UpdateModeList()
	{
		MonitorModeList = PageFactory.GetModeList(GetCurModelType(), GetUARTVersion());
	}

	public bool IsSupportLongCMD()
	{
		return LongCMDFactory.IsSupportModel(GetCurModelType());
	}

	public int ConvertSupportLEDDeviceIndex(int index)
	{
		return devCoordinator.GetLEDDeviceIndex(index);
	}

	public void SetMysticLightDeviceIndex(int i)
	{
		int lEDDeviceIndex = devCoordinator.GetLEDDeviceIndex(i);
		if (lEDDeviceIndex != -1)
		{
			GamingMonitor.Helper.RegistryUnit.SetKeyValue(GamingMonitor.Helper.RegistryUnit.MysticLightPath, GamingMonitor.Helper.RegistryUnit.MysticLightDeviceIndexKey, lEDDeviceIndex.ToString());
			MysticLightLibrary.MsgSender.Send(5013, lEDDeviceIndex);
		}
	}

	public bool IsSupportMysticLight()
	{
		switch (GetCurModelType())
		{
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MAG251RX:
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272R:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG322CR:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG240CR:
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
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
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
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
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
			return true;
		default:
			return false;
		}
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
