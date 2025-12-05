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

public class SyncPageControl_Long : UserControl, ITabPage, IProfileCMDSending, IAIMenuCtrl, IComponentConnector, IStyleConnector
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

	private int previewCrosshairSelected = -1;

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

	private int previewDualModeSelected = -1;

	private int previewAICrosshairColorSelected = -1;

	private int previewAICrosshairSizeSelected = -1;

	private int previewAIBrightnessSelected = -1;

	private int previewOptixScopeSelected = -1;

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

	internal Border AINSelected;

	internal Grid GamingFeaturePanel;

	internal ToggleButton GFTB;

	internal Grid GFContext;

	internal Grid GFFunctions;

	internal Grid GFSettings;

	internal StackPanel GF1ComboboxPanel;

	internal StackPanel ScreenSizePanel;

	internal ComboBox ScreenSizeCob;

	internal StackPanel HDMI21Panel;

	internal ComboBox HDMIFunctionCombobox;

	internal StackPanel DisplayHDRPanel;

	internal ComboBox DisplayHDRCombobox;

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

	internal CheckBox AlarmClockSwitch;

	internal ListView GameTimerRbtnList;

	internal ListView AlarmClockLocation;

	internal CheckBox RefreshRateLocSwitch;

	internal ListView RefreshRateLocation;

	internal Border GFSelected;

	internal Grid ImagePanel;

	internal ToggleButton ImageTB;

	internal StackPanel MonitorPanel;

	internal Grid ImageContext;

	internal Grid ModeSetting1;

	internal StackPanel ImageAdjustment;

	internal StackPanel BrightnessPanel;

	internal StackPanel ContrastPanel;

	internal StackPanel SharpnessPanel;

	internal Border ImageSplit1;

	internal Grid SixAxisSliderPanel;

	internal StackPanel SixAxisColorPanel;

	internal Border ImageSplit2;

	internal WrapPanel ImageCombobox;

	internal ComboBox ImageEnhancementCombobox;

	internal ComboBox ColorTemperatureCombobox;

	internal ToggleButton ColorCustomBtn;

	internal Slider ColorR;

	internal Slider ColorG;

	internal Slider ColorB;

	internal ComboBox GammaCombobox;

	internal StackPanel EyeCarePanel;

	internal CheckBox LowBlueCbx;

	internal StackPanel HDCRPanel;

	internal CheckBox HDCRCbx;

	internal Border IMGSelected;

	internal Grid PIPPBPPanel;

	internal ToggleButton PIPTB;

	internal Grid PXPContext;

	internal RadioButton ShowPIPBtn;

	internal RadioButton ShowPBPBtn;

	internal WrapPanel PBPSettingPanel;

	internal ComboBox PBPSourceCbx;

	internal StackPanel PBPModePanel;

	internal ComboBox PBPModeCbx;

	internal WrapPanel PIPSettingPanel;

	internal ComboBox PIPSourceCbx;

	internal ComboBox PIPSizeCbx;

	internal ComboBox PIPRatioCbx;

	internal ComboBox PIPLocCbx;

	internal Border PIPPBPSelected;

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

	internal StackPanel InfoOnScreenPanel;

	internal CheckBox InfoOnScreenCbx;

	internal StackPanel HDMICECPanel;

	internal CheckBox HDMICECCbx;

	internal StackPanel PowerLEDPanel;

	internal CheckBox PowerLEDCbx;

	internal StackPanel UltraLowPowerPanel;

	internal CheckBox UltraLowPowerCbx;

	internal StackPanel TypeCDPChargerPanel;

	internal CheckBox TypeCPDChargeCbx;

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

	public SyncPageControl_Long()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		InitializeComponent();
	}

	public void Init()
	{
		viewModel = new AIMenuViewModel();
		viewModel.Init();
		((FrameworkElement)this).DataContext = viewModel;
		viewModel.OnAppDetected += ViewModel_OnAppDetected;
		viewModel.OnMenuProfileApplyDone += ViewModel_OnMenuProfileApplyDone;
		viewModel.OnSetLongCMD += ViewModel_OnSetLongCMD;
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

	private void ViewModel_OnSetLongCMD()
	{
		if (this.OnProfileApplyDone != null)
		{
			this.OnProfileApplyDone(null, null);
		}
		viewModel.SendStatusMessageToClient(Unit.RemoteStatus.Check, Package.ConnectType.ServerAckProfileDone, CommandType.None, "");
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

	public void SetCurrentControlType()
	{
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
		UpdateModeRbtns();
		UpdateUI_Mode();
		UpdateUI_CheckFunction();
		UpdateUI_FunctionText();
		UpdateUI_MutilLanguage();
		viewModel.GetCurentModel();
		((UIElement)MysticLightPanel).Visibility = (Visibility)0;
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
			viewModel.CurProfile.CurMode.CmdValue = ConvertFactory.GetInstance().ConvertModeTypeToIndex(PageFactory.ModeType.User);
			viewModel.LoadModeTemplate(PageFactory.ModeType.User);
			viewModel.SyncProfileBehavior();
			if (((UIElement)ImportBtn).IsEnabled || ((UIElement)ExportBtn).IsEnabled)
			{
				((UIElement)ImportBtn).IsEnabled = false;
				((UIElement)ExportBtn).IsEnabled = false;
			}
			viewModel.ResetScreenAssistancePos(viewModel.CurProfile);
			viewModel.ResetOSDMenuPos(viewModel.CurProfile);
		}
	}

	public void UpdateResizeLayout()
	{
		if (!OnInit)
		{
			OnInit = true;
			viewModel.GetCurentModel();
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
			((UIElement)PIPPBPPanel).Visibility = (Visibility)2;
			break;
		default:
			((UIElement)PIPPBPPanel).Visibility = (Visibility)0;
			break;
		}
	}

	private void UpdateModeRbtns()
	{
		viewModel.GetCurentModel();
		((ContentControl)LowBlueCbx).Content = LanguageProvider.FindString(LanguageProvider.ResourceType.LowBlueLight);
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
		viewModel.GetCurentModel();
		((ContentControl)MPRTCbx).Content = "MPRT";
	}

	private void UpdateUI_CheckFunction()
	{
		viewModel.GetCurentModel();
		((UIElement)PBPModePanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)MPRTPanel).Visibility = (Visibility)0;
		((UIElement)HDCRPanel).Visibility = (Visibility)2;
		viewModel.GetCurentModel();
		((UIElement)AIVisionBorder).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)DSCPanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)HDMI21Panel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)OptixScopePanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)TypeCDPChargerPanel).Visibility = (Visibility)0;
		viewModel.GetCurentModel();
		((UIElement)DisplayHDRPanel).Visibility = (Visibility)0;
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
		viewModel.GetCurentModel();
		((UIElement)SmartCrosshairPanel).Visibility = (Visibility)0;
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
		profileInfo.Global.RGBBrightness.CmdValue = 80;
		profileInfo.Global.OSDTimerOut.CmdValue = 20;
		profileInfo.Global.UltraLowPower.CmdValue = 1;
		profileInfo.Gaming.Crosshair.CmdValue = 6;
		profileInfo.Gaming.WOATimeSetting.CmdValue = 0;
		profileInfo.Gaming.AICareSensorWoA.CmdValue = 1;
		profileInfo.Gaming.LOLTimeSetting.CmdValue = 10;
		profileInfo.Gaming.AICareSensorLoL.CmdValue = 1;
		profileInfo.Global.OSDPositionX = 50;
		profileInfo.Global.OSDPositionY = 4;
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
		viewModel.ProfileChange(viewModel.CurProfile.Gaming.AICrosshairSwitch.CmdType, viewModel.CurProfile.Gaming.AICrosshairSwitch.CmdValue);
	}

	private void SwitchCbx_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is CheckBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int value = Convert.ToInt32(((ToggleButton)obj).IsChecked);
		viewModel.LongCommand_Behavior((CommandType)type, value);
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
		viewModel.LongCommand_Behavior((CommandType)type, selectedIndex);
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
		int value = Convert.ToInt32(((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked);
		viewModel.ProfileChange(CommandType.GameTimer, value);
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

	private void OptixScopeSwitch_Click(object sender, RoutedEventArgs e)
	{
		viewModel.LongCommand_Behavior(CommandType.OptixScope, viewModel.CurProfile.Gaming.OptixScope.CmdValue);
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
		Slider val = (Slider)((sender is Slider) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag);
		viewModel.ProfileChange((CommandType)type, (int)((RangeBase)val).Value);
	}

	private void Color_PreviewKeyUp(object sender, KeyEventArgs e)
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
			int type = Convert.ToInt32(((FrameworkElement)val).Tag);
			viewModel.ProfileChange((CommandType)type, (int)((RangeBase)val).Value);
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
		_ = ((Selector)obj).SelectedIndex;
		int num = 0;
		if (colorCBValue != num)
		{
			viewModel.ProfileChange(viewModel.CurProfile.Image.ColorTemperauter.CmdType, viewModel.CurProfile.Image.ColorTemperauter.CmdValue);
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
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		preSelectAlarmClockIndex = num - 1;
		viewModel.CurProfile.Gaming.GameTimerSelectedIndex = num - 1;
		viewModel.CheckGameTimerSelectedChange();
	}

	private void PosXTbox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
	}

	private void ScreenSizeBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void AudioSwitchBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void DisplaySwitchBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void PIPRbtn_Checked(object sender, RoutedEventArgs e)
	{
	}

	private void PBPRbtn_Checked(object sender, RoutedEventArgs e)
	{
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
		viewModel.LongCommand_Behavior(CommandType.AdaptiveSync, viewModel.CurProfile.Gaming.AdaptiveSync.CmdValue);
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
		viewModel.LongCommand_Behavior((CommandType)type, value);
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
	}

	private void MonitorContentScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
	}

	private void UpdatePBPCustomizeBtn()
	{
	}

	private void PBPModeCustomizePopup_Opened(object sender, EventArgs e)
	{
	}

	private void PBPModeCustomizeBtnsPanel_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
	}

	private void Combobox_DropDownClosed(object sender, EventArgs e)
	{
		object obj = ((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag.ToString());
		int selectedIndex = ((Selector)obj).SelectedIndex;
		if (tempCBXvalue != selectedIndex)
		{
			viewModel.LongCommand_Behavior((CommandType)type, selectedIndex);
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
		viewModel.LongCommand_Behavior((CommandType)type, value);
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

	private void ScreenSizeCob_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		Console.WriteLine("ScreenSize:" + viewModel.CurProfile.Image.ScreenSize.CmdValue);
		viewModel.LongCommand_Behavior(CommandType.ScreenSize, viewModel.CurProfile.Image.ScreenSize.CmdValue);
		viewModel.ProfileChange(CommandType.ScreenSize, viewModel.CurProfile.Image.ScreenSize.CmdValue);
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
			viewModel.CurProfile.CurMode.CmdValue = ConvertFactory.GetInstance().ConvertModeTypeToIndex(PageFactory.ModeType.User);
			viewModel.SyncProfileBehavior();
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

	private void Crosshair_Click(object sender, RoutedEventArgs e)
	{
		if (settingStatus != SettingStatus.Running)
		{
			int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
			if (previewCrosshairSelected != num)
			{
				previewCrosshairSelected = num;
				viewModel.CurProfile.Gaming.Crosshair.CmdValue = num - 1;
				viewModel.ProfileChange(viewModel.CurProfile.Gaming.Crosshair.CmdType, viewModel.CurProfile.Gaming.Crosshair.CmdValue);
			}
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
			viewModel.CurProfile.CurMode.CmdValue = ConvertFactory.GetInstance().ConvertModeTypeToIndex(modeType);
			viewModel.LoadModeDefaultTemplate(modeType);
			viewModel.CurProfile.Global.RGBBrightness.CmdValue = 80;
			viewModel.CurProfile.Global.OSDTimerOut.CmdValue = 20;
			viewModel.CurProfile.Global.UltraLowPower.CmdValue = 1;
			viewModel.CurProfile.Gaming.Crosshair.CmdValue = 6;
			viewModel.CurProfile.Gaming.WOATimeSetting.CmdValue = 0;
			viewModel.CurProfile.Gaming.AICareSensorWoA.CmdValue = 1;
			viewModel.CurProfile.Gaming.LOLTimeSetting.CmdValue = 10;
			viewModel.CurProfile.Gaming.AICareSensorLoL.CmdValue = 1;
			viewModel.CurProfile.Global.OSDPositionX = 50;
			viewModel.CurProfile.Global.OSDPositionY = 4;
			viewModel.SyncProfileBehavior();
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
	}

	private void AINContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)AINContext).ActualWidth < 1095.0 && !viewModel.AINWarp)
		{
			viewModel.AINWarp = true;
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
		if (((FrameworkElement)GFFunctions).ActualWidth < 790.0 && !viewModel.GFWarp)
		{
			viewModel.GFWarp = true;
			Grid.SetRow((UIElement)(object)OptixScopePanel, 1);
			Grid.SetColumn((UIElement)(object)OptixScopePanel, 0);
			Grid.SetColumnSpan((UIElement)(object)OptixScopePanel, 2);
			Grid.SetColumnSpan((UIElement)(object)GFSettings, 2);
		}
		else if (((FrameworkElement)GFFunctions).ActualWidth >= 790.0 && viewModel.GFWarp)
		{
			viewModel.GFWarp = false;
			Grid.SetRow((UIElement)(object)OptixScopePanel, 0);
			Grid.SetColumn((UIElement)(object)OptixScopePanel, 1);
			Grid.SetColumnSpan((UIElement)(object)OptixScopePanel, 1);
			Grid.SetColumnSpan((UIElement)(object)GFSettings, 1);
		}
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

	private void ModeSetting1_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)ModeSetting1).ActualWidth < 770.0 && !viewModel.ImageWarp)
		{
			viewModel.ImageWarp = true;
			Grid.SetRow((UIElement)(object)SixAxisSliderPanel, 1);
			Grid.SetColumn((UIElement)(object)SixAxisSliderPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)SixAxisSliderPanel, 2);
			Grid.SetColumnSpan((UIElement)(object)ImageAdjustment, 2);
		}
		else if (((FrameworkElement)ModeSetting1).ActualWidth >= 770.0 && viewModel.ImageWarp)
		{
			viewModel.ImageWarp = false;
			Grid.SetRow((UIElement)(object)SixAxisSliderPanel, 0);
			Grid.SetColumn((UIElement)(object)SixAxisSliderPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)SixAxisSliderPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)ImageAdjustment, 1);
		}
	}

	private void ImageSlider_SizeChanged(object sender, SizeChangedEventArgs e)
	{
	}

	private void PXPContext_SizeChanged(object sender, SizeChangedEventArgs e)
	{
	}

	private void NonAppBtn_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnShowAddAppPanel != null)
		{
			this.OnShowAddAppPanel(null, null);
		}
	}

	private void CrosshairColorR_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		switch ((CommandType)Convert.ToInt32(((FrameworkElement)((sender is Slider) ? sender : null)).Tag))
		{
		case CommandType.AICrosshairColorR:
			viewModel.ProfileChange(viewModel.CurProfile.Gaming.AICrosshairColorR.CmdType, viewModel.CurProfile.Gaming.AICrosshairColorR.CmdValue);
			break;
		case CommandType.AICrosshairColorG:
			viewModel.ProfileChange(viewModel.CurProfile.Gaming.AICrosshairColorG.CmdType, viewModel.CurProfile.Gaming.AICrosshairColorG.CmdValue);
			break;
		case CommandType.AICrosshairColorB:
			viewModel.ProfileChange(viewModel.CurProfile.Gaming.AICrosshairColorB.CmdType, viewModel.CurProfile.Gaming.AICrosshairColorB.CmdValue);
			break;
		}
	}

	private void CrosshairColorR_PreviewKeyUp(object sender, KeyEventArgs e)
	{
	}

	private void ShowPIPBtn_Checked(object sender, RoutedEventArgs e)
	{
	}

	private void ShowPBPBtn_Checked(object sender, RoutedEventArgs e)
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

	private void OSDPositionReset_Click(object sender, RoutedEventArgs e)
	{
		viewModel.ResetOSDMenuPos(viewModel.CurProfile);
		viewModel.CheckCustomPositionXChange(CommandType.OSDPosition);
		viewModel.CheckCustomPositionYChange(CommandType.OSDPosition);
	}

	private void DualModeRadioButton_Click(object sender, RoutedEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		if (previewDualModeSelected != num)
		{
			previewDualModeSelected = num;
			((ContentControl)val).Content.ToString();
			viewModel.LongCommand_Behavior(CommandType.AIDualMode, num);
			viewModel.ProfileChange(CommandType.AIDualMode, num);
		}
	}

	private void DualModeRadioButton_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag.ToString());
		if (previewDualModeSelected == -1)
		{
			previewDualModeSelected = num;
		}
	}

	private void Crosshair_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewCrosshairSelected == -1)
		{
			previewCrosshairSelected = num;
		}
	}

	private void AICrosshairColor_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewAICrosshairColorSelected == -1)
		{
			previewAICrosshairColorSelected = num;
		}
	}

	private void CrosshairIconSize_Click(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewAICrosshairSizeSelected != num)
		{
			viewModel.ChangeCrosshairCustomLocMaxValue(previewAICrosshairSizeSelected);
			previewAICrosshairSizeSelected = num;
			viewModel.CurProfile.Gaming.AICrosshairIconSize.CmdValue = num;
			viewModel.ProfileChange(viewModel.CurProfile.Gaming.AICrosshairIconSize.CmdType, viewModel.CurProfile.Gaming.AICrosshairIconSize.CmdValue);
		}
	}

	private void CrosshairIconSize_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewAICrosshairSizeSelected == -1)
		{
			previewAICrosshairSizeSelected = num;
		}
	}

	private void AIBrightnessList_Checked(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewAIBrightnessSelected == -1)
		{
			previewAIBrightnessSelected = num;
		}
	}

	private void OptixScopeRadioButton_Click(object sender, RoutedEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		if (((ToggleButton)val).IsChecked != true)
		{
			Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
			((ContentControl)val).Content.ToString();
			viewModel.ProfileChange(viewModel.CurProfile.Gaming.OptixScopeRatio.CmdType, viewModel.CurProfile.Gaming.OptixScopeRatio.CmdValue);
		}
	}

	private void OptixScopeRadioButton_Checked(object sender, RoutedEventArgs e)
	{
	}

	private void RadioButton_PreviewMouseLeftButtonDown(object sender, RoutedEventArgs e)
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

	private void AIBrightnessList_Click(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewAIBrightnessSelected != num)
		{
			previewAIBrightnessSelected = num;
			viewModel.CurProfile.Gaming.AIBrightness.CmdValue = num;
			viewModel.ProfileChange(viewModel.CurProfile.Gaming.AIBrightness.CmdType, viewModel.CurProfile.Gaming.AIBrightness.CmdValue);
		}
	}

	private void AICrosshairColor_Click(object sender, RoutedEventArgs e)
	{
		int num = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag);
		if (previewAICrosshairColorSelected != num)
		{
			previewAICrosshairColorSelected = num;
			viewModel.CurProfile.Gaming.AICrosshairColor.CmdValue = num;
			viewModel.ProfileChange(viewModel.CurProfile.Gaming.AICrosshairColor.CmdType, viewModel.CurProfile.Gaming.AICrosshairColor.CmdValue);
		}
	}

	private void RadioButton_Click_2(object sender, RoutedEventArgs e)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/tabpage/control/aimenu/syncpagecontrol_long.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Expected O, but got Unknown
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Expected O, but got Unknown
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Expected O, but got Unknown
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Expected O, but got Unknown
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Expected O, but got Unknown
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Expected O, but got Unknown
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Expected O, but got Unknown
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Expected O, but got Unknown
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Expected O, but got Unknown
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Expected O, but got Unknown
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Expected O, but got Unknown
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Expected O, but got Unknown
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Expected O, but got Unknown
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Expected O, but got Unknown
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Expected O, but got Unknown
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Expected O, but got Unknown
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Expected O, but got Unknown
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Expected O, but got Unknown
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Expected O, but got Unknown
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Expected O, but got Unknown
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Expected O, but got Unknown
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Expected O, but got Unknown
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Expected O, but got Unknown
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Expected O, but got Unknown
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Expected O, but got Unknown
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Expected O, but got Unknown
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Expected O, but got Unknown
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Expected O, but got Unknown
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Expected O, but got Unknown
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Expected O, but got Unknown
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Expected O, but got Unknown
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Expected O, but got Unknown
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Expected O, but got Unknown
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Expected O, but got Unknown
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Expected O, but got Unknown
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Expected O, but got Unknown
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Expected O, but got Unknown
		//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Expected O, but got Unknown
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Expected O, but got Unknown
		//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Expected O, but got Unknown
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Expected O, but got Unknown
		//IL_070b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Expected O, but got Unknown
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Expected O, but got Unknown
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Expected O, but got Unknown
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Expected O, but got Unknown
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_0753: Expected O, but got Unknown
		//IL_0755: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Expected O, but got Unknown
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0778: Expected O, but got Unknown
		//IL_0785: Unknown result type (might be due to invalid IL or missing references)
		//IL_078f: Expected O, but got Unknown
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Expected O, but got Unknown
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Expected O, but got Unknown
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Expected O, but got Unknown
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Expected O, but got Unknown
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Expected O, but got Unknown
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Expected O, but got Unknown
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Expected O, but got Unknown
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Expected O, but got Unknown
		//IL_082c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0836: Expected O, but got Unknown
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Expected O, but got Unknown
		//IL_0846: Unknown result type (might be due to invalid IL or missing references)
		//IL_0850: Expected O, but got Unknown
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Expected O, but got Unknown
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Expected O, but got Unknown
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Expected O, but got Unknown
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_088e: Expected O, but got Unknown
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Expected O, but got Unknown
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Expected O, but got Unknown
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d3: Expected O, but got Unknown
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Expected O, but got Unknown
		//IL_091b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Expected O, but got Unknown
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Expected O, but got Unknown
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_0940: Unknown result type (might be due to invalid IL or missing references)
		//IL_094a: Expected O, but got Unknown
		//IL_094d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0957: Expected O, but got Unknown
		//IL_0964: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Expected O, but got Unknown
		//IL_097b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0985: Expected O, but got Unknown
		//IL_0988: Unknown result type (might be due to invalid IL or missing references)
		//IL_0992: Expected O, but got Unknown
		//IL_099f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Expected O, but got Unknown
		//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b6: Expected O, but got Unknown
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ce: Expected O, but got Unknown
		//IL_09d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09db: Expected O, but got Unknown
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f2: Expected O, but got Unknown
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Expected O, but got Unknown
		//IL_0a0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a16: Expected O, but got Unknown
		//IL_0a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2d: Expected O, but got Unknown
		//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3a: Expected O, but got Unknown
		//IL_0a3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a47: Expected O, but got Unknown
		//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a54: Expected O, but got Unknown
		//IL_0a57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a61: Expected O, but got Unknown
		//IL_0a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a79: Expected O, but got Unknown
		//IL_0a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a86: Expected O, but got Unknown
		//IL_0a93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9d: Expected O, but got Unknown
		//IL_0aaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab4: Expected O, but got Unknown
		//IL_0ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acb: Expected O, but got Unknown
		//IL_0ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad8: Expected O, but got Unknown
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae5: Expected O, but got Unknown
		//IL_0af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afc: Expected O, but got Unknown
		//IL_0aff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b09: Expected O, but got Unknown
		//IL_0b0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b16: Expected O, but got Unknown
		//IL_0b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2d: Expected O, but got Unknown
		//IL_0b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b44: Expected O, but got Unknown
		//IL_0b51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5b: Expected O, but got Unknown
		//IL_0b8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b96: Expected O, but got Unknown
		//IL_0b99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba3: Expected O, but got Unknown
		//IL_0bb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bba: Expected O, but got Unknown
		//IL_0bc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd1: Expected O, but got Unknown
		//IL_0bde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be8: Expected O, but got Unknown
		//IL_0bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bff: Expected O, but got Unknown
		//IL_0c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0c: Expected O, but got Unknown
		//IL_0c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c23: Expected O, but got Unknown
		//IL_0c26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c30: Expected O, but got Unknown
		//IL_0c3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c47: Expected O, but got Unknown
		//IL_0c4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c54: Expected O, but got Unknown
		//IL_0c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6b: Expected O, but got Unknown
		//IL_0c6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c78: Expected O, but got Unknown
		//IL_0c7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c85: Expected O, but got Unknown
		//IL_0c88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c92: Expected O, but got Unknown
		//IL_0c95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9f: Expected O, but got Unknown
		//IL_0cac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb6: Expected O, but got Unknown
		//IL_0cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccd: Expected O, but got Unknown
		//IL_0cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce4: Expected O, but got Unknown
		//IL_0ce7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf1: Expected O, but got Unknown
		//IL_0cf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfe: Expected O, but got Unknown
		//IL_0d0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d15: Expected O, but got Unknown
		//IL_0d22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2c: Expected O, but got Unknown
		//IL_0d5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d67: Expected O, but got Unknown
		//IL_0d6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d74: Expected O, but got Unknown
		//IL_0d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8b: Expected O, but got Unknown
		//IL_0d98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da2: Expected O, but got Unknown
		//IL_0dd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddd: Expected O, but got Unknown
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dea: Expected O, but got Unknown
		//IL_0ded: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df7: Expected O, but got Unknown
		//IL_0e04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0e: Expected O, but got Unknown
		//IL_0e11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1b: Expected O, but got Unknown
		//IL_0e28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e32: Expected O, but got Unknown
		//IL_0e35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3f: Expected O, but got Unknown
		//IL_0e42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4c: Expected O, but got Unknown
		//IL_0e59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e63: Expected O, but got Unknown
		//IL_0e66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e70: Expected O, but got Unknown
		//IL_0e73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7d: Expected O, but got Unknown
		//IL_0e80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8a: Expected O, but got Unknown
		//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea1: Expected O, but got Unknown
		//IL_0ea4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eae: Expected O, but got Unknown
		//IL_0ebb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec5: Expected O, but got Unknown
		//IL_0ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed2: Expected O, but got Unknown
		//IL_0edf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee9: Expected O, but got Unknown
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef6: Expected O, but got Unknown
		//IL_0f03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0d: Expected O, but got Unknown
		//IL_0f10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1a: Expected O, but got Unknown
		//IL_0f1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f27: Expected O, but got Unknown
		//IL_0f2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f34: Expected O, but got Unknown
		//IL_0f41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4b: Expected O, but got Unknown
		//IL_0f4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f58: Expected O, but got Unknown
		//IL_0f5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f65: Expected O, but got Unknown
		//IL_0f68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f72: Expected O, but got Unknown
		//IL_0f7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f89: Expected O, but got Unknown
		//IL_0f96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa0: Expected O, but got Unknown
		//IL_0fad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb7: Expected O, but got Unknown
		//IL_0fc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fce: Expected O, but got Unknown
		//IL_0fd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdb: Expected O, but got Unknown
		//IL_0fe8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff2: Expected O, but got Unknown
		//IL_0ff5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fff: Expected O, but got Unknown
		//IL_1002: Unknown result type (might be due to invalid IL or missing references)
		//IL_100c: Expected O, but got Unknown
		//IL_1019: Unknown result type (might be due to invalid IL or missing references)
		//IL_1023: Expected O, but got Unknown
		//IL_1026: Unknown result type (might be due to invalid IL or missing references)
		//IL_1030: Expected O, but got Unknown
		//IL_103d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1047: Expected O, but got Unknown
		//IL_104a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1054: Expected O, but got Unknown
		//IL_1057: Unknown result type (might be due to invalid IL or missing references)
		//IL_1061: Expected O, but got Unknown
		//IL_1063: Unknown result type (might be due to invalid IL or missing references)
		//IL_106f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1079: Expected O, but got Unknown
		//IL_107a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1086: Unknown result type (might be due to invalid IL or missing references)
		//IL_1090: Expected O, but got Unknown
		//IL_1091: Unknown result type (might be due to invalid IL or missing references)
		//IL_109d: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a7: Expected O, but got Unknown
		//IL_10aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b4: Expected O, but got Unknown
		//IL_10b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cc: Expected O, but got Unknown
		//IL_10cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e3: Expected O, but got Unknown
		//IL_10e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fa: Expected O, but got Unknown
		//IL_10fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1107: Expected O, but got Unknown
		//IL_1109: Unknown result type (might be due to invalid IL or missing references)
		//IL_1115: Unknown result type (might be due to invalid IL or missing references)
		//IL_111f: Expected O, but got Unknown
		//IL_1120: Unknown result type (might be due to invalid IL or missing references)
		//IL_112c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1136: Expected O, but got Unknown
		//IL_1137: Unknown result type (might be due to invalid IL or missing references)
		//IL_1143: Unknown result type (might be due to invalid IL or missing references)
		//IL_114d: Expected O, but got Unknown
		//IL_114f: Unknown result type (might be due to invalid IL or missing references)
		//IL_115b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1165: Expected O, but got Unknown
		//IL_1166: Unknown result type (might be due to invalid IL or missing references)
		//IL_1172: Unknown result type (might be due to invalid IL or missing references)
		//IL_117c: Expected O, but got Unknown
		//IL_117d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1189: Unknown result type (might be due to invalid IL or missing references)
		//IL_1193: Expected O, but got Unknown
		//IL_1196: Unknown result type (might be due to invalid IL or missing references)
		//IL_11a0: Expected O, but got Unknown
		//IL_11a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ad: Expected O, but got Unknown
		//IL_11ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c4: Expected O, but got Unknown
		//IL_11c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d1: Expected O, but got Unknown
		//IL_11d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11df: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e9: Expected O, but got Unknown
		//IL_11ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1200: Expected O, but got Unknown
		//IL_1202: Unknown result type (might be due to invalid IL or missing references)
		//IL_120e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1218: Expected O, but got Unknown
		//IL_1219: Unknown result type (might be due to invalid IL or missing references)
		//IL_1225: Unknown result type (might be due to invalid IL or missing references)
		//IL_122f: Expected O, but got Unknown
		//IL_1231: Unknown result type (might be due to invalid IL or missing references)
		//IL_123d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1247: Expected O, but got Unknown
		//IL_1248: Unknown result type (might be due to invalid IL or missing references)
		//IL_1254: Unknown result type (might be due to invalid IL or missing references)
		//IL_125e: Expected O, but got Unknown
		//IL_1260: Unknown result type (might be due to invalid IL or missing references)
		//IL_126c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1276: Expected O, but got Unknown
		//IL_1277: Unknown result type (might be due to invalid IL or missing references)
		//IL_1283: Unknown result type (might be due to invalid IL or missing references)
		//IL_128d: Expected O, but got Unknown
		//IL_128f: Unknown result type (might be due to invalid IL or missing references)
		//IL_129b: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a5: Expected O, but got Unknown
		//IL_12a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12bc: Expected O, but got Unknown
		//IL_12be: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d4: Expected O, but got Unknown
		//IL_12d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12eb: Expected O, but got Unknown
		//IL_12ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f8: Expected O, but got Unknown
		//IL_12fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1305: Expected O, but got Unknown
		//IL_1308: Unknown result type (might be due to invalid IL or missing references)
		//IL_1312: Expected O, but got Unknown
		//IL_131f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1329: Expected O, but got Unknown
		//IL_1336: Unknown result type (might be due to invalid IL or missing references)
		//IL_1340: Expected O, but got Unknown
		//IL_1371: Unknown result type (might be due to invalid IL or missing references)
		//IL_137b: Expected O, but got Unknown
		//IL_1388: Unknown result type (might be due to invalid IL or missing references)
		//IL_1392: Expected O, but got Unknown
		//IL_139f: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a9: Expected O, but got Unknown
		//IL_13b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c0: Expected O, but got Unknown
		//IL_13f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fb: Expected O, but got Unknown
		//IL_13fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1409: Unknown result type (might be due to invalid IL or missing references)
		//IL_1413: Expected O, but got Unknown
		//IL_1416: Unknown result type (might be due to invalid IL or missing references)
		//IL_1420: Expected O, but got Unknown
		//IL_142d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1437: Expected O, but got Unknown
		//IL_1444: Unknown result type (might be due to invalid IL or missing references)
		//IL_144e: Expected O, but got Unknown
		//IL_1451: Unknown result type (might be due to invalid IL or missing references)
		//IL_145b: Expected O, but got Unknown
		//IL_1468: Unknown result type (might be due to invalid IL or missing references)
		//IL_1472: Expected O, but got Unknown
		//IL_147f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1489: Expected O, but got Unknown
		//IL_148c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1496: Expected O, but got Unknown
		//IL_14a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ad: Expected O, but got Unknown
		//IL_14ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c4: Expected O, but got Unknown
		//IL_14c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d1: Expected O, but got Unknown
		//IL_14de: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e8: Expected O, but got Unknown
		//IL_14f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ff: Expected O, but got Unknown
		//IL_1530: Unknown result type (might be due to invalid IL or missing references)
		//IL_153a: Expected O, but got Unknown
		//IL_153d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1547: Expected O, but got Unknown
		//IL_1554: Unknown result type (might be due to invalid IL or missing references)
		//IL_155e: Expected O, but got Unknown
		//IL_1561: Unknown result type (might be due to invalid IL or missing references)
		//IL_156b: Expected O, but got Unknown
		//IL_156e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1578: Expected O, but got Unknown
		//IL_1585: Unknown result type (might be due to invalid IL or missing references)
		//IL_158f: Expected O, but got Unknown
		//IL_1592: Unknown result type (might be due to invalid IL or missing references)
		//IL_159c: Expected O, but got Unknown
		//IL_159f: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a9: Expected O, but got Unknown
		//IL_15b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c0: Expected O, but got Unknown
		//IL_15cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d7: Expected O, but got Unknown
		//IL_15e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ee: Expected O, but got Unknown
		//IL_15fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1605: Expected O, but got Unknown
		//IL_1608: Unknown result type (might be due to invalid IL or missing references)
		//IL_1612: Expected O, but got Unknown
		//IL_161f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1629: Expected O, but got Unknown
		//IL_162c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1636: Expected O, but got Unknown
		//IL_1643: Unknown result type (might be due to invalid IL or missing references)
		//IL_164d: Expected O, but got Unknown
		//IL_1650: Unknown result type (might be due to invalid IL or missing references)
		//IL_165a: Expected O, but got Unknown
		//IL_1667: Unknown result type (might be due to invalid IL or missing references)
		//IL_1671: Expected O, but got Unknown
		//IL_1674: Unknown result type (might be due to invalid IL or missing references)
		//IL_167e: Expected O, but got Unknown
		//IL_168b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1695: Expected O, but got Unknown
		//IL_1698: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a2: Expected O, but got Unknown
		//IL_16a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_16af: Expected O, but got Unknown
		//IL_16bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c6: Expected O, but got Unknown
		//IL_16d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16dd: Expected O, but got Unknown
		//IL_170e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1718: Expected O, but got Unknown
		//IL_171b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1725: Expected O, but got Unknown
		//IL_1732: Unknown result type (might be due to invalid IL or missing references)
		//IL_173c: Expected O, but got Unknown
		//IL_1749: Unknown result type (might be due to invalid IL or missing references)
		//IL_1753: Expected O, but got Unknown
		//IL_1784: Unknown result type (might be due to invalid IL or missing references)
		//IL_178e: Expected O, but got Unknown
		//IL_1791: Unknown result type (might be due to invalid IL or missing references)
		//IL_179b: Expected O, but got Unknown
		//IL_17a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b2: Expected O, but got Unknown
		//IL_17bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c9: Expected O, but got Unknown
		//IL_17fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1804: Expected O, but got Unknown
		//IL_1811: Unknown result type (might be due to invalid IL or missing references)
		//IL_181b: Expected O, but got Unknown
		//IL_1828: Unknown result type (might be due to invalid IL or missing references)
		//IL_1832: Expected O, but got Unknown
		//IL_1863: Unknown result type (might be due to invalid IL or missing references)
		//IL_186d: Expected O, but got Unknown
		//IL_187a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1884: Expected O, but got Unknown
		//IL_1891: Unknown result type (might be due to invalid IL or missing references)
		//IL_189b: Expected O, but got Unknown
		//IL_18cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d6: Expected O, but got Unknown
		//IL_18e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ed: Expected O, but got Unknown
		//IL_18fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1904: Expected O, but got Unknown
		//IL_1935: Unknown result type (might be due to invalid IL or missing references)
		//IL_193f: Expected O, but got Unknown
		//IL_1942: Unknown result type (might be due to invalid IL or missing references)
		//IL_194c: Expected O, but got Unknown
		//IL_1959: Unknown result type (might be due to invalid IL or missing references)
		//IL_1963: Expected O, but got Unknown
		//IL_1970: Unknown result type (might be due to invalid IL or missing references)
		//IL_197a: Expected O, but got Unknown
		//IL_1987: Unknown result type (might be due to invalid IL or missing references)
		//IL_1991: Expected O, but got Unknown
		//IL_199e: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a8: Expected O, but got Unknown
		//IL_19ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b5: Expected O, but got Unknown
		//IL_19c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19cc: Expected O, but got Unknown
		//IL_19cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d9: Expected O, but got Unknown
		//IL_19e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f0: Expected O, but got Unknown
		//IL_19f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_19fd: Expected O, but got Unknown
		//IL_1a00: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a0a: Expected O, but got Unknown
		//IL_1a0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a17: Expected O, but got Unknown
		//IL_1a24: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a2e: Expected O, but got Unknown
		//IL_1a3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a45: Expected O, but got Unknown
		//IL_1a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a5c: Expected O, but got Unknown
		//IL_1a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a97: Expected O, but got Unknown
		//IL_1a9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aa4: Expected O, but got Unknown
		//IL_1ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abb: Expected O, but got Unknown
		//IL_1ac8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad2: Expected O, but got Unknown
		//IL_1adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae9: Expected O, but got Unknown
		//IL_1b1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b24: Expected O, but got Unknown
		//IL_1b31: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b3b: Expected O, but got Unknown
		//IL_1b48: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b52: Expected O, but got Unknown
		//IL_1b5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b69: Expected O, but got Unknown
		//IL_1b9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba4: Expected O, but got Unknown
		//IL_1ba7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb1: Expected O, but got Unknown
		//IL_1bb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bbe: Expected O, but got Unknown
		//IL_1bcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd5: Expected O, but got Unknown
		//IL_1be2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bec: Expected O, but got Unknown
		//IL_1bf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c03: Expected O, but got Unknown
		//IL_1c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3e: Expected O, but got Unknown
		//IL_1c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c55: Expected O, but got Unknown
		//IL_1c62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6c: Expected O, but got Unknown
		//IL_1c79: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c83: Expected O, but got Unknown
		//IL_1cb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cbe: Expected O, but got Unknown
		//IL_1cc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ccb: Expected O, but got Unknown
		//IL_1cce: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd8: Expected O, but got Unknown
		//IL_1ce5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cef: Expected O, but got Unknown
		//IL_1cf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfc: Expected O, but got Unknown
		//IL_1cff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d09: Expected O, but got Unknown
		//IL_1d16: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d20: Expected O, but got Unknown
		//IL_1d23: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d2d: Expected O, but got Unknown
		//IL_1d30: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d3a: Expected O, but got Unknown
		//IL_1d47: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d51: Expected O, but got Unknown
		//IL_1d54: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d5e: Expected O, but got Unknown
		//IL_1d61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d6b: Expected O, but got Unknown
		//IL_1d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d82: Expected O, but got Unknown
		//IL_1d85: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8f: Expected O, but got Unknown
		//IL_1d92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d9c: Expected O, but got Unknown
		//IL_1da9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1db3: Expected O, but got Unknown
		//IL_1db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dc0: Expected O, but got Unknown
		//IL_1dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dcd: Expected O, but got Unknown
		//IL_1dd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dda: Expected O, but got Unknown
		//IL_1de7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df1: Expected O, but got Unknown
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
		case 27:
			CrosshairVPanel = (ListView)target;
			break;
		case 30:
			SmartCrosshairColorList = (ListView)target;
			break;
		case 31:
			CrosshairColorCustomBtn = (ToggleButton)target;
			break;
		case 32:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 33:
			CrosshairColorR = (Slider)target;
			((UIElement)CrosshairColorR).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(CrosshairColorR_PreviewMouseLeftButtonUp);
			((UIElement)CrosshairColorR).PreviewKeyUp += new KeyEventHandler(CrosshairColorR_PreviewKeyUp);
			break;
		case 34:
			CrosshairColorG = (Slider)target;
			((UIElement)CrosshairColorG).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(CrosshairColorR_PreviewMouseLeftButtonUp);
			((UIElement)CrosshairColorG).PreviewKeyUp += new KeyEventHandler(CrosshairColorR_PreviewKeyUp);
			break;
		case 35:
			CrosshairColorB = (Slider)target;
			((UIElement)CrosshairColorB).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(CrosshairColorR_PreviewMouseLeftButtonUp);
			((UIElement)CrosshairColorB).PreviewKeyUp += new KeyEventHandler(CrosshairColorR_PreviewKeyUp);
			break;
		case 51:
			CrosshairIconSizePanel = (StackPanel)target;
			break;
		case 53:
			CrosshairIconSizeList = (ListView)target;
			break;
		case 54:
			AINBorder = (Border)target;
			break;
		case 55:
			AIFunction1 = (StackPanel)target;
			break;
		case 56:
			AICareSensorBorder = (StackPanel)target;
			break;
		case 57:
			AICareSensorCbx = (CheckBox)target;
			((ButtonBase)AICareSensorCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 58:
			AICareSensorActiveModeCbx = (ComboBox)target;
			((UIElement)AICareSensorActiveModeCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)AICareSensorActiveModeCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)AICareSensorActiveModeCbx).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			AICareSensorActiveModeCbx.DropDownOpened += Combobox_DropDownOpened;
			AICareSensorActiveModeCbx.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 59:
			WoACbx = (CheckBox)target;
			((ButtonBase)WoACbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 60:
			WoACustomBtn = (ToggleButton)target;
			break;
		case 61:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 62:
			WOATimeSettingCustom = (Slider)target;
			((UIElement)WOATimeSettingCustom).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)WOATimeSettingCustom).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 63:
			LoLCbx = (CheckBox)target;
			((ButtonBase)LoLCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 64:
			LoLCustomBtn = (ToggleButton)target;
			break;
		case 65:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 66:
			LOLTimeSettingCustom = (Slider)target;
			((UIElement)LOLTimeSettingCustom).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)LOLTimeSettingCustom).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 67:
			AdaptiveDimCbx = (CheckBox)target;
			((ButtonBase)AdaptiveDimCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 68:
			AIFunction2 = (StackPanel)target;
			break;
		case 70:
			AIBrightnessPanel = (StackPanel)target;
			break;
		case 72:
			AIBrightnessList = (ListView)target;
			break;
		case 73:
			AIBrightnessCustomBtn = (ToggleButton)target;
			break;
		case 74:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 75:
			AIBrightnessCustom = (Slider)target;
			((UIElement)AIBrightnessCustom).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)AIBrightnessCustom).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)AIBrightnessCustom).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 76:
			AILightSensorBorder = (StackPanel)target;
			break;
		case 77:
			AILightSensorCbx = (CheckBox)target;
			((ButtonBase)AILightSensorCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 78:
			AIVisionBorder = (StackPanel)target;
			break;
		case 79:
			AIVisionCbx = (ComboBox)target;
			((UIElement)AIVisionCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)AIVisionCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)AIVisionCbx).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			AIVisionCbx.DropDownOpened += Combobox_DropDownOpened;
			AIVisionCbx.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 80:
			AINSelected = (Border)target;
			break;
		case 81:
			GamingFeaturePanel = (Grid)target;
			((UIElement)GamingFeaturePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)GamingFeaturePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)GamingFeaturePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)GamingFeaturePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 82:
			GFTB = (ToggleButton)target;
			((ButtonBase)GFTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 83:
			GFContext = (Grid)target;
			((FrameworkElement)GFContext).SizeChanged += new SizeChangedEventHandler(GFContext_SizeChanged);
			break;
		case 84:
			GFFunctions = (Grid)target;
			((FrameworkElement)GFFunctions).SizeChanged += new SizeChangedEventHandler(GFFunctions_SizeChanged);
			break;
		case 85:
			GFSettings = (Grid)target;
			break;
		case 86:
			GF1ComboboxPanel = (StackPanel)target;
			break;
		case 87:
			ScreenSizePanel = (StackPanel)target;
			break;
		case 88:
			ScreenSizeCob = (ComboBox)target;
			((UIElement)ScreenSizeCob).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ScreenSizeCob).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((Selector)ScreenSizeCob).SelectionChanged += new SelectionChangedEventHandler(ScreenSizeCob_SelectionChanged);
			break;
		case 89:
			HDMI21Panel = (StackPanel)target;
			break;
		case 90:
			HDMIFunctionCombobox = (ComboBox)target;
			((UIElement)HDMIFunctionCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)HDMIFunctionCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			HDMIFunctionCombobox.DropDownOpened += Combobox_DropDownOpened;
			HDMIFunctionCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 91:
			DisplayHDRPanel = (StackPanel)target;
			break;
		case 92:
			DisplayHDRCombobox = (ComboBox)target;
			((UIElement)DisplayHDRCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)DisplayHDRCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			DisplayHDRCombobox.DropDownOpened += Combobox_DropDownOpened;
			DisplayHDRCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 93:
			GF1SwitchPanel = (StackPanel)target;
			break;
		case 94:
			MPRTPanel = (StackPanel)target;
			break;
		case 95:
			MPRTCbx = (CheckBox)target;
			((ButtonBase)MPRTCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 96:
			AdaptiveSyncBtn = (CheckBox)target;
			((ButtonBase)AdaptiveSyncBtn).Click += new RoutedEventHandler(AdaptiveSyncBtn_Click);
			break;
		case 97:
			DSCPanel = (Grid)target;
			break;
		case 98:
			DSCCbx = (CheckBox)target;
			((ButtonBase)DSCCbx).Click += new RoutedEventHandler(DSCCbx_Click);
			break;
		case 99:
			GFFunctions1Split = (Border)target;
			break;
		case 100:
			OptixScopePanel = (StackPanel)target;
			break;
		case 101:
			OptixScopeSwitch = (CheckBox)target;
			((ButtonBase)OptixScopeSwitch).Click += new RoutedEventHandler(OptixScopeSwitch_Click);
			break;
		case 102:
			ScopeSizeList = (ListView)target;
			((Selector)ScopeSizeList).SelectionChanged += new SelectionChangedEventHandler(ListView_SelectionChanged);
			break;
		case 103:
			ScopeRatioList = (ListView)target;
			((Selector)ScopeRatioList).SelectionChanged += new SelectionChangedEventHandler(ListView_SelectionChanged);
			break;
		case 104:
			AlarmClockSwitch = (CheckBox)target;
			((ButtonBase)AlarmClockSwitch).Click += new RoutedEventHandler(AlarmClockSwitch_Click);
			break;
		case 105:
			GameTimerRbtnList = (ListView)target;
			break;
		case 109:
			AlarmClockLocation = (ListView)target;
			break;
		case 125:
			RefreshRateLocSwitch = (CheckBox)target;
			((ButtonBase)RefreshRateLocSwitch).Click += new RoutedEventHandler(RefreshRateLocSwitch_Click);
			break;
		case 126:
			RefreshRateLocation = (ListView)target;
			break;
		case 141:
			GFSelected = (Border)target;
			break;
		case 142:
			ImagePanel = (Grid)target;
			((UIElement)ImagePanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)ImagePanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)ImagePanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)ImagePanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 143:
			ImageTB = (ToggleButton)target;
			((ButtonBase)ImageTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 144:
			MonitorPanel = (StackPanel)target;
			break;
		case 145:
			ImageContext = (Grid)target;
			((FrameworkElement)ImageContext).SizeChanged += new SizeChangedEventHandler(ImageContext_SizeChanged);
			break;
		case 146:
			ModeSetting1 = (Grid)target;
			((FrameworkElement)ModeSetting1).SizeChanged += new SizeChangedEventHandler(ModeSetting1_SizeChanged);
			break;
		case 147:
			ImageAdjustment = (StackPanel)target;
			break;
		case 148:
			BrightnessPanel = (StackPanel)target;
			break;
		case 149:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 150:
			ContrastPanel = (StackPanel)target;
			break;
		case 151:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 152:
			SharpnessPanel = (StackPanel)target;
			break;
		case 153:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 154:
			((UIElement)(Slider)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonDown);
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 155:
			ImageSplit1 = (Border)target;
			break;
		case 156:
			SixAxisSliderPanel = (Grid)target;
			((FrameworkElement)SixAxisSliderPanel).SizeChanged += new SizeChangedEventHandler(ImageSlider_SizeChanged);
			break;
		case 157:
			SixAxisColorPanel = (StackPanel)target;
			break;
		case 158:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 159:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 160:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 161:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 162:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 163:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			((UIElement)(Slider)target).PreviewKeyUp += new KeyEventHandler(Slider_PreviewKeyUp);
			break;
		case 164:
			ImageSplit2 = (Border)target;
			break;
		case 165:
			ImageCombobox = (WrapPanel)target;
			break;
		case 166:
			ImageEnhancementCombobox = (ComboBox)target;
			((UIElement)ImageEnhancementCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ImageEnhancementCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			ImageEnhancementCombobox.DropDownOpened += Combobox_DropDownOpened;
			ImageEnhancementCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 167:
			ColorTemperatureCombobox = (ComboBox)target;
			((UIElement)ColorTemperatureCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)ColorTemperatureCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)ColorTemperatureCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			ColorTemperatureCombobox.DropDownOpened += ColorTemperatureCob_DropDownOpened;
			ColorTemperatureCombobox.DropDownClosed += ColorTemperatureCob_DropDownClosed;
			break;
		case 168:
			ColorCustomBtn = (ToggleButton)target;
			break;
		case 169:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 170:
			ColorR = (Slider)target;
			((UIElement)ColorR).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Color_MouseLeftButtonUp);
			((UIElement)ColorR).PreviewKeyUp += new KeyEventHandler(Color_PreviewKeyUp);
			break;
		case 171:
			ColorG = (Slider)target;
			((UIElement)ColorG).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Color_MouseLeftButtonUp);
			((UIElement)ColorG).PreviewKeyUp += new KeyEventHandler(Color_PreviewKeyUp);
			break;
		case 172:
			ColorB = (Slider)target;
			((UIElement)ColorB).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Color_MouseLeftButtonUp);
			((UIElement)ColorB).PreviewKeyUp += new KeyEventHandler(Color_PreviewKeyUp);
			break;
		case 173:
			GammaCombobox = (ComboBox)target;
			((UIElement)GammaCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)GammaCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			GammaCombobox.DropDownOpened += Combobox_DropDownOpened;
			GammaCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 174:
			EyeCarePanel = (StackPanel)target;
			break;
		case 175:
			LowBlueCbx = (CheckBox)target;
			((ButtonBase)LowBlueCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 176:
			HDCRPanel = (StackPanel)target;
			break;
		case 177:
			HDCRCbx = (CheckBox)target;
			((ButtonBase)HDCRCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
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
			PXPContext = (Grid)target;
			((FrameworkElement)PXPContext).SizeChanged += new SizeChangedEventHandler(PXPContext_SizeChanged);
			break;
		case 184:
			ShowPIPBtn = (RadioButton)target;
			((ToggleButton)ShowPIPBtn).Checked += new RoutedEventHandler(ShowPIPBtn_Checked);
			break;
		case 185:
			ShowPBPBtn = (RadioButton)target;
			((ToggleButton)ShowPBPBtn).Checked += new RoutedEventHandler(ShowPBPBtn_Checked);
			break;
		case 186:
			PBPSettingPanel = (WrapPanel)target;
			break;
		case 187:
			PBPSourceCbx = (ComboBox)target;
			((UIElement)PBPSourceCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPSourceCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPSourceCbx.DropDownClosed += PIPSourceCombobox_DropDownClosed;
			PBPSourceCbx.DropDownOpened += PIPSourceCombobox_DropDownOpened;
			break;
		case 188:
			PBPModePanel = (StackPanel)target;
			break;
		case 189:
			PBPModeCbx = (ComboBox)target;
			((UIElement)PBPModeCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PBPModeCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PBPModeCbx.DropDownOpened += PBPModeCombobox_DropDownOpened;
			PBPModeCbx.DropDownClosed += PBPModeCombobox_DropDownClosed;
			break;
		case 190:
			PIPSettingPanel = (WrapPanel)target;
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
			PIPRatioCbx = (ComboBox)target;
			((UIElement)PIPRatioCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PIPRatioCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PIPRatioCbx.DropDownOpened += Combobox_DropDownOpened;
			PIPRatioCbx.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 194:
			PIPLocCbx = (ComboBox)target;
			((UIElement)PIPLocCbx).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)PIPLocCbx).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			PIPLocCbx.DropDownOpened += PIPLocCombobox_DropDownOpened;
			PIPLocCbx.DropDownClosed += PIPLocCombobox_DropDownClosed;
			break;
		case 208:
			PIPPBPSelected = (Border)target;
			break;
		case 209:
			SystemSettingPanel = (Grid)target;
			((UIElement)SystemSettingPanel).PreviewMouseDown += new MouseButtonEventHandler(ItemPanel_MouseDown);
			((UIElement)SystemSettingPanel).PreviewMouseUp += new MouseButtonEventHandler(ItemPanel_MouseUp);
			((UIElement)SystemSettingPanel).PreviewMouseMove += new MouseEventHandler(ItemPanel_MouseMove);
			((UIElement)SystemSettingPanel).MouseEnter += new MouseEventHandler(ItemPanel_MouseEnter);
			break;
		case 210:
			SSTB = (ToggleButton)target;
			((ButtonBase)SSTB).Click += new RoutedEventHandler(ItemToggleBtn_Click);
			break;
		case 211:
			SysContext = (Grid)target;
			((FrameworkElement)SysContext).SizeChanged += new SizeChangedEventHandler(SysContext_SizeChanged);
			break;
		case 212:
			SystemSettingCombobx = (StackPanel)target;
			break;
		case 213:
			OSDRotatePanel = (StackPanel)target;
			break;
		case 214:
			OSDRotateCombobox = (ComboBox)target;
			((UIElement)OSDRotateCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)OSDRotateCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)OSDRotateCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			OSDRotateCombobox.DropDownOpened += Combobox_DropDownOpened;
			OSDRotateCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 215:
			OSDPositionPanel = (StackPanel)target;
			break;
		case 230:
			TransparencyCombobox = (ComboBox)target;
			((UIElement)TransparencyCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)TransparencyCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)TransparencyCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			TransparencyCombobox.DropDownOpened += Combobox_DropDownOpened;
			TransparencyCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 231:
			OSDTimerOutCombobox = (ComboBox)target;
			((UIElement)OSDTimerOutCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)OSDTimerOutCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)OSDTimerOutCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			OSDTimerOutCombobox.DropDownOpened += Combobox_DropDownOpened;
			OSDTimerOutCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 232:
			SystemSettingSplit = (Border)target;
			break;
		case 233:
			MysticLightPanel = (StackPanel)target;
			break;
		case 234:
			MysticLightCombobox = (ComboBox)target;
			((UIElement)MysticLightCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)MysticLightCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)MysticLightCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			MysticLightCombobox.DropDownOpened += Combobox_DropDownOpened;
			MysticLightCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 235:
			RGBBrightnessCombobox = (ComboBox)target;
			((UIElement)RGBBrightnessCombobox).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)RGBBrightnessCombobox).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((UIElement)RGBBrightnessCombobox).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(Cob_PreviewMouseLeftButtonDown);
			RGBBrightnessCombobox.DropDownOpened += Combobox_DropDownOpened;
			RGBBrightnessCombobox.DropDownClosed += Combobox_DropDownClosed;
			break;
		case 236:
			SystemSettingSwitch = (WrapPanel)target;
			break;
		case 237:
			InfoOnScreenPanel = (StackPanel)target;
			break;
		case 238:
			InfoOnScreenCbx = (CheckBox)target;
			((ButtonBase)InfoOnScreenCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 239:
			HDMICECPanel = (StackPanel)target;
			break;
		case 240:
			HDMICECCbx = (CheckBox)target;
			((ButtonBase)HDMICECCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 241:
			PowerLEDPanel = (StackPanel)target;
			break;
		case 242:
			PowerLEDCbx = (CheckBox)target;
			((ButtonBase)PowerLEDCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 243:
			UltraLowPowerPanel = (StackPanel)target;
			break;
		case 244:
			UltraLowPowerCbx = (CheckBox)target;
			((ButtonBase)UltraLowPowerCbx).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 245:
			TypeCDPChargerPanel = (StackPanel)target;
			break;
		case 246:
			TypeCPDChargeCbx = (CheckBox)target;
			((ButtonBase)TypeCPDChargeCbx).Click += new RoutedEventHandler(TypeCPDChargeCbx_Click);
			break;
		case 247:
			SYSSelected = (Border)target;
			break;
		case 248:
			NonAppTipPanel = (Border)target;
			break;
		case 249:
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
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected O, but got Unknown
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Expected O, but got Unknown
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Expected O, but got Unknown
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Expected O, but got Unknown
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Expected O, but got Unknown
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Expected O, but got Unknown
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Expected O, but got Unknown
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Expected O, but got Unknown
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Expected O, but got Unknown
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0695: Expected O, but got Unknown
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Expected O, but got Unknown
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c4: Expected O, but got Unknown
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Expected O, but got Unknown
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f2: Expected O, but got Unknown
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Expected O, but got Unknown
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Expected O, but got Unknown
		//IL_0723: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Expected O, but got Unknown
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Expected O, but got Unknown
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Expected O, but got Unknown
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0776: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Expected O, but got Unknown
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0798: Expected O, but got Unknown
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Expected O, but got Unknown
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c7: Expected O, but got Unknown
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Expected O, but got Unknown
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f5: Expected O, but got Unknown
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Unknown result type (might be due to invalid IL or missing references)
		//IL_080d: Expected O, but got Unknown
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Expected O, but got Unknown
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Expected O, but got Unknown
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Expected O, but got Unknown
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_0861: Unknown result type (might be due to invalid IL or missing references)
		//IL_086b: Expected O, but got Unknown
		//IL_086d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0879: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Expected O, but got Unknown
		//IL_0885: Unknown result type (might be due to invalid IL or missing references)
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Expected O, but got Unknown
		//IL_089d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b3: Expected O, but got Unknown
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Expected O, but got Unknown
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Expected O, but got Unknown
		//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Expected O, but got Unknown
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_0912: Expected O, but got Unknown
		//IL_0913: Unknown result type (might be due to invalid IL or missing references)
		//IL_091f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Expected O, but got Unknown
		//IL_092a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0936: Unknown result type (might be due to invalid IL or missing references)
		//IL_0940: Expected O, but got Unknown
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_094e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0958: Expected O, but got Unknown
		//IL_095a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_0970: Expected O, but got Unknown
		//IL_0971: Unknown result type (might be due to invalid IL or missing references)
		//IL_097d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0987: Expected O, but got Unknown
		//IL_0989: Unknown result type (might be due to invalid IL or missing references)
		//IL_0995: Unknown result type (might be due to invalid IL or missing references)
		//IL_099f: Expected O, but got Unknown
		//IL_09a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b6: Expected O, but got Unknown
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ce: Expected O, but got Unknown
		//IL_09d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e6: Expected O, but got Unknown
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fe: Expected O, but got Unknown
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a15: Expected O, but got Unknown
		//IL_0a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2c: Expected O, but got Unknown
		//IL_0a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a43: Expected O, but got Unknown
		//IL_0a45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5b: Expected O, but got Unknown
		//IL_0a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a73: Expected O, but got Unknown
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Expected O, but got Unknown
		//IL_0a8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa2: Expected O, but got Unknown
		//IL_0aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab9: Expected O, but got Unknown
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Expected O, but got Unknown
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Expected O, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected O, but got Unknown
		//IL_0abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad1: Expected O, but got Unknown
		//IL_0ad3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae9: Expected O, but got Unknown
		//IL_0aeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b01: Expected O, but got Unknown
		//IL_0b03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b19: Expected O, but got Unknown
		//IL_0b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b31: Expected O, but got Unknown
		//IL_0b33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b49: Expected O, but got Unknown
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b60: Expected O, but got Unknown
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b77: Expected O, but got Unknown
		//IL_0b78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8e: Expected O, but got Unknown
		//IL_0b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba6: Expected O, but got Unknown
		//IL_0ba8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbe: Expected O, but got Unknown
		//IL_0bbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd5: Expected O, but got Unknown
		//IL_0bd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bed: Expected O, but got Unknown
		//IL_0bee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c04: Expected O, but got Unknown
		//IL_0c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Expected O, but got Unknown
		//IL_0c1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c34: Expected O, but got Unknown
		//IL_0c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4c: Expected O, but got Unknown
		//IL_0c4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c63: Expected O, but got Unknown
		//IL_0c64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7a: Expected O, but got Unknown
		//IL_0c7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c91: Expected O, but got Unknown
		//IL_0c93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca9: Expected O, but got Unknown
		//IL_0cab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc1: Expected O, but got Unknown
		//IL_0cc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd8: Expected O, but got Unknown
		//IL_0cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf0: Expected O, but got Unknown
		//IL_0cf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d07: Expected O, but got Unknown
		//IL_0d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1f: Expected O, but got Unknown
		//IL_0d21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d37: Expected O, but got Unknown
		//IL_0d39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4f: Expected O, but got Unknown
		//IL_0d51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d67: Expected O, but got Unknown
		//IL_0d68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7e: Expected O, but got Unknown
		//IL_0d7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d95: Expected O, but got Unknown
		//IL_0d96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dac: Expected O, but got Unknown
		//IL_0dae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc4: Expected O, but got Unknown
		//IL_0dc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddc: Expected O, but got Unknown
		//IL_0ddd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df3: Expected O, but got Unknown
		//IL_0df5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0b: Expected O, but got Unknown
		//IL_0e0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e22: Expected O, but got Unknown
		//IL_0e24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3a: Expected O, but got Unknown
		//IL_0e3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e52: Expected O, but got Unknown
		//IL_0e54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6a: Expected O, but got Unknown
		//IL_0e6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e81: Expected O, but got Unknown
		//IL_0e82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e98: Expected O, but got Unknown
		//IL_0e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eaf: Expected O, but got Unknown
		//IL_0eb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec7: Expected O, but got Unknown
		//IL_0ec9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edf: Expected O, but got Unknown
		//IL_0ee0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef6: Expected O, but got Unknown
		//IL_0ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0e: Expected O, but got Unknown
		//IL_0f0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f25: Expected O, but got Unknown
		//IL_0f27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f3d: Expected O, but got Unknown
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Expected O, but got Unknown
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Expected O, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Expected O, but got Unknown
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Expected O, but got Unknown
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected O, but got Unknown
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Expected O, but got Unknown
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected O, but got Unknown
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Expected O, but got Unknown
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected O, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Expected O, but got Unknown
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Expected O, but got Unknown
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Expected O, but got Unknown
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Expected O, but got Unknown
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Expected O, but got Unknown
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected O, but got Unknown
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Expected O, but got Unknown
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Expected O, but got Unknown
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Expected O, but got Unknown
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Expected O, but got Unknown
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Expected O, but got Unknown
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Expected O, but got Unknown
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Expected O, but got Unknown
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Expected O, but got Unknown
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Expected O, but got Unknown
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Expected O, but got Unknown
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Expected O, but got Unknown
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Expected O, but got Unknown
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Expected O, but got Unknown
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Expected O, but got Unknown
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Expected O, but got Unknown
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Expected O, but got Unknown
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Expected O, but got Unknown
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Expected O, but got Unknown
		switch (connectionId)
		{
		case 11:
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(RadioButton_Checked);
			break;
		case 13:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(DelBtn_Click);
			break;
		case 28:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(Crosshair_Click);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(Crosshair_Checked);
			break;
		case 29:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(AICrosshairColor_Click);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(AICrosshairColor_Checked);
			break;
		case 36:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 37:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 38:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 39:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 40:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 41:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 42:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 43:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 44:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 45:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 46:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 47:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 48:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 49:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(ScreenAssistancePosResetButton_Click);
			break;
		case 50:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(CrosshairStartBtn_Click);
			break;
		case 52:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(CrosshairIconSize_Click);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(CrosshairIconSize_Checked);
			break;
		case 69:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(DualModeRadioButton_Click);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(DualModeRadioButton_Checked);
			break;
		case 71:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(AIBrightnessList_Click);
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(AIBrightnessList_Checked);
			break;
		case 106:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(AlarmClockSelection);
			break;
		case 107:
			((UIElement)(ComboBox)target).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)(ComboBox)target).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((ComboBox)target).DropDownOpened += ClockMin_DropDownOpened;
			((ComboBox)target).DropDownClosed += ClockMin_DropDownClosed;
			break;
		case 108:
			((UIElement)(ComboBox)target).PreviewMouseWheel += new MouseWheelEventHandler(Combobox_PreviewMouseWheel);
			((UIElement)(ComboBox)target).PreviewKeyDown += new KeyEventHandler(Combobox_PreviewKeyDown);
			((ComboBox)target).DropDownOpened += ClockSec_DropDownOpened;
			((ComboBox)target).DropDownClosed += ClockSec_DropDownClosed;
			break;
		case 110:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(RadioButton_PreviewMouseLeftButtonDown);
			break;
		case 111:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 112:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 113:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 114:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 115:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 116:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 117:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 118:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 119:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 120:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 121:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 122:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 123:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 124:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(AlarmClockSwitch_Click);
			break;
		case 127:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(RadioButton_PreviewMouseLeftButtonDown);
			break;
		case 128:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 129:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 130:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 131:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 132:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 133:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 134:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 135:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 136:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 137:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 138:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 139:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 140:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 182:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 183:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(SwitchCbx_Click);
			break;
		case 195:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 196:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 197:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 198:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 199:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 200:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 201:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 202:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 203:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 204:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 205:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 206:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 207:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 216:
			((UIElement)(Popup)target).PreviewMouseWheel += new MouseWheelEventHandler(Popup_PreviewMouseWheel);
			break;
		case 217:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionX_PreviewMouseLeftButtonUp);
			break;
		case 218:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionXText_PreviewMouseLeftButtonDown);
			break;
		case 219:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxX_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionXTbox_LostFocus);
			break;
		case 220:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionX_PreviewMouseLeftButtonDown);
			break;
		case 221:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 222:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseXRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 223:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(PositionY_PreviewMouseLeftButtonUp);
			break;
		case 224:
			((UIElement)(Grid)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(PositionYText_PreviewMouseLeftButtonDown);
			break;
		case 225:
			((UIElement)(TextBox)target).PreviewTextInput += new TextCompositionEventHandler(TextBox_PreviewTextInput);
			((UIElement)(TextBox)target).PreviewKeyDown += new KeyEventHandler(TextBox_PreviewKeyDown);
			((TextBoxBase)(TextBox)target).TextChanged += new TextChangedEventHandler(TextBoxY_TextChanged);
			((UIElement)(TextBox)target).LostFocus += new RoutedEventHandler(PositionYTbox_LostFocus);
			break;
		case 226:
			((UIElement)(Button)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(SavePositionY_PreviewMouseLeftButtonDown);
			break;
		case 227:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(IncreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 228:
			((ButtonBase)(RepeatButton)target).Click += new RoutedEventHandler(DecreaseYRepeatButton_Click);
			((UIElement)(RepeatButton)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(RepeatButton_PreviewMouseLeftButtonUp);
			break;
		case 229:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(OSDPositionReset_Click);
			break;
		}
	}
}
