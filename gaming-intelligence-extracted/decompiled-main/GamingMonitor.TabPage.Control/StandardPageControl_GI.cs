using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using GamingMonitor.GI;
using GamingMonitor.Helper;
using GamingMonitor.Interface;
using GamingMonitor.Monitor.Remote;
using GamingMonitor.MutilLanguage;
using GamingMonitor.SettingPage;
using GamingMonitor.SettingPage.Control;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using GamingMonitor.ThemeSetting;
using Microsoft.Win32;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control;

public class StandardPageControl_GI : UserControl, ITabPage, IProfileCMDSending, IComponentConnector, IStyleConnector
{
	private enum SettingStatus
	{
		Running,
		Idle
	}

	private ProfileEditor editor;

	private ProfileConverter pConvert;

	private PageCtrlViewModel viewModel;

	private List<ProfileInfo> ModeProfiles;

	private object ModeRbtnLock = new object();

	private PageFactory.ModeType lastMode;

	private SettingStatus settingStatus = SettingStatus.Idle;

	private int eventCount;

	private bool posValueChanged;

	private int preSelectAlarmClockIndex;

	private List<RadioButton> ModeRbtns = new List<RadioButton>();

	private DateTime? pbpmodecustomizeLastDisplayTime;

	private int colorCBValue;

	private int tempPIPSourceCBXValue;

	private int tempPIPSizeCBXValue;

	private int tempPIPLocCBXValue;

	private int tempPBPModeCBXValue;

	private int tempCBXvalue;

	private Grid selectedItem;

	private bool isDrag;

	private DragAdorner dragAdorner;

	private Rectangle adornerGrid;

	private Point mouseDownPoint;

	private AdornerLayer layer;

	private int tempModeIndex = -1;

	private int clockMinValue;

	private int clockSecValue;

	private int clockMinID;

	private int clockSecID;

	private double ainWarpWidth;

	private double gfWarpWidth;

	private double imageWarpWidth;

	private double sysWarpWidth;

	private double oledWarpWidth;

	internal StandardPageControl_GI MonitorControlWindow;

	internal Grid MonitorControlBg;

	internal CheckBox ChangePositionBtn;

	internal Button RestoreBtn;

	internal Button ImportProfileBtn;

	internal Button ExportProfileBtn;

	internal ComboBox ModeCombobox;

	internal ListView MainView;

	internal Grid AI_NavigatorPanel;

	internal ToggleButton AINTB;

	internal Grid AINContext;

	internal ColumnDefinition AINColumn1;

	internal Grid SmartCrosshairPanel;

	internal CheckBox CrosshairStartBtn;

	internal ListView CrosshairVPanel;

	internal StackPanel SmartCrosshairColorPanel;

	internal ListView SmartCrosshairColorList;

	internal Border AINBorder;

	internal StackPanel AI_DualModeBorder;

	internal StackPanel DualModeContent;

	internal ListView DualModeList;

	internal StackPanel AINFunction;

	internal Grid AIVisionBorder;

	internal CheckBox AIVisionCbx;

	internal StackPanel GIItemPanel;

	internal CheckBox AmbientRGBCbx;

	internal CheckBox SoundTuneCbx;

	internal ListView AutoBrightnessControl;

	internal Border AINSelected;

	internal Grid GamingFeaturePanel;

	internal ToggleButton GFTB;

	internal Grid GFContext;

	internal ColumnDefinition GFColumn;

	internal StackPanel OptixScopePanel;

	internal CheckBox OptixScopeSwitch;

	internal ListView ScopeSizeList;

	internal ListView ScopeRatioList;

	internal Border GFSplit1;

	internal Grid KVMPanel;

	internal ListView KVMList;

	internal StackPanel KVMSettingPanel;

	internal ComboBox KVMCombobox;

	internal CheckBox HDMI1KVMSelection;

	internal CheckBox HDMI2KVMSelection;

	internal CheckBox DPKVMSelection;

	internal CheckBox TypeCKVMSelection;

	internal StackPanel GFFunctions;

	internal StackPanel NightVisionPanel;

	internal ComboBox NightVisionCombobox;

	internal StackPanel BlackTunerPanel;

	internal CheckBox AdaptiveSyncBtn;

	internal Grid DSCPanel;

	internal CheckBox DSCCbx;

	internal StackPanel ZeroLatencyPanel;

	internal CheckBox ZeroLatencyCbx;

	internal Border GFSelected;

	internal Grid ImagePanel;

	internal ToggleButton ImageTB;

	internal StackPanel MonitorPanel;

	internal Grid ImageContext;

	internal ColumnDefinition ImageColumn;

	internal Grid ImageSwitchs;

	internal StackPanel MPRTPanel;

	internal CheckBox MPRTCbx;

	internal CheckBox LowBlueCbx;

	internal StackPanel HDCRPanel;

	internal CheckBox HDCRCbx;

	internal StackPanel LocalDimmingSBXPanel;

	internal CheckBox LocalDimmingCbx;

	internal CheckBox DPOverClockingCbx;

	internal StackPanel TypeCPDChargePanel;

	internal CheckBox TypeCPDChargeCbx;

	internal Grid BrightnessUniformityPanel;

	internal CheckBox BrightnessUniformityCbx;

	internal StackPanel LocalDimmingPanel;

	internal ComboBox LocalDimmingCombobox;

	internal ToggleButton LocalDimmingCustomBtn;

	internal Slider LocalDimmingCustomSlider;

	internal StackPanel HDMIPanel;

	internal ComboBox HDMIFunctionCombobox;

	internal StackPanel DisplayHDRPanel;

	internal ComboBox DisplayHDRCombobox;

	internal Border ImageSplit1;

	internal Grid ImageSlider;

	internal StackPanel BrightnessPanel;

	internal StackPanel ContrastPanel;

	internal StackPanel SharpnessPanel;

	internal StackPanel ColorSettingPanel;

	internal StackPanel SaturationPanel;

	internal ToggleButton SaturationCustomBtn;

	internal Slider SaturationR;

	internal Slider SaturationG;

	internal Slider SaturationB;

	internal Slider SaturationC;

	internal Slider SaturationM;

	internal Slider SaturationY;

	internal StackPanel HuePanel;

	internal ToggleButton HueCustomBtn;

	internal Slider HueR;

	internal Slider HueG;

	internal Slider HueB;

	internal Slider HueC;

	internal Slider HueM;

	internal Slider HueY;

	internal ComboBox GammaCombobox;

	internal StackPanel HaloDimmingPanel;

	internal StackPanel HaloDimmingSlider;

	internal Border ImageSplit2;

	internal WrapPanel ImageCombobox;

	internal ComboBox ScreenSizeCob;

	internal Button ScreenSizeBtn;

	internal ComboBox ImageEnhancementCombobox;

	internal ComboBox ColorTemperatureCombobox;

	internal ToggleButton ColorCustomBtn;

	internal Slider ColorR;

	internal Slider ColorG;

	internal Slider ColorB;

	internal StackPanel ResponseTimePanel;

	internal ComboBox ResponseTimeCombobox;

	internal Border IMGSelected;

	internal Grid PIPPBPPanel;

	internal ToggleButton PIPTB;

	internal Grid PXPContext;

	internal ColumnDefinition PXPColumn;

	internal StackPanel PXPSwitch;

	internal ListView PIPPBPOFFList;

	internal StackPanel AudioSwitchComboboxPanel;

	internal ComboBox AudioSwitchCombobox;

	internal Grid PXPSettingPanel;

	internal StackPanel PBPPanel;

	internal WrapPanel PBPX4Panel;

	internal RadioButton PBP2;

	internal RadioButton PBP3;

	internal RadioButton PBP4;

	internal Grid PBPSourcePanel;

	internal ComboBox PBPSourceCbx;

	internal WrapPanel PBPSource12Panel;

	internal ComboBox PBPSource1Cbx;

	internal ComboBox PBPSource2Cbx;

	internal WrapPanel PBPX4SourcePanel;

	internal ComboBox PBPP1Cbx;

	internal ComboBox PBPP2Cbx;

	internal ComboBox PBPP3Cbx;

	internal ComboBox PBPP4Cbx;

	internal WrapPanel PBPModePanel;

	internal ComboBox PBPModeCbx;

	internal ToggleButton PBPModeCustomizeBtn;

	internal Grid PBPModeCustomizeBtnsPanel;

	internal Button PBPModeCustomizeLeftBtn;

	internal Button PBPModeCustomizeRightBtn;

	internal Button PBPModeCustomizeApplyBtn;

	internal StackPanel PIPPanel;

	internal ComboBox PIPSourceCbx;

	internal ComboBox PIPSizeCbx;

	internal ComboBox PIPLocCbx;

	internal Border PIPPBPSelected;

	internal Grid MSIOledCarePanel;

	internal ToggleButton OLEDTB;

	internal Grid MSIOLEDCareContext;

	internal ColumnDefinition OledColumn;

	internal StackPanel ProtectNoticePanel;

	internal ComboBox PixelShiftCombobox;

	internal ComboBox ProtectNoticeCombobox;

	internal WrapPanel PanelProtectTimeBtnsPanel;

	internal Button PanelProtectShortTimeBtn;

	internal Button PanelProtectLongTimeBtn;

	internal Button PanelProtectBtn;

	internal Border OLEDSplit;

	internal Grid StaticScreenDetectionPanel;

	internal CheckBox StaticScreenDetectionSwitch;

	internal ComboBox ScreenDetectionStartingInCombobox;

	internal ComboBox ScreenDetectionTimerequiredCombobox;

	internal ComboBox ScreenDetectionReducingLevelCombobox;

	internal WrapPanel DetectionsPanel;

	internal CheckBox CbMultiLogoDetection;

	internal ComboBox MultiLogoDetectionReducingLevelCombobox;

	internal CheckBox CbTaskbarDetection;

	internal ComboBox TaskbarDetectionReducingLevelCombobox;

	internal CheckBox CbBoundaryDetection;

	internal ComboBox BoundaryDetectionReducingLevelCombobox;

	internal StackPanel V2DetectionsPanel;

	internal CheckBox CbV_SplitDetection;

	internal ComboBox V_SplitDetectionReducingLevelCombobox;

	internal Border OLEDSelected;

	internal Grid RefreshRatePanel;

	internal ToggleButton FPSTB;

	internal CheckBox RefreshRateLocSwitch;

	internal ListView RefreshRateLocation;

	internal Border FPSSelected;

	internal Grid AlarmClockPanel;

	internal ToggleButton GTTB;

	internal CheckBox AlarmClockSwitch;

	internal ListView AlarmClockLocation;

	internal ListView GameTimerRbtnList;

	internal Border TIMESelected;

	internal Grid SystemSettingPanel;

	internal ToggleButton SSTB;

	internal Grid SysContext;

	internal ColumnDefinition SysColumn;

	internal Grid InputSourcePanel;

	internal ComboBox InputSourceCombobox;

	internal StackPanel AutoScanPanel;

	internal CheckBox AutoScenCbx;

	internal Border SystemSettingSplit;

	internal WrapPanel SystemSettingCombobx;

	internal StackPanel PowerAndSleepPanel;

	internal ComboBox PowerButtonCombobox;

	internal ComboBox TransparencyCombobox;

	internal ComboBox OSDTimerOutCombobox;

	internal StackPanel AudioSourceSelectPanel;

	internal ComboBox AudioSourceSelectCombobox;

	internal WrapPanel MysticLightPanel;

	internal ComboBox MysticLightCombobox;

	internal ComboBox RGBBrightnessCombobox;

	internal WrapPanel SystemSettingSwitch;

	internal StackPanel AutoLaunchPanel;

	internal CheckBox AutoLaunchCbx;

	internal StackPanel InfoOnScreenPanel;

	internal CheckBox InfoOnScreenCbx;

	internal StackPanel HDMICECPanel;

	internal CheckBox HDMICECCbx;

	internal StackPanel PowerLEDPanel;

	internal CheckBox PowerLEDCbx;

	internal StackPanel ECOFriendlyPanel;

	internal CheckBox ECOFriendlyCbx;

	internal Border SYSSelected;

	private bool _contentLoaded;

	public event EventHandler OnDelect;

	public event EventHandler OnChangeProfile;

	public event EventHandler OnLoadProfileDone;

	public event EventHandler OnApplySetting;

	public event EventHandler OnSettingDone;

	public event EventHandler OnFreeSyncChange;

	public event EventHandler OnCheckMonitor;

	public event EventHandler OnAfterCheckCommandDone;

	public event EventHandler OnOSDFunctionChange;

	public event EventHandler OnOSDFunctionChangeLayout;

	public event EventHandler OnSystemSettingDone;

	public event EventHandler OnHDRGrayOutModeToReloadMonitor;

	public event EventHandler OnLoadMonitorUpdateProfileHDRStatus;

	public event EventHandler OnChangeStreamTypeWithWrongMode;

	public event EventHandler OnExportProfile;

	public event EventHandler OnImportProfile;

	public event EventHandler OnFileFormatError;

	public StandardPageControl_GI()
	{
		InitializeComponent();
	}

	public void Init_UpdateUI()
	{
		RemoveEvent();
		Console.WriteLine("Standard GI Page Init Start");
		pConvert = ProfileConverter.GetInstance();
		editor = ProfileEditor.GetInstance();
		editor.ImportDone += Editor_ImportDone;
		viewModel = new PageCtrlViewModel();
		ProfileInfo profileInfo = ((FrameworkElement)this).DataContext as ProfileInfo;
		viewModel.CheckProfileData(profileInfo);
		viewModel.CurProfile = profileInfo;
		viewModel.OnApplySettingDone += viewModel_OnApplySettingDone;
		viewModel.OnOneSettingDone += viewModel_OnOneSettingDone;
		viewModel.OnHotkeySwitchMode += viewModel_OnHotkeySwitchMode;
		viewModel.OnHotkeyCrosshair += viewModel_OnHotkeyCrosshair;
		viewModel.OnCheckMonitorStatus += viewModel_OnCheckMonitorStatus;
		viewModel.OnCheckInputSource += viewModel_OnCheckInputSource;
		viewModel.OnSendAdaptiveSync += viewModel_OnSendAdaptiveSync;
		viewModel.OnCheckFreeSycnStatus += viewModel_OnCheckFreeSycnStatus;
		viewModel.OnRemoteApplySettingDone += viewModel_OnRemoteApplySettingDone;
		viewModel.OnRemoteCheckInputSource += viewModel_OnRemoteCheckInputSource;
		viewModel.OnRemoteCheckMonitorStatus += viewModel_OnRemoteCheckMonitorStatus;
		viewModel.OnRemoteSendAdaptiveSync += viewModel_OnRemoteSendAdaptiveSync;
		viewModel.OnRemoteCheckFreeSyncStatus += viewModel_OnRemoteCheckFreeSyncStatus;
		viewModel.OnDisplayFrequencyChange += viewModel_OnDisplayFrequencyChange;
		viewModel.OnRemote += viewModel_OnRemote;
		viewModel.OnCommandSent += viewModel_OnCommandSent;
		viewModel.OnAfterCheckingCommandSetting += viewModel_OnAfterCheckingCommandSetting;
		viewModel.OnAfterCheckingProfileSetting += viewModel_OnAfterCheckingProfileSetting;
		viewModel.OnRemoteAfterCheckingCommandSetting += viewModel_OnRemoteAfterCheckingCommandSetting;
		viewModel.OnRemoteAfterCheckingProfileSetting += viewModel_OnRemoteAfterCheckingProfileSetting;
		viewModel.OnOneKeyChecking += ViewModel_OnOneKeyChecking;
		viewModel.OnDeviceDetect += ViewModel_OnDeviceDetect;
		viewModel.OnHotkeySendCMD += ViewModel_OnHotkeySendCMD;
		viewModel.OnHotkeyChangeOSDFunction += ViewModel_OnHotkeyChangeOSDFunction;
		viewModel.OnMacrokeySendCMD += ViewModel_OnMacrokeySendCMD;
		viewModel.OnSystemSettingChange += ViewModel_OnSystemSettingChange;
		viewModel.OnCheckHDRStatus += ViewModel_OnCheckHDRStatus;
		viewModel.OnCheckSettingCMDBehavior += ViewModel_OnCheckSettingCMDBehavior;
		viewModel.OnSystemSettingCheckDone += ViewModel_OnSystemSettingCheckDone;
		viewModel.OnClosePBPModeCustomziePanel += ViewModel_OnClosePBPModeCustomziePanel;
		viewModel.OnSetPIPPBPWithHDR += ViewModel_OnSetPIPPBPWithHDR;
		viewModel.OnSetPIPPBPWithWrongMode += ViewModel_OnSetPIPPBPWithWrongMode;
		viewModel.Init();
		SystemEvents.DisplaySettingsChanged += SystemEvents_DisplaySettingsChanged;
		RemoveEvent();
		((FrameworkElement)this).DataContext = viewModel;
		LoadModeProfiles();
		UpdateUI();
		Console.WriteLine("Standard GI Page Init end");
	}

	public GlobalSetting GetGlobalSetting()
	{
		return pConvert.GetSourceProfile().Global;
	}

	public void ReceiveNaviKeySetting(object data)
	{
	}

