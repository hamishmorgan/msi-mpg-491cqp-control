using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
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
using GamingMonitor.Interface;
using GamingMonitor.Monitor.Remote;
using GamingMonitor.MutilLanguage;
using GamingMonitor.SettingPage;
using GamingMonitor.TabPage.Control.AIMenu;
using GamingMonitor.TabPage.Control.AIMenu.InterFace;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using GamingMonitor.ThemeSetting;
using Microsoft.Win32;
using MonitorControlLibrary;
using Shell32;
using SteamGameWatcherLibrary;

namespace GamingMonitor.TabPage.Control;

public class SyncPageControl_GI : UserControl, ITabPage, IProfileCMDSending, IAIMenuCtrl, IComponentConnector, IStyleConnector
{
	private enum SelectStatuus
	{
		Select,
		Unselect
	}

	private enum SettingStatus
	{
		Running,
		Idle
	}

	private AIMenuViewModel viewModel;

	private int eventCount;

	private SettingStatus settingStatus = SettingStatus.Idle;

	private string CurProfileName = string.Empty;

	private bool posValueChanged;

	private int preSelectAlarmClockIndex;

	private ProfileConverter pConvert;

	private DateTime? pbpmodecustomizeLastDisplayTime;

	private SelectStatuus currentSelectStatus = SelectStatuus.Unselect;

	private bool OnInit;

	private int colorCBValue;

	private int tempPIPSourceCBXValue;

	private int tempPIPSizeCBXValue;

	private int tempPIPLocCBXValue;

	private int tempPBPModeCBXValue;

	private int tempCBXvalue;

	private List<string> preDelList = new List<string>();

	private int listValue = -1;

	private int listType = -1;

	private int timeValue = -1;

	private int timeType = -1;

	private Grid selectedItem;

	private bool isDrag;

	private DragAdorner dragAdorner;

	private Rectangle adornerGrid = new Rectangle();

	private Point mouseDownPoint;

	private AdornerLayer layer;

	private int clockMinValue;

	private int clockSecValue;

	private int clockMinID;

	private int clockSecID;

	private int tempModeIndex = -1;

	private double ainWarpWidth;

	private double gfWarpWidth;

	private double imageWarpWidth;

	internal Grid MonitorControlBg;

	internal Button ImportBtn;

	internal StackPanel AddAPPPanel;

	internal Button addBtn;

	internal StackPanel EditAPPPanel;

	internal Button CancelEdit;

	internal Button OKEdit;

	internal RepeatButton AppListLeftBtn;

	internal ListView AIMenuList;

	internal ListView AIMenuDelectList;

	internal RepeatButton AppListRightBtn;

	internal ComboBox ModeCombobox;

	internal ToggleButton ModeTipBtn;

	internal Button ExportBtn;

	internal ListView MainView;

	internal Grid AI_NavigatorPanel;

	internal ToggleButton AINTB;

	internal Grid AINContext;

	internal ColumnDefinition AINColumn1;

	internal Grid SmartCrosshairPanel;

	internal CheckBox CrosshairStartBtn;

	internal ListView CrosshairVPanel;

	internal ListView SmartCrosshairColorList;

	internal Grid ScreenAssistancePanel;

	internal CheckBox ScreenAssistanceStartBtn;

	internal ListView ScreenAssistancePositionBtn;

	internal ListView ScreenAssistanceIconPanel;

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

	internal Border AIGFSplit;

	internal StackPanel GFFunctions;

	internal Grid NightVisionPanel;

	internal ComboBox NightVisionCombobox;

	internal CheckBox AdaptiveSyncBtn;

	internal Grid DSCPanel;

	internal CheckBox DSCCbx;

	internal Border GFSelected;

	internal Grid ImagePanel;

	internal ToggleButton ImageTB;

	internal StackPanel MonitorPanel;

	internal Grid ImageContext;

	internal ColumnDefinition ImageColumn;

	internal StackPanel ImageSwitchs;

	internal StackPanel MPRTPanel;

	internal CheckBox MPRTCbx;

	internal StackPanel EyeCarePanel;

	internal CheckBox LowBlueCbx;

	internal StackPanel HDCRPanel;

	internal CheckBox HDCRCbx;

	internal StackPanel ZeroLatencyPanel;

	internal CheckBox ZeroLatencyCbx;

	internal StackPanel LocalDimmingPanel;

	internal CheckBox LocalDimmingCbx;

	internal StackPanel DPOverClockingPanel;

	internal CheckBox DPOverClockingCbx;

	internal StackPanel TypeCDPChargerPanel;

	internal CheckBox TypeCPDChargeCbx;

	internal Grid BrightnessUniformityPanel;

	internal CheckBox BrightnessUniformityCbx;

	internal StackPanel LocalDimmingCBXPanel;

	internal ComboBox LocalDimmingCombobox;

	internal ToggleButton LocalDimmingCustomBtn;

	internal Slider LocalDimmingCustomSlider;

	internal StackPanel HDMI21Panel;

	internal ComboBox HDMIFunctionCombobox;

	internal StackPanel DisplayHDRPanel;

	internal ComboBox DisplayHDRCombobox;

	internal Border ImageSplit1;

	internal StackPanel ImageSlider;

	internal StackPanel BrightnessPanel;

	internal StackPanel ContrastPanel;

	internal StackPanel SharpnessPanel;

	internal StackPanel BlackTunerPanel;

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

	internal StackPanel ScreenSizePanel;

	internal ComboBox ScreenSizeCob;

	internal StackPanel AspectRatioPanel;

	internal ComboBox AspectRatioCob;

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

	internal StackPanel PXPContext;

	internal ColumnDefinition PXPSettingColumn;

	internal StackPanel PXPSwitch;

	internal ListView PIPPBPOFFList;

	internal Grid PXPSettingPanel;

	internal StackPanel PBPPanel;

	internal WrapPanel PBPX4Panel;

	internal RadioButton PBP2;

	internal RadioButton PBP3;

	internal RadioButton PBP4;

	internal Grid PBPSourcePanel;

	internal ComboBox PBPSourceCbx;

	internal WrapPanel PBPSource12Panel;

	internal StackPanel PBPSource1Panel;

	internal ComboBox PBPSource1Cbx;

	internal StackPanel PBPSource2Panel;

	internal ComboBox PBPSource2Cbx;

	internal WrapPanel PBPX4SourcePanel;

	internal StackPanel PBPP1SourcePanel;

	internal ComboBox P1SourceCbx;

	internal StackPanel PBPP2SourcePanel;

	internal ComboBox P2SourceCbx;

	internal StackPanel PBPP3SourcePanel;

	internal ComboBox P3SourceCbx;

	internal StackPanel PBPP4SourcePanel;

	internal ComboBox P4SourceCbx;

	internal StackPanel PBPModePanel;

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

	internal WrapPanel AISystemSettingCombobox;

	internal ComboBox PowerButtonCombobox;

	internal ComboBox TransparencyCombobox;

	internal ComboBox OSDTimerOutCombobox;

	internal StackPanel MysticLightPanel;

	internal ComboBox MysticLightCombobox;

	internal ComboBox RGBBrightnessCombobox;

	internal Border AISystemSettingSplit;

	internal WrapPanel AISystemSettingSwitch;

	internal StackPanel InfoOnScreenPanel;

	internal CheckBox InfoOnScreenCbx;

	internal StackPanel HDMICECPanel;

	internal CheckBox HDMICECCbx;

	internal StackPanel PowerLEDPanel;

	internal CheckBox PowerLEDCbx;

	internal Border SYSSelected;

	internal Border NonAppTipPanel;

	internal Button NonAppBtn;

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

	public event EventHandler OnShowDeleteProfilePanel;

	public event EventHandler OnShowAddAppPanel;

	public event EventHandler OnShowOverridePanel;

	public event EventHandler OnShowImportWrongFile;

	public event EventHandler OnAppDetected;

	public event EventHandler OnProfileApplyDone;

	public event EventHandler OnExportProfile;

	public event EventHandler OnImportProfile;

	public event EventHandler OnFileFormatError;

