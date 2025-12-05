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
using GamingMonitor.Helper;
using GamingMonitor.Interface;
using GamingMonitor.Monitor.Remote;
using GamingMonitor.MutilLanguage;
using GamingMonitor.SettingPage;
using GamingMonitor.SettingPage.Control;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.CombineCommand;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using GamingMonitor.ThemeSetting;
using Microsoft.Win32;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control;

public class StandardPageControl_LongCMD : UserControl, ITabPage, IProfileCMDSending, IComponentConnector, IStyleConnector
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

	private int preSelectAlarmClockIndex = -1;

	private List<RadioButton> ModeRbtns = new List<RadioButton>();

	private DateTime? pbpmodecustomizeLastDisplayTime;

	private int sliderType;

	private int sliderValue;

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

	private string previewHDMI1KVMSelected = string.Empty;

	private string previewHDMI2KVMSelected = string.Empty;

	private string previewDPKVMSelected = string.Empty;

	private string previewTypeCKVMSelected = string.Empty;

	private int previewDualModeSelected = -1;

	private string previewSelectedOptixScopeItem = string.Empty;

	private int previewCrosshairSelected = -1;

	private int previewCrosshairColorSelected = -1;

	private int previewCrosshairIconSize = -1;

	private int previewAIBrightnessSelected = -1;

	private int previewAlarmClockLocSelected = -1;

	private int previewRefreshrateLocSelected = -1;

	private int previewInputSourceSelected = -1;

	internal StandardPageControl_LongCMD MonitorControlWindow;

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

	internal ToggleButton CrosshairColorCustomBtn;

	internal Slider CrosshairColorR;

	internal Slider CrosshairColorG;

	internal Slider CrosshairColorB;

	internal StackPanel CrosshairIconSizePanel;

	internal ListView CrosshairIconSizeList;

	internal Border AINBorder;

	internal StackPanel AIFunction1;

	internal StackPanel AICareSensorBorder;

	internal CheckBox AICareSensorCbx;

	internal ComboBox AICareSensorActiveModeCbx;

	internal CheckBox WoACbx;

	internal ToggleButton WoACustomBtn;

	internal Slider WOATimeSettingCustom;

	internal CheckBox LoLCbx;

	internal ToggleButton LoLCustomBtn;

	internal Slider LOLTimeSettingCustom;

	internal CheckBox AdaptiveDimCbx;

	internal StackPanel AIFunction2;

	internal StackPanel AIBrightnessPanel;

	internal ListView AIBrightnessList;

	internal ToggleButton AIBrightnessCustomBtn;

	internal Slider AIBrightnessCustom;

	internal StackPanel AILightSensorBorder;

	internal CheckBox AILightSensorCbx;

	internal StackPanel AIVisionBorder;

	internal ComboBox AIVisionCbx;

	internal StackPanel AI_DualModeBorder;

	internal StackPanel DualModeContent;

	internal ListView DualModeList;

	internal Border AINSelected;

	internal Grid GamingFeaturePanel;

	internal ToggleButton GFTB;

	internal Grid GFContext;

	internal Grid GFFunctions1;

	internal Grid GFSettings;

	internal StackPanel GF1ComboboxPanel;

	internal ComboBox ScreenSizeCob;

	internal Button ScreenSizeBtn;

	internal StackPanel HDMIPanel;

	internal ComboBox HDMIFunctionCombobox;

	internal StackPanel DisplayHDRPanel;

	internal ComboBox DisplayHDRCombobox;

	internal StackPanel NightVisionPanel;

	internal ComboBox NightVisionCombobox;

	internal StackPanel GF1SwitchPanel;

	internal StackPanel MPRTPanel;

	internal CheckBox MPRTCbx;

	internal CheckBox AdaptiveSyncBtn;

	internal Grid DSCPanel;

	internal CheckBox DSCCbx;

	internal Border GFFunctions1Split;

	internal StackPanel OptixScopePanel;

	internal CheckBox OptixScopeSwitch;

	internal ListView ScopeSizeList;

	internal ListView ScopeRatioList;

	internal Grid GFFunctions2;

	internal StackPanel TimerPanel;

	internal CheckBox AlarmClockSwitch;

	internal ListView GameTimerRbtnList;

	internal ListView AlarmClockLocation;

	internal Border GFFunctions2Split;

	internal Grid KVMPanel;

	internal RadioButton KVMTypeB;

	internal RadioButton KVMTypeC;

	internal RadioButton TypeB_HDMI1;

	internal RadioButton TypeC_HDMI1;

	internal RadioButton TypeB_HDMI2;

	internal RadioButton TypeC_HDMI2;

	internal RadioButton TypeB_DP;

	internal RadioButton TypeC_DP;

	internal RadioButton TypeB_TypeC;

	internal RadioButton TypeC_TypeC;

	internal Grid GFFunctions3;

	internal CheckBox RefreshRateLocSwitch;

	internal ListView RefreshRateLocation;

	internal Border GFSelected;

	internal Grid ImagePanel;

	internal ToggleButton ImageTB;

	internal StackPanel MonitorPanel;

	internal Grid ImageContext;

	internal Grid ModeSetting1;

	internal Grid ImageSwitchs;

	internal StackPanel BrightnessPanel;

	internal StackPanel ContrastPanel;

	internal StackPanel SharpnessPanel;

	internal StackPanel ColorSettingPanel;

	internal StackPanel SaturationPanel;

	internal StackPanel ColorHueSettingPanel;

	internal StackPanel HuePanel;

	internal ToggleButton HueCustomBtn;

	internal Slider HueR;

	internal Slider HueG;

	internal Slider HueB;

	internal Slider HueC;

	internal Slider HueM;

	internal Slider HueY;

	internal StackPanel HDCRPanel;

	internal CheckBox HDCRCbx;

	internal StackPanel LocalDimmingSBXPanel;

	internal CheckBox LocalDimmingCbx;

	internal CheckBox DPOverClockingCbx;

	internal Grid BrightnessUniformityPanel;

	internal CheckBox BrightnessUniformityCbx;

	internal StackPanel LocalDimmingPanel;

	internal ComboBox LocalDimmingCombobox;

	internal Border ImageSplit1;

	internal Grid SixAxisSliderPanel;

	internal StackPanel SixAxisColorPanel;

	internal StackPanel HaloDimmingPanel;

	internal StackPanel HaloDimmingSlider;

	internal Border ImageSplit2;

	internal WrapPanel ImageCombobox;

	internal ComboBox ImageEnhancementCombobox;

	internal ComboBox ColorTemperatureCombobox;

	internal ToggleButton ColorCustomBtn;

	internal Slider ColorR;

	internal Slider ColorG;

	internal Slider ColorB;

	internal ComboBox GammaCombobox;

	internal StackPanel LowLightBluePanel;

	internal CheckBox LowBlueCbx;

	internal StackPanel ResponseTimePanel;

	internal ComboBox ResponseTimeCombobox;

	internal Border IMGSelected;

	internal Grid InputSourcePanel;

	internal ToggleButton InputTB;

	internal Grid InputSourceSetting;

	internal ListView InputSourceList;

	internal StackPanel AutoScanPanel;

	internal CheckBox AutoScenCbx;

	internal StackPanel TypeCPDChargePanel;

	internal CheckBox TypeCPDChargeCbx;

	internal Border InputSourceSelected;

	internal Grid PIPPBPPanel;

	internal ToggleButton PIPTB;

	internal Grid PXPContext;

	internal RadioButton ShowPIPBtn;

	internal RadioButton ShowPBPBtn;

	internal WrapPanel PBPSettingPanel;

	internal ComboBox PBPSourceCbx;

	internal StackPanel PBPModePanel;

	internal ComboBox PBPModeCbx;

	internal ToggleButton PBPModeCustomizeBtn;

	internal Grid PBPModeCustomizeBtnsPanel;

	internal Button PBPModeCustomizeLeftBtn;

	internal Button PBPModeCustomizeRightBtn;

	internal Button PBPModeCustomizeApplyBtn;

	internal WrapPanel PIPSettingPanel;

	internal ComboBox PIPSourceCbx;

	internal ComboBox PIPSizeCbx;

	internal ComboBox PIPRatioCbx;

	internal ComboBox PIPLocCbx;

	internal Border PIPPBPSelected;

	internal Grid MSIOledCarePanel;

	internal ToggleButton OLEDTB;

	internal Grid MSIOLEDCareContext;

	internal Grid OLEDCareFunction1;

	internal Grid StaticScreenDetectionPanel;

	internal CheckBox StaticScreenDetectionSwitch;

	internal ComboBox ScreenDetectionStartingInCombobox;

	internal ComboBox ScreenDetectionTimerequiredCombobox;

	internal ComboBox ScreenDetectionReducingLevelCombobox;

	internal StackPanel Detections1Panel;

	internal CheckBox CbMultiLogoDetection;

	internal ComboBox MultiLogoDetectionReducingLevelCombobox;

	internal CheckBox CbTaskbarDetection;

	internal ComboBox TaskbarDetectionReducingLevelCombobox;

	internal Grid OLEDCareFunction2;

	internal StackPanel Detections2Panel;

	internal CheckBox CbBoundaryDetection;

	internal ComboBox BoundaryDetectionReducingLevelCombobox;

	internal CheckBox CbV_SplitDetection;

	internal ComboBox V_SplitDetectionReducingLevelCombobox;

	internal StackPanel V2DetectionsPanel;

	internal CheckBox AutoDIMControlCbx;

	internal ComboBox AutoDIMControlStaringSpeedCombobox;

	internal ComboBox AutoDIMControlReducingSpeedCombobox;

	internal ComboBox AutoDIMControlReducingLevelCombobox;

	internal Border OLEDSplit;

	internal WrapPanel ProtectNoticePanel;

	internal ComboBox PixelShiftCombobox;

	internal ComboBox ProtectNoticeCombobox;

	internal Button PanelProtectBtn;

	internal Border OLEDSelected;

	internal Grid SystemSettingPanel;

	internal ToggleButton SSTB;

	internal Grid SysContext;

	internal StackPanel SystemSettingCombobx;

	internal StackPanel OSDRotatePanel;

	internal ComboBox OSDRotateCombobox;

	internal StackPanel OSDPositionPanel;

	internal ComboBox TransparencyCombobox;

	internal ComboBox OSDTimerOutCombobox;

	internal Border SystemSettingSplit;

	internal StackPanel MysticLightPanel;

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

	internal StackPanel UltraLowPowerPanel;

	internal CheckBox UltraLowPowerCbx;

	internal StackPanel ECOFriendlyPanel;

	internal CheckBox ECOFriendlyCbx;

	internal Border SYSSelected;

	internal Grid RefreshRatePanel;

	internal ToggleButton FPSTB;

	internal Border FPSSelected;

	internal Grid AlarmClockPanel;

	internal ToggleButton GTTB;

	internal Border TIMESelected;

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

	public StandardPageControl_LongCMD()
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
		viewModel.OnSetLongCMD += ViewModel_OnSetLongCMD;
		viewModel.OnHotkeyReceived_LongCMD += ViewModel_OnHotkeyReceived_LongCMD;
		viewModel.OnMicroKeySendAICrosshair += ViewModel_OnMicroKeySendAICrosshair;
		viewModel.OnMicroKeySendOptixScopeLongCMD += ViewModel_OnMicroKeySendOptixScopeLongCMD;
		viewModel.OnRemoteLongCMD += ViewModel_OnRemoteLongCMD;
		viewModel.OnMacroSendLongCMD += ViewModel_OnMacroSendLongCMD;
		viewModel.Init();
		SystemEvents.DisplaySettingsChanged += SystemEvents_DisplaySettingsChanged;
		RemoveEvent();
		((FrameworkElement)this).DataContext = viewModel;
		LoadModeProfiles();
		UpdateUI();
		Console.WriteLine("Standard GI Page Init end");
		viewModel.SetCurrentProfileName();
	}

	private void ViewModel_OnMacroSendLongCMD(int type, int value)
	{
		switch ((CommandType)type)
		{
		case CommandType.InputSource:
			if (viewModel.GetCurrentControlType() == MonitorCtrlUnit.ControlType.AIMenu)
			{
				viewModel.GetAIMenuProfile().Global.InputSource.CmdValue = value;
				if (this.OnCheckMonitor != null)
				{
					Console.WriteLine("OnCheck Disable");
					this.OnCheckMonitor(null, null);
				}
				viewModel.LongCommand_AIMenu(viewModel.GetAIMenuProfile(), viewModel.GetAIMenuProfile().Global.InputSource.CmdType, viewModel.GetAIMenuProfile().Global.InputSource.CmdValue, 5000);
			}
			else
			{
				viewModel.CurProfile.Global.InputSource.CmdValue = value;
				ChangeValue(type, value);
			}
			break;
		case CommandType.PIPSwitch:
			if (viewModel.GetCurrentControlType() == MonitorCtrlUnit.ControlType.AIMenu)
			{
				if (viewModel.GetAIMenuProfile().PIPPBP.PIPPBPOff.Enabled)
				{
					if (viewModel.GetAIMenuProfile().PIPPBP.PIPSwitch.CmdValue == 0)
					{
						viewModel.GetAIMenuProfile().PIPPBP.PIPSwitch.CmdValue = 1;
						viewModel.GetAIMenuProfile().PIPPBP.PBPSwitch.CmdValue = 0;
					}
					else
					{
						viewModel.GetAIMenuProfile().PIPPBP.PIPSwitch.CmdValue = 0;
						viewModel.GetAIMenuProfile().PIPPBP.PBPSwitch.CmdValue = 0;
					}
					if (this.OnCheckMonitor != null)
					{
						Console.WriteLine("OnCheck Disable");
						this.OnCheckMonitor(null, null);
					}
					viewModel.LongCommand_AIMenu(viewModel.GetAIMenuProfile(), viewModel.GetAIMenuProfile().PIPPBP.PIPSwitch.CmdType, viewModel.GetAIMenuProfile().PIPPBP.PIPSwitch.CmdValue, 5000);
				}
			}
			else if (viewModel.CurProfile.PIPPBP.PIPPBPOff.Enabled)
			{
				if (viewModel.CurProfile.PIPPBP.PIPSwitch.CmdValue == 0)
				{
					viewModel.CurProfile.PIPPBP.PIPSwitch.CmdValue = 1;
					viewModel.CurProfile.PIPPBP.PBPSwitch.CmdValue = 0;
				}
				else
				{
					viewModel.CurProfile.PIPPBP.PIPSwitch.CmdValue = 0;
					viewModel.CurProfile.PIPPBP.PBPSwitch.CmdValue = 0;
				}
				ChangeValue(type, viewModel.CurProfile.PIPPBP.PIPSwitch.CmdValue);
			}
			break;
		case CommandType.PBPSwitch:
			if (viewModel.GetCurrentControlType() == MonitorCtrlUnit.ControlType.AIMenu)
			{
				if (viewModel.GetAIMenuProfile().PIPPBP.PIPPBPOff.Enabled)
				{
					if (viewModel.GetAIMenuProfile().PIPPBP.PBPSwitch.CmdValue == 0)
					{
						viewModel.GetAIMenuProfile().PIPPBP.PBPSwitch.CmdValue = 1;
						viewModel.GetAIMenuProfile().PIPPBP.PIPSwitch.CmdValue = 0;
					}
					else
					{
						viewModel.GetAIMenuProfile().PIPPBP.PIPSwitch.CmdValue = 0;
						viewModel.GetAIMenuProfile().PIPPBP.PBPSwitch.CmdValue = 0;
					}
					if (this.OnCheckMonitor != null)
					{
						Console.WriteLine("OnCheck Disable");
						this.OnCheckMonitor(null, null);
					}
					viewModel.LongCommand_AIMenu(viewModel.GetAIMenuProfile(), viewModel.GetAIMenuProfile().PIPPBP.PBPSwitch.CmdType, viewModel.GetAIMenuProfile().PIPPBP.PBPSwitch.CmdValue, 5000);
				}
			}
			else if (viewModel.CurProfile.PIPPBP.PIPPBPOff.Enabled)
			{
				if (viewModel.CurProfile.PIPPBP.PBPSwitch.CmdValue == 0)
				{
					viewModel.CurProfile.PIPPBP.PBPSwitch.CmdValue = 1;
					viewModel.CurProfile.PIPPBP.PIPSwitch.CmdValue = 0;
				}
				else
				{
					viewModel.CurProfile.PIPPBP.PIPSwitch.CmdValue = 0;
					viewModel.CurProfile.PIPPBP.PBPSwitch.CmdValue = 0;
				}
				ChangeValue(type, viewModel.CurProfile.PIPPBP.PIPSwitch.CmdValue);
			}
			break;
		}
	}

	private void ViewModel_OnRemoteLongCMD(int type, int value)
	{
		switch ((CommandType)type)
		{
		case CommandType.CurMode:
		{
			int index = Converter.RemoteModeValueConvert(viewModel.GetCurentModel(), value);
			changeModeFromOtherControl(index);
			break;
		}
		case CommandType.InputSource:
			viewModel.CurProfile.Global.InputSource.CmdValue = value;
			ChangeValue(type, value);
			break;
		case CommandType.GameTimer:
			if (value == 0)
			{
				viewModel.CurProfile.Gaming.GameTimer.CmdValue = value;
			}
			if (value > 0)
			{
				viewModel.CurProfile.Gaming.GameTimer.CmdValue = 1;
				viewModel.CurProfile.Gaming.GameTimerSelectedIndex = value - 1;
				preSelectAlarmClockIndex = -1;
				((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
				{
					((Selector)GameTimerRbtnList).SelectedIndex = value - 1;
				});
			}
			ChangeValue(type, value);
			break;
		case CommandType.Crosshair:
			if (value == 0)
			{
				viewModel.CurProfile.Gaming.AICrosshairSwitch.CmdValue = value;
			}
			else
			{
				viewModel.CurProfile.Gaming.AICrosshairSwitch.CmdValue = 1;
				viewModel.CurProfile.Gaming.Crosshair.CmdValue = value - 1;
			}
			ChangeValue(type, value);
			break;
		case CommandType.FPSCounter:
			viewModel.CurProfile.Gaming.FPSCounter.CmdValue = value;
			ChangeValue(type, value);
			break;
		case CommandType.Brightness:
			if (viewModel.CurProfile.Image.Brightness.Enabled)
			{
				viewModel.CurProfile.Image.Brightness.CmdValue = value;
				ChangeValue(type, value);
			}
			break;
		case CommandType.Contrast:
			if (viewModel.CurProfile.Image.Contrast.Enabled)
			{
				viewModel.CurProfile.Image.Contrast.CmdValue = value;
				ChangeValue(type, value);
			}
			break;
		case CommandType.Sharpness:
			viewModel.CurProfile.Image.Sharpness.CmdValue = value;
			ChangeValue(type, value);
			break;
		case CommandType.ContrastEnhance:
			if (viewModel.CurProfile.Perfessional.ContrastEnhance.Enabled)
			{
				viewModel.CurProfile.Perfessional.ContrastEnhance.CmdValue = value;
				ChangeValue(type, value);
			}
			break;
		case CommandType.ColorTemperature:
			if (value == 5 && viewModel.CurProfile.Image.ColorTemperatureCustomEnable)
			{
				viewModel.CurProfile.Image.ColorTemperauter.CmdValue = value;
				ChangeValue(type, value);
			}
			if (viewModel.CurProfile.Image.ColorTemperauter.Enabled)
			{
				viewModel.CurProfile.Image.ColorTemperauter.CmdValue = value;
				ChangeValue(type, value);
			}
			break;
		case CommandType.EyeCare:
			if (viewModel.CurProfile.Perfessional.EyeCare.Enabled)
			{
				viewModel.CurProfile.Perfessional.EyeCare.CmdValue = value;
				ChangeValue(type, value);
			}
			break;
		case CommandType.ImageAntiBlur:
			if (viewModel.CurProfile.Perfessional.ImageAntiBlur.Enabled)
			{
				viewModel.CurProfile.Perfessional.ImageAntiBlur.CmdValue = value;
				ChangeValue(type, value);
			}
			break;
		case CommandType.ScreenSize:
			if (!viewModel.CurProfile.Image.ScreenSize.Enabled)
			{
				break;
			}
			switch (value)
			{
			case 3:
				if (!viewModel.CurProfile.Image.Screensize_11)
				{
					return;
				}
				break;
			case 5:
				if (!viewModel.CurProfile.Image.Screensize_1610)
				{
					return;
				}
				break;
			case 7:
				if (!viewModel.CurProfile.Image.Screensize_245)
				{
					return;
				}
				break;
			case 8:
				if (!viewModel.CurProfile.Image.Screensize_27)
				{
					return;
				}
				break;
			}
			viewModel.CurProfile.Image.ScreenSize.CmdValue = value;
			ChangeValue(type, value);
			break;
		case CommandType.AdaptiveSync:
			if (viewModel.CurProfile.Gaming.AdaptiveSync.Enabled)
			{
				if (viewModel.CurProfile.Gaming.AdaptiveSync.CmdValue == 1)
				{
					viewModel.CurProfile.Gaming.AdaptiveSync.CmdValue = 0;
				}
				else
				{
					viewModel.CurProfile.Gaming.AdaptiveSync.CmdValue = 1;
				}
				ChangeValue(type, value);
			}
			break;
		case CommandType.PIPPBPOff:
			if (!viewModel.CurProfile.PIPPBP.PIPPBPOff.Enabled)
			{
				break;
			}
			if (value == 1)
			{
				viewModel.CurProfile.PIPPBP.PIPSwitch.CmdValue = 1;
				viewModel.CurProfile.PIPPBP.PBPSwitch.CmdValue = 0;
				ChangeValue((int)viewModel.CurProfile.PIPPBP.PIPSwitch.CmdType, 1);
			}
			else if (value == 2)
			{
				viewModel.CurProfile.PIPPBP.PIPSwitch.CmdValue = 0;
				viewModel.CurProfile.PIPPBP.PBPSwitch.CmdValue = 1;
				ChangeValue((int)viewModel.CurProfile.PIPPBP.PBPSwitch.CmdType, 1);
			}
			else
			{
				if (value != 0)
				{
					break;
				}
				if (viewModel.CurProfile.PIPPBP.PIPSwitch.CmdValue == 1)
				{
					viewModel.CurProfile.PIPPBP.PIPSwitch.CmdValue = 0;
					viewModel.CurProfile.PIPPBP.PBPSwitch.CmdValue = 0;
					ChangeValue((int)viewModel.CurProfile.PIPPBP.PIPSwitch.CmdType, 0);
					break;
				}
				if (viewModel.CurProfile.PIPPBP.PBPSwitch.CmdValue == 1)
				{
					viewModel.CurProfile.PIPPBP.PIPSwitch.CmdValue = 0;
					viewModel.CurProfile.PIPPBP.PBPSwitch.CmdValue = 0;
					ChangeValue((int)viewModel.CurProfile.PIPPBP.PBPSwitch.CmdType, 0);
					break;
				}
				viewModel.CurProfile.PIPPBP.PIPSwitch.CmdValue = 0;
				viewModel.CurProfile.PIPPBP.PBPSwitch.CmdValue = 0;
				if (this.OnCheckMonitor != null)
				{
					Console.WriteLine("OnCheck Disable");
					this.OnCheckMonitor(null, null);
				}
				viewModel.LongCommand();
			}
			break;
		case CommandType.RestoreDefault:
			RestoreDefault_OtherControl();
			break;
		}
	}

	private void ViewModel_OnMicroKeySendOptixScopeLongCMD(int size, int ratio)
	{
		if (viewModel.GetCurrentControlType() == MonitorCtrlUnit.ControlType.AIMenu)
		{
			if (viewModel.GetAIMenuProfile().Gaming.OptixScope.Enabled)
			{
				viewModel.GetAIMenuProfile().Gaming.OptixScopeRatio.CmdValue = ratio;
				if (viewModel.GetAIMenuProfile().Gaming.OptixScope.CmdValue == 0)
				{
					viewModel.GetAIMenuProfile().Gaming.OptixScope.CmdValue = 1;
				}
				else
				{
					viewModel.GetAIMenuProfile().Gaming.OptixScope.CmdValue = 0;
				}
				if (this.OnCheckMonitor != null)
				{
					Console.WriteLine("OnCheck Disable");
					this.OnCheckMonitor(null, null);
				}
				viewModel.LongCommand_AIMenu(viewModel.GetAIMenuProfile(), viewModel.GetAIMenuProfile().Gaming.OptixScope.CmdType, viewModel.GetAIMenuProfile().Gaming.OptixScope.CmdValue, 5000);
			}
		}
		else if (viewModel.CurProfile.Gaming.OptixScope.Enabled)
		{
			viewModel.CurProfile.Gaming.OptixScopeRatio.CmdValue = ratio;
			if (viewModel.CurProfile.Gaming.OptixScope.CmdValue == 0)
			{
				viewModel.CurProfile.Gaming.OptixScope.CmdValue = 1;
			}
			else
			{
				viewModel.CurProfile.Gaming.OptixScope.CmdValue = 0;
			}
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.LongCommand(viewModel.CurProfile.Gaming.OptixScope.CmdType, viewModel.CurProfile.Gaming.OptixScope.CmdValue, 5000);
		}
	}

	private void ViewModel_OnMicroKeySendAICrosshair(int icon, int color, int size)
	{
		if (viewModel.GetCurrentControlType() == MonitorCtrlUnit.ControlType.AIMenu)
		{
			if (viewModel.GetAIMenuProfile().Gaming.AICrosshairSwitch.CmdValue == 0)
			{
				viewModel.GetAIMenuProfile().Gaming.AICrosshairSwitch.CmdValue = 1;
			}
			else
			{
				viewModel.GetAIMenuProfile().Gaming.AICrosshairSwitch.CmdValue = 0;
			}
			viewModel.GetAIMenuProfile().Gaming.Crosshair.CmdValue = icon;
			viewModel.GetAIMenuProfile().Gaming.AICrosshairColor.CmdValue = color;
			viewModel.GetAIMenuProfile().Gaming.AICrosshairIconSize.CmdValue = size;
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.LongCommand_AIMenu(viewModel.GetAIMenuProfile());
			return;
		}
		if (viewModel.CurProfile.Gaming.AICrosshairSwitch.CmdValue == 0)
		{
			viewModel.CurProfile.Gaming.AICrosshairSwitch.CmdValue = 1;
		}
		else
		{
			viewModel.CurProfile.Gaming.AICrosshairSwitch.CmdValue = 0;
		}
		viewModel.CurProfile.Gaming.Crosshair.CmdValue = icon;
		viewModel.CurProfile.Gaming.AICrosshairColor.CmdValue = color;
		viewModel.CurProfile.Gaming.AICrosshairIconSize.CmdValue = size;
		viewModel.ChangeCrosshairCustomLocMaxValue(previewCrosshairIconSize);
		previewCrosshairIconSize = size;
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.LongCommand();
	}

	private void ViewModel_OnHotkeyReceived_LongCMD(HotkeyUnit.HotkeyFunction hotkeyType)
	{
		if (hotkeyType == HotkeyUnit.HotkeyFunction.GamingMode)
		{
			if (viewModel.GetCurrentControlType() == MonitorCtrlUnit.ControlType.AIMenu)
			{
				int num = ConvertFactory.GetInstance().ConvertModeTypeToIndex(viewModel.GetAIMenuProfile().Type);
				if (viewModel.MonitorModeList.Count - 1 > num)
				{
					num++;
					if (!viewModel.MonitorModeList[num].Enabled)
					{
						num = 0;
					}
				}
				else
				{
					num = 0;
				}
				viewModel.GetAIMenuProfile().Type = ConvertFactory.GetInstance().ConvertUARTToMode((byte)(num + 48));
				viewModel.LongCommand_AIMenu(viewModel.GetAIMenuProfile());
				return;
			}
			int num2 = ConvertFactory.GetInstance().ConvertModeTypeToIndex(lastMode);
			if (viewModel.MonitorModeList.Count - 1 > num2)
			{
				num2++;
				if (!viewModel.MonitorModeList[num2].Enabled)
				{
					num2 = 0;
				}
			}
			else
			{
				num2 = 0;
			}
			changeModeFromOtherControl(num2);
			return;
		}
		bool isHotPlug = false;
		if (viewModel.GetCurrentControlType() == MonitorCtrlUnit.ControlType.AIMenu)
		{
			if (Converter.SyncHotkeySendValue(viewModel.GetAIMenuProfile(), viewModel.GetCurentModel(), hotkeyType, out isHotPlug))
			{
				if (this.OnCheckMonitor != null)
				{
					Console.WriteLine("OnCheck Disable");
					this.OnCheckMonitor(null, null);
				}
				if (isHotPlug)
				{
					viewModel.LongCommand_AIMenu(viewModel.GetAIMenuProfile(), hotkeyType, 5000);
				}
				else
				{
					viewModel.LongCommand_AIMenu(viewModel.GetAIMenuProfile());
				}
			}
		}
		else if (Converter.SyncHotkeySendValue(viewModel.CurProfile, viewModel.GetCurentModel(), hotkeyType, out isHotPlug))
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			if (isHotPlug)
			{
				viewModel.LongCommand(5000);
			}
			else
			{
				viewModel.LongCommand();
			}
		}
	}

	private void changeModeFromOtherControl(int index)
	{
		lastMode = ConvertFactory.GetInstance().ConvertUARTToMode((byte)(index + 48));
		string path = RegistryUnit.path;
		string standardModeKey = RegistryUnit.standardModeKey;
		int num = (int)lastMode;
		RegistryUnit.SetKeyValue(path, standardModeKey, num.ToString());
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerProfileChanged, CommandType.None, "");
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		RemoveEvent();
		settingStatus = SettingStatus.Running;
		ChangeMode(lastMode);
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			UpdateModeRbtn(index);
			UpdateUI_Mode();
		});
		viewModel.UpdateProfile();
		ChangeProfile();
		settingStatus = SettingStatus.Idle;
	}

	public GlobalSetting GetGlobalSetting()
	{
		return viewModel.CurProfile.Global;
	}

	public void ReceiveNaviKeySetting(object data)
	{
		viewModel.SyncNaviKeyData((GlobalSetting)data);
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.LongCommand();
	}

	private void ViewModel_OnSetLongCMD(byte[] Getbuff, byte[] Behbuff, int HDRStatus)
	{
		if (viewModel.GetCurrentControlType() == MonitorCtrlUnit.ControlType.AIMenu)
		{
			if (Getbuff != null)
			{
				Converter.SyncDataToProfile(viewModel.GetAIMenuProfile(), Getbuff);
			}
			if (Behbuff != null)
			{
				viewModel.SyncProfileBehavior();
				Converter.SyncStatusToProfile(viewModel.GetAIMenuProfile(), viewModel.MonitorModeList, Behbuff);
			}
			if (this.OnAfterCheckCommandDone != null)
			{
				this.OnAfterCheckCommandDone(null, null);
			}
			viewModel.OnPopupCtrlCommandSending = false;
			return;
		}
		if (Getbuff != null)
		{
			if (lastMode != ConvertFactory.GetInstance().ConvertUARTToMode(Getbuff[71]))
			{
				lastMode = ConvertFactory.GetInstance().ConvertUARTToMode(Getbuff[71]);
				string path = RegistryUnit.path;
				string standardModeKey = RegistryUnit.standardModeKey;
				int num = (int)lastMode;
				RegistryUnit.SetKeyValue(path, standardModeKey, num.ToString());
				RemoveEvent();
				settingStatus = SettingStatus.Running;
				ChangeMode(lastMode);
				viewModel.CurProfile.HDRStatus.CmdValue = HDRStatus;
				((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
				{
					UpdateModeRbtn(ConvertFactory.GetInstance().ConvertModeTypeToIndex(lastMode));
					UpdateUI_Mode();
				});
				viewModel.UpdateProfile();
			}
			Converter.SyncDataToProfile(viewModel.CurProfile, Getbuff);
		}
		if (Behbuff != null)
		{
			viewModel.SyncProfileBehavior();
			Converter.SyncStatusToProfile(viewModel.CurProfile, viewModel.MonitorModeList, Behbuff);
		}
		if (this.OnAfterCheckCommandDone != null)
		{
			this.OnAfterCheckCommandDone(null, null);
		}
		viewModel.OnPopupCtrlCommandSending = false;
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
		viewModel.GetCurentModel();
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			UpdatePBPCustomizeBtn();
		});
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
				UpdateModeRbtn(viewModel.ConvertModeTypeToIndex(lastMode));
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
		viewModel.SetCurrentControlType();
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
		viewModel.UpdateUI_CrosshairForStyleChange(type);
	}

	public void Select()
	{
		Console.WriteLine("Select");
		if (!viewModel.CheckApplyStandardProfile())
		{
			return;
		}
		if (viewModel.CheckDeviceStatus() == MonitorCtrlUnit.PageInitStatus.Uninit)
		{
			viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerProfileChanged, CommandType.None, "");
		}
		RemoveEvent();
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		try
		{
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
			UpdateModeRbtn(viewModel.ConvertModeTypeToIndex(lastMode));
			UpdateUI_Mode();
		}
		catch
		{
		}
		viewModel.UpdateProfile();
		ChangeProfile();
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
		viewModel.OnSetLongCMD -= ViewModel_OnSetLongCMD;
		viewModel.OnHotkeyReceived_LongCMD -= ViewModel_OnHotkeyReceived_LongCMD;
		viewModel.OnMicroKeySendAICrosshair -= ViewModel_OnMicroKeySendAICrosshair;
		viewModel.OnMicroKeySendOptixScopeLongCMD -= ViewModel_OnMicroKeySendOptixScopeLongCMD;
		viewModel.OnRemoteLongCMD -= ViewModel_OnRemoteLongCMD;
		viewModel.OnMacroSendLongCMD -= ViewModel_OnMacroSendLongCMD;
		viewModel.RemoveEvent();
	}

	public void Delete()
	{
	}

	public void LoadMonitorStatus(object monitorData, object monitorBehavior, int HDRStatus)
	{
		byte[] array = monitorData as byte[];
		byte[] buff = monitorBehavior as byte[];
		try
		{
			SyncLoadMode(array[71]);
			Converter.SyncDataToProfile(viewModel.CurProfile, array);
			viewModel.CurProfile.HDRStatus.CmdValue = HDRStatus;
			viewModel.SyncProfileBehavior();
			Converter.SyncStatusToProfile(viewModel.CurProfile, viewModel.MonitorModeList, buff);
			SyncLoadDataToProfiles();
			pConvert.SetSourceProfile(viewModel.CurProfile);
			LoadGameTimerSetting();
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				try
				{
					UpdateModeRbtn(viewModel.ConvertModeTypeToIndex(lastMode));
					UpdateUI_Mode();
				}
				catch
				{
				}
			});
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

	private void SyncLoadDataToProfiles()
	{
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Image.ScreenSize = viewModel.CurProfile.Image.ScreenSize;
			modeProfile.Gaming.DSC = viewModel.CurProfile.Gaming.DSC;
			modeProfile.Gaming.AI_Vision = viewModel.CurProfile.Gaming.AI_Vision;
			modeProfile.Gaming.Crosshair = viewModel.CurProfile.Gaming.Crosshair;
			modeProfile.Gaming.AICrosshairSwitch = viewModel.CurProfile.Gaming.AICrosshairSwitch;
			modeProfile.Gaming.AICrosshairIconSize = viewModel.CurProfile.Gaming.AICrosshairIconSize;
			modeProfile.Gaming.AICrosshairColor = viewModel.CurProfile.Gaming.AICrosshairColor;
			modeProfile.Gaming.AICrosshairColorR = viewModel.CurProfile.Gaming.AICrosshairColorR;
			modeProfile.Gaming.AICrosshairColorG = viewModel.CurProfile.Gaming.AICrosshairColorG;
			modeProfile.Gaming.AICrosshairColorB = viewModel.CurProfile.Gaming.AICrosshairColorB;
			modeProfile.Gaming.ScreenAssistancePX = viewModel.CurProfile.Gaming.ScreenAssistancePX;
			modeProfile.Gaming.ScreenAssistancePY = viewModel.CurProfile.Gaming.ScreenAssistancePY;
			modeProfile.Gaming.KVM_Upstream = viewModel.CurProfile.Gaming.KVM_Upstream;
			modeProfile.Gaming.KVM_TypeC = viewModel.CurProfile.Gaming.KVM_TypeC;
			modeProfile.Gaming.OptixScope = viewModel.CurProfile.Gaming.OptixScope;
			modeProfile.Gaming.OptixScopeRatio = viewModel.CurProfile.Gaming.OptixScopeRatio;
			modeProfile.Gaming.AdaptiveSync = viewModel.CurProfile.Gaming.AdaptiveSync;
			modeProfile.Gaming.GameTimer = viewModel.CurProfile.Gaming.GameTimer;
			modeProfile.Gaming.GameTimerSelectedIndex = viewModel.CurProfile.Gaming.GameTimerSelectedIndex;
			modeProfile.Gaming.GameMinTime1 = viewModel.CurProfile.Gaming.GameMinTime1;
			modeProfile.Gaming.GameMinTime2 = viewModel.CurProfile.Gaming.GameMinTime2;
			modeProfile.Gaming.GameMinTime3 = viewModel.CurProfile.Gaming.GameMinTime3;
			modeProfile.Gaming.GameMinTime4 = viewModel.CurProfile.Gaming.GameMinTime4;
			modeProfile.Gaming.GameSecTime1 = viewModel.CurProfile.Gaming.GameSecTime1;
			modeProfile.Gaming.GameSecTime2 = viewModel.CurProfile.Gaming.GameSecTime2;
			modeProfile.Gaming.GameSecTime3 = viewModel.CurProfile.Gaming.GameSecTime3;
			modeProfile.Gaming.GameSecTime4 = viewModel.CurProfile.Gaming.GameSecTime4;
			modeProfile.Gaming.AlarmClockPX = viewModel.CurProfile.Gaming.AlarmClockPX;
			modeProfile.Gaming.AlarmClockPY = viewModel.CurProfile.Gaming.AlarmClockPY;
			modeProfile.Gaming.GameTimerCounterLoc = viewModel.CurProfile.Gaming.GameTimerCounterLoc;
			modeProfile.PIPPBP = viewModel.CurProfile.PIPPBP;
			modeProfile.MSIOLEDCare = viewModel.CurProfile.MSIOLEDCare;
			modeProfile.Global = viewModel.CurProfile.Global;
			modeProfile.Image.DisplayHDR = viewModel.CurProfile.Image.DisplayHDR;
			modeProfile.PanelResolutionType = viewModel.CurProfile.PanelResolutionType;
		}
	}

	public void LoadMonitorStatus(object monitorData)
	{
	}

	private void SyncGlobalSetting()
	{
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Global.ECOFriendly = viewModel.CurProfile.Global.ECOFriendly;
			modeProfile.Global.PowerLED = viewModel.CurProfile.Global.PowerLED;
			modeProfile.Global.OSDTimerOut = viewModel.CurProfile.Global.OSDTimerOut;
			modeProfile.Global.Transparency = viewModel.CurProfile.Global.Transparency;
			modeProfile.Global.PowerButton = viewModel.CurProfile.Global.PowerButton;
			modeProfile.Global.HDMI2_1 = viewModel.CurProfile.Global.HDMI2_1;
			modeProfile.Global.HDMICEC = viewModel.CurProfile.Global.HDMICEC;
			modeProfile.Global.Information = viewModel.CurProfile.Global.Information;
			modeProfile.Global.TypeCPDCharge = viewModel.CurProfile.Global.TypeCPDCharge;
			modeProfile.Image.DisplayHDR = viewModel.CurProfile.Image.DisplayHDR;
			modeProfile.MSIOLEDCare = viewModel.CurProfile.MSIOLEDCare;
			modeProfile.Gaming.DSC = viewModel.CurProfile.Gaming.DSC;
			modeProfile.Gaming.AI_Vision = viewModel.CurProfile.Gaming.AI_Vision;
			modeProfile.PanelResolutionType = viewModel.CurProfile.PanelResolutionType;
			modeProfile.Global.InputSource = viewModel.CurProfile.Global.InputSource;
			modeProfile.Global.Autoscan = viewModel.CurProfile.Global.Autoscan;
		}
	}

	public void RemoveEvent()
	{
		if (eventCount != 0)
		{
			eventCount--;
			Console.WriteLine("Standard GI RemoveEvent");
		}
	}

	public void AddEvent()
	{
		if (eventCount != 1)
		{
			eventCount++;
			Console.WriteLine("Standard GI AddEvent");
		}
	}

	public void SendBehaviorCMD(BaseCmd cmd)
	{
	}

	private void PIPRbtn_Checked(object sender, RoutedEventArgs e)
	{
	}

	private void PBPRbtn_Checked(object sender, RoutedEventArgs e)
	{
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
			ModeProfiles.Add(PageFactory.GetModeTemplate(PageFactory.ModeType.BlackWhite, name, viewModel.GetCurentModel(), viewModel.GetUARTVersion()));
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
		viewModel.LongCMDResetProfileModeIndex(data);
	}

	private void UpdateUI()
	{
		UpdateModeRbtns();
		RemoveEvent();
		UpdateUI_Mode();
		UpdateUI_FunctionText();
		UpdateUI_MutilLanguage();
		UpdateProfileItemOrder();
		UpdateAutoLaunchStatus();
		viewModel.GetCurentModel();
		((UIElement)NightVisionPanel).Visibility = (Visibility)2;
		viewModel.GetCurentModel();
		((UIElement)OptixScopePanel).Visibility = (Visibility)0;
		((UIElement)ScopeSizeList).IsEnabled = false;
		((UIElement)ScopeSizeList).Visibility = (Visibility)2;
		viewModel.GetCurentModel();
		((UIElement)AutoScanPanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)HDMICECPanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)PowerLEDPanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)ECOFriendlyPanel).Visibility = (Visibility)2;
		viewModel.GetCurentModel();
		((UIElement)MysticLightPanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)ColorHueSettingPanel).Visibility = (Visibility)2;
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
				3 => InputSourcePanel, 
				4 => PIPPBPPanel, 
				5 => MSIOledCarePanel, 
				6 => SystemSettingPanel, 
				10 => RefreshRatePanel, 
				11 => AlarmClockPanel, 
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
				InputTB.IsChecked = savedItemsCollapse[j];
				break;
			case 4:
				PIPTB.IsChecked = savedItemsCollapse[j];
				break;
			case 5:
				OLEDTB.IsChecked = savedItemsCollapse[j];
				break;
			case 6:
				SSTB.IsChecked = savedItemsCollapse[j];
				break;
			case 10:
				FPSTB.IsChecked = savedItemsCollapse[j];
				break;
			case 11:
				GTTB.IsChecked = savedItemsCollapse[j];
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
		viewModel.GetCurentModel();
		((ContentControl)MPRTCbx).Content = "MPRT";
	}

	private void UpdateUI_CheckFunction()
	{
		viewModel.GetCurentModel();
		((UIElement)HDMICECPanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)MysticLightPanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)BrightnessUniformityPanel).Visibility = (Visibility)2;
		viewModel.GetCurentModel();
		((UIElement)LocalDimmingSBXPanel).Visibility = (Visibility)2;
		viewModel.GetCurentModel();
		((UIElement)LocalDimmingPanel).Visibility = (Visibility)2;
		((UIElement)HaloDimmingPanel).Visibility = (Visibility)2;
		viewModel.GetCurentModel();
		((UIElement)AI_DualModeBorder).Visibility = (Visibility)2;
		viewModel.GetCurentModel();
		((UIElement)PBPModePanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)MPRTPanel).Visibility = (Visibility)0;
		((UIElement)HDCRPanel).Visibility = (Visibility)2;
		viewModel.GetCurentModel();
		((UIElement)MSIOledCarePanel).Visibility = (Visibility)0;
		((UIElement)Detections1Panel).Visibility = (Visibility)0;
		((UIElement)ResponseTimePanel).Visibility = (Visibility)2;
		((UIElement)PanelProtectBtn).Visibility = (Visibility)0;
		((UIElement)V2DetectionsPanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)AIVisionBorder).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)DSCPanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)ColorSettingPanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)TypeCPDChargePanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)HDMIPanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)DisplayHDRPanel).Visibility = (Visibility)0;
		UpdatePIPPBPLayout();
	}

	private void UpdatePIPPBPLayout()
	{
		viewModel.GetCurentModel();
		((UIElement)PIPPBPPanel).Visibility = (Visibility)0;
	}

	private void UpdateResizeLayout()
	{
	}

	private void UpdateUI_Mode()
	{
		PopupClose();
		viewModel.UpdateIconPos();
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
		UpdateModeRbtn(viewModel.ConvertModeTypeToIndex(viewModel.CurProfile.Type));
	}

	private void UpdateUI_Crosshair()
	{
		viewModel.GetCurentModel();
		((UIElement)SmartCrosshairColorPanel).Visibility = (Visibility)0;
	}

	private void UpdateUI_GameTimer()
	{
		int num = viewModel.CurProfile.Gaming.GameTimerSelectedIndex;
		if (num < 0 || num > ((CollectionView)((ItemsControl)GameTimerRbtnList).Items).Count)
		{
			num = 0;
		}
		((Selector)GameTimerRbtnList).SelectedIndex = num;
	}

	private void UpdateUI_PIPPBP()
	{
		int cmdValue = viewModel.CurProfile.PIPPBP.PBPSwitch.CmdValue;
		viewModel.OnSetPBPMode(cmdValue);
	}

	private void ChangeMode(PageFactory.ModeType modeNumber)
	{
		SwitchCurrentProfile(modeNumber);
	}

	private void UpdateModeRbtn(int index)
	{
		((Selector)ModeCombobox).SelectedIndex = index;
	}

	private void ChangeProfile()
	{
		viewModel.SyncProfileBehavior();
		viewModel.LongCommand_ChangeProfile();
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

	private void SyncLoadMode(byte value)
	{
		lastMode = viewModel.ConvertUARTToMode(value);
		string path = RegistryUnit.path;
		string standardModeKey = RegistryUnit.standardModeKey;
		int num = (int)lastMode;
		RegistryUnit.SetKeyValue(path, standardModeKey, num.ToString());
		SwitchCurrentProfile(lastMode);
		int num2 = viewModel.MonitorModeList.FindIndex((ModeInfo p) => p.Type == lastMode);
		if (num2 >= 0 && num2 < viewModel.MonitorModeList.Count)
		{
			((Selector)ModeCombobox).SelectedIndex = num2;
		}
		else
		{
			((Selector)ModeCombobox).SelectedIndex = 0;
		}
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
			UpdateModeRbtn(viewModel.ConvertModeTypeToIndex(lastMode));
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
			UpdateModeRbtn(viewModel.ConvertModeTypeToIndex(lastMode));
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

	private void ChangeValueWithDelayTime(int type, int value, int delayTime)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.LongCommand((CommandType)type, value, delayTime);
	}

	private void ChangeValue(int type, int value)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.LongCommand((CommandType)type, value, 0);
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
	}

	private void GetPIPPBPStatus()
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
		viewModel.LongCommand();
	}

	private void SwitchCbx_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is CheckBox) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = Convert.ToInt32(((ToggleButton)obj).IsChecked);
		CommandType commandType = (CommandType)num;
		if (commandType == CommandType.AdaptiveSync || commandType == CommandType.ImageAntiBlur || (uint)(commandType - 185) <= 1u)
		{
			ChangeValueWithDelayTime(num, value, 5000);
		}
		else
		{
			ChangeValue(num, value);
		}
	}

	private void Slider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is Slider) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = (sliderValue = (int)((RangeBase)obj).Value);
		sliderType = type;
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
		Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		_ = ((Selector)obj).SelectedIndex;
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.LongCommand();
	}

	private void AlarmClockLocation_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object obj = ((sender is ListView) ? sender : null);
		Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		_ = ((Selector)obj).SelectedIndex;
		if (((ToggleButton)AlarmClockSwitch).IsChecked == false)
		{
			SyncAlarmClockStatus();
			return;
		}
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.LongCommand();
		SyncAlarmClockStatus();
	}

	private void RefreshRateLocSwitch_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		Convert.ToInt32(((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked);
		viewModel.LongCommand();
	}

	private void AlarmClockSwitch_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.LongCommand();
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

	private void AlarmClock_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (preSelectAlarmClockIndex == -1)
		{
			preSelectAlarmClockIndex = num;
		}
	}

	private void AlarmClockSelection(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (preSelectAlarmClockIndex == num)
		{
			return;
		}
		preSelectAlarmClockIndex = num;
		viewModel.CurProfile.Gaming.GameTimerSelectedIndex = num - 1;
		if (((ToggleButton)AlarmClockSwitch).IsChecked == true)
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.LongCommand();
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
		if (settingStatus == SettingStatus.Running)
		{
			return;
		}
		object obj = ((sender is RadioButton) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag);
		if (((ToggleButton)obj).IsChecked != true)
		{
			viewModel.CurProfile.Gaming.Crosshair.CmdValue = num - 1;
			if (((ToggleButton)CrosshairStartBtn).IsChecked != false)
			{
				viewModel.LongCommand();
			}
		}
	}

	private void OptixScopeSwitch_Click(object sender, RoutedEventArgs e)
	{
		ChangeValueWithDelayTime((int)viewModel.CurProfile.Gaming.OptixScope.CmdType, viewModel.CurProfile.Gaming.OptixScope.CmdValue, 5000);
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
		viewModel.ResetScreenAssistancePos_LongCMD();
		SetSyncCrosshairPos();
		viewModel.LongCommand();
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
			case CommandType.OSDPosition:
				if (Convert.ToInt32(val.Text) > viewModel.OSDMemuPosXMax)
				{
					val.Text = viewModel.OSDMemuPosXMax.ToString();
				}
				break;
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
			case CommandType.OSDPosition:
				if (Convert.ToInt32(val.Text) > viewModel.OSDMemuPosYMax)
				{
					val.Text = viewModel.OSDMemuPosYMax.ToString();
				}
				break;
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
			if (((ToggleButton)AlarmClockSwitch).IsChecked == false)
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
		viewModel.UpdatePrePositionValue(commandType);
		viewModel.LongCommand();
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
			if (((ToggleButton)AlarmClockSwitch).IsChecked == false)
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
		viewModel.UpdatePrePositionValue(commandType);
		viewModel.LongCommand();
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
			if (((ToggleButton)AlarmClockSwitch).IsChecked == false)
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
		viewModel.UpdatePrePositionValue(commandType);
		viewModel.LongCommand();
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
		if (commandType == CommandType.AlarmClockCustomPosition && ((ToggleButton)AlarmClockSwitch).IsChecked == false)
		{
			SyncAlarmClockStatus();
			return;
		}
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.UpdatePrePositionValue(commandType);
		viewModel.LongCommand();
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
		if (commandType == CommandType.AlarmClockCustomPosition && ((ToggleButton)AlarmClockSwitch).IsChecked == false)
		{
			SyncAlarmClockStatus();
			return;
		}
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.UpdatePrePositionValue(commandType);
		viewModel.LongCommand();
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
		if (colorCBValue != selectedIndex)
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			Console.WriteLine("ComboBox_SelectionChanged:" + num);
			viewModel.LongCommand();
			OnProfileChanged();
		}
	}

	private void ColorTemperatureCob_DropDownOpened(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		colorCBValue = selectedIndex;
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
		ChangeValueWithDelayTime((int)viewModel.CurProfile.Image.ScreenSize.CmdType, value, 5000);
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
		viewModel.CurProfile.PIPPBP.AudioSwitch.CmdValue = 1;
		viewModel.LongCommand();
		viewModel.CurProfile.PIPPBP.AudioSwitch.CmdValue = 0;
	}

	private void DisplaySwitchBtn_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.LongCMDDisplaySwitch();
		viewModel.LongCommand();
	}

	private void RestoreDefault_OtherControl()
	{
		if (!viewModel.GetSending())
		{
			viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerProfileChanged, CommandType.None, "");
			viewModel.RestoreDefaultLongCMD();
			sliderType = -1;
			sliderValue = -1;
			SaveProfileToStandardProfiles(viewModel.CurProfile);
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				UpdateUI_Mode();
			});
			viewModel.UpdateProfile();
			Console.WriteLine("Before ChangeProfile:" + viewModel.GetSending());
			ChangeProfile();
			Console.WriteLine("After ChangeProfile:" + viewModel.GetSending());
			OnProfileChanged();
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
		}
	}

	private void test()
	{
		Thread.Sleep(10000);
	}

	private void RestoreBtn_Click(object sender, RoutedEventArgs e)
	{
		if (!viewModel.GetSending())
		{
			viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerProfileChanged, CommandType.None, "");
			viewModel.RestoreDefaultLongCMD();
			SaveProfileToStandardProfiles(viewModel.CurProfile);
			UpdateUI_Mode();
			viewModel.UpdateProfile();
			Console.WriteLine("Before ChangeProfile:" + viewModel.GetSending());
			ChangeProfile();
			Console.WriteLine("After ChangeProfile:" + viewModel.GetSending());
			OnProfileChanged();
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
		}
	}

	private void AdaptiveSyncBtn_Click(object sender, RoutedEventArgs e)
	{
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

	private void LoadGameTimerSetting()
	{
		viewModel.AlarmClockList[0].Min = viewModel.CurProfile.Gaming.GameMinTime1;
		viewModel.AlarmClockList[0].Sec = viewModel.CurProfile.Gaming.GameSecTime1;
		viewModel.AlarmClockList[1].Min = viewModel.CurProfile.Gaming.GameMinTime2;
		viewModel.AlarmClockList[1].Sec = viewModel.CurProfile.Gaming.GameSecTime2;
		viewModel.AlarmClockList[2].Min = viewModel.CurProfile.Gaming.GameMinTime3;
		viewModel.AlarmClockList[2].Sec = viewModel.CurProfile.Gaming.GameSecTime3;
		viewModel.AlarmClockList[3].Min = viewModel.CurProfile.Gaming.GameMinTime4;
		viewModel.AlarmClockList[3].Sec = viewModel.CurProfile.Gaming.GameSecTime4;
	}

	private void SyncAlarmClockStatus()
	{
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Gaming.GameTimerSelectedIndex = viewModel.CurProfile.Gaming.GameTimerSelectedIndex;
			modeProfile.Gaming.GameTimer = viewModel.CurProfile.Gaming.GameTimer;
			modeProfile.Gaming.GameTimerCounterLoc = viewModel.CurProfile.Gaming.GameTimerCounterLoc;
			modeProfile.Gaming.AlarmClockPX = viewModel.CurProfile.Gaming.AlarmClockPX;
			modeProfile.Gaming.AlarmClockPY = viewModel.CurProfile.Gaming.AlarmClockPY;
			modeProfile.Gaming.GameMinTime1 = viewModel.CurProfile.Gaming.GameMinTime1;
			modeProfile.Gaming.GameSecTime1 = viewModel.CurProfile.Gaming.GameSecTime1;
			modeProfile.Gaming.GameMinTime2 = viewModel.CurProfile.Gaming.GameMinTime2;
			modeProfile.Gaming.GameSecTime2 = viewModel.CurProfile.Gaming.GameSecTime2;
			modeProfile.Gaming.GameMinTime3 = viewModel.CurProfile.Gaming.GameMinTime3;
			modeProfile.Gaming.GameSecTime3 = viewModel.CurProfile.Gaming.GameSecTime3;
			modeProfile.Gaming.GameMinTime4 = viewModel.CurProfile.Gaming.GameMinTime4;
			modeProfile.Gaming.GameSecTime4 = viewModel.CurProfile.Gaming.GameSecTime4;
		}
	}

	private void GetAlarmClockStatus()
	{
		viewModel.GetAlarmClockInfo();
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Gaming.GameTimerSelectedIndex = viewModel.CurProfile.Gaming.GameTimerSelectedIndex;
			modeProfile.Gaming.GameTimer = viewModel.CurProfile.Gaming.GameTimer;
			modeProfile.Gaming.GameTimerCounterLoc = viewModel.CurProfile.Gaming.GameTimerCounterLoc;
			modeProfile.Gaming.AlarmClockPX = viewModel.CurProfile.Gaming.AlarmClockPX;
			modeProfile.Gaming.AlarmClockPY = viewModel.CurProfile.Gaming.AlarmClockPY;
			modeProfile.Gaming.GameMinTime1 = viewModel.CurProfile.Gaming.GameMinTime1;
			modeProfile.Gaming.GameSecTime1 = viewModel.CurProfile.Gaming.GameSecTime1;
			modeProfile.Gaming.GameMinTime2 = viewModel.CurProfile.Gaming.GameMinTime2;
			modeProfile.Gaming.GameSecTime2 = viewModel.CurProfile.Gaming.GameSecTime2;
			modeProfile.Gaming.GameMinTime3 = viewModel.CurProfile.Gaming.GameMinTime3;
			modeProfile.Gaming.GameSecTime3 = viewModel.CurProfile.Gaming.GameSecTime3;
			modeProfile.Gaming.GameMinTime4 = viewModel.CurProfile.Gaming.GameMinTime4;
			modeProfile.Gaming.GameSecTime4 = viewModel.CurProfile.Gaming.GameSecTime4;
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
			modeProfile.Gaming.KVM_Upstream.CmdValue = viewModel.CurProfile.Gaming.KVM_Upstream.CmdValue;
			modeProfile.Gaming.KVM_TypeC.CmdValue = viewModel.CurProfile.Gaming.KVM_TypeC.CmdValue;
		}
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
		object obj = ((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = Convert.ToInt32(((ToggleButton)obj).IsChecked);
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

	private void SyncCrosshairStatus()
	{
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Gaming.Crosshair = viewModel.CurProfile.Gaming.Crosshair;
			modeProfile.Gaming.CrosshairEnable = viewModel.CurProfile.Gaming.CrosshairEnable;
			modeProfile.Gaming.SmartCrosshairColor = viewModel.CurProfile.Gaming.SmartCrosshairColor;
			modeProfile.Gaming.AICrosshairSwitch = viewModel.CurProfile.Gaming.AICrosshairSwitch;
			modeProfile.Gaming.AICrosshairIconSize = viewModel.CurProfile.Gaming.AICrosshairIconSize;
			modeProfile.Gaming.AICrosshairColor = viewModel.CurProfile.Gaming.AICrosshairColor;
			modeProfile.Gaming.AICrosshairColorR = viewModel.CurProfile.Gaming.AICrosshairColorR;
			modeProfile.Gaming.AICrosshairColorG = viewModel.CurProfile.Gaming.AICrosshairColorG;
			modeProfile.Gaming.AICrosshairColorB = viewModel.CurProfile.Gaming.AICrosshairColorB;
		}
	}

	private void SetSyncCrosshairPos()
	{
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Gaming.ScreenAssistancePX = viewModel.CurProfile.Gaming.ScreenAssistancePX;
			modeProfile.Gaming.ScreenAssistancePY = viewModel.CurProfile.Gaming.ScreenAssistancePY;
		}
	}

	private void GetSyncCrosshairPos()
	{
		foreach (ProfileInfo modeProfile in ModeProfiles)
		{
			modeProfile.Gaming.ScreenAssistancePX = viewModel.CurProfile.Gaming.ScreenAssistancePX;
			modeProfile.Gaming.ScreenAssistancePY = viewModel.CurProfile.Gaming.ScreenAssistancePY;
		}
	}

	private void TypeCPDChargeCbx_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = Convert.ToInt32(((ToggleButton)obj).IsChecked);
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
		pbpmodecustomizeLastDisplayTime = DateTime.Now;
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 2;
		ChangeValue((int)viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdType, viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue);
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 0;
	}

	private void PBPModeCustomizeLeftBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 3;
		ChangeValue((int)viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdType, viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue);
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 0;
	}

	private void PBPModeCustomizeRightBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 4;
		ChangeValue((int)viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdType, viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue);
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 0;
	}

	private void PBPModeCustomizeApplyBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 1;
		ChangeValue((int)viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdType, viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue);
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 0;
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
		viewModel.GetCurentModel();
		((UIElement)PBPModeCustomizeBtnsPanel).Visibility = (Visibility)2;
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
			commandType = (CommandType)num;
			if (commandType == CommandType.HDMI2_1 || commandType == CommandType.DisplayHDR)
			{
				ChangeValueWithDelayTime(num, num2, 5000);
			}
			else
			{
				ChangeValue(num, num2);
			}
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
		object obj = ((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = Convert.ToInt32(((ToggleButton)obj).IsChecked);
		ChangeValueWithDelayTime(type, value, 5000);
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
			if (dragAdorner != null)
			{
				((UIElement)dragAdorner).Visibility = (Visibility)2;
			}
			dragAdorner = new DragAdorner((UIElement)(object)MainView, (FrameworkElement)(object)selectedItem);
			layer = AdornerLayer.GetAdornerLayer((Visual)(object)MainView);
			layer.Add((Adorner)(object)dragAdorner);
			dragAdorner.SetOffsets(((Point)(ref mouseDownPoint)).X - 31.0, ((Point)(ref mouseDownPoint)).Y - 105.0);
			((UIElement)dragAdorner).Visibility = (Visibility)0;
		}
	}

	private void ItemPanel_MouseUp(object sender, MouseButtonEventArgs e)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		if (viewModel.ChangePosition)
		{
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
				layer.Remove((Adorner)(object)dragAdorner);
			}
			layer = null;
			dragAdorner = null;
			selectedItem = null;
			isDrag = false;
		}
		Console.WriteLine(((FrameworkElement)(Grid)sender).Name);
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

	private void MainView_MouseUp(object sender, MouseButtonEventArgs e)
	{
		if (dragAdorner != null)
		{
			((UIElement)dragAdorner).Visibility = (Visibility)2;
		}
	}

	private void MonitorControlWindow_MouseUp(object sender, MouseButtonEventArgs e)
	{
		if (dragAdorner != null)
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
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			RemoveEvent();
			settingStatus = SettingStatus.Running;
			ChangeMode(modeType2);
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
		InputTB.IsChecked = value;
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

	private void SmartCrosshairPanel_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)SmartCrosshairPanel).ActualWidth == AINColumn1.ActualWidth && !viewModel.AINWarp)
		{
			viewModel.AINWarp = true;
			ainWarpWidth = ((FrameworkElement)AINContext).ActualWidth;
			viewModel.GetCurentModel();
			Grid.SetRow((UIElement)(object)SmartCrosshairPanel, 0);
			Grid.SetRowSpan((UIElement)(object)SmartCrosshairPanel, 1);
			Grid.SetRow((UIElement)(object)AIFunction1, 1);
			Grid.SetRowSpan((UIElement)(object)AIFunction1, 1);
			Grid.SetRow((UIElement)(object)AIFunction2, 2);
			Grid.SetRowSpan((UIElement)(object)AIFunction2, 1);
			Grid.SetColumn((UIElement)(object)SmartCrosshairPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)SmartCrosshairPanel, 3);
			Grid.SetColumn((UIElement)(object)AIFunction1, 0);
			Grid.SetColumnSpan((UIElement)(object)AIFunction1, 3);
			Grid.SetColumn((UIElement)(object)AIFunction2, 0);
			Grid.SetColumnSpan((UIElement)(object)AIFunction2, 3);
		}
	}

	private void AINContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)AINContext).ActualWidth < 1095.0 && !viewModel.AINWarp)
		{
			viewModel.AINWarp = true;
			viewModel.GetCurentModel();
			Grid.SetRow((UIElement)(object)SmartCrosshairPanel, 0);
			Grid.SetRowSpan((UIElement)(object)SmartCrosshairPanel, 1);
			Grid.SetRow((UIElement)(object)AIFunction1, 1);
			Grid.SetRowSpan((UIElement)(object)AIFunction1, 1);
			Grid.SetRow((UIElement)(object)AIFunction2, 2);
			Grid.SetRowSpan((UIElement)(object)AIFunction2, 1);
			Grid.SetColumn((UIElement)(object)SmartCrosshairPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)SmartCrosshairPanel, 3);
			Grid.SetColumn((UIElement)(object)AIFunction1, 0);
			Grid.SetColumnSpan((UIElement)(object)AIFunction1, 3);
			Grid.SetColumn((UIElement)(object)AIFunction2, 0);
			Grid.SetColumnSpan((UIElement)(object)AIFunction2, 3);
		}
		else if (((FrameworkElement)AINContext).ActualWidth >= 1095.0 && viewModel.AINWarp)
		{
			viewModel.AINWarp = false;
			viewModel.GetCurentModel();
			Grid.SetColumn((UIElement)(object)SmartCrosshairPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)SmartCrosshairPanel, 1);
			Grid.SetColumn((UIElement)(object)AIFunction1, 1);
			Grid.SetColumnSpan((UIElement)(object)AIFunction1, 1);
			Grid.SetColumn((UIElement)(object)AIFunction2, 2);
			Grid.SetColumnSpan((UIElement)(object)AIFunction2, 1);
			Grid.SetRow((UIElement)(object)SmartCrosshairPanel, 0);
			Grid.SetRowSpan((UIElement)(object)SmartCrosshairPanel, 3);
			Grid.SetRow((UIElement)(object)AIFunction1, 0);
			Grid.SetRowSpan((UIElement)(object)AIFunction1, 3);
			Grid.SetRow((UIElement)(object)AIFunction2, 0);
			Grid.SetRowSpan((UIElement)(object)AIFunction2, 3);
		}
	}

	private void GFFunctions_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		Console.WriteLine("GFFunctions width:" + ((FrameworkElement)GFFunctions1).ActualWidth);
		if (((FrameworkElement)GFFunctions1).ActualWidth < 790.0 && !viewModel.GFWarp)
		{
			viewModel.GFWarp = true;
			Grid.SetRow((UIElement)(object)OptixScopePanel, 1);
			Grid.SetColumn((UIElement)(object)OptixScopePanel, 0);
			Grid.SetColumnSpan((UIElement)(object)OptixScopePanel, 2);
			Grid.SetColumnSpan((UIElement)(object)GFSettings, 2);
		}
		else if (((FrameworkElement)GFFunctions1).ActualWidth >= 790.0 && viewModel.GFWarp)
		{
			viewModel.GFWarp = false;
			Grid.SetRow((UIElement)(object)OptixScopePanel, 0);
			Grid.SetColumn((UIElement)(object)OptixScopePanel, 1);
			Grid.SetColumnSpan((UIElement)(object)OptixScopePanel, 1);
			Grid.SetColumnSpan((UIElement)(object)GFSettings, 1);
		}
	}

	private void GFFunctions2_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)GFFunctions2).ActualWidth < 730.0 && !viewModel.GFWarp2)
		{
			viewModel.GFWarp2 = true;
			Grid.SetRow((UIElement)(object)KVMPanel, 1);
			Grid.SetColumn((UIElement)(object)KVMPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)KVMPanel, 2);
			Grid.SetColumnSpan((UIElement)(object)TimerPanel, 2);
		}
		else if (((FrameworkElement)GFFunctions1).ActualWidth >= 730.0 && viewModel.GFWarp2)
		{
			viewModel.GFWarp2 = false;
			Grid.SetRow((UIElement)(object)KVMPanel, 0);
			Grid.SetColumn((UIElement)(object)KVMPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)KVMPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)TimerPanel, 1);
		}
	}

	private void GFFunctions3_SizeChanged(object sender, SizeChangedEventArgs e)
	{
	}

	private void GFContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
	}

	private void ImageContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)ImageContext).ActualWidth < 1530.0 && !viewModel.ImageWarp2)
		{
			viewModel.ImageWarp2 = true;
			Grid.SetRow((UIElement)(object)ImageCombobox, 1);
			Grid.SetColumn((UIElement)(object)ImageCombobox, 0);
			Grid.SetColumnSpan((UIElement)(object)ImageCombobox, 2);
			Grid.SetColumnSpan((UIElement)(object)ModeSetting1, 2);
		}
		else if (((FrameworkElement)ImageContext).ActualWidth >= 1530.0 && viewModel.ImageWarp2)
		{
			viewModel.ImageWarp2 = false;
			Grid.SetRow((UIElement)(object)ImageCombobox, 0);
			Grid.SetColumn((UIElement)(object)ImageCombobox, 1);
			Grid.SetColumnSpan((UIElement)(object)ImageCombobox, 1);
			Grid.SetColumnSpan((UIElement)(object)ModeSetting1, 1);
		}
	}

	private void ImageSlider_SizeChanged(object sender, SizeChangedEventArgs e)
	{
	}

	private void ModeSetting1_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)ModeSetting1).ActualWidth < 770.0 && !viewModel.ImageWarp)
		{
			viewModel.ImageWarp = true;
			Grid.SetRow((UIElement)(object)SixAxisSliderPanel, 1);
			Grid.SetColumn((UIElement)(object)SixAxisSliderPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)SixAxisSliderPanel, 2);
			Grid.SetColumnSpan((UIElement)(object)ImageSwitchs, 2);
		}
		else if (((FrameworkElement)ModeSetting1).ActualWidth >= 770.0 && viewModel.ImageWarp)
		{
			viewModel.ImageWarp = false;
			Grid.SetRow((UIElement)(object)SixAxisSliderPanel, 0);
			Grid.SetColumn((UIElement)(object)SixAxisSliderPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)SixAxisSliderPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)ImageSwitchs, 1);
		}
	}

	private void InputSourcePanel_SizeChanged(object sender, SizeChangedEventArgs e)
	{
	}

	private void SysContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)SysContext).ActualWidth < 700.0 && !viewModel.SysWarp)
		{
			viewModel.SysWarp = true;
			Grid.SetRow((UIElement)(object)SystemSettingCombobx, 0);
			Grid.SetRowSpan((UIElement)(object)SystemSettingCombobx, 1);
			Grid.SetColumnSpan((UIElement)(object)SystemSettingCombobx, 3);
			Grid.SetRow((UIElement)(object)MysticLightPanel, 1);
			Grid.SetRowSpan((UIElement)(object)MysticLightPanel, 1);
			Grid.SetColumn((UIElement)(object)MysticLightPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)MysticLightPanel, 3);
			Grid.SetRow((UIElement)(object)SystemSettingSwitch, 2);
			Grid.SetRowSpan((UIElement)(object)SystemSettingSwitch, 1);
			Grid.SetColumn((UIElement)(object)SystemSettingSwitch, 0);
			Grid.SetColumnSpan((UIElement)(object)SystemSettingSwitch, 3);
		}
		else if (((FrameworkElement)SysContext).ActualWidth >= 700.0 && viewModel.SysWarp)
		{
			viewModel.SysWarp = false;
			Grid.SetRow((UIElement)(object)SystemSettingCombobx, 0);
			Grid.SetRowSpan((UIElement)(object)SystemSettingCombobx, 3);
			Grid.SetColumnSpan((UIElement)(object)SystemSettingCombobx, 1);
			Grid.SetRow((UIElement)(object)MysticLightPanel, 0);
			Grid.SetRowSpan((UIElement)(object)MysticLightPanel, 3);
			Grid.SetColumn((UIElement)(object)MysticLightPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)MysticLightPanel, 1);
			Grid.SetRow((UIElement)(object)SystemSettingSwitch, 0);
			Grid.SetRowSpan((UIElement)(object)SystemSettingSwitch, 3);
			Grid.SetColumn((UIElement)(object)SystemSettingSwitch, 2);
			Grid.SetColumnSpan((UIElement)(object)SystemSettingSwitch, 1);
		}
	}

	private void MSIOLEDCareContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)MSIOLEDCareContext).ActualWidth < 1016.0 && !viewModel.OLEDWarp)
		{
			viewModel.OLEDWarp = true;
			Grid.SetColumn((UIElement)(object)OLEDCareFunction2, 0);
			Grid.SetColumnSpan((UIElement)(object)OLEDCareFunction2, 2);
			Grid.SetRow((UIElement)(object)OLEDCareFunction2, 1);
			Grid.SetColumnSpan((UIElement)(object)OLEDCareFunction1, 2);
		}
		else if (((FrameworkElement)MSIOLEDCareContext).ActualWidth >= 1016.0 && viewModel.OLEDWarp)
		{
			viewModel.OLEDWarp = false;
			Grid.SetColumn((UIElement)(object)OLEDCareFunction2, 1);
			Grid.SetRow((UIElement)(object)OLEDCareFunction2, 0);
			Grid.SetColumnSpan((UIElement)(object)OLEDCareFunction1, 1);
		}
	}

	private void StaticScreenDetectionPanel_SizeChanged(object sender, SizeChangedEventArgs e)
	{
	}

	private void PXPContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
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

	private void CrosshairColorR_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.OnPopupCtrlCommandSending = true;
		viewModel.LongCommand();
		OnProfileChanged();
	}

	private void CrosshairColorR_PreviewKeyUp(object sender, KeyEventArgs e)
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
			viewModel.LongCommand();
			OnProfileChanged();
		}
	}

	private void OSDPositionReset_Click(object sender, RoutedEventArgs e)
	{
		viewModel.ResetOSDMenuPos();
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.LongCommand();
	}

	private void PXPSwitchCbx_Click(object sender, RoutedEventArgs e)
	{
	}

	private void KVMMutex_Checked(object sender, RoutedEventArgs e)
	{
		string text = (string)((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag;
		if (text == null)
		{
			return;
		}
		int length = text.Length;
		if (length != 2)
		{
			return;
		}
		switch (text[0])
		{
		case '1':
			if ((text == "10" || text == "11") && string.IsNullOrEmpty(previewHDMI1KVMSelected))
			{
				previewHDMI1KVMSelected = text;
			}
			break;
		case '2':
			if ((text == "20" || text == "21") && string.IsNullOrEmpty(previewHDMI2KVMSelected))
			{
				previewHDMI2KVMSelected = text;
			}
			break;
		case '3':
			if ((text == "30" || text == "31") && string.IsNullOrEmpty(previewDPKVMSelected))
			{
				previewDPKVMSelected = text;
			}
			break;
		case '4':
			if ((text == "40" || text == "41") && string.IsNullOrEmpty(previewTypeCKVMSelected))
			{
				previewTypeCKVMSelected = text;
			}
			break;
		}
	}

	private void KVMMutexSelected_Click(object sender, RoutedEventArgs e)
	{
		string text = (string)((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag;
		bool isSelected = false;
		switch (text)
		{
		case "10":
		case "11":
			if (previewHDMI1KVMSelected.Equals(text))
			{
				return;
			}
			isSelected = true;
			previewHDMI1KVMSelected = text;
			break;
		case "20":
		case "21":
			if (previewHDMI2KVMSelected.Equals(text))
			{
				return;
			}
			isSelected = true;
			previewHDMI2KVMSelected = text;
			break;
		case "30":
		case "31":
			if (previewDPKVMSelected.Equals(text))
			{
				return;
			}
			isSelected = true;
			previewDPKVMSelected = text;
			break;
		case "40":
		case "41":
			if (previewTypeCKVMSelected.Equals(text))
			{
				return;
			}
			isSelected = true;
			previewTypeCKVMSelected = text;
			break;
		}
		if (viewModel.KVMMutexConvert(text, isSelected))
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.LongCommand();
		}
		Console.WriteLine("KVM TypeB:" + viewModel.CurProfile.Gaming.KVM_Upstream.CmdValue);
		Console.WriteLine("KVM TypeC:" + viewModel.CurProfile.Gaming.KVM_TypeC.CmdValue);
	}

	private void AlarmClockLoc_Click(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is RadioButton) ? sender : null);
		int cmdValue = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		if (((ToggleButton)obj).IsChecked != true)
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.CurProfile.Gaming.GameTimerCounterLoc.CmdValue = cmdValue;
			viewModel.LongCommand();
		}
	}

	private void SixAxisColorR_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is Slider) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int num2 = (int)((RangeBase)obj).Value;
		if (sliderValue != num2 || sliderType != num)
		{
			sliderValue = num2;
			sliderType = num;
			ChangeValue(num, num2);
			viewModel.OnPopupCtrlCommandSending = true;
			OnProfileChanged();
		}
	}

	private void ShowPIPBtn_Checked(object sender, RoutedEventArgs e)
	{
	}

	private void ShowPBPBtn_Checked(object sender, RoutedEventArgs e)
	{
	}

	private void Combobox_DropDownOpened1(object sender, EventArgs e)
	{
	}

	private void DualMode_Checked(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is RadioButton) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		((ContentControl)obj).Content.ToString();
		if (previewDualModeSelected == -1)
		{
			previewDualModeSelected = num;
		}
	}

	private void DualModeRadioButton_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is RadioButton) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		((ContentControl)obj).Content.ToString();
		if (previewDualModeSelected == -1)
		{
			previewDualModeSelected = num;
		}
		else if (previewDualModeSelected != num)
		{
			previewDualModeSelected = num;
			ChangeValue(153, num);
		}
	}

	private void OptixScope_Checked(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is RadioButton) ? sender : null);
		Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		string text = ((ContentControl)obj).Content.ToString();
		if (string.IsNullOrEmpty(previewSelectedOptixScopeItem))
		{
			previewSelectedOptixScopeItem = text;
		}
	}

	private void OptixScopeRadioButton_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is RadioButton) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		string text = ((ContentControl)obj).Content.ToString();
		if (string.IsNullOrEmpty(previewSelectedOptixScopeItem))
		{
			previewSelectedOptixScopeItem = text;
		}
		else if (!previewSelectedOptixScopeItem.Equals(text))
		{
			previewSelectedOptixScopeItem = text;
			switch ((CommandType)num)
			{
			case CommandType.OptixScopeRatio:
				viewModel.CurProfile.Gaming.OptixScopeRatio.CmdValue = viewModel.RatioItemToIndex(text);
				break;
			case CommandType.OptixScopeSize:
				viewModel.CurProfile.Gaming.OptixScopeSize.CmdValue = viewModel.SizeItemToIndex(text);
				break;
			}
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.LongCommand();
		}
	}

	private void CrosshairIcon_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewCrosshairSelected == -1)
		{
			previewCrosshairSelected = num;
		}
	}

	private void Crosshair_Checked(object sender, RoutedEventArgs e)
	{
		if (settingStatus == SettingStatus.Running)
		{
			return;
		}
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewCrosshairSelected != num)
		{
			previewCrosshairSelected = num;
			viewModel.CurProfile.Gaming.Crosshair.CmdValue = num - 1;
			if (((ToggleButton)CrosshairStartBtn).IsChecked != false)
			{
				viewModel.LongCommand();
			}
		}
	}

	private void CrosshairColor_Click(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewCrosshairColorSelected != num)
		{
			previewCrosshairColorSelected = num;
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.CurProfile.Gaming.AICrosshairColor.CmdValue = num;
			viewModel.LongCommand();
			OnProfileChanged();
		}
	}

	private void CrosshairColor_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewCrosshairColorSelected == -1)
		{
			previewCrosshairColorSelected = num;
		}
	}

	private void CrosshairIconSize_Click(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewCrosshairIconSize != num)
		{
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.CurProfile.Gaming.AICrosshairIconSize.CmdValue = num;
			viewModel.ChangeCrosshairCustomLocMaxValue(previewCrosshairIconSize);
			previewCrosshairIconSize = num;
			viewModel.LongCommand();
			OnProfileChanged();
		}
	}

	private void CrosshairIconSize_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewCrosshairIconSize == -1)
		{
			previewCrosshairIconSize = num;
		}
	}

	private void AIBrightnessList_Click(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewAIBrightnessSelected != num)
		{
			previewAIBrightnessSelected = num;
			viewModel.CurProfile.Gaming.AIBrightness.CmdValue = num;
			ChangeValue((int)viewModel.CurProfile.Gaming.AIBrightness.CmdType, viewModel.CurProfile.Gaming.AIBrightness.CmdValue);
			OnProfileChanged();
		}
	}

	private void AIBrightness_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewAIBrightnessSelected == -1)
		{
			previewAIBrightnessSelected = num;
		}
	}

	private void AlarmClockLoc_Click(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag.ToString());
		if (previewAlarmClockLocSelected != num)
		{
			previewAlarmClockLocSelected = num;
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.CurProfile.Gaming.GameTimerCounterLoc.CmdValue = num;
			viewModel.LongCommand();
		}
	}

	private void AlarmClockLoc_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag.ToString());
		if (previewAlarmClockLocSelected == -1)
		{
			previewAlarmClockLocSelected = num;
		}
	}

	private void RefreshRateLoc_Click(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag.ToString());
		if (previewRefreshrateLocSelected != num)
		{
			previewRefreshrateLocSelected = num;
			if (this.OnCheckMonitor != null)
			{
				Console.WriteLine("OnCheck Disable");
				this.OnCheckMonitor(null, null);
			}
			viewModel.CurProfile.Gaming.FPSCounterLoc.CmdValue = num;
			viewModel.LongCommand();
		}
	}

	private void RefreshRateLoc_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag.ToString());
		if (previewRefreshrateLocSelected == -1)
		{
			previewRefreshrateLocSelected = num;
		}
	}

	private void InputSource_Click(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewInputSourceSelected != num)
		{
			previewInputSourceSelected = num;
			viewModel.CurProfile.Global.InputSource.CmdValue = num;
			ChangeValue((int)viewModel.CurProfile.Global.InputSource.CmdType, viewModel.CurProfile.Global.InputSource.CmdValue);
			OnProfileChanged();
		}
	}

	private void InputSource_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewInputSourceSelected == -1)
		{
			previewInputSourceSelected = num;
		}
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
		if (num == clockMinID && clockMinValue != selectedIndex)
		{
			viewModel.CheckMinizeAlarmClock();
			viewModel.SetAlarmClockInfo();
			if (((ToggleButton)AlarmClockSwitch).IsChecked == true)
			{
				viewModel.LongCommand();
			}
			SyncAlarmClockStatus();
			OnProfileChanged();
		}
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
		if (num == clockSecID && clockSecValue != selectedIndex)
		{
			viewModel.CheckMinizeAlarmClock();
			viewModel.SetAlarmClockInfo();
			if (((ToggleButton)AlarmClockSwitch).IsChecked == true)
			{
				viewModel.LongCommand();
			}
			SyncAlarmClockStatus();
			OnProfileChanged();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/tabpage/control/standard/standardpagecontrol_longcmd.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Expected O, but got Unknown
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Expected O, but got Unknown
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Expected O, but got Unknown
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Expected O, but got Unknown
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Expected O, but got Unknown
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Expected O, but got Unknown
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Expected O, but got Unknown
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Expected O, but got Unknown
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Expected O, but got Unknown
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Expected O, but got Unknown
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Expected O, but got Unknown
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Expected O, but got Unknown
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Expected O, but got Unknown
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Expected O, but got Unknown
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Expected O, but got Unknown
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Expected O, but got Unknown
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Expected O, but got Unknown
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Expected O, but got Unknown
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Expected O, but got Unknown
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Expected O, but got Unknown
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Expected O, but got Unknown
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_074a: Expected O, but got Unknown
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Expected O, but got Unknown
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0778: Expected O, but got Unknown
		//IL_0785: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Expected O, but got Unknown
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Expected O, but got Unknown
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Expected O, but got Unknown
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Expected O, but got Unknown
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Expected O, but got Unknown
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Expected O, but got Unknown
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Expected O, but got Unknown
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Expected O, but got Unknown
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Expected O, but got Unknown
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_0822: Expected O, but got Unknown
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Expected O, but got Unknown
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Expected O, but got Unknown
		//IL_083f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0849: Expected O, but got Unknown
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_0861: Expected O, but got Unknown
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_086e: Expected O, but got Unknown
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0885: Expected O, but got Unknown
		//IL_0892: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Expected O, but got Unknown
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a9: Expected O, but got Unknown
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Expected O, but got Unknown
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Expected O, but got Unknown
		//IL_08da: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Expected O, but got Unknown
		//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Expected O, but got Unknown
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_0912: Expected O, but got Unknown
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_091f: Expected O, but got Unknown
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Expected O, but got Unknown
		//IL_092f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0939: Expected O, but got Unknown
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Expected O, but got Unknown
		//IL_0949: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Expected O, but got Unknown
		//IL_0956: Unknown result type (might be due to invalid IL or missing references)
		//IL_0960: Expected O, but got Unknown
		//IL_096d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0977: Expected O, but got Unknown
		//IL_097a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Expected O, but got Unknown
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Expected O, but got Unknown
		//IL_09a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b2: Expected O, but got Unknown
		//IL_09bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Expected O, but got Unknown
		//IL_09fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Expected O, but got Unknown
		//IL_0a11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1b: Expected O, but got Unknown
		//IL_0a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Expected O, but got Unknown
		//IL_0a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Expected O, but got Unknown
		//IL_0a43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4d: Expected O, but got Unknown
		//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a64: Expected O, but got Unknown
		//IL_0a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7b: Expected O, but got Unknown
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a88: Expected O, but got Unknown
		//IL_0a95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9f: Expected O, but got Unknown
		//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aac: Expected O, but got Unknown
		//IL_0aae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac4: Expected O, but got Unknown
		//IL_0ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad1: Expected O, but got Unknown
		//IL_0ade: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae8: Expected O, but got Unknown
		//IL_0af5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aff: Expected O, but got Unknown
		//IL_0b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0c: Expected O, but got Unknown
		//IL_0b19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b23: Expected O, but got Unknown
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b30: Expected O, but got Unknown
		//IL_0b33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3d: Expected O, but got Unknown
		//IL_0b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Expected O, but got Unknown
		//IL_0b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b57: Expected O, but got Unknown
		//IL_0b59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6f: Expected O, but got Unknown
		//IL_0b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7c: Expected O, but got Unknown
		//IL_0b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b93: Expected O, but got Unknown
		//IL_0ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Expected O, but got Unknown
		//IL_0bb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc1: Expected O, but got Unknown
		//IL_0bc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bce: Expected O, but got Unknown
		//IL_0bd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdb: Expected O, but got Unknown
		//IL_0be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf2: Expected O, but got Unknown
		//IL_0bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bff: Expected O, but got Unknown
		//IL_0c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0c: Expected O, but got Unknown
		//IL_0c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c23: Expected O, but got Unknown
		//IL_0c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3a: Expected O, but got Unknown
		//IL_0c47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c51: Expected O, but got Unknown
		//IL_0c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8c: Expected O, but got Unknown
		//IL_0c8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c99: Expected O, but got Unknown
		//IL_0c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Expected O, but got Unknown
		//IL_0ca9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb3: Expected O, but got Unknown
		//IL_0cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc0: Expected O, but got Unknown
		//IL_0ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd7: Expected O, but got Unknown
		//IL_0ce4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cee: Expected O, but got Unknown
		//IL_0cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d05: Expected O, but got Unknown
		//IL_0d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1c: Expected O, but got Unknown
		//IL_0d1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d29: Expected O, but got Unknown
		//IL_0d36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d40: Expected O, but got Unknown
		//IL_0d43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4d: Expected O, but got Unknown
		//IL_0d5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d64: Expected O, but got Unknown
		//IL_0d67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d71: Expected O, but got Unknown
		//IL_0d7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d88: Expected O, but got Unknown
		//IL_0d8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d95: Expected O, but got Unknown
		//IL_0d98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da2: Expected O, but got Unknown
		//IL_0da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0daf: Expected O, but got Unknown
		//IL_0dbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc6: Expected O, but got Unknown
		//IL_0dd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddd: Expected O, but got Unknown
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dea: Expected O, but got Unknown
		//IL_0df7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e01: Expected O, but got Unknown
		//IL_0e04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0e: Expected O, but got Unknown
		//IL_0e11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1b: Expected O, but got Unknown
		//IL_0e28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e32: Expected O, but got Unknown
		//IL_0e3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e49: Expected O, but got Unknown
		//IL_0e7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e84: Expected O, but got Unknown
		//IL_0e87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e91: Expected O, but got Unknown
		//IL_0e9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea8: Expected O, but got Unknown
		//IL_0eb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebf: Expected O, but got Unknown
		//IL_0ef0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efa: Expected O, but got Unknown
		//IL_0efd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f07: Expected O, but got Unknown
		//IL_0f14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1e: Expected O, but got Unknown
		//IL_0f2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f35: Expected O, but got Unknown
		//IL_0f42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4c: Expected O, but got Unknown
		//IL_0f7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f87: Expected O, but got Unknown
		//IL_0f8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f94: Expected O, but got Unknown
		//IL_0f97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa1: Expected O, but got Unknown
		//IL_0fae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb8: Expected O, but got Unknown
		//IL_0fbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc5: Expected O, but got Unknown
		//IL_0fd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdc: Expected O, but got Unknown
		//IL_0fdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe9: Expected O, but got Unknown
		//IL_0fec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff6: Expected O, but got Unknown
		//IL_1003: Unknown result type (might be due to invalid IL or missing references)
		//IL_100d: Expected O, but got Unknown
		//IL_1010: Unknown result type (might be due to invalid IL or missing references)
		//IL_101a: Expected O, but got Unknown
		//IL_101d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1027: Expected O, but got Unknown
		//IL_102a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1034: Expected O, but got Unknown
		//IL_1041: Unknown result type (might be due to invalid IL or missing references)
		//IL_104b: Expected O, but got Unknown
		//IL_104e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1058: Expected O, but got Unknown
		//IL_105b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1065: Expected O, but got Unknown
		//IL_1068: Unknown result type (might be due to invalid IL or missing references)
		//IL_1072: Expected O, but got Unknown
		//IL_107f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1089: Expected O, but got Unknown
		//IL_108c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1096: Expected O, but got Unknown
		//IL_1099: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a3: Expected O, but got Unknown
		//IL_10b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ba: Expected O, but got Unknown
		//IL_10bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c7: Expected O, but got Unknown
		//IL_10ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d4: Expected O, but got Unknown
		//IL_10d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e1: Expected O, but got Unknown
		//IL_10e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ee: Expected O, but got Unknown
		//IL_10f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fb: Expected O, but got Unknown
		//IL_10fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1108: Expected O, but got Unknown
		//IL_110b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1115: Expected O, but got Unknown
		//IL_1122: Unknown result type (might be due to invalid IL or missing references)
		//IL_112c: Expected O, but got Unknown
		//IL_1139: Unknown result type (might be due to invalid IL or missing references)
		//IL_1143: Expected O, but got Unknown
		//IL_1146: Unknown result type (might be due to invalid IL or missing references)
		//IL_1150: Expected O, but got Unknown
		//IL_115d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1167: Expected O, but got Unknown
		//IL_1174: Unknown result type (might be due to invalid IL or missing references)
		//IL_117e: Expected O, but got Unknown
		//IL_1181: Unknown result type (might be due to invalid IL or missing references)
		//IL_118b: Expected O, but got Unknown
		//IL_1198: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a2: Expected O, but got Unknown
		//IL_11af: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b9: Expected O, but got Unknown
		//IL_11bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c6: Expected O, but got Unknown
		//IL_11d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11dd: Expected O, but got Unknown
		//IL_11ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f4: Expected O, but got Unknown
		//IL_11f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1201: Expected O, but got Unknown
		//IL_120e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1218: Expected O, but got Unknown
		//IL_1225: Unknown result type (might be due to invalid IL or missing references)
		//IL_122f: Expected O, but got Unknown
		//IL_1232: Unknown result type (might be due to invalid IL or missing references)
		//IL_123c: Expected O, but got Unknown
		//IL_1249: Unknown result type (might be due to invalid IL or missing references)
		//IL_1253: Expected O, but got Unknown
		//IL_1260: Unknown result type (might be due to invalid IL or missing references)
		//IL_126a: Expected O, but got Unknown
		//IL_126d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1277: Expected O, but got Unknown
		//IL_1284: Unknown result type (might be due to invalid IL or missing references)
		//IL_128e: Expected O, but got Unknown
		//IL_129b: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a5: Expected O, but got Unknown
		//IL_12a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b2: Expected O, but got Unknown
		//IL_12bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c9: Expected O, but got Unknown
		//IL_12d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e0: Expected O, but got Unknown
		//IL_12e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ed: Expected O, but got Unknown
		//IL_12fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1304: Expected O, but got Unknown
		//IL_1307: Unknown result type (might be due to invalid IL or missing references)
		//IL_1311: Expected O, but got Unknown
		//IL_131e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1328: Expected O, but got Unknown
		//IL_132b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1335: Expected O, but got Unknown
		//IL_1338: Unknown result type (might be due to invalid IL or missing references)
		//IL_1342: Expected O, but got Unknown
		//IL_1345: Unknown result type (might be due to invalid IL or missing references)
		//IL_134f: Expected O, but got Unknown
		//IL_135c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1366: Expected O, but got Unknown
		//IL_1373: Unknown result type (might be due to invalid IL or missing references)
		//IL_137d: Expected O, but got Unknown
		//IL_138a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1394: Expected O, but got Unknown
		//IL_13a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ab: Expected O, but got Unknown
		//IL_13ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b8: Expected O, but got Unknown
		//IL_13c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13cf: Expected O, but got Unknown
		//IL_13d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13dc: Expected O, but got Unknown
		//IL_13df: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e9: Expected O, but got Unknown
		//IL_13f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1400: Expected O, but got Unknown
		//IL_1403: Unknown result type (might be due to invalid IL or missing references)
		//IL_140d: Expected O, but got Unknown
		//IL_141a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1424: Expected O, but got Unknown
		//IL_1427: Unknown result type (might be due to invalid IL or missing references)
		//IL_1431: Expected O, but got Unknown
		//IL_1434: Unknown result type (might be due to invalid IL or missing references)
		//IL_143e: Expected O, but got Unknown
		//IL_1440: Unknown result type (might be due to invalid IL or missing references)
		//IL_144c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1456: Expected O, but got Unknown
		//IL_1457: Unknown result type (might be due to invalid IL or missing references)
		//IL_1463: Unknown result type (might be due to invalid IL or missing references)
		//IL_146d: Expected O, but got Unknown
		//IL_146e: Unknown result type (might be due to invalid IL or missing references)
		//IL_147a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1484: Expected O, but got Unknown
		//IL_1487: Unknown result type (might be due to invalid IL or missing references)
		//IL_1491: Expected O, but got Unknown
		//IL_1493: Unknown result type (might be due to invalid IL or missing references)
		//IL_149f: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a9: Expected O, but got Unknown
		//IL_14aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c0: Expected O, but got Unknown
		//IL_14c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d7: Expected O, but got Unknown
		//IL_14da: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e4: Expected O, but got Unknown
		//IL_14e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fc: Expected O, but got Unknown
		//IL_14fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1509: Unknown result type (might be due to invalid IL or missing references)
		//IL_1513: Expected O, but got Unknown
		//IL_1514: Unknown result type (might be due to invalid IL or missing references)
		//IL_1520: Unknown result type (might be due to invalid IL or missing references)
		//IL_152a: Expected O, but got Unknown
		//IL_152d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1537: Expected O, but got Unknown
		//IL_153a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1544: Expected O, but got Unknown
		//IL_1546: Unknown result type (might be due to invalid IL or missing references)
		//IL_1552: Unknown result type (might be due to invalid IL or missing references)
		//IL_155c: Expected O, but got Unknown
		//IL_155d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1569: Unknown result type (might be due to invalid IL or missing references)
		//IL_1573: Expected O, but got Unknown
		//IL_1574: Unknown result type (might be due to invalid IL or missing references)
		//IL_1580: Unknown result type (might be due to invalid IL or missing references)
		//IL_158a: Expected O, but got Unknown
		//IL_158d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1597: Expected O, but got Unknown
		//IL_159a: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a4: Expected O, but got Unknown
		//IL_15a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bc: Expected O, but got Unknown
		//IL_15bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d3: Expected O, but got Unknown
		//IL_15d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ea: Expected O, but got Unknown
		//IL_15ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f7: Expected O, but got Unknown
		//IL_15f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1605: Unknown result type (might be due to invalid IL or missing references)
		//IL_160f: Expected O, but got Unknown
		//IL_1612: Unknown result type (might be due to invalid IL or missing references)
		//IL_161c: Expected O, but got Unknown
		//IL_1629: Unknown result type (might be due to invalid IL or missing references)
		//IL_1633: Expected O, but got Unknown
		//IL_1640: Unknown result type (might be due to invalid IL or missing references)
		//IL_164a: Expected O, but got Unknown
		//IL_164d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1657: Expected O, but got Unknown
		//IL_1664: Unknown result type (might be due to invalid IL or missing references)
		//IL_166e: Expected O, but got Unknown
		//IL_167b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1685: Expected O, but got Unknown
		//IL_1688: Unknown result type (might be due to invalid IL or missing references)
		//IL_1692: Expected O, but got Unknown
		//IL_169f: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a9: Expected O, but got Unknown
		//IL_16b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c0: Expected O, but got Unknown
		//IL_16c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16cd: Expected O, but got Unknown
		//IL_16da: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e4: Expected O, but got Unknown
		//IL_16f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fb: Expected O, but got Unknown
		//IL_16fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1708: Expected O, but got Unknown
		//IL_1715: Unknown result type (might be due to invalid IL or missing references)
		//IL_171f: Expected O, but got Unknown
		//IL_172c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1736: Expected O, but got Unknown
		//IL_1739: Unknown result type (might be due to invalid IL or missing references)
		//IL_1743: Expected O, but got Unknown
		//IL_1750: Unknown result type (might be due to invalid IL or missing references)
		//IL_175a: Expected O, but got Unknown
		//IL_1767: Unknown result type (might be due to invalid IL or missing references)
		//IL_1771: Expected O, but got Unknown
		//IL_1774: Unknown result type (might be due to invalid IL or missing references)
		//IL_177e: Expected O, but got Unknown
		//IL_1781: Unknown result type (might be due to invalid IL or missing references)
		//IL_178b: Expected O, but got Unknown
		//IL_1798: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a2: Expected O, but got Unknown
		//IL_17a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_17af: Expected O, but got Unknown
		//IL_17b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_17bc: Expected O, but got Unknown
		//IL_17c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d3: Expected O, but got Unknown
		//IL_17d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e0: Expected O, but got Unknown
		//IL_17ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f7: Expected O, but got Unknown
		//IL_17fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1804: Expected O, but got Unknown
		//IL_1807: Unknown result type (might be due to invalid IL or missing references)
		//IL_1811: Expected O, but got Unknown
		//IL_181e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1828: Expected O, but got Unknown
		//IL_182b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1835: Expected O, but got Unknown
		//IL_1838: Unknown result type (might be due to invalid IL or missing references)
		//IL_1842: Expected O, but got Unknown
		//IL_184f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1859: Expected O, but got Unknown
		//IL_1866: Unknown result type (might be due to invalid IL or missing references)
		//IL_1870: Expected O, but got Unknown
		//IL_18a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ab: Expected O, but got Unknown
		//IL_18ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b8: Expected O, but got Unknown
		//IL_18c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_18cf: Expected O, but got Unknown
		//IL_18d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_18dc: Expected O, but got Unknown
		//IL_18de: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f4: Expected O, but got Unknown
		//IL_18f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1901: Unknown result type (might be due to invalid IL or missing references)
		//IL_190b: Expected O, but got Unknown
		//IL_190d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1919: Unknown result type (might be due to invalid IL or missing references)
		//IL_1923: Expected O, but got Unknown
		//IL_1924: Unknown result type (might be due to invalid IL or missing references)
		//IL_1930: Unknown result type (might be due to invalid IL or missing references)
		//IL_193a: Expected O, but got Unknown
		//IL_193c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1948: Unknown result type (might be due to invalid IL or missing references)
		//IL_1952: Expected O, but got Unknown
		//IL_1953: Unknown result type (might be due to invalid IL or missing references)
		//IL_195f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1969: Expected O, but got Unknown
		//IL_196b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1977: Unknown result type (might be due to invalid IL or missing references)
		//IL_1981: Expected O, but got Unknown
		//IL_1982: Unknown result type (might be due to invalid IL or missing references)
		//IL_198e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1998: Expected O, but got Unknown
		//IL_199a: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b0: Expected O, but got Unknown
		//IL_19b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_19bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c7: Expected O, but got Unknown
		//IL_19c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_19df: Expected O, but got Unknown
		//IL_19e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f6: Expected O, but got Unknown
		//IL_19f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a03: Expected O, but got Unknown
		//IL_1a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a10: Expected O, but got Unknown
		//IL_1a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a28: Expected O, but got Unknown
		//IL_1a29: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3f: Expected O, but got Unknown
		//IL_1a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a56: Expected O, but got Unknown
		//IL_1a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a63: Expected O, but got Unknown
		//IL_1a66: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a70: Expected O, but got Unknown
		//IL_1a73: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a7d: Expected O, but got Unknown
		//IL_1a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a94: Expected O, but got Unknown
		//IL_1aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aab: Expected O, but got Unknown
		//IL_1adc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae6: Expected O, but got Unknown
		//IL_1af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1afd: Expected O, but got Unknown
		//IL_1b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b14: Expected O, but got Unknown
		//IL_1b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2b: Expected O, but got Unknown
		//IL_1b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b66: Expected O, but got Unknown
		//IL_1b68: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7e: Expected O, but got Unknown
		//IL_1b81: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b8b: Expected O, but got Unknown
		//IL_1b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba2: Expected O, but got Unknown
		//IL_1baf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb9: Expected O, but got Unknown
		//IL_1bbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bc6: Expected O, but got Unknown
		//IL_1bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bdd: Expected O, but got Unknown
		//IL_1bea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf4: Expected O, but got Unknown
		//IL_1bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c01: Expected O, but got Unknown
		//IL_1c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c18: Expected O, but got Unknown
		//IL_1c25: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c2f: Expected O, but got Unknown
		//IL_1c32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3c: Expected O, but got Unknown
		//IL_1c49: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c53: Expected O, but got Unknown
		//IL_1c60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6a: Expected O, but got Unknown
		//IL_1c9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca5: Expected O, but got Unknown
		//IL_1ca8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb2: Expected O, but got Unknown
		//IL_1cbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc9: Expected O, but got Unknown
		//IL_1ccc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd6: Expected O, but got Unknown
		//IL_1cd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce3: Expected O, but got Unknown
		//IL_1cf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfa: Expected O, but got Unknown
		//IL_1d07: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d11: Expected O, but got Unknown
		//IL_1d42: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d4c: Expected O, but got Unknown
		//IL_1d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d59: Expected O, but got Unknown
		//IL_1d66: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d70: Expected O, but got Unknown
		//IL_1d7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d87: Expected O, but got Unknown
		//IL_1d94: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d9e: Expected O, but got Unknown
		//IL_1dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_1db5: Expected O, but got Unknown
		//IL_1db8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dc2: Expected O, but got Unknown
		//IL_1dcf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dd9: Expected O, but got Unknown
		//IL_1ddc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1de6: Expected O, but got Unknown
		//IL_1df3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dfd: Expected O, but got Unknown
		//IL_1e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e0a: Expected O, but got Unknown
		//IL_1e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e17: Expected O, but got Unknown
		//IL_1e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e24: Expected O, but got Unknown
		//IL_1e31: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e3b: Expected O, but got Unknown
		//IL_1e3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e48: Expected O, but got Unknown
		//IL_1e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e55: Expected O, but got Unknown
		//IL_1e62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e6c: Expected O, but got Unknown
		//IL_1e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e79: Expected O, but got Unknown
		//IL_1e7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e86: Expected O, but got Unknown
		//IL_1e93: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9d: Expected O, but got Unknown
		//IL_1eaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eb4: Expected O, but got Unknown
		//IL_1ec1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ecb: Expected O, but got Unknown
		//IL_1ed8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee2: Expected O, but got Unknown
		//IL_1ee5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eef: Expected O, but got Unknown
		//IL_1efc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f06: Expected O, but got Unknown
		//IL_1f09: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f13: Expected O, but got Unknown
		//IL_1f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f2a: Expected O, but got Unknown
		//IL_1f2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f37: Expected O, but got Unknown
		//IL_1f44: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f4e: Expected O, but got Unknown
		//IL_1f51: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f5b: Expected O, but got Unknown
		//IL_1f68: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f72: Expected O, but got Unknown
		//IL_1f75: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f7f: Expected O, but got Unknown
		//IL_1f81: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f97: Expected O, but got Unknown
		//IL_1f99: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1faf: Expected O, but got Unknown
		//IL_1fb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fbc: Expected O, but got Unknown
		//IL_1fc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd3: Expected O, but got Unknown
		//IL_1fe0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fea: Expected O, but got Unknown
		//IL_201b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2025: Expected O, but got Unknown
		//IL_2028: Unknown result type (might be due to invalid IL or missing references)
		//IL_2032: Expected O, but got Unknown
		//IL_203f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2049: Expected O, but got Unknown
		//IL_2056: Unknown result type (might be due to invalid IL or missing references)
		//IL_2060: Expected O, but got Unknown
		//IL_2091: Unknown result type (might be due to invalid IL or missing references)
		//IL_209b: Expected O, but got Unknown
		//IL_20a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b2: Expected O, but got Unknown
		//IL_20b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ca: Expected O, but got Unknown
		//IL_20cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_20d7: Expected O, but got Unknown
		//IL_20e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ee: Expected O, but got Unknown
		//IL_20f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_20fb: Expected O, but got Unknown
		//IL_2108: Unknown result type (might be due to invalid IL or missing references)
		//IL_2112: Expected O, but got Unknown
		//IL_2115: Unknown result type (might be due to invalid IL or missing references)
		//IL_211f: Expected O, but got Unknown
		//IL_212c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2136: Expected O, but got Unknown
		//IL_2139: Unknown result type (might be due to invalid IL or missing references)
		//IL_2143: Expected O, but got Unknown
		//IL_2150: Unknown result type (might be due to invalid IL or missing references)
		//IL_215a: Expected O, but got Unknown
		//IL_215d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2167: Expected O, but got Unknown
		//IL_2169: Unknown result type (might be due to invalid IL or missing references)
		//IL_2175: Unknown result type (might be due to invalid IL or missing references)
		//IL_217f: Expected O, but got Unknown
		//IL_2181: Unknown result type (might be due to invalid IL or missing references)
		//IL_218d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2197: Expected O, but got Unknown
		//IL_219a: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a4: Expected O, but got Unknown
		//IL_21b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_21bb: Expected O, but got Unknown
		//IL_21c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_21d2: Expected O, but got Unknown
		//IL_2203: Unknown result type (might be due to invalid IL or missing references)
		//IL_220d: Expected O, but got Unknown
		//IL_221a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2224: Expected O, but got Unknown
		//IL_2231: Unknown result type (might be due to invalid IL or missing references)
		//IL_223b: Expected O, but got Unknown
		//IL_226c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2276: Expected O, but got Unknown
		//IL_2283: Unknown result type (might be due to invalid IL or missing references)
		//IL_228d: Expected O, but got Unknown
		//IL_229a: Unknown result type (might be due to invalid IL or missing references)
		//IL_22a4: Expected O, but got Unknown
		//IL_22d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_22df: Expected O, but got Unknown
		//IL_22ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_22f6: Expected O, but got Unknown
		//IL_2303: Unknown result type (might be due to invalid IL or missing references)
		//IL_230d: Expected O, but got Unknown
		//IL_233e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2348: Expected O, but got Unknown
		//IL_234b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2355: Expected O, but got Unknown
		//IL_2362: Unknown result type (might be due to invalid IL or missing references)
		//IL_236c: Expected O, but got Unknown
		//IL_2379: Unknown result type (might be due to invalid IL or missing references)
		//IL_2383: Expected O, but got Unknown
		//IL_2390: Unknown result type (might be due to invalid IL or missing references)
		//IL_239a: Expected O, but got Unknown
		//IL_23a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_23b1: Expected O, but got Unknown
		//IL_23b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_23be: Expected O, but got Unknown
		//IL_23cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_23d5: Expected O, but got Unknown
		//IL_23d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_23e2: Expected O, but got Unknown
		//IL_23ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f9: Expected O, but got Unknown
		//IL_23fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2406: Expected O, but got Unknown
		//IL_2409: Unknown result type (might be due to invalid IL or missing references)
		//IL_2413: Expected O, but got Unknown
		//IL_2416: Unknown result type (might be due to invalid IL or missing references)
		//IL_2420: Expected O, but got Unknown
		//IL_242d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2437: Expected O, but got Unknown
		//IL_243a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2444: Expected O, but got Unknown
		//IL_2451: Unknown result type (might be due to invalid IL or missing references)
		//IL_245b: Expected O, but got Unknown
		//IL_2468: Unknown result type (might be due to invalid IL or missing references)
		//IL_2472: Expected O, but got Unknown
		//IL_24a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ad: Expected O, but got Unknown
		//IL_24ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c4: Expected O, but got Unknown
		//IL_24d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_24db: Expected O, but got Unknown
		//IL_250c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2516: Expected O, but got Unknown
		//IL_2523: Unknown result type (might be due to invalid IL or missing references)
		//IL_252d: Expected O, but got Unknown
		//IL_253a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2544: Expected O, but got Unknown
		//IL_2575: Unknown result type (might be due to invalid IL or missing references)
		//IL_257f: Expected O, but got Unknown
		//IL_2582: Unknown result type (might be due to invalid IL or missing references)
		//IL_258c: Expected O, but got Unknown
		//IL_2599: Unknown result type (might be due to invalid IL or missing references)
		//IL_25a3: Expected O, but got Unknown
		//IL_25a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_25b0: Expected O, but got Unknown
		//IL_25bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_25c7: Expected O, but got Unknown
		//IL_25d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_25de: Expected O, but got Unknown
		//IL_260f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2619: Expected O, but got Unknown
		//IL_2626: Unknown result type (might be due to invalid IL or missing references)
		//IL_2630: Expected O, but got Unknown
		//IL_2633: Unknown result type (might be due to invalid IL or missing references)
		//IL_263d: Expected O, but got Unknown
		//IL_264a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2654: Expected O, but got Unknown
		//IL_2661: Unknown result type (might be due to invalid IL or missing references)
		//IL_266b: Expected O, but got Unknown
		//IL_269c: Unknown result type (might be due to invalid IL or missing references)
		//IL_26a6: Expected O, but got Unknown
		//IL_26a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_26b3: Expected O, but got Unknown
		//IL_26b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_26c0: Expected O, but got Unknown
		//IL_26cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_26d7: Expected O, but got Unknown
		//IL_26da: Unknown result type (might be due to invalid IL or missing references)
		//IL_26e4: Expected O, but got Unknown
		//IL_26f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_26fb: Expected O, but got Unknown
		//IL_2708: Unknown result type (might be due to invalid IL or missing references)
		//IL_2712: Expected O, but got Unknown
		//IL_2743: Unknown result type (might be due to invalid IL or missing references)
		//IL_274d: Expected O, but got Unknown
		//IL_275a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2764: Expected O, but got Unknown
		//IL_2767: Unknown result type (might be due to invalid IL or missing references)
		//IL_2771: Expected O, but got Unknown
		//IL_277e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2788: Expected O, but got Unknown
		//IL_2795: Unknown result type (might be due to invalid IL or missing references)
		//IL_279f: Expected O, but got Unknown
		//IL_27d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_27da: Expected O, but got Unknown
		//IL_27dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_27e7: Expected O, but got Unknown
		//IL_27f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_27fe: Expected O, but got Unknown
		//IL_2801: Unknown result type (might be due to invalid IL or missing references)
		//IL_280b: Expected O, but got Unknown
		//IL_2818: Unknown result type (might be due to invalid IL or missing references)
		//IL_2822: Expected O, but got Unknown
		//IL_282f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2839: Expected O, but got Unknown
		//IL_286a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2874: Expected O, but got Unknown
		//IL_2881: Unknown result type (might be due to invalid IL or missing references)
		//IL_288b: Expected O, but got Unknown
		//IL_2898: Unknown result type (might be due to invalid IL or missing references)
		//IL_28a2: Expected O, but got Unknown
		//IL_28d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_28dd: Expected O, but got Unknown
		//IL_28ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_28f4: Expected O, but got Unknown
		//IL_2901: Unknown result type (might be due to invalid IL or missing references)
		//IL_290b: Expected O, but got Unknown
		//IL_293c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2946: Expected O, but got Unknown
		//IL_2949: Unknown result type (might be due to invalid IL or missing references)
		//IL_2953: Expected O, but got Unknown
		//IL_2956: Unknown result type (might be due to invalid IL or missing references)
		//IL_2960: Expected O, but got Unknown
		//IL_296d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2977: Expected O, but got Unknown
		//IL_2984: Unknown result type (might be due to invalid IL or missing references)
		//IL_298e: Expected O, but got Unknown
		//IL_29bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_29c9: Expected O, but got Unknown
		//IL_29d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_29e0: Expected O, but got Unknown
		//IL_29ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_29f7: Expected O, but got Unknown
		//IL_2a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a32: Expected O, but got Unknown
		//IL_2a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a49: Expected O, but got Unknown
		//IL_2a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a56: Expected O, but got Unknown
		//IL_2a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a63: Expected O, but got Unknown
		//IL_2a70: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a7a: Expected O, but got Unknown
		//IL_2a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a91: Expected O, but got Unknown
		//IL_2a9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aa8: Expected O, but got Unknown
		//IL_2ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2abf: Expected O, but got Unknown
		//IL_2ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2acc: Expected O, but got Unknown
		//IL_2ad9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ae3: Expected O, but got Unknown
		//IL_2ae6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2af0: Expected O, but got Unknown
		//IL_2afd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b07: Expected O, but got Unknown
		//IL_2b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b14: Expected O, but got Unknown
		//IL_2b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b21: Expected O, but got Unknown
		//IL_2b24: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b2e: Expected O, but got Unknown
		//IL_2b3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b45: Expected O, but got Unknown
		//IL_2b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b5c: Expected O, but got Unknown
		//IL_2b69: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b73: Expected O, but got Unknown
		//IL_2ba4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bae: Expected O, but got Unknown
		//IL_2bb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bbb: Expected O, but got Unknown
		//IL_2bc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bd2: Expected O, but got Unknown
		//IL_2bdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2be9: Expected O, but got Unknown
		//IL_2bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c00: Expected O, but got Unknown
		//IL_2c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c3b: Expected O, but got Unknown
		//IL_2c48: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c52: Expected O, but got Unknown
		//IL_2c5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c69: Expected O, but got Unknown
		//IL_2c76: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c80: Expected O, but got Unknown
		//IL_2cb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cbb: Expected O, but got Unknown
		//IL_2cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cc8: Expected O, but got Unknown
		//IL_2ccb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cd5: Expected O, but got Unknown
		//IL_2ce2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cec: Expected O, but got Unknown
		//IL_2cf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d03: Expected O, but got Unknown
		//IL_2d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d1a: Expected O, but got Unknown
		//IL_2d4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d55: Expected O, but got Unknown
		//IL_2d62: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d6c: Expected O, but got Unknown
		//IL_2d79: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d83: Expected O, but got Unknown
		//IL_2d90: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d9a: Expected O, but got Unknown
		//IL_2dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dd5: Expected O, but got Unknown
		//IL_2dd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2de2: Expected O, but got Unknown
		//IL_2de5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2def: Expected O, but got Unknown
		//IL_2dfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e06: Expected O, but got Unknown
		//IL_2e09: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e13: Expected O, but got Unknown
		//IL_2e16: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e20: Expected O, but got Unknown
		//IL_2e2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e37: Expected O, but got Unknown
		//IL_2e3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e44: Expected O, but got Unknown
		//IL_2e47: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e51: Expected O, but got Unknown
		//IL_2e5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e68: Expected O, but got Unknown
		//IL_2e6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e75: Expected O, but got Unknown
		//IL_2e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e82: Expected O, but got Unknown
		//IL_2e8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e99: Expected O, but got Unknown
		//IL_2e9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ea6: Expected O, but got Unknown
		//IL_2ea9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eb3: Expected O, but got Unknown
		//IL_2ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eca: Expected O, but got Unknown
		//IL_2ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ed7: Expected O, but got Unknown
		//IL_2eda: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ee4: Expected O, but got Unknown
		//IL_2ef1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2efb: Expected O, but got Unknown
		//IL_2efe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f08: Expected O, but got Unknown
		//IL_2f0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f15: Expected O, but got Unknown
		//IL_2f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f2c: Expected O, but got Unknown
		//IL_2f39: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f43: Expected O, but got Unknown
		//IL_2f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f5a: Expected O, but got Unknown
		//IL_2f67: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f71: Expected O, but got Unknown
		//IL_2f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f7e: Expected O, but got Unknown
		//IL_2f8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f95: Expected O, but got Unknown
		//IL_2f98: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fa2: Expected O, but got Unknown
		//IL_2fa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2faf: Expected O, but got Unknown
		//IL_2fbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fc6: Expected O, but got Unknown
		//IL_2fd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fdd: Expected O, but got Unknown
		//IL_2fea: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ff4: Expected O, but got Unknown
		//IL_3001: Unknown result type (might be due to invalid IL or missing references)
		//IL_300b: Expected O, but got Unknown
		//IL_300e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3018: Expected O, but got Unknown
		//IL_3025: Unknown result type (might be due to invalid IL or missing references)
		//IL_302f: Expected O, but got Unknown
		//IL_3032: Unknown result type (might be due to invalid IL or missing references)
		//IL_303c: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			MonitorControlWindow = (StandardPageControl_LongCMD)target;
			((FrameworkElement)MonitorControlWindow).Loaded += new RoutedEventHandler(UserControl_Loaded);
			((FrameworkElement)MonitorControlWindow).SizeChanged += new SizeChangedEventHandler(MonitorControlWindow_SizeChanged);
			((UIElement)MonitorControlWindow).MouseUp += new MouseButtonEventHandler(MonitorControlWindow_MouseUp);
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
			((UIElement)MainView).MouseUp += new MouseButtonEventHandler(MainView_MouseUp);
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
			break;
		case 15:
			CrosshairStartBtn = (CheckBox)target;
			((ButtonBase)CrosshairStartBtn).Click += new RoutedEventHandler(CrosshairStartBtn_Click);
			break;
		case 16:
			CrosshairVPanel = (ListView)target;
			break;
		case 18:
			SmartCrosshairColorPanel = (StackPanel)target;
			break;
		case 20:
			SmartCrosshairColorList = (ListView)target;
			break;
		case 21:
			CrosshairColorCustomBtn = (ToggleButton)target;
			break;
		case 22:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 23:
			CrosshairColorR = (Slider)target;
			((UIElement)CrosshairColorR).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(CrosshairColorR_PreviewMouseLeftButtonUp);
			((UIElement)CrosshairColorR).PreviewKeyUp += new KeyEventHandler(CrosshairColorR_PreviewKeyUp);
			break;
		case 24:
			CrosshairColorG = (Slider)target;
			((UIElement)CrosshairColorG).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(CrosshairColorR_PreviewMouseLeftButtonUp);
			((UIElement)CrosshairColorG).PreviewKeyUp += new KeyEventHandler(CrosshairColorR_PreviewKeyUp);
			break;
		case 25:
			CrosshairColorB = (Slider)target;
			((UIElement)CrosshairColorB).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(CrosshairColorR_PreviewMouseLeftButtonUp);
			((UIElement)CrosshairColorB).PreviewKeyUp += new KeyEventHandler(CrosshairColorR_PreviewKeyUp);
			break;
		case 41:
			CrosshairIconSizePanel = (StackPanel)target;
			break;
		case 43:
			CrosshairIconSizeList = (ListView)target;
			break;
		case 44:
			AINBorder = (Border)target;
			break;
		case 45:
			AIFunction1 = (StackPanel)target;
			break;
		case 46:
			AICareSensorBorder = (StackPanel)target;
			break;
		case 47:
			AICareSensorCbx = (CheckBox)target;
			((ButtonBase)AICareSensorCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 48:
			AICareSensorActiveModeCbx = (ComboBox)target;
			((UIElement)AICareSensorActiveModeCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)AICareSensorActiveModeCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)AICareSensorActiveModeCbx).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			AICareSensorActiveModeCbx.DropDownOpened += Combobox_DropDownOpened;
			AICareSensorActiveModeCbx.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 49:
			WoACbx = (CheckBox)target;
			((ButtonBase)WoACbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 50:
			WoACustomBtn = (ToggleButton)target;
			break;
		case 51:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 52:
			WOATimeSettingCustom = (Slider)target;
			((UIElement)WOATimeSettingCustom).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)WOATimeSettingCustom).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 53:
			LoLCbx = (CheckBox)target;
			((ButtonBase)LoLCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 54:
			LoLCustomBtn = (ToggleButton)target;
			break;
		case 55:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 56:
			LOLTimeSettingCustom = (Slider)target;
			((UIElement)LOLTimeSettingCustom).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)LOLTimeSettingCustom).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 57:
			AdaptiveDimCbx = (CheckBox)target;
			((ButtonBase)AdaptiveDimCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 58:
			AIFunction2 = (StackPanel)target;
			break;
		case 59:
			AIBrightnessPanel = (StackPanel)target;
			break;
		case 61:
			AIBrightnessList = (ListView)target;
			break;
		case 62:
			AIBrightnessCustomBtn = (ToggleButton)target;
			break;
		case 63:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 64:
			AIBrightnessCustom = (Slider)target;
			((UIElement)AIBrightnessCustom).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)AIBrightnessCustom).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)AIBrightnessCustom).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 65:
			AILightSensorBorder = (StackPanel)target;
			break;
		case 66:
			AILightSensorCbx = (CheckBox)target;
			((ButtonBase)AILightSensorCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 67:
			AIVisionBorder = (StackPanel)target;
			break;
		case 68:
			AIVisionCbx = (ComboBox)target;
			((UIElement)AIVisionCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)AIVisionCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)AIVisionCbx).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			AIVisionCbx.DropDownOpened += Combobox_DropDownOpened;
			AIVisionCbx.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 69:
			AI_DualModeBorder = (StackPanel)target;
			break;
		case 71:
			DualModeContent = (StackPanel)target;
			break;
		case 72:
			DualModeList = (ListView)target;
			break;
		case 73:
			AINSelected = (Border)target;
			break;
		case 74:
			GamingFeaturePanel = (Grid)target;
			((UIElement)GamingFeaturePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)GamingFeaturePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)GamingFeaturePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)GamingFeaturePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 75:
			GFTB = (ToggleButton)target;
			((ButtonBase)GFTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 76:
			GFContext = (Grid)target;
			((FrameworkElement)GFContext).SizeChanged += new SizeChangedEventHandler(GFContext_SizeChanged);
			break;
		case 77:
			GFFunctions1 = (Grid)target;
			((FrameworkElement)GFFunctions1).SizeChanged += new SizeChangedEventHandler(GFFunctions_SizeChanged);
			break;
		case 78:
			GFSettings = (Grid)target;
			break;
		case 79:
			GF1ComboboxPanel = (StackPanel)target;
			break;
		case 80:
			ScreenSizeCob = (ComboBox)target;
			((UIElement)ScreenSizeCob).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ScreenSizeCob).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			break;
		case 81:
			ScreenSizeBtn = (Button)target;
			((ButtonBase)ScreenSizeBtn).Click += new RoutedEventHandler(ScreenSizeBtn_Click);
			break;
		case 82:
			HDMIPanel = (StackPanel)target;
			break;
		case 83:
			HDMIFunctionCombobox = (ComboBox)target;
			((UIElement)HDMIFunctionCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)HDMIFunctionCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			HDMIFunctionCombobox.DropDownOpened += Combobox_DropDownOpened;
			HDMIFunctionCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 84:
			DisplayHDRPanel = (StackPanel)target;
			break;
		case 85:
			DisplayHDRCombobox = (ComboBox)target;
			((UIElement)DisplayHDRCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)DisplayHDRCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			DisplayHDRCombobox.DropDownOpened += Combobox_DropDownOpened;
			DisplayHDRCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 86:
			NightVisionPanel = (StackPanel)target;
			break;
		case 87:
			NightVisionCombobox = (ComboBox)target;
			((UIElement)NightVisionCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)NightVisionCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)NightVisionCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			NightVisionCombobox.DropDownOpened += Combobox_DropDownOpened;
			NightVisionCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 88:
			GF1SwitchPanel = (StackPanel)target;
			break;
		case 89:
			MPRTPanel = (StackPanel)target;
			break;
		case 90:
			MPRTCbx = (CheckBox)target;
			((ButtonBase)MPRTCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 91:
			AdaptiveSyncBtn = (CheckBox)target;
			((ButtonBase)AdaptiveSyncBtn).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 92:
			DSCPanel = (Grid)target;
			break;
		case 93:
			DSCCbx = (CheckBox)target;
			((ButtonBase)DSCCbx).Click += new RoutedEventHandler(DSCCbx_Click);
			break;
		case 94:
			GFFunctions1Split = (Border)target;
			break;
		case 95:
			OptixScopePanel = (StackPanel)target;
			break;
		case 96:
			OptixScopeSwitch = (CheckBox)target;
			((ButtonBase)OptixScopeSwitch).Click += new RoutedEventHandler(OptixScopeSwitch_Click);
			break;
		case 98:
			ScopeSizeList = (ListView)target;
			break;
		case 99:
			ScopeRatioList = (ListView)target;
			break;
		case 100:
			GFFunctions2 = (Grid)target;
			((FrameworkElement)GFFunctions2).SizeChanged += new SizeChangedEventHandler(GFFunctions2_SizeChanged);
			break;
		case 101:
			TimerPanel = (StackPanel)target;
			break;
		case 102:
			AlarmClockSwitch = (CheckBox)target;
			((ButtonBase)AlarmClockSwitch).Click += new RoutedEventHandler(AlarmClockSwitch_Click);
			break;
		case 103:
			GameTimerRbtnList = (ListView)target;
			break;
		case 107:
			AlarmClockLocation = (ListView)target;
			break;
		case 123:
			GFFunctions2Split = (Border)target;
			break;
		case 124:
			KVMPanel = (Grid)target;
			break;
		case 125:
			KVMTypeB = (RadioButton)target;
			break;
		case 126:
			KVMTypeC = (RadioButton)target;
			break;
		case 127:
			TypeB_HDMI1 = (RadioButton)target;
			((ButtonBase)TypeB_HDMI1).Click += new RoutedEventHandler(KVMMutexSelected_Click);
			((ToggleButton)TypeB_HDMI1).Checked += new RoutedEventHandler(KVMMutex_Checked);
			break;
		case 128:
			TypeC_HDMI1 = (RadioButton)target;
			((ButtonBase)TypeC_HDMI1).Click += new RoutedEventHandler(KVMMutexSelected_Click);
			((ToggleButton)TypeC_HDMI1).Checked += new RoutedEventHandler(KVMMutex_Checked);
			break;
		case 129:
			TypeB_HDMI2 = (RadioButton)target;
			((ButtonBase)TypeB_HDMI2).Click += new RoutedEventHandler(KVMMutexSelected_Click);
			((ToggleButton)TypeB_HDMI2).Checked += new RoutedEventHandler(KVMMutex_Checked);
			break;
		case 130:
			TypeC_HDMI2 = (RadioButton)target;
			((ButtonBase)TypeC_HDMI2).Click += new RoutedEventHandler(KVMMutexSelected_Click);
			((ToggleButton)TypeC_HDMI2).Checked += new RoutedEventHandler(KVMMutex_Checked);
			break;
		case 131:
			TypeB_DP = (RadioButton)target;
			((ButtonBase)TypeB_DP).Click += new RoutedEventHandler(KVMMutexSelected_Click);
			((ToggleButton)TypeB_DP).Checked += new RoutedEventHandler(KVMMutex_Checked);
			break;
		case 132:
			TypeC_DP = (RadioButton)target;
			((ButtonBase)TypeC_DP).Click += new RoutedEventHandler(KVMMutexSelected_Click);
			((ToggleButton)TypeC_DP).Checked += new RoutedEventHandler(KVMMutex_Checked);
			break;
		case 133:
			TypeB_TypeC = (RadioButton)target;
			((ButtonBase)TypeB_TypeC).Click += new RoutedEventHandler(KVMMutexSelected_Click);
			((ToggleButton)TypeB_TypeC).Checked += new RoutedEventHandler(KVMMutex_Checked);
			break;
		case 134:
			TypeC_TypeC = (RadioButton)target;
			((ButtonBase)TypeC_TypeC).Click += new RoutedEventHandler(KVMMutexSelected_Click);
			((ToggleButton)TypeC_TypeC).Checked += new RoutedEventHandler(KVMMutex_Checked);
			break;
		case 135:
			GFFunctions3 = (Grid)target;
			((FrameworkElement)GFFunctions3).SizeChanged += new SizeChangedEventHandler(GFFunctions3_SizeChanged);
			break;
		case 136:
			RefreshRateLocSwitch = (CheckBox)target;
			((ButtonBase)RefreshRateLocSwitch).Click += new RoutedEventHandler(RefreshRateLocSwitch_Click);
			break;
		case 137:
			RefreshRateLocation = (ListView)target;
			break;
		case 152:
			GFSelected = (Border)target;
			break;
		case 153:
			ImagePanel = (Grid)target;
			((UIElement)ImagePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)ImagePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)ImagePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)ImagePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 154:
			ImageTB = (ToggleButton)target;
			((ButtonBase)ImageTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 155:
			MonitorPanel = (StackPanel)target;
			break;
		case 156:
			ImageContext = (Grid)target;
			((FrameworkElement)ImageContext).SizeChanged += new SizeChangedEventHandler(ImageContext_SizeChanged);
			break;
		case 157:
			ModeSetting1 = (Grid)target;
			((FrameworkElement)ModeSetting1).SizeChanged += new SizeChangedEventHandler(ModeSetting1_SizeChanged);
			break;
		case 158:
			ImageSwitchs = (Grid)target;
			break;
		case 159:
			BrightnessPanel = (StackPanel)target;
			break;
		case 160:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 161:
			ContrastPanel = (StackPanel)target;
			break;
		case 162:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 163:
			SharpnessPanel = (StackPanel)target;
			break;
		case 164:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 165:
			ColorSettingPanel = (StackPanel)target;
			break;
		case 166:
			SaturationPanel = (StackPanel)target;
			break;
		case 167:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 168:
			ColorHueSettingPanel = (StackPanel)target;
			break;
		case 169:
			HuePanel = (StackPanel)target;
			break;
		case 170:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 171:
			HueCustomBtn = (ToggleButton)target;
			break;
		case 172:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 173:
			HueR = (Slider)target;
			((UIElement)HueR).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueR).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 174:
			HueG = (Slider)target;
			((UIElement)HueG).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueG).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 175:
			HueB = (Slider)target;
			((UIElement)HueB).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueB).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 176:
			HueC = (Slider)target;
			((UIElement)HueC).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueC).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 177:
			HueM = (Slider)target;
			((UIElement)HueM).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueM).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 178:
			HueY = (Slider)target;
			((UIElement)HueY).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueY).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 179:
			HDCRPanel = (StackPanel)target;
			break;
		case 180:
			HDCRCbx = (CheckBox)target;
			((ButtonBase)HDCRCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 181:
			LocalDimmingSBXPanel = (StackPanel)target;
			break;
		case 182:
			LocalDimmingCbx = (CheckBox)target;
			((ButtonBase)LocalDimmingCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 183:
			DPOverClockingCbx = (CheckBox)target;
			((ButtonBase)DPOverClockingCbx).Click += new RoutedEventHandler(DPOverClockingCbx_Click);
			break;
		case 184:
			BrightnessUniformityPanel = (Grid)target;
			break;
		case 185:
			BrightnessUniformityCbx = (CheckBox)target;
			((ButtonBase)BrightnessUniformityCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 186:
			LocalDimmingPanel = (StackPanel)target;
			break;
		case 187:
			LocalDimmingCombobox = (ComboBox)target;
			((UIElement)LocalDimmingCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)LocalDimmingCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			LocalDimmingCombobox.DropDownOpened += Combobox_DropDownOpened;
			LocalDimmingCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 188:
			ImageSplit1 = (Border)target;
			break;
		case 189:
			SixAxisSliderPanel = (Grid)target;
			((FrameworkElement)SixAxisSliderPanel).SizeChanged += new SizeChangedEventHandler(ImageSlider_SizeChanged);
			break;
		case 190:
			SixAxisColorPanel = (StackPanel)target;
			break;
		case 191:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 192:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 193:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 194:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 195:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 196:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 197:
			HaloDimmingPanel = (StackPanel)target;
			break;
		case 198:
			HaloDimmingSlider = (StackPanel)target;
			break;
		case 199:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 200:
			ImageSplit2 = (Border)target;
			break;
		case 201:
			ImageCombobox = (WrapPanel)target;
			break;
		case 202:
			ImageEnhancementCombobox = (ComboBox)target;
			((UIElement)ImageEnhancementCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ImageEnhancementCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ImageEnhancementCombobox.DropDownOpened += Combobox_DropDownOpened;
			ImageEnhancementCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 203:
			ColorTemperatureCombobox = (ComboBox)target;
			((UIElement)ColorTemperatureCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ColorTemperatureCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)ColorTemperatureCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			ColorTemperatureCombobox.DropDownOpened += ColorTemperatureCob_DropDownOpened;
			ColorTemperatureCombobox.DropDownClosed += ColorTemperatureCob_DropDownClosed;
			break;
		case 204:
			ColorCustomBtn = (ToggleButton)target;
			break;
		case 205:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 206:
			ColorR = (Slider)target;
			((UIElement)ColorR).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)ColorR).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 207:
			ColorG = (Slider)target;
			((UIElement)ColorG).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)ColorG).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 208:
			ColorB = (Slider)target;
			((UIElement)ColorB).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)ColorB).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 209:
			GammaCombobox = (ComboBox)target;
			((UIElement)GammaCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)GammaCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			GammaCombobox.DropDownOpened += Combobox_DropDownOpened;
			GammaCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 210:
			LowLightBluePanel = (StackPanel)target;
			break;
		case 211:
			LowBlueCbx = (CheckBox)target;
			((ButtonBase)LowBlueCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 212:
			ResponseTimePanel = (StackPanel)target;
			break;
		case 213:
			ResponseTimeCombobox = (ComboBox)target;
			((UIElement)ResponseTimeCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ResponseTimeCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ResponseTimeCombobox.DropDownOpened += Combobox_DropDownOpened;
			ResponseTimeCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 214:
			IMGSelected = (Border)target;
			break;
		case 215:
			InputSourcePanel = (Grid)target;
			((UIElement)InputSourcePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)InputSourcePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)InputSourcePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)InputSourcePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 216:
			InputTB = (ToggleButton)target;
			((ButtonBase)InputTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 217:
			InputSourceSetting = (Grid)target;
			((FrameworkElement)InputSourceSetting).SizeChanged += new SizeChangedEventHandler(InputSourcePanel_SizeChanged);
			break;
		case 219:
			InputSourceList = (ListView)target;
			break;
		case 220:
			AutoScanPanel = (StackPanel)target;
			break;
		case 221:
			AutoScenCbx = (CheckBox)target;
			((ButtonBase)AutoScenCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 222:
			TypeCPDChargePanel = (StackPanel)target;
			break;
		case 223:
			TypeCPDChargeCbx = (CheckBox)target;
			((ButtonBase)TypeCPDChargeCbx).Click += new RoutedEventHandler(TypeCPDChargeCbx_Click);
			break;
		case 224:
			InputSourceSelected = (Border)target;
			break;
		case 225:
			PIPPBPPanel = (Grid)target;
			((UIElement)PIPPBPPanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)PIPPBPPanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)PIPPBPPanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)PIPPBPPanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 226:
			PIPTB = (ToggleButton)target;
			((ButtonBase)PIPTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 227:
			PXPContext = (Grid)target;
			((FrameworkElement)PXPContext).SizeChanged += new SizeChangedEventHandler(PXPContext_SizeChanged);
			break;
		case 230:
			ShowPIPBtn = (RadioButton)target;
			((ToggleButton)ShowPIPBtn).Checked += new RoutedEventHandler(ShowPIPBtn_Checked);
			break;
		case 231:
			ShowPBPBtn = (RadioButton)target;
			((ToggleButton)ShowPBPBtn).Checked += new RoutedEventHandler(ShowPBPBtn_Checked);
			break;
		case 232:
			PBPSettingPanel = (WrapPanel)target;
			break;
		case 233:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(AudioSwitchBtn_Click);
			break;
		case 234:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(DisplaySwitchBtn_Click);
			break;
		case 235:
			PBPSourceCbx = (ComboBox)target;
			((UIElement)PBPSourceCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPSourceCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPSourceCbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PBPSourceCbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 236:
			PBPModePanel = (StackPanel)target;
			break;
		case 237:
			PBPModeCbx = (ComboBox)target;
			((UIElement)PBPModeCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPModeCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPModeCbx.DropDownOpened += PBPModeCombobox_DropDownOpened;
			PBPModeCbx.DropDownClosed += PBPModeCombobox_DropDownClosed;
			break;
		case 238:
			PBPModeCustomizeBtn = (ToggleButton)target;
			((ButtonBase)PBPModeCustomizeBtn).Click += new RoutedEventHandler(PBPModeCustomizeBtn_Click);
			break;
		case 239:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 240:
			PBPModeCustomizeBtnsPanel = (Grid)target;
			((UIElement)PBPModeCustomizeBtnsPanel).IsVisibleChanged += new DependencyPropertyChangedEventHandler(PBPModeCustomizeBtnsPanel_IsVisibleChanged);
			break;
		case 241:
			PBPModeCustomizeLeftBtn = (Button)target;
			((ButtonBase)PBPModeCustomizeLeftBtn).Click += new RoutedEventHandler(PBPModeCustomizeLeftBtn_Click);
			break;
		case 242:
			PBPModeCustomizeRightBtn = (Button)target;
			((ButtonBase)PBPModeCustomizeRightBtn).Click += new RoutedEventHandler(PBPModeCustomizeRightBtn_Click);
			break;
		case 243:
			PBPModeCustomizeApplyBtn = (Button)target;
			((ButtonBase)PBPModeCustomizeApplyBtn).Click += new RoutedEventHandler(PBPModeCustomizeApplyBtn_Click);
			break;
		case 244:
			PIPSettingPanel = (WrapPanel)target;
			break;
		case 245:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(AudioSwitchBtn_Click);
			break;
		case 246:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(DisplaySwitchBtn_Click);
			break;
		case 247:
			PIPSourceCbx = (ComboBox)target;
			((UIElement)PIPSourceCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PIPSourceCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PIPSourceCbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PIPSourceCbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 248:
			PIPSizeCbx = (ComboBox)target;
			((UIElement)PIPSizeCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PIPSizeCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PIPSizeCbx.DropDownOpened += PIPSizeCombobox_DropDownOpened;
			PIPSizeCbx.DropDownClosed += PIPSizeCombobox_DropDownClosed;
			break;
		case 249:
			PIPRatioCbx = (ComboBox)target;
			((UIElement)PIPRatioCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PIPRatioCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PIPRatioCbx.DropDownOpened += Combobox_DropDownOpened;
			PIPRatioCbx.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 250:
			PIPLocCbx = (ComboBox)target;
			((UIElement)PIPLocCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PIPLocCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PIPLocCbx.DropDownOpened += PIPLocCombobox_DropDownOpened;
			PIPLocCbx.DropDownClosed += PIPLocCombobox_DropDownClosed;
			break;
		case 264:
			PIPPBPSelected = (Border)target;
			break;
		case 265:
			MSIOledCarePanel = (Grid)target;
			((UIElement)MSIOledCarePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)MSIOledCarePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)MSIOledCarePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)MSIOledCarePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 266:
			OLEDTB = (ToggleButton)target;
			((ButtonBase)OLEDTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 267:
			MSIOLEDCareContext = (Grid)target;
			((FrameworkElement)MSIOLEDCareContext).SizeChanged += new SizeChangedEventHandler(MSIOLEDCareContext_SizeChanged);
			break;
		case 268:
			OLEDCareFunction1 = (Grid)target;
			break;
		case 269:
			StaticScreenDetectionPanel = (Grid)target;
			break;
		case 270:
			StaticScreenDetectionSwitch = (CheckBox)target;
			((ButtonBase)StaticScreenDetectionSwitch).Click += new RoutedEventHandler(StaticScreenDetectionSwitch_Click);
			break;
		case 271:
			ScreenDetectionStartingInCombobox = (ComboBox)target;
			((UIElement)ScreenDetectionStartingInCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ScreenDetectionStartingInCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ScreenDetectionStartingInCombobox.DropDownOpened += Combobox_DropDownOpened;
			ScreenDetectionStartingInCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 272:
			ScreenDetectionTimerequiredCombobox = (ComboBox)target;
			((UIElement)ScreenDetectionTimerequiredCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ScreenDetectionTimerequiredCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ScreenDetectionTimerequiredCombobox.DropDownOpened += Combobox_DropDownOpened;
			ScreenDetectionTimerequiredCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 273:
			ScreenDetectionReducingLevelCombobox = (ComboBox)target;
			((UIElement)ScreenDetectionReducingLevelCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ScreenDetectionReducingLevelCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ScreenDetectionReducingLevelCombobox.DropDownOpened += Combobox_DropDownOpened;
			ScreenDetectionReducingLevelCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 274:
			Detections1Panel = (StackPanel)target;
			break;
		case 275:
			CbMultiLogoDetection = (CheckBox)target;
			((ButtonBase)CbMultiLogoDetection).Click += new RoutedEventHandler(CbMultiLogoDetection_Click);
			break;
		case 276:
			MultiLogoDetectionReducingLevelCombobox = (ComboBox)target;
			((UIElement)MultiLogoDetectionReducingLevelCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)MultiLogoDetectionReducingLevelCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			MultiLogoDetectionReducingLevelCombobox.DropDownOpened += Combobox_DropDownOpened;
			MultiLogoDetectionReducingLevelCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 277:
			CbTaskbarDetection = (CheckBox)target;
			((ButtonBase)CbTaskbarDetection).Click += new RoutedEventHandler(CbTaskbarDetection_Click);
			break;
		case 278:
			TaskbarDetectionReducingLevelCombobox = (ComboBox)target;
			((UIElement)TaskbarDetectionReducingLevelCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)TaskbarDetectionReducingLevelCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			TaskbarDetectionReducingLevelCombobox.DropDownOpened += Combobox_DropDownOpened;
			TaskbarDetectionReducingLevelCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 279:
			OLEDCareFunction2 = (Grid)target;
			break;
		case 280:
			Detections2Panel = (StackPanel)target;
			break;
		case 281:
			CbBoundaryDetection = (CheckBox)target;
			((ButtonBase)CbBoundaryDetection).Click += new RoutedEventHandler(CbBoundaryDetection_Click);
			break;
		case 282:
			BoundaryDetectionReducingLevelCombobox = (ComboBox)target;
			((UIElement)BoundaryDetectionReducingLevelCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)BoundaryDetectionReducingLevelCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			BoundaryDetectionReducingLevelCombobox.DropDownOpened += Combobox_DropDownOpened;
			BoundaryDetectionReducingLevelCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 283:
			CbV_SplitDetection = (CheckBox)target;
			((ButtonBase)CbV_SplitDetection).Click += new RoutedEventHandler(CbMultiLogoDetection_Click);
			break;
		case 284:
			V_SplitDetectionReducingLevelCombobox = (ComboBox)target;
			((UIElement)V_SplitDetectionReducingLevelCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)V_SplitDetectionReducingLevelCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			V_SplitDetectionReducingLevelCombobox.DropDownOpened += Combobox_DropDownOpened;
			V_SplitDetectionReducingLevelCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 285:
			V2DetectionsPanel = (StackPanel)target;
			break;
		case 286:
			AutoDIMControlCbx = (CheckBox)target;
			((ButtonBase)AutoDIMControlCbx).Click += new RoutedEventHandler(CbMultiLogoDetection_Click);
			break;
		case 287:
			AutoDIMControlStaringSpeedCombobox = (ComboBox)target;
			((UIElement)AutoDIMControlStaringSpeedCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)AutoDIMControlStaringSpeedCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			AutoDIMControlStaringSpeedCombobox.DropDownOpened += Combobox_DropDownOpened;
			AutoDIMControlStaringSpeedCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 288:
			AutoDIMControlReducingSpeedCombobox = (ComboBox)target;
			((UIElement)AutoDIMControlReducingSpeedCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)AutoDIMControlReducingSpeedCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			AutoDIMControlReducingSpeedCombobox.DropDownOpened += Combobox_DropDownOpened;
			AutoDIMControlReducingSpeedCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 289:
			AutoDIMControlReducingLevelCombobox = (ComboBox)target;
			((UIElement)AutoDIMControlReducingLevelCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)AutoDIMControlReducingLevelCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			AutoDIMControlReducingLevelCombobox.DropDownOpened += Combobox_DropDownOpened;
			AutoDIMControlReducingLevelCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 290:
			OLEDSplit = (Border)target;
			break;
		case 291:
			ProtectNoticePanel = (WrapPanel)target;
			break;
		case 292:
			PixelShiftCombobox = (ComboBox)target;
			((UIElement)PixelShiftCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PixelShiftCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PixelShiftCombobox.DropDownOpened += Combobox_DropDownOpened;
			PixelShiftCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 293:
			ProtectNoticeCombobox = (ComboBox)target;
			((UIElement)ProtectNoticeCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ProtectNoticeCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ProtectNoticeCombobox.DropDownOpened += Combobox_DropDownOpened;
			ProtectNoticeCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 294:
			PanelProtectBtn = (Button)target;
			((ButtonBase)PanelProtectBtn).Click += new RoutedEventHandler(PanelProtectShortTimeBtn_Click);
			break;
		case 295:
			OLEDSelected = (Border)target;
			break;
		case 296:
			SystemSettingPanel = (Grid)target;
			((UIElement)SystemSettingPanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)SystemSettingPanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)SystemSettingPanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)SystemSettingPanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 297:
			SSTB = (ToggleButton)target;
			((ButtonBase)SSTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 298:
			SysContext = (Grid)target;
			((FrameworkElement)SysContext).SizeChanged += new SizeChangedEventHandler(SysContext_SizeChanged);
			break;
		case 299:
			SystemSettingCombobx = (StackPanel)target;
			break;
		case 300:
			OSDRotatePanel = (StackPanel)target;
			break;
		case 301:
			OSDRotateCombobox = (ComboBox)target;
			((UIElement)OSDRotateCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)OSDRotateCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)OSDRotateCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			OSDRotateCombobox.DropDownOpened += Combobox_DropDownOpened;
			OSDRotateCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 302:
			OSDPositionPanel = (StackPanel)target;
			break;
		case 317:
			TransparencyCombobox = (ComboBox)target;
			((UIElement)TransparencyCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)TransparencyCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)TransparencyCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			TransparencyCombobox.DropDownOpened += Combobox_DropDownOpened;
			TransparencyCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 318:
			OSDTimerOutCombobox = (ComboBox)target;
			((UIElement)OSDTimerOutCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)OSDTimerOutCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)OSDTimerOutCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			OSDTimerOutCombobox.DropDownOpened += Combobox_DropDownOpened;
			OSDTimerOutCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 319:
			SystemSettingSplit = (Border)target;
			break;
		case 320:
			MysticLightPanel = (StackPanel)target;
			break;
		case 321:
			MysticLightCombobox = (ComboBox)target;
			((UIElement)MysticLightCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)MysticLightCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)MysticLightCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			MysticLightCombobox.DropDownOpened += Combobox_DropDownOpened;
			MysticLightCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 322:
			RGBBrightnessCombobox = (ComboBox)target;
			((UIElement)RGBBrightnessCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)RGBBrightnessCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)RGBBrightnessCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			RGBBrightnessCombobox.DropDownOpened += Combobox_DropDownOpened;
			RGBBrightnessCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 323:
			SystemSettingSwitch = (WrapPanel)target;
			break;
		case 324:
			AutoLaunchPanel = (StackPanel)target;
			break;
		case 325:
			AutoLaunchCbx = (CheckBox)target;
			((ButtonBase)AutoLaunchCbx).Click += new RoutedEventHandler(AutoLaunchCbx_Click);
			break;
		case 326:
			InfoOnScreenPanel = (StackPanel)target;
			break;
		case 327:
			InfoOnScreenCbx = (CheckBox)target;
			((ButtonBase)InfoOnScreenCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 328:
			HDMICECPanel = (StackPanel)target;
			break;
		case 329:
			HDMICECCbx = (CheckBox)target;
			((ButtonBase)HDMICECCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 330:
			PowerLEDPanel = (StackPanel)target;
			break;
		case 331:
			PowerLEDCbx = (CheckBox)target;
			((ButtonBase)PowerLEDCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 332:
			UltraLowPowerPanel = (StackPanel)target;
			break;
		case 333:
			UltraLowPowerCbx = (CheckBox)target;
			((ButtonBase)UltraLowPowerCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 334:
			ECOFriendlyPanel = (StackPanel)target;
			break;
		case 335:
			ECOFriendlyCbx = (CheckBox)target;
			((ButtonBase)ECOFriendlyCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 336:
			SYSSelected = (Border)target;
			break;
		case 337:
			RefreshRatePanel = (Grid)target;
			((UIElement)RefreshRatePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)RefreshRatePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)RefreshRatePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)RefreshRatePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 338:
			FPSTB = (ToggleButton)target;
			((ButtonBase)FPSTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 339:
			FPSSelected = (Border)target;
			break;
		case 340:
			AlarmClockPanel = (Grid)target;
			((UIElement)AlarmClockPanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)AlarmClockPanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)AlarmClockPanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)AlarmClockPanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 341:
			GTTB = (ToggleButton)target;
			((ButtonBase)GTTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 342:
			TIMESelected = (Border)target;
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
		//IL_0b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b88: Expected O, but got Unknown
		//IL_0b2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b41: Expected O, but got Unknown
		//IL_0b42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b58: Expected O, but got Unknown
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Expected O, but got Unknown
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_055f: Expected O, but got Unknown
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Expected O, but got Unknown
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Expected O, but got Unknown
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Expected O, but got Unknown
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected O, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected O, but got Unknown
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Expected O, but got Unknown
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Expected O, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Expected O, but got Unknown
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Expected O, but got Unknown
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Expected O, but got Unknown
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected O, but got Unknown
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Expected O, but got Unknown
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Expected O, but got Unknown
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Expected O, but got Unknown
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Expected O, but got Unknown
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Expected O, but got Unknown
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Expected O, but got Unknown
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Expected O, but got Unknown
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Expected O, but got Unknown
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Expected O, but got Unknown
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Expected O, but got Unknown
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Expected O, but got Unknown
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Expected O, but got Unknown
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Expected O, but got Unknown
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Expected O, but got Unknown
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Expected O, but got Unknown
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Expected O, but got Unknown
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Expected O, but got Unknown
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Expected O, but got Unknown
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Expected O, but got Unknown
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Expected O, but got Unknown
		//IL_0b8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba0: Expected O, but got Unknown
		//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb8: Expected O, but got Unknown
		//IL_0bba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd0: Expected O, but got Unknown
		//IL_0bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be8: Expected O, but got Unknown
		//IL_0be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bff: Expected O, but got Unknown
		//IL_0c00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c16: Expected O, but got Unknown
		//IL_0c17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2d: Expected O, but got Unknown
		//IL_0c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c45: Expected O, but got Unknown
		//IL_0c47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5d: Expected O, but got Unknown
		//IL_0c5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c74: Expected O, but got Unknown
		//IL_0c76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8c: Expected O, but got Unknown
		//IL_0c8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca3: Expected O, but got Unknown
		//IL_0ca5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbb: Expected O, but got Unknown
		//IL_0cbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd3: Expected O, but got Unknown
		//IL_0cd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ceb: Expected O, but got Unknown
		//IL_0cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d02: Expected O, but got Unknown
		//IL_0d03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d19: Expected O, but got Unknown
		//IL_0d1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d30: Expected O, but got Unknown
		//IL_0d32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d48: Expected O, but got Unknown
		//IL_0d4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d60: Expected O, but got Unknown
		//IL_0d61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Expected O, but got Unknown
		//IL_0d79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8f: Expected O, but got Unknown
		//IL_0d90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da6: Expected O, but got Unknown
		//IL_0b5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b70: Expected O, but got Unknown
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Expected O, but got Unknown
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Expected O, but got Unknown
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Expected O, but got Unknown
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Expected O, but got Unknown
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Expected O, but got Unknown
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Expected O, but got Unknown
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Expected O, but got Unknown
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Expected O, but got Unknown
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Expected O, but got Unknown
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Expected O, but got Unknown
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Expected O, but got Unknown
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Expected O, but got Unknown
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Expected O, but got Unknown
		//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Expected O, but got Unknown
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Expected O, but got Unknown
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Expected O, but got Unknown
		//IL_0735: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Expected O, but got Unknown
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Expected O, but got Unknown
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_077b: Expected O, but got Unknown
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Expected O, but got Unknown
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07aa: Expected O, but got Unknown
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Expected O, but got Unknown
		//IL_07c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Expected O, but got Unknown
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Expected O, but got Unknown
		//IL_07f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Expected O, but got Unknown
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Expected O, but got Unknown
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Expected O, but got Unknown
		//IL_0838: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Expected O, but got Unknown
		//IL_0850: Unknown result type (might be due to invalid IL or missing references)
		//IL_085c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Expected O, but got Unknown
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_087e: Expected O, but got Unknown
		//IL_087f: Unknown result type (might be due to invalid IL or missing references)
		//IL_088b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Expected O, but got Unknown
		//IL_0897: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Expected O, but got Unknown
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Expected O, but got Unknown
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dc: Expected O, but got Unknown
		//IL_08de: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f4: Expected O, but got Unknown
		//IL_08f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0901: Unknown result type (might be due to invalid IL or missing references)
		//IL_090b: Expected O, but got Unknown
		//IL_090d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Expected O, but got Unknown
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_0931: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Expected O, but got Unknown
		//IL_093d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0949: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Expected O, but got Unknown
		//IL_0955: Unknown result type (might be due to invalid IL or missing references)
		//IL_0961: Unknown result type (might be due to invalid IL or missing references)
		//IL_096b: Expected O, but got Unknown
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Expected O, but got Unknown
		//IL_0983: Unknown result type (might be due to invalid IL or missing references)
		//IL_098f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0999: Expected O, but got Unknown
		//IL_099a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Expected O, but got Unknown
		//IL_09b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09be: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c8: Expected O, but got Unknown
		//IL_09ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e0: Expected O, but got Unknown
		//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Expected O, but got Unknown
		//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0f: Expected O, but got Unknown
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a26: Expected O, but got Unknown
		//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3e: Expected O, but got Unknown
		//IL_0a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a56: Expected O, but got Unknown
		//IL_0a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6e: Expected O, but got Unknown
		//IL_0a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a85: Expected O, but got Unknown
		//IL_0a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9c: Expected O, but got Unknown
		//IL_0a9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab3: Expected O, but got Unknown
		//IL_0ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acb: Expected O, but got Unknown
		//IL_0acd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae3: Expected O, but got Unknown
		//IL_0ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afa: Expected O, but got Unknown
		//IL_0afc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Expected O, but got Unknown
		//IL_0b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b29: Expected O, but got Unknown
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Expected O, but got Unknown
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Expected O, but got Unknown
		//IL_0da8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbe: Expected O, but got Unknown
		//IL_0dc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd6: Expected O, but got Unknown
		//IL_0dd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dee: Expected O, but got Unknown
		//IL_0df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e06: Expected O, but got Unknown
		//IL_0e07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1d: Expected O, but got Unknown
		//IL_0e1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e34: Expected O, but got Unknown
		//IL_0e35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Expected O, but got Unknown
		//IL_0e4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e63: Expected O, but got Unknown
		//IL_0e65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7b: Expected O, but got Unknown
		//IL_0e7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e92: Expected O, but got Unknown
		//IL_0e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eaa: Expected O, but got Unknown
		//IL_0eab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec1: Expected O, but got Unknown
		//IL_0ec3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed9: Expected O, but got Unknown
		//IL_0edb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef1: Expected O, but got Unknown
		//IL_0ef3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f09: Expected O, but got Unknown
		//IL_0f0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Expected O, but got Unknown
		//IL_0f21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f37: Expected O, but got Unknown
		//IL_0f38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4e: Expected O, but got Unknown
		//IL_0f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f66: Expected O, but got Unknown
		//IL_0f68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7e: Expected O, but got Unknown
		//IL_0f7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f95: Expected O, but got Unknown
		//IL_0f97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fad: Expected O, but got Unknown
		//IL_0fae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc4: Expected O, but got Unknown
		//IL_0fc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdc: Expected O, but got Unknown
		switch (connectionId)
		{
		case 17:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(Crosshair_Checked);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(CrosshairIcon_Checked);
			break;
		case 19:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(CrosshairColor_Click);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(CrosshairColor_Checked);
			break;
		case 26:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 27:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 28:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 29:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 30:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 31:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 32:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 33:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 34:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 35:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 36:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 37:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 38:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 39:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(ScreenAssistancePosResetButton_Click);
			break;
		case 40:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(CrosshairStartBtn_Click);
			break;
		case 42:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(CrosshairIconSize_Click);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(CrosshairIconSize_Checked);
			break;
		case 60:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(AIBrightnessList_Click);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(AIBrightness_Checked);
			break;
		case 70:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(DualModeRadioButton_Click);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(DualMode_Checked);
			break;
		case 97:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(OptixScopeRadioButton_Click);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(OptixScope_Checked);
			break;
		case 104:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(AlarmClockSelection);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(AlarmClock_Checked);
			break;
		case 105:
			((UIElement)(ComboBox)target).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)(ComboBox)target).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((ComboBox)target).DropDownOpened += ClockMin_DropDownOpened;
			((ComboBox)target).DropDownClosed += ClockMin_DropDownClosed;
			break;
		case 106:
			((UIElement)(ComboBox)target).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)(ComboBox)target).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((ComboBox)target).DropDownOpened += ClockSec_DropDownOpened;
			((ComboBox)target).DropDownClosed += ClockSec_DropDownClosed;
			break;
		case 108:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(AlarmClockLoc_Click);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(AlarmClockLoc_Checked);
			break;
		case 109:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 110:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 111:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 112:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 113:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 114:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 115:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 116:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 117:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 118:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 119:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 120:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 121:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 122:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(AlarmClockSwitch_Click);
			break;
		case 138:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(RefreshRateLoc_Click);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(RefreshRateLoc_Checked);
			break;
		case 139:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 140:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 141:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 142:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 143:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 144:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 145:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 146:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 147:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 148:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 149:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 150:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 151:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 218:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(InputSource_Click);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(InputSource_Checked);
			break;
		case 228:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 229:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 251:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 252:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 253:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 254:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 255:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 256:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 257:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 258:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 259:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 260:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 261:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 262:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 263:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 303:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 304:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 305:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 306:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 307:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 308:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 309:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 310:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 311:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 312:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 313:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 314:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 315:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 316:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(OSDPositionReset_Click);
			break;
		}
	}
}