	private void Editor_ImportDone(object sender, EventArgs e)
	{
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerProfileChanged, CommandType.None, "");
		if (this.OnApplySetting != null)
		{
			this.OnApplySetting(null, null);
		}
		RemoveEvent();
		settingStatus = SettingStatus.Running;
		ChangeMode(lastMode);
		GetPIPPBPStatus();
		viewModel.SyncPIPPosValue();
		viewModel.GettingSyncAlarmClock();
		viewModel.GettingSyncKVM();
		viewModel.GettingSyncDPOverClocking();
		viewModel.GettingSyncOptixScope();
		viewModel.GetCrosshairPos();
		UpdateUI_Mode();
		viewModel.UpdateProfile();
		ChangeProfile();
		settingStatus = SettingStatus.Idle;
	}

	private void SystemEvents_DisplaySettingsChanged(object sender, EventArgs e)
	{
		viewModel.CheckDisplaySettingStatus();
	}

	private void ViewModel_OnSetPIPPBPWithWrongMode(object sender, EventArgs e)
	{
		if (this.OnChangeStreamTypeWithWrongMode != null)
		{
			this.OnChangeStreamTypeWithWrongMode(null, null);
		}
	}

	private void ViewModel_OnSetPIPPBPWithHDR(object sender, EventArgs e)
	{
		if (this.OnHDRGrayOutModeToReloadMonitor != null)
		{
			this.OnHDRGrayOutModeToReloadMonitor(sender, null);
		}
	}

	private void ViewModel_OnSystemSettingCheckDone()
	{
		if (this.OnSystemSettingDone != null)
		{
			this.OnSystemSettingDone(null, null);
		}
	}

	private void ViewModel_OnClosePBPModeCustomziePanel(object sender, EventArgs e)
	{
		switch (viewModel.GetCurentModel())
		{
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
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				UpdatePBPCustomizeBtn();
			});
			break;
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case (MonitorFactory.ModelType)108:
		case (MonitorFactory.ModelType)112:
		case (MonitorFactory.ModelType)113:
		case (MonitorFactory.ModelType)116:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case (MonitorFactory.ModelType)121:
		case (MonitorFactory.ModelType)122:
		case (MonitorFactory.ModelType)133:
			break;
		}
	}

	private void ViewModel_OnCheckSettingCMDBehavior(BaseCmd cmd)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		ChangeValue((int)cmd.CmdType, cmd.CmdValue);
	}

	private void ViewModel_OnCheckHDRStatus(List<BaseCmd> cmds)
	{
		if (viewModel.CheckModelHasHDRGrayOutMode())
		{
			BaseCmd baseCmd = cmds.Find((BaseCmd m) => m.CmdType == CommandType.HDR);
			BaseCmd baseCmd2 = cmds.Find((BaseCmd m) => m.CmdType == CommandType.CurMode);
			if (baseCmd != null)
			{
				UpdateModeRbtnStatus(baseCmd.CmdValue);
				if (baseCmd2 != null && viewModel.ConvertModeType(baseCmd2.CmdValue) != viewModel.CurProfile.Type)
				{
					if (this.OnChangeStreamTypeWithWrongMode != null)
					{
						this.OnChangeStreamTypeWithWrongMode(null, null);
					}
					return;
				}
				if (this.OnHDRGrayOutModeToReloadMonitor != null)
				{
					this.OnHDRGrayOutModeToReloadMonitor(baseCmd.CmdValue, null);
				}
				if (baseCmd.CmdValue == 1 && (viewModel.CheckModeNeedReLoadMonitor(viewModel.CurProfile.CurMode.CmdValue) || (baseCmd2 != null && viewModel.CheckModeNeedReLoadMonitor(baseCmd2.CmdValue))))
				{
					return;
				}
			}
		}
		foreach (BaseCmd cmd in cmds)
		{
			viewModel.CheckFreeSyncEnabled(cmd.CmdType, cmd.CmdValue);
		}
		OnProfileChanged();
		if (this.OnFreeSyncChange != null)
		{
			this.OnFreeSyncChange(false, null);
		}
		if (this.OnAfterCheckCommandDone != null)
		{
			this.OnAfterCheckCommandDone(null, null);
		}
		viewModel.OnPopupCtrlCommandSending = false;
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckStatus, CommandType.None, "");
		AddEvent();
	}

	private void ViewModel_OnSystemSettingChange(object sender, EventArgs e)
	{
		BaseCmd baseCmd = (BaseCmd)sender;
		if (baseCmd.CmdType == CommandType.PIPPBPOff)
		{
			RemoveEvent();
			viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue = baseCmd.CmdValue;
			SyncModePIPPBPStatus();
			viewModel.UpdateBehavior(viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdType, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			viewModel.AudioAndDisplayEnable();
			AddEvent();
			if (this.OnSystemSettingDone != null)
			{
				this.OnSystemSettingDone(null, null);
			}
			viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckStatus, CommandType.None, "");
		}
	}

	private void ViewModel_OnMacrokeySendCMD(object sender, EventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			this.OnCheckMonitor(null, null);
		}
	}

	private void ViewModel_OnHotkeyChangeOSDFunction(object sender, EventArgs e)
	{
		HotkeyUnit.HotkeyFunction hotkeyFunction = (HotkeyUnit.HotkeyFunction)sender;
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		if ((uint)(hotkeyFunction - 35) <= 1u)
		{
			RemoveEvent();
		}
	}

	private void ViewModel_OnHotkeySendCMD(CommandType type, int value)
	{
		ChangeValue((int)type, value);
	}

	private void ViewModel_OnDeviceDetect(bool isDetected)
	{
		PopupClose();
	}

	private void PopupClose()
	{
		viewModel.ColorTemperatureCustomIsOpen = false;
		viewModel.CrosshairPositionIsOpen = false;
		viewModel.RefreshRatePositionIsOpen = false;
		viewModel.AlarmClockPositionIsOpen = false;
	}

	private void ViewModel_OnOneKeyChecking(bool isDone)
	{
		if (isDone)
		{
			AddEvent();
		}
		else
		{
			RemoveEvent();
		}
	}

	private void viewModel_OnRemoteAfterCheckingProfileSetting(object sender, EventArgs e)
	{
		viewModel.ClearRemoteCMD();
		AddEvent();
		if (this.OnSettingDone != null)
		{
			this.OnSettingDone(null, null);
		}
		Console.WriteLine("Remote ApplyDone");
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckProfileDone, CommandType.None, "");
	}

	private void viewModel_OnRemoteAfterCheckingCommandSetting(object sender, EventArgs e)
	{
		viewModel.ClearRemoteCMD();
		if (this.OnFreeSyncChange != null)
		{
			this.OnFreeSyncChange(false, null);
		}
		if (this.OnAfterCheckCommandDone != null)
		{
			this.OnAfterCheckCommandDone(null, null);
		}
		Console.WriteLine("OnRemoteCheck");
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckStatus, CommandType.None, "");
		AddEvent();
	}

	private void viewModel_OnAfterCheckingProfileSetting(object sender, EventArgs e)
	{
		viewModel.ClearCMD();
		AddEvent();
		if (this.OnSettingDone != null)
		{
			this.OnSettingDone(null, null);
		}
		Console.WriteLine("Local ApplyDone");
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckProfileDone, CommandType.None, "");
		viewModel.ClearPreCMD();
	}

	private void viewModel_OnAfterCheckingCommandSetting(object sender, EventArgs e)
	{
		viewModel.ClearCMD();
		OnProfileChanged();
		if (this.OnFreeSyncChange != null)
		{
			this.OnFreeSyncChange(false, null);
		}
		if (this.OnAfterCheckCommandDone != null)
		{
			this.OnAfterCheckCommandDone(null, null);
		}
		viewModel.OnPopupCtrlCommandSending = false;
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckStatus, CommandType.None, "");
		AddEvent();
		viewModel.ClearPreCMD();
	}

	private void viewModel_OnCommandSent(object sender, EventArgs e)
	{
		if (this.OnAfterCheckCommandDone != null)
		{
			this.OnAfterCheckCommandDone(null, null);
		}
		viewModel.OnPositionSetting = false;
		viewModel.OnPopupCtrlCommandSending = false;
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckStatus, CommandType.None, "");
	}

	private void viewModel_OnRemote(int Cmd, int value)
	{
		ReceiveRemoteCmd(Cmd, value);
	}

	private void viewModel_OnDisplayFrequencyChange(object sender, EventArgs e)
	{
		viewModel.CheckFreeSyncStatus();
	}

	private void viewModel_OnRemoteCheckFreeSyncStatus(object sender, EventArgs e)
	{
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerWaitFreeSyncStatusDone, CommandType.None, "");
	}

	private void viewModel_OnRemoteSendAdaptiveSync(object sender, EventArgs e)
	{
		RemoveEvent();
		viewModel.RemoteCheckFreeSyncStatusByFreeSyncSwitch();
		AddEvent();
	}

	private void viewModel_OnRemoteCheckMonitorStatus(object sender, EventArgs e)
	{
		List<BaseCmd> list = sender as List<BaseCmd>;
		if (viewModel.CheckModelHasHDRGrayOutMode())
		{
			BaseCmd baseCmd = list.Find((BaseCmd m) => m.CmdType == CommandType.HDR);
			BaseCmd baseCmd2 = list.Find((BaseCmd m) => m.CmdType == CommandType.CurMode);
			if (baseCmd != null)
			{
				UpdateModeRbtnStatus(baseCmd.CmdValue);
				if (baseCmd2 != null && viewModel.ConvertModeType(baseCmd2.CmdValue) != viewModel.CurProfile.Type)
				{
					if (this.OnChangeStreamTypeWithWrongMode != null)
					{
						this.OnChangeStreamTypeWithWrongMode(null, null);
					}
					return;
				}
				if (this.OnHDRGrayOutModeToReloadMonitor != null)
				{
					this.OnHDRGrayOutModeToReloadMonitor(baseCmd.CmdValue, null);
				}
				if (baseCmd.CmdValue == 1 && (viewModel.CheckModeNeedReLoadMonitor(viewModel.CurProfile.CurMode.CmdValue) || (baseCmd2 != null && viewModel.CheckModeNeedReLoadMonitor(baseCmd2.CmdValue))))
				{
					return;
				}
			}
		}
		RemoveEvent();
		foreach (BaseCmd item in list)
		{
			viewModel.CheckFreeSyncEnabled(item.CmdType, item.CmdValue);
		}
		viewModel.CheckRemoteSendingCmdStatus(list);
		if (this.OnFreeSyncChange != null)
		{
			this.OnFreeSyncChange(false, null);
		}
		Console.WriteLine("OnRemoteCheck");
	}

	private void viewModel_OnRemoteCheckInputSource(object sender, EventArgs e)
	{
		RemoveEvent();
		foreach (BaseCmd item in sender as List<BaseCmd>)
		{
			viewModel.CheckFreeSyncEnabled(item.CmdType, item.CmdValue);
		}
		if (!viewModel.CheckRemoteSendingAdaptiveSync() && this.OnFreeSyncChange != null)
		{
			this.OnFreeSyncChange(false, null);
		}
		viewModel.ClearRemoteCMD();
		OnProfileChanged();
		AddEvent();
	}

	private void viewModel_OnRemoteApplySettingDone(object sender, EventArgs e)
	{
		if (this.OnSettingDone != null)
		{
			this.OnSettingDone(null, null);
		}
		Console.WriteLine("Remote ApplyDone");
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckProfileDone, CommandType.None, "");
	}

	private void viewModel_OnCheckFreeSycnStatus(object sender, EventArgs e)
	{
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerWaitFreeSyncStatusDone, CommandType.None, "");
	}

	private void viewModel_OnSendAdaptiveSync(object sender, EventArgs e)
	{
		RemoveEvent();
		viewModel.CheckFreeSyncStatusByFreeSyncSwitch();
		AddEvent();
	}

	private void viewModel_OnCheckInputSource(object sender, EventArgs e)
	{
		RemoveEvent();
		foreach (BaseCmd item in sender as List<BaseCmd>)
		{
			viewModel.CheckFreeSyncEnabled(item.CmdType, item.CmdValue);
		}
		if (!viewModel.CheckSendingAdaptiveSync() && this.OnFreeSyncChange != null)
		{
			this.OnFreeSyncChange(false, null);
		}
		viewModel.ClearCMD();
		OnProfileChanged();
		AddEvent();
	}

	private void viewModel_OnCheckMonitorStatus(object sender, EventArgs e)
	{
		List<BaseCmd> list = sender as List<BaseCmd>;
		if (viewModel.CheckModelHasHDRGrayOutMode())
		{
			BaseCmd baseCmd = list.Find((BaseCmd m) => m.CmdType == CommandType.HDR);
			BaseCmd baseCmd2 = list.Find((BaseCmd m) => m.CmdType == CommandType.CurMode);
			if (baseCmd != null)
			{
				UpdateModeRbtnStatus(baseCmd.CmdValue);
				if (baseCmd2 != null && viewModel.ConvertModeType(baseCmd2.CmdValue) != viewModel.CurProfile.Type)
				{
					if (this.OnChangeStreamTypeWithWrongMode != null)
					{
						this.OnChangeStreamTypeWithWrongMode(null, null);
					}
					return;
				}
				if (this.OnHDRGrayOutModeToReloadMonitor != null)
				{
					this.OnHDRGrayOutModeToReloadMonitor(baseCmd.CmdValue, null);
				}
				if (baseCmd.CmdValue == 1 && (viewModel.CheckModeNeedReLoadMonitor(viewModel.CurProfile.CurMode.CmdValue) || (baseCmd2 != null && viewModel.CheckModeNeedReLoadMonitor(baseCmd2.CmdValue))))
				{
					return;
				}
			}
		}
		RemoveEvent();
		viewModel.SyncGetCommandValue(list);
		foreach (BaseCmd item in list)
		{
			viewModel.CheckFreeSyncEnabled(item.CmdType, item.CmdValue);
		}
		if (!viewModel.CheckSendingCmdStatus(list))
		{
			AddEvent();
		}
		if (this.OnFreeSyncChange != null)
		{
			this.OnFreeSyncChange(false, null);
		}
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckStatus, CommandType.None, "");
	}

	private void viewModel_OnHotkeyCrosshair(object sender, EventArgs e)
	{
		viewModel.ChangeCrosshair();
	}

	private void viewModel_OnHotkeySwitchMode(object sender, EventArgs e)
	{
		try
		{
			viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerProfileChanged, CommandType.None, "");
			if (this.OnApplySetting != null)
			{
				this.OnApplySetting(null, null);
			}
			PageFactory.ModeType modeType = (PageFactory.ModeType)sender;
			lastMode = modeType;
			string path = RegistryUnit.path;
			string standardModeKey = RegistryUnit.standardModeKey;
			int num = (int)lastMode;
			RegistryUnit.SetKeyValue(path, standardModeKey, num.ToString());
			SwitchCurrentProfile(lastMode);
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				UpdateModeRbtn(viewModel.ConvertModeTypeToValue(lastMode));
			});
			UpdateUI_Mode();
			viewModel.UpdateProfile();
			ChangeProfile();
		}
		catch
		{
		}
	}

	private void viewModel_OnOneSettingDone(object sender, EventArgs e)
	{
		if (this.OnAfterCheckCommandDone != null)
		{
			this.OnAfterCheckCommandDone(null, null);
		}
		BaseCmdResult baseCmdResult = sender as BaseCmdResult;
		if (baseCmdResult.CmdType != CommandType.InputSource && baseCmdResult.CmdType != CommandType.AudioSelect)
		{
			viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckStatus, CommandType.None, "");
		}
	}

	private void viewModel_OnApplySettingDone(object sender, EventArgs e)
	{
		AddEvent();
		if (this.OnSettingDone != null)
		{
			this.OnSettingDone(null, null);
		}
		Console.WriteLine("Local ApplyDone");
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckProfileDone, CommandType.None, "");
	}

	private void viewModel_OnGetMonitorStatus(object sender, EventArgs e)
	{
	}

	public void CancelImportProfile()
	{
		AddEvent();
	}

	public void SetCurrentControlType()
	{
	}

	public void ChangeTheme(ThemeType type)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		string text = "pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Dictionary/";
		text = type switch
		{
			ThemeType.MPG => text + "PageDictionary_MPG.xaml", 
			ThemeType.MAG => text + "PageDictionary_MAG.xaml", 
			ThemeType.MEG => text + "PageDictionary_MEG.xaml", 
			_ => text + "PageDictionary_GI.xaml", 
		};
		try
		{
			if (((FrameworkElement)this).Resources.MergedDictionaries.Count > 0)
			{
				((FrameworkElement)this).Resources.MergedDictionaries.RemoveAt(0);
			}
		}
		catch
		{
		}
		ResourceDictionary val = new ResourceDictionary();
		val.Source = new Uri(text, UriKind.Absolute);
		((FrameworkElement)this).Resources.MergedDictionaries.Add(val);
	}

	public void Select()
	{
		Console.WriteLine("Select");
		if (viewModel.CheckDeviceStatus() == MonitorCtrlUnit.PageInitStatus.Uninit)
		{
			viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerProfileChanged, CommandType.None, "");
		}
		RemoveEvent();
		if (this.OnApplySetting != null)
		{
			this.OnApplySetting(null, null);
		}
		try
		{
			GetPIPPBPStatus();
			viewModel.AudioAndDisplayEnable();
			GetAlarmClockStatus();
			GetSyncCrosshairPos();
			string keyValue = string.Empty;
			RegistryUnit.TryGetKeyValue(RegistryUnit.path, RegistryUnit.standardModeKey, out keyValue);
			try
			{
				lastMode = (PageFactory.ModeType)Convert.ToInt32(keyValue);
			}
			catch
			{
			}
			SwitchCurrentProfile(lastMode);
			viewModel.GettingSyncKVM();
			viewModel.GettingSyncDPOverClocking();
			viewModel.GettingSyncOptixScope();
			UpdateModeRbtn(viewModel.ConvertModeTypeToValue(lastMode));
			UpdateUI_Mode();
		}
		catch
		{
		}
		viewModel.UpdateProfile();
		if (viewModel.GetCurrentControlSource() == MonitorCtrlUnit.ControlSource.Local)
		{
			ChangeProfile();
		}
		else
		{
			RemoteChangeProfile();
		}
		SetCurrentControlType();
	}

	public void Unselect()
	{
		RemoveEvent();
		Console.WriteLine("Unselect");
		viewModel.OnApplySettingDone -= viewModel_OnApplySettingDone;
		viewModel.OnGetMonitorStatus -= viewModel_OnGetMonitorStatus;
		viewModel.OnOneSettingDone -= viewModel_OnOneSettingDone;
		viewModel.OnHotkeySwitchMode -= viewModel_OnHotkeySwitchMode;
		viewModel.OnHotkeyCrosshair -= viewModel_OnHotkeyCrosshair;
		viewModel.OnCheckMonitorStatus -= viewModel_OnCheckMonitorStatus;
		viewModel.OnCheckInputSource -= viewModel_OnCheckInputSource;
		viewModel.OnSendAdaptiveSync -= viewModel_OnSendAdaptiveSync;
		viewModel.OnRemoteApplySettingDone -= viewModel_OnRemoteApplySettingDone;
		viewModel.OnRemoteCheckInputSource -= viewModel_OnRemoteCheckInputSource;
		viewModel.OnRemoteCheckMonitorStatus -= viewModel_OnRemoteCheckMonitorStatus;
		viewModel.OnRemoteSendAdaptiveSync -= viewModel_OnRemoteSendAdaptiveSync;
		viewModel.OnRemoteCheckFreeSyncStatus -= viewModel_OnRemoteCheckFreeSyncStatus;
		viewModel.OnRemote -= viewModel_OnRemote;
		viewModel.OnCommandSent -= viewModel_OnCommandSent;
		viewModel.OnAfterCheckingCommandSetting -= viewModel_OnAfterCheckingCommandSetting;
		viewModel.OnAfterCheckingProfileSetting -= viewModel_OnAfterCheckingProfileSetting;
		viewModel.OnRemoteAfterCheckingCommandSetting -= viewModel_OnRemoteAfterCheckingCommandSetting;
		viewModel.OnRemoteAfterCheckingProfileSetting -= viewModel_OnRemoteAfterCheckingProfileSetting;
		viewModel.OnOneKeyChecking -= ViewModel_OnOneKeyChecking;
		viewModel.OnHotkeySendCMD -= ViewModel_OnHotkeySendCMD;
		viewModel.OnMacrokeySendCMD -= ViewModel_OnMacrokeySendCMD;
		viewModel.OnSystemSettingChange -= ViewModel_OnSystemSettingChange;
		viewModel.OnCheckHDRStatus -= ViewModel_OnCheckHDRStatus;
		viewModel.OnCheckSettingCMDBehavior -= ViewModel_OnCheckSettingCMDBehavior;
		viewModel.OnSystemSettingCheckDone -= ViewModel_OnSystemSettingCheckDone;
		viewModel.OnSetPIPPBPWithHDR -= ViewModel_OnSetPIPPBPWithHDR;
		viewModel.OnSetPIPPBPWithWrongMode -= ViewModel_OnSetPIPPBPWithWrongMode;
		SystemEvents.DisplaySettingsChanged -= SystemEvents_DisplaySettingsChanged;
		viewModel.RemoveEvent();
	}

	public void Delete()
	{
	}

	public void LoadMonitorStatus(object monitorData, object monitorBehavior, int HDRStatus)
	{
	}

	public void LoadMonitorStatus(object monitorData)
	{
		List<BaseCmd> list = monitorData as List<BaseCmd>;
		try
		{
			SyncLoadMode(list);
			pConvert.Convert(list, viewModel.CurProfile);
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				try
				{
					viewModel.AudioAndDisplayEnable();
					UpdateModeRbtn(viewModel.ConvertModeTypeToValue(lastMode));
					viewModel.LoadAlarmClockSelectIndex();
					preSelectAlarmClockIndex = viewModel.CurProfile.Gaming.GameTimerSelectedIndex - 1;
					SyncAlarmClockStatus();
					SetSyncKVMValue();
					SetSyncDPOverClocking();
					SetSyncOptixScope();
					SetSyncCrosshairPos();
					UpdateUI_Mode();
					viewModel.SyncFreeSyncStatus();
					SyncModePIPPBPStatus();
					UpdateModeRbtnStatus(viewModel.CurProfile.HDRStatus.CmdValue);
					if (viewModel.CheckModelHasHDRGrayOutMode() && this.OnLoadMonitorUpdateProfileHDRStatus != null)
					{
						this.OnLoadMonitorUpdateProfileHDRStatus(viewModel.CurProfile.HDRStatus.CmdValue, null);
					}
				}
				catch
				{
				}
			});
			SyncGlobalSetting();
			SyncCrosshairStatus();
		}
		catch (Exception)
		{
		}
		viewModel.UpdateProfile();
		OnProfileChanged();
		if (this.OnLoadProfileDone != null)
		{
			this.OnLoadProfileDone(null, null);
		}
		viewModel.ChangeDeviceStatus(MonitorCtrlUnit.PageInitStatus.Uninit);
		viewModel.SetApplying(enable: false);
		new Thread((ThreadStart)delegate
		{
			Thread.Sleep(200);
			AddEvent();
		}).Start();
	}

	private void SyncGlobalSetting()
	{
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			if (pConvert.GetSourceProfile() != null)
			{
				modeProfile.Global.ECOFriendly = pConvert.GetSourceProfile().Global.ECOFriendly;
				modeProfile.Global.PowerLED = pConvert.GetSourceProfile().Global.PowerLED;
				modeProfile.Global.OSDTimerOut = pConvert.GetSourceProfile().Global.OSDTimerOut;
				modeProfile.Global.Transparency = pConvert.GetSourceProfile().Global.Transparency;
				modeProfile.Global.PowerButton = pConvert.GetSourceProfile().Global.PowerButton;
				modeProfile.Global.HDMI2_1 = pConvert.GetSourceProfile().Global.HDMI2_1;
				modeProfile.Global.HDMICEC = pConvert.GetSourceProfile().Global.HDMICEC;
				modeProfile.Global.Information = pConvert.GetSourceProfile().Global.Information;
				modeProfile.Global.TypeCPDCharge = pConvert.GetSourceProfile().Global.TypeCPDCharge;
				modeProfile.Image.DisplayHDR = pConvert.GetSourceProfile().Image.DisplayHDR;
				modeProfile.MSIOLEDCare = pConvert.GetSourceProfile().MSIOLEDCare;
				modeProfile.Global.HDMI1KVMSetting = pConvert.GetSourceProfile().Global.HDMI1KVMSetting;
				modeProfile.Global.HDMI2KVMSetting = pConvert.GetSourceProfile().Global.HDMI2KVMSetting;
				modeProfile.Global.DPKVMSetting = pConvert.GetSourceProfile().Global.DPKVMSetting;
				modeProfile.Global.TypeCKVMSetting = pConvert.GetSourceProfile().Global.TypeCKVMSetting;
				modeProfile.Gaming.DSC = pConvert.GetSourceProfile().Gaming.DSC;
				modeProfile.Gaming.AI_Vision = pConvert.GetSourceProfile().Gaming.AI_Vision;
			}
		}
	}

	public void RemoveEvent()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		if (eventCount != 0)
		{
			eventCount--;
			Console.WriteLine("Standard GI RemoveEvent");
			((Selector)RefreshRateLocation).SelectionChanged -= new SelectionChangedEventHandler(Location_SelectionChanged);
			((ButtonBase)RefreshRateLocSwitch).Click -= new RoutedEventHandler(RefreshRateLocSwitch_Click);
			((Selector)AlarmClockLocation).SelectionChanged -= new SelectionChangedEventHandler(AlarmClockLocation_SelectionChanged);
			((ButtonBase)AlarmClockSwitch).Click -= new RoutedEventHandler(AlarmClockSwitch_Click);
			viewModel.GetCurentModel();
			((Selector)KVMList).SelectionChanged -= new SelectionChangedEventHandler(KVMCob_SelectionChanged);
			((Selector)SmartCrosshairColorList).SelectionChanged -= new SelectionChangedEventHandler(ListView_SelectionChanged);
			((Selector)AutoBrightnessControl).SelectionChanged -= new SelectionChangedEventHandler(ListView_SelectionChanged);
		}
	}

	public void AddEvent()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		if (eventCount != 1)
		{
			eventCount++;
			Console.WriteLine("Standard GI AddEvent");
			((Selector)RefreshRateLocation).SelectionChanged += new SelectionChangedEventHandler(Location_SelectionChanged);
			((ButtonBase)RefreshRateLocSwitch).Click += new RoutedEventHandler(RefreshRateLocSwitch_Click);
			((Selector)AlarmClockLocation).SelectionChanged += new SelectionChangedEventHandler(AlarmClockLocation_SelectionChanged);
			((ButtonBase)AlarmClockSwitch).Click += new RoutedEventHandler(AlarmClockSwitch_Click);
			viewModel.GetCurentModel();
			((Selector)KVMList).SelectionChanged += new SelectionChangedEventHandler(KVMCob_SelectionChanged);
			((Selector)SmartCrosshairColorList).SelectionChanged += new SelectionChangedEventHandler(ListView_SelectionChanged);
			((Selector)AutoBrightnessControl).SelectionChanged += new SelectionChangedEventHandler(ListView_SelectionChanged);
		}
	}

	public void SendBehaviorCMD(BaseCmd cmd)
	{
	}

	private void PIPRbtn_Checked(object sender, RoutedEventArgs e)
	{
		((UIElement)PIPPanel).Visibility = (Visibility)0;
		((UIElement)PBPPanel).Visibility = (Visibility)2;
	}

	private void PBPRbtn_Checked(object sender, RoutedEventArgs e)
	{
		((UIElement)PIPPanel).Visibility = (Visibility)2;
		((UIElement)PBPPanel).Visibility = (Visibility)0;
	}

	private void LoadModeProfiles()
	{
		ModeProfiles = editor.GetStandardProfiles();
		viewModel.OnLoadIconPos(editor.GetModelPosData(viewModel.GetCurentModel()));
		if (ModeProfiles == null)
		{
			string name = LanguageProvider.FindString(LanguageProvider.ResourceType.Standard);
			ModeProfiles = new List<ProfileInfo>();
			ModeProfiles.Add(viewModel.CurProfile);
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.FPS, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.Racing, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.RTS, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.RPG, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.Reader, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.Cinema, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.Designer, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.HDR, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.AdobeRGB, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.DisplayP3, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.ECO, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.Calibration1, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.Calibration2, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.Calibration3, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.PremiumColor, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
			foreach (ProfileInfo modeProfile in ModeProfiles)
			{
				modeProfile.Tag = "0";
				modeProfile.ModelIndex = (int)viewModel.GetCurentModel();
			}
		}
		else
		{
			foreach (object type in Enum.GetValues(typeof(PageFactory.ModeType)))
			{
				if (ModeProfiles.Find((ProfileInfo n) => n.Type == (PageFactory.ModeType)type) == null)
				{
					string name2 = LanguageProvider.FindString(LanguageProvider.ResourceType.Standard);
					ModeProfiles.Add(PageFactory.GetModeTemplate((PageFactory.ModeType)type, name2, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
				}
			}
			foreach (ProfileInfo modeProfile2 in ModeProfiles)
			{
				modeProfile2.Tag = "0";
				ReSetProfileMode(modeProfile2);
			}
		}
		SyncGlobalSetting();
		foreach (ProfileInfo modeProfile3 in ModeProfiles)
		{
			modeProfile3.Gaming.ScreenAssistancePX = viewModel.ScreenAssistancePosX;
			modeProfile3.Gaming.ScreenAssistancePY = viewModel.ScreenAssistancePosY;
			modeProfile3.Gaming.AlarmClockPX = viewModel.AlarmClockPosX;
			modeProfile3.Gaming.AlarmClockPY = viewModel.AlarmClockPosY;
		}
	}

	private void ReSetProfileMode(ProfileInfo data)
	{
		viewModel.ResetProfileModeIndex(data);
	}

	private void UpdateUI()
	{
		UpdateModeRbtns();
		RemoveEvent();
		viewModel.SyncFreeSyncStatus();
		UpdateUI_Mode();
		UpdateUI_FunctionText();
		UpdateUI_MutilLanguage();
		UpdateProfileItemOrder();
		UpdateAutoLaunchStatus();
		UpdateResizeLayout();
		MonitorFactory.ModelType curentModel = viewModel.GetCurentModel();
		if ((uint)curentModel <= 6u || (uint)(curentModel - 9) <= 1u || curentModel == MonitorFactory.ModelType.MAG271CQP)
		{
			((UIElement)NightVisionPanel).Visibility = (Visibility)2;
			((UIElement)BlackTunerPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)NightVisionPanel).Visibility = (Visibility)0;
			((UIElement)BlackTunerPanel).Visibility = (Visibility)2;
		}
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
			((UIElement)OptixScopePanel).Visibility = (Visibility)0;
			break;
		case MonitorFactory.ModelType.MAG401QR:
			if (viewModel.GetUARTVersion() < 52)
			{
				((UIElement)OptixScopePanel).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)OptixScopePanel).Visibility = (Visibility)2;
			}
			break;
		default:
			if (viewModel.CheckGIFunctionVisible(CommandType.OptixScope))
			{
				((UIElement)OptixScopePanel).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)OptixScopePanel).Visibility = (Visibility)2;
			}
			break;
		}
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG341CQR:
			((UIElement)PBPSourcePanel).Visibility = (Visibility)2;
			((UIElement)PBPSource12Panel).Visibility = (Visibility)2;
			((UIElement)PBPX4SourcePanel).Visibility = (Visibility)0;
			((UIElement)PBPX4Panel).Visibility = (Visibility)0;
			((UIElement)AudioSwitchComboboxPanel).Visibility = (Visibility)0;
			break;
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			((UIElement)PBPSourcePanel).Visibility = (Visibility)0;
			((UIElement)PBPSource12Panel).Visibility = (Visibility)0;
			((UIElement)PBPX4SourcePanel).Visibility = (Visibility)2;
			((UIElement)PBPX4Panel).Visibility = (Visibility)2;
			((UIElement)AudioSwitchComboboxPanel).Visibility = (Visibility)0;
			break;
		default:
			((UIElement)PBPSourcePanel).Visibility = (Visibility)0;
			((UIElement)PBPSource12Panel).Visibility = (Visibility)0;
			((UIElement)PBPX4SourcePanel).Visibility = (Visibility)2;
			((UIElement)PBPX4Panel).Visibility = (Visibility)2;
			((UIElement)AudioSwitchComboboxPanel).Visibility = (Visibility)2;
			break;
		}
		if (SettingFunctionVisible.CheckFunctionSupport(viewModel.GetCurentModel(), viewModel.GetUARTVersion(), CommandType.AutoScan))
		{
			((UIElement)AutoScanPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)AutoScanPanel).Visibility = (Visibility)2;
		}
		if (SettingFunctionVisible.CheckFunctionSupport(viewModel.GetCurentModel(), viewModel.GetUARTVersion(), CommandType.DeepSleep))
		{
			((UIElement)PowerAndSleepPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)PowerAndSleepPanel).Visibility = (Visibility)2;
		}
		if (SettingFunctionVisible.CheckFunctionSupport(viewModel.GetCurentModel(), viewModel.GetUARTVersion(), CommandType.AudioSelect))
		{
			((UIElement)AudioSourceSelectPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)AudioSourceSelectPanel).Visibility = (Visibility)2;
		}
		if (SettingFunctionVisible.CheckFunctionSupport(viewModel.GetCurentModel(), viewModel.GetUARTVersion(), CommandType.HDMICEC))
		{
			((UIElement)HDMICECPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)HDMICECPanel).Visibility = (Visibility)2;
		}
		if (SettingFunctionVisible.CheckFunctionSupport(viewModel.GetCurentModel(), viewModel.GetUARTVersion(), CommandType.PowerLED))
		{
			((UIElement)PowerLEDPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)PowerLEDPanel).Visibility = (Visibility)2;
		}
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MAG251RX:
			if (viewModel.GetUARTVersion() >= 49)
			{
				((UIElement)ECOFriendlyPanel).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)ECOFriendlyPanel).Visibility = (Visibility)2;
			}
			break;
		case MonitorFactory.ModelType.MAG272URDFE16:
			if (viewModel.GetUARTVersion() >= 21)
			{
				((UIElement)ECOFriendlyPanel).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)ECOFriendlyPanel).Visibility = (Visibility)2;
			}
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MPG242RX60N:
			((UIElement)ECOFriendlyPanel).Visibility = (Visibility)0;
			break;
		default:
			((UIElement)ECOFriendlyPanel).Visibility = (Visibility)2;
			break;
		}
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			((UIElement)MysticLightPanel).Visibility = (Visibility)0;
			break;
		default:
			((UIElement)MysticLightPanel).Visibility = (Visibility)2;
			break;
		}
		ReadThemeType();
	}

	private void ReadThemeType()
	{
		string keyValue = string.Empty;
		RegistryUnit.TryGetKeyValue(RegistryUnit.ThemeSettingKeyPath, "Type", out keyValue);
		switch (keyValue)
		{
		default:
			ChangeTheme(ThemeType.GI);
			break;
		case "MPG":
			ChangeTheme(ThemeType.MPG);
			break;
		case "MAG":
			ChangeTheme(ThemeType.MAG);
			break;
		case "MEG":
			ChangeTheme(ThemeType.MEG);
			break;
		}
	}

	private void UpdateAutoLaunchStatus()
	{
		string keyValue = string.Empty;
		RegistryUnit.TryGetKeyValue(RegistryUnit.path, RegistryUnit.autoStartUpKey, out keyValue);
		if (string.IsNullOrEmpty(keyValue))
		{
			((ToggleButton)AutoLaunchCbx).IsChecked = true;
		}
		else if (Convert.ToBoolean(keyValue))
		{
			((ToggleButton)AutoLaunchCbx).IsChecked = true;
		}
		else
		{
			((ToggleButton)AutoLaunchCbx).IsChecked = false;
		}
	}

	private void UpdateProfileItemOrder()
	{
		editor.LoadProfileItemOrder();
		List<int> savedItemOrder = editor.GetSavedItemOrder();
		List<bool> savedItemsCollapse = editor.GetSavedItemsCollapse();
		RemoveEvent();
		for (int i = 0; i < savedItemOrder.Count; i++)
		{
			Grid aI_NavigatorPanel = AI_NavigatorPanel;
			aI_NavigatorPanel = (Grid)(savedItemOrder[i] switch
			{
				0 => AI_NavigatorPanel, 
				1 => GamingFeaturePanel, 
				2 => ImagePanel, 
				3 => PIPPBPPanel, 
				4 => MSIOledCarePanel, 
				5 => RefreshRatePanel, 
				6 => AlarmClockPanel, 
				7 => SystemSettingPanel, 
				_ => null, 
			});
			if (aI_NavigatorPanel != null)
			{
				((ItemsControl)MainView).Items.Remove((object)aI_NavigatorPanel);
				((ItemsControl)MainView).Items.Insert(i, (object)aI_NavigatorPanel);
			}
		}
		for (int j = 0; j < savedItemsCollapse.Count; j++)
		{
			switch (savedItemOrder[j])
			{
			case 0:
				AINTB.IsChecked = savedItemsCollapse[j];
				break;
			case 1:
				GFTB.IsChecked = savedItemsCollapse[j];
				break;
			case 2:
				ImageTB.IsChecked = savedItemsCollapse[j];
				break;
			case 3:
				PIPTB.IsChecked = savedItemsCollapse[j];
				break;
			case 4:
				OLEDTB.IsChecked = savedItemsCollapse[j];
				break;
			case 5:
				FPSTB.IsChecked = savedItemsCollapse[j];
				break;
			case 6:
				GTTB.IsChecked = savedItemsCollapse[j];
				break;
			case 7:
				SSTB.IsChecked = savedItemsCollapse[j];
				break;
			}
		}
		AddEvent();
	}

	private void UpdateUI_MutilLanguage()
	{
		viewModel.ChangeLayoutSettingByMutilLangeage();
	}

	private void UpdateUI_FunctionText()
	{
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG242RX60N:
			((ContentControl)MPRTCbx).Content = "MPRT Sync";
			break;
		default:
			((ContentControl)MPRTCbx).Content = "MPRT";
			break;
		}
	}

	private void UpdateUI_CheckFunction()
	{
		viewModel.CheckGIFunctionVisible();
		switch (viewModel.GetCurentModel())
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
			((UIElement)HDMICECPanel).Visibility = (Visibility)0;
			break;
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			if (viewModel.GetUARTVersion() >= 48)
			{
				((UIElement)HDMICECPanel).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)HDMICECPanel).Visibility = (Visibility)2;
			}
			break;
		default:
			if (GIModelFactory.CheckGISupported(viewModel.GetCurentModel()))
			{
				((UIElement)HDMICECPanel).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)HDMICECPanel).Visibility = (Visibility)2;
			}
			break;
		}
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			((UIElement)MysticLightPanel).Visibility = (Visibility)0;
			break;
		default:
			((UIElement)MysticLightPanel).Visibility = (Visibility)2;
			break;
		}
		if (viewModel.GetCurentModel() == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			((UIElement)BrightnessUniformityPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)BrightnessUniformityPanel).Visibility = (Visibility)2;
		}
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
			((UIElement)LocalDimmingSBXPanel).Visibility = (Visibility)0;
			break;
		default:
			((UIElement)LocalDimmingSBXPanel).Visibility = (Visibility)2;
			break;
		}
		if (viewModel.GetCurentModel() == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			((UIElement)LocalDimmingPanel).Visibility = (Visibility)0;
			viewModel.CurProfile.Image.LocalDimming.Visible = true;
			((UIElement)HaloDimmingPanel).Visibility = (Visibility)0;
			if (viewModel.GetUARTVersion() >= 21)
			{
				((UIElement)LocalDimmingCustomBtn).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)LocalDimmingCustomBtn).Visibility = (Visibility)2;
			}
		}
		else
		{
			((UIElement)LocalDimmingPanel).Visibility = (Visibility)2;
			((UIElement)HaloDimmingPanel).Visibility = (Visibility)2;
			((UIElement)LocalDimmingCustomBtn).Visibility = (Visibility)2;
		}
		MonitorFactory.ModelType curentModel = viewModel.GetCurentModel();
		if ((uint)(curentModel - 129) <= 1u || curentModel == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			((UIElement)AI_DualModeBorder).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)AI_DualModeBorder).Visibility = (Visibility)2;
		}
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG275CQRXF:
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
			((UIElement)GIItemPanel).Visibility = (Visibility)2;
			((UIElement)PBPModePanel).Visibility = (Visibility)0;
			break;
		case MonitorFactory.ModelType.MPG341CQR:
			((UIElement)GIItemPanel).Visibility = (Visibility)0;
			((UIElement)PBPModePanel).Visibility = (Visibility)2;
			break;
		case MonitorFactory.ModelType.MPG27C:
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MAG271V:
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
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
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
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			((UIElement)GIItemPanel).Visibility = (Visibility)2;
			((UIElement)PBPModePanel).Visibility = (Visibility)2;
			break;
		default:
			((UIElement)GIItemPanel).Visibility = (Visibility)0;
			((UIElement)PBPModePanel).Visibility = (Visibility)0;
			break;
		}
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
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
			((UIElement)MPRTPanel).Visibility = (Visibility)2;
			((UIElement)HDCRPanel).Visibility = (Visibility)2;
			break;
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG281URV:
			((UIElement)MPRTPanel).Visibility = (Visibility)2;
			((UIElement)HDCRPanel).Visibility = (Visibility)0;
			break;
		default:
			((UIElement)MPRTPanel).Visibility = (Visibility)0;
			((UIElement)HDCRPanel).Visibility = (Visibility)0;
			break;
		}
		try
		{
			switch (viewModel.GetCurentModel())
			{
			case MonitorFactory.ModelType.MEG342C_QD_OLED:
				((UIElement)MSIOledCarePanel).Visibility = (Visibility)0;
				((UIElement)DetectionsPanel).Visibility = (Visibility)2;
				if (viewModel.IsAdministrator())
				{
					((UIElement)PanelProtectLongTimeBtn).IsEnabled = true;
					((UIElement)PanelProtectShortTimeBtn).IsEnabled = true;
				}
				else
				{
					((UIElement)PanelProtectLongTimeBtn).IsEnabled = false;
					((UIElement)PanelProtectShortTimeBtn).IsEnabled = false;
				}
				((UIElement)ResponseTimePanel).Visibility = (Visibility)2;
				((UIElement)PanelProtectTimeBtnsPanel).Visibility = (Visibility)0;
				((UIElement)PanelProtectBtn).Visibility = (Visibility)2;
				((UIElement)V2DetectionsPanel).Visibility = (Visibility)2;
				break;
			case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
			case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
			case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
			case MonitorFactory.ModelType.MPG322URX_QD_OLED:
			case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				((UIElement)MSIOledCarePanel).Visibility = (Visibility)0;
				((UIElement)DetectionsPanel).Visibility = (Visibility)0;
				if (viewModel.IsAdministrator())
				{
					((UIElement)PanelProtectLongTimeBtn).IsEnabled = true;
					((UIElement)PanelProtectShortTimeBtn).IsEnabled = true;
				}
				else
				{
					((UIElement)PanelProtectLongTimeBtn).IsEnabled = false;
					((UIElement)PanelProtectShortTimeBtn).IsEnabled = false;
				}
				((UIElement)ResponseTimePanel).Visibility = (Visibility)2;
				((UIElement)PanelProtectTimeBtnsPanel).Visibility = (Visibility)2;
				((UIElement)PanelProtectBtn).Visibility = (Visibility)0;
				((UIElement)V2DetectionsPanel).Visibility = (Visibility)2;
				break;
			case MonitorFactory.ModelType.MPG272URX_QD_OLED:
				((UIElement)MSIOledCarePanel).Visibility = (Visibility)0;
				((UIElement)DetectionsPanel).Visibility = (Visibility)0;
				if (viewModel.IsAdministrator())
				{
					((UIElement)PanelProtectLongTimeBtn).IsEnabled = true;
					((UIElement)PanelProtectShortTimeBtn).IsEnabled = true;
				}
				else
				{
					((UIElement)PanelProtectLongTimeBtn).IsEnabled = false;
					((UIElement)PanelProtectShortTimeBtn).IsEnabled = false;
				}
				((UIElement)ResponseTimePanel).Visibility = (Visibility)2;
				((UIElement)PanelProtectTimeBtnsPanel).Visibility = (Visibility)2;
				((UIElement)PanelProtectBtn).Visibility = (Visibility)0;
				((UIElement)V2DetectionsPanel).Visibility = (Visibility)0;
				break;
			default:
				((UIElement)MSIOledCarePanel).Visibility = (Visibility)2;
				((UIElement)DetectionsPanel).Visibility = (Visibility)2;
				((UIElement)ResponseTimePanel).Visibility = (Visibility)0;
				((UIElement)V2DetectionsPanel).Visibility = (Visibility)2;
				break;
			}
		}
		catch
		{
		}
		viewModel.GetCurentModel();
		((UIElement)KVMList).Visibility = (Visibility)0;
		((UIElement)KVMList).IsEnabled = true;
		((UIElement)KVMSettingPanel).Visibility = (Visibility)2;
		((UIElement)KVMCombobox).IsEnabled = false;
		switch (viewModel.GetCurentModel())
		{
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
			((UIElement)AIVisionBorder).Visibility = (Visibility)0;
			break;
		default:
			((UIElement)AIVisionBorder).Visibility = (Visibility)2;
			break;
		}
		switch (viewModel.GetCurentModel())
		{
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
			((UIElement)DSCPanel).Visibility = (Visibility)0;
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			if (viewModel.GetUARTVersion() >= 21)
			{
				((UIElement)DSCPanel).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)DSCPanel).Visibility = (Visibility)2;
			}
			break;
		default:
			((UIElement)DSCPanel).Visibility = (Visibility)2;
			break;
		}
		if (viewModel.GetCurentModel() == MonitorFactory.ModelType.MPG242RX60N)
		{
			((UIElement)ColorSettingPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)ColorSettingPanel).Visibility = (Visibility)2;
		}
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG271CQP:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			((UIElement)ZeroLatencyPanel).Visibility = (Visibility)0;
			break;
		default:
			((UIElement)ZeroLatencyPanel).Visibility = (Visibility)2;
			break;
		}
		if (viewModel.CheckGIFunctionVisible(CommandType.TypeCPDCharge))
		{
			((UIElement)TypeCPDChargePanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)TypeCPDChargePanel).Visibility = (Visibility)2;
		}
		if (viewModel.CheckGIFunctionVisible(CommandType.HDMI2_1))
		{
			((UIElement)HDMIPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)HDMIPanel).Visibility = (Visibility)2;
		}
		if (viewModel.CheckGIFunctionVisible(CommandType.DisplayHDR))
		{
			((UIElement)DisplayHDRPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)DisplayHDRPanel).Visibility = (Visibility)2;
		}
		UpdatePIPPBPLayout();
	}

	private void UpdatePIPPBPLayout()
	{
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG27C:
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271R:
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
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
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
			((UIElement)PIPPBPPanel).Visibility = (Visibility)2;
			break;
		default:
			((UIElement)PIPPBPPanel).Visibility = (Visibility)0;
			break;
		}
	}

	private void UpdateResizeLayout()
	{
		try
		{
			switch (viewModel.GetCurentModel())
			{
			case MonitorFactory.ModelType.MEG342C_QD_OLED:
				if (MSIOLEDCareContext.ColumnDefinitions.Count > 2)
				{
					MSIOLEDCareContext.ColumnDefinitions.RemoveAt(2);
				}
				if (MSIOLEDCareContext.ColumnDefinitions.Count > 2)
				{
					MSIOLEDCareContext.ColumnDefinitions.RemoveAt(2);
				}
				if (MSIOLEDCareContext.RowDefinitions.Count > 2)
				{
					MSIOLEDCareContext.RowDefinitions.RemoveAt(2);
				}
				if (MSIOLEDCareContext.RowDefinitions.Count > 2)
				{
					MSIOLEDCareContext.RowDefinitions.RemoveAt(2);
				}
				break;
			case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
			case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
			case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
			case MonitorFactory.ModelType.MPG322URX_QD_OLED:
			case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				if (MSIOLEDCareContext.ColumnDefinitions.Count > 3)
				{
					MSIOLEDCareContext.ColumnDefinitions.RemoveAt(3);
				}
				if (MSIOLEDCareContext.RowDefinitions.Count > 3)
				{
					MSIOLEDCareContext.RowDefinitions.RemoveAt(3);
				}
				break;
			}
		}
		catch
		{
		}
		try
		{
			switch (viewModel.GetCurentModel())
			{
			case MonitorFactory.ModelType.MPG27C:
			case MonitorFactory.ModelType.MPG27CQ:
			case MonitorFactory.ModelType.MAG241C:
			case MonitorFactory.ModelType.MAG271C:
			case MonitorFactory.ModelType.MAG241CR:
			case MonitorFactory.ModelType.MAG271CR:
			case MonitorFactory.ModelType.MAG271CQR:
			case MonitorFactory.ModelType.MPG27CQ2:
			case MonitorFactory.ModelType.MAG321CQR:
			case MonitorFactory.ModelType.MAG321CURV:
			case MonitorFactory.ModelType.MAG271R:
			case MonitorFactory.ModelType.MAG322CQRV:
			case MonitorFactory.ModelType.MPG341CQR:
			case MonitorFactory.ModelType.MAG271V:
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
				if (AINContext.ColumnDefinitions.Count > 2)
				{
					AINContext.ColumnDefinitions.RemoveAt(2);
				}
				if (AINContext.RowDefinitions.Count > 2)
				{
					AINContext.RowDefinitions.RemoveAt(2);
				}
				if (AINContext.ColumnDefinitions.Count > 1)
				{
					AINContext.ColumnDefinitions.RemoveAt(1);
				}
				if (AINContext.RowDefinitions.Count > 1)
				{
					AINContext.RowDefinitions.RemoveAt(1);
				}
				break;
			default:
				Grid.SetColumn((UIElement)(object)AINFunction, 1);
				if (AINContext.ColumnDefinitions.Count > 2)
				{
					AINContext.ColumnDefinitions.RemoveAt(2);
				}
				if (AINContext.RowDefinitions.Count > 2)
				{
					AINContext.RowDefinitions.RemoveAt(2);
				}
				break;
			case MonitorFactory.ModelType.MAG322URDFE16:
			case MonitorFactory.ModelType.MAG272URDFE16:
			case MonitorFactory.ModelType.MPG274URDFWE16M:
				break;
			}
		}
		catch
		{
		}
		try
		{
			switch (viewModel.GetCurentModel())
			{
			case MonitorFactory.ModelType.MPG273CQR:
			case MonitorFactory.ModelType.MPG323CQR:
			case MonitorFactory.ModelType.MAG273CQR:
			case MonitorFactory.ModelType.MPG343CQR:
			case MonitorFactory.ModelType.MAG324CP:
			case MonitorFactory.ModelType.MAG321QR:
			case MonitorFactory.ModelType.MAG274CP:
			case MonitorFactory.ModelType.MAG281URV:
			case MonitorFactory.ModelType.MPG273CQR_QD:
			case MonitorFactory.ModelType.MAG321QR_QD:
			case MonitorFactory.ModelType.MAG325CQRF_QD:
			case MonitorFactory.ModelType.MAG275CQRF_QD:
			case MonitorFactory.ModelType.MAG274QRF_QD_E2:
			case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
			case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			case MonitorFactory.ModelType.MAG322URDFE16:
			case MonitorFactory.ModelType.MAG272URDFE16:
				if (viewModel.CheckGIFunctionVisible(CommandType.KVM) && !viewModel.CheckGIFunctionVisible(CommandType.OptixScope))
				{
					Grid.SetColumn((UIElement)(object)KVMPanel, 0);
				}
				if (GFContext.ColumnDefinitions.Count > 0)
				{
					GFContext.ColumnDefinitions.RemoveAt(0);
				}
				if (GFContext.RowDefinitions.Count > 0)
				{
					GFContext.RowDefinitions.RemoveAt(0);
				}
				return;
			case MonitorFactory.ModelType.MAG401QR:
				if (viewModel.GetUARTVersion() >= 52)
				{
					if (viewModel.CheckGIFunctionVisible(CommandType.KVM) && !viewModel.CheckGIFunctionVisible(CommandType.OptixScope))
					{
						Grid.SetColumn((UIElement)(object)KVMPanel, 0);
					}
					if (GFContext.ColumnDefinitions.Count > 0)
					{
						GFContext.ColumnDefinitions.RemoveAt(0);
					}
					if (GFContext.RowDefinitions.Count > 0)
					{
						GFContext.RowDefinitions.RemoveAt(0);
					}
				}
				return;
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
			case MonitorFactory.ModelType.MPG274URDFWE16M:
			case MonitorFactory.ModelType.MPG242RX60N:
				return;
			}
			if (GFContext.ColumnDefinitions.Count > 0)
			{
				GFContext.ColumnDefinitions.RemoveAt(0);
			}
			if (GFContext.RowDefinitions.Count > 0)
			{
				GFContext.RowDefinitions.RemoveAt(0);
			}
			if (GFContext.ColumnDefinitions.Count > 0)
			{
				GFContext.ColumnDefinitions.RemoveAt(0);
			}
			if (GFContext.RowDefinitions.Count > 0)
			{
				GFContext.RowDefinitions.RemoveAt(0);
			}
		}
		catch
		{
		}
	}

	private void UpdateUI_Mode()
	{
		PopupClose();
		viewModel.UpdateIconPos();
		viewModel.CheckProfileData();
		settingStatus = SettingStatus.Running;
		UpdateUI_Crosshair();
		settingStatus = SettingStatus.Idle;
		UpdateUI_GameTimer();
		UpdateUI_PIPPBP();
		UpdateUI_CheckFunction();
	}

	private void UpdateModeRbtnStatus(int HDRValue)
	{
		if (!viewModel.CheckModelHasHDRGrayOutMode())
		{
			return;
		}
		if (HDRValue == 1)
		{
			switch (viewModel.GetCurentModel())
			{
			case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
			case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
			case MonitorFactory.ModelType.MPG322URX_QD_OLED:
			case MonitorFactory.ModelType.MPG272URX_QD_OLED:
			case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			case MonitorFactory.ModelType.MPG274URDFWE16M:
				viewModel.SRGBBtnEnabled = false;
				viewModel.AdobeRGBBtnEnabled = false;
				viewModel.DisplayP3BtnEnabled = false;
				Console.WriteLine("HDR Disable++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
				break;
			case MonitorFactory.ModelType.MPG325CQRXF:
			case MonitorFactory.ModelType.MAG272URDFE16:
			case MonitorFactory.ModelType.MPG346CQRFX24:
			case MonitorFactory.ModelType.MPG242RX60N:
				viewModel.SRGBBtnEnabled = false;
				break;
			case MonitorFactory.ModelType.MAG322URDFE16:
				viewModel.SRGBBtnEnabled = false;
				viewModel.DisplayP3BtnEnabled = false;
				break;
			case (MonitorFactory.ModelType)112:
			case (MonitorFactory.ModelType)113:
			case MonitorFactory.ModelType.MPG275CQRXF:
			case (MonitorFactory.ModelType)116:
			case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
			case MonitorFactory.ModelType.MPG345CQR_QD:
			case (MonitorFactory.ModelType)121:
			case (MonitorFactory.ModelType)122:
			case (MonitorFactory.ModelType)133:
				break;
			}
		}
		else
		{
			viewModel.SRGBBtnEnabled = true;
			viewModel.AdobeRGBBtnEnabled = true;
			viewModel.DisplayP3BtnEnabled = true;
			Console.WriteLine("++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++HDR Enable");
		}
	}

	private void UpdateModeRbtns()
	{
		string keyValue = string.Empty;
		RegistryUnit.TryGetKeyValue(RegistryUnit.path, RegistryUnit.standardModeKey, out keyValue);
		if (!string.IsNullOrEmpty(keyValue))
		{
			try
			{
				lastMode = (PageFactory.ModeType)Convert.ToInt32(keyValue);
			}
			catch
			{
			}
			ChangeMode(lastMode);
		}
		UpdateModeRbtn(viewModel.ConvertModeTypeToValue(viewModel.CurProfile.Type));
	}

	private void UpdateUI_Crosshair()
	{
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG27C:
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MAG271V:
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
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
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
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			((UIElement)SmartCrosshairColorPanel).Visibility = (Visibility)2;
			break;
		default:
			((UIElement)SmartCrosshairColorPanel).Visibility = (Visibility)0;
			break;
		}
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG27C:
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MAG271V:
		case MonitorFactory.ModelType.MAG271CQP:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			viewModel.CrosshairPositionVisible = false;
			break;
		}
	}

	private void UpdateUI_GameTimer()
	{
		int num = viewModel.CurProfile.Gaming.GameTimerSelectedIndex - 1;
		if (num < 0 || num > ((CollectionView)((ItemsControl)GameTimerRbtnList).Items).Count)
		{
			num = 0;
		}
		((Selector)GameTimerRbtnList).SelectedIndex = num;
	}

	private void UpdateUI_PIPPBP()
	{
		int num = viewModel.CheckPIPPBPEnabled();
		if (viewModel.GetCurentModel() == MonitorFactory.ModelType.MPG341CQR)
		{
			switch (num)
			{
			case 3:
				((ToggleButton)PBP3).IsChecked = true;
				break;
			case 4:
				((ToggleButton)PBP4).IsChecked = true;
				break;
			default:
				((ToggleButton)PBP2).IsChecked = true;
				break;
			}
		}
		viewModel.OnSetPBPMode(num);
	}

	private void ChangeMode(PageFactory.ModeType modeNumber)
	{
		SwitchCurrentProfile(modeNumber);
		viewModel.SyncFreeSyncStatus();
	}

	private void UpdateModeRbtn(int index)
	{
		PageFactory.ModeType mode = (PageFactory.ModeType)index;
		ModeInfo modeInfo = viewModel.MonitorModeList.Find((ModeInfo i) => i.Type == mode);
		if (modeInfo != null)
		{
			((Selector)ModeCombobox).SelectedItem = modeInfo;
			return;
		}
		for (int num = 0; num < viewModel.MonitorModeList.Count; num++)
		{
			if (viewModel.MonitorModeList[num].Type == mode)
			{
				((Selector)ModeCombobox).SelectedIndex = num;
				break;
			}
		}
	}

	private void ChangeProfile()
	{
		CMDs cMDs = new CMDs();
		cMDs = viewModel.GetModeSetting();
		viewModel.ChangeCMD(cMDs, PageCtrlViewModel.ChangeCmdType.Profile);
		viewModel.CheckFreeSyncStatus();
		viewModel.SetCurrentProfileName();
	}

	private void OnProfileChanged()
	{
		UpdateModeProfiles();
		if (this.OnChangeProfile != null)
		{
			this.OnChangeProfile(null, null);
		}
	}

	private void UpdateModeProfiles()
	{
		editor.UpdataStandardProfile(ModeProfiles);
		editor.UpdateIconPosData(viewModel.GetCurentModel(), viewModel.OnSaveIconPos());
	}

	private void SwitchCurrentProfile(PageFactory.ModeType modeType)
	{
		ModeProfiles.Find((ProfileInfo p) => p.Type == viewModel.CurProfile.Type);
		_ = viewModel.CurProfile;
		ProfileInfo profileInfo = ModeProfiles.Find((ProfileInfo p) => p.Type == modeType);
		if (profileInfo == null)
		{
			profileInfo = ModeProfiles.Find((ProfileInfo p) => p.Type == PageFactory.ModeType.User);
		}
		viewModel.CurProfile = profileInfo;
	}

	private void SyncLoadMode(List<BaseCmd> cmds)
	{
		foreach (BaseCmd cmd in cmds)
		{
			if (cmd.CmdType == CommandType.CurMode)
			{
				lastMode = viewModel.ConvertCmdToModeType(cmd.CmdByte);
			}
		}
		SwitchCurrentProfile(lastMode);
	}

	private void ReceiveRemoteCmd(int Cmd, int value)
	{
		switch (Cmd)
		{
		case 69:
			RestoreDefault_Remote();
			return;
		default:
			if (lastMode == PageFactory.ModeType.User)
			{
				RemoteFunction(Cmd, value, (CommandType)Cmd);
				return;
			}
			break;
		case 50:
			break;
		}
		if (Cmd == 50)
		{
			if (value != (int)lastMode)
			{
				Console.WriteLine("ChangeMode_Remote(value)");
				ChangeMode_Remote(value);
			}
			else
			{
				viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckProfileDone, CommandType.None, "");
			}
		}
		else
		{
			ChangeMode_Remote(0);
			viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckProfileDone, CommandType.None, "");
		}
	}

	private void RemoteFunction(int Cmd, int value, CommandType type)
	{
		switch (type)
		{
		case CommandType.GameTimer:
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				if (value > 0)
				{
					((Selector)GameTimerRbtnList).SelectedIndex = value - 1;
					viewModel.SetSelectedGameTimer(((Selector)GameTimerRbtnList).SelectedIndex + 1);
				}
			});
			viewModel.ChangeProfileValue(type, value);
			SyncAlarmClockStatus();
			break;
		case CommandType.Crosshair:
			if (value == 0)
			{
				RemoteChangeValue((int)type, value);
			}
			else
			{
				viewModel.CurProfile.Gaming.Crosshair.CmdValue = value;
				viewModel.StartCrosshair();
			}
			viewModel.SetScreenAssistanceStatus(value);
			break;
		case CommandType.FPSCounter:
			viewModel.RefreshRatePositionIsOpen = false;
			RemoteChangeValue(Cmd, value);
			break;
		case CommandType.BlackEqualizer:
		case CommandType.ResponseTime:
		case CommandType.HDCR:
		case CommandType.ScreenSize:
		case CommandType.EyeCare:
		case CommandType.ImageAntiBlur:
		case CommandType.ContrastEnhance:
		case CommandType.Brightness:
		case CommandType.Contrast:
		case CommandType.Sharpness:
		case CommandType.ColorTemperature:
		case CommandType.Nightvision:
			RemoteChangeValue(Cmd, value);
			break;
		case CommandType.AdaptiveSync:
			viewModel.RemoteSendFreeSync();
			if (this.OnFreeSyncChange != null)
			{
				this.OnFreeSyncChange(true, null);
			}
			break;
		case CommandType.PIPPBPOff:
			StartPIPPBP_Remote(Cmd, value);
			break;
		}
	}

	private void ChangeMode_Remote(int value)
	{
		_ = value;
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			if (this.OnApplySetting != null)
			{
				this.OnApplySetting(null, null);
			}
			lastMode = (PageFactory.ModeType)value;
			string path = RegistryUnit.path;
			string standardModeKey = RegistryUnit.standardModeKey;
			int num = (int)lastMode;
			RegistryUnit.SetKeyValue(path, standardModeKey, num.ToString());
			RemoveEvent();
			SwitchCurrentProfile(lastMode);
			UpdateModeRbtn(viewModel.ConvertModeTypeToValue(lastMode));
			UpdateUI_Mode();
			viewModel.UpdateProfile();
			RemoteChangeProfile();
		});
	}

	private void StartPIPPBP_Remote(int Cmd, int value)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue = value;
		if (value == 0)
		{
			viewModel.ClosePIPPBP();
			return;
		}
		if (viewModel.GetCurentModel() == MonitorFactory.ModelType.MPG341CQR)
		{
			viewModel.StartPBPX4();
		}
		else
		{
			viewModel.StartPIPPBP();
		}
		RemoveEvent();
		SyncModePIPPBPStatus();
		viewModel.UpdateBehavior(viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdType, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
		AddEvent();
	}

	private void RestoreDefault_Remote()
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			if (this.OnApplySetting != null)
			{
				this.OnApplySetting(null, null);
			}
			RemoveEvent();
			lastMode = PageFactory.ModeType.User;
			string path = RegistryUnit.path;
			string standardModeKey = RegistryUnit.standardModeKey;
			int num = (int)lastMode;
			RegistryUnit.SetKeyValue(path, standardModeKey, num.ToString());
			if (viewModel.CurProfile.Type != PageFactory.ModeType.User)
			{
				SwitchCurrentProfile(lastMode);
			}
			viewModel.RestoreDefault();
			SaveProfileToStandardProfiles(viewModel.CurProfile);
			GetPIPPBPStatus();
			SyncAlarmClockStatus();
			SetSyncKVMValue();
			SetSyncDPOverClocking();
			SetSyncOptixScope();
			SetSyncCrosshairPos();
			UpdateModeRbtn(viewModel.ConvertModeTypeToValue(lastMode));
			UpdateUI_Mode();
			viewModel.UpdateProfile();
			RemoteChangeProfile();
		});
	}

	private void SaveProfileToStandardProfiles(ProfileInfo profile)
	{
		for (int i = 0; i < ModeProfiles.Count; i++)
		{
			if (profile.Type == ModeProfiles[i].Type)
			{
				ModeProfiles[i] = profile;
				break;
			}
		}
	}

	private void RemoteChangeProfile()
	{
		CMDs cMDs = new CMDs();
		cMDs = viewModel.GetModeSetting();
		viewModel.ChangeRemoteCMD(cMDs, PageCtrlViewModel.ChangeCmdType.Profile);
		viewModel.RemoteCheckFreeSyncStatus();
		viewModel.SetCurrentProfileName();
	}

	private void RemoteChangeValue(int type, int value)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.OnPopupCtrlCommandSending = true;
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(new BaseCmd
		{
			CmdType = (CommandType)type,
			CmdValue = value
		});
		viewModel.ChangeRemoteCMD(cMDs, PageCtrlViewModel.ChangeCmdType.Value);
		viewModel.RemoteCheckFreeSyncStatus();
	}

	private void ChangeValue(int type, int value)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		CMDs cMDs = new CMDs();
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			if (type == 6 || type == 11 || type == 14)
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = (CommandType)type,
					CmdValue = value,
					DelayTime = 2000
				});
			}
			else
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = (CommandType)type,
					CmdValue = value
				});
			}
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
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			if (type == 142)
			{
				if (pbpmodecustomizeLastDisplayTime.HasValue)
				{
					DateTime now = DateTime.Now;
					DateTime? dateTime = pbpmodecustomizeLastDisplayTime;
					if ((now - dateTime).Value.TotalMilliseconds >= 5000.0)
					{
						List<BaseCmd> list = new List<BaseCmd>();
						viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 1;
						list.Add(viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment);
						list.Add(new BaseCmd
						{
							CmdType = (CommandType)type,
							CmdValue = value
						});
						cMDs.SetCMDs(list);
						pbpmodecustomizeLastDisplayTime = DateTime.Now;
					}
					else
					{
						cMDs.SetCMDs(new BaseCmd
						{
							CmdType = (CommandType)type,
							CmdValue = value
						});
						pbpmodecustomizeLastDisplayTime = DateTime.Now;
					}
				}
			}
			else
			{
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = (CommandType)type,
					CmdValue = value
				});
			}
			break;
		default:
			cMDs.SetCMDs(new BaseCmd
			{
				CmdType = (CommandType)type,
				CmdValue = value
			});
			break;
		}
		if (type == 108)
		{
			RemoveEvent();
			List<BaseCmd> list2 = new List<BaseCmd>();
			viewModel.CurProfile.Global.AutoBrightnessControl.CmdValue = 2;
			list2.Add(viewModel.CurProfile.Global.AutoBrightnessControl);
			list2.Add(viewModel.CurProfile.Global.AutoBrightnessCustom);
			cMDs.SetCMDs(list2);
			AddEvent();
		}
		viewModel.ChangeCMD(cMDs, PageCtrlViewModel.ChangeCmdType.Value);
		viewModel.CheckFreeSyncStatus();
	}

	private void SyncModePIPPBPStatus()
	{
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.PIPPBP.AudioSwitch.Enabled = viewModel.CurProfile.PIPPBP.AudioSwitch.Enabled;
			modeProfile.PIPPBP.DisplaySwitch.Enabled = viewModel.CurProfile.PIPPBP.DisplaySwitch.Enabled;
			modeProfile.PIPPBP.PIPPBPOff.CmdValue = viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue;
			modeProfile.PIPPBP.PIPSource.CmdValue = viewModel.CurProfile.PIPPBP.PIPSource.CmdValue;
			modeProfile.PIPPBP.PBPSource.CmdValue = viewModel.CurProfile.PIPPBP.PBPSource.CmdValue;
			modeProfile.PIPPBP.PIPSize.CmdValue = viewModel.CurProfile.PIPPBP.PIPSize.CmdValue;
			modeProfile.PIPPBP.PIPLoc.CmdValue = viewModel.CurProfile.PIPPBP.PIPLoc.CmdValue;
			modeProfile.PIPPBP.P1Source.CmdValue = viewModel.CurProfile.PIPPBP.P1Source.CmdValue;
			modeProfile.PIPPBP.P2Source.CmdValue = viewModel.CurProfile.PIPPBP.P2Source.CmdValue;
			modeProfile.PIPPBP.P3Source.CmdValue = viewModel.CurProfile.PIPPBP.P3Source.CmdValue;
			modeProfile.PIPPBP.P4Source.CmdValue = viewModel.CurProfile.PIPPBP.P4Source.CmdValue;
			modeProfile.PIPPBP.PBPMode.CmdValue = viewModel.CurProfile.PIPPBP.PBPMode.CmdValue;
			modeProfile.PIPPBP.PIPPX = viewModel.CurProfile.PIPPBP.PIPPX;
			modeProfile.PIPPBP.PIPPY = viewModel.CurProfile.PIPPBP.PIPPY;
			modeProfile.PIPPBP.PBPSource1.CmdValue = viewModel.CurProfile.PIPPBP.PBPSource1.CmdValue;
			modeProfile.PIPPBP.PBPSource2.CmdValue = viewModel.CurProfile.PIPPBP.PBPSource2.CmdValue;
		}
		viewModel.SyncPIPPBPStatus();
		viewModel.SyncPIPPosValue();
	}

	private void GetPIPPBPStatus()
	{
		viewModel.GetPIPPBPStatus();
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.PIPPBP.AudioSwitch.Enabled = viewModel.CurProfile.PIPPBP.AudioSwitch.Enabled;
			modeProfile.PIPPBP.DisplaySwitch.Enabled = viewModel.CurProfile.PIPPBP.DisplaySwitch.Enabled;
			modeProfile.PIPPBP.PIPPBPOff.CmdValue = viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue;
			modeProfile.PIPPBP.PIPSource.CmdValue = viewModel.CurProfile.PIPPBP.PIPSource.CmdValue;
			modeProfile.PIPPBP.PBPSource.CmdValue = viewModel.CurProfile.PIPPBP.PBPSource.CmdValue;
			modeProfile.PIPPBP.PIPSize.CmdValue = viewModel.CurProfile.PIPPBP.PIPSize.CmdValue;
			modeProfile.PIPPBP.PIPLoc.CmdValue = viewModel.CurProfile.PIPPBP.PIPLoc.CmdValue;
			modeProfile.PIPPBP.P1Source.CmdValue = viewModel.CurProfile.PIPPBP.P1Source.CmdValue;
			modeProfile.PIPPBP.P2Source.CmdValue = viewModel.CurProfile.PIPPBP.P2Source.CmdValue;
			modeProfile.PIPPBP.P3Source.CmdValue = viewModel.CurProfile.PIPPBP.P3Source.CmdValue;
			modeProfile.PIPPBP.P4Source.CmdValue = viewModel.CurProfile.PIPPBP.P4Source.CmdValue;
			modeProfile.PIPPBP.PBPMode.CmdValue = viewModel.CurProfile.PIPPBP.PBPMode.CmdValue;
			modeProfile.PIPPBP.PIPPX = viewModel.CurProfile.PIPPBP.PIPPX;
			modeProfile.PIPPBP.PIPPY = viewModel.CurProfile.PIPPBP.PIPPY;
			modeProfile.PIPPBP.PBPSource1.CmdValue = viewModel.CurProfile.PIPPBP.PBPSource1.CmdValue;
			modeProfile.PIPPBP.PBPSource2.CmdValue = viewModel.CurProfile.PIPPBP.PBPSource2.CmdValue;
		}
	}

	private void CustomBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void ModeRadioButton_Click(object sender, RoutedEventArgs e)
	{
		lock (ModeRbtnLock)
		{
			RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
			PageFactory.ModeType modeType = viewModel.ConvertTagValueToModeType(Convert.ToInt32(((FrameworkElement)val).Tag.ToString()));
			if (modeType != lastMode)
			{
				lastMode = modeType;
				string path = RegistryUnit.path;
				string standardModeKey = RegistryUnit.standardModeKey;
				int num = (int)lastMode;
				RegistryUnit.SetKeyValue(path, standardModeKey, num.ToString());
				viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerProfileChanged, CommandType.None, "");
				if (this.OnApplySetting != null)
				{
					this.OnApplySetting(null, null);
				}
				RemoveEvent();
				settingStatus = SettingStatus.Running;
				ChangeMode(modeType);
				GetPIPPBPStatus();
				viewModel.SyncPIPPosValue();
				viewModel.GettingSyncAlarmClock();
				viewModel.GettingSyncKVM();
				viewModel.GettingSyncDPOverClocking();
				viewModel.GettingSyncOptixScope();
				viewModel.GetCrosshairPos();
				UpdateUI_Mode();
				viewModel.UpdateProfile();
				ChangeProfile();
				settingStatus = SettingStatus.Idle;
			}
		}
	}

	private void CrosshairStartBtn_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		if (((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked == true)
		{
			viewModel.StartCrosshair();
		}
		else
		{
			viewModel.SendCMD(CommandType.CrosshairEnable, 0);
		}
	}

	private void SwitchCbx_Click(object sender, RoutedEventArgs e)
	{
		CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		int value = Convert.ToInt32(((ToggleButton)val).IsChecked);
		viewModel.ChangePreCMD(type, Convert.ToInt32(!((ToggleButton)val).IsChecked));
		ChangeValue(type, value);
	}

	private void Slider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is Slider) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = (int)((RangeBase)obj).Value;
		ChangeValue(type, value);
		viewModel.OnPopupCtrlCommandSending = true;
		OnProfileChanged();
	}

	private void Slider_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is Slider) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = Convert.ToInt32(((RangeBase)obj).Value);
		viewModel.ChangePreCMD(type, value);
	}

	private void Slider_PreviewKeyUp(object sender, KeyEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		Slider val = (Slider)((sender is Slider) ? sender : null);
		if ((int)e.Key == 23 || (int)e.Key == 25 || (int)e.Key == 24 || (int)e.Key == 26 || (int)e.Key == 19 || (int)e.Key == 20)
		{
			int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
			int value = (int)((RangeBase)val).Value;
			ChangeValue(type, value);
			viewModel.OnPopupCtrlCommandSending = true;
			OnProfileChanged();
		}
	}

	private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		Console.WriteLine("ComboBox_SelectionChanged:" + type);
		ChangeValue(type, selectedIndex);
	}

	private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object obj = ((sender is ListView) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		ChangeValue(type, selectedIndex);
	}

	private void Location_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object obj = ((sender is ListView) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.SetLocPosition((CommandType)type, selectedIndex);
	}

	private void AlarmClockLocation_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object obj = ((sender is ListView) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		if (viewModel.CurProfile.Gaming.GameTimerEnabled == 0)
		{
			SyncAlarmClockStatus();
			return;
		}
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		SyncAlarmClockStatus();
		viewModel.SetLocPosition((CommandType)type, selectedIndex);
	}

	private void RefreshRateLocSwitch_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		int value = Convert.ToInt32(((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked);
		viewModel.SetFPSCounter(Convert.ToBoolean(value));
	}

	private void AlarmClockSwitch_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		if (Convert.ToBoolean(Convert.ToInt32(((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked)))
		{
			viewModel.StartGameTimer();
		}
		else
		{
			viewModel.CloseGameTimer();
		}
		SyncAlarmClockStatus();
	}

	private void GameTimerRbtnList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ListView val = (ListView)((sender is ListView) ? sender : null);
		viewModel.SetSelectedGameTimer(((Selector)val).SelectedIndex + 1);
		if (((ToggleButton)AlarmClockSwitch).IsChecked == true)
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.StartGameTimer();
		}
		SyncAlarmClockStatus();
	}

	private void GameTimer_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is ComboBox) ? sender : null)).Tag.ToString());
		RemoveEvent();
		viewModel.SetGameTimer(num);
		viewModel.CheckMinizeAlarmClock();
		if (((ToggleButton)AlarmClockSwitch).IsChecked == true)
		{
			viewModel.SetSelectedGameTimer(num);
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.StartGameTimer();
			((Selector)GameTimerRbtnList).SelectedIndex = num - 1;
			preSelectAlarmClockIndex = num - 1;
		}
		SyncAlarmClockStatus();
		AddEvent();
	}

	private void AlarmClockSelection(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (preSelectAlarmClockIndex == num - 1)
		{
			return;
		}
		preSelectAlarmClockIndex = num - 1;
		viewModel.SetSelectedGameTimer(num);
		if (((ToggleButton)AlarmClockSwitch).IsChecked == true)
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.StartGameTimer();
		}
		SyncAlarmClockStatus();
	}

	private void CrosshairVPanel_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (settingStatus != SettingStatus.Running)
		{
			viewModel.StopCrosshair();
		}
	}

	private void Crosshair_Checked(object sender, MouseButtonEventArgs e)
	{
		if (settingStatus != SettingStatus.Running && ((ToggleButton)((sender is RadioButton) ? sender : null)).IsChecked != true)
		{
			viewModel.StopCrosshair();
		}
	}

	private void OptixScopeSwitch_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.ChangeOptixScopeStatus();
	}

	private void OptixScopeSize_SelectionChanged(int index)
	{
		if (viewModel.CheckOptixScopeSizeChange(index))
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.ChangeOptixScopeSize();
		}
	}

	private void OptixScopeRatio_SelectionChanged(int index)
	{
		if (viewModel.CheckOptixScopeRatioChange(index))
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.ChangeOptixScopeRatio();
		}
	}

	private void ScreenAssistancePosResetButton_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.ResetScreenAssistancePos();
		SetSyncCrosshairPos();
		OnProfileChanged();
	}

	private void PositionXText_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object tag = ((FrameworkElement)((sender is Grid) ? sender : null)).Tag;
		TextBox val = (TextBox)((tag is TextBox) ? tag : null);
		val.Text = viewModel.GetFunctionPosX((CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
		((UIElement)val).Visibility = (Visibility)0;
		((UIElement)val).Focus();
		((TextBoxBase)val).SelectAll();
		Console.WriteLine("PositionXText_PreviewMouseLeftButtonDown");
	}

	private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		if (e.Text.Any((char c) => !char.IsDigit(c)))
		{
			((RoutedEventArgs)e).Handled = true;
		}
	}

	private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 18)
		{
			((RoutedEventArgs)e).Handled = true;
		}
	}

	private void TextBoxX_TextChanged(object sender, TextChangedEventArgs e)
	{
		TextBox val = (TextBox)((sender is TextBox) ? sender : null);
		Console.WriteLine("TextBox:" + val.Text);
		if (val.Text.Any((char c) => !char.IsDigit(c)) || val.Text.Length == 0 || Convert.ToInt32(val.Text) < 0)
		{
			val.Text = "0";
		}
		else
		{
			if (viewModel == null)
			{
				return;
			}
			switch ((CommandType)Convert.ToInt32(((FrameworkElement)val).Tag))
			{
			case CommandType.ScreenAssistancePosition:
				if (Convert.ToInt32(val.Text) > viewModel.ScreenAssistancePosXMax)
				{
					val.Text = viewModel.ScreenAssistancePosXMax.ToString();
				}
				break;
			case CommandType.AlarmClockCustomPosition:
				if (Convert.ToInt32(val.Text) > viewModel.AlarmClockPosXMax)
				{
					val.Text = viewModel.AlarmClockPosXMax.ToString();
				}
				break;
			case CommandType.RefreshRateCustomPosition:
				if (Convert.ToInt32(val.Text) > viewModel.RefreshRatePosXMax)
				{
					val.Text = viewModel.RefreshRatePosXMax.ToString();
				}
				break;
			case CommandType.PIPCustomPosition:
				if (Convert.ToInt32(val.Text) > viewModel.PIPPosXMax)
				{
					val.Text = viewModel.PIPPosXMax.ToString();
				}
				break;
			}
		}
	}

	private void PositionXTbox_LostFocus(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is TextBox) ? sender : null);
		Console.WriteLine("PositionXTbox_LostFocus");
		((UIElement)obj).Visibility = (Visibility)2;
	}

	private void PositionYText_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object tag = ((FrameworkElement)((sender is Grid) ? sender : null)).Tag;
		TextBox val = (TextBox)((tag is TextBox) ? tag : null);
		val.Text = viewModel.GetFunctionPosY((CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
		((UIElement)val).Visibility = (Visibility)0;
		((UIElement)val).Focus();
		((TextBoxBase)val).SelectAll();
		Console.WriteLine("PositionYText_PreviewMouseLeftButtonDown");
	}

	private void TextBoxY_TextChanged(object sender, TextChangedEventArgs e)
	{
		TextBox val = (TextBox)((sender is TextBox) ? sender : null);
		Console.WriteLine("TextBox:" + val.Text);
		if (val.Text.Any((char c) => !char.IsDigit(c)) || val.Text.Length == 0 || Convert.ToInt32(val.Text) < 0)
		{
			val.Text = "0";
		}
		else
		{
			if (viewModel == null)
			{
				return;
			}
			switch ((CommandType)Convert.ToInt32(((FrameworkElement)val).Tag))
			{
			case CommandType.ScreenAssistancePosition:
				if (Convert.ToInt32(val.Text) > viewModel.ScreenAssistancePosYMax)
				{
					val.Text = viewModel.ScreenAssistancePosYMax.ToString();
				}
				break;
			case CommandType.AlarmClockCustomPosition:
				if (Convert.ToInt32(val.Text) > viewModel.AlarmClockPosYMax)
				{
					val.Text = viewModel.AlarmClockPosYMax.ToString();
				}
				break;
			case CommandType.RefreshRateCustomPosition:
				if (Convert.ToInt32(val.Text) > viewModel.RefreshRatePosYMax)
				{
					val.Text = viewModel.RefreshRatePosYMax.ToString();
				}
				break;
			case CommandType.PIPCustomPosition:
				if (Convert.ToInt32(val.Text) > viewModel.PIPPosYMax)
				{
					val.Text = viewModel.PIPPosYMax.ToString();
				}
				break;
			}
		}
	}

	private void PositionYTbox_LostFocus(object sender, RoutedEventArgs e)
	{
		((UIElement)((sender is TextBox) ? sender : null)).Visibility = (Visibility)2;
	}

	private void SavePositionX_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object tag = ((FrameworkElement)((sender is Button) ? sender : null)).Tag;
		TextBox val = (TextBox)((tag is TextBox) ? tag : null);
		CommandType commandType = (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag);
		viewModel.SavePositionX(Convert.ToInt32(val.Text), commandType);
		switch (commandType)
		{
		case CommandType.ScreenAssistancePosition:
			SetSyncCrosshairPos();
			break;
		case CommandType.AlarmClockCustomPosition:
			if (viewModel.CurProfile.Gaming.GameTimerEnabled == 0)
			{
				SyncAlarmClockStatus();
				return;
			}
			SyncAlarmClockStatus();
			break;
		}
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.SendPositionCMD(commandType);
		if (commandType == CommandType.PIPCustomPosition)
		{
			SyncModePIPPBPStatus();
		}
		OnProfileChanged();
	}

	private void SavePositionY_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object tag = ((FrameworkElement)((sender is Button) ? sender : null)).Tag;
		TextBox val = (TextBox)((tag is TextBox) ? tag : null);
		CommandType commandType = (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag);
		viewModel.SavePositionY(Convert.ToInt32(val.Text), commandType);
		switch (commandType)
		{
		case CommandType.ScreenAssistancePosition:
			SetSyncCrosshairPos();
			break;
		case CommandType.AlarmClockCustomPosition:
			if (viewModel.CurProfile.Gaming.GameTimerEnabled == 0)
			{
				SyncAlarmClockStatus();
				return;
			}
			SyncAlarmClockStatus();
			break;
		}
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.SendPositionCMD(commandType);
		if (commandType == CommandType.PIPCustomPosition)
		{
			SyncModePIPPBPStatus();
		}
		OnProfileChanged();
	}

	private void RepeatButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		RepeatButton val = (RepeatButton)((sender is RepeatButton) ? sender : null);
		if (!posValueChanged)
		{
			return;
		}
		CommandType commandType = (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag);
		switch (commandType)
		{
		case CommandType.ScreenAssistancePosition:
			SetSyncCrosshairPos();
			break;
		case CommandType.AlarmClockCustomPosition:
			if (viewModel.CurProfile.Gaming.GameTimerEnabled == 0)
			{
				SyncAlarmClockStatus();
				return;
			}
			SyncAlarmClockStatus();
			break;
		}
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		posValueChanged = false;
		viewModel.SendPositionCMD(commandType);
		if (commandType == CommandType.PIPCustomPosition)
		{
			SyncModePIPPBPStatus();
		}
		OnProfileChanged();
	}

	private void IncreaseYRepeatButton_Click(object sender, RoutedEventArgs e)
	{
		RepeatButton val = (RepeatButton)((sender is RepeatButton) ? sender : null);
		viewModel.OnSetIconPosY(1, (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
		posValueChanged = true;
	}

	private void DecreaseYRepeatButton_Click(object sender, RoutedEventArgs e)
	{
		RepeatButton val = (RepeatButton)((sender is RepeatButton) ? sender : null);
		viewModel.OnSetIconPosY(-1, (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
		posValueChanged = true;
	}

	private void IncreaseXRepeatButton_Click(object sender, RoutedEventArgs e)
	{
		RepeatButton val = (RepeatButton)((sender is RepeatButton) ? sender : null);
		viewModel.OnSetIconPosX(1, (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
		posValueChanged = true;
	}

	private void DecreaseXRepeatButton_Click(object sender, RoutedEventArgs e)
	{
		RepeatButton val = (RepeatButton)((sender is RepeatButton) ? sender : null);
		viewModel.OnSetIconPosX(-1, (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
		posValueChanged = true;
	}

	private void Color_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (viewModel.CheckColorValueChanged((int)((RangeBase)ColorR).Value, (int)((RangeBase)ColorG).Value, (int)((RangeBase)ColorB).Value))
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.OnPopupCtrlCommandSending = true;
			viewModel.SetColorValue((int)((RangeBase)ColorR).Value, (int)((RangeBase)ColorG).Value, (int)((RangeBase)ColorB).Value);
			OnProfileChanged();
		}
	}

	private void Color_PreviewKeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		if ((int)e.Key == 23 || (int)e.Key == 25 || (int)e.Key == 24 || (int)e.Key == 26 || (int)e.Key == 19 || (int)e.Key == 20)
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.OnPopupCtrlCommandSending = true;
			viewModel.SetColorValue((int)((RangeBase)ColorR).Value, (int)((RangeBase)ColorG).Value, (int)((RangeBase)ColorB).Value);
			OnProfileChanged();
		}
	}

	private void PositionX_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is Slider) ? sender : null);
		CommandType commandType = (CommandType)Convert.ToInt32(((FrameworkElement)obj).Tag);
		if (((RangeBase)obj).Value == (double)Convert.ToInt32(viewModel.GetFunctionPrePosX(commandType)))
		{
			return;
		}
		if (commandType == CommandType.AlarmClockCustomPosition && viewModel.CurProfile.Gaming.GameTimerEnabled == 0)
		{
			SyncAlarmClockStatus();
			return;
		}
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.SendPositionCMD(commandType);
		switch (commandType)
		{
		case CommandType.PIPCustomPosition:
			SyncModePIPPBPStatus();
			break;
		case CommandType.AlarmClockCustomPosition:
			SyncAlarmClockStatus();
			break;
		case CommandType.ScreenAssistancePosition:
			SetSyncCrosshairPos();
			break;
		}
		OnProfileChanged();
	}

	private void PositionY_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is Slider) ? sender : null);
		CommandType commandType = (CommandType)Convert.ToInt32(((FrameworkElement)obj).Tag);
		if (((RangeBase)obj).Value == (double)Convert.ToInt32(viewModel.GetFunctionPrePosY(commandType)))
		{
			return;
		}
		if (commandType == CommandType.AlarmClockCustomPosition && viewModel.CurProfile.Gaming.GameTimerEnabled == 0)
		{
			SyncAlarmClockStatus();
			return;
		}
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.SendPositionCMD(commandType);
		switch (commandType)
		{
		case CommandType.PIPCustomPosition:
			SyncModePIPPBPStatus();
			break;
		case CommandType.AlarmClockCustomPosition:
			SyncAlarmClockStatus();
			break;
		case CommandType.ScreenAssistancePosition:
			SetSyncCrosshairPos();
			break;
		}
		OnProfileChanged();
	}

	private void StartGameTimer_Click(object sender, RoutedEventArgs e)
	{
	}

	private void Cob_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = Convert.ToInt32(((Selector)obj).SelectedIndex);
		viewModel.ChangePreCMD(type, value);
	}

	private void ColorTemperatureCob_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		int num2 = 0;
		num2 = selectedIndex switch
		{
			0 => 1, 
			1 => 0, 
			_ => selectedIndex, 
		};
		if (colorCBValue != num2)
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			Console.WriteLine("ComboBox_SelectionChanged:" + num);
			viewModel.SetColorTemperauter(num2);
			OnProfileChanged();
		}
	}

	private void ColorTemperatureCob_DropDownOpened(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		switch (selectedIndex)
		{
		case 0:
			colorCBValue = 1;
			break;
		case 1:
			colorCBValue = 0;
			break;
		default:
			colorCBValue = selectedIndex;
			break;
		}
	}

	private void ColorTemperatureCob_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		int num = ((Selector)((sender is ComboBox) ? sender : null)).SelectedIndex;
		switch (num)
		{
		case 0:
			num = 1;
			break;
		case 1:
			num = 0;
			break;
		}
		viewModel.SetColorTemperauter(num);
		OnProfileChanged();
	}

	private void RadioButton_Click(object sender, RoutedEventArgs e)
	{
	}

	private void PosXTbox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
	}

	private void ScreenSizeBtn_Click(object sender, RoutedEventArgs e)
	{
		int value = viewModel.ConvertScreenSizeItemValue(((Selector)ScreenSizeCob).SelectedIndex, (string)((Selector)ScreenSizeCob).SelectedItem);
		ChangeValue((int)viewModel.CurProfile.Image.ScreenSize.CmdType, value);
	}

	private void PIPPBPCbx_Checked(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.CheckPIPPBPSelected();
		SyncModePIPPBPStatus();
		RemoveEvent();
		AddEvent();
	}

	private void PIPPBPCbx_Unchecked(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.ClosePIPPBP();
	}

	private void AudioSwitchBtn_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.SetAudioSwitch();
	}

	private void DisplaySwitchBtn_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.SetDisplaySwitch();
	}

	private void RestoreBtn_Click(object sender, RoutedEventArgs e)
	{
		if (!viewModel.GetSending())
		{
			viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerProfileChanged, CommandType.None, "");
			RemoveEvent();
			viewModel.RestoreDefault();
			SaveProfileToStandardProfiles(viewModel.CurProfile);
			GetPIPPBPStatus();
			SyncAlarmClockStatus();
			SetSyncKVMValue();
			SetSyncDPOverClocking();
			SetSyncOptixScope();
			SetSyncCrosshairPos();
			UpdateUI_Mode();
			viewModel.UpdateProfile();
			Console.WriteLine("Before ChangeProfile:" + viewModel.GetSending());
			ChangeProfile();
			Console.WriteLine("After ChangeProfile:" + viewModel.GetSending());
			OnProfileChanged();
			if (this.OnApplySetting != null)
			{
				this.OnApplySetting(null, null);
			}
			AddEvent();
		}
	}

	private void AdaptiveSyncBtn_Click(object sender, RoutedEventArgs e)
	{
		if (viewModel.EnableOSDBehavior_FW17())
		{
			viewModel.SendFreeSync();
			if (this.OnFreeSyncChange != null)
			{
				this.OnFreeSyncChange(true, null);
			}
			viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerWaitFreeSyncStatus, CommandType.None, "");
		}
		OnProfileChanged();
	}

	private void PIPPBPCbx_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is CheckBox) ? sender : null);
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		if (((ToggleButton)obj).IsChecked == true)
		{
			viewModel.CheckPIPPBPSelected();
			viewModel.StartPIPPBP();
			SyncModePIPPBPStatus();
			RemoveEvent();
			AddEvent();
		}
		else
		{
			viewModel.ClosePIPPBP();
		}
	}

	private void SyncAlarmClockStatus()
	{
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Gaming.GameTimerSelectedIndex = viewModel.CurProfile.Gaming.GameTimerSelectedIndex;
			modeProfile.Gaming.GameTimerEnabled = viewModel.CurProfile.Gaming.GameTimerEnabled;
			modeProfile.Gaming.GameTimerCounterLoc = viewModel.CurProfile.Gaming.GameTimerCounterLoc;
			modeProfile.Gaming.AlarmClockPX = viewModel.CurProfile.Gaming.AlarmClockPX;
			modeProfile.Gaming.AlarmClockPY = viewModel.CurProfile.Gaming.AlarmClockPY;
		}
		viewModel.SetAlarmClockInfo();
		viewModel.SettingSyncAlarmClock();
		foreach (ProfileInfo modeProfile2 in ModeProfiles)
		{
			modeProfile2.Gaming.GameMinTime1 = viewModel.AlarmClockList[0].Min;
			modeProfile2.Gaming.GameSecTime1 = viewModel.AlarmClockList[0].Sec;
			modeProfile2.Gaming.GameMinTime2 = viewModel.AlarmClockList[1].Min;
			modeProfile2.Gaming.GameSecTime2 = viewModel.AlarmClockList[1].Sec;
			modeProfile2.Gaming.GameMinTime3 = viewModel.AlarmClockList[2].Min;
			modeProfile2.Gaming.GameSecTime3 = viewModel.AlarmClockList[2].Sec;
			modeProfile2.Gaming.GameMinTime4 = viewModel.AlarmClockList[3].Min;
			modeProfile2.Gaming.GameSecTime4 = viewModel.AlarmClockList[3].Sec;
		}
	}

	private void GetAlarmClockStatus()
	{
		viewModel.GettingSyncAlarmClock();
		viewModel.GetAlarmClockInfo();
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Gaming.GameTimerSelectedIndex = viewModel.CurProfile.Gaming.GameTimerSelectedIndex;
			modeProfile.Gaming.GameTimerEnabled = viewModel.CurProfile.Gaming.GameTimerEnabled;
			modeProfile.Gaming.GameTimerCounterLoc = viewModel.CurProfile.Gaming.GameTimerCounterLoc;
			modeProfile.Gaming.AlarmClockPX = viewModel.CurProfile.Gaming.AlarmClockPX;
			modeProfile.Gaming.AlarmClockPY = viewModel.CurProfile.Gaming.AlarmClockPY;
		}
	}

	private void KVMCob_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ListView val = (ListView)((sender is ListView) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		int value = viewModel.ConvertKVMItemValue(((Selector)val).SelectedIndex, (string)((Selector)val).SelectedItem);
		ChangeValue(type, value);
		SetSyncKVMValue();
	}

	private void SetSyncKVMValue()
	{
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Global.KVM.CmdValue = viewModel.CurProfile.Global.KVM.CmdValue;
		}
		viewModel.SettingSyncKVM();
	}

	private void GetSyncGlobalSettingValue()
	{
		viewModel.GettingSyncKVM();
		viewModel.GettingSyncDPOverClocking();
		viewModel.GettingSyncOptixScope();
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Global.KVM.CmdValue = viewModel.CurProfile.Global.KVM.CmdValue;
			modeProfile.Global.DPOverClocking.CmdValue = viewModel.CurProfile.Global.DPOverClocking.CmdValue;
			modeProfile.Gaming.OptixScope.CmdValue = viewModel.CurProfile.Gaming.OptixScope.CmdValue;
			modeProfile.Gaming.OptixScopeSize.CmdValue = viewModel.CurProfile.Gaming.OptixScopeSize.CmdValue;
			modeProfile.Gaming.OptixScopeRatio.CmdValue = viewModel.CurProfile.Gaming.OptixScopeRatio.CmdValue;
		}
	}

	private void SetSyncDPOverClocking()
	{
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Global.DPOverClocking.CmdValue = viewModel.CurProfile.Global.DPOverClocking.CmdValue;
		}
		viewModel.SettingSyncDPOverClocking();
	}

	private void DPOverClockingCbx_Click(object sender, RoutedEventArgs e)
	{
		CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		int value = Convert.ToInt32(((ToggleButton)val).IsChecked);
		viewModel.ChangePreCMD(type, Convert.ToInt32(!((ToggleButton)val).IsChecked));
		ChangeValue(type, value);
		SetSyncDPOverClocking();
	}

	private void SetSyncOptixScope()
	{
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Gaming.OptixScope.CmdValue = viewModel.CurProfile.Gaming.OptixScope.CmdValue;
			modeProfile.Gaming.OptixScopeSize.CmdValue = viewModel.CurProfile.Gaming.OptixScopeSize.CmdValue;
			modeProfile.Gaming.OptixScopeRatio.CmdValue = viewModel.CurProfile.Gaming.OptixScopeRatio.CmdValue;
		}
		viewModel.SettingSyncOptixScope();
	}

	private void PIPRbtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void PBPRbtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void PIPSourceCombobox_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		CommandType commandType = (CommandType)num;
		if ((uint)(commandType - 35) <= 1u || (uint)(commandType - 110) <= 1u)
		{
			if (tempPIPSourceCBXValue == selectedIndex)
			{
				return;
			}
			Console.WriteLine("ComboBox_SelectionChanged:" + num);
			ChangeValue(num, selectedIndex);
			viewModel.AudioAndDisplayEnable();
		}
		SyncModePIPPBPStatus();
	}

	private void PIPSourceCombobox_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		tempPIPSourceCBXValue = ((Selector)val).SelectedIndex;
	}

	private void PIPPBPSourceCbx_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private void PIPSizeCombobox_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		if (tempPIPSizeCBXValue != selectedIndex)
		{
			Console.WriteLine("ComboBox_SelectionChanged:" + type);
			ChangeValue(type, selectedIndex);
			viewModel.UpdatePIPPosMaxValue();
			SyncModePIPPBPStatus();
		}
	}

	private void PIPSizeCombobox_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		tempPIPSizeCBXValue = ((Selector)val).SelectedIndex;
	}

	private void PIPSizeCbx_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private void PIPLocCombobox_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		if (tempPIPLocCBXValue != selectedIndex)
		{
			Console.WriteLine("ComboBox_SelectionChanged:" + type);
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.SetLocPosition((CommandType)type, selectedIndex);
			SyncModePIPPBPStatus();
		}
	}

	private void PIPLocCombobox_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		tempPIPLocCBXValue = ((Selector)val).SelectedIndex;
	}

	private void PIPLocCbx_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private void PBPModeCombobox_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		if (tempPBPModeCBXValue != selectedIndex)
		{
			Console.WriteLine("ComboBox_SelectionChanged:" + type);
			ChangeValue(type, selectedIndex);
			SyncModePIPPBPStatus();
		}
	}

	private void PBPModeCombobox_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		tempPBPModeCBXValue = ((Selector)val).SelectedIndex;
	}

	private void PBPModeCbx_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private void PIPRbtn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (((ToggleButton)((sender is RadioButton) ? sender : null)).IsChecked == false)
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue = 1;
			viewModel.StartPIPPBP();
			RemoveEvent();
			AddEvent();
			SyncModePIPPBPStatus();
		}
	}

	private void PBPRbtn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)val).Tag);
		if (((ToggleButton)val).IsChecked == false)
		{
			Console.WriteLine("PIP/PBP ID: " + num + " " + ((ToggleButton)val).IsChecked);
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			if (num != 0)
			{
				Console.WriteLine("PIP/PBP ID: " + num + " Start");
				viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue = num;
				viewModel.StartPIPPBP();
			}
			else
			{
				viewModel.ClosePIPPBP();
			}
			SyncModePIPPBPStatus();
		}
	}

	private void Popup_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		((RoutedEventArgs)e).Handled = true;
	}

	private void UserControl_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			((FrameworkElement)ModeRbtns[viewModel.ConvertModeTypeToValue(lastMode)]).BringIntoView();
		}
		catch
		{
		}
	}

	private void HDRRefreshBtn_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		RemoveEvent();
		viewModel.CheckHDRStatus();
	}

	private void OptixScopeRadioButton_Click(object sender, MouseButtonEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		if (((ToggleButton)val).IsChecked != true)
		{
			int num = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
			string item = ((ContentControl)val).Content.ToString();
			switch ((CommandType)num)
			{
			case CommandType.OptixScopeRatio:
				OptixScopeRatio_SelectionChanged(viewModel.RatioItemToIndex(item));
				break;
			case CommandType.OptixScopeSize:
				OptixScopeSize_SelectionChanged(viewModel.SizeItemToIndex(item));
				break;
			}
		}
	}

	private void SyncCrosshairStatus()
	{
		if (pConvert.GetSourceProfile() == null)
		{
			return;
		}
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Gaming.Crosshair = pConvert.GetSourceProfile().Gaming.Crosshair;
			modeProfile.Gaming.CrosshairEnable = pConvert.GetSourceProfile().Gaming.CrosshairEnable;
			modeProfile.Gaming.SmartCrosshairColor = pConvert.GetSourceProfile().Gaming.SmartCrosshairColor;
		}
	}

	private void SetSyncCrosshairPos()
	{
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Gaming.ScreenAssistancePX = viewModel.CurProfile.Gaming.ScreenAssistancePX;
			modeProfile.Gaming.ScreenAssistancePY = viewModel.CurProfile.Gaming.ScreenAssistancePY;
		}
		viewModel.SetCrosshairPos();
	}

	private void GetSyncCrosshairPos()
	{
		viewModel.GetCrosshairPos();
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Gaming.ScreenAssistancePX = viewModel.CurProfile.Gaming.ScreenAssistancePX;
			modeProfile.Gaming.ScreenAssistancePY = viewModel.CurProfile.Gaming.ScreenAssistancePY;
		}
	}

	private void TypeCPDChargeCbx_Click(object sender, RoutedEventArgs e)
	{
		CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		int value = Convert.ToInt32(((ToggleButton)val).IsChecked);
		viewModel.ChangePreCMD(type, Convert.ToInt32(!((ToggleButton)val).IsChecked));
		ChangeValue(type, value);
	}

	private void PanelProtectShortTimeBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.SendPanelProtectShortTimeMsg();
	}

	private void PanelProtectLongTimeBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.SendPanelProtectLongTimeMsg();
	}

	private void StaticScreenDetectionSwitch_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag);
		if (((ToggleButton)obj).IsChecked == true)
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.SendSpecialStaticScreenDetectionCMD();
		}
		else
		{
			ChangeValue(type, 0);
		}
	}

	private void Combobox_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		try
		{
			if (val != null && !val.IsDropDownOpen)
			{
				((RoutedEventArgs)e).Handled = true;
			}
		}
		catch
		{
		}
	}

	private void Combobox_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		Console.WriteLine("SelectedValue:" + ((Selector)val).SelectedValue);
		try
		{
			if (val == null)
			{
				return;
			}
			if (!val.IsDropDownOpen)
			{
				((RoutedEventArgs)e).Handled = true;
			}
			else
			{
				if ((int)e.Key != 6)
				{
					return;
				}
				{
					foreach (object item in (IEnumerable)((ItemsControl)val).Items)
					{
						if (((UIElement)(FrameworkElement)((ItemsControl)val).ItemContainerGenerator.ContainerFromItem(item)).IsFocused && ((Selector)val).SelectedItem != item)
						{
							((Selector)val).SelectedItem = item;
							break;
						}
					}
					return;
				}
			}
		}
		catch
		{
		}
	}

	private void KVMCombobox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		int value = viewModel.ConvertKVMItemValue(((Selector)val).SelectedIndex, (string)val.SelectionBoxItem);
		Console.WriteLine("KVMComboBox_SelectionChanged:" + type);
		ChangeValue(type, value);
	}

	private void KVMCombobox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		int value = viewModel.ConvertKVMItemValue(((Selector)val).SelectedIndex, (string)((Selector)val).SelectedItem);
		viewModel.ChangePreCMD(type, value);
	}

	private void KVMSettingRbtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
			int num = Convert.ToInt32(((FrameworkElement)val).Tag);
			int value = viewModel.SetKVMSetting(num, ((ToggleButton)val).IsChecked.Value);
			CommandType commandType = (CommandType)num;
			Console.WriteLine(commandType.ToString() + " " + value);
			ChangeValue(num, value);
		}
		catch
		{
		}
	}

	private void KVMSettingCbx_Checked(object sender, RoutedEventArgs e)
	{
		try
		{
			CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
			int num = Convert.ToInt32(((FrameworkElement)val).Tag);
			int value = viewModel.SetKVMSetting(num, ((ToggleButton)val).IsChecked.Value);
			CommandType commandType = (CommandType)num;
			Console.WriteLine(commandType.ToString() + " " + value + "-------------------------------------------");
			ChangeValue(num, value);
		}
		catch
		{
		}
	}

	private void KVMSettingCbx_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		try
		{
			if (((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked == true)
			{
				((RoutedEventArgs)e).Handled = true;
			}
		}
		catch
		{
		}
	}

	private void CbMultiLogoDetection_Click(object sender, RoutedEventArgs e)
	{
		CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag);
		ChangeValue(type, Convert.ToInt32(!((ToggleButton)val).IsChecked));
	}

	private void CbTaskbarDetection_Click(object sender, RoutedEventArgs e)
	{
		CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag);
		ChangeValue(type, Convert.ToInt32(!((ToggleButton)val).IsChecked));
	}

	private void CbBoundaryDetection_Click(object sender, RoutedEventArgs e)
	{
		CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag);
		ChangeValue(type, Convert.ToInt32(!((ToggleButton)val).IsChecked));
	}

	private void PBPModeCustomizeBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)PBPModeCustomizeBtnsPanel).Visibility = (Visibility)0;
		((UIElement)PBPModeCustomizeBtn).IsEnabled = false;
		pbpmodecustomizeLastDisplayTime = DateTime.Now;
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 1;
		ChangeValue((int)viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdType, viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue);
	}

	private void PBPModeCustomizeLeftBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 2;
		ChangeValue((int)viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdType, viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue);
	}

	private void PBPModeCustomizeRightBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 3;
		ChangeValue((int)viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdType, viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue);
	}

	private void PBPModeCustomizeApplyBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)PBPModeCustomizeBtn).IsEnabled = true;
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 0;
		ChangeValue((int)viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdType, viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue);
		((UIElement)PBPModeCustomizeBtnsPanel).Visibility = (Visibility)2;
		pbpmodecustomizeLastDisplayTime = null;
	}

	private void MonitorContentScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (((UIElement)PBPModeCustomizeBtnsPanel).IsVisible)
		{
			((RoutedEventArgs)e).Handled = true;
			Console.WriteLine("ModeScrollViewer_PreviewMouseWheel e.Handled = " + ((RoutedEventArgs)e).Handled);
		}
	}

	private void UpdatePBPCustomizeBtn()
	{
		switch (viewModel.GetCurentModel())
		{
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
			((UIElement)PBPModeCustomizeBtnsPanel).Visibility = (Visibility)2;
			((UIElement)PBPModeCustomizeBtn).IsEnabled = true;
			break;
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case (MonitorFactory.ModelType)108:
		case (MonitorFactory.ModelType)112:
		case (MonitorFactory.ModelType)113:
		case (MonitorFactory.ModelType)116:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case (MonitorFactory.ModelType)121:
		case (MonitorFactory.ModelType)122:
		case (MonitorFactory.ModelType)133:
			break;
		}
	}

	private void PBPModeCustomizeBtnsPanel_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		_ = ((UIElement)PBPModeCustomizeBtnsPanel).Visibility;
	}

	private void Combobox_DropDownClosed(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		int num2 = ((Selector)val).SelectedIndex;
		CommandType commandType = (CommandType)num;
		if ((uint)(commandType - 24) <= 1u)
		{
			num2 = Convert.ToInt32(((BaseSetting)((Selector)val).SelectedItem).Tag);
		}
		if (tempCBXvalue != num2)
		{
			Console.WriteLine("ComboBox_SelectionChanged:" + num);
			ChangeValue(num, num2);
		}
	}

	private void Combobox_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		tempCBXvalue = ((Selector)val).SelectedIndex;
		CommandType commandType = (CommandType)num;
		if ((uint)(commandType - 24) <= 1u)
		{
			BaseSetting baseSetting = (BaseSetting)((Selector)val).SelectedItem;
			tempCBXvalue = Convert.ToInt32(baseSetting.Tag);
		}
	}

	private void DSCCbx_Click(object sender, RoutedEventArgs e)
	{
		CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		int value = Convert.ToInt32(((ToggleButton)val).IsChecked);
		viewModel.ChangePreCMD(type, Convert.ToInt32(!((ToggleButton)val).IsChecked));
		ChangeValue(type, value);
	}

	private void ColorSettings_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is Slider) ? sender : null)).Tag);
		if (viewModel.CheckColorSettingsValueChanged((CommandType)num))
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.OnPopupCtrlCommandSending = true;
			viewModel.SetColorSettingsValue((CommandType)num);
			OnProfileChanged();
		}
	}

	private void ColorSettings_PreviewKeyUp(object sender, KeyEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		int num = Convert.ToInt32(((FrameworkElement)((sender is Slider) ? sender : null)).Tag);
		if (((int)e.Key == 23 || (int)e.Key == 25 || (int)e.Key == 24 || (int)e.Key == 26 || (int)e.Key == 19 || (int)e.Key == 20) && viewModel.CheckColorSettingsValueChanged((CommandType)num))
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.OnPopupCtrlCommandSending = true;
			viewModel.SetColorSettingsValue((CommandType)num);
			OnProfileChanged();
		}
	}

	private void InitListViewDragAdorner(Grid _selectedItem)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		VisualBrush val = new VisualBrush();
		val.Visual = (Visual)(object)_selectedItem;
		((TileBrush)val).Stretch = (Stretch)0;
		adornerGrid = new Rectangle();
		((UIElement)adornerGrid).Opacity = 1.0;
		Console.WriteLine("Width:" + ((FrameworkElement)_selectedItem).ActualWidth + " Height:" + ((FrameworkElement)_selectedItem).ActualHeight);
		((FrameworkElement)adornerGrid).Height = ((FrameworkElement)_selectedItem).ActualHeight;
		((FrameworkElement)adornerGrid).Width = ((FrameworkElement)_selectedItem).ActualWidth;
		((Shape)adornerGrid).Fill = (Brush)(object)val;
	}

	private void ItemPanel_MouseDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (viewModel.ChangePosition)
		{
			isDrag = true;
			selectedItem = (Grid)((sender is Grid) ? sender : null);
			Convert.ToInt32(((FrameworkElement)selectedItem).Tag);
			mouseDownPoint = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			Console.WriteLine("Width:" + ((FrameworkElement)selectedItem).ActualWidth + " Height:" + ((FrameworkElement)selectedItem).ActualHeight);
			dragAdorner = new DragAdorner((UIElement)(object)MainView, (FrameworkElement)(object)selectedItem);
			layer = AdornerLayer.GetAdornerLayer((Visual)(object)MainView);
			layer.Add((Adorner)(object)dragAdorner);
			dragAdorner.SetOffsets(((Point)(ref mouseDownPoint)).X - 31.0, ((Point)(ref mouseDownPoint)).Y - 105.0);
			((UIElement)dragAdorner).Visibility = (Visibility)0;
		}
	}

	private void ItemPanel_MouseUp(object sender, MouseButtonEventArgs e)
	{
		if (!viewModel.ChangePosition)
		{
			return;
		}
		if (isDrag)
		{
			Grid val = (Grid)((sender is Grid) ? sender : null);
			if (val != selectedItem && ((CollectionView)((ItemsControl)MainView).Items).Contains((object)selectedItem))
			{
				int a = Convert.ToInt32(((FrameworkElement)selectedItem).Tag);
				int b = Convert.ToInt32(((FrameworkElement)val).Tag);
				RemoveEvent();
				int num = ((CollectionView)((ItemsControl)MainView).Items).IndexOf((object)val);
				((ItemsControl)MainView).Items.Remove((object)selectedItem);
				((ItemsControl)MainView).Items.Insert(num, (object)selectedItem);
				editor.ChangeProfileItemOrder(a, b);
				editor.SaveProfileItemOrder();
				AddEvent();
			}
		}
		if (dragAdorner != null)
		{
			((UIElement)dragAdorner).Visibility = (Visibility)2;
		}
		layer.Remove((Adorner)(object)dragAdorner);
		layer = null;
		dragAdorner = null;
		selectedItem = null;
		isDrag = false;
	}

	private void ItemPanel_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		if (!viewModel.ChangePosition)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)(object)this);
		if (dragAdorner != null)
		{
			dragAdorner.SetOffsets(((Point)(ref position)).X - 31.0, ((Point)(ref position)).Y - 105.0);
		}
		if (isDrag)
		{
			if (dragAdorner != null)
			{
				Console.WriteLine(position);
				if ((int)((UIElement)dragAdorner).Visibility == 2)
				{
					((UIElement)dragAdorner).Visibility = (Visibility)0;
				}
			}
		}
		else if (dragAdorner != null && (int)((UIElement)dragAdorner).Visibility == 0)
		{
			((UIElement)dragAdorner).Visibility = (Visibility)2;
		}
	}

	private void ItemPanel_MouseEnter(object sender, MouseEventArgs e)
	{
		if (!viewModel.ChangePosition)
		{
			return;
		}
		if (isDrag)
		{
			if (dragAdorner != null)
			{
				((UIElement)dragAdorner).Visibility = (Visibility)0;
			}
		}
		else if (dragAdorner != null)
		{
			((UIElement)dragAdorner).Visibility = (Visibility)2;
		}
	}

	private void ItemPanel_MouseLeave(object sender, MouseEventArgs e)
	{
		if (viewModel.ChangePosition && layer != null && dragAdorner != null)
		{
			((UIElement)dragAdorner).Visibility = (Visibility)2;
		}
	}

	private void MainView_MouseLeave(object sender, MouseEventArgs e)
	{
		isDrag = false;
	}

	private void ComboBox_DropDownOpened_1(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		tempModeIndex = ((Selector)val).SelectedIndex;
	}

	private void ComboBox_DropDownClosed_1(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		int selectedIndex = ((Selector)val).SelectedIndex;
		PageFactory.ModeType modeType = PageFactory.ModeType.User;
		try
		{
			modeType = ((ModeInfo)((Selector)val).SelectedItem).Type;
		}
		catch
		{
		}
		if (tempModeIndex == selectedIndex)
		{
			return;
		}
		PageFactory.ModeType modeType2 = modeType;
		if (modeType2 != lastMode)
		{
			lastMode = modeType2;
			string path = RegistryUnit.path;
			string standardModeKey = RegistryUnit.standardModeKey;
			int num = (int)lastMode;
			RegistryUnit.SetKeyValue(path, standardModeKey, num.ToString());
			viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerProfileChanged, CommandType.None, "");
			if (this.OnApplySetting != null)
			{
				this.OnApplySetting(null, null);
			}
			RemoveEvent();
			settingStatus = SettingStatus.Running;
			ChangeMode(modeType2);
			GetPIPPBPStatus();
			viewModel.SyncPIPPosValue();
			viewModel.GettingSyncAlarmClock();
			viewModel.GettingSyncKVM();
			viewModel.GettingSyncDPOverClocking();
			viewModel.GettingSyncOptixScope();
			viewModel.GetCrosshairPos();
			UpdateUI_Mode();
			viewModel.UpdateProfile();
			ChangeProfile();
			settingStatus = SettingStatus.Idle;
		}
	}

	private void ClockMin_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		clockMinID = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		clockMinValue = ((Selector)val).SelectedIndex;
	}

	private void OFFRbtn_Checked(object sender, RoutedEventArgs e)
	{
	}

	private void OFFRbtn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (((ToggleButton)((sender is RadioButton) ? sender : null)).IsChecked == false)
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.ClosePIPPBP();
		}
	}

	private void RadioButton_Checked(object sender, RoutedEventArgs e)
	{
		switch (Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag))
		{
		case 1:
			((UIElement)PIPPanel).Visibility = (Visibility)0;
			((UIElement)PBPPanel).Visibility = (Visibility)2;
			break;
		case 2:
			((UIElement)PIPPanel).Visibility = (Visibility)2;
			((UIElement)PBPPanel).Visibility = (Visibility)0;
			break;
		}
	}

	private void AutoLaunchCbx_Click(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked == true)
		{
			viewModel.SetAutoStartUp(enabled: true);
			RegistryUnit.SetKeyValue(RegistryUnit.path, RegistryUnit.autoStartUpKey, "true");
		}
		else
		{
			viewModel.SetAutoStartUp(enabled: false);
			RegistryUnit.SetKeyValue(RegistryUnit.path, RegistryUnit.autoStartUpKey, "false");
		}
	}

	private void ItemToggleBtn_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is ToggleButton) ? sender : null);
		int id = Convert.ToInt32(((FrameworkElement)obj).Tag);
		bool value = ((ToggleButton)obj).IsChecked.Value;
		editor.SetItemCollapse(id, value);
	}

	private void ToggleButton_Click(object sender, RoutedEventArgs e)
	{
		bool value = ((ToggleButton)((sender is ToggleButton) ? sender : null)).IsChecked.Value;
		AINTB.IsChecked = value;
		GFTB.IsChecked = value;
		ImageTB.IsChecked = value;
		PIPTB.IsChecked = value;
		OLEDTB.IsChecked = value;
		FPSTB.IsChecked = value;
		GTTB.IsChecked = value;
		SSTB.IsChecked = value;
		editor.SetAllItemCollaspeStatus(value);
	}

	private void ImportProfileBtn_Click(object sender, RoutedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		OpenFileDialog val = new OpenFileDialog
		{
			Filter = "Text file|*.txt",
			DereferenceLinks = true
		};
		((FileDialog)val).FileOk += ImportFileDialog_FileOk;
		((CommonDialog)val).ShowDialog();
	}

	private void ImportFileDialog_FileOk(object sender, CancelEventArgs e)
	{
		RemoveEvent();
		OpenFileDialog val = (OpenFileDialog)((sender is OpenFileDialog) ? sender : null);
		if (editor.GetFileModes(((FileDialog)val).FileName, out var modeList))
		{
			if (this.OnImportProfile != null)
			{
				this.OnImportProfile(modeList, null);
			}
		}
		else if (this.OnFileFormatError != null)
		{
			this.OnFileFormatError(null, null);
		}
	}

	private void ExportProfileBtn_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnExportProfile != null)
		{
			this.OnExportProfile(null, null);
		}
	}

	private void ChangePositionBtn_Checked(object sender, RoutedEventArgs e)
	{
	}

	private void ChangePositionBtn_Unchecked(object sender, RoutedEventArgs e)
	{
		editor.GetSavedItemOrder();
		editor.GetSavedItemsCollapse();
	}

	private void MonitorControlWindow_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		Console.WriteLine("MonitorControlWindow:W:" + ((FrameworkElement)MonitorControlWindow).ActualWidth + " H:" + ((FrameworkElement)MonitorControlWindow).ActualHeight);
		Console.WriteLine("MonitorControlBg:W:" + ((FrameworkElement)MonitorControlBg).ActualWidth + " H:" + ((FrameworkElement)MonitorControlBg).ActualHeight);
	}

	private void MonitorControlBg_SizeChanged(object sender, SizeChangedEventArgs e)
	{
	}

	private void DualModeRadioButton_Click(object sender, MouseButtonEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		if (((ToggleButton)val).IsChecked != true)
		{
			int value = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
			((ContentControl)val).Content.ToString();
			viewModel.ChangePreCMD(153, value);
			ChangeValue(153, value);
		}
	}

	private void SmartCrosshairPanel_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)SmartCrosshairPanel).ActualWidth == AINColumn1.ActualWidth && !viewModel.AINWarp)
		{
			viewModel.AINWarp = true;
			ainWarpWidth = ((FrameworkElement)AINContext).ActualWidth;
			MonitorFactory.ModelType curentModel = viewModel.GetCurentModel();
			if ((uint)(curentModel - 129) <= 1u || curentModel == MonitorFactory.ModelType.MPG274URDFWE16M)
			{
				Grid.SetRow((UIElement)(object)SmartCrosshairPanel, 0);
				Grid.SetRowSpan((UIElement)(object)SmartCrosshairPanel, 1);
				Grid.SetRow((UIElement)(object)AI_DualModeBorder, 1);
				Grid.SetRowSpan((UIElement)(object)AI_DualModeBorder, 1);
				Grid.SetRow((UIElement)(object)AINFunction, 2);
				Grid.SetRowSpan((UIElement)(object)AINFunction, 1);
				Grid.SetColumn((UIElement)(object)SmartCrosshairPanel, 0);
				Grid.SetColumnSpan((UIElement)(object)SmartCrosshairPanel, 3);
				Grid.SetColumn((UIElement)(object)AI_DualModeBorder, 0);
				Grid.SetColumnSpan((UIElement)(object)AI_DualModeBorder, 3);
				Grid.SetColumn((UIElement)(object)AINFunction, 0);
				Grid.SetColumnSpan((UIElement)(object)AINFunction, 3);
			}
			else
			{
				Grid.SetRow((UIElement)(object)SmartCrosshairPanel, 0);
				Grid.SetRowSpan((UIElement)(object)SmartCrosshairPanel, 1);
				Grid.SetRow((UIElement)(object)AINFunction, 1);
				Grid.SetRowSpan((UIElement)(object)AINFunction, 1);
				Grid.SetColumn((UIElement)(object)SmartCrosshairPanel, 0);
				Grid.SetColumnSpan((UIElement)(object)SmartCrosshairPanel, 3);
				Grid.SetColumn((UIElement)(object)AINFunction, 0);
				Grid.SetColumnSpan((UIElement)(object)AINFunction, 3);
			}
		}
	}

	private void AINContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (ainWarpWidth < ((FrameworkElement)AINContext).ActualWidth && viewModel.AINWarp)
		{
			viewModel.AINWarp = false;
			MonitorFactory.ModelType curentModel = viewModel.GetCurentModel();
			if ((uint)(curentModel - 129) <= 1u || curentModel == MonitorFactory.ModelType.MPG274URDFWE16M)
			{
				Grid.SetColumn((UIElement)(object)SmartCrosshairPanel, 0);
				Grid.SetColumnSpan((UIElement)(object)SmartCrosshairPanel, 1);
				Grid.SetColumn((UIElement)(object)AI_DualModeBorder, 1);
				Grid.SetColumnSpan((UIElement)(object)AI_DualModeBorder, 1);
				Grid.SetColumn((UIElement)(object)AINFunction, 2);
				Grid.SetColumnSpan((UIElement)(object)AINFunction, 1);
				Grid.SetRow((UIElement)(object)SmartCrosshairPanel, 0);
				Grid.SetRowSpan((UIElement)(object)SmartCrosshairPanel, 3);
				Grid.SetRow((UIElement)(object)AI_DualModeBorder, 0);
				Grid.SetRowSpan((UIElement)(object)AI_DualModeBorder, 3);
				Grid.SetRow((UIElement)(object)AINFunction, 0);
				Grid.SetRowSpan((UIElement)(object)AINFunction, 3);
			}
			else
			{
				Grid.SetColumn((UIElement)(object)SmartCrosshairPanel, 0);
				Grid.SetColumnSpan((UIElement)(object)SmartCrosshairPanel, 1);
				Grid.SetColumn((UIElement)(object)AINFunction, 1);
				Grid.SetColumnSpan((UIElement)(object)AINFunction, 1);
				Grid.SetRow((UIElement)(object)SmartCrosshairPanel, 0);
				Grid.SetRowSpan((UIElement)(object)SmartCrosshairPanel, 3);
				Grid.SetRow((UIElement)(object)AINFunction, 0);
				Grid.SetRowSpan((UIElement)(object)AINFunction, 3);
			}
		}
	}

	private void GFFunctions_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)GFFunctions).ActualWidth == GFColumn.ActualWidth && !viewModel.GFWarp)
		{
			viewModel.GFWarp = true;
			gfWarpWidth = ((FrameworkElement)GFContext).ActualWidth;
			Grid.SetRow((UIElement)(object)OptixScopePanel, 0);
			Grid.SetRowSpan((UIElement)(object)OptixScopePanel, 1);
			Grid.SetRow((UIElement)(object)KVMPanel, 1);
			Grid.SetRowSpan((UIElement)(object)KVMPanel, 1);
			Grid.SetRow((UIElement)(object)GFFunctions, 2);
			Grid.SetRowSpan((UIElement)(object)GFFunctions, 1);
			Grid.SetColumn((UIElement)(object)OptixScopePanel, 0);
			Grid.SetColumnSpan((UIElement)(object)OptixScopePanel, 3);
			Grid.SetColumn((UIElement)(object)KVMPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)KVMPanel, 3);
			Grid.SetColumn((UIElement)(object)GFFunctions, 0);
			Grid.SetColumnSpan((UIElement)(object)GFFunctions, 3);
		}
	}

	private void GFContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (gfWarpWidth + 20.0 < ((FrameworkElement)GFContext).ActualWidth && viewModel.GFWarp)
		{
			viewModel.GFWarp = false;
			Grid.SetColumn((UIElement)(object)OptixScopePanel, 0);
			Grid.SetColumnSpan((UIElement)(object)OptixScopePanel, 1);
			Grid.SetColumn((UIElement)(object)KVMPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)KVMPanel, 1);
			Grid.SetColumn((UIElement)(object)GFFunctions, 2);
			Grid.SetColumnSpan((UIElement)(object)GFFunctions, 1);
			Grid.SetRow((UIElement)(object)OptixScopePanel, 0);
			Grid.SetRowSpan((UIElement)(object)OptixScopePanel, 3);
			Grid.SetRow((UIElement)(object)KVMPanel, 0);
			Grid.SetRowSpan((UIElement)(object)KVMPanel, 3);
			Grid.SetRow((UIElement)(object)GFFunctions, 0);
			Grid.SetRowSpan((UIElement)(object)GFFunctions, 3);
		}
	}

	private void ImageContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (imageWarpWidth + 20.0 < ((FrameworkElement)ImageContext).ActualWidth && viewModel.ImageWarp)
		{
			viewModel.ImageWarp = false;
			Grid.SetColumn((UIElement)(object)ImageSwitchs, 0);
			Grid.SetColumnSpan((UIElement)(object)ImageSwitchs, 1);
			Grid.SetColumn((UIElement)(object)ImageSlider, 1);
			Grid.SetColumnSpan((UIElement)(object)ImageSlider, 1);
			Grid.SetColumn((UIElement)(object)ImageCombobox, 2);
			Grid.SetColumnSpan((UIElement)(object)ImageCombobox, 1);
			Grid.SetRow((UIElement)(object)ImageSwitchs, 0);
			Grid.SetRowSpan((UIElement)(object)ImageSwitchs, 3);
			Grid.SetRow((UIElement)(object)ImageSlider, 0);
			Grid.SetRowSpan((UIElement)(object)ImageSlider, 3);
			Grid.SetRow((UIElement)(object)ImageCombobox, 0);
			Grid.SetRowSpan((UIElement)(object)ImageCombobox, 3);
		}
	}

	private void ImageSlider_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)ImageSlider).ActualWidth == ImageColumn.ActualWidth && !viewModel.ImageWarp)
		{
			viewModel.ImageWarp = true;
			imageWarpWidth = ((FrameworkElement)ImageContext).ActualWidth;
			Grid.SetRow((UIElement)(object)ImageSwitchs, 0);
			Grid.SetRowSpan((UIElement)(object)ImageSwitchs, 1);
			Grid.SetRow((UIElement)(object)ImageSlider, 1);
			Grid.SetRowSpan((UIElement)(object)ImageSlider, 1);
			Grid.SetRow((UIElement)(object)ImageCombobox, 2);
			Grid.SetRowSpan((UIElement)(object)ImageCombobox, 1);
			Grid.SetColumn((UIElement)(object)ImageSwitchs, 0);
			Grid.SetColumnSpan((UIElement)(object)ImageSwitchs, 3);
			Grid.SetColumn((UIElement)(object)ImageSlider, 0);
			Grid.SetColumnSpan((UIElement)(object)ImageSlider, 3);
			Grid.SetColumn((UIElement)(object)ImageCombobox, 0);
			Grid.SetColumnSpan((UIElement)(object)ImageCombobox, 3);
		}
	}

	private void InputSourcePanel_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)InputSourcePanel).ActualWidth == SysColumn.ActualWidth && !viewModel.SysWarp)
		{
			viewModel.SysWarp = true;
			sysWarpWidth = ((FrameworkElement)SysContext).ActualWidth;
			Grid.SetRow((UIElement)(object)InputSourcePanel, 0);
			Grid.SetRowSpan((UIElement)(object)InputSourcePanel, 1);
			Grid.SetRow((UIElement)(object)SystemSettingCombobx, 1);
			Grid.SetRowSpan((UIElement)(object)SystemSettingCombobx, 1);
			Grid.SetRow((UIElement)(object)SystemSettingSwitch, 2);
			Grid.SetRowSpan((UIElement)(object)SystemSettingSwitch, 1);
			Grid.SetColumn((UIElement)(object)InputSourcePanel, 0);
			Grid.SetColumnSpan((UIElement)(object)InputSourcePanel, 3);
			Grid.SetColumn((UIElement)(object)SystemSettingCombobx, 0);
			Grid.SetColumnSpan((UIElement)(object)SystemSettingCombobx, 3);
			Grid.SetColumn((UIElement)(object)SystemSettingSwitch, 0);
			Grid.SetColumnSpan((UIElement)(object)SystemSettingSwitch, 3);
		}
	}

	private void SysContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (sysWarpWidth + 10.0 < ((FrameworkElement)SysContext).ActualWidth && viewModel.SysWarp)
		{
			viewModel.SysWarp = false;
			Grid.SetColumn((UIElement)(object)InputSourcePanel, 0);
			Grid.SetColumnSpan((UIElement)(object)InputSourcePanel, 1);
			Grid.SetColumn((UIElement)(object)SystemSettingCombobx, 1);
			Grid.SetColumnSpan((UIElement)(object)SystemSettingCombobx, 1);
			Grid.SetColumn((UIElement)(object)SystemSettingSwitch, 2);
			Grid.SetColumnSpan((UIElement)(object)SystemSettingSwitch, 1);
			Grid.SetRow((UIElement)(object)InputSourcePanel, 0);
			Grid.SetRowSpan((UIElement)(object)InputSourcePanel, 3);
			Grid.SetRow((UIElement)(object)SystemSettingCombobx, 0);
			Grid.SetRowSpan((UIElement)(object)SystemSettingCombobx, 3);
			Grid.SetRow((UIElement)(object)SystemSettingSwitch, 0);
			Grid.SetRowSpan((UIElement)(object)SystemSettingSwitch, 3);
		}
	}

	private void MSIOLEDCareContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (oledWarpWidth + 10.0 < ((FrameworkElement)MSIOLEDCareContext).ActualWidth && viewModel.OLEDWarp)
		{
			viewModel.OLEDWarp = false;
			Grid.SetColumn((UIElement)(object)ProtectNoticePanel, 0);
			Grid.SetColumnSpan((UIElement)(object)ProtectNoticePanel, 1);
			Grid.SetColumn((UIElement)(object)StaticScreenDetectionPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)StaticScreenDetectionPanel, 1);
			Grid.SetColumn((UIElement)(object)DetectionsPanel, 2);
			Grid.SetColumnSpan((UIElement)(object)DetectionsPanel, 1);
			Grid.SetColumn((UIElement)(object)V2DetectionsPanel, 3);
			Grid.SetColumnSpan((UIElement)(object)V2DetectionsPanel, 1);
			Grid.SetRow((UIElement)(object)ProtectNoticePanel, 0);
			Grid.SetRowSpan((UIElement)(object)ProtectNoticePanel, 4);
			Grid.SetRow((UIElement)(object)StaticScreenDetectionPanel, 0);
			Grid.SetRowSpan((UIElement)(object)StaticScreenDetectionPanel, 4);
			Grid.SetRow((UIElement)(object)DetectionsPanel, 0);
			Grid.SetRowSpan((UIElement)(object)DetectionsPanel, 4);
			Grid.SetRow((UIElement)(object)V2DetectionsPanel, 0);
			Grid.SetRowSpan((UIElement)(object)V2DetectionsPanel, 4);
		}
	}

	private void StaticScreenDetectionPanel_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)StaticScreenDetectionPanel).ActualWidth == OledColumn.ActualWidth && !viewModel.OLEDWarp)
		{
			viewModel.OLEDWarp = true;
			oledWarpWidth = ((FrameworkElement)MSIOLEDCareContext).ActualWidth;
			Grid.SetRow((UIElement)(object)ProtectNoticePanel, 0);
			Grid.SetRowSpan((UIElement)(object)ProtectNoticePanel, 1);
			Grid.SetRow((UIElement)(object)StaticScreenDetectionPanel, 1);
			Grid.SetRowSpan((UIElement)(object)StaticScreenDetectionPanel, 1);
			Grid.SetRow((UIElement)(object)DetectionsPanel, 2);
			Grid.SetRowSpan((UIElement)(object)DetectionsPanel, 1);
			Grid.SetRow((UIElement)(object)V2DetectionsPanel, 3);
			Grid.SetRowSpan((UIElement)(object)V2DetectionsPanel, 1);
			Grid.SetColumn((UIElement)(object)ProtectNoticePanel, 0);
			Grid.SetColumnSpan((UIElement)(object)ProtectNoticePanel, 4);
			Grid.SetColumn((UIElement)(object)StaticScreenDetectionPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)StaticScreenDetectionPanel, 4);
			Grid.SetColumn((UIElement)(object)DetectionsPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)DetectionsPanel, 4);
			Grid.SetColumn((UIElement)(object)V2DetectionsPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)V2DetectionsPanel, 4);
		}
	}

	private void PXPContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (viewModel.PXPWarpWidth + 20.0 < ((FrameworkElement)PXPContext).ActualWidth && viewModel.PXPWarp)
		{
			viewModel.PXPWarp = false;
			Grid.SetColumn((UIElement)(object)PXPSwitch, 0);
			Grid.SetColumnSpan((UIElement)(object)PXPSwitch, 1);
			Grid.SetColumn((UIElement)(object)PXPSettingPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)PXPSettingPanel, 1);
			Grid.SetRow((UIElement)(object)PXPSwitch, 0);
			Grid.SetRowSpan((UIElement)(object)PXPSwitch, 2);
			Grid.SetRow((UIElement)(object)PXPSettingPanel, 0);
			Grid.SetRowSpan((UIElement)(object)PXPSettingPanel, 2);
		}
		if (((FrameworkElement)PXPSwitch).ActualWidth > PXPColumn.ActualWidth && !viewModel.PXPWarp)
		{
			viewModel.PXPWarp = true;
			viewModel.PXPWarpWidth = ((FrameworkElement)PXPContext).ActualWidth;
			Grid.SetRow((UIElement)(object)PXPSwitch, 0);
			Grid.SetRowSpan((UIElement)(object)PXPSwitch, 1);
			Grid.SetRow((UIElement)(object)PXPSettingPanel, 1);
			Grid.SetRowSpan((UIElement)(object)PXPSettingPanel, 1);
			Grid.SetColumn((UIElement)(object)PXPSwitch, 0);
			Grid.SetColumnSpan((UIElement)(object)PXPSwitch, 2);
			Grid.SetColumn((UIElement)(object)PXPSettingPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)PXPSettingPanel, 2);
		}
	}

	private void PBPX4_Checked(object sender, RoutedEventArgs e)
	{
		switch (Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag))
		{
		case 2:
			viewModel.CurProfile.PIPPBP.P1Source.Visible = true;
			viewModel.CurProfile.PIPPBP.P2Source.Visible = true;
			viewModel.CurProfile.PIPPBP.P3Source.Visible = false;
			viewModel.CurProfile.PIPPBP.P4Source.Visible = false;
			break;
		case 3:
			viewModel.CurProfile.PIPPBP.P1Source.Visible = true;
			viewModel.CurProfile.PIPPBP.P2Source.Visible = true;
			viewModel.CurProfile.PIPPBP.P3Source.Visible = true;
			viewModel.CurProfile.PIPPBP.P4Source.Visible = false;
			break;
		case 4:
			viewModel.CurProfile.PIPPBP.P1Source.Visible = true;
			viewModel.CurProfile.PIPPBP.P2Source.Visible = true;
			viewModel.CurProfile.PIPPBP.P3Source.Visible = true;
			viewModel.CurProfile.PIPPBP.P4Source.Visible = true;
			break;
		}
	}

	private void PBPX4_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		int cmdValue = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue = cmdValue;
		viewModel.StartPBPX4();
		SyncModePIPPBPStatus();
	}

	private void SelectSourceAudioSwitch_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.SetFourSourceAudioSwitch();
	}

	private void ToggleButton_Checked(object sender, RoutedEventArgs e)
	{
		if (viewModel != null)
		{
			viewModel.CollaspeBtnText = LanguageProvider.FindString(LanguageProvider.ResourceType.Collaspeall);
		}
	}

	private void ToggleButton_Unchecked(object sender, RoutedEventArgs e)
	{
		if (viewModel != null)
		{
			viewModel.CollaspeBtnText = LanguageProvider.FindString(LanguageProvider.ResourceType.Expandall);
		}
	}

	private void ClockMin_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		if (num != clockMinID || clockMinValue == selectedIndex)
		{
			return;
		}
		RemoveEvent();
		viewModel.SetGameTimer(num);
		viewModel.CheckMinizeAlarmClock();
		if (((ToggleButton)AlarmClockSwitch).IsChecked == true)
		{
			viewModel.SetSelectedGameTimer(num);
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.SetAlarmClockInfo();
			viewModel.StartGameTimer();
			if (((Selector)GameTimerRbtnList).SelectedIndex != num - 1)
			{
				((Selector)GameTimerRbtnList).SelectedIndex = num - 1;
				preSelectAlarmClockIndex = num - 1;
			}
		}
		SyncAlarmClockStatus();
		OnProfileChanged();
		AddEvent();
	}

	private void ClockSec_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		clockSecID = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		clockSecValue = ((Selector)val).SelectedIndex;
	}

	private void ClockSec_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		if (num != clockSecID || clockSecValue == selectedIndex)
		{
			return;
		}
		RemoveEvent();
		viewModel.SetGameTimer(num);
		viewModel.CheckMinizeAlarmClock();
		if (((ToggleButton)AlarmClockSwitch).IsChecked == true)
		{
			viewModel.SetSelectedGameTimer(num);
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.SetAlarmClockInfo();
			viewModel.StartGameTimer();
			if (((Selector)GameTimerRbtnList).SelectedIndex != num - 1)
			{
				((Selector)GameTimerRbtnList).SelectedIndex = num - 1;
				preSelectAlarmClockIndex = num - 1;
			}
		}
		SyncAlarmClockStatus();
		OnProfileChanged();
		AddEvent();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/tabpage/control/standard/standardpagecontrol_gi.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Expected O, but got Unknown
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Expected O, but got Unknown
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Expected O, but got Unknown
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Expected O, but got Unknown
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Expected O, but got Unknown
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Expected O, but got Unknown
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Expected O, but got Unknown
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Expected O, but got Unknown
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Expected O, but got Unknown
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Expected O, but got Unknown
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Expected O, but got Unknown
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Expected O, but got Unknown
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Expected O, but got Unknown
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Expected O, but got Unknown
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Expected O, but got Unknown
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Expected O, but got Unknown
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0655: Expected O, but got Unknown
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Expected O, but got Unknown
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Expected O, but got Unknown
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Expected O, but got Unknown
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Expected O, but got Unknown
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Expected O, but got Unknown
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Expected O, but got Unknown
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Expected O, but got Unknown
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Expected O, but got Unknown
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Expected O, but got Unknown
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Expected O, but got Unknown
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Expected O, but got Unknown
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0737: Expected O, but got Unknown
		//IL_0744: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Expected O, but got Unknown
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Expected O, but got Unknown
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Expected O, but got Unknown
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Expected O, but got Unknown
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Expected O, but got Unknown
		//IL_078f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Expected O, but got Unknown
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Expected O, but got Unknown
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Expected O, but got Unknown
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Expected O, but got Unknown
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cd: Expected O, but got Unknown
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Expected O, but got Unknown
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Expected O, but got Unknown
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Expected O, but got Unknown
		//IL_0801: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Expected O, but got Unknown
		//IL_080e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Expected O, but got Unknown
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Expected O, but got Unknown
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Expected O, but got Unknown
		//IL_083f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0849: Expected O, but got Unknown
		//IL_0856: Unknown result type (might be due to invalid IL or missing references)
		//IL_0860: Expected O, but got Unknown
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_086d: Expected O, but got Unknown
		//IL_0870: Unknown result type (might be due to invalid IL or missing references)
		//IL_087a: Expected O, but got Unknown
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0887: Expected O, but got Unknown
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Expected O, but got Unknown
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b5: Expected O, but got Unknown
		//IL_08c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Expected O, but got Unknown
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Expected O, but got Unknown
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Expected O, but got Unknown
		//IL_08fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0907: Expected O, but got Unknown
		//IL_090a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Expected O, but got Unknown
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_092b: Expected O, but got Unknown
		//IL_092e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0938: Expected O, but got Unknown
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0945: Expected O, but got Unknown
		//IL_0948: Unknown result type (might be due to invalid IL or missing references)
		//IL_0952: Expected O, but got Unknown
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0969: Expected O, but got Unknown
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0976: Expected O, but got Unknown
		//IL_0979: Unknown result type (might be due to invalid IL or missing references)
		//IL_0983: Expected O, but got Unknown
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Expected O, but got Unknown
		//IL_0993: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Expected O, but got Unknown
		//IL_09a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09aa: Expected O, but got Unknown
		//IL_09ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b7: Expected O, but got Unknown
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c4: Expected O, but got Unknown
		//IL_09d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09db: Expected O, but got Unknown
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f2: Expected O, but got Unknown
		//IL_09f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Expected O, but got Unknown
		//IL_0a0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a16: Expected O, but got Unknown
		//IL_0a19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a23: Expected O, but got Unknown
		//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3a: Expected O, but got Unknown
		//IL_0a3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Expected O, but got Unknown
		//IL_0a54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Expected O, but got Unknown
		//IL_0a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6b: Expected O, but got Unknown
		//IL_0a78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a82: Expected O, but got Unknown
		//IL_0a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8f: Expected O, but got Unknown
		//IL_0a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa6: Expected O, but got Unknown
		//IL_0aa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab3: Expected O, but got Unknown
		//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac0: Expected O, but got Unknown
		//IL_0acd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad7: Expected O, but got Unknown
		//IL_0ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aee: Expected O, but got Unknown
		//IL_0afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b05: Expected O, but got Unknown
		//IL_0b36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Expected O, but got Unknown
		//IL_0b42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b58: Expected O, but got Unknown
		//IL_0b59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6f: Expected O, but got Unknown
		//IL_0b70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b86: Expected O, but got Unknown
		//IL_0b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b93: Expected O, but got Unknown
		//IL_0ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Expected O, but got Unknown
		//IL_0bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb7: Expected O, but got Unknown
		//IL_0bba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc4: Expected O, but got Unknown
		//IL_0bd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdb: Expected O, but got Unknown
		//IL_0bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be8: Expected O, but got Unknown
		//IL_0beb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf5: Expected O, but got Unknown
		//IL_0c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0c: Expected O, but got Unknown
		//IL_0c0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c19: Expected O, but got Unknown
		//IL_0c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c26: Expected O, but got Unknown
		//IL_0c33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3d: Expected O, but got Unknown
		//IL_0c4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c54: Expected O, but got Unknown
		//IL_0c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6b: Expected O, but got Unknown
		//IL_0c78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c82: Expected O, but got Unknown
		//IL_0c85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8f: Expected O, but got Unknown
		//IL_0c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Expected O, but got Unknown
		//IL_0ca9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb3: Expected O, but got Unknown
		//IL_0cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc0: Expected O, but got Unknown
		//IL_0ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd7: Expected O, but got Unknown
		//IL_0cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce4: Expected O, but got Unknown
		//IL_0ce7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf1: Expected O, but got Unknown
		//IL_0cf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfe: Expected O, but got Unknown
		//IL_0d01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0b: Expected O, but got Unknown
		//IL_0d18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d22: Expected O, but got Unknown
		//IL_0d25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2f: Expected O, but got Unknown
		//IL_0d3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d46: Expected O, but got Unknown
		//IL_0d49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d53: Expected O, but got Unknown
		//IL_0d56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d60: Expected O, but got Unknown
		//IL_0d6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Expected O, but got Unknown
		//IL_0d7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d84: Expected O, but got Unknown
		//IL_0d87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d91: Expected O, but got Unknown
		//IL_0d9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da8: Expected O, but got Unknown
		//IL_0dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Expected O, but got Unknown
		//IL_0dc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcc: Expected O, but got Unknown
		//IL_0dcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd9: Expected O, but got Unknown
		//IL_0ddc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de6: Expected O, but got Unknown
		//IL_0df3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfd: Expected O, but got Unknown
		//IL_0e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0a: Expected O, but got Unknown
		//IL_0e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e17: Expected O, but got Unknown
		//IL_0e24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2e: Expected O, but got Unknown
		//IL_0e31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3b: Expected O, but got Unknown
		//IL_0e3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e48: Expected O, but got Unknown
		//IL_0e55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5f: Expected O, but got Unknown
		//IL_0e6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e76: Expected O, but got Unknown
		//IL_0ea7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb1: Expected O, but got Unknown
		//IL_0eb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec9: Expected O, but got Unknown
		//IL_0ecc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed6: Expected O, but got Unknown
		//IL_0ee3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eed: Expected O, but got Unknown
		//IL_0efa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f04: Expected O, but got Unknown
		//IL_0f11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1b: Expected O, but got Unknown
		//IL_0f1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f28: Expected O, but got Unknown
		//IL_0f2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f35: Expected O, but got Unknown
		//IL_0f42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4c: Expected O, but got Unknown
		//IL_0f59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f63: Expected O, but got Unknown
		//IL_0f94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9e: Expected O, but got Unknown
		//IL_0fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fab: Expected O, but got Unknown
		//IL_0fb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc2: Expected O, but got Unknown
		//IL_0fcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd9: Expected O, but got Unknown
		//IL_100a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1014: Expected O, but got Unknown
		//IL_1017: Unknown result type (might be due to invalid IL or missing references)
		//IL_1021: Expected O, but got Unknown
		//IL_102e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1038: Expected O, but got Unknown
		//IL_103b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1045: Expected O, but got Unknown
		//IL_1047: Unknown result type (might be due to invalid IL or missing references)
		//IL_1053: Unknown result type (might be due to invalid IL or missing references)
		//IL_105d: Expected O, but got Unknown
		//IL_105e: Unknown result type (might be due to invalid IL or missing references)
		//IL_106a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1074: Expected O, but got Unknown
		//IL_1075: Unknown result type (might be due to invalid IL or missing references)
		//IL_1081: Unknown result type (might be due to invalid IL or missing references)
		//IL_108b: Expected O, but got Unknown
		//IL_108e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1098: Expected O, but got Unknown
		//IL_109a: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b0: Expected O, but got Unknown
		//IL_10b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c7: Expected O, but got Unknown
		//IL_10c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10de: Expected O, but got Unknown
		//IL_10e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10eb: Expected O, but got Unknown
		//IL_10ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1103: Expected O, but got Unknown
		//IL_1104: Unknown result type (might be due to invalid IL or missing references)
		//IL_1110: Unknown result type (might be due to invalid IL or missing references)
		//IL_111a: Expected O, but got Unknown
		//IL_111b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1127: Unknown result type (might be due to invalid IL or missing references)
		//IL_1131: Expected O, but got Unknown
		//IL_1134: Unknown result type (might be due to invalid IL or missing references)
		//IL_113e: Expected O, but got Unknown
		//IL_1141: Unknown result type (might be due to invalid IL or missing references)
		//IL_114b: Expected O, but got Unknown
		//IL_114d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1159: Unknown result type (might be due to invalid IL or missing references)
		//IL_1163: Expected O, but got Unknown
		//IL_1164: Unknown result type (might be due to invalid IL or missing references)
		//IL_1170: Unknown result type (might be due to invalid IL or missing references)
		//IL_117a: Expected O, but got Unknown
		//IL_117b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1187: Unknown result type (might be due to invalid IL or missing references)
		//IL_1191: Expected O, but got Unknown
		//IL_1194: Unknown result type (might be due to invalid IL or missing references)
		//IL_119e: Expected O, but got Unknown
		//IL_11a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b6: Expected O, but got Unknown
		//IL_11b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c3: Expected O, but got Unknown
		//IL_11d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11da: Expected O, but got Unknown
		//IL_11e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f1: Expected O, but got Unknown
		//IL_11f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fe: Expected O, but got Unknown
		//IL_120b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1215: Expected O, but got Unknown
		//IL_1222: Unknown result type (might be due to invalid IL or missing references)
		//IL_122c: Expected O, but got Unknown
		//IL_122f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1239: Expected O, but got Unknown
		//IL_1246: Unknown result type (might be due to invalid IL or missing references)
		//IL_1250: Expected O, but got Unknown
		//IL_125d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1267: Expected O, but got Unknown
		//IL_126a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1274: Expected O, but got Unknown
		//IL_1281: Unknown result type (might be due to invalid IL or missing references)
		//IL_128b: Expected O, but got Unknown
		//IL_1298: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a2: Expected O, but got Unknown
		//IL_12a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_12af: Expected O, but got Unknown
		//IL_12bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c6: Expected O, but got Unknown
		//IL_12d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12dd: Expected O, but got Unknown
		//IL_12e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ea: Expected O, but got Unknown
		//IL_12f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1301: Expected O, but got Unknown
		//IL_130e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1318: Expected O, but got Unknown
		//IL_131b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1325: Expected O, but got Unknown
		//IL_1327: Unknown result type (might be due to invalid IL or missing references)
		//IL_1333: Unknown result type (might be due to invalid IL or missing references)
		//IL_133d: Expected O, but got Unknown
		//IL_133e: Unknown result type (might be due to invalid IL or missing references)
		//IL_134a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1354: Expected O, but got Unknown
		//IL_1355: Unknown result type (might be due to invalid IL or missing references)
		//IL_1361: Unknown result type (might be due to invalid IL or missing references)
		//IL_136b: Expected O, but got Unknown
		//IL_136e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1378: Expected O, but got Unknown
		//IL_137a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1386: Unknown result type (might be due to invalid IL or missing references)
		//IL_1390: Expected O, but got Unknown
		//IL_1393: Unknown result type (might be due to invalid IL or missing references)
		//IL_139d: Expected O, but got Unknown
		//IL_13aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b4: Expected O, but got Unknown
		//IL_13c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13cb: Expected O, but got Unknown
		//IL_13ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d8: Expected O, but got Unknown
		//IL_13e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ef: Expected O, but got Unknown
		//IL_13fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1406: Expected O, but got Unknown
		//IL_1409: Unknown result type (might be due to invalid IL or missing references)
		//IL_1413: Expected O, but got Unknown
		//IL_1420: Unknown result type (might be due to invalid IL or missing references)
		//IL_142a: Expected O, but got Unknown
		//IL_1437: Unknown result type (might be due to invalid IL or missing references)
		//IL_1441: Expected O, but got Unknown
		//IL_1444: Unknown result type (might be due to invalid IL or missing references)
		//IL_144e: Expected O, but got Unknown
		//IL_145b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1465: Expected O, but got Unknown
		//IL_1472: Unknown result type (might be due to invalid IL or missing references)
		//IL_147c: Expected O, but got Unknown
		//IL_147f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1489: Expected O, but got Unknown
		//IL_1496: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a0: Expected O, but got Unknown
		//IL_14ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b7: Expected O, but got Unknown
		//IL_14ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c4: Expected O, but got Unknown
		//IL_14d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14db: Expected O, but got Unknown
		//IL_14e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f2: Expected O, but got Unknown
		//IL_14f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ff: Expected O, but got Unknown
		//IL_150c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1516: Expected O, but got Unknown
		//IL_1523: Unknown result type (might be due to invalid IL or missing references)
		//IL_152d: Expected O, but got Unknown
		//IL_155e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1568: Expected O, but got Unknown
		//IL_156b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1575: Expected O, but got Unknown
		//IL_1577: Unknown result type (might be due to invalid IL or missing references)
		//IL_1583: Unknown result type (might be due to invalid IL or missing references)
		//IL_158d: Expected O, but got Unknown
		//IL_158e: Unknown result type (might be due to invalid IL or missing references)
		//IL_159a: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a4: Expected O, but got Unknown
		//IL_15a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bb: Expected O, but got Unknown
		//IL_15be: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c8: Expected O, but got Unknown
		//IL_15cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d5: Expected O, but got Unknown
		//IL_15d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e2: Expected O, but got Unknown
		//IL_15ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f9: Expected O, but got Unknown
		//IL_1606: Unknown result type (might be due to invalid IL or missing references)
		//IL_1610: Expected O, but got Unknown
		//IL_1613: Unknown result type (might be due to invalid IL or missing references)
		//IL_161d: Expected O, but got Unknown
		//IL_162a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1634: Expected O, but got Unknown
		//IL_1637: Unknown result type (might be due to invalid IL or missing references)
		//IL_1641: Expected O, but got Unknown
		//IL_164e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1658: Expected O, but got Unknown
		//IL_1665: Unknown result type (might be due to invalid IL or missing references)
		//IL_166f: Expected O, but got Unknown
		//IL_16a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_16aa: Expected O, but got Unknown
		//IL_16b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c1: Expected O, but got Unknown
		//IL_16ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d8: Expected O, but got Unknown
		//IL_16e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ef: Expected O, but got Unknown
		//IL_1720: Unknown result type (might be due to invalid IL or missing references)
		//IL_172a: Expected O, but got Unknown
		//IL_172c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1738: Unknown result type (might be due to invalid IL or missing references)
		//IL_1742: Expected O, but got Unknown
		//IL_1745: Unknown result type (might be due to invalid IL or missing references)
		//IL_174f: Expected O, but got Unknown
		//IL_175c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1766: Expected O, but got Unknown
		//IL_1773: Unknown result type (might be due to invalid IL or missing references)
		//IL_177d: Expected O, but got Unknown
		//IL_1780: Unknown result type (might be due to invalid IL or missing references)
		//IL_178a: Expected O, but got Unknown
		//IL_1797: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a1: Expected O, but got Unknown
		//IL_17ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b8: Expected O, but got Unknown
		//IL_17bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c5: Expected O, but got Unknown
		//IL_17d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_17dc: Expected O, but got Unknown
		//IL_17e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f3: Expected O, but got Unknown
		//IL_17f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1800: Expected O, but got Unknown
		//IL_1803: Unknown result type (might be due to invalid IL or missing references)
		//IL_180d: Expected O, but got Unknown
		//IL_181a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1824: Expected O, but got Unknown
		//IL_1831: Unknown result type (might be due to invalid IL or missing references)
		//IL_183b: Expected O, but got Unknown
		//IL_186c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1876: Expected O, but got Unknown
		//IL_1879: Unknown result type (might be due to invalid IL or missing references)
		//IL_1883: Expected O, but got Unknown
		//IL_1890: Unknown result type (might be due to invalid IL or missing references)
		//IL_189a: Expected O, but got Unknown
		//IL_18a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b1: Expected O, but got Unknown
		//IL_18be: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c8: Expected O, but got Unknown
		//IL_18d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_18df: Expected O, but got Unknown
		//IL_18e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ec: Expected O, but got Unknown
		//IL_18f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1903: Expected O, but got Unknown
		//IL_1906: Unknown result type (might be due to invalid IL or missing references)
		//IL_1910: Expected O, but got Unknown
		//IL_191d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1927: Expected O, but got Unknown
		//IL_192a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1934: Expected O, but got Unknown
		//IL_1937: Unknown result type (might be due to invalid IL or missing references)
		//IL_1941: Expected O, but got Unknown
		//IL_1944: Unknown result type (might be due to invalid IL or missing references)
		//IL_194e: Expected O, but got Unknown
		//IL_1950: Unknown result type (might be due to invalid IL or missing references)
		//IL_195c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1966: Expected O, but got Unknown
		//IL_1969: Unknown result type (might be due to invalid IL or missing references)
		//IL_1973: Expected O, but got Unknown
		//IL_1976: Unknown result type (might be due to invalid IL or missing references)
		//IL_1980: Expected O, but got Unknown
		//IL_198d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1997: Expected O, but got Unknown
		//IL_19a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ae: Expected O, but got Unknown
		//IL_19b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_19bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c6: Expected O, but got Unknown
		//IL_19c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_19de: Expected O, but got Unknown
		//IL_19e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_19eb: Expected O, but got Unknown
		//IL_19ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f8: Expected O, but got Unknown
		//IL_19fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a05: Expected O, but got Unknown
		//IL_1a08: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a12: Expected O, but got Unknown
		//IL_1a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a29: Expected O, but got Unknown
		//IL_1a36: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a40: Expected O, but got Unknown
		//IL_1a43: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a4d: Expected O, but got Unknown
		//IL_1a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a64: Expected O, but got Unknown
		//IL_1a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a7b: Expected O, but got Unknown
		//IL_1a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a88: Expected O, but got Unknown
		//IL_1a95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9f: Expected O, but got Unknown
		//IL_1aac: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab6: Expected O, but got Unknown
		//IL_1ab9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac3: Expected O, but got Unknown
		//IL_1ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad0: Expected O, but got Unknown
		//IL_1add: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae7: Expected O, but got Unknown
		//IL_1af4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1afe: Expected O, but got Unknown
		//IL_1b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b39: Expected O, but got Unknown
		//IL_1b3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b46: Expected O, but got Unknown
		//IL_1b53: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b5d: Expected O, but got Unknown
		//IL_1b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b74: Expected O, but got Unknown
		//IL_1ba5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1baf: Expected O, but got Unknown
		//IL_1bbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc6: Expected O, but got Unknown
		//IL_1bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bdd: Expected O, but got Unknown
		//IL_1c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c18: Expected O, but got Unknown
		//IL_1c1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c25: Expected O, but got Unknown
		//IL_1c32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3c: Expected O, but got Unknown
		//IL_1c49: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c53: Expected O, but got Unknown
		//IL_1c84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c8e: Expected O, but got Unknown
		//IL_1c9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca5: Expected O, but got Unknown
		//IL_1cb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cbc: Expected O, but got Unknown
		//IL_1ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf7: Expected O, but got Unknown
		//IL_1d04: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d0e: Expected O, but got Unknown
		//IL_1d1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d25: Expected O, but got Unknown
		//IL_1d56: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d60: Expected O, but got Unknown
		//IL_1d6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d77: Expected O, but got Unknown
		//IL_1d84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8e: Expected O, but got Unknown
		//IL_1dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dc9: Expected O, but got Unknown
		//IL_1dcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dd6: Expected O, but got Unknown
		//IL_1de3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ded: Expected O, but got Unknown
		//IL_1dfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e04: Expected O, but got Unknown
		//IL_1e35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e3f: Expected O, but got Unknown
		//IL_1e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e56: Expected O, but got Unknown
		//IL_1e58: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e64: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e6e: Expected O, but got Unknown
		//IL_1e71: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e7b: Expected O, but got Unknown
		//IL_1e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e92: Expected O, but got Unknown
		//IL_1e95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9f: Expected O, but got Unknown
		//IL_1eac: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eb6: Expected O, but got Unknown
		//IL_1eb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec3: Expected O, but got Unknown
		//IL_1ed0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eda: Expected O, but got Unknown
		//IL_1edd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee7: Expected O, but got Unknown
		//IL_1ef4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1efe: Expected O, but got Unknown
		//IL_1f01: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f0b: Expected O, but got Unknown
		//IL_1f0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f18: Expected O, but got Unknown
		//IL_1f25: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f2f: Expected O, but got Unknown
		//IL_1f3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f46: Expected O, but got Unknown
		//IL_1f77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f81: Expected O, but got Unknown
		//IL_1f8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f98: Expected O, but got Unknown
		//IL_1fa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1faf: Expected O, but got Unknown
		//IL_1fe0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fea: Expected O, but got Unknown
		//IL_1ff7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2001: Expected O, but got Unknown
		//IL_200e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2018: Expected O, but got Unknown
		//IL_2049: Unknown result type (might be due to invalid IL or missing references)
		//IL_2053: Expected O, but got Unknown
		//IL_2056: Unknown result type (might be due to invalid IL or missing references)
		//IL_2060: Expected O, but got Unknown
		//IL_206d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2077: Expected O, but got Unknown
		//IL_2084: Unknown result type (might be due to invalid IL or missing references)
		//IL_208e: Expected O, but got Unknown
		//IL_209b: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a5: Expected O, but got Unknown
		//IL_20b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_20bc: Expected O, but got Unknown
		//IL_20bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c9: Expected O, but got Unknown
		//IL_20d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e0: Expected O, but got Unknown
		//IL_20e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ed: Expected O, but got Unknown
		//IL_20fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2104: Expected O, but got Unknown
		//IL_2107: Unknown result type (might be due to invalid IL or missing references)
		//IL_2111: Expected O, but got Unknown
		//IL_2114: Unknown result type (might be due to invalid IL or missing references)
		//IL_211e: Expected O, but got Unknown
		//IL_2121: Unknown result type (might be due to invalid IL or missing references)
		//IL_212b: Expected O, but got Unknown
		//IL_2138: Unknown result type (might be due to invalid IL or missing references)
		//IL_2142: Expected O, but got Unknown
		//IL_214f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2159: Expected O, but got Unknown
		//IL_218a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2194: Expected O, but got Unknown
		//IL_21a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ab: Expected O, but got Unknown
		//IL_21b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c2: Expected O, but got Unknown
		//IL_21f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fd: Expected O, but got Unknown
		//IL_2200: Unknown result type (might be due to invalid IL or missing references)
		//IL_220a: Expected O, but got Unknown
		//IL_2217: Unknown result type (might be due to invalid IL or missing references)
		//IL_2221: Expected O, but got Unknown
		//IL_2224: Unknown result type (might be due to invalid IL or missing references)
		//IL_222e: Expected O, but got Unknown
		//IL_223b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2245: Expected O, but got Unknown
		//IL_2248: Unknown result type (might be due to invalid IL or missing references)
		//IL_2252: Expected O, but got Unknown
		//IL_225f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2269: Expected O, but got Unknown
		//IL_226c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2276: Expected O, but got Unknown
		//IL_2279: Unknown result type (might be due to invalid IL or missing references)
		//IL_2283: Expected O, but got Unknown
		//IL_2290: Unknown result type (might be due to invalid IL or missing references)
		//IL_229a: Expected O, but got Unknown
		//IL_229d: Unknown result type (might be due to invalid IL or missing references)
		//IL_22a7: Expected O, but got Unknown
		//IL_22b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_22be: Expected O, but got Unknown
		//IL_22c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_22cb: Expected O, but got Unknown
		//IL_22d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e2: Expected O, but got Unknown
		//IL_22ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_22f9: Expected O, but got Unknown
		//IL_232a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2334: Expected O, but got Unknown
		//IL_2341: Unknown result type (might be due to invalid IL or missing references)
		//IL_234b: Expected O, but got Unknown
		//IL_2358: Unknown result type (might be due to invalid IL or missing references)
		//IL_2362: Expected O, but got Unknown
		//IL_2393: Unknown result type (might be due to invalid IL or missing references)
		//IL_239d: Expected O, but got Unknown
		//IL_23aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_23b4: Expected O, but got Unknown
		//IL_23c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_23cb: Expected O, but got Unknown
		//IL_23fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2406: Expected O, but got Unknown
		//IL_2409: Unknown result type (might be due to invalid IL or missing references)
		//IL_2413: Expected O, but got Unknown
		//IL_2420: Unknown result type (might be due to invalid IL or missing references)
		//IL_242a: Expected O, but got Unknown
		//IL_242d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2437: Expected O, but got Unknown
		//IL_2444: Unknown result type (might be due to invalid IL or missing references)
		//IL_244e: Expected O, but got Unknown
		//IL_245b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2465: Expected O, but got Unknown
		//IL_2496: Unknown result type (might be due to invalid IL or missing references)
		//IL_24a0: Expected O, but got Unknown
		//IL_24ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_24b7: Expected O, but got Unknown
		//IL_24ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c4: Expected O, but got Unknown
		//IL_24d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_24db: Expected O, but got Unknown
		//IL_24e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_24f2: Expected O, but got Unknown
		//IL_2523: Unknown result type (might be due to invalid IL or missing references)
		//IL_252d: Expected O, but got Unknown
		//IL_253a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2544: Expected O, but got Unknown
		//IL_2547: Unknown result type (might be due to invalid IL or missing references)
		//IL_2551: Expected O, but got Unknown
		//IL_255e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2568: Expected O, but got Unknown
		//IL_2575: Unknown result type (might be due to invalid IL or missing references)
		//IL_257f: Expected O, but got Unknown
		//IL_25b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_25ba: Expected O, but got Unknown
		//IL_25bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_25c7: Expected O, but got Unknown
		//IL_25d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_25de: Expected O, but got Unknown
		//IL_25e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_25eb: Expected O, but got Unknown
		//IL_25f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2602: Expected O, but got Unknown
		//IL_260f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2619: Expected O, but got Unknown
		//IL_264a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2654: Expected O, but got Unknown
		//IL_2657: Unknown result type (might be due to invalid IL or missing references)
		//IL_2661: Expected O, but got Unknown
		//IL_266e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2678: Expected O, but got Unknown
		//IL_2685: Unknown result type (might be due to invalid IL or missing references)
		//IL_268f: Expected O, but got Unknown
		//IL_269c: Unknown result type (might be due to invalid IL or missing references)
		//IL_26a6: Expected O, but got Unknown
		//IL_26b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_26bd: Expected O, but got Unknown
		//IL_26c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_26ca: Expected O, but got Unknown
		//IL_26d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_26e1: Expected O, but got Unknown
		//IL_26e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_26ee: Expected O, but got Unknown
		//IL_26f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_26fb: Expected O, but got Unknown
		//IL_26fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2708: Expected O, but got Unknown
		//IL_270b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2715: Expected O, but got Unknown
		//IL_2722: Unknown result type (might be due to invalid IL or missing references)
		//IL_272c: Expected O, but got Unknown
		//IL_2739: Unknown result type (might be due to invalid IL or missing references)
		//IL_2743: Expected O, but got Unknown
		//IL_2750: Unknown result type (might be due to invalid IL or missing references)
		//IL_275a: Expected O, but got Unknown
		//IL_2767: Unknown result type (might be due to invalid IL or missing references)
		//IL_2771: Expected O, but got Unknown
		//IL_2774: Unknown result type (might be due to invalid IL or missing references)
		//IL_277e: Expected O, but got Unknown
		//IL_278b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2795: Expected O, but got Unknown
		//IL_2798: Unknown result type (might be due to invalid IL or missing references)
		//IL_27a2: Expected O, but got Unknown
		//IL_27a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_27af: Expected O, but got Unknown
		//IL_27b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_27bc: Expected O, but got Unknown
		//IL_27bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_27c9: Expected O, but got Unknown
		//IL_27cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_27d6: Expected O, but got Unknown
		//IL_27e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ed: Expected O, but got Unknown
		//IL_27fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2804: Expected O, but got Unknown
		//IL_2811: Unknown result type (might be due to invalid IL or missing references)
		//IL_281b: Expected O, but got Unknown
		//IL_2828: Unknown result type (might be due to invalid IL or missing references)
		//IL_2832: Expected O, but got Unknown
		//IL_2835: Unknown result type (might be due to invalid IL or missing references)
		//IL_283f: Expected O, but got Unknown
		//IL_284c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2856: Expected O, but got Unknown
		//IL_2859: Unknown result type (might be due to invalid IL or missing references)
		//IL_2863: Expected O, but got Unknown
		//IL_2870: Unknown result type (might be due to invalid IL or missing references)
		//IL_287a: Expected O, but got Unknown
		//IL_287d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2887: Expected O, but got Unknown
		//IL_288a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2894: Expected O, but got Unknown
		//IL_28a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_28ab: Expected O, but got Unknown
		//IL_28ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_28b8: Expected O, but got Unknown
		//IL_28c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_28cf: Expected O, but got Unknown
		//IL_28dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_28e6: Expected O, but got Unknown
		//IL_28f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_28fd: Expected O, but got Unknown
		//IL_292e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2938: Expected O, but got Unknown
		//IL_293b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2945: Expected O, but got Unknown
		//IL_2952: Unknown result type (might be due to invalid IL or missing references)
		//IL_295c: Expected O, but got Unknown
		//IL_295f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2969: Expected O, but got Unknown
		//IL_296c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2976: Expected O, but got Unknown
		//IL_2979: Unknown result type (might be due to invalid IL or missing references)
		//IL_2983: Expected O, but got Unknown
		//IL_2986: Unknown result type (might be due to invalid IL or missing references)
		//IL_2990: Expected O, but got Unknown
		//IL_299d: Unknown result type (might be due to invalid IL or missing references)
		//IL_29a7: Expected O, but got Unknown
		//IL_29b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_29be: Expected O, but got Unknown
		//IL_29cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_29d5: Expected O, but got Unknown
		//IL_2a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a10: Expected O, but got Unknown
		//IL_2a1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a27: Expected O, but got Unknown
		//IL_2a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a3e: Expected O, but got Unknown
		//IL_2a4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a55: Expected O, but got Unknown
		//IL_2a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a90: Expected O, but got Unknown
		//IL_2a9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aa7: Expected O, but got Unknown
		//IL_2ab4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2abe: Expected O, but got Unknown
		//IL_2acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ad5: Expected O, but got Unknown
		//IL_2b06: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b10: Expected O, but got Unknown
		//IL_2b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b1d: Expected O, but got Unknown
		//IL_2b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b34: Expected O, but got Unknown
		//IL_2b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b4b: Expected O, but got Unknown
		//IL_2b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b62: Expected O, but got Unknown
		//IL_2b93: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b9d: Expected O, but got Unknown
		//IL_2ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2baa: Expected O, but got Unknown
		//IL_2bb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bc1: Expected O, but got Unknown
		//IL_2bce: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bd8: Expected O, but got Unknown
		//IL_2be5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bef: Expected O, but got Unknown
		//IL_2c20: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c2a: Expected O, but got Unknown
		//IL_2c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c41: Expected O, but got Unknown
		//IL_2c4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c58: Expected O, but got Unknown
		//IL_2c65: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c6f: Expected O, but got Unknown
		//IL_2ca0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2caa: Expected O, but got Unknown
		//IL_2cad: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cb7: Expected O, but got Unknown
		//IL_2cba: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cc4: Expected O, but got Unknown
		//IL_2cd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cdb: Expected O, but got Unknown
		//IL_2cde: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ce8: Expected O, but got Unknown
		//IL_2ceb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cf5: Expected O, but got Unknown
		//IL_2d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d0c: Expected O, but got Unknown
		//IL_2d0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d19: Expected O, but got Unknown
		//IL_2d1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d26: Expected O, but got Unknown
		//IL_2d33: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d3d: Expected O, but got Unknown
		//IL_2d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d4a: Expected O, but got Unknown
		//IL_2d4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d57: Expected O, but got Unknown
		//IL_2d64: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d6e: Expected O, but got Unknown
		//IL_2d71: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d7b: Expected O, but got Unknown
		//IL_2d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d88: Expected O, but got Unknown
		//IL_2d95: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d9f: Expected O, but got Unknown
		//IL_2da2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dac: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			MonitorControlWindow = (StandardPageControl_GI)target;
			((FrameworkElement)MonitorControlWindow).Loaded += new RoutedEventHandler(UserControl_Loaded);
			((FrameworkElement)MonitorControlWindow).SizeChanged += new SizeChangedEventHandler(MonitorControlWindow_SizeChanged);
			break;
		case 2:
			MonitorControlBg = (Grid)target;
			break;
		case 3:
			ChangePositionBtn = (CheckBox)target;
			((ToggleButton)ChangePositionBtn).Checked += new RoutedEventHandler(ChangePositionBtn_Checked);
			((ToggleButton)ChangePositionBtn).Unchecked += new RoutedEventHandler(ChangePositionBtn_Unchecked);
			break;
		case 4:
			RestoreBtn = (Button)target;
			((ButtonBase)RestoreBtn).Click += new RoutedEventHandler(RestoreBtn_Click);
			break;
		case 5:
			ImportProfileBtn = (Button)target;
			((ButtonBase)ImportProfileBtn).Click += new RoutedEventHandler(ImportProfileBtn_Click);
			break;
		case 6:
			ExportProfileBtn = (Button)target;
			((ButtonBase)ExportProfileBtn).Click += new RoutedEventHandler(ExportProfileBtn_Click);
			break;
		case 7:
			ModeCombobox = (ComboBox)target;
			ModeCombobox.DropDownOpened += ComboBox_DropDownOpened_1;
			ModeCombobox.DropDownClosed += ComboBox_DropDownClosed_1;
			break;
		case 8:
			((ButtonBase)(ToggleButton)target).Click += new RoutedEventHandler(ToggleButton_Click);
			((ToggleButton)target).Checked += new RoutedEventHandler(ToggleButton_Checked);
			((ToggleButton)target).Unchecked += new RoutedEventHandler(ToggleButton_Unchecked);
			break;
		case 9:
			MainView = (ListView)target;
			((UIElement)MainView).MouseLeave += new MouseEventHandler(MainView_MouseLeave);
			break;
		case 10:
			AI_NavigatorPanel = (Grid)target;
			((UIElement)AI_NavigatorPanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)AI_NavigatorPanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)AI_NavigatorPanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)AI_NavigatorPanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 11:
			AINTB = (ToggleButton)target;
			((ButtonBase)AINTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 12:
			AINContext = (Grid)target;
			((FrameworkElement)AINContext).SizeChanged += new SizeChangedEventHandler(AINContext_SizeChanged);
			break;
		case 13:
			AINColumn1 = (ColumnDefinition)target;
			break;
		case 14:
			SmartCrosshairPanel = (Grid)target;
			((FrameworkElement)SmartCrosshairPanel).SizeChanged += new SizeChangedEventHandler(SmartCrosshairPanel_SizeChanged);
			break;
		case 15:
			CrosshairStartBtn = (CheckBox)target;
			((ButtonBase)CrosshairStartBtn).Click += new RoutedEventHandler(CrosshairStartBtn_Click);
			break;
		case 31:
			CrosshairVPanel = (ListView)target;
			break;
		case 33:
			SmartCrosshairColorPanel = (StackPanel)target;
			break;
		case 34:
			SmartCrosshairColorList = (ListView)target;
			break;
		case 35:
			AINBorder = (Border)target;
			break;
		case 36:
			AI_DualModeBorder = (StackPanel)target;
			break;
		case 38:
			DualModeContent = (StackPanel)target;
			break;
		case 39:
			DualModeList = (ListView)target;
			break;
		case 40:
			AINFunction = (StackPanel)target;
			break;
		case 41:
			AIVisionBorder = (Grid)target;
			break;
		case 42:
			AIVisionCbx = (CheckBox)target;
			((ButtonBase)AIVisionCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 43:
			GIItemPanel = (StackPanel)target;
			break;
		case 44:
			AmbientRGBCbx = (CheckBox)target;
			((ButtonBase)AmbientRGBCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 45:
			SoundTuneCbx = (CheckBox)target;
			((ButtonBase)SoundTuneCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 46:
			AutoBrightnessControl = (ListView)target;
			break;
		case 49:
			AINSelected = (Border)target;
			break;
		case 50:
			GamingFeaturePanel = (Grid)target;
			((UIElement)GamingFeaturePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)GamingFeaturePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)GamingFeaturePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)GamingFeaturePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 51:
			GFTB = (ToggleButton)target;
			((ButtonBase)GFTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 52:
			GFContext = (Grid)target;
			((FrameworkElement)GFContext).SizeChanged += new SizeChangedEventHandler(GFContext_SizeChanged);
			break;
		case 53:
			GFColumn = (ColumnDefinition)target;
			break;
		case 54:
			OptixScopePanel = (StackPanel)target;
			break;
		case 55:
			OptixScopeSwitch = (CheckBox)target;
			((ButtonBase)OptixScopeSwitch).Click += new RoutedEventHandler(OptixScopeSwitch_Click);
			break;
		case 57:
			ScopeSizeList = (ListView)target;
			break;
		case 58:
			ScopeRatioList = (ListView)target;
			break;
		case 59:
			GFSplit1 = (Border)target;
			break;
		case 60:
			KVMPanel = (Grid)target;
			break;
		case 61:
			KVMList = (ListView)target;
			break;
		case 62:
			KVMSettingPanel = (StackPanel)target;
			break;
		case 64:
			KVMCombobox = (ComboBox)target;
			((UIElement)KVMCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)KVMCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			break;
		case 65:
			HDMI1KVMSelection = (CheckBox)target;
			((UIElement)HDMI1KVMSelection).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(KVMSettingCbx_PreviewMouseLeftButtonDown);
			break;
		case 66:
			HDMI2KVMSelection = (CheckBox)target;
			((UIElement)HDMI2KVMSelection).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(KVMSettingCbx_PreviewMouseLeftButtonDown);
			break;
		case 67:
			DPKVMSelection = (CheckBox)target;
			((UIElement)DPKVMSelection).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(KVMSettingCbx_PreviewMouseLeftButtonDown);
			break;
		case 68:
			TypeCKVMSelection = (CheckBox)target;
			((UIElement)TypeCKVMSelection).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(KVMSettingCbx_PreviewMouseLeftButtonDown);
			break;
		case 69:
			GFFunctions = (StackPanel)target;
			((FrameworkElement)GFFunctions).SizeChanged += new SizeChangedEventHandler(GFFunctions_SizeChanged);
			break;
		case 70:
			NightVisionPanel = (StackPanel)target;
			break;
		case 71:
			NightVisionCombobox = (ComboBox)target;
			((UIElement)NightVisionCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)NightVisionCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)NightVisionCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			NightVisionCombobox.DropDownOpened += Combobox_DropDownOpened;
			NightVisionCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 72:
			BlackTunerPanel = (StackPanel)target;
			break;
		case 73:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 74:
			AdaptiveSyncBtn = (CheckBox)target;
			((ButtonBase)AdaptiveSyncBtn).Click += new RoutedEventHandler(AdaptiveSyncBtn_Click);
			break;
		case 75:
			DSCPanel = (Grid)target;
			break;
		case 76:
			DSCCbx = (CheckBox)target;
			((ButtonBase)DSCCbx).Click += new RoutedEventHandler(DSCCbx_Click);
			break;
		case 77:
			ZeroLatencyPanel = (StackPanel)target;
			break;
		case 78:
			ZeroLatencyCbx = (CheckBox)target;
			((ButtonBase)ZeroLatencyCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 79:
			GFSelected = (Border)target;
			break;
		case 80:
			ImagePanel = (Grid)target;
			((UIElement)ImagePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)ImagePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)ImagePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)ImagePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 81:
			ImageTB = (ToggleButton)target;
			((ButtonBase)ImageTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 82:
			MonitorPanel = (StackPanel)target;
			break;
		case 83:
			ImageContext = (Grid)target;
			((FrameworkElement)ImageContext).SizeChanged += new SizeChangedEventHandler(ImageContext_SizeChanged);
			break;
		case 84:
			ImageColumn = (ColumnDefinition)target;
			break;
		case 85:
			ImageSwitchs = (Grid)target;
			break;
		case 86:
			MPRTPanel = (StackPanel)target;
			break;
		case 87:
			MPRTCbx = (CheckBox)target;
			((ButtonBase)MPRTCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 88:
			LowBlueCbx = (CheckBox)target;
			((ButtonBase)LowBlueCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 89:
			HDCRPanel = (StackPanel)target;
			break;
		case 90:
			HDCRCbx = (CheckBox)target;
			((ButtonBase)HDCRCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 91:
			LocalDimmingSBXPanel = (StackPanel)target;
			break;
		case 92:
			LocalDimmingCbx = (CheckBox)target;
			((ButtonBase)LocalDimmingCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 93:
			DPOverClockingCbx = (CheckBox)target;
			((ButtonBase)DPOverClockingCbx).Click += new RoutedEventHandler(DPOverClockingCbx_Click);
			break;
		case 94:
			TypeCPDChargePanel = (StackPanel)target;
			break;
		case 95:
			TypeCPDChargeCbx = (CheckBox)target;
			((ButtonBase)TypeCPDChargeCbx).Click += new RoutedEventHandler(TypeCPDChargeCbx_Click);
			break;
		case 96:
			BrightnessUniformityPanel = (Grid)target;
			break;
		case 97:
			BrightnessUniformityCbx = (CheckBox)target;
			((ButtonBase)BrightnessUniformityCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 98:
			LocalDimmingPanel = (StackPanel)target;
			break;
		case 99:
			LocalDimmingCombobox = (ComboBox)target;
			((UIElement)LocalDimmingCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)LocalDimmingCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			LocalDimmingCombobox.DropDownOpened += Combobox_DropDownOpened;
			LocalDimmingCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 100:
			LocalDimmingCustomBtn = (ToggleButton)target;
			break;
		case 101:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 102:
			LocalDimmingCustomSlider = (Slider)target;
			((UIElement)LocalDimmingCustomSlider).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)LocalDimmingCustomSlider).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)LocalDimmingCustomSlider).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 103:
			HDMIPanel = (StackPanel)target;
			break;
		case 104:
			HDMIFunctionCombobox = (ComboBox)target;
			((UIElement)HDMIFunctionCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)HDMIFunctionCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			HDMIFunctionCombobox.DropDownOpened += Combobox_DropDownOpened;
			HDMIFunctionCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 105:
			DisplayHDRPanel = (StackPanel)target;
			break;
		case 106:
			DisplayHDRCombobox = (ComboBox)target;
			((UIElement)DisplayHDRCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)DisplayHDRCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			DisplayHDRCombobox.DropDownOpened += Combobox_DropDownOpened;
			DisplayHDRCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 107:
			ImageSplit1 = (Border)target;
			break;
		case 108:
			ImageSlider = (Grid)target;
			((FrameworkElement)ImageSlider).SizeChanged += new SizeChangedEventHandler(ImageSlider_SizeChanged);
			break;
		case 109:
			BrightnessPanel = (StackPanel)target;
			break;
		case 110:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 111:
			ContrastPanel = (StackPanel)target;
			break;
		case 112:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 113:
			SharpnessPanel = (StackPanel)target;
			break;
		case 114:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 115:
			ColorSettingPanel = (StackPanel)target;
			break;
		case 116:
			SaturationPanel = (StackPanel)target;
			break;
		case 117:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 118:
			SaturationCustomBtn = (ToggleButton)target;
			break;
		case 119:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 120:
			SaturationR = (Slider)target;
			((UIElement)SaturationR).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)SaturationR).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 121:
			SaturationG = (Slider)target;
			((UIElement)SaturationG).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)SaturationG).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 122:
			SaturationB = (Slider)target;
			((UIElement)SaturationB).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)SaturationB).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 123:
			SaturationC = (Slider)target;
			((UIElement)SaturationC).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)SaturationC).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 124:
			SaturationM = (Slider)target;
			((UIElement)SaturationM).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)SaturationM).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 125:
			SaturationY = (Slider)target;
			((UIElement)SaturationY).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)SaturationY).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 126:
			HuePanel = (StackPanel)target;
			break;
		case 127:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 128:
			HueCustomBtn = (ToggleButton)target;
			break;
		case 129:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 130:
			HueR = (Slider)target;
			((UIElement)HueR).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueR).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 131:
			HueG = (Slider)target;
			((UIElement)HueG).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueG).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 132:
			HueB = (Slider)target;
			((UIElement)HueB).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueB).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 133:
			HueC = (Slider)target;
			((UIElement)HueC).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueC).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 134:
			HueM = (Slider)target;
			((UIElement)HueM).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueM).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 135:
			HueY = (Slider)target;
			((UIElement)HueY).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueY).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 136:
			GammaCombobox = (ComboBox)target;
			((UIElement)GammaCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)GammaCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			GammaCombobox.DropDownOpened += Combobox_DropDownOpened;
			GammaCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 137:
			HaloDimmingPanel = (StackPanel)target;
			break;
		case 138:
			HaloDimmingSlider = (StackPanel)target;
			break;
		case 139:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 140:
			ImageSplit2 = (Border)target;
			break;
		case 141:
			ImageCombobox = (WrapPanel)target;
			break;
		case 142:
			ScreenSizeCob = (ComboBox)target;
			((UIElement)ScreenSizeCob).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ScreenSizeCob).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			break;
		case 143:
			ScreenSizeBtn = (Button)target;
			((ButtonBase)ScreenSizeBtn).Click += new RoutedEventHandler(ScreenSizeBtn_Click);
			break;
		case 144:
			ImageEnhancementCombobox = (ComboBox)target;
			((UIElement)ImageEnhancementCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ImageEnhancementCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ImageEnhancementCombobox.DropDownOpened += Combobox_DropDownOpened;
			ImageEnhancementCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 145:
			ColorTemperatureCombobox = (ComboBox)target;
			((UIElement)ColorTemperatureCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ColorTemperatureCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)ColorTemperatureCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			ColorTemperatureCombobox.DropDownOpened += ColorTemperatureCob_DropDownOpened;
			ColorTemperatureCombobox.DropDownClosed += ColorTemperatureCob_DropDownClosed;
			break;
		case 146:
			ColorCustomBtn = (ToggleButton)target;
			break;
		case 147:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 148:
			ColorR = (Slider)target;
			((UIElement)ColorR).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Color_MouseLeftButtonUp);
			((UIElement)ColorR).PreviewKeyUp += new KeyEventHandler(Color_PreviewKeyUp);
			break;
		case 149:
			ColorG = (Slider)target;
			((UIElement)ColorG).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Color_MouseLeftButtonUp);
			((UIElement)ColorG).PreviewKeyUp += new KeyEventHandler(Color_PreviewKeyUp);
			break;
		case 150:
			ColorB = (Slider)target;
			((UIElement)ColorB).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Color_MouseLeftButtonUp);
			((UIElement)ColorB).PreviewKeyUp += new KeyEventHandler(Color_PreviewKeyUp);
			break;
		case 151:
			ResponseTimePanel = (StackPanel)target;
			break;
		case 152:
			ResponseTimeCombobox = (ComboBox)target;
			((UIElement)ResponseTimeCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ResponseTimeCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ResponseTimeCombobox.DropDownOpened += Combobox_DropDownOpened;
			ResponseTimeCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 153:
			IMGSelected = (Border)target;
			break;
		case 154:
			PIPPBPPanel = (Grid)target;
			((UIElement)PIPPBPPanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)PIPPBPPanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)PIPPBPPanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)PIPPBPPanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 155:
			PIPTB = (ToggleButton)target;
			((ButtonBase)PIPTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 156:
			PXPContext = (Grid)target;
			((FrameworkElement)PXPContext).SizeChanged += new SizeChangedEventHandler(PXPContext_SizeChanged);
			break;
		case 158:
			PXPColumn = (ColumnDefinition)target;
			break;
		case 159:
			PXPSwitch = (StackPanel)target;
			break;
		case 160:
			PIPPBPOFFList = (ListView)target;
			break;
		case 161:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(AudioSwitchBtn_Click);
			break;
		case 162:
			AudioSwitchComboboxPanel = (StackPanel)target;
			break;
		case 163:
			AudioSwitchCombobox = (ComboBox)target;
			((UIElement)AudioSwitchCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)AudioSwitchCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			break;
		case 164:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(SelectSourceAudioSwitch_Click);
			break;
		case 165:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(DisplaySwitchBtn_Click);
			break;
		case 166:
			PXPSettingPanel = (Grid)target;
			break;
		case 167:
			PBPPanel = (StackPanel)target;
			break;
		case 168:
			PBPX4Panel = (WrapPanel)target;
			break;
		case 169:
			PBP2 = (RadioButton)target;
			((ToggleButton)PBP2).Checked += new RoutedEventHandler(PBPX4_Checked);
			((UIElement)PBP2).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PBPX4_PreviewMouseLeftButtonDown);
			break;
		case 170:
			PBP3 = (RadioButton)target;
			((ToggleButton)PBP3).Checked += new RoutedEventHandler(PBPX4_Checked);
			((UIElement)PBP3).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PBPX4_PreviewMouseLeftButtonDown);
			break;
		case 171:
			PBP4 = (RadioButton)target;
			((ToggleButton)PBP4).Checked += new RoutedEventHandler(PBPX4_Checked);
			((UIElement)PBP4).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PBPX4_PreviewMouseLeftButtonDown);
			break;
		case 172:
			PBPSourcePanel = (Grid)target;
			break;
		case 173:
			PBPSourceCbx = (ComboBox)target;
			((UIElement)PBPSourceCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPSourceCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPSourceCbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PBPSourceCbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 174:
			PBPSource12Panel = (WrapPanel)target;
			break;
		case 175:
			PBPSource1Cbx = (ComboBox)target;
			((UIElement)PBPSource1Cbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPSource1Cbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPSource1Cbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PBPSource1Cbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 176:
			PBPSource2Cbx = (ComboBox)target;
			((UIElement)PBPSource2Cbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPSource2Cbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPSource2Cbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PBPSource2Cbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 177:
			PBPX4SourcePanel = (WrapPanel)target;
			break;
		case 178:
			PBPP1Cbx = (ComboBox)target;
			((UIElement)PBPP1Cbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPP1Cbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPP1Cbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PBPP1Cbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 179:
			PBPP2Cbx = (ComboBox)target;
			((UIElement)PBPP2Cbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPP2Cbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPP2Cbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PBPP2Cbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 180:
			PBPP3Cbx = (ComboBox)target;
			((UIElement)PBPP3Cbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPP3Cbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPP3Cbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PBPP3Cbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 181:
			PBPP4Cbx = (ComboBox)target;
			((UIElement)PBPP4Cbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPP4Cbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPP4Cbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PBPP4Cbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 182:
			PBPModePanel = (WrapPanel)target;
			break;
		case 183:
			PBPModeCbx = (ComboBox)target;
			((UIElement)PBPModeCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPModeCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPModeCbx.DropDownOpened += PBPModeCombobox_DropDownOpened;
			PBPModeCbx.DropDownClosed += PBPModeCombobox_DropDownClosed;
			break;
		case 184:
			PBPModeCustomizeBtn = (ToggleButton)target;
			((ButtonBase)PBPModeCustomizeBtn).Click += new RoutedEventHandler(PBPModeCustomizeBtn_Click);
			break;
		case 185:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 186:
			PBPModeCustomizeBtnsPanel = (Grid)target;
			((UIElement)PBPModeCustomizeBtnsPanel).IsVisibleChanged += new DependencyPropertyChangedEventHandler(PBPModeCustomizeBtnsPanel_IsVisibleChanged);
			break;
		case 187:
			PBPModeCustomizeLeftBtn = (Button)target;
			((ButtonBase)PBPModeCustomizeLeftBtn).Click += new RoutedEventHandler(PBPModeCustomizeLeftBtn_Click);
			break;
		case 188:
			PBPModeCustomizeRightBtn = (Button)target;
			((ButtonBase)PBPModeCustomizeRightBtn).Click += new RoutedEventHandler(PBPModeCustomizeRightBtn_Click);
			break;
		case 189:
			PBPModeCustomizeApplyBtn = (Button)target;
			((ButtonBase)PBPModeCustomizeApplyBtn).Click += new RoutedEventHandler(PBPModeCustomizeApplyBtn_Click);
			break;
		case 190:
			PIPPanel = (StackPanel)target;
			break;
		case 191:
			PIPSourceCbx = (ComboBox)target;
			((UIElement)PIPSourceCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PIPSourceCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PIPSourceCbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PIPSourceCbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 192:
			PIPSizeCbx = (ComboBox)target;
			((UIElement)PIPSizeCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PIPSizeCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PIPSizeCbx.DropDownOpened += PIPSizeCombobox_DropDownOpened;
			PIPSizeCbx.DropDownClosed += PIPSizeCombobox_DropDownClosed;
			break;
		case 193:
			PIPLocCbx = (ComboBox)target;
			((UIElement)PIPLocCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PIPLocCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PIPLocCbx.DropDownOpened += PIPLocCombobox_DropDownOpened;
			PIPLocCbx.DropDownClosed += PIPLocCombobox_DropDownClosed;
			break;
		case 207:
			PIPPBPSelected = (Border)target;
			break;
		case 208:
			MSIOledCarePanel = (Grid)target;
			((UIElement)MSIOledCarePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)MSIOledCarePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)MSIOledCarePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)MSIOledCarePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 209:
			OLEDTB = (ToggleButton)target;
			((ButtonBase)OLEDTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 210:
			MSIOLEDCareContext = (Grid)target;
			((FrameworkElement)MSIOLEDCareContext).SizeChanged += new SizeChangedEventHandler(MSIOLEDCareContext_SizeChanged);
			break;
		case 211:
			OledColumn = (ColumnDefinition)target;
			break;
		case 212:
			ProtectNoticePanel = (StackPanel)target;
			break;
		case 213:
			PixelShiftCombobox = (ComboBox)target;
			((UIElement)PixelShiftCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PixelShiftCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PixelShiftCombobox.DropDownOpened += Combobox_DropDownOpened;
			PixelShiftCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 214:
			ProtectNoticeCombobox = (ComboBox)target;
			((UIElement)ProtectNoticeCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ProtectNoticeCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ProtectNoticeCombobox.DropDownOpened += Combobox_DropDownOpened;
			ProtectNoticeCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 215:
			PanelProtectTimeBtnsPanel = (WrapPanel)target;
			break;
		case 216:
			PanelProtectShortTimeBtn = (Button)target;
			((ButtonBase)PanelProtectShortTimeBtn).Click += new RoutedEventHandler(PanelProtectShortTimeBtn_Click);
			break;
		case 217:
			PanelProtectLongTimeBtn = (Button)target;
			((ButtonBase)PanelProtectLongTimeBtn).Click += new RoutedEventHandler(PanelProtectLongTimeBtn_Click);
			break;
		case 218:
			PanelProtectBtn = (Button)target;
			((ButtonBase)PanelProtectBtn).Click += new RoutedEventHandler(PanelProtectShortTimeBtn_Click);
			break;
		case 219:
			OLEDSplit = (Border)target;
			break;
		case 220:
			StaticScreenDetectionPanel = (Grid)target;
			((FrameworkElement)StaticScreenDetectionPanel).SizeChanged += new SizeChangedEventHandler(StaticScreenDetectionPanel_SizeChanged);
			break;
		case 221:
			StaticScreenDetectionSwitch = (CheckBox)target;
			((ButtonBase)StaticScreenDetectionSwitch).Click += new RoutedEventHandler(StaticScreenDetectionSwitch_Click);
			break;
		case 222:
			ScreenDetectionStartingInCombobox = (ComboBox)target;
			((UIElement)ScreenDetectionStartingInCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ScreenDetectionStartingInCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ScreenDetectionStartingInCombobox.DropDownOpened += Combobox_DropDownOpened;
			ScreenDetectionStartingInCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 223:
			ScreenDetectionTimerequiredCombobox = (ComboBox)target;
			((UIElement)ScreenDetectionTimerequiredCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ScreenDetectionTimerequiredCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ScreenDetectionTimerequiredCombobox.DropDownOpened += Combobox_DropDownOpened;
			ScreenDetectionTimerequiredCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 224:
			ScreenDetectionReducingLevelCombobox = (ComboBox)target;
			((UIElement)ScreenDetectionReducingLevelCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ScreenDetectionReducingLevelCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ScreenDetectionReducingLevelCombobox.DropDownOpened += Combobox_DropDownOpened;
			ScreenDetectionReducingLevelCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 225:
			DetectionsPanel = (WrapPanel)target;
			break;
		case 226:
			CbMultiLogoDetection = (CheckBox)target;
			((ButtonBase)CbMultiLogoDetection).Click += new RoutedEventHandler(CbMultiLogoDetection_Click);
			break;
		case 227:
			MultiLogoDetectionReducingLevelCombobox = (ComboBox)target;
			((UIElement)MultiLogoDetectionReducingLevelCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)MultiLogoDetectionReducingLevelCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			MultiLogoDetectionReducingLevelCombobox.DropDownOpened += Combobox_DropDownOpened;
			MultiLogoDetectionReducingLevelCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 228:
			CbTaskbarDetection = (CheckBox)target;
			((ButtonBase)CbTaskbarDetection).Click += new RoutedEventHandler(CbTaskbarDetection_Click);
			break;
		case 229:
			TaskbarDetectionReducingLevelCombobox = (ComboBox)target;
			((UIElement)TaskbarDetectionReducingLevelCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)TaskbarDetectionReducingLevelCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			TaskbarDetectionReducingLevelCombobox.DropDownOpened += Combobox_DropDownOpened;
			TaskbarDetectionReducingLevelCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 230:
			CbBoundaryDetection = (CheckBox)target;
			((ButtonBase)CbBoundaryDetection).Click += new RoutedEventHandler(CbBoundaryDetection_Click);
			break;
		case 231:
			BoundaryDetectionReducingLevelCombobox = (ComboBox)target;
			((UIElement)BoundaryDetectionReducingLevelCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)BoundaryDetectionReducingLevelCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			BoundaryDetectionReducingLevelCombobox.DropDownOpened += Combobox_DropDownOpened;
			BoundaryDetectionReducingLevelCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 232:
			V2DetectionsPanel = (StackPanel)target;
			break;
		case 233:
			CbV_SplitDetection = (CheckBox)target;
			((ButtonBase)CbV_SplitDetection).Click += new RoutedEventHandler(CbMultiLogoDetection_Click);
			break;
		case 234:
			V_SplitDetectionReducingLevelCombobox = (ComboBox)target;
			((UIElement)V_SplitDetectionReducingLevelCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)V_SplitDetectionReducingLevelCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			V_SplitDetectionReducingLevelCombobox.DropDownOpened += Combobox_DropDownOpened;
			V_SplitDetectionReducingLevelCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 235:
			OLEDSelected = (Border)target;
			break;
		case 236:
			RefreshRatePanel = (Grid)target;
			((UIElement)RefreshRatePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)RefreshRatePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)RefreshRatePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)RefreshRatePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 237:
			FPSTB = (ToggleButton)target;
			((ButtonBase)FPSTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 238:
			RefreshRateLocSwitch = (CheckBox)target;
			break;
		case 239:
			RefreshRateLocation = (ListView)target;
			break;
		case 253:
			FPSSelected = (Border)target;
			break;
		case 254:
			AlarmClockPanel = (Grid)target;
			((UIElement)AlarmClockPanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)AlarmClockPanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)AlarmClockPanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)AlarmClockPanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 255:
			GTTB = (ToggleButton)target;
			((ButtonBase)GTTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 256:
			AlarmClockSwitch = (CheckBox)target;
			break;
		case 257:
			AlarmClockLocation = (ListView)target;
			break;
		case 272:
			GameTimerRbtnList = (ListView)target;
			break;
		case 276:
			TIMESelected = (Border)target;
			break;
		case 277:
			SystemSettingPanel = (Grid)target;
			((UIElement)SystemSettingPanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)SystemSettingPanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)SystemSettingPanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)SystemSettingPanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 278:
			SSTB = (ToggleButton)target;
			((ButtonBase)SSTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 279:
			SysContext = (Grid)target;
			((FrameworkElement)SysContext).SizeChanged += new SizeChangedEventHandler(SysContext_SizeChanged);
			break;
		case 280:
			SysColumn = (ColumnDefinition)target;
			break;
		case 281:
			InputSourcePanel = (Grid)target;
			((FrameworkElement)InputSourcePanel).SizeChanged += new SizeChangedEventHandler(InputSourcePanel_SizeChanged);
			break;
		case 282:
			InputSourceCombobox = (ComboBox)target;
			((UIElement)InputSourceCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)InputSourceCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)InputSourceCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			InputSourceCombobox.DropDownOpened += Combobox_DropDownOpened;
			InputSourceCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 283:
			AutoScanPanel = (StackPanel)target;
			break;
		case 284:
			AutoScenCbx = (CheckBox)target;
			((ButtonBase)AutoScenCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 285:
			SystemSettingSplit = (Border)target;
			break;
		case 286:
			SystemSettingCombobx = (WrapPanel)target;
			break;
		case 287:
			PowerAndSleepPanel = (StackPanel)target;
			break;
		case 288:
			PowerButtonCombobox = (ComboBox)target;
			((UIElement)PowerButtonCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PowerButtonCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)PowerButtonCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			PowerButtonCombobox.DropDownOpened += Combobox_DropDownOpened;
			PowerButtonCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 289:
			TransparencyCombobox = (ComboBox)target;
			((UIElement)TransparencyCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)TransparencyCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)TransparencyCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			TransparencyCombobox.DropDownOpened += Combobox_DropDownOpened;
			TransparencyCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 290:
			OSDTimerOutCombobox = (ComboBox)target;
			((UIElement)OSDTimerOutCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)OSDTimerOutCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)OSDTimerOutCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			OSDTimerOutCombobox.DropDownOpened += Combobox_DropDownOpened;
			OSDTimerOutCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 291:
			AudioSourceSelectPanel = (StackPanel)target;
			break;
		case 292:
			AudioSourceSelectCombobox = (ComboBox)target;
			((UIElement)AudioSourceSelectCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)AudioSourceSelectCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)AudioSourceSelectCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			AudioSourceSelectCombobox.DropDownOpened += Combobox_DropDownOpened;
			AudioSourceSelectCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 293:
			MysticLightPanel = (WrapPanel)target;
			break;
		case 294:
			MysticLightCombobox = (ComboBox)target;
			((UIElement)MysticLightCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)MysticLightCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)MysticLightCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			MysticLightCombobox.DropDownOpened += Combobox_DropDownOpened;
			MysticLightCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 295:
			RGBBrightnessCombobox = (ComboBox)target;
			((UIElement)RGBBrightnessCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)RGBBrightnessCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)RGBBrightnessCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			RGBBrightnessCombobox.DropDownOpened += Combobox_DropDownOpened;
			RGBBrightnessCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 296:
			SystemSettingSwitch = (WrapPanel)target;
			break;
		case 297:
			AutoLaunchPanel = (StackPanel)target;
			break;
		case 298:
			AutoLaunchCbx = (CheckBox)target;
			((ButtonBase)AutoLaunchCbx).Click += new RoutedEventHandler(AutoLaunchCbx_Click);
			break;
		case 299:
			InfoOnScreenPanel = (StackPanel)target;
			break;
		case 300:
			InfoOnScreenCbx = (CheckBox)target;
			((ButtonBase)InfoOnScreenCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 301:
			HDMICECPanel = (StackPanel)target;
			break;
		case 302:
			HDMICECCbx = (CheckBox)target;
			((ButtonBase)HDMICECCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 303:
			PowerLEDPanel = (StackPanel)target;
			break;
		case 304:
			PowerLEDCbx = (CheckBox)target;
			((ButtonBase)PowerLEDCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 305:
			ECOFriendlyPanel = (StackPanel)target;
			break;
		case 306:
			ECOFriendlyCbx = (CheckBox)target;
			((ButtonBase)ECOFriendlyCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 307:
			SYSSelected = (Border)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IStyleConnector.Connect(int connectionId, object target)
	{
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Expected O, but got Unknown
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected O, but got Unknown
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected O, but got Unknown
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected O, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected O, but got Unknown
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Expected O, but got Unknown
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Expected O, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected O, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Expected O, but got Unknown
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected O, but got Unknown
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Expected O, but got Unknown
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Expected O, but got Unknown
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Expected O, but got Unknown
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Expected O, but got Unknown
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Expected O, but got Unknown
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Expected O, but got Unknown
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Expected O, but got Unknown
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Expected O, but got Unknown
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Expected O, but got Unknown
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Expected O, but got Unknown
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Expected O, but got Unknown
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Expected O, but got Unknown
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Expected O, but got Unknown
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Expected O, but got Unknown
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Expected O, but got Unknown
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Expected O, but got Unknown
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Expected O, but got Unknown
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Expected O, but got Unknown
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Expected O, but got Unknown
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Expected O, but got Unknown
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Expected O, but got Unknown
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Expected O, but got Unknown
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Expected O, but got Unknown
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Expected O, but got Unknown
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Expected O, but got Unknown
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Expected O, but got Unknown
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Expected O, but got Unknown
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Expected O, but got Unknown
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Expected O, but got Unknown
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Expected O, but got Unknown
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Expected O, but got Unknown
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Expected O, but got Unknown
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Expected O, but got Unknown
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Expected O, but got Unknown
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Expected O, but got Unknown
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Expected O, but got Unknown
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Expected O, but got Unknown
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Expected O, but got Unknown
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Expected O, but got Unknown
		//IL_068d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Expected O, but got Unknown
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Expected O, but got Unknown
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Expected O, but got Unknown
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Expected O, but got Unknown
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Expected O, but got Unknown
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Expected O, but got Unknown
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Expected O, but got Unknown
		//IL_0731: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Expected O, but got Unknown
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Expected O, but got Unknown
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0776: Expected O, but got Unknown
		//IL_0778: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Expected O, but got Unknown
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Expected O, but got Unknown
		//IL_07a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Expected O, but got Unknown
		//IL_07bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Expected O, but got Unknown
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Expected O, but got Unknown
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Expected O, but got Unknown
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Expected O, but got Unknown
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_0833: Expected O, but got Unknown
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Expected O, but got Unknown
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Expected O, but got Unknown
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0879: Expected O, but got Unknown
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0887: Unknown result type (might be due to invalid IL or missing references)
		//IL_0891: Expected O, but got Unknown
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a9: Expected O, but got Unknown
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Expected O, but got Unknown
		//IL_08c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d8: Expected O, but got Unknown
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Expected O, but got Unknown
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0906: Expected O, but got Unknown
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		//IL_091e: Expected O, but got Unknown
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Expected O, but got Unknown
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_0943: Unknown result type (might be due to invalid IL or missing references)
		//IL_094d: Expected O, but got Unknown
		//IL_094f: Unknown result type (might be due to invalid IL or missing references)
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Expected O, but got Unknown
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_0972: Unknown result type (might be due to invalid IL or missing references)
		//IL_097c: Expected O, but got Unknown
		//IL_097e: Unknown result type (might be due to invalid IL or missing references)
		//IL_098a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0994: Expected O, but got Unknown
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Expected O, but got Unknown
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c4: Expected O, but got Unknown
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dc: Expected O, but got Unknown
		//IL_09dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f3: Expected O, but got Unknown
		//IL_09f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0a: Expected O, but got Unknown
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a21: Expected O, but got Unknown
		//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Expected O, but got Unknown
		//IL_0a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a51: Expected O, but got Unknown
		//IL_0a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Expected O, but got Unknown
		//IL_0a6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a80: Expected O, but got Unknown
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Expected O, but got Unknown
		//IL_0a99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaf: Expected O, but got Unknown
		//IL_0ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac7: Expected O, but got Unknown
		//IL_0ac9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adf: Expected O, but got Unknown
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Expected O, but got Unknown
		//IL_0af7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0d: Expected O, but got Unknown
		//IL_0b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b24: Expected O, but got Unknown
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3c: Expected O, but got Unknown
		//IL_0b3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b54: Expected O, but got Unknown
		//IL_0b55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6b: Expected O, but got Unknown
		//IL_0b6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b83: Expected O, but got Unknown
		//IL_0b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9a: Expected O, but got Unknown
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb2: Expected O, but got Unknown
		//IL_0bb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bca: Expected O, but got Unknown
		//IL_0bcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be2: Expected O, but got Unknown
		//IL_0be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf9: Expected O, but got Unknown
		//IL_0bfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3f: Expected O, but got Unknown
		//IL_0c40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c56: Expected O, but got Unknown
		//IL_0c57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6e: Unknown result type (might be due to invalid IL or missing references)
		switch (connectionId)
		{
		case 16:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 17:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 18:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 19:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 20:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 21:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 22:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 23:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 24:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 25:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 26:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 27:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 28:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 29:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(ScreenAssistancePosResetButton_Click);
			break;
		case 30:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(CrosshairStartBtn_Click);
			break;
		case 32:
			((UIElement)(RadioButton)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Crosshair_Checked);
			break;
		case 37:
			((UIElement)(RadioButton)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(DualModeRadioButton_Click);
			break;
		case 47:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 48:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 56:
			((UIElement)(RadioButton)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(OptixScopeRadioButton_Click);
			break;
		case 63:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(KVMSettingRbtn_Click);
			break;
		case 157:
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(RadioButton_Checked);
			((UIElement)(RadioButton)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PBPRbtn_PreviewMouseLeftButtonDown);
			break;
		case 194:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 195:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 196:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 197:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 198:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 199:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 200:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 201:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 202:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 203:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 204:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 205:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 206:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 240:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 241:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 242:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 243:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 244:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 245:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 246:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 247:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 248:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 249:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 250:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 251:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 252:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 258:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 259:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 260:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 261:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 262:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 263:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 264:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 265:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 266:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 267:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 268:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 269:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 270:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 271:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(AlarmClockSwitch_Click);
			break;
		case 273:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(AlarmClockSelection);
			break;
		case 274:
			((UIElement)(ComboBox)target).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)(ComboBox)target).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((ComboBox)target).DropDownOpened += ClockMin_DropDownOpened;
			((ComboBox)target).DropDownClosed += ClockMin_DropDownClosed;
			break;
		case 275:
			((UIElement)(ComboBox)target).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)(ComboBox)target).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((ComboBox)target).DropDownOpened += ClockSec_DropDownOpened;
			((ComboBox)target).DropDownClosed += ClockSec_DropDownClosed;
			break;
		}
	}
}