	public SyncPageControl_GI()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		InitializeComponent();
	}

	public void Init()
	{
		viewModel = new AIMenuViewModel();
		viewModel.Init();
		((FrameworkElement)this).DataContext = viewModel;
		viewModel.OnAppDetected += ViewModel_OnAppDetected;
		viewModel.OnMenuProfileApplyDone += ViewModel_OnMenuProfileApplyDone;
		pConvert = ProfileConverter.GetInstance();
	}

	public void Init_UpdateUI()
	{
		Console.WriteLine("Custom GI Page Start");
		viewModel.LoadProfileList();
		viewModel.SyncFreeSyncStatus(viewModel.CurProfile);
		UpdateUI();
		Console.WriteLine("Custom GI Page End");
	}

	public GlobalSetting GetGlobalSetting()
	{
		return null;
	}

	public void ReceiveNaviKeySetting(object data)
	{
	}

	public bool GetProfileStatus()
	{
		return viewModel.GetProfileStatus();
	}

	public void SaveProfileChanges()
	{
		viewModel.SaveProfileList();
		viewModel.ProfileChange(isChange: false);
	}

	public void SetProfileChangeStatus(bool isChanged)
	{
		viewModel.ProfileChange(isChanged);
	}

	private void ViewModel_OnMenuProfileApplyDone(object sender, EventArgs e)
	{
		if (this.OnProfileApplyDone != null)
		{
			this.OnProfileApplyDone(null, null);
		}
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckProfileDone, CommandType.None, "");
	}

	private void ViewModel_OnAppDetected(object sender, EventArgs e)
	{
		if (this.OnAppDetected != null)
		{
			this.OnAppDetected(null, null);
		}
	}

	private void SystemEvents_DisplaySettingsChanged(object sender, EventArgs e)
	{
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
		case MonitorFactory.ModelType.MPG274URDFWE16M:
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
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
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
	}

	private void SyncGlobalSetting()
	{
	}

	private void ViewModel_OnSystemSettingChange(object sender, EventArgs e)
	{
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
	}

	private void ViewModel_OnCommandSent(object sender, EventArgs e)
	{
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
	}

	private void viewModel_OnRemoteAfterCheckingCommandSetting(object sender, EventArgs e)
	{
	}

	private void viewModel_OnAfterCheckingProfileSetting(object sender, EventArgs e)
	{
	}

	private void viewModel_OnAfterCheckingCommandSetting(object sender, EventArgs e)
	{
	}

	private void viewModel_OnDisplayFrequencyChange(object sender, EventArgs e)
	{
	}

	private void viewModel_OnRemoteSendAdaptiveSync(object sender, EventArgs e)
	{
	}

	private void viewModel_OnRemoteApplySettingDone(object sender, EventArgs e)
	{
	}

	private void viewModel_OnRemoteCheckMonitorStatus(object sender, EventArgs e)
	{
	}

	private void viewModel_OnRemoteCheckInputSource(object sender, EventArgs e)
	{
	}

	private void viewModel_OnCheckFreeSycnStatus(object sender, EventArgs e)
	{
	}

	private void viewModel_OnSendAdaptiveSync(object sender, EventArgs e)
	{
	}

	private void viewModel_OnCheckInputSource(object sender, EventArgs e)
	{
	}

	private void viewModel_OnCheckMonitorStatus(object sender, EventArgs e)
	{
	}

	private void viewModel_OnHotkeyCrosshair(object sender, EventArgs e)
	{
	}

	private void viewModel_OnOneSettingDone(object sender, EventArgs e)
	{
		if (this.OnAfterCheckCommandDone != null)
		{
			this.OnAfterCheckCommandDone(null, null);
		}
	}

	private void viewModel_OnApplySettingDone(object sender, EventArgs e)
	{
	}

	public void CancelImportProfile()
	{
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
	}

	public void Unselect()
	{
	}

	public void Delete()
	{
	}

	public void Dispose()
	{
		viewModel.Dispose();
	}

	public void LoadMonitorStatus(object monitorData)
	{
	}

	public void LoadMonitorStatus(object monitorData, object monitorBehavior, int HDRStatus)
	{
	}

	public void RemoveEvent()
	{
	}

	public void AddEvent()
	{
	}

	public void SendBehaviorCMD(BaseCmd cmd)
	{
	}

	private void UpdateUI()
	{
		RemoveEvent();
		UpdateModeRbtns();
		UpdateUI_Mode();
		UpdateUI_CheckFunction();
		UpdateUI_FunctionText();
		UpdateUI_MutilLanguage();
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG341CQR:
			((UIElement)PBPSourcePanel).Visibility = (Visibility)2;
			((UIElement)PBPSource12Panel).Visibility = (Visibility)2;
			((UIElement)PBPX4SourcePanel).Visibility = (Visibility)0;
			((UIElement)PBPX4Panel).Visibility = (Visibility)0;
			break;
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			((UIElement)PBPSourcePanel).Visibility = (Visibility)0;
			((UIElement)PBPSource12Panel).Visibility = (Visibility)0;
			((UIElement)PBPX4SourcePanel).Visibility = (Visibility)2;
			((UIElement)PBPX4Panel).Visibility = (Visibility)2;
			break;
		default:
			((UIElement)PBPSourcePanel).Visibility = (Visibility)0;
			((UIElement)PBPSource12Panel).Visibility = (Visibility)0;
			((UIElement)PBPX4SourcePanel).Visibility = (Visibility)2;
			((UIElement)PBPX4Panel).Visibility = (Visibility)2;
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
		if (viewModel.SavedProfileList.Count != 0)
		{
			((Selector)AIMenuList).SelectedIndex = 0;
			if (!((UIElement)ImportBtn).IsEnabled || !((UIElement)ExportBtn).IsEnabled)
			{
				((UIElement)ImportBtn).IsEnabled = true;
				((UIElement)ExportBtn).IsEnabled = true;
			}
			viewModel.ProfileChange(isChange: false);
		}
		else if (viewModel.SavedProfileList.Count == 0)
		{
			viewModel.CurProfile.Type = PageFactory.ModeType.User;
			viewModel.CurProfile.CurMode.CmdValue = ConvertFactory.GetInstance().ConvertModeTypeToModeIndex(viewModel.CurProfile.Type, viewModel.GetUARTVersion());
			viewModel.LoadModeTemplate(PageFactory.ModeType.User);
			viewModel.UpdateBehavior(CommandType.HDR, 0);
			viewModel.UpdateBehavior(CommandType.CurMode, viewModel.CurProfile.CurMode.CmdValue);
			if (((UIElement)ImportBtn).IsEnabled || ((UIElement)ExportBtn).IsEnabled)
			{
				((UIElement)ImportBtn).IsEnabled = false;
				((UIElement)ExportBtn).IsEnabled = false;
			}
			viewModel.ResetScreenAssistancePos(viewModel.CurProfile);
		}
	}

	public void UpdateResizeLayout()
	{
		if (OnInit)
		{
			return;
		}
		OnInit = true;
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
			case MonitorFactory.ModelType.MPG343CQR:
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
		if (viewModel.GetCurentModel() == MonitorFactory.ModelType.MPG341CQR)
		{
			((UIElement)PBPP1SourcePanel).Visibility = (Visibility)0;
			((UIElement)PBPP2SourcePanel).Visibility = (Visibility)0;
			((UIElement)PBPP3SourcePanel).Visibility = (Visibility)0;
			((UIElement)PBPP4SourcePanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)PBPP1SourcePanel).Visibility = (Visibility)2;
			((UIElement)PBPP2SourcePanel).Visibility = (Visibility)2;
			((UIElement)PBPP3SourcePanel).Visibility = (Visibility)2;
			((UIElement)PBPP4SourcePanel).Visibility = (Visibility)2;
		}
	}

	private void UpdateModeRbtns()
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
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301CR3:
			((ContentControl)LowBlueCbx).Content = LanguageProvider.FindString(LanguageProvider.ResourceType.EyeSaver);
			break;
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
			if (viewModel.GetUARTVersion() >= 48)
			{
				((ContentControl)MPRTCbx).Content = "MPRT";
				((ContentControl)LowBlueCbx).Content = LanguageProvider.FindString(LanguageProvider.ResourceType.LowBlueLight);
			}
			else
			{
				((ContentControl)MPRTCbx).Content = LanguageProvider.FindString(LanguageProvider.ResourceType.AntiMotionBlur);
				((ContentControl)LowBlueCbx).Content = LanguageProvider.FindString(LanguageProvider.ResourceType.EyeSaver);
			}
			break;
		default:
			((ContentControl)LowBlueCbx).Content = LanguageProvider.FindString(LanguageProvider.ResourceType.LowBlueLight);
			break;
		}
	}

	private void UpdateUI_ChangeProfile()
	{
		viewModel.CheckGIFunctionVisible();
		viewModel.CheckProfileData();
		UpdateUI_GameTimer();
		UpdateUI_PIPPBP();
	}

	private void UpdateUI_MutilLanguage()
	{
		viewModel.ChangeLayoutSettingByMutilLangeage();
	}

	private void UpdateUI_FunctionText()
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
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301CR3:
			((ContentControl)MPRTCbx).Content = LanguageProvider.FindString(LanguageProvider.ResourceType.AntiMotionBlur);
			break;
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
			if (viewModel.GetUARTVersion() >= 48)
			{
				((ContentControl)MPRTCbx).Content = "MPRT";
			}
			else
			{
				((ContentControl)MPRTCbx).Content = LanguageProvider.FindString(LanguageProvider.ResourceType.AntiMotionBlur);
			}
			break;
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
		if (viewModel.GetCurentModel() == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			((UIElement)BrightnessUniformityPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)BrightnessUniformityPanel).Visibility = (Visibility)2;
		}
		if (viewModel.GetCurentModel() == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			((UIElement)LocalDimmingCBXPanel).Visibility = (Visibility)0;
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
			((UIElement)LocalDimmingCBXPanel).Visibility = (Visibility)2;
			((UIElement)HaloDimmingPanel).Visibility = (Visibility)2;
			((UIElement)LocalDimmingCustomBtn).Visibility = (Visibility)2;
		}
		switch (viewModel.GetCurentModel())
		{
		}
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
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
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			((UIElement)GIItemPanel).Visibility = (Visibility)2;
			((UIElement)PBPModePanel).Visibility = (Visibility)0;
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
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG242RX60N:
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
			((UIElement)ResponseTimePanel).Visibility = (Visibility)2;
			break;
		default:
			((UIElement)ResponseTimePanel).Visibility = (Visibility)0;
			break;
		}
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
		default:
			((UIElement)DSCPanel).Visibility = (Visibility)2;
			break;
		}
		MonitorFactory.ModelType curentModel = viewModel.GetCurentModel();
		if ((uint)curentModel <= 6u || (uint)(curentModel - 9) <= 1u || curentModel == MonitorFactory.ModelType.MAG271CQP)
		{
			((UIElement)BlackTunerPanel).Visibility = (Visibility)0;
			((UIElement)NightVisionPanel).Visibility = (Visibility)2;
		}
		else
		{
			((UIElement)BlackTunerPanel).Visibility = (Visibility)2;
			switch (viewModel.GetCurentModel())
			{
			case MonitorFactory.ModelType.MPG343CQR:
			case MonitorFactory.ModelType.MAG324CP:
			case MonitorFactory.ModelType.MAG321QR:
			case MonitorFactory.ModelType.MAG274QRX:
			case MonitorFactory.ModelType.MAG274CP:
			case MonitorFactory.ModelType.MAG281URF:
			case MonitorFactory.ModelType.MAG281URV:
				((UIElement)NightVisionPanel).Visibility = (Visibility)0;
				break;
			default:
				if (GIModelFactory.CheckGISupported(viewModel.GetCurentModel()))
				{
					((UIElement)NightVisionPanel).Visibility = (Visibility)0;
				}
				else
				{
					((UIElement)NightVisionPanel).Visibility = (Visibility)0;
				}
				break;
			}
		}
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			((UIElement)HDMI21Panel).Visibility = (Visibility)0;
			viewModel.CurProfile.Global.HDMI2_1.Visible = true;
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
			if (viewModel.GetUARTVersion() >= 21)
			{
				((UIElement)HDMI21Panel).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)HDMI21Panel).Visibility = (Visibility)2;
			}
			break;
		default:
			((UIElement)HDMI21Panel).Visibility = (Visibility)2;
			break;
		}
		curentModel = viewModel.GetCurentModel();
		if ((uint)(curentModel - 77) <= 1u)
		{
			((UIElement)DPOverClockingPanel).Visibility = (Visibility)0;
			viewModel.CurProfile.Global.DPOverClocking.Visible = true;
		}
		else if (viewModel.CheckGIFunctionVisible(CommandType.DPOverClocking))
		{
			((UIElement)DPOverClockingPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)DPOverClockingPanel).Visibility = (Visibility)2;
		}
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
			((UIElement)OptixScopePanel).Visibility = (Visibility)0;
			viewModel.CurProfile.Gaming.OptixScope.Visible = true;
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
		viewModel.GetCurentModel();
		if (viewModel.CheckGIFunctionVisible(CommandType.LocalDimming))
		{
			((UIElement)LocalDimmingPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)LocalDimmingPanel).Visibility = (Visibility)2;
		}
		viewModel.GetCurentModel();
		if (viewModel.CheckGIFunctionVisible(CommandType.TypeCPDCharge))
		{
			((UIElement)TypeCDPChargerPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)TypeCDPChargerPanel).Visibility = (Visibility)2;
		}
		viewModel.GetCurentModel();
		if (viewModel.CheckGIFunctionVisible(CommandType.DisplayHDR))
		{
			((UIElement)DisplayHDRPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)DisplayHDRPanel).Visibility = (Visibility)2;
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
		switch (viewModel.GetCurentModel())
		{
		case MonitorFactory.ModelType.MPG27C:
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG271V:
			((UIElement)AspectRatioPanel).Visibility = (Visibility)0;
			((UIElement)ScreenSizePanel).Visibility = (Visibility)2;
			break;
		default:
			((UIElement)AspectRatioPanel).Visibility = (Visibility)2;
			((UIElement)ScreenSizePanel).Visibility = (Visibility)0;
			break;
		}
		curentModel = viewModel.GetCurentModel();
		if ((uint)(curentModel - 129) <= 1u || curentModel == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			((UIElement)AI_DualModeBorder).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)AI_DualModeBorder).Visibility = (Visibility)2;
		}
		if (viewModel.GetCurentModel() == MonitorFactory.ModelType.MPG242RX60N)
		{
			((UIElement)ColorSettingPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)ColorSettingPanel).Visibility = (Visibility)2;
		}
		UpdatePIPPBPLayout();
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

	private void UpdateUI_Mode()
	{
		PopupClose();
		viewModel.CheckProfileData();
		settingStatus = SettingStatus.Running;
		UpdateUI_Crosshair();
		settingStatus = SettingStatus.Idle;
		UpdateUI_GameTimer();
		UpdateUI_PIPPBP();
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
			((UIElement)SmartCrosshairPanel).Visibility = (Visibility)2;
			((UIElement)ScreenAssistancePanel).Visibility = (Visibility)0;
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
			case MonitorFactory.ModelType.MAG245R:
			case MonitorFactory.ModelType.MAG275R:
			case MonitorFactory.ModelType.MAG245R2:
			case MonitorFactory.ModelType.MAG275R2:
				((UIElement)ScreenAssistancePositionBtn).Visibility = (Visibility)2;
				break;
			default:
				((UIElement)ScreenAssistancePositionBtn).Visibility = (Visibility)0;
				break;
			}
			break;
		case MonitorFactory.ModelType.MPG343CQR:
			((UIElement)SmartCrosshairPanel).Visibility = (Visibility)0;
			((UIElement)ScreenAssistancePanel).Visibility = (Visibility)2;
			((UIElement)SmartCrosshairColorList).Visibility = (Visibility)2;
			break;
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			((UIElement)SmartCrosshairPanel).Visibility = (Visibility)0;
			((UIElement)ScreenAssistancePanel).Visibility = (Visibility)2;
			((UIElement)SmartCrosshairColorList).Visibility = (Visibility)2;
			break;
		default:
			((UIElement)SmartCrosshairPanel).Visibility = (Visibility)0;
			((UIElement)ScreenAssistancePanel).Visibility = (Visibility)2;
			break;
		}
	}

	private void UpdateUI_PIPPBP()
	{
		if (viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue == 1)
		{
			viewModel.CurProfile.PIPPBP.PIPEnabled = true;
			viewModel.CurProfile.PIPPBP.PBPEnabled = false;
		}
		else if (viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue == 2)
		{
			viewModel.CurProfile.PIPPBP.PIPEnabled = false;
			viewModel.CurProfile.PIPPBP.PBPEnabled = true;
		}
		int cmdValue = viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue;
		if ((uint)cmdValue > 1u)
		{
			_ = cmdValue - 2;
			_ = 2;
		}
	}

	private void PopupClose()
	{
		viewModel.ColorTemperatureCustomIsOpen = false;
		viewModel.CrosshairPositionIsOpen = false;
		viewModel.RefreshRatePositionIsOpen = false;
		viewModel.AlarmClockPositionIsOpen = false;
	}

	private void ChangeNameTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
	}

	public bool AddDropFilePath(string path)
	{
		string fileName = path;
		if (Path.GetExtension(path).ToLowerInvariant().Equals(".lnk"))
		{
			string shortcutTargetFile = GetShortcutTargetFile(path);
			if (!string.IsNullOrEmpty(shortcutTargetFile))
			{
				fileName = shortcutTargetFile;
			}
		}
		return AddFilePath(fileName);
	}

	private string GetShortcutTargetFile(string shortcutFilename)
	{
		string directoryName = Path.GetDirectoryName(shortcutFilename);
		string fileName = Path.GetFileName(shortcutFilename);
		FolderItem folderItem = ((Shell)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("13709620-C279-11CE-A49E-444553540000")))).NameSpace(directoryName).ParseName(fileName);
		if (folderItem != null)
		{
			return ((ShellLinkObject)(dynamic)folderItem.GetLink).Path;
		}
		return string.Empty;
	}

	private void AddLinkApp_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnShowAddAppPanel != null)
		{
			this.OnShowAddAppPanel(null, null);
		}
	}

	private void fileDialog_FileOk(object sender, CancelEventArgs e)
	{
		OpenFileDialog val = (OpenFileDialog)((sender is OpenFileDialog) ? sender : null);
		AddFilePath(((FileDialog)val).FileName);
	}

	public bool CheckAppExist(string FileName)
	{
		foreach (AIMenuAppInfo savedProfile in viewModel.SavedProfileList)
		{
			if (savedProfile.Path.Equals(FileName))
			{
				return false;
			}
		}
		return true;
	}

	public bool AddAIMenuProfile(string FileName, PageFactory.ModeType modeType)
	{
		AppType appType = AppType.ExeFile;
		foreach (AIMenuAppInfo savedProfile in viewModel.SavedProfileList)
		{
			if (savedProfile.Path.Equals(FileName))
			{
				return false;
			}
		}
		string text = Path.GetExtension(FileName).ToLowerInvariant();
		if (!text.Equals(".exe"))
		{
			if (!viewModel.AddSteamApp(FileName))
			{
				return false;
			}
			appType = AppType.SteamUrl;
		}
		ProfileInfo profileInfo = viewModel.CreateProfile(modeType, FileName);
		profileInfo.Version = viewModel.CurProfile.Version;
		profileInfo.ModelIndex = viewModel.CurProfile.ModelIndex;
		profileInfo.ModeVersion = viewModel.CurProfile.ModeVersion;
		viewModel.ResetScreenAssistancePos(profileInfo);
		foreach (BaseCmd c in profileInfo.GetGlobalSyncItem(viewModel.GetCurentModel()))
		{
			BaseCmd baseCmd = pConvert.GetSourceProfile().GetGlobalSyncItem(viewModel.GetCurentModel()).Find((BaseCmd _c) => _c.CmdType == c.CmdType);
			if (baseCmd != null)
			{
				c.CmdValue = baseCmd.CmdValue;
			}
		}
		viewModel.SyncFreeSyncStatus(profileInfo);
		profileInfo.LinkApp.Path = FileName;
		string fileName = FileName.Split(new char[1] { Path.DirectorySeparatorChar }).Last().Replace(text, string.Empty);
		Icon icon = null;
		string uRL = string.Empty;
		if (appType == AppType.SteamUrl)
		{
			AppInfo appInfo = viewModel.GetSteamLinkApps().Last();
			if (appInfo != null)
			{
				fileName = appInfo.Name;
				icon = appInfo.GameIcon;
				uRL = appInfo.SteamUrl;
			}
		}
		viewModel.ProfileList.Add(new AIMenuAppInfo
		{
			FileName = fileName,
			Path = FileName,
			Type = appType,
			Icon = icon,
			URL = uRL
		});
		viewModel.SavedProfileList.Add(new AIMenuAppInfo
		{
			FileName = fileName,
			Path = FileName,
			Profile = profileInfo,
			Type = appType,
			Icon = icon,
			URL = uRL
		});
		viewModel.CurProfile = profileInfo;
		UpdateModeRbtn((int)viewModel.CurProfile.Type);
		int num = viewModel.SavedProfileList.Count - 1;
		if (num < 0)
		{
			num = 0;
		}
		((Selector)AIMenuList).SelectedIndex = num;
		viewModel.SaveProfileList();
		viewModel.ProfileChange(isChange: false);
		viewModel.CheckSaveProfleCount();
		return true;
	}

	public bool AddFilePath(string FileName)
	{
		AppType appType = AppType.ExeFile;
		foreach (AIMenuAppInfo savedProfile in viewModel.SavedProfileList)
		{
			if (savedProfile.Path.Equals(FileName))
			{
				return false;
			}
		}
		string text = Path.GetExtension(FileName).ToLowerInvariant();
		if (!text.Equals(".exe"))
		{
			if (!viewModel.AddSteamApp(FileName))
			{
				return false;
			}
			appType = AppType.SteamUrl;
		}
		ProfileInfo profileInfo;
		if (viewModel.SavedProfileList.Count == 0)
		{
			profileInfo = viewModel.CreateProfile(viewModel.CurProfile.Type, FileName);
			profileInfo.Version = viewModel.CurProfile.Version;
			profileInfo.ModelIndex = viewModel.CurProfile.ModelIndex;
			profileInfo.ModeVersion = viewModel.CurProfile.ModeVersion;
			profileInfo.Gaming.GameTimerEnabled = viewModel.CurProfile.Gaming.GameTimerEnabled;
			profileInfo.Gaming.GameTimerSelectedIndex = viewModel.CurProfile.Gaming.GameTimerSelectedIndex;
			profileInfo.Gaming.GameMinTime1 = viewModel.CurProfile.Gaming.GameMinTime1;
			profileInfo.Gaming.GameMinTime2 = viewModel.CurProfile.Gaming.GameMinTime2;
			profileInfo.Gaming.GameMinTime3 = viewModel.CurProfile.Gaming.GameMinTime3;
			profileInfo.Gaming.GameMinTime4 = viewModel.CurProfile.Gaming.GameMinTime4;
			profileInfo.Gaming.GameSecTime1 = viewModel.CurProfile.Gaming.GameSecTime1;
			profileInfo.Gaming.GameSecTime2 = viewModel.CurProfile.Gaming.GameSecTime2;
			profileInfo.Gaming.GameSecTime3 = viewModel.CurProfile.Gaming.GameSecTime3;
			profileInfo.Gaming.GameSecTime4 = viewModel.CurProfile.Gaming.GameSecTime4;
			profileInfo.Image.ColorR.CmdValue = viewModel.CurProfile.Image.ColorR.CmdValue;
			profileInfo.Image.ColorG.CmdValue = viewModel.CurProfile.Image.ColorG.CmdValue;
			profileInfo.Image.ColorB.CmdValue = viewModel.CurProfile.Image.ColorB.CmdValue;
			profileInfo.Gaming.ScreenAssistancePX = viewModel.CurProfile.Gaming.ScreenAssistancePX;
			profileInfo.Gaming.ScreenAssistancePY = viewModel.CurProfile.Gaming.ScreenAssistancePY;
			profileInfo.Gaming.AlarmClockPX = viewModel.CurProfile.Gaming.AlarmClockPX;
			profileInfo.Gaming.AlarmClockPY = viewModel.CurProfile.Gaming.AlarmClockPY;
			profileInfo.Gaming.RefreshRatePX = viewModel.CurProfile.Gaming.RefreshRatePX;
			profileInfo.Gaming.RefreshRatePY = viewModel.CurProfile.Gaming.RefreshRatePY;
			profileInfo.PIPPBP.PIPPX = viewModel.CurProfile.PIPPBP.PIPPX;
			profileInfo.PIPPBP.PIPPY = viewModel.CurProfile.PIPPBP.PIPPY;
			foreach (BaseCmd cmd in viewModel.CurProfile.BuildAllCMD(viewModel.GetCurentModel(), viewModel.GetUARTVersion()))
			{
				IEnumerable<BaseCmd> enumerable = from baseCmd3 in profileInfo.BuildAllCMD(viewModel.GetCurentModel(), viewModel.GetUARTVersion())
					where baseCmd3.CmdType == cmd.CmdType
					select baseCmd3;
				if (enumerable != null && enumerable.Count() != 0)
				{
					enumerable.First().CmdValue = cmd.CmdValue;
					enumerable.First().Enabled = cmd.Enabled;
					enumerable.First().DelayTime = cmd.DelayTime;
				}
			}
			foreach (BaseCmd c in viewModel.CurProfile.GetGlobalSyncItem(viewModel.GetCurentModel()))
			{
				BaseCmd baseCmd = pConvert.GetSourceProfile().GetGlobalSyncItem(viewModel.GetCurentModel()).Find((BaseCmd _c) => _c.CmdType == c.CmdType);
				if (baseCmd != null)
				{
					c.CmdValue = baseCmd.CmdValue;
				}
			}
		}
		else
		{
			profileInfo = viewModel.CreateProfile(PageFactory.ModeType.User, FileName);
			profileInfo.Version = viewModel.CurProfile.Version;
			profileInfo.ModelIndex = viewModel.CurProfile.ModelIndex;
			profileInfo.ModeVersion = viewModel.CurProfile.ModeVersion;
			viewModel.ResetScreenAssistancePos(profileInfo);
			foreach (BaseCmd c2 in profileInfo.GetGlobalSyncItem(viewModel.GetCurentModel()))
			{
				BaseCmd baseCmd2 = pConvert.GetSourceProfile().GetGlobalSyncItem(viewModel.GetCurentModel()).Find((BaseCmd _c) => _c.CmdType == c2.CmdType);
				if (baseCmd2 != null)
				{
					c2.CmdValue = baseCmd2.CmdValue;
				}
			}
		}
		viewModel.SyncFreeSyncStatus(profileInfo);
		profileInfo.LinkApp.Path = FileName;
		string fileName = FileName.Split(new char[1] { Path.DirectorySeparatorChar }).Last().Replace(text, string.Empty);
		Icon icon = null;
		string uRL = string.Empty;
		if (appType == AppType.SteamUrl)
		{
			AppInfo appInfo = viewModel.GetSteamLinkApps().Last();
			if (appInfo != null)
			{
				fileName = appInfo.Name;
				icon = appInfo.GameIcon;
				uRL = appInfo.SteamUrl;
			}
		}
		viewModel.ProfileList.Add(new AIMenuAppInfo
		{
			FileName = fileName,
			Path = FileName,
			Type = appType,
			Icon = icon,
			URL = uRL
		});
		viewModel.SavedProfileList.Add(new AIMenuAppInfo
		{
			FileName = fileName,
			Path = FileName,
			Profile = profileInfo,
			Type = appType,
			Icon = icon,
			URL = uRL
		});
		viewModel.CurProfile = profileInfo;
		int num = viewModel.SavedProfileList.Count - 1;
		if (num < 0)
		{
			num = 0;
		}
		((Selector)AIMenuList).SelectedIndex = num;
		viewModel.SaveProfileList();
		viewModel.ProfileChange(isChange: false);
		return true;
	}

	private void AppLinkDelete_Click(object sender, RoutedEventArgs e)
	{
	}

	private void icon_MouseEnter(object sender, MouseEventArgs e)
	{
		int index = Convert.ToInt32(((FrameworkElement)((sender is Image) ? sender : null)).Tag) - 1;
		viewModel.CurProfile.LinkAppList[index].IsMouseOver = true;
	}

	private void icon_MouseLeave(object sender, MouseEventArgs e)
	{
		int index = Convert.ToInt32(((FrameworkElement)((sender is Image) ? sender : null)).Tag) - 1;
		viewModel.CurProfile.LinkAppList[index].IsMouseOver = false;
	}

	private void CrosshairStartBtn_Click(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked == true)
		{
			viewModel.CurProfile.Gaming.CrosshairEnable.CmdValue = 1;
		}
		else
		{
			viewModel.CurProfile.Gaming.CrosshairEnable.CmdValue = 0;
		}
		viewModel.ProfileChange(viewModel.CurProfile.Gaming.CrosshairEnable.CmdType, viewModel.CurProfile.Gaming.CrosshairEnable.CmdValue);
	}

	private void SwitchCbx_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = Convert.ToInt32(((ToggleButton)obj).IsChecked);
		viewModel.UpdateBehavior((CommandType)type, value);
		viewModel.ProfileChange((CommandType)type, value);
	}

	private void Slider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is Slider) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = (int)((RangeBase)obj).Value;
		viewModel.ProfileChange((CommandType)type, value);
	}

	private void Slider_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is Slider) ? sender : null);
		Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		Convert.ToInt32(((RangeBase)obj).Value);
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
			viewModel.ProfileChange((CommandType)type, value);
		}
	}

	private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object obj = ((sender is ListView) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		viewModel.UpdateBehavior((CommandType)type, selectedIndex);
		viewModel.ProfileChange((CommandType)type, selectedIndex);
	}

	private void AlarmClockLocation_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object obj = ((sender is ListView) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		viewModel.ProfileChange((CommandType)type, selectedIndex);
	}

	private void Location_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object obj = ((sender is ListView) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		viewModel.ProfileChange((CommandType)type, selectedIndex);
	}

	private void RefreshRateLocSwitch_Click(object sender, RoutedEventArgs e)
	{
		int value = Convert.ToInt32(((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked);
		viewModel.ProfileChange(CommandType.FPSCounter, value);
	}

	private void AlarmClockSwitch_Click(object sender, RoutedEventArgs e)
	{
		Convert.ToInt32(((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked);
		viewModel.CheckGameTimerEnabledChange();
	}

	private void GameTimerRbtnList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private void GameTimer_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is ComboBox) ? sender : null)).Tag.ToString());
		viewModel.SetGameTimer(num / 10);
		viewModel.CheckMinizeAlarmClock();
	}

	private void CrosshairVPanel_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (settingStatus != SettingStatus.Running)
		{
			ListView val = (ListView)((sender is ListView) ? sender : null);
			if (viewModel.CurProfile.Gaming.CrosshairEnable.CmdValue == 1)
			{
				viewModel.CurProfile.Gaming.Crosshair.CmdValue = ((Selector)val).SelectedIndex + 1;
			}
		}
	}

	private void Crosshair_Checked(object sender, MouseButtonEventArgs e)
	{
		if (settingStatus != SettingStatus.Running && ((ToggleButton)((sender is RadioButton) ? sender : null)).IsChecked != true)
		{
			viewModel.ProfileChange(viewModel.CurProfile.Gaming.Crosshair.CmdType, viewModel.CurProfile.Gaming.Crosshair.CmdValue);
		}
	}

	private void OptixScopeSwitch_Click(object sender, RoutedEventArgs e)
	{
		viewModel.UpdateBehavior(CommandType.OptixScope, viewModel.CurProfile.Gaming.OptixScope.CmdValue);
		viewModel.ProfileChange(viewModel.CurProfile.Gaming.OptixScope.CmdType, viewModel.CurProfile.Gaming.OptixScope.CmdValue);
	}

	private void OptixScopeSize_SelectionChanged(int index)
	{
	}

	private void OptixScopeRatio_SelectionChanged(int index)
	{
	}

	private void ScreenAssistancePosResetButton_Click(object sender, RoutedEventArgs e)
	{
		viewModel.ResetScreenAssistancePos();
		viewModel.CheckCustomPositionXChange(CommandType.ScreenAssistancePosition);
		viewModel.CheckCustomPositionYChange(CommandType.ScreenAssistancePosition);
	}

	private void PositionXText_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object tag = ((FrameworkElement)((sender is Grid) ? sender : null)).Tag;
		TextBox val = (TextBox)((tag is TextBox) ? tag : null);
		val.Text = viewModel.GetFunctionPosX((CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
		((UIElement)val).Visibility = (Visibility)0;
		((UIElement)val).Focus();
		((TextBoxBase)val).SelectAll();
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
		else if (viewModel != null)
		{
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
		viewModel.CheckCustomPositionXChange((CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
	}

	private void PositionXTbox_LostFocus(object sender, RoutedEventArgs e)
	{
		((UIElement)((sender is TextBox) ? sender : null)).Visibility = (Visibility)2;
	}

	private void PositionYText_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object tag = ((FrameworkElement)((sender is Grid) ? sender : null)).Tag;
		TextBox val = (TextBox)((tag is TextBox) ? tag : null);
		val.Text = viewModel.GetFunctionPosY((CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
		((UIElement)val).Visibility = (Visibility)0;
		((UIElement)val).Focus();
		((TextBoxBase)val).SelectAll();
	}

	private void TextBoxY_TextChanged(object sender, TextChangedEventArgs e)
	{
		TextBox val = (TextBox)((sender is TextBox) ? sender : null);
		Console.WriteLine("TextBox:" + val.Text);
		if (val.Text.Any((char c) => !char.IsDigit(c)) || val.Text.Length == 0 || Convert.ToInt32(val.Text) < 0)
		{
			val.Text = "0";
		}
		else if (viewModel != null)
		{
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
		viewModel.CheckCustomPositionYChange((CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
	}

	private void PositionYTbox_LostFocus(object sender, RoutedEventArgs e)
	{
		((UIElement)((sender is TextBox) ? sender : null)).Visibility = (Visibility)2;
	}

	private void SavePositionX_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object tag = ((FrameworkElement)((sender is Button) ? sender : null)).Tag;
		TextBox val = (TextBox)((tag is TextBox) ? tag : null);
		CommandType type = (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag);
		viewModel.SavePositionX(Convert.ToInt32(val.Text), type);
		viewModel.CheckCustomPositionXChange(type);
	}

	private void SavePositionY_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object tag = ((FrameworkElement)((sender is Button) ? sender : null)).Tag;
		TextBox val = (TextBox)((tag is TextBox) ? tag : null);
		CommandType type = (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag);
		viewModel.SavePositionY(Convert.ToInt32(val.Text), type);
		viewModel.CheckCustomPositionYChange(type);
	}

	private void RepeatButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		RepeatButton val = (RepeatButton)((sender is RepeatButton) ? sender : null);
		if (posValueChanged)
		{
			CommandType commandType = (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag);
			if (commandType != CommandType.ScreenAssistancePosition)
			{
				_ = 86;
			}
			posValueChanged = false;
		}
	}

	private void IncreaseYRepeatButton_Click(object sender, RoutedEventArgs e)
	{
		RepeatButton val = (RepeatButton)((sender is RepeatButton) ? sender : null);
		viewModel.OnSetIconPosY(1, (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
		posValueChanged = true;
		viewModel.CheckCustomPositionYChange((CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
	}

	private void DecreaseYRepeatButton_Click(object sender, RoutedEventArgs e)
	{
		RepeatButton val = (RepeatButton)((sender is RepeatButton) ? sender : null);
		viewModel.OnSetIconPosY(-1, (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
		posValueChanged = true;
		viewModel.CheckCustomPositionYChange((CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
	}

	private void IncreaseXRepeatButton_Click(object sender, RoutedEventArgs e)
	{
		RepeatButton val = (RepeatButton)((sender is RepeatButton) ? sender : null);
		viewModel.OnSetIconPosX(1, (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
		posValueChanged = true;
		viewModel.CheckCustomPositionXChange((CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
	}

	private void DecreaseXRepeatButton_Click(object sender, RoutedEventArgs e)
	{
		RepeatButton val = (RepeatButton)((sender is RepeatButton) ? sender : null);
		viewModel.OnSetIconPosX(-1, (CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
		posValueChanged = true;
		viewModel.CheckCustomPositionXChange((CommandType)Convert.ToInt32(((FrameworkElement)val).Tag));
	}

	private void Color_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (viewModel.CheckColorValueChanged((int)((RangeBase)ColorR).Value, (int)((RangeBase)ColorG).Value, (int)((RangeBase)ColorB).Value))
		{
			viewModel.SetColorValue((int)((RangeBase)ColorR).Value, (int)((RangeBase)ColorG).Value, (int)((RangeBase)ColorB).Value);
			viewModel.ProfileChange(viewModel.CurProfile.Image.ColorAll.CmdType, viewModel.CurProfile.Image.ColorAll.CmdValue);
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
			viewModel.SetColorValue((int)((RangeBase)ColorR).Value, (int)((RangeBase)ColorG).Value, (int)((RangeBase)ColorB).Value);
			viewModel.ProfileChange(viewModel.CurProfile.Image.ColorAll.CmdType, viewModel.CurProfile.Image.ColorAll.CmdValue);
		}
	}

	private void PositionX_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		CommandType type = (CommandType)Convert.ToInt32(((FrameworkElement)((sender is Slider) ? sender : null)).Tag);
		viewModel.CheckCustomPositionXChange(type);
	}

	private void PositionY_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		CommandType type = (CommandType)Convert.ToInt32(((FrameworkElement)((sender is Slider) ? sender : null)).Tag);
		viewModel.CheckCustomPositionYChange(type);
	}

	private void StartGameTimer_Click(object sender, RoutedEventArgs e)
	{
	}

	private void Cob_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		Convert.ToInt32(((Selector)obj).SelectedIndex);
	}

	private void ColorTemperatureCob_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		int num = 0;
		num = selectedIndex switch
		{
			0 => 1, 
			1 => 0, 
			_ => selectedIndex, 
		};
		if (colorCBValue != num)
		{
			viewModel.CurProfile.Image.ColorTemperauter.CmdValue = num;
			viewModel.ProfileChange(viewModel.CurProfile.Image.ColorTemperauter.CmdType, viewModel.CurProfile.Image.ColorTemperauter.CmdValue);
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
		viewModel.CurProfile.Image.ColorTemperauter.CmdValue = num;
	}

	private void AlarmClockSelection(object sender, RoutedEventArgs e)
	{
		int gameTimerSelectedIndex = (preSelectAlarmClockIndex = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag));
		viewModel.CurProfile.Gaming.GameTimerSelectedIndex = gameTimerSelectedIndex;
		viewModel.CheckGameTimerSelectedChange();
	}

	private void RadioButton_Click(object sender, RoutedEventArgs e)
	{
	}

	private void PosXTbox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
	}

	private void ScreenSizeBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void PIPPBPCbx_Checked(object sender, RoutedEventArgs e)
	{
		if (viewModel.CurProfile.PIPPBP.PIPEnabled && !viewModel.CurProfile.PIPPBP.PBPEnabled)
		{
			viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue = 1;
		}
		else
		{
			viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue = 2;
		}
		viewModel.UpdateBehavior(viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdType, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
	}

	private void PIPPBPCbx_Unchecked(object sender, RoutedEventArgs e)
	{
		viewModel.UpdateBehavior(viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdType, 0);
	}

	private void AudioSwitchBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void DisplaySwitchBtn_Click(object sender, RoutedEventArgs e)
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

	private void ChangeProfile()
	{
		new CMDs();
	}

	private void RemoteChangeProfile()
	{
		new CMDs();
	}

	private void ChangeValue(int type, int value)
	{
	}

	private void OnProfileChanged()
	{
		if (this.OnChangeProfile != null)
		{
			this.OnChangeProfile(null, null);
		}
	}

	private void AdaptiveSyncBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.UpdateBehavior(CommandType.AdaptiveSync, viewModel.CurProfile.Gaming.AdaptiveSync.CmdValue);
		viewModel.ProfileChange(CommandType.AdaptiveSync, viewModel.CurProfile.Gaming.AdaptiveSync.CmdValue);
	}

	private void PIPPBPCbx_Click(object sender, RoutedEventArgs e)
	{
		viewModel.ProfileChange(CommandType.PIPPBPOff, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
	}

	private void DelProfileButton_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)AddAPPPanel).Visibility = (Visibility)2;
		((UIElement)EditAPPPanel).Visibility = (Visibility)0;
		((UIElement)AIMenuList).Visibility = (Visibility)2;
		((UIElement)AIMenuDelectList).Visibility = (Visibility)0;
	}

	private void ExportProfileButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		SaveFileDialog val = new SaveFileDialog
		{
			Filter = "Text file|*.txt"
		};
		((FileDialog)val).FileOk += saveFileDialog_FileOk;
		((CommonDialog)val).ShowDialog();
	}

	private void saveFileDialog_FileOk(object sender, CancelEventArgs e)
	{
		SaveFileDialog val = (SaveFileDialog)((sender is SaveFileDialog) ? sender : null);
		viewModel.ExportProfile(((FileDialog)val).FileName);
	}

	private void KVMCob_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private void DPOverClockingCbx_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = Convert.ToInt32(((ToggleButton)obj).IsChecked);
		viewModel.UpdateBehavior((CommandType)type, value);
		viewModel.ProfileChange((CommandType)type, value);
	}

	private void PIPRbtn_Click(object sender, RoutedEventArgs e)
	{
		Convert.ToInt32(((FrameworkElement)((sender is CheckBox) ? sender : null)).Tag.ToString());
	}

	private void PBPRbtn_Click(object sender, RoutedEventArgs e)
	{
		Convert.ToInt32(((FrameworkElement)((sender is CheckBox) ? sender : null)).Tag.ToString());
	}

	private void PIPSourceCombobox_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		if (tempPIPSourceCBXValue != selectedIndex)
		{
			Console.WriteLine("ComboBox_SelectionChanged:" + type);
			viewModel.ProfileChange((CommandType)type, selectedIndex);
		}
	}

	private void PIPSourceCombobox_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		tempPIPSourceCBXValue = ((Selector)val).SelectedIndex;
	}

	private void PIPPBPSourceCbx_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		viewModel.ProfileChange((CommandType)type, selectedIndex);
	}

	private void PIPSizeCombobox_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		if (tempPIPSizeCBXValue != selectedIndex)
		{
			Console.WriteLine("ComboBox_SelectionChanged:" + type);
			viewModel.ProfileChange((CommandType)type, selectedIndex);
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
		object obj = ((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		viewModel.ProfileChange((CommandType)type, selectedIndex);
	}

	private void PIPLocCombobox_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		if (tempPIPLocCBXValue != selectedIndex)
		{
			Console.WriteLine("ComboBox_SelectionChanged:" + type);
			viewModel.ProfileChange((CommandType)type, selectedIndex);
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
		object obj = ((sender is ComboBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		_ = ((Selector)obj).SelectedIndex;
	}

	private void PBPModeCombobox_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		if (tempPBPModeCBXValue != selectedIndex)
		{
			Console.WriteLine("ComboBox_SelectionChanged:" + type);
			viewModel.ProfileChange((CommandType)type, selectedIndex);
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
		object obj = ((sender is ComboBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		_ = ((Selector)obj).SelectedIndex;
	}

	private void PIPRbtn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (this.OnCheckMonitor != null)
		{
			Console.WriteLine("OnCheck Disable");
			this.OnCheckMonitor(null, null);
		}
		viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue = 1;
		viewModel.UpdateBehavior(viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdType, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
		viewModel.ProfileChange(viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdType, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
	}

	private void PBPRbtn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is RadioButton) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag);
		if (((ToggleButton)obj).IsChecked == false)
		{
			if (num != 0)
			{
				viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue = num;
			}
			else
			{
				viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue = 0;
			}
			viewModel.UpdateBehavior(viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdType, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			viewModel.ProfileChange(viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdType, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
		}
	}

	private void Popup_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		((RoutedEventArgs)e).Handled = true;
	}

	private void HDRRefreshBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void OptixScopeRadioButton_Click(object sender, MouseButtonEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		if (((ToggleButton)val).IsChecked != true)
		{
			Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
			((ContentControl)val).Content.ToString();
			viewModel.ProfileChange(viewModel.CurProfile.Gaming.OptixScopeRatio.CmdType, viewModel.CurProfile.Gaming.OptixScopeRatio.CmdValue);
		}
	}

	private void SyncCrosshairStatus()
	{
	}

	private void TypeCPDChargeCbx_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = Convert.ToInt32(((ToggleButton)obj).IsChecked);
		viewModel.UpdateBehavior((CommandType)type, value);
		viewModel.ProfileChange((CommandType)type, value);
	}

	private void PanelProtectShortTimeBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void PanelProtectLongTimeBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void StaticScreenDetectionSwitch_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is CheckBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)obj).Tag);
		_ = ((ToggleButton)obj).IsChecked == true;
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
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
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
		Console.WriteLine("KVMComboBox_SelectionChanged:" + Convert.ToInt32(((FrameworkElement)((sender is ComboBox) ? sender : null)).Tag.ToString()));
	}

	private void KVMCombobox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		Convert.ToInt32(((FrameworkElement)((sender is ComboBox) ? sender : null)).Tag.ToString());
	}

	private void KVMSettingRbtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			Convert.ToInt32(((FrameworkElement)((sender is CheckBox) ? sender : null)).Tag);
		}
		catch
		{
		}
	}

	private void CbMultiLogoDetection_Click(object sender, RoutedEventArgs e)
	{
		Convert.ToInt32(((FrameworkElement)((sender is CheckBox) ? sender : null)).Tag);
	}

	private void CbTaskbarDetection_Click(object sender, RoutedEventArgs e)
	{
		Convert.ToInt32(((FrameworkElement)((sender is CheckBox) ? sender : null)).Tag);
	}

	private void CbBoundaryDetection_Click(object sender, RoutedEventArgs e)
	{
		Convert.ToInt32(((FrameworkElement)((sender is CheckBox) ? sender : null)).Tag);
	}

	private void PBPModeCustomizeBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)PBPModeCustomizeBtnsPanel).Visibility = (Visibility)0;
		((UIElement)PBPModeCustomizeBtn).IsEnabled = false;
		pbpmodecustomizeLastDisplayTime = DateTime.Now;
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 1;
	}

	private void PBPModeCustomizePopup_Closed(object sender, EventArgs e)
	{
	}

	private void PBPModeCustomizeLeftBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 2;
	}

	private void PBPModeCustomizeRightBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.CurProfile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 3;
	}

	private void PBPModeCustomizeApplyBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)PBPModeCustomizeBtn).IsEnabled = true;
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
		case MonitorFactory.ModelType.MPG274URDFWE16M:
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
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
			break;
		}
	}

	private void PBPModeCustomizePopup_Opened(object sender, EventArgs e)
	{
	}

	private void PBPModeCustomizeBtnsPanel_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		_ = ((UIElement)PBPModeCustomizeBtnsPanel).Visibility;
	}

	private void Combobox_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		if (tempCBXvalue != selectedIndex)
		{
			viewModel.UpdateBehavior((CommandType)type, selectedIndex);
			viewModel.ProfileChange((CommandType)type, selectedIndex);
		}
	}

	private void Combobox_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		tempCBXvalue = ((Selector)val).SelectedIndex;
	}

	private void DSCCbx_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = Convert.ToInt32(((ToggleButton)obj).IsChecked);
		viewModel.UpdateBehavior((CommandType)type, value);
		viewModel.ProfileChange((CommandType)type, value);
	}

	private void RadioButton_Click_1(object sender, RoutedEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		foreach (AIMenuAppInfo savedProfile in viewModel.SavedProfileList)
		{
			if (savedProfile.FileName.Equals(((ContentControl)val).Content))
			{
				viewModel.CurProfile = savedProfile.Profile;
			}
		}
	}

	private void SaveProfile_Click(object sender, RoutedEventArgs e)
	{
		viewModel.SaveProfileList();
		viewModel.ProfileChange(isChange: false);
	}

	private void RadioButton_Checked(object sender, RoutedEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		string value = string.Empty;
		try
		{
			value = ((AIMenuAppInfo)((ContentControl)val).Content).Path;
		}
		catch
		{
		}
		viewModel.SyncLocalProfile();
		foreach (AIMenuAppInfo savedProfile in viewModel.SavedProfileList)
		{
			if (savedProfile.Path.Equals(value))
			{
				viewModel.CurProfile = savedProfile.Profile;
				viewModel.LinkAppName = savedProfile.FileName;
			}
		}
		UpdateUI_ChangeProfile();
		viewModel.SyncFreeSyncStatus(viewModel.CurProfile);
		UpdateModeRbtn((int)viewModel.CurProfile.Type);
		if (!((UIElement)ImportBtn).IsEnabled || !((UIElement)ExportBtn).IsEnabled)
		{
			((UIElement)ImportBtn).IsEnabled = true;
			((UIElement)ExportBtn).IsEnabled = true;
		}
		viewModel.GetAlarmClockInfo();
		viewModel.ProfileChange(isChange: false);
	}

	private void ScrollMenuLeft_Click(object sender, RoutedEventArgs e)
	{
	}

	private void ScrollMenuRight_Click(object sender, RoutedEventArgs e)
	{
	}

	private void AIMenuMode_Checked(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is RadioButton) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		((FrameworkElement)obj).BringIntoView();
		viewModel.CurProfile.Type = (PageFactory.ModeType)num;
		viewModel.CurProfile.CurMode.CmdValue = ConvertFactory.GetInstance().ConvertModeTypeToModeIndex(viewModel.CurProfile.Type, viewModel.GetUARTVersion());
		viewModel.LoadModeDefaultTemplate((PageFactory.ModeType)num);
		viewModel.UpdateBehavior(CommandType.CurMode, viewModel.CurProfile.CurMode.CmdValue);
		viewModel.ProfileChange(CommandType.CurMode, viewModel.CurProfile.CurMode.CmdValue);
	}

	private void ScreenSizeCob_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		Console.WriteLine("ScreenSize:" + viewModel.CurProfile.Image.ScreenSize.CmdValue);
		viewModel.UpdateBehavior(CommandType.ScreenSize, viewModel.CurProfile.Image.ScreenSize.CmdValue);
		viewModel.ProfileChange(CommandType.ScreenSize, viewModel.CurProfile.Image.ScreenSize.CmdValue);
	}

	private void AspectRatioCob_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		Console.WriteLine("AspectRatio:" + viewModel.CurProfile.Image.AspectRatio.CmdValue);
		viewModel.UpdateBehavior(CommandType.AspectRatio, viewModel.CurProfile.Image.AspectRatio.CmdValue);
		viewModel.ProfileChange(CommandType.AspectRatio, viewModel.CurProfile.Image.AspectRatio.CmdValue);
	}

	private void AddBtn_Drop(object sender, DragEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			MessageBox.Show(((string[])e.Data.GetData(DataFormats.FileDrop))[0]);
		}
		catch
		{
			MessageBox.Show("Fail");
		}
	}

	private void CancelEdit_Click(object sender, RoutedEventArgs e)
	{
		CancelDeleteAIMenuProfile();
	}

	private void CancelDeleteAIMenuProfile()
	{
		((UIElement)AddAPPPanel).Visibility = (Visibility)0;
		((UIElement)EditAPPPanel).Visibility = (Visibility)2;
		((UIElement)AIMenuList).Visibility = (Visibility)0;
		((UIElement)AIMenuDelectList).Visibility = (Visibility)2;
		viewModel.ProfileList.Clear();
		foreach (AIMenuAppInfo savedProfile in viewModel.SavedProfileList)
		{
			viewModel.ProfileList.Add(new AIMenuAppInfo
			{
				FileName = savedProfile.FileName,
				Icon = savedProfile.Icon,
				Path = savedProfile.Path,
				Type = savedProfile.Type,
				URL = savedProfile.URL
			});
		}
		preDelList.Clear();
	}

	private void OKEdit_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnShowDeleteProfilePanel != null)
		{
			this.OnShowDeleteProfilePanel(null, null);
		}
	}

	public void DeleteProfile()
	{
		((UIElement)AddAPPPanel).Visibility = (Visibility)0;
		((UIElement)EditAPPPanel).Visibility = (Visibility)2;
		((UIElement)AIMenuList).Visibility = (Visibility)0;
		((UIElement)AIMenuDelectList).Visibility = (Visibility)2;
		foreach (string p in preDelList)
		{
			AIMenuAppInfo aIMenuAppInfo = viewModel.SavedProfileList.First((AIMenuAppInfo x) => x.Path.Equals(p));
			viewModel.RemoveSteamApp(aIMenuAppInfo.FileName);
			viewModel.SavedProfileList.Remove(aIMenuAppInfo);
		}
		if (viewModel.SavedProfileList.Count > 0)
		{
			((Selector)AIMenuList).SelectedIndex = 0;
		}
		else
		{
			viewModel.LinkAppName = string.Empty;
			viewModel.LoadModeTemplate(PageFactory.ModeType.User);
			viewModel.CurProfile.CurMode.CmdValue = ConvertFactory.GetInstance().ConvertModeTypeToModeIndex(viewModel.CurProfile.Type, viewModel.GetUARTVersion());
			viewModel.UpdateBehavior(CommandType.HDR, 0);
			viewModel.UpdateBehavior(CommandType.CurMode, viewModel.CurProfile.CurMode.CmdValue);
			if (((UIElement)ImportBtn).IsEnabled || ((UIElement)ExportBtn).IsEnabled)
			{
				((UIElement)ImportBtn).IsEnabled = false;
				((UIElement)ExportBtn).IsEnabled = false;
			}
		}
		viewModel.SaveProfileList();
		preDelList.Clear();
		viewModel.CheckSaveProfleCount();
	}

	public void CancelDeleteProfile()
	{
		CancelDeleteAIMenuProfile();
	}

	private void DelBtn_Click(object sender, RoutedEventArgs e)
	{
		Button btn = (Button)((sender is Button) ? sender : null);
		preDelList.Add((string)((FrameworkElement)btn).Tag);
		AIMenuAppInfo item = viewModel.ProfileList.First((AIMenuAppInfo f) => f.Path.Equals((string)((FrameworkElement)btn).Tag));
		viewModel.ProfileList.Remove(item);
	}

	private void PBPX4_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		switch (num)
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
		viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue = num;
		viewModel.UpdateBehavior(CommandType.PIPPBPOff, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
		viewModel.ProfileChange(CommandType.PIPPBPOff, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
	}

	private void List_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ListView val = (ListView)((sender is ListView) ? sender : null);
		listType = Convert.ToInt32(((FrameworkElement)val).Tag);
		listValue = ((Selector)val).SelectedIndex;
	}

	private void List_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		ListView val = (ListView)((sender is ListView) ? sender : null);
		if (listType == Convert.ToInt32(((FrameworkElement)val).Tag) && ((Selector)val).SelectedIndex != listValue)
		{
			viewModel.ProfileChange((CommandType)Convert.ToInt32(((FrameworkElement)val).Tag), ((Selector)val).SelectedIndex);
		}
	}

	private void TimeValue_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		timeType = Convert.ToInt32(((FrameworkElement)val).Tag);
		timeValue = ((Selector)val).SelectedIndex;
	}

	private void TimeValue_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		if (timeType == Convert.ToInt32(val) && timeValue != ((Selector)val).SelectedIndex)
		{
			viewModel.CheckGameTimeChange(Convert.ToInt32(val));
		}
	}

	private void ImportProfileButton_Click(object sender, RoutedEventArgs e)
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
		OpenFileDialog val = (OpenFileDialog)((sender is OpenFileDialog) ? sender : null);
		ProfileInfo existProfile;
		switch (viewModel.CheckImportFile(((FileDialog)val).FileName, out existProfile))
		{
		case AIMenuViewModel.ImportFileStatus.Exist:
			if (this.OnShowOverridePanel != null)
			{
				this.OnShowOverridePanel(existProfile, null);
			}
			break;
		case AIMenuViewModel.ImportFileStatus.NotExist:
		{
			int num = viewModel.SavedProfileList.Count - 1;
			if (num < 0)
			{
				num = 0;
			}
			((Selector)AIMenuList).SelectedIndex = num;
			viewModel.SaveProfileList();
			break;
		}
		case AIMenuViewModel.ImportFileStatus.NotProfile:
			if (this.OnShowImportWrongFile != null)
			{
				this.OnShowImportWrongFile(null, null);
			}
			break;
		}
	}

	private void Crosshair_Checked(object sender, RoutedEventArgs e)
	{
		if (settingStatus != SettingStatus.Running)
		{
			viewModel.ProfileChange(viewModel.CurProfile.Gaming.Crosshair.CmdType, viewModel.CurProfile.Gaming.Crosshair.CmdValue);
		}
	}

	private void ColorSettings_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		Convert.ToInt32(((FrameworkElement)((sender is Slider) ? sender : null)).Tag);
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
			viewModel.SetColorSettingsValue((CommandType)num);
		}
	}

	private void InitListViewDragAdorner(Grid selectedItem)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		VisualBrush val = new VisualBrush();
		val.Visual = (Visual)(object)selectedItem;
		((UIElement)adornerGrid).Opacity = 0.7;
		((FrameworkElement)adornerGrid).Height = ((FrameworkElement)selectedItem).ActualHeight;
		((FrameworkElement)adornerGrid).Width = ((FrameworkElement)selectedItem).ActualWidth;
		((Shape)adornerGrid).Fill = (Brush)(object)val;
	}

	private void ItemPanel_MouseDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (viewModel.ChangePosition)
		{
			isDrag = true;
			selectedItem = (Grid)((sender is Grid) ? sender : null);
			mouseDownPoint = ((MouseEventArgs)e).GetPosition((IInputElement)(object)this);
			InitListViewDragAdorner(selectedItem);
			new VisualBrush((Visual)(object)adornerGrid);
			dragAdorner = new DragAdorner((UIElement)(object)MainView, (FrameworkElement)(object)selectedItem);
			layer = AdornerLayer.GetAdornerLayer((Visual)(object)MainView);
			layer.Add((Adorner)(object)dragAdorner);
			dragAdorner.SetOffsets(((Point)(ref mouseDownPoint)).X, ((Point)(ref mouseDownPoint)).Y - 53.0);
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
				Convert.ToInt32(((FrameworkElement)selectedItem).Tag);
				Convert.ToInt32(((FrameworkElement)val).Tag);
				RemoveEvent();
				int num = ((CollectionView)((ItemsControl)MainView).Items).IndexOf((object)val);
				((ItemsControl)MainView).Items.Remove((object)selectedItem);
				((ItemsControl)MainView).Items.Insert(num, (object)selectedItem);
				AddEvent();
			}
		}
		if (dragAdorner != null)
		{
			((UIElement)dragAdorner).Visibility = (Visibility)2;
		}
		layer = null;
		dragAdorner = null;
		selectedItem = null;
		isDrag = false;
	}

	private void ItemPanel_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		if (!viewModel.ChangePosition)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)(object)this);
		if (dragAdorner != null)
		{
			dragAdorner.SetOffsets(((Point)(ref position)).X, ((Point)(ref position)).Y - 53.0);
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

	private static DependencyObject GetScrollViewer(DependencyObject o)
	{
		if (o is ScrollViewer)
		{
			return o;
		}
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(o); i++)
		{
			DependencyObject scrollViewer = GetScrollViewer(VisualTreeHelper.GetChild(o, i));
			if (scrollViewer != null)
			{
				return scrollViewer;
			}
		}
		return null;
	}

	private void AppListLeftBtn_Click(object sender, RoutedEventArgs e)
	{
		DependencyObject scrollViewer = GetScrollViewer((DependencyObject)(object)AIMenuList);
		ScrollViewer val = (ScrollViewer)(object)((scrollViewer is ScrollViewer) ? scrollViewer : null);
		if (val != null)
		{
			val.ScrollToHorizontalOffset(val.HorizontalOffset - 3.0);
		}
		DependencyObject scrollViewer2 = GetScrollViewer((DependencyObject)(object)AIMenuDelectList);
		ScrollViewer val2 = (ScrollViewer)(object)((scrollViewer2 is ScrollViewer) ? scrollViewer2 : null);
		if (val2 != null)
		{
			val2.ScrollToHorizontalOffset(val2.HorizontalOffset - 3.0);
		}
	}

	private void AppListRightBtn_Click(object sender, RoutedEventArgs e)
	{
		DependencyObject scrollViewer = GetScrollViewer((DependencyObject)(object)AIMenuList);
		ScrollViewer val = (ScrollViewer)(object)((scrollViewer is ScrollViewer) ? scrollViewer : null);
		if (val != null)
		{
			val.ScrollToHorizontalOffset(val.HorizontalOffset + 3.0);
		}
		DependencyObject scrollViewer2 = GetScrollViewer((DependencyObject)(object)AIMenuDelectList);
		ScrollViewer val2 = (ScrollViewer)(object)((scrollViewer2 is ScrollViewer) ? scrollViewer2 : null);
		if (val2 != null)
		{
			val2.ScrollToHorizontalOffset(val2.HorizontalOffset + 3.0);
		}
	}

	public void ImportOverrideProfile(ProfileInfo info)
	{
		viewModel.OverrideProfile(info);
		IEnumerable<AIMenuAppInfo> enumerable = viewModel.SavedProfileList.Where((AIMenuAppInfo f) => f.Path.Equals(info.FileName));
		int selectedIndex = 0;
		if (enumerable != null && enumerable.Count() > 0)
		{
			selectedIndex = viewModel.SavedProfileList.IndexOf(enumerable.First());
		}
		((Selector)AIMenuList).SelectedIndex = selectedIndex;
		viewModel.SaveProfileList();
	}

	private void ClockMin_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		clockMinID = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		clockMinValue = ((Selector)val).SelectedIndex;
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
			viewModel.SetGameTimer(clockMinID);
			viewModel.ProfileChange(isChange: true);
		}
	}

	private void ClockSec_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		clockSecID = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		clockSecValue = ((Selector)val).SelectedIndex;
	}

	private void PIPPBPRadio_Checked(object sender, RoutedEventArgs e)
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
		viewModel.UpdateBehavior(CommandType.PIPPBPOff, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
		viewModel.ProfileChange(CommandType.PIPPBPOff, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
	}

	private void RadioButton_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is RadioButton) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		string text = (string)((ContentControl)obj).Content;
		int cmdValue = 0;
		if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.LeftTop)))
		{
			cmdValue = 0;
		}
		else if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.RightTop)))
		{
			cmdValue = 1;
		}
		else if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.LeftBottom)))
		{
			cmdValue = 2;
		}
		else if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.RightBottom)))
		{
			cmdValue = 3;
		}
		else if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)))
		{
			cmdValue = 4;
		}
		switch ((CommandType)num)
		{
		case CommandType.FPSCounterLoc:
			viewModel.CurProfile.Gaming.FPSCounterLoc.CmdValue = cmdValue;
			viewModel.ProfileChange(CommandType.FPSCounterLoc, viewModel.CurProfile.Gaming.FPSCounterLoc.CmdValue);
			break;
		case CommandType.GameTimerCounterLoc:
			viewModel.CurProfile.Gaming.GameTimerCounterLoc.CmdValue = cmdValue;
			viewModel.ProfileChange(CommandType.GameTimerCounterLoc, viewModel.CurProfile.Gaming.GameTimerCounterLoc.CmdValue);
			break;
		}
	}

	private void DualModeRadioButton_Click(object sender, MouseButtonEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		if (((ToggleButton)val).IsChecked != true)
		{
			int value = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
			((ContentControl)val).Content.ToString();
			viewModel.UpdateBehavior(CommandType.AIDualMode, value);
			viewModel.ProfileChange(CommandType.AIDualMode, value);
		}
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
		if (tempModeIndex != selectedIndex)
		{
			viewModel.CurProfile.Type = modeType;
			viewModel.CurProfile.CurMode.CmdValue = ConvertFactory.GetInstance().ConvertModeTypeToModeIndex(viewModel.CurProfile.Type, viewModel.GetUARTVersion());
			viewModel.LoadModeDefaultTemplate(modeType);
			viewModel.SyncFreeSyncStatus(viewModel.CurProfile);
			viewModel.ProfileChange(CommandType.CurMode, viewModel.CurProfile.CurMode.CmdValue);
		}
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
			viewModel.SetGameTimer(clockSecID);
			viewModel.ProfileChange(isChange: true);
		}
	}

	private void ToggleButton_Click(object sender, RoutedEventArgs e)
	{
		bool value = ((ToggleButton)((sender is ToggleButton) ? sender : null)).IsChecked.Value;
		AINTB.IsChecked = value;
		GFTB.IsChecked = value;
		ImageTB.IsChecked = value;
		PIPTB.IsChecked = value;
		FPSTB.IsChecked = value;
		GTTB.IsChecked = value;
		SSTB.IsChecked = value;
	}

	private void ItemToggleBtn_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is ToggleButton) ? sender : null);
		Convert.ToInt32(((FrameworkElement)obj).Tag);
		_ = ((ToggleButton)obj).IsChecked.Value;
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

	private void SmartCrosshairPanel_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)((sender is Grid) ? sender : null)).ActualWidth == AINColumn1.ActualWidth && !viewModel.AINWarp)
		{
			viewModel.AINWarp = true;
			ainWarpWidth = ((FrameworkElement)AINContext).ActualWidth;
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
	}

	private void AINContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (ainWarpWidth < ((FrameworkElement)AINContext).ActualWidth && viewModel.AINWarp)
		{
			viewModel.AINWarp = false;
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
	}

	private void GFFunctions_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)GFFunctions).ActualWidth == GFColumn.ActualWidth && !viewModel.GFWarp)
		{
			viewModel.GFWarp = true;
			gfWarpWidth = ((FrameworkElement)GFContext).ActualWidth;
			Grid.SetRow((UIElement)(object)OptixScopePanel, 0);
			Grid.SetRowSpan((UIElement)(object)OptixScopePanel, 1);
			Grid.SetRow((UIElement)(object)GFFunctions, 1);
			Grid.SetRowSpan((UIElement)(object)GFFunctions, 1);
			Grid.SetColumn((UIElement)(object)OptixScopePanel, 0);
			Grid.SetColumnSpan((UIElement)(object)OptixScopePanel, 2);
			Grid.SetColumn((UIElement)(object)GFFunctions, 0);
			Grid.SetColumnSpan((UIElement)(object)GFFunctions, 2);
		}
	}

	private void GFContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (gfWarpWidth + 20.0 < ((FrameworkElement)GFContext).ActualWidth && viewModel.GFWarp)
		{
			viewModel.GFWarp = false;
			Grid.SetColumn((UIElement)(object)OptixScopePanel, 0);
			Grid.SetColumnSpan((UIElement)(object)OptixScopePanel, 1);
			Grid.SetColumn((UIElement)(object)GFFunctions, 1);
			Grid.SetColumnSpan((UIElement)(object)GFFunctions, 1);
			Grid.SetRow((UIElement)(object)OptixScopePanel, 0);
			Grid.SetRowSpan((UIElement)(object)OptixScopePanel, 2);
			Grid.SetRow((UIElement)(object)GFFunctions, 0);
			Grid.SetRowSpan((UIElement)(object)GFFunctions, 2);
		}
	}

	private void NonAppBtn_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnShowAddAppPanel != null)
		{
			this.OnShowAddAppPanel(null, null);
		}
	}

	private void PBPX4_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		object obj = ((sender is RadioButton) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)obj).Tag);
		if (((ToggleButton)obj).IsChecked == false)
		{
			if (num != 0)
			{
				viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue = num;
			}
			else
			{
				viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue = 0;
			}
			viewModel.UpdateBehavior(viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdType, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
			viewModel.ProfileChange(viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdType, viewModel.CurProfile.PIPPBP.PIPPBPOff.CmdValue);
		}
	}

	private void SmartCrosshairColorList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		viewModel.ProfileChange(viewModel.CurProfile.Gaming.SmartCrosshairColor.CmdType, viewModel.CurProfile.Gaming.SmartCrosshairColor.CmdValue);
	}

	private void ScopeSizeList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		viewModel.ProfileChange(viewModel.CurProfile.Gaming.OptixScopeSize.CmdType, viewModel.CurProfile.Gaming.OptixScopeSize.CmdValue);
	}

	private void ScopeRatioList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		viewModel.ProfileChange(viewModel.CurProfile.Gaming.OptixScopeRatio.CmdType, viewModel.CurProfile.Gaming.OptixScopeRatio.CmdValue);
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

	private void PXPContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)PXPContext).ActualWidth >= 520.0 && viewModel.PXPWarp)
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
		if (((FrameworkElement)PXPContext).ActualWidth < 520.0 && !viewModel.PXPWarp)
		{
			viewModel.PXPWarp = true;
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

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/tabpage/control/aimenu/syncpagecontrol_gi.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Expected O, but got Unknown
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Expected O, but got Unknown
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Expected O, but got Unknown
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Expected O, but got Unknown
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Expected O, but got Unknown
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Expected O, but got Unknown
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Expected O, but got Unknown
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Expected O, but got Unknown
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Expected O, but got Unknown
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Expected O, but got Unknown
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Expected O, but got Unknown
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Expected O, but got Unknown
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Expected O, but got Unknown
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Expected O, but got Unknown
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Expected O, but got Unknown
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Expected O, but got Unknown
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Expected O, but got Unknown
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Expected O, but got Unknown
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Expected O, but got Unknown
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Expected O, but got Unknown
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Expected O, but got Unknown
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Expected O, but got Unknown
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Expected O, but got Unknown
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Expected O, but got Unknown
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Expected O, but got Unknown
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Expected O, but got Unknown
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Expected O, but got Unknown
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Expected O, but got Unknown
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Expected O, but got Unknown
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Expected O, but got Unknown
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Expected O, but got Unknown
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Expected O, but got Unknown
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Expected O, but got Unknown
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Expected O, but got Unknown
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Expected O, but got Unknown
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Expected O, but got Unknown
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Expected O, but got Unknown
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_0793: Expected O, but got Unknown
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Expected O, but got Unknown
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Expected O, but got Unknown
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Expected O, but got Unknown
		//IL_07c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Expected O, but got Unknown
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e8: Expected O, but got Unknown
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f5: Expected O, but got Unknown
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Expected O, but got Unknown
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Expected O, but got Unknown
		//IL_081c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Expected O, but got Unknown
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Expected O, but got Unknown
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Expected O, but got Unknown
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_0861: Expected O, but got Unknown
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_086e: Expected O, but got Unknown
		//IL_0871: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Expected O, but got Unknown
		//IL_087e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Expected O, but got Unknown
		//IL_088b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Expected O, but got Unknown
		//IL_0898: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a2: Expected O, but got Unknown
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Expected O, but got Unknown
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Expected O, but got Unknown
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Expected O, but got Unknown
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d6: Expected O, but got Unknown
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ed: Expected O, but got Unknown
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fa: Expected O, but got Unknown
		//IL_08fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0907: Expected O, but got Unknown
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		//IL_091e: Expected O, but got Unknown
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_092b: Expected O, but got Unknown
		//IL_0938: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Expected O, but got Unknown
		//IL_0945: Unknown result type (might be due to invalid IL or missing references)
		//IL_094f: Expected O, but got Unknown
		//IL_095c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Expected O, but got Unknown
		//IL_0969: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Expected O, but got Unknown
		//IL_0976: Unknown result type (might be due to invalid IL or missing references)
		//IL_0980: Expected O, but got Unknown
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0997: Expected O, but got Unknown
		//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ae: Expected O, but got Unknown
		//IL_09bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c5: Expected O, but got Unknown
		//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dc: Expected O, but got Unknown
		//IL_09df: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e9: Expected O, but got Unknown
		//IL_09f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a00: Expected O, but got Unknown
		//IL_0a03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0d: Expected O, but got Unknown
		//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a24: Expected O, but got Unknown
		//IL_0a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a31: Expected O, but got Unknown
		//IL_0a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3e: Expected O, but got Unknown
		//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4b: Expected O, but got Unknown
		//IL_0a58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a62: Expected O, but got Unknown
		//IL_0a65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6f: Expected O, but got Unknown
		//IL_0a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a86: Expected O, but got Unknown
		//IL_0a89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a93: Expected O, but got Unknown
		//IL_0aa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaa: Expected O, but got Unknown
		//IL_0aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Expected O, but got Unknown
		//IL_0aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac4: Expected O, but got Unknown
		//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adb: Expected O, but got Unknown
		//IL_0ade: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae8: Expected O, but got Unknown
		//IL_0aeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af5: Expected O, but got Unknown
		//IL_0b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0c: Expected O, but got Unknown
		//IL_0b19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b23: Expected O, but got Unknown
		//IL_0b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Expected O, but got Unknown
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b75: Expected O, but got Unknown
		//IL_0b82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8c: Expected O, but got Unknown
		//IL_0b8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b99: Expected O, but got Unknown
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba6: Expected O, but got Unknown
		//IL_0bb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbd: Expected O, but got Unknown
		//IL_0bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bca: Expected O, but got Unknown
		//IL_0bcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd7: Expected O, but got Unknown
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bee: Expected O, but got Unknown
		//IL_0bfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c05: Expected O, but got Unknown
		//IL_0c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Expected O, but got Unknown
		//IL_0c29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c33: Expected O, but got Unknown
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c40: Expected O, but got Unknown
		//IL_0c4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c57: Expected O, but got Unknown
		//IL_0c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c64: Expected O, but got Unknown
		//IL_0c67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c71: Expected O, but got Unknown
		//IL_0c7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c88: Expected O, but got Unknown
		//IL_0c8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c95: Expected O, but got Unknown
		//IL_0c98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca2: Expected O, but got Unknown
		//IL_0ca5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0caf: Expected O, but got Unknown
		//IL_0cb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbc: Expected O, but got Unknown
		//IL_0cc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd3: Expected O, but got Unknown
		//IL_0cd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce0: Expected O, but got Unknown
		//IL_0ce3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ced: Expected O, but got Unknown
		//IL_0cfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d04: Expected O, but got Unknown
		//IL_0d07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d11: Expected O, but got Unknown
		//IL_0d14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1e: Expected O, but got Unknown
		//IL_0d2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d35: Expected O, but got Unknown
		//IL_0d38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d42: Expected O, but got Unknown
		//IL_0d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4f: Expected O, but got Unknown
		//IL_0d5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d66: Expected O, but got Unknown
		//IL_0d69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d73: Expected O, but got Unknown
		//IL_0d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d80: Expected O, but got Unknown
		//IL_0d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d97: Expected O, but got Unknown
		//IL_0d9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da4: Expected O, but got Unknown
		//IL_0da7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db1: Expected O, but got Unknown
		//IL_0dbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc8: Expected O, but got Unknown
		//IL_0dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd5: Expected O, but got Unknown
		//IL_0dd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de2: Expected O, but got Unknown
		//IL_0def: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df9: Expected O, but got Unknown
		//IL_0dfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e06: Expected O, but got Unknown
		//IL_0e09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e13: Expected O, but got Unknown
		//IL_0e20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2a: Expected O, but got Unknown
		//IL_0e2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e37: Expected O, but got Unknown
		//IL_0e3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e44: Expected O, but got Unknown
		//IL_0e51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5b: Expected O, but got Unknown
		//IL_0e68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e72: Expected O, but got Unknown
		//IL_0ea3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ead: Expected O, but got Unknown
		//IL_0eaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec5: Expected O, but got Unknown
		//IL_0ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed2: Expected O, but got Unknown
		//IL_0edf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee9: Expected O, but got Unknown
		//IL_0ef6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f00: Expected O, but got Unknown
		//IL_0f0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f17: Expected O, but got Unknown
		//IL_0f1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f24: Expected O, but got Unknown
		//IL_0f27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f31: Expected O, but got Unknown
		//IL_0f3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f48: Expected O, but got Unknown
		//IL_0f55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5f: Expected O, but got Unknown
		//IL_0f90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9a: Expected O, but got Unknown
		//IL_0f9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa7: Expected O, but got Unknown
		//IL_0fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbe: Expected O, but got Unknown
		//IL_0fcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd5: Expected O, but got Unknown
		//IL_1006: Unknown result type (might be due to invalid IL or missing references)
		//IL_1010: Expected O, but got Unknown
		//IL_1013: Unknown result type (might be due to invalid IL or missing references)
		//IL_101d: Expected O, but got Unknown
		//IL_102a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1034: Expected O, but got Unknown
		//IL_1037: Unknown result type (might be due to invalid IL or missing references)
		//IL_1041: Expected O, but got Unknown
		//IL_1043: Unknown result type (might be due to invalid IL or missing references)
		//IL_104f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1059: Expected O, but got Unknown
		//IL_105a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1066: Unknown result type (might be due to invalid IL or missing references)
		//IL_1070: Expected O, but got Unknown
		//IL_1071: Unknown result type (might be due to invalid IL or missing references)
		//IL_107d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1087: Expected O, but got Unknown
		//IL_108a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1094: Expected O, but got Unknown
		//IL_1096: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ac: Expected O, but got Unknown
		//IL_10ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c3: Expected O, but got Unknown
		//IL_10c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10da: Expected O, but got Unknown
		//IL_10dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e7: Expected O, but got Unknown
		//IL_10e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ff: Expected O, but got Unknown
		//IL_1100: Unknown result type (might be due to invalid IL or missing references)
		//IL_110c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1116: Expected O, but got Unknown
		//IL_1117: Unknown result type (might be due to invalid IL or missing references)
		//IL_1123: Unknown result type (might be due to invalid IL or missing references)
		//IL_112d: Expected O, but got Unknown
		//IL_1130: Unknown result type (might be due to invalid IL or missing references)
		//IL_113a: Expected O, but got Unknown
		//IL_113c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1148: Unknown result type (might be due to invalid IL or missing references)
		//IL_1152: Expected O, but got Unknown
		//IL_1153: Unknown result type (might be due to invalid IL or missing references)
		//IL_115f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1169: Expected O, but got Unknown
		//IL_116a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1176: Unknown result type (might be due to invalid IL or missing references)
		//IL_1180: Expected O, but got Unknown
		//IL_1183: Unknown result type (might be due to invalid IL or missing references)
		//IL_118d: Expected O, but got Unknown
		//IL_1190: Unknown result type (might be due to invalid IL or missing references)
		//IL_119a: Expected O, but got Unknown
		//IL_119c: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b2: Expected O, but got Unknown
		//IL_11b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c9: Expected O, but got Unknown
		//IL_11ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e0: Expected O, but got Unknown
		//IL_11e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ed: Expected O, but got Unknown
		//IL_11ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1205: Expected O, but got Unknown
		//IL_1208: Unknown result type (might be due to invalid IL or missing references)
		//IL_1212: Expected O, but got Unknown
		//IL_121f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1229: Expected O, but got Unknown
		//IL_1236: Unknown result type (might be due to invalid IL or missing references)
		//IL_1240: Expected O, but got Unknown
		//IL_1243: Unknown result type (might be due to invalid IL or missing references)
		//IL_124d: Expected O, but got Unknown
		//IL_125a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1264: Expected O, but got Unknown
		//IL_1271: Unknown result type (might be due to invalid IL or missing references)
		//IL_127b: Expected O, but got Unknown
		//IL_127e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1288: Expected O, but got Unknown
		//IL_1295: Unknown result type (might be due to invalid IL or missing references)
		//IL_129f: Expected O, but got Unknown
		//IL_12ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b6: Expected O, but got Unknown
		//IL_12b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c3: Expected O, but got Unknown
		//IL_12d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12da: Expected O, but got Unknown
		//IL_12e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f1: Expected O, but got Unknown
		//IL_12f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fe: Expected O, but got Unknown
		//IL_130b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1315: Expected O, but got Unknown
		//IL_1322: Unknown result type (might be due to invalid IL or missing references)
		//IL_132c: Expected O, but got Unknown
		//IL_132f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1339: Expected O, but got Unknown
		//IL_1346: Unknown result type (might be due to invalid IL or missing references)
		//IL_1350: Expected O, but got Unknown
		//IL_135d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1367: Expected O, but got Unknown
		//IL_136a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1374: Expected O, but got Unknown
		//IL_1376: Unknown result type (might be due to invalid IL or missing references)
		//IL_1382: Unknown result type (might be due to invalid IL or missing references)
		//IL_138c: Expected O, but got Unknown
		//IL_138d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1399: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a3: Expected O, but got Unknown
		//IL_13a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ba: Expected O, but got Unknown
		//IL_13bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c7: Expected O, but got Unknown
		//IL_13c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13df: Expected O, but got Unknown
		//IL_13e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ec: Expected O, but got Unknown
		//IL_13f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1403: Expected O, but got Unknown
		//IL_1410: Unknown result type (might be due to invalid IL or missing references)
		//IL_141a: Expected O, but got Unknown
		//IL_141d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1427: Expected O, but got Unknown
		//IL_1434: Unknown result type (might be due to invalid IL or missing references)
		//IL_143e: Expected O, but got Unknown
		//IL_144b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1455: Expected O, but got Unknown
		//IL_1458: Unknown result type (might be due to invalid IL or missing references)
		//IL_1462: Expected O, but got Unknown
		//IL_146f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1479: Expected O, but got Unknown
		//IL_1486: Unknown result type (might be due to invalid IL or missing references)
		//IL_1490: Expected O, but got Unknown
		//IL_1493: Unknown result type (might be due to invalid IL or missing references)
		//IL_149d: Expected O, but got Unknown
		//IL_14aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b4: Expected O, but got Unknown
		//IL_14c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14cb: Expected O, but got Unknown
		//IL_14ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d8: Expected O, but got Unknown
		//IL_14e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ef: Expected O, but got Unknown
		//IL_14fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1506: Expected O, but got Unknown
		//IL_1509: Unknown result type (might be due to invalid IL or missing references)
		//IL_1513: Expected O, but got Unknown
		//IL_1520: Unknown result type (might be due to invalid IL or missing references)
		//IL_152a: Expected O, but got Unknown
		//IL_1537: Unknown result type (might be due to invalid IL or missing references)
		//IL_1541: Expected O, but got Unknown
		//IL_1544: Unknown result type (might be due to invalid IL or missing references)
		//IL_154e: Expected O, but got Unknown
		//IL_155b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1565: Expected O, but got Unknown
		//IL_1572: Unknown result type (might be due to invalid IL or missing references)
		//IL_157c: Expected O, but got Unknown
		//IL_15ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b7: Expected O, but got Unknown
		//IL_15ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c4: Expected O, but got Unknown
		//IL_15c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15dc: Expected O, but got Unknown
		//IL_15dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f3: Expected O, but got Unknown
		//IL_15f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1600: Unknown result type (might be due to invalid IL or missing references)
		//IL_160a: Expected O, but got Unknown
		//IL_160d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1617: Expected O, but got Unknown
		//IL_161a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1624: Expected O, but got Unknown
		//IL_1627: Unknown result type (might be due to invalid IL or missing references)
		//IL_1631: Expected O, but got Unknown
		//IL_1634: Unknown result type (might be due to invalid IL or missing references)
		//IL_163e: Expected O, but got Unknown
		//IL_164b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1655: Expected O, but got Unknown
		//IL_1662: Unknown result type (might be due to invalid IL or missing references)
		//IL_166c: Expected O, but got Unknown
		//IL_1679: Unknown result type (might be due to invalid IL or missing references)
		//IL_1683: Expected O, but got Unknown
		//IL_1686: Unknown result type (might be due to invalid IL or missing references)
		//IL_1690: Expected O, but got Unknown
		//IL_1693: Unknown result type (might be due to invalid IL or missing references)
		//IL_169d: Expected O, but got Unknown
		//IL_16aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b4: Expected O, but got Unknown
		//IL_16c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_16cb: Expected O, but got Unknown
		//IL_16d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e2: Expected O, but got Unknown
		//IL_16e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ef: Expected O, but got Unknown
		//IL_16fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1706: Expected O, but got Unknown
		//IL_1713: Unknown result type (might be due to invalid IL or missing references)
		//IL_171d: Expected O, but got Unknown
		//IL_174e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1758: Expected O, but got Unknown
		//IL_1765: Unknown result type (might be due to invalid IL or missing references)
		//IL_176f: Expected O, but got Unknown
		//IL_177c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1786: Expected O, but got Unknown
		//IL_1793: Unknown result type (might be due to invalid IL or missing references)
		//IL_179d: Expected O, but got Unknown
		//IL_17ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d8: Expected O, but got Unknown
		//IL_17da: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f0: Expected O, but got Unknown
		//IL_17f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fd: Expected O, but got Unknown
		//IL_180a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1814: Expected O, but got Unknown
		//IL_1821: Unknown result type (might be due to invalid IL or missing references)
		//IL_182b: Expected O, but got Unknown
		//IL_182e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1838: Expected O, but got Unknown
		//IL_1845: Unknown result type (might be due to invalid IL or missing references)
		//IL_184f: Expected O, but got Unknown
		//IL_185c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1866: Expected O, but got Unknown
		//IL_1869: Unknown result type (might be due to invalid IL or missing references)
		//IL_1873: Expected O, but got Unknown
		//IL_1880: Unknown result type (might be due to invalid IL or missing references)
		//IL_188a: Expected O, but got Unknown
		//IL_1897: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a1: Expected O, but got Unknown
		//IL_18a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ae: Expected O, but got Unknown
		//IL_18b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_18bb: Expected O, but got Unknown
		//IL_18c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d2: Expected O, but got Unknown
		//IL_18df: Unknown result type (might be due to invalid IL or missing references)
		//IL_18e9: Expected O, but got Unknown
		//IL_191a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1924: Expected O, but got Unknown
		//IL_1927: Unknown result type (might be due to invalid IL or missing references)
		//IL_1931: Expected O, but got Unknown
		//IL_193e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1948: Expected O, but got Unknown
		//IL_1955: Unknown result type (might be due to invalid IL or missing references)
		//IL_195f: Expected O, but got Unknown
		//IL_196c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1976: Expected O, but got Unknown
		//IL_1983: Unknown result type (might be due to invalid IL or missing references)
		//IL_198d: Expected O, but got Unknown
		//IL_1990: Unknown result type (might be due to invalid IL or missing references)
		//IL_199a: Expected O, but got Unknown
		//IL_19a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b1: Expected O, but got Unknown
		//IL_19b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_19be: Expected O, but got Unknown
		//IL_19cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d5: Expected O, but got Unknown
		//IL_19d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e2: Expected O, but got Unknown
		//IL_19e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ef: Expected O, but got Unknown
		//IL_19f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19fc: Expected O, but got Unknown
		//IL_19ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a09: Expected O, but got Unknown
		//IL_1a0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a16: Expected O, but got Unknown
		//IL_1a19: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a23: Expected O, but got Unknown
		//IL_1a26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a30: Expected O, but got Unknown
		//IL_1a3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a47: Expected O, but got Unknown
		//IL_1a54: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a5e: Expected O, but got Unknown
		//IL_1a61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6b: Expected O, but got Unknown
		//IL_1a78: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a82: Expected O, but got Unknown
		//IL_1a8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a99: Expected O, but got Unknown
		//IL_1a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa6: Expected O, but got Unknown
		//IL_1ab3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abd: Expected O, but got Unknown
		//IL_1aca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad4: Expected O, but got Unknown
		//IL_1ad7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae1: Expected O, but got Unknown
		//IL_1ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aee: Expected O, but got Unknown
		//IL_1afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b05: Expected O, but got Unknown
		//IL_1b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b1c: Expected O, but got Unknown
		//IL_1b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b57: Expected O, but got Unknown
		//IL_1b5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b64: Expected O, but got Unknown
		//IL_1b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b71: Expected O, but got Unknown
		//IL_1b7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b88: Expected O, but got Unknown
		//IL_1b95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9f: Expected O, but got Unknown
		//IL_1bd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bda: Expected O, but got Unknown
		//IL_1bdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be7: Expected O, but got Unknown
		//IL_1bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bfe: Expected O, but got Unknown
		//IL_1c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c15: Expected O, but got Unknown
		//IL_1c46: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c50: Expected O, but got Unknown
		//IL_1c53: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5d: Expected O, but got Unknown
		//IL_1c60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6a: Expected O, but got Unknown
		//IL_1c77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c81: Expected O, but got Unknown
		//IL_1c8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c98: Expected O, but got Unknown
		//IL_1cc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd3: Expected O, but got Unknown
		//IL_1cd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce0: Expected O, but got Unknown
		//IL_1ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf7: Expected O, but got Unknown
		//IL_1d04: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d0e: Expected O, but got Unknown
		//IL_1d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d49: Expected O, but got Unknown
		//IL_1d4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d56: Expected O, but got Unknown
		//IL_1d63: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d6d: Expected O, but got Unknown
		//IL_1d7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d84: Expected O, but got Unknown
		//IL_1db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dbf: Expected O, but got Unknown
		//IL_1dc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dcc: Expected O, but got Unknown
		//IL_1dd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1de3: Expected O, but got Unknown
		//IL_1df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dfa: Expected O, but got Unknown
		//IL_1e2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e35: Expected O, but got Unknown
		//IL_1e38: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e42: Expected O, but got Unknown
		//IL_1e4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e59: Expected O, but got Unknown
		//IL_1e66: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e70: Expected O, but got Unknown
		//IL_1ea1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eab: Expected O, but got Unknown
		//IL_1eb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec2: Expected O, but got Unknown
		//IL_1ec4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eda: Expected O, but got Unknown
		//IL_1edd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee7: Expected O, but got Unknown
		//IL_1ef4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1efe: Expected O, but got Unknown
		//IL_1f01: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f0b: Expected O, but got Unknown
		//IL_1f18: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f22: Expected O, but got Unknown
		//IL_1f25: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f2f: Expected O, but got Unknown
		//IL_1f3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f46: Expected O, but got Unknown
		//IL_1f49: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f53: Expected O, but got Unknown
		//IL_1f60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f6a: Expected O, but got Unknown
		//IL_1f6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f77: Expected O, but got Unknown
		//IL_1f7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f84: Expected O, but got Unknown
		//IL_1f91: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f9b: Expected O, but got Unknown
		//IL_1fa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb2: Expected O, but got Unknown
		//IL_1fe3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fed: Expected O, but got Unknown
		//IL_1ffa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2004: Expected O, but got Unknown
		//IL_2011: Unknown result type (might be due to invalid IL or missing references)
		//IL_201b: Expected O, but got Unknown
		//IL_204c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2056: Expected O, but got Unknown
		//IL_2063: Unknown result type (might be due to invalid IL or missing references)
		//IL_206d: Expected O, but got Unknown
		//IL_207a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2084: Expected O, but got Unknown
		//IL_20b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20bf: Expected O, but got Unknown
		//IL_20c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_20cc: Expected O, but got Unknown
		//IL_20d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e3: Expected O, but got Unknown
		//IL_20f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_20fa: Expected O, but got Unknown
		//IL_2107: Unknown result type (might be due to invalid IL or missing references)
		//IL_2111: Expected O, but got Unknown
		//IL_211e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2128: Expected O, but got Unknown
		//IL_212b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2135: Expected O, but got Unknown
		//IL_2142: Unknown result type (might be due to invalid IL or missing references)
		//IL_214c: Expected O, but got Unknown
		//IL_214f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2159: Expected O, but got Unknown
		//IL_2166: Unknown result type (might be due to invalid IL or missing references)
		//IL_2170: Expected O, but got Unknown
		//IL_2173: Unknown result type (might be due to invalid IL or missing references)
		//IL_217d: Expected O, but got Unknown
		//IL_2180: Unknown result type (might be due to invalid IL or missing references)
		//IL_218a: Expected O, but got Unknown
		//IL_218d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2197: Expected O, but got Unknown
		//IL_21a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ae: Expected O, but got Unknown
		//IL_21bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_21c5: Expected O, but got Unknown
		//IL_21d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_21dc: Expected O, but got Unknown
		//IL_21e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f3: Expected O, but got Unknown
		//IL_21f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2200: Expected O, but got Unknown
		//IL_220d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2217: Expected O, but got Unknown
		//IL_221a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2224: Expected O, but got Unknown
		//IL_2231: Unknown result type (might be due to invalid IL or missing references)
		//IL_223b: Expected O, but got Unknown
		//IL_223e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2248: Expected O, but got Unknown
		//IL_224b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2255: Expected O, but got Unknown
		//IL_2258: Unknown result type (might be due to invalid IL or missing references)
		//IL_2262: Expected O, but got Unknown
		//IL_2265: Unknown result type (might be due to invalid IL or missing references)
		//IL_226f: Expected O, but got Unknown
		//IL_227c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2286: Expected O, but got Unknown
		//IL_2293: Unknown result type (might be due to invalid IL or missing references)
		//IL_229d: Expected O, but got Unknown
		//IL_22aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b4: Expected O, but got Unknown
		//IL_22c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_22cb: Expected O, but got Unknown
		//IL_22ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_22d8: Expected O, but got Unknown
		//IL_22e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_22ef: Expected O, but got Unknown
		//IL_22f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_22fc: Expected O, but got Unknown
		//IL_22ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2309: Expected O, but got Unknown
		//IL_2316: Unknown result type (might be due to invalid IL or missing references)
		//IL_2320: Expected O, but got Unknown
		//IL_232d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2337: Expected O, but got Unknown
		//IL_2344: Unknown result type (might be due to invalid IL or missing references)
		//IL_234e: Expected O, but got Unknown
		//IL_237f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2389: Expected O, but got Unknown
		//IL_2396: Unknown result type (might be due to invalid IL or missing references)
		//IL_23a0: Expected O, but got Unknown
		//IL_23ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_23b7: Expected O, but got Unknown
		//IL_23c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ce: Expected O, but got Unknown
		//IL_23ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2409: Expected O, but got Unknown
		//IL_2416: Unknown result type (might be due to invalid IL or missing references)
		//IL_2420: Expected O, but got Unknown
		//IL_242d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2437: Expected O, but got Unknown
		//IL_2444: Unknown result type (might be due to invalid IL or missing references)
		//IL_244e: Expected O, but got Unknown
		//IL_247f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2489: Expected O, but got Unknown
		//IL_248c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2496: Expected O, but got Unknown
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
		//IL_2551: Unknown result type (might be due to invalid IL or missing references)
		//IL_255b: Expected O, but got Unknown
		//IL_258c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2596: Expected O, but got Unknown
		//IL_2599: Unknown result type (might be due to invalid IL or missing references)
		//IL_25a3: Expected O, but got Unknown
		//IL_25a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_25b0: Expected O, but got Unknown
		//IL_25b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_25bd: Expected O, but got Unknown
		//IL_25ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_25d4: Expected O, but got Unknown
		//IL_25d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_25e1: Expected O, but got Unknown
		//IL_25e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_25ee: Expected O, but got Unknown
		//IL_25fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2605: Expected O, but got Unknown
		//IL_2608: Unknown result type (might be due to invalid IL or missing references)
		//IL_2612: Expected O, but got Unknown
		//IL_2615: Unknown result type (might be due to invalid IL or missing references)
		//IL_261f: Expected O, but got Unknown
		//IL_262c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2636: Expected O, but got Unknown
		//IL_2639: Unknown result type (might be due to invalid IL or missing references)
		//IL_2643: Expected O, but got Unknown
		//IL_2646: Unknown result type (might be due to invalid IL or missing references)
		//IL_2650: Expected O, but got Unknown
		//IL_2653: Unknown result type (might be due to invalid IL or missing references)
		//IL_265d: Expected O, but got Unknown
		//IL_266a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2674: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			MonitorControlBg = (Grid)target;
			break;
		case 2:
			ImportBtn = (Button)target;
			((ButtonBase)ImportBtn).Click += new RoutedEventHandler(ImportProfileButton_Click);
			break;
		case 3:
			AddAPPPanel = (StackPanel)target;
			break;
		case 4:
			addBtn = (Button)target;
			((ButtonBase)addBtn).Click += new RoutedEventHandler(AddLinkApp_Click);
			((UIElement)addBtn).Drop += new DragEventHandler(AddBtn_Drop);
			break;
		case 5:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(DelProfileButton_Click);
			break;
		case 6:
			EditAPPPanel = (StackPanel)target;
			break;
		case 7:
			CancelEdit = (Button)target;
			((ButtonBase)CancelEdit).Click += new RoutedEventHandler(CancelEdit_Click);
			break;
		case 8:
			OKEdit = (Button)target;
			((ButtonBase)OKEdit).Click += new RoutedEventHandler(OKEdit_Click);
			break;
		case 9:
			AppListLeftBtn = (RepeatButton)target;
			((ButtonBase)AppListLeftBtn).Click += new RoutedEventHandler(AppListLeftBtn_Click);
			break;
		case 10:
			AIMenuList = (ListView)target;
			break;
		case 12:
			AIMenuDelectList = (ListView)target;
			break;
		case 14:
			AppListRightBtn = (RepeatButton)target;
			((ButtonBase)AppListRightBtn).Click += new RoutedEventHandler(AppListRightBtn_Click);
			break;
		case 15:
			ModeCombobox = (ComboBox)target;
			ModeCombobox.DropDownOpened += ComboBox_DropDownOpened_1;
			ModeCombobox.DropDownClosed += ComboBox_DropDownClosed_1;
			break;
		case 16:
			ModeTipBtn = (ToggleButton)target;
			break;
		case 17:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(SaveProfile_Click);
			break;
		case 18:
			ExportBtn = (Button)target;
			((ButtonBase)ExportBtn).Click += new RoutedEventHandler(ExportProfileButton_Click);
			break;
		case 19:
			((ButtonBase)(ToggleButton)target).Click += new RoutedEventHandler(ToggleButton_Click);
			((ToggleButton)target).Checked += new RoutedEventHandler(ToggleButton_Checked);
			((ToggleButton)target).Unchecked += new RoutedEventHandler(ToggleButton_Unchecked);
			break;
		case 20:
			MainView = (ListView)target;
			((UIElement)MainView).MouseLeave += new MouseEventHandler(MainView_MouseLeave);
			break;
		case 21:
			AI_NavigatorPanel = (Grid)target;
			((UIElement)AI_NavigatorPanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)AI_NavigatorPanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)AI_NavigatorPanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)AI_NavigatorPanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 22:
			AINTB = (ToggleButton)target;
			((ButtonBase)AINTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 23:
			AINContext = (Grid)target;
			((FrameworkElement)AINContext).SizeChanged += new SizeChangedEventHandler(AINContext_SizeChanged);
			break;
		case 24:
			AINColumn1 = (ColumnDefinition)target;
			break;
		case 25:
			SmartCrosshairPanel = (Grid)target;
			((FrameworkElement)SmartCrosshairPanel).SizeChanged += new SizeChangedEventHandler(SmartCrosshairPanel_SizeChanged);
			break;
		case 26:
			CrosshairStartBtn = (CheckBox)target;
			((ButtonBase)CrosshairStartBtn).Click += new RoutedEventHandler(CrosshairStartBtn_Click);
			break;
		case 42:
			CrosshairVPanel = (ListView)target;
			break;
		case 44:
			SmartCrosshairColorList = (ListView)target;
			((Selector)SmartCrosshairColorList).SelectionChanged += new SelectionChangedEventHandler(SmartCrosshairColorList_SelectionChanged);
			break;
		case 45:
			ScreenAssistancePanel = (Grid)target;
			((FrameworkElement)ScreenAssistancePanel).SizeChanged += new SizeChangedEventHandler(SmartCrosshairPanel_SizeChanged);
			break;
		case 46:
			ScreenAssistanceStartBtn = (CheckBox)target;
			((ButtonBase)ScreenAssistanceStartBtn).Click += new RoutedEventHandler(CrosshairStartBtn_Click);
			break;
		case 47:
			ScreenAssistancePositionBtn = (ListView)target;
			break;
		case 63:
			ScreenAssistanceIconPanel = (ListView)target;
			break;
		case 65:
			AINBorder = (Border)target;
			break;
		case 66:
			AI_DualModeBorder = (StackPanel)target;
			break;
		case 68:
			DualModeContent = (StackPanel)target;
			break;
		case 69:
			DualModeList = (ListView)target;
			break;
		case 70:
			AINFunction = (StackPanel)target;
			break;
		case 71:
			AIVisionBorder = (Grid)target;
			break;
		case 72:
			AIVisionCbx = (CheckBox)target;
			((ButtonBase)AIVisionCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 73:
			GIItemPanel = (StackPanel)target;
			break;
		case 74:
			AmbientRGBCbx = (CheckBox)target;
			((ButtonBase)AmbientRGBCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 75:
			SoundTuneCbx = (CheckBox)target;
			((ButtonBase)SoundTuneCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 76:
			AutoBrightnessControl = (ListView)target;
			((Selector)AutoBrightnessControl).SelectionChanged += new SelectionChangedEventHandler(ListView_SelectionChanged);
			break;
		case 79:
			AINSelected = (Border)target;
			break;
		case 80:
			GamingFeaturePanel = (Grid)target;
			((UIElement)GamingFeaturePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)GamingFeaturePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)GamingFeaturePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)GamingFeaturePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 81:
			GFTB = (ToggleButton)target;
			((ButtonBase)GFTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 82:
			GFContext = (Grid)target;
			((FrameworkElement)GFContext).SizeChanged += new SizeChangedEventHandler(GFContext_SizeChanged);
			break;
		case 83:
			GFColumn = (ColumnDefinition)target;
			break;
		case 84:
			OptixScopePanel = (StackPanel)target;
			break;
		case 85:
			OptixScopeSwitch = (CheckBox)target;
			((ButtonBase)OptixScopeSwitch).Click += new RoutedEventHandler(OptixScopeSwitch_Click);
			break;
		case 87:
			ScopeSizeList = (ListView)target;
			((Selector)ScopeSizeList).SelectionChanged += new SelectionChangedEventHandler(ScopeSizeList_SelectionChanged);
			break;
		case 88:
			ScopeRatioList = (ListView)target;
			((Selector)ScopeRatioList).SelectionChanged += new SelectionChangedEventHandler(ScopeRatioList_SelectionChanged);
			break;
		case 89:
			AIGFSplit = (Border)target;
			break;
		case 90:
			GFFunctions = (StackPanel)target;
			((FrameworkElement)GFFunctions).SizeChanged += new SizeChangedEventHandler(GFFunctions_SizeChanged);
			break;
		case 91:
			NightVisionPanel = (Grid)target;
			break;
		case 92:
			NightVisionCombobox = (ComboBox)target;
			((UIElement)NightVisionCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)NightVisionCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)NightVisionCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			NightVisionCombobox.DropDownOpened += Combobox_DropDownOpened;
			NightVisionCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 93:
			AdaptiveSyncBtn = (CheckBox)target;
			((ButtonBase)AdaptiveSyncBtn).Click += new RoutedEventHandler(AdaptiveSyncBtn_Click);
			break;
		case 94:
			DSCPanel = (Grid)target;
			break;
		case 95:
			DSCCbx = (CheckBox)target;
			((ButtonBase)DSCCbx).Click += new RoutedEventHandler(DSCCbx_Click);
			break;
		case 96:
			GFSelected = (Border)target;
			break;
		case 97:
			ImagePanel = (Grid)target;
			((UIElement)ImagePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)ImagePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)ImagePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)ImagePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 98:
			ImageTB = (ToggleButton)target;
			((ButtonBase)ImageTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 99:
			MonitorPanel = (StackPanel)target;
			break;
		case 100:
			ImageContext = (Grid)target;
			((FrameworkElement)ImageContext).SizeChanged += new SizeChangedEventHandler(ImageContext_SizeChanged);
			break;
		case 101:
			ImageColumn = (ColumnDefinition)target;
			break;
		case 102:
			ImageSwitchs = (StackPanel)target;
			break;
		case 103:
			MPRTPanel = (StackPanel)target;
			break;
		case 104:
			MPRTCbx = (CheckBox)target;
			((ButtonBase)MPRTCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 105:
			EyeCarePanel = (StackPanel)target;
			break;
		case 106:
			LowBlueCbx = (CheckBox)target;
			((ButtonBase)LowBlueCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 107:
			HDCRPanel = (StackPanel)target;
			break;
		case 108:
			HDCRCbx = (CheckBox)target;
			((ButtonBase)HDCRCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 109:
			ZeroLatencyPanel = (StackPanel)target;
			break;
		case 110:
			ZeroLatencyCbx = (CheckBox)target;
			((ButtonBase)ZeroLatencyCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 111:
			LocalDimmingPanel = (StackPanel)target;
			break;
		case 112:
			LocalDimmingCbx = (CheckBox)target;
			((ButtonBase)LocalDimmingCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 113:
			DPOverClockingPanel = (StackPanel)target;
			break;
		case 114:
			DPOverClockingCbx = (CheckBox)target;
			((ButtonBase)DPOverClockingCbx).Click += new RoutedEventHandler(DPOverClockingCbx_Click);
			break;
		case 115:
			TypeCDPChargerPanel = (StackPanel)target;
			break;
		case 116:
			TypeCPDChargeCbx = (CheckBox)target;
			((ButtonBase)TypeCPDChargeCbx).Click += new RoutedEventHandler(TypeCPDChargeCbx_Click);
			break;
		case 117:
			BrightnessUniformityPanel = (Grid)target;
			break;
		case 118:
			BrightnessUniformityCbx = (CheckBox)target;
			((ButtonBase)BrightnessUniformityCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 119:
			LocalDimmingCBXPanel = (StackPanel)target;
			break;
		case 120:
			LocalDimmingCombobox = (ComboBox)target;
			((UIElement)LocalDimmingCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)LocalDimmingCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			LocalDimmingCombobox.DropDownOpened += Combobox_DropDownOpened;
			LocalDimmingCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 121:
			LocalDimmingCustomBtn = (ToggleButton)target;
			break;
		case 122:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 123:
			LocalDimmingCustomSlider = (Slider)target;
			((UIElement)LocalDimmingCustomSlider).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)LocalDimmingCustomSlider).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)LocalDimmingCustomSlider).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 124:
			HDMI21Panel = (StackPanel)target;
			break;
		case 125:
			HDMIFunctionCombobox = (ComboBox)target;
			((UIElement)HDMIFunctionCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)HDMIFunctionCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			HDMIFunctionCombobox.DropDownOpened += Combobox_DropDownOpened;
			HDMIFunctionCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 126:
			DisplayHDRPanel = (StackPanel)target;
			break;
		case 127:
			DisplayHDRCombobox = (ComboBox)target;
			((UIElement)DisplayHDRCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)DisplayHDRCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			DisplayHDRCombobox.DropDownOpened += Combobox_DropDownOpened;
			DisplayHDRCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 128:
			ImageSplit1 = (Border)target;
			break;
		case 129:
			ImageSlider = (StackPanel)target;
			((FrameworkElement)ImageSlider).SizeChanged += new SizeChangedEventHandler(ImageSlider_SizeChanged);
			break;
		case 130:
			BrightnessPanel = (StackPanel)target;
			break;
		case 131:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 132:
			ContrastPanel = (StackPanel)target;
			break;
		case 133:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 134:
			SharpnessPanel = (StackPanel)target;
			break;
		case 135:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 136:
			BlackTunerPanel = (StackPanel)target;
			break;
		case 137:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 138:
			ColorSettingPanel = (StackPanel)target;
			break;
		case 139:
			SaturationPanel = (StackPanel)target;
			break;
		case 140:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 141:
			SaturationCustomBtn = (ToggleButton)target;
			break;
		case 142:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 143:
			SaturationR = (Slider)target;
			((UIElement)SaturationR).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)SaturationR).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 144:
			SaturationG = (Slider)target;
			((UIElement)SaturationG).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)SaturationG).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 145:
			SaturationB = (Slider)target;
			((UIElement)SaturationB).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)SaturationB).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 146:
			SaturationC = (Slider)target;
			((UIElement)SaturationC).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)SaturationC).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 147:
			SaturationM = (Slider)target;
			((UIElement)SaturationM).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)SaturationM).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 148:
			SaturationY = (Slider)target;
			((UIElement)SaturationY).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)SaturationY).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 149:
			HuePanel = (StackPanel)target;
			break;
		case 150:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 151:
			HueCustomBtn = (ToggleButton)target;
			break;
		case 152:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 153:
			HueR = (Slider)target;
			((UIElement)HueR).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueR).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 154:
			HueG = (Slider)target;
			((UIElement)HueG).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueG).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 155:
			HueB = (Slider)target;
			((UIElement)HueB).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueB).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 156:
			HueC = (Slider)target;
			((UIElement)HueC).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueC).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 157:
			HueM = (Slider)target;
			((UIElement)HueM).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueM).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 158:
			HueY = (Slider)target;
			((UIElement)HueY).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(ColorSettings_PreviewMouseLeftButtonUp);
			((UIElement)HueY).PreviewKeyUp += new KeyEventHandler(ColorSettings_PreviewKeyUp);
			break;
		case 159:
			GammaCombobox = (ComboBox)target;
			((UIElement)GammaCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)GammaCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			GammaCombobox.DropDownOpened += Combobox_DropDownOpened;
			GammaCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 160:
			HaloDimmingPanel = (StackPanel)target;
			break;
		case 161:
			HaloDimmingSlider = (StackPanel)target;
			break;
		case 162:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 163:
			ImageSplit2 = (Border)target;
			break;
		case 164:
			ImageCombobox = (WrapPanel)target;
			break;
		case 165:
			ScreenSizePanel = (StackPanel)target;
			break;
		case 166:
			ScreenSizeCob = (ComboBox)target;
			((UIElement)ScreenSizeCob).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ScreenSizeCob).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((Selector)ScreenSizeCob).SelectionChanged += new SelectionChangedEventHandler(ScreenSizeCob_SelectionChanged);
			break;
		case 167:
			AspectRatioPanel = (StackPanel)target;
			break;
		case 168:
			AspectRatioCob = (ComboBox)target;
			((UIElement)AspectRatioCob).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)AspectRatioCob).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((Selector)AspectRatioCob).SelectionChanged += new SelectionChangedEventHandler(AspectRatioCob_SelectionChanged);
			break;
		case 169:
			ImageEnhancementCombobox = (ComboBox)target;
			((UIElement)ImageEnhancementCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ImageEnhancementCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ImageEnhancementCombobox.DropDownOpened += Combobox_DropDownOpened;
			ImageEnhancementCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 170:
			ColorTemperatureCombobox = (ComboBox)target;
			((UIElement)ColorTemperatureCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ColorTemperatureCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)ColorTemperatureCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			ColorTemperatureCombobox.DropDownOpened += ColorTemperatureCob_DropDownOpened;
			ColorTemperatureCombobox.DropDownClosed += ColorTemperatureCob_DropDownClosed;
			break;
		case 171:
			ColorCustomBtn = (ToggleButton)target;
			break;
		case 172:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 173:
			ColorR = (Slider)target;
			((UIElement)ColorR).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Color_MouseLeftButtonUp);
			((UIElement)ColorR).PreviewKeyUp += new KeyEventHandler(Color_PreviewKeyUp);
			break;
		case 174:
			ColorG = (Slider)target;
			((UIElement)ColorG).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Color_MouseLeftButtonUp);
			((UIElement)ColorG).PreviewKeyUp += new KeyEventHandler(Color_PreviewKeyUp);
			break;
		case 175:
			ColorB = (Slider)target;
			((UIElement)ColorB).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Color_MouseLeftButtonUp);
			((UIElement)ColorB).PreviewKeyUp += new KeyEventHandler(Color_PreviewKeyUp);
			break;
		case 176:
			ResponseTimePanel = (StackPanel)target;
			break;
		case 177:
			ResponseTimeCombobox = (ComboBox)target;
			((UIElement)ResponseTimeCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ResponseTimeCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ResponseTimeCombobox.DropDownOpened += Combobox_DropDownOpened;
			ResponseTimeCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 178:
			IMGSelected = (Border)target;
			break;
		case 179:
			PIPPBPPanel = (Grid)target;
			((UIElement)PIPPBPPanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)PIPPBPPanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)PIPPBPPanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)PIPPBPPanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 180:
			PIPTB = (ToggleButton)target;
			((ButtonBase)PIPTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 181:
			PXPContext = (StackPanel)target;
			((FrameworkElement)PXPContext).SizeChanged += new SizeChangedEventHandler(PXPContext_SizeChanged);
			break;
		case 183:
			PXPSettingColumn = (ColumnDefinition)target;
			break;
		case 184:
			PXPSwitch = (StackPanel)target;
			break;
		case 185:
			PIPPBPOFFList = (ListView)target;
			break;
		case 186:
			PXPSettingPanel = (Grid)target;
			break;
		case 187:
			PBPPanel = (StackPanel)target;
			break;
		case 188:
			PBPX4Panel = (WrapPanel)target;
			break;
		case 189:
			PBP2 = (RadioButton)target;
			((ToggleButton)PBP2).Checked += new RoutedEventHandler(PBPX4_Checked);
			((UIElement)PBP2).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PBPX4_PreviewMouseLeftButtonDown);
			break;
		case 190:
			PBP3 = (RadioButton)target;
			((ToggleButton)PBP3).Checked += new RoutedEventHandler(PBPX4_Checked);
			((UIElement)PBP3).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PBPX4_PreviewMouseLeftButtonDown);
			break;
		case 191:
			PBP4 = (RadioButton)target;
			((ToggleButton)PBP4).Checked += new RoutedEventHandler(PBPX4_Checked);
			((UIElement)PBP4).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PBPX4_PreviewMouseLeftButtonDown);
			break;
		case 192:
			PBPSourcePanel = (Grid)target;
			break;
		case 193:
			PBPSourceCbx = (ComboBox)target;
			((UIElement)PBPSourceCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPSourceCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPSourceCbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PBPSourceCbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 194:
			PBPSource12Panel = (WrapPanel)target;
			break;
		case 195:
			PBPSource1Panel = (StackPanel)target;
			break;
		case 196:
			PBPSource1Cbx = (ComboBox)target;
			((UIElement)PBPSource1Cbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPSource1Cbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPSource1Cbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PBPSource1Cbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 197:
			PBPSource2Panel = (StackPanel)target;
			break;
		case 198:
			PBPSource2Cbx = (ComboBox)target;
			((UIElement)PBPSource2Cbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPSource2Cbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPSource2Cbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PBPSource2Cbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 199:
			PBPX4SourcePanel = (WrapPanel)target;
			break;
		case 200:
			PBPP1SourcePanel = (StackPanel)target;
			break;
		case 201:
			P1SourceCbx = (ComboBox)target;
			((UIElement)P1SourceCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)P1SourceCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			P1SourceCbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			P1SourceCbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 202:
			PBPP2SourcePanel = (StackPanel)target;
			break;
		case 203:
			P2SourceCbx = (ComboBox)target;
			((UIElement)P2SourceCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)P2SourceCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			P2SourceCbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			P2SourceCbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 204:
			PBPP3SourcePanel = (StackPanel)target;
			break;
		case 205:
			P3SourceCbx = (ComboBox)target;
			((UIElement)P3SourceCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)P3SourceCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			P3SourceCbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			P3SourceCbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 206:
			PBPP4SourcePanel = (StackPanel)target;
			break;
		case 207:
			P4SourceCbx = (ComboBox)target;
			((UIElement)P4SourceCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)P4SourceCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			P4SourceCbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			P4SourceCbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 208:
			PBPModePanel = (StackPanel)target;
			break;
		case 209:
			PBPModeCbx = (ComboBox)target;
			((UIElement)PBPModeCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPModeCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPModeCbx.DropDownOpened += PBPModeCombobox_DropDownOpened;
			PBPModeCbx.DropDownClosed += PBPModeCombobox_DropDownClosed;
			break;
		case 210:
			PBPModeCustomizeBtn = (ToggleButton)target;
			((ButtonBase)PBPModeCustomizeBtn).Click += new RoutedEventHandler(PBPModeCustomizeBtn_Click);
			break;
		case 211:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 212:
			PBPModeCustomizeBtnsPanel = (Grid)target;
			((UIElement)PBPModeCustomizeBtnsPanel).IsVisibleChanged += new DependencyPropertyChangedEventHandler(PBPModeCustomizeBtnsPanel_IsVisibleChanged);
			break;
		case 213:
			PBPModeCustomizeLeftBtn = (Button)target;
			((ButtonBase)PBPModeCustomizeLeftBtn).Click += new RoutedEventHandler(PBPModeCustomizeLeftBtn_Click);
			break;
		case 214:
			PBPModeCustomizeRightBtn = (Button)target;
			((ButtonBase)PBPModeCustomizeRightBtn).Click += new RoutedEventHandler(PBPModeCustomizeRightBtn_Click);
			break;
		case 215:
			PBPModeCustomizeApplyBtn = (Button)target;
			((ButtonBase)PBPModeCustomizeApplyBtn).Click += new RoutedEventHandler(PBPModeCustomizeApplyBtn_Click);
			break;
		case 216:
			PIPPanel = (StackPanel)target;
			break;
		case 217:
			PIPSourceCbx = (ComboBox)target;
			((UIElement)PIPSourceCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PIPSourceCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PIPSourceCbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PIPSourceCbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 218:
			PIPSizeCbx = (ComboBox)target;
			((UIElement)PIPSizeCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PIPSizeCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PIPSizeCbx.DropDownOpened += PIPSizeCombobox_DropDownOpened;
			PIPSizeCbx.DropDownClosed += PIPSizeCombobox_DropDownClosed;
			break;
		case 219:
			PIPLocCbx = (ComboBox)target;
			((UIElement)PIPLocCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PIPLocCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PIPLocCbx.DropDownOpened += PIPLocCombobox_DropDownOpened;
			PIPLocCbx.DropDownClosed += PIPLocCombobox_DropDownClosed;
			break;
		case 233:
			PIPPBPSelected = (Border)target;
			break;
		case 234:
			RefreshRatePanel = (Grid)target;
			((UIElement)RefreshRatePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)RefreshRatePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)RefreshRatePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)RefreshRatePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 235:
			FPSTB = (ToggleButton)target;
			((ButtonBase)FPSTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 236:
			RefreshRateLocSwitch = (CheckBox)target;
			((ButtonBase)RefreshRateLocSwitch).Click += new RoutedEventHandler(RefreshRateLocSwitch_Click);
			break;
		case 237:
			RefreshRateLocation = (ListView)target;
			break;
		case 252:
			FPSSelected = (Border)target;
			break;
		case 253:
			AlarmClockPanel = (Grid)target;
			((UIElement)AlarmClockPanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)AlarmClockPanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)AlarmClockPanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)AlarmClockPanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 254:
			GTTB = (ToggleButton)target;
			((ButtonBase)GTTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 255:
			AlarmClockSwitch = (CheckBox)target;
			((ButtonBase)AlarmClockSwitch).Click += new RoutedEventHandler(AlarmClockSwitch_Click);
			break;
		case 256:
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
			AISystemSettingCombobox = (WrapPanel)target;
			break;
		case 280:
			PowerButtonCombobox = (ComboBox)target;
			((UIElement)PowerButtonCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PowerButtonCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)PowerButtonCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			PowerButtonCombobox.DropDownOpened += Combobox_DropDownOpened;
			PowerButtonCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 281:
			TransparencyCombobox = (ComboBox)target;
			((UIElement)TransparencyCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)TransparencyCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)TransparencyCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			TransparencyCombobox.DropDownOpened += Combobox_DropDownOpened;
			TransparencyCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 282:
			OSDTimerOutCombobox = (ComboBox)target;
			((UIElement)OSDTimerOutCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)OSDTimerOutCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)OSDTimerOutCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			OSDTimerOutCombobox.DropDownOpened += Combobox_DropDownOpened;
			OSDTimerOutCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 283:
			MysticLightPanel = (StackPanel)target;
			break;
		case 284:
			MysticLightCombobox = (ComboBox)target;
			((UIElement)MysticLightCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)MysticLightCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)MysticLightCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			MysticLightCombobox.DropDownOpened += Combobox_DropDownOpened;
			MysticLightCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 285:
			RGBBrightnessCombobox = (ComboBox)target;
			((UIElement)RGBBrightnessCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)RGBBrightnessCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)RGBBrightnessCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			RGBBrightnessCombobox.DropDownOpened += Combobox_DropDownOpened;
			RGBBrightnessCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 286:
			AISystemSettingSplit = (Border)target;
			break;
		case 287:
			AISystemSettingSwitch = (WrapPanel)target;
			break;
		case 288:
			InfoOnScreenPanel = (StackPanel)target;
			break;
		case 289:
			InfoOnScreenCbx = (CheckBox)target;
			((ButtonBase)InfoOnScreenCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 290:
			HDMICECPanel = (StackPanel)target;
			break;
		case 291:
			HDMICECCbx = (CheckBox)target;
			((ButtonBase)HDMICECCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 292:
			PowerLEDPanel = (StackPanel)target;
			break;
		case 293:
			PowerLEDCbx = (CheckBox)target;
			((ButtonBase)PowerLEDCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 294:
			SYSSelected = (Border)target;
			break;
		case 295:
			NonAppTipPanel = (Border)target;
			break;
		case 296:
			NonAppBtn = (Button)target;
			((ButtonBase)NonAppBtn).Click += new RoutedEventHandler(NonAppBtn_Click);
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
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c3: Expected O, but got Unknown
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Expected O, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected O, but got Unknown
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected O, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected O, but got Unknown
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Expected O, but got Unknown
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Expected O, but got Unknown
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Expected O, but got Unknown
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Expected O, but got Unknown
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Expected O, but got Unknown
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected O, but got Unknown
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Expected O, but got Unknown
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Expected O, but got Unknown
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Expected O, but got Unknown
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Expected O, but got Unknown
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Expected O, but got Unknown
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Expected O, but got Unknown
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Expected O, but got Unknown
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Expected O, but got Unknown
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Expected O, but got Unknown
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Expected O, but got Unknown
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Expected O, but got Unknown
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Expected O, but got Unknown
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Expected O, but got Unknown
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Expected O, but got Unknown
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Expected O, but got Unknown
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Expected O, but got Unknown
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Expected O, but got Unknown
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Expected O, but got Unknown
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Expected O, but got Unknown
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Expected O, but got Unknown
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Expected O, but got Unknown
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Expected O, but got Unknown
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Expected O, but got Unknown
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Expected O, but got Unknown
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Expected O, but got Unknown
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Expected O, but got Unknown
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0574: Expected O, but got Unknown
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Expected O, but got Unknown
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Expected O, but got Unknown
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Expected O, but got Unknown
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Expected O, but got Unknown
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Expected O, but got Unknown
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Expected O, but got Unknown
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Expected O, but got Unknown
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Expected O, but got Unknown
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Expected O, but got Unknown
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_0655: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Expected O, but got Unknown
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Expected O, but got Unknown
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Expected O, but got Unknown
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Expected O, but got Unknown
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Expected O, but got Unknown
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Expected O, but got Unknown
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Expected O, but got Unknown
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Expected O, but got Unknown
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_071d: Expected O, but got Unknown
		//IL_071f: Unknown result type (might be due to invalid IL or missing references)
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Expected O, but got Unknown
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Expected O, but got Unknown
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0765: Expected O, but got Unknown
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Expected O, but got Unknown
		//IL_077d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_0793: Expected O, but got Unknown
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f2: Expected O, but got Unknown
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Expected O, but got Unknown
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Unknown result type (might be due to invalid IL or missing references)
		//IL_0822: Expected O, but got Unknown
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Expected O, but got Unknown
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_0851: Expected O, but got Unknown
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0868: Expected O, but got Unknown
		//IL_0869: Unknown result type (might be due to invalid IL or missing references)
		//IL_0875: Unknown result type (might be due to invalid IL or missing references)
		//IL_087f: Expected O, but got Unknown
		//IL_0881: Unknown result type (might be due to invalid IL or missing references)
		//IL_088d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0897: Expected O, but got Unknown
		//IL_0899: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Expected O, but got Unknown
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Expected O, but got Unknown
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08de: Expected O, but got Unknown
		//IL_08df: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f5: Expected O, but got Unknown
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0903: Unknown result type (might be due to invalid IL or missing references)
		//IL_090d: Expected O, but got Unknown
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_091b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Expected O, but got Unknown
		//IL_0927: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_093d: Expected O, but got Unknown
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_094a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0954: Expected O, but got Unknown
		//IL_0955: Unknown result type (might be due to invalid IL or missing references)
		//IL_0961: Unknown result type (might be due to invalid IL or missing references)
		//IL_096b: Expected O, but got Unknown
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Expected O, but got Unknown
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Unknown result type (might be due to invalid IL or missing references)
		//IL_099a: Expected O, but got Unknown
		//IL_099c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b2: Expected O, but got Unknown
		//IL_09b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Expected O, but got Unknown
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Expected O, but got Unknown
		//IL_09e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f8: Expected O, but got Unknown
		//IL_09fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Expected O, but got Unknown
		//IL_0a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Expected O, but got Unknown
		//IL_0a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Expected O, but got Unknown
		//IL_0a42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a58: Expected O, but got Unknown
		//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a70: Expected O, but got Unknown
		//IL_0a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a87: Expected O, but got Unknown
		//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9e: Expected O, but got Unknown
		//IL_0a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab5: Expected O, but got Unknown
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acd: Expected O, but got Unknown
		//IL_0acf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae5: Expected O, but got Unknown
		//IL_0ae6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afc: Expected O, but got Unknown
		//IL_0afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b14: Expected O, but got Unknown
		//IL_0b15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2b: Expected O, but got Unknown
		//IL_0b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b43: Expected O, but got Unknown
		//IL_0b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5b: Expected O, but got Unknown
		//IL_0b5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b73: Expected O, but got Unknown
		//IL_0b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8a: Expected O, but got Unknown
		//IL_0b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba1: Expected O, but got Unknown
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
		//IL_0c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c17: Expected O, but got Unknown
		//IL_0c18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2e: Expected O, but got Unknown
		//IL_0c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c46: Expected O, but got Unknown
		//IL_0c48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5e: Expected O, but got Unknown
		//IL_0c60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c76: Expected O, but got Unknown
		//IL_0c78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8e: Expected O, but got Unknown
		//IL_0c90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Expected O, but got Unknown
		//IL_0ca7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbd: Expected O, but got Unknown
		//IL_0cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd4: Expected O, but got Unknown
		//IL_0cd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ceb: Expected O, but got Unknown
		//IL_0ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d03: Expected O, but got Unknown
		//IL_0d05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1b: Expected O, but got Unknown
		//IL_0d1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d32: Expected O, but got Unknown
		//IL_0d34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4a: Expected O, but got Unknown
		//IL_0d4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d61: Expected O, but got Unknown
		//IL_0d63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d79: Expected O, but got Unknown
		//IL_0d7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d91: Expected O, but got Unknown
		//IL_0d93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da9: Expected O, but got Unknown
		//IL_0daa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc0: Expected O, but got Unknown
		//IL_0dc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd7: Expected O, but got Unknown
		//IL_0dd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dee: Expected O, but got Unknown
		//IL_0df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e06: Expected O, but got Unknown
		//IL_0e08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1e: Expected O, but got Unknown
		//IL_0e1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e35: Expected O, but got Unknown
		//IL_0e37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4d: Expected O, but got Unknown
		//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e64: Expected O, but got Unknown
		//IL_0e66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7c: Expected O, but got Unknown
		//IL_0e7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e94: Expected O, but got Unknown
		//IL_0e96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eac: Expected O, but got Unknown
		//IL_0ead: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec3: Expected O, but got Unknown
		//IL_0ec4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f09: Expected O, but got Unknown
		//IL_0f0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Expected O, but got Unknown
		//IL_0f21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0795: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Expected O, but got Unknown
		switch (connectionId)
		{
		case 11:
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(RadioButton_Checked);
			break;
		case 13:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(DelBtn_Click);
			break;
		case 27:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 28:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 29:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 30:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 31:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 32:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 33:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 34:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 35:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 36:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 37:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 38:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 39:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 40:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(ScreenAssistancePosResetButton_Click);
			break;
		case 41:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(CrosshairStartBtn_Click);
			break;
		case 43:
			((UIElement)(RadioButton)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Crosshair_Checked);
			break;
		case 48:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 49:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 50:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 51:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 52:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 53:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 54:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 55:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 56:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 57:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 58:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 59:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 60:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 61:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(ScreenAssistancePosResetButton_Click);
			break;
		case 62:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(CrosshairStartBtn_Click);
			break;
		case 64:
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(Crosshair_Checked);
			break;
		case 67:
			((UIElement)(RadioButton)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(DualModeRadioButton_Click);
			break;
		case 77:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 78:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 86:
			((UIElement)(RadioButton)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(OptixScopeRadioButton_Click);
			break;
		case 182:
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(PIPPBPRadio_Checked);
			((UIElement)(RadioButton)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PBPRbtn_PreviewMouseLeftButtonDown);
			break;
		case 220:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 221:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 222:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 223:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 224:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 225:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 226:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 227:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 228:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 229:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 230:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 231:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 232:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 238:
			((UIElement)(RadioButton)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(RadioButton_PreviewMouseLeftButtonDown);
			break;
		case 239:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 240:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 241:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 242:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 243:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 244:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 245:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 246:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 247:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 248:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 249:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 250:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 251:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 257:
			((UIElement)(RadioButton)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(RadioButton_PreviewMouseLeftButtonDown);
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
