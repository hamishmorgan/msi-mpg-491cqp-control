using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Navigation;
using System.Windows.Threading;
using FWUpdaterDll;
using GamingMonitor.AIPage.Control;
using GamingMonitor.Features;
using GamingMonitor.Features.Joystick.Control;
using GamingMonitor.Features.OneKey.Control;
using GamingMonitor.FirmwareUpdate;
using GamingMonitor.GI;
using GamingMonitor.Helper;
using GamingMonitor.Interface;
using GamingMonitor.KeyboardHotkey;
using GamingMonitor.Message;
using GamingMonitor.MutilLanguage;
using GamingMonitor.NaviKey;
using GamingMonitor.PopupPage;
using GamingMonitor.Properties;
using GamingMonitor.SettingPage.Control;
using GamingMonitor.SettingPage.ECOFriendly;
using GamingMonitor.TabPage;
using GamingMonitor.TabPage.Control;
using GamingMonitor.TabPage.Control.AIMenu.InterFace;
using GamingMonitor.TabPage.FileManger;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using GamingMonitor.ThemeSetting;
using GamingMonitor.TrueColor;
using GamingMonitor.UAC;
using JoystickFWUpdateLibrary;
using MCUFWUpdateLibrary;
using Microsoft.Win32;
using MonitorControlLibrary;
using MonitorControlLibrary.Helper;
using MonitorMysticLight;
using MysticLightLibrary.Command;
using SteamGameWatcherLibrary;

namespace GamingMonitor;

public class MainWindow : Window, IComponentConnector, IStyleConnector
{
	private NotifyIcon notifyIcon;

	private HwndSource hwndSrc;

	private WindowViewModel viewModel;

	private SettingControl settingCtrl;

	private int count;

	private ListViewDragDropManager<GamingMonitor.TabPage.TabInfo> dragMgr;

	private double defineHeight = 924.0;

	private double defineWidth = 1512.0;

	private const double FIXHEIGHT = 924.0;

	private const double FIXWIDTH = 1512.0;

	public static IntPtr handle = IntPtr.Zero;

	private int DisplaySettingCountDown = 15;

	private PopupWindow pincodeWindow;

	private CtrlFeatures liteWindow;

	private double cSystemWidth;

	private MicroKeyUnit microkeyUnit;

	private MainPage AICtrl;

	private DispatcherTimer faceRecTimer = new DispatcherTimer();

	private UACUtility uacUtility;

	private const string DictionaryPath = "Resources\\Dictionary\\";

	private const string DictionaryName = "RD_MainWindowDictionary";

	private IAIMenuCtrl menuPage;

	private Export_ImportControl eximControl;

	private ProfileInfo overrideProfile;

	private Thread StartForeThread;

	private FolderBrowserDialog fbDialog = new FolderBrowserDialog();

	private MainUserControl mysticLightControl;

	private CtrlOneKey ctrlOneKey;

	private KeyboardHotkeyControl keyboardHotkeyControl;

	private CtrlJoystick ctrlJoystick;

	private WindowSettingControl windowSettingControl;

	private FirmwareUpdateControl firmwareUpdateControl;

	private ThemeSettingControl themeSettingControl;

	private ThemeType curTheme;

	private NaviKeyControl naviKeyControl;

	private string selectedFile = string.Empty;

	private PageFactory.ModeType selectedMode;

	private int monitorIndex;

	private bool isChangeDevice;

	internal MainWindow AppWindow;

	internal Grid MainBg;

	internal Grid Main;

	internal RowDefinition ContentGridHeight;

	internal ColumnDefinition FuncBtnWidth;

	internal ColumnDefinition ContentGridWidth;

	internal ToggleButton SizeBtn;

	internal StackPanel QRCodePanel;

	internal Grid SelectMonitorPanel;

	internal ComboBox MonitorDeviceCombobox;

	internal Border ContentBackground;

	internal Grid TabContent;

	internal Grid AIMenuContent;

	internal Grid MysticLightContent;

	internal Grid MysticLightDisable;

	internal Grid KeyboardHotkeyContent;

	internal Grid LitePanel;

	internal Grid FirmwareUpdateContent;

	internal Grid ThemeSettingContent;

	internal Grid NaviKeyContent;

	internal RadioButton MonitorControlRbtn;

	internal RadioButton AIMenuRbtn;

	internal RadioButton MysticLightRbtn;

	internal RadioButton MonitorGKeyRbtn;

	internal RadioButton KeyBoardHotketRbtn;

	internal RadioButton JoystickSettingtRbtn;

	internal RadioButton WindowsSettingRbtn;

	internal RadioButton FirmwareUpdateRbtn;

	internal RadioButton ThemeSettingRbtn;

	internal RadioButton NaviKeyRbtn;

	internal ToggleButton SmallQRCodeBtn;

	internal Button SiteCopyBtn;

	internal Popup ClipboardPopup;

	internal Grid FreeSyncDisablePanel;

	internal Grid SettingDisablePanel;

	internal Grid AddProfilePanel;

	internal Grid SettingContent;

	internal Grid OnSettingSendDisablePanel;

	internal Grid DisplaySettingPanel;

	internal Button ApplyDisplaySettingBtn;

	internal Button CancelDisplaySettingBtn;

	internal TextBlock DisplaySettingText;

	internal Grid DisplaySettingNotSupport;

	internal Grid DisplaySettingOptimized;

	internal Grid DisplaySettingFailPanel;

	internal Grid OnStartDisplaySettingPanel;

	internal Button OnStartApplyDisplaySettingBtn;

	internal Button OnStartCancelDisplaySettingBtn;

	internal StackPanel OnStartRefreshCheckBox;

	internal Grid AIPageDiablePanel;

	internal Grid AIContent;

	internal Grid OnRecognizationPanel;

	internal Grid FaceDeletePopupPanel;

	internal Button FaceDeleteCancelBtn;

	internal Button FaceDeleteBtn;

	internal Grid GDPRPanel;

	internal Button GDPRCloseBtn;

	internal Hyperlink PolicyLink;

	internal Hyperlink TermsLink;

	internal Hyperlink ArcSoftLink;

	internal CheckBox GPDRCheckbox;

	internal Button GDPROKBtn;

	internal Grid OnAmbientLightPanel;

	internal Grid OnLocationPanel;

	internal Grid OneKeyCheckStatus;

	internal Grid DisablePanel;

	internal Grid ProfileDisablePanel;

	internal Grid OnCheckDisablePanel;

	internal Grid DeleteProfilePanel;

	internal Button DeleteCancelBtn;

	internal Button DeleteBtn;

	internal Grid ECODisablePanel;

	internal Grid ECOFriendlyPanel;

	internal Button ECOCancel;

	internal Button ECOOFF;

	internal Grid ImportFileErrorPanel;

	internal Button ImportProfileErrorBtn;

	internal Grid AIMenuWrongFilePanel;

	internal Button AIWrongProfileBtn;

	internal Grid AIMenuImportOverridePanel;

	internal Button AIOverrideCancelBtn;

	internal Button AIOverrideBtn;

	internal Grid AddAIMenuAppPanel;

	internal TextBlock AIMenuWrongFileText;

	internal TextBlock selectedAppName;

	internal Button SelectAppBtn;

	internal Button AIAddCancelBtn;

	internal Button AIAddBtn;

	internal Grid CheckAIMenuDeletePanel;

	internal Button AIDelCancelBtn;

	internal Button AIDelBtn;

	internal Grid AIMenuLeaveTipPanel;

	internal Button AINoBtn;

	internal Button AIYesBtn;

	internal Grid DeviceLostTipPanel;

	internal Grid MonitorNotSupportTipPanel;

	internal Grid FWUpdateDisablePanel;

	internal Grid FWUpdateNoticeDisablePanel;

	internal Grid FWUpdateNoticePanel;

	internal Button FWNoticeCanelBtn;

	internal Button FWNoticeNextBtn;

	internal Grid FWPanel;

	internal TextBlock CheckFWText;

	internal Popup CheckFWInfo;

	internal Button FWOpenBtn;

	internal Button EDIDOpenBtn;

	internal Button FWClose;

	internal Button FWStartBtn;

	internal Border FWFileFailDisablePanel;

	internal Grid GetPanelNameDisablePanel;

	internal Grid WrongFWFilePanel;

	internal Grid NotHasDPPanel;

	internal Grid StartUpdatingPanel;

	internal Grid FWProgressPanel;

	internal Grid FWOpenFailPanel;

	internal Button FWOpenFailBtn;

	internal Grid CheckFWPanelNameFailPanel;

	internal Button CheckFWPanelNameFailBtn;

	internal Grid UpdateFailPanel;

	internal Grid UpdateDonePanel;

	internal Grid UpdateDeviceChangePanel;

	internal Grid InitUpdateFailPanel;

	internal Grid MCUPanel;

	internal Button MCUOpenBtn;

	internal Button MCUClose;

	internal Button MCUStartBtn;

	internal Border MCUFWFileFailDisablePanel;

	internal Grid StartMCUUpdatingPanel;

	internal Grid MCUProgressPanel;

	internal Grid MCUFWOpenFailPanel;

	internal Button MCUFWOpenFailBtn;

	internal Grid JoystickFWPanel;

	internal Button JoystickFWOpenBtn;

	internal Button JoystickFWClose;

	internal Button JoystickFWStartBtn;

	internal Border JoystickFWFileFailDisablePanel;

	internal Grid StartJoystickFWUpdatingPanel;

	internal Grid JoystickFWProgressPanel;

	internal Grid JoystickFWOpenFailPanel;

	internal Button JoystickFWOpenFailBtn;

	private bool _contentLoaded;

	public MainWindow()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Expected O, but got Unknown
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Expected O, but got Unknown
		try
		{
			InitializeComponent();
			GamingMonitor.Helper.LogHelper.Log("MainWindow 1");
			if (!App.IsShutdown)
			{
				GamingMonitor.Message.MsgSender.LaunchValveKeyValueParser();
				viewModel = new WindowViewModel();
				viewModel.OnLoadProfileDone += viewModel_OnLoadProfileDone;
				viewModel.OnSettingDone += viewModel_OnSettingDone;
				viewModel.OnApplySetting += viewModel_OnApplySetting;
				viewModel.OnInitialDone += viewModel_OnInitialDone;
				viewModel.OnDeviceChanged += viewModel_OnDeviceChanged;
				viewModel.OnDeleteProfile += viewModel_OnDeleteProfile;
				viewModel.OnStartDeviceDetect += viewModel_OnStartDeviceDetect;
				viewModel.OnGetModelFail += viewModel_OnGetModelFail;
				viewModel.OnDisplaySetting += viewModel_OnDisplaySetting;
				viewModel.OnFreeSyncChange += viewModel_OnFreeSyncChange;
				viewModel.OnRemote += viewModel_OnRemote;
				viewModel.ShowPinCodeEvent += viewModel_ShowPinCodeEvent;
				viewModel.RemotePowerOn += viewModel_RemotePowerOn;
				viewModel.RemoteDeviceChange += viewModel_RemoteDeviceChange;
				viewModel.OnSettingRGBLED += viewModel_OnSettingRGBLED;
				viewModel.OnGetMonitorStatus += viewModel_OnGetMonitorStatus;
				viewModel.OnInitGetMonitorStatusDone += viewModel_OnInitGetMonitorStatusDone;
				viewModel.OnMicroKeyPressedEvent += viewModel_OnMicroKeyPressedEvent;
				WindowViewModel windowViewModel = viewModel;
				windowViewModel.OnRecognizeTaskFinished = (WindowViewModel.dlg_onRecognizeTaskFinished)Delegate.Combine(windowViewModel.OnRecognizeTaskFinished, new WindowViewModel.dlg_onRecognizeTaskFinished(viewModel_OnRecognizeTaskFinished));
				WindowViewModel windowViewModel2 = viewModel;
				windowViewModel2.OnAmbientLightTaskFinished = (WindowViewModel.dlg_onAmbientLightTaskFinished)Delegate.Combine(windowViewModel2.OnAmbientLightTaskFinished, new WindowViewModel.dlg_onAmbientLightTaskFinished(viewModel_OnAmbientLightTaskFinished));
				viewModel.OnOneKeyProfileSwitch += ViewModel_OnOneKeyProfileSwitch;
				WindowViewModel windowViewModel3 = viewModel;
				windowViewModel3.OnEditFunction = (WindowViewModel.dlg_onEditFunction)Delegate.Combine(windowViewModel3.OnEditFunction, new WindowViewModel.dlg_onEditFunction(ViewModel_OnEditFunction));
				viewModel.OnDeleteFaceFile += ViewModel_OnDeleteFaceFile;
				viewModel.OnFaceRecInitFailed += ViewModel_OnFaceRecInitFailed;
				viewModel.OnCheckMonitor += ViewModel_OnCheckMonitor;
				viewModel.OnAfterCheckCommandDone += ViewModel_OnAfterCheckCommandDone;
				viewModel.OnUpdateFWDone += ViewModel_OnUpdateFWDone;
				viewModel.OnUpdateFWFailed += ViewModel_OnUpdateFWFailed;
				viewModel.OnOSDFunctionChange += ViewModel_OnOSDFunctionChange;
				viewModel.OnSystemSettingDone += ViewModel_OnSystemSettingDone;
				viewModel.OnCheckTrueColorSupported += ViewModel_OnCheckTrueColorSupported;
				viewModel.OnUpdateMCUDone += ViewModel_OnUpdateMCUDone;
				viewModel.OnUpdateJoystickFWDone += ViewModel_OnUpdateJoystickFWDone;
				viewModel.OnCheckPanelName += ViewModel_OnCheckPanelName;
				viewModel.OnLoadMonitorValue += ViewModel_OnLoadMonitorValue;
				viewModel.OnRemoteSetGlobalSetting += ViewModel_OnRemoteSetGlobalSetting;
				viewModel.OnExportProfile += ViewModel_OnExportProfile;
				viewModel.OnImportProfile += ViewModel_OnImportProfile;
				viewModel.OnFileFormatError += ViewModel_OnFileFormatError;
				viewModel.OnInitGetLongCMD += ViewModel_OnInitGetLongCMD;
				viewModel.Init();
				((FrameworkElement)this).DataContext = viewModel;
				GamingMonitor.Helper.LogHelper.Log("MainWindow 2");
				SystemEvents.DisplaySettingsChanged += SystemEvents_DisplaySettingsChanged;
				SystemEvents.UserPreferenceChanged += new UserPreferenceChangedEventHandler(SystemEvents_UserPreferenceChanged);
				SystemEvents.SessionEnding += new SessionEndingEventHandler(SystemEvents_SessionEnding);
				GamingMonitor.Helper.LogHelper.Log("MainWindow 3");
				InitialTray();
				GamingMonitor.Helper.LogHelper.Log("MainWindow 4");
				windowSettingControl = new WindowSettingControl();
				windowSettingControl.onApplicationStart += WindowSettingControl_onApplicationStart;
				windowSettingControl.onApplicationDone += WindowSettingControl_onApplicationDone;
				windowSettingControl.Init();
				microkeyUnit = MicroKeyUnit.GetInstance();
				microkeyUnit.OnChangeControlMonitor += microkeyUnit_OnChangeControlMonitor;
				microkeyUnit.Start();
				faceRecTimer.Interval = TimeSpan.FromSeconds(15.0);
				faceRecTimer.Tick += FaceRecTimer_Tick;
				uacUtility = UACUtility.GetInstance();
				GamingMonitor.Helper.LogHelper.Log("MainWindow 5");
				GamingMonitor.Helper.LogHelper.Log("MainWindow 6");
			}
		}
		catch (Exception ex)
		{
			GamingMonitor.Helper.LogHelper.Log("MainWindow:" + ex.Message);
		}
	}

	private void ViewModel_OnInitGetLongCMD(byte[] Getbuff, byte[] Behbuff, int HDRStatus)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			if (((Panel)TabContent).Children.Count > 0)
			{
				((ITabPage)((Panel)TabContent).Children[0]).Unselect();
				((UIElement)AIMenuLeaveTipPanel).Visibility = (Visibility)2;
				((UIElement)CheckAIMenuDeletePanel).Visibility = (Visibility)2;
			}
			viewModel.ClearOldProfile();
			((Panel)TabContent).Children.Clear();
			((Panel)TabContent).Children.Add((UIElement)(object)viewModel.GetTabContent(LanguageProvider.FindString(LanguageProvider.ResourceType.Standard), Getbuff, Behbuff, HDRStatus));
		});
		GamingMonitor.Message.MsgSender.LaunchWinDetector();
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			if (!(((Panel)TabContent).Children[0] is EmptyControl))
			{
				Init();
				UpdateSelectMonitorUI();
				Console.WriteLine("InitGet Disable panel collapsed");
				((UIElement)ProfileDisablePanel).Visibility = (Visibility)2;
			}
		});
		viewModel.SetPenDriverOff();
		microkeyUnit.LoadMicrokeySetting();
		if (AppSetting.OnStart)
		{
			AppSetting.OnStart = false;
			microkeyUnit.ChangeStatus(AppSetting.OnStartIndex);
		}
		AppSetting.SetMonitorChange(value: false);
		viewModel.SetDevInitRefreshDone();
		viewModel.SetMysticLightDeviceIndex(viewModel.CurSelectedMonitor);
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)DisablePanel).Visibility = (Visibility)2;
			UpdateMonitorDeviceIndex();
		});
		Task.Run(async delegate
		{
			await AsyncInitAIMenuCtrl();
			await AsyncUpdateUI_LEDBtn();
			await UpdateUI_AIMenuBtn();
		});
	}

	private void UpdateMonitorDeviceIndex()
	{
		if (viewModel.MonitorList.Count > viewModel.CurSelectedMonitor && viewModel.CurSelectedMonitor >= 0)
		{
			viewModel.MonitorDeviceSelectItem = viewModel.MonitorList[viewModel.CurSelectedMonitor];
		}
	}

	private async Task AsyncUpdateMonitorDeviceIndex()
	{
	}

	private void ViewModel_OnFileFormatError(object sender, EventArgs e)
	{
		((UIElement)ImportFileErrorPanel).Visibility = (Visibility)0;
	}

	private void ViewModel_OnImportProfile(object sender, EventArgs e)
	{
		if (eximControl == null)
		{
			eximControl = new Export_ImportControl();
			eximControl.Init();
			eximControl.ChangeTheme(curTheme);
			eximControl.SetDone += EximControl_SetDone;
			eximControl.Cancel += EximControl_Cancel;
		}
		if (eximControl != null)
		{
			eximControl.ChangeTheme(curTheme);
			eximControl.UpdateModeList();
			eximControl.SelectFunction(ProfileEditor.EditType.Import);
			eximControl.UpdateCanSelectMode((List<PageFactory.ModeType>)sender);
			((Panel)AddProfilePanel).Children.Clear();
			((Panel)AddProfilePanel).Children.Add((UIElement)(object)eximControl);
			((UIElement)AddProfilePanel).Visibility = (Visibility)0;
			((UIElement)SettingDisablePanel).Visibility = (Visibility)0;
		}
	}

	private void ViewModel_OnExportProfile(object sender, EventArgs e)
	{
		if (eximControl == null)
		{
			eximControl = new Export_ImportControl();
			eximControl.Init();
			eximControl.ChangeTheme(curTheme);
			eximControl.SetDone += EximControl_SetDone;
			eximControl.Cancel += EximControl_Cancel;
		}
		if (eximControl != null)
		{
			eximControl.ChangeTheme(curTheme);
			eximControl.UpdateModeList();
			eximControl.SelectFunction(ProfileEditor.EditType.Export);
			((Panel)AddProfilePanel).Children.Clear();
			((Panel)AddProfilePanel).Children.Add((UIElement)(object)eximControl);
			((UIElement)AddProfilePanel).Visibility = (Visibility)0;
			((UIElement)SettingDisablePanel).Visibility = (Visibility)0;
		}
	}

	private void EximControl_SetDone(object sender, EventArgs e)
	{
		((UIElement)AddProfilePanel).Visibility = (Visibility)2;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
	}

	private void EximControl_Cancel(object sender, EventArgs e)
	{
		((ITabPage)((Panel)TabContent).Children[0]).CancelImportProfile();
		((UIElement)AddProfilePanel).Visibility = (Visibility)2;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
	}

	private void ViewModel_OnRemoteSetGlobalSetting()
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)OnSettingSendDisablePanel).Visibility = (Visibility)0;
		});
	}

	private void ViewModel_OnLoadMonitorValue()
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)DisablePanel).Visibility = (Visibility)0;
		});
	}

	private void ViewModel_OnCheckPanelName(string name)
	{
		viewModel.DisablePanelVisible = false;
		if (string.IsNullOrEmpty(name))
		{
			viewModel.ShowGetPanelNameFail();
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				((UIElement)CheckFWPanelNameFailPanel).Visibility = (Visibility)0;
			});
		}
	}

	private void ViewModel_OnUpdateJoystickFWDone(bool result)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)StartJoystickFWUpdatingPanel).Visibility = (Visibility)2;
			((UIElement)JoystickFWPanel).Visibility = (Visibility)2;
			((UIElement)JoystickFWProgressPanel).Visibility = (Visibility)2;
			if (result)
			{
				((UIElement)UpdateDonePanel).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)UpdateFailPanel).Visibility = (Visibility)0;
			}
		});
	}

	private void ViewModel_OnUpdateMCUDone(int result)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)StartMCUUpdatingPanel).Visibility = (Visibility)2;
			((UIElement)MCUPanel).Visibility = (Visibility)2;
			((UIElement)MCUProgressPanel).Visibility = (Visibility)2;
			if (result == 1)
			{
				((UIElement)UpdateDonePanel).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)UpdateFailPanel).Visibility = (Visibility)0;
			}
		});
	}

	private void ViewModel_OnCheckTrueColorSupported()
	{
		viewModel.UpdateUI_TrueColor();
	}

	private void ViewModel_OnSystemSettingDone(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)OnSettingSendDisablePanel).Visibility = (Visibility)2;
		});
	}

	private void ViewModel_OnOSDFunctionChange(object sender, EventArgs e)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)DisablePanel).Visibility = (Visibility)0;
		});
	}

	private void ViewModel_OnUpdateFWFailed()
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)StartUpdatingPanel).Visibility = (Visibility)2;
			((UIElement)FWProgressPanel).Visibility = (Visibility)2;
			((UIElement)UpdateFailPanel).Visibility = (Visibility)0;
		});
	}

	private void ViewModel_OnUpdateFWDone()
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)StartUpdatingPanel).Visibility = (Visibility)2;
			((UIElement)FWPanel).Visibility = (Visibility)2;
			((UIElement)FWProgressPanel).Visibility = (Visibility)2;
			((UIElement)UpdateDonePanel).Visibility = (Visibility)0;
		});
	}

	private void LiteWindow_OnSplitWindowActStart(object sender, EventArgs e)
	{
	}

	private void ViewModel_OnAfterCheckCommandDone(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)OnCheckDisablePanel).Visibility = (Visibility)2;
		});
	}

	private void ViewModel_OnCheckMonitor(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)OnCheckDisablePanel).Visibility = (Visibility)0;
		});
	}

	private void ViewModel_OnFaceRecInitFailed()
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			faceRecTimer.Stop();
			((UIElement)OnRecognizationPanel).Visibility = (Visibility)2;
		});
	}

	private void ViewModel_OnDeleteFaceFile(int idx)
	{
		((UIElement)FaceDeletePopupPanel).Visibility = (Visibility)0;
		((FrameworkElement)FaceDeleteBtn).Tag = idx;
	}

	private void ViewModel_OnEditFunction(MicroKeyUnit.FuncActive func)
	{
		((UIElement)LitePanel).Visibility = (Visibility)0;
		((UIElement)TabContent).Visibility = (Visibility)2;
		((UIElement)AIMenuContent).Visibility = (Visibility)2;
		UpdateSelectMonitorUI();
		((ToggleButton)WindowsSettingRbtn).IsChecked = true;
		if (windowSettingControl != null)
		{
			switch (func)
			{
			case MicroKeyUnit.FuncActive.SplitAction:
				windowSettingControl.SelectFunction(WindowSettingControl.Function.Application);
				break;
			case MicroKeyUnit.FuncActive.SwitchSplitWindow:
				windowSettingControl.SelectFunction(WindowSettingControl.Function.Window);
				break;
			}
		}
	}

	private void ViewModel_OnOneKeyProfileSwitch()
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			viewModel.SendSwitchMainPanelMsg();
			((UIElement)LitePanel).Visibility = (Visibility)2;
			((UIElement)TabContent).Visibility = (Visibility)0;
			UpdateSelectMonitorUI();
		});
	}

	private void FaceRecTimer_Tick(object sender, EventArgs e)
	{
		viewModel.StopUserRecognization();
		faceRecTimer.Stop();
		if (viewModel.GetFaceRecInitFailed())
		{
			return;
		}
		Task task = new Task(delegate
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
			{
				((UIElement)OnRecognizationPanel).Visibility = (Visibility)0;
				viewModel.SetOnFaceRecText(LanguageProvider.FindString(LanguageProvider.ResourceType.FaceRecognizingFailed), LanguageProvider.FindString(LanguageProvider.ResourceType.PleaseWait));
			});
			Thread.Sleep(1000);
			((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
			{
				((UIElement)OnRecognizationPanel).Visibility = (Visibility)2;
			});
		});
		((UIElement)OnRecognizationPanel).Visibility = (Visibility)2;
		task.Start();
		if ((viewModel.OnCheckLoginDone() || !viewModel.OnCheckFaceLoginEnabled()) && !viewModel.GetFaceMacroKeyStatus())
		{
			((Panel)AIContent).Children.Clear();
			((Panel)AIContent).Children.Add((UIElement)(object)AICtrl);
			AICtrl.SwitchPage(0);
			((UIElement)AIContent).Visibility = (Visibility)0;
			((UIElement)AIPageDiablePanel).Visibility = (Visibility)0;
		}
		viewModel.SetFaceMacroKeyStatus(enable: false);
		viewModel.OnSetLoginDone();
	}

	private void viewModel_OnAmbientLightTaskFinished()
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			viewModel.AmbientLightEnabled = false;
		});
	}

	private void viewModel_OnRecognizeTaskFinished()
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			faceRecTimer.Stop();
			((UIElement)OnRecognizationPanel).Visibility = (Visibility)2;
			viewModel.SetOnFaceRecText(LanguageProvider.FindString(LanguageProvider.ResourceType.FaceRecognizing), LanguageProvider.FindString(LanguageProvider.ResourceType.PleaseWait));
			if ((viewModel.OnCheckLoginDone() || !viewModel.OnCheckFaceLoginEnabled()) && !viewModel.GetFaceMacroKeyStatus())
			{
				((Panel)AIContent).Children.Clear();
				((Panel)AIContent).Children.Add((UIElement)(object)AICtrl);
				AICtrl.SwitchPage(0);
				((UIElement)AIContent).Visibility = (Visibility)0;
				((UIElement)AIPageDiablePanel).Visibility = (Visibility)0;
			}
			viewModel.SetFaceMacroKeyStatus(enable: false);
			viewModel.OnSetLoginDone();
		});
	}

	private void microkeyUnit_OnChangeControlMonitor(int index)
	{
		if (viewModel.GetDevInfoRefreshStatus() == DeviceCoordinator.DeviceInitRefreshStatus.Refresh)
		{
			return;
		}
		AppSetting.OnStart = true;
		AppSetting.OnStartIndex = index;
		if (viewModel.SelectMonitor(index))
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
			{
				((UIElement)DisablePanel).Visibility = (Visibility)0;
				((UIElement)ProfileDisablePanel).Visibility = (Visibility)0;
				SwitchToMainPage();
			});
		}
	}

	private void viewModel_OnMicroKeyPressedEvent(object sender, EventArgs e)
	{
		switch ((MicroKeyUnit.FuncActive)sender)
		{
		case MicroKeyUnit.FuncActive.Foreground:
			((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
			{
				SetForegroundWindowInternal();
			});
			break;
		case MicroKeyUnit.FuncActive.SwitchSplitWindow:
			((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
			{
				if (uacUtility.GetCurrentFuncStatus() == UACUtility.AppFunction.Complete)
				{
					((ToggleButton)WindowsSettingRbtn).IsChecked = true;
					if (windowSettingControl != null)
					{
						windowSettingControl.SelectFunction(WindowSettingControl.Function.Window);
					}
					((UIElement)TabContent).Visibility = (Visibility)2;
					((UIElement)AIMenuContent).Visibility = (Visibility)2;
					UpdateSelectMonitorUI();
				}
				else
				{
					((ToggleButton)WindowsSettingRbtn).IsChecked = true;
				}
				((Window)this).WindowState = (WindowState)1;
				SetForegroundWindowInternal();
			});
			break;
		case MicroKeyUnit.FuncActive.SmartProfile:
			if (!viewModel.RecognizeUsingStatus() || !RegistryUnit.GetFaceGDPRChecked() || !viewModel.OnCheckExistFaceFile())
			{
				break;
			}
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				viewModel.SetFaceMacroKeyStatus(enable: true);
				((UIElement)OnRecognizationPanel).Visibility = (Visibility)0;
				if (viewModel.ChangedMonitorForFaceRec())
				{
					faceRecTimer.Start();
					Console.WriteLine("Start Login Face Recognization");
					viewModel.StartUserRecognization();
				}
			});
			break;
		}
	}

	private void viewModel_OnInitGetMonitorStatusDone(object sender, EventArgs e)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			if (((Panel)TabContent).Children.Count > 0)
			{
				((ITabPage)((Panel)TabContent).Children[0]).Unselect();
				((UIElement)AIMenuLeaveTipPanel).Visibility = (Visibility)2;
				((UIElement)CheckAIMenuDeletePanel).Visibility = (Visibility)2;
			}
			viewModel.ClearOldProfile();
			((Panel)TabContent).Children.Clear();
			((Panel)TabContent).Children.Add((UIElement)(object)viewModel.GetTabContent(LanguageProvider.FindString(LanguageProvider.ResourceType.Standard), sender));
		});
		GamingMonitor.Message.MsgSender.LaunchWinDetector();
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			if (!(((Panel)TabContent).Children[0] is EmptyControl))
			{
				Init();
				UpdateSelectMonitorUI();
				if (ECOFriendlyUnit.CheckSupportECOFriendly(viewModel.GetCurModelType(), viewModel.GetUARTVersion()))
				{
					if (!RegistryUnit.GetECOFriendlyCheckedStatus() && viewModel.CheckECOFriendlyStatus(sender))
					{
						((UIElement)ECODisablePanel).Visibility = (Visibility)0;
						((UIElement)ECOFriendlyPanel).Visibility = (Visibility)0;
					}
					RegistryUnit.SetECOFriendlyChecked();
				}
				Console.WriteLine("InitGet Disable panel collapsed");
				((UIElement)ProfileDisablePanel).Visibility = (Visibility)2;
			}
		});
		viewModel.SetPenDriverOff();
		microkeyUnit.LoadMicrokeySetting();
		if (AppSetting.OnStart)
		{
			AppSetting.OnStart = false;
			microkeyUnit.ChangeStatus(AppSetting.OnStartIndex);
		}
		AppSetting.SetMonitorChange(value: false);
		viewModel.SetDevInitRefreshDone();
		viewModel.SetMysticLightDeviceIndex(viewModel.CurSelectedMonitor);
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)DisablePanel).Visibility = (Visibility)2;
			UpdateMonitorDeviceIndex();
		});
		Task.Run(async delegate
		{
			await AsyncInitAIMenuCtrl();
			await AsyncUpdateUI_LEDBtn();
			await UpdateUI_AIMenuBtn();
		});
	}

	private void InitAIMenuCtrl()
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)delegate
		{
			if (menuPage == null)
			{
				if (viewModel.IsSupportLongCMD())
				{
					menuPage = new SyncPageControl_Long();
				}
				else
				{
					menuPage = new SyncPageControl_GI();
				}
				menuPage.Init();
				menuPage.OnAppDetected += MenuPage_OnAppDetected;
				menuPage.OnProfileApplyDone += MenuPage_OnProfileApplyDone;
				menuPage.OnShowDeleteProfilePanel += MenuPage_OnShowDeleteProfilePanel;
				menuPage.OnShowAddAppPanel += MenuPage_OnShowAddAppPanel;
				menuPage.OnShowOverridePanel += MenuPage_OnShowOverridePanel;
				menuPage.OnShowImportWrongFile += MenuPage_OnShowImportWrongFile;
				viewModel.AIMenuVisible = true;
			}
		}, (DispatcherPriority)4, Array.Empty<object>());
	}

	private async Task AsyncInitAIMenuCtrl()
	{
		await ((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)delegate
		{
			if (menuPage == null)
			{
				if (viewModel.IsSupportLongCMD())
				{
					menuPage = new SyncPageControl_Long();
				}
				else
				{
					menuPage = new SyncPageControl_GI();
				}
				menuPage.Init();
				menuPage.OnAppDetected += MenuPage_OnAppDetected;
				menuPage.OnProfileApplyDone += MenuPage_OnProfileApplyDone;
				menuPage.OnShowDeleteProfilePanel += MenuPage_OnShowDeleteProfilePanel;
				menuPage.OnShowAddAppPanel += MenuPage_OnShowAddAppPanel;
				menuPage.OnShowOverridePanel += MenuPage_OnShowOverridePanel;
				menuPage.OnShowImportWrongFile += MenuPage_OnShowImportWrongFile;
			}
		}, (DispatcherPriority)4, Array.Empty<object>());
	}

	private async Task UpdateUI_AIMenuBtn()
	{
		viewModel.AIMenuVisible = true;
	}

	private void liteWindow_OnMoveWindowCompleted(object sender, EventArgs e)
	{
	}

	private void viewModel_OnSettingRGBLED(object sender, EventArgs e)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)ProfileDisablePanel).Visibility = (Visibility)2;
		});
	}

	private void viewModel_RemoteDeviceChange(object sender, EventArgs e)
	{
		if (!(bool)sender)
		{
			return;
		}
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			RemoveAImenuCtrl();
			if (((ToggleButton)MonitorControlRbtn).IsChecked == false)
			{
				isChangeDevice = true;
				((ToggleButton)MonitorControlRbtn).IsChecked = true;
			}
			((UIElement)DisablePanel).Visibility = (Visibility)0;
			((UIElement)ProfileDisablePanel).Visibility = (Visibility)0;
			if (mysticLightControl != null)
			{
				mysticLightControl.Dispose();
			}
			if (((Panel)MysticLightContent).Children.Count != 0)
			{
				((Panel)MysticLightContent).Children.Remove((UIElement)(object)mysticLightControl);
			}
			mysticLightControl = null;
		});
	}

	private void viewModel_RemotePowerOn(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((int)((UIElement)this).Visibility == 1 || (int)((UIElement)this).Visibility == 2)
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				((UIElement)this).Visibility = (Visibility)0;
			});
		}
	}

	private void viewModel_ShowPinCodeEvent(object sender, EventArgs e)
	{
		string pinCode = sender as string;
		pincodeWindow.SetPinCode(pinCode);
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			pincodeWindow.ChangeLayout(viewModel.GetCurModelType());
			((Window)pincodeWindow).ShowDialog();
		});
	}

	private void viewModel_OnRemote(object sender, EventArgs e)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)SettingContent).Visibility = (Visibility)2;
			((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
		});
	}

	private void SystemEvents_SessionEnding(object sender, SessionEndingEventArgs e)
	{
		Console.WriteLine("SessionEnding");
	}

	private void viewModel_OnFreeSyncChange(object sender, EventArgs e)
	{
		bool enabled = (bool)sender;
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			if (enabled)
			{
				((UIElement)FreeSyncDisablePanel).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)FreeSyncDisablePanel).Visibility = (Visibility)2;
			}
		});
	}

	private void SystemEvents_DisplaySettingsChanged(object sender, EventArgs e)
	{
		try
		{
			viewModel.CheckRefreshRateValue();
		}
		catch
		{
		}
	}

	private void viewModel_OnDisplaySetting(object sender, EventArgs e)
	{
		if (!(bool)sender)
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				((UIElement)DisplaySettingFailPanel).Visibility = (Visibility)0;
				((UIElement)SettingDisablePanel).Visibility = (Visibility)0;
			});
		}
		else
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				((UIElement)DisplaySettingPanel).Visibility = (Visibility)0;
				((UIElement)SettingDisablePanel).Visibility = (Visibility)0;
			});
		}
	}

	private void viewModel_OnGetModelFail(object sender, EventArgs e)
	{
		MonitorControlLibrary.Helper.LogHelper.ConsoleLog("viewModel_OnGetModelFail start");
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)ProfileDisablePanel).Visibility = (Visibility)2;
			((UIElement)DisablePanel).Visibility = (Visibility)0;
			if (viewModel.IsSupportedMonitor())
			{
				MonitorControlLibrary.Helper.LogHelper.ConsoleLog("Show refresh button panel get model fail");
				((UIElement)DeviceLostTipPanel).Visibility = (Visibility)0;
				((UIElement)MonitorNotSupportTipPanel).Visibility = (Visibility)2;
			}
			else
			{
				MonitorControlLibrary.Helper.LogHelper.ConsoleLog("Show refresh button panel get model fail");
				((UIElement)DeviceLostTipPanel).Visibility = (Visibility)2;
				((UIElement)MonitorNotSupportTipPanel).Visibility = (Visibility)0;
			}
			if (((Panel)TabContent).Children.Count > 0)
			{
				((ITabPage)((Panel)TabContent).Children[0]).Unselect();
			}
			((Panel)TabContent).Children.Clear();
		});
	}

	private void viewModel_OnStartDeviceDetect(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)ProfileDisablePanel).Visibility = (Visibility)2;
			if (viewModel.IsSupportedMonitor())
			{
				MonitorControlLibrary.Helper.LogHelper.ConsoleLog("Show refresh button panel on start device detect");
				((UIElement)DeviceLostTipPanel).Visibility = (Visibility)0;
				((UIElement)MonitorNotSupportTipPanel).Visibility = (Visibility)2;
			}
			else
			{
				MonitorControlLibrary.Helper.LogHelper.ConsoleLog("Show refresh button panel on start device detect");
				((UIElement)DeviceLostTipPanel).Visibility = (Visibility)2;
				((UIElement)MonitorNotSupportTipPanel).Visibility = (Visibility)0;
			}
		});
	}

	private void viewModel_OnDeleteProfile(object sender, EventArgs e)
	{
		((UIElement)DeleteProfilePanel).Visibility = (Visibility)0;
	}

	private void viewModel_OnDeviceChanged(object sender, EventArgs e)
	{
		bool isDetected = (bool)sender;
		Console.WriteLine("Device Change");
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			RemoveAImenuCtrl();
			if (((ToggleButton)MonitorControlRbtn).IsChecked == false)
			{
				isChangeDevice = true;
				((ToggleButton)MonitorControlRbtn).IsChecked = true;
			}
			((UIElement)DisablePanel).Visibility = (Visibility)0;
			((UIElement)ProfileDisablePanel).Visibility = (Visibility)0;
			if (!isDetected)
			{
				if (viewModel.IsSupportedMonitor())
				{
					MonitorControlLibrary.Helper.LogHelper.ConsoleLog("Show refresh button panel on device change");
					((UIElement)DeviceLostTipPanel).Visibility = (Visibility)0;
					((UIElement)MonitorNotSupportTipPanel).Visibility = (Visibility)2;
				}
				else
				{
					MonitorControlLibrary.Helper.LogHelper.ConsoleLog("Show refresh button panel on device change");
					((UIElement)DeviceLostTipPanel).Visibility = (Visibility)2;
					((UIElement)MonitorNotSupportTipPanel).Visibility = (Visibility)0;
				}
				viewModel.SendSwitchMainPanelMsg();
			}
			if ((int)((UIElement)FWPanel).Visibility == 0 || (int)((UIElement)FWUpdateNoticePanel).Visibility == 0)
			{
				((UIElement)StartUpdatingPanel).Visibility = (Visibility)2;
				((UIElement)FWPanel).Visibility = (Visibility)2;
				((UIElement)FWProgressPanel).Visibility = (Visibility)2;
				((UIElement)FWOpenFailPanel).Visibility = (Visibility)2;
				((UIElement)FWUpdateNoticePanel).Visibility = (Visibility)2;
				((UIElement)FWUpdateNoticeDisablePanel).Visibility = (Visibility)2;
				((UIElement)NotHasDPPanel).Visibility = (Visibility)2;
				((UIElement)WrongFWFilePanel).Visibility = (Visibility)2;
				((UIElement)UpdateDeviceChangePanel).Visibility = (Visibility)0;
				((UIElement)FWFileFailDisablePanel).Visibility = (Visibility)0;
			}
			if ((int)((UIElement)MCUPanel).Visibility == 0 || (int)((UIElement)StartMCUUpdatingPanel).Visibility == 0)
			{
				((UIElement)StartMCUUpdatingPanel).Visibility = (Visibility)2;
				((UIElement)MCUPanel).Visibility = (Visibility)2;
				((UIElement)MCUProgressPanel).Visibility = (Visibility)2;
				((UIElement)MCUFWOpenFailPanel).Visibility = (Visibility)2;
				((UIElement)MCUFWFileFailDisablePanel).Visibility = (Visibility)2;
				((UIElement)UpdateDeviceChangePanel).Visibility = (Visibility)0;
			}
			if ((int)((UIElement)JoystickFWPanel).Visibility == 0 || (int)((UIElement)StartJoystickFWUpdatingPanel).Visibility == 0)
			{
				((UIElement)StartJoystickFWUpdatingPanel).Visibility = (Visibility)2;
				((UIElement)JoystickFWPanel).Visibility = (Visibility)2;
				((UIElement)JoystickFWProgressPanel).Visibility = (Visibility)2;
				((UIElement)JoystickFWOpenFailPanel).Visibility = (Visibility)2;
				((UIElement)JoystickFWFileFailDisablePanel).Visibility = (Visibility)2;
				((UIElement)UpdateDeviceChangePanel).Visibility = (Visibility)0;
			}
		});
	}

	private void viewModel_OnInitialDone(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			Init();
			UpdateSelectMonitorUI();
		});
	}

	private void viewModel_OnApplySetting(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)ProfileDisablePanel).Visibility = (Visibility)0;
			((UIElement)SettingContent).Visibility = (Visibility)2;
			((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
		});
	}

	private void viewModel_OnSettingDone(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)ProfileDisablePanel).Visibility = (Visibility)2;
			((UIElement)OnCheckDisablePanel).Visibility = (Visibility)2;
			((UIElement)OnSettingSendDisablePanel).Visibility = (Visibility)2;
		});
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (notifyIcon != null)
			{
				((Component)(object)notifyIcon).Dispose();
			}
			if (pincodeWindow != null)
			{
				((Window)pincodeWindow).Close();
			}
			microkeyUnit.Dispose();
			viewModel.Close();
		}
		Application.Current.Shutdown();
	}

	private IntPtr WndProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		switch (msg)
		{
		case 563:
		{
			ElevatedDragDropArgs elevatedDragDropArgs = ElevatedDragDropManager.Instance.HandleDragDropMessage(hWnd, msg, wParam, lParam);
			if (elevatedDragDropArgs == null)
			{
				break;
			}
			foreach (string file in elevatedDragDropArgs.Files)
			{
				if (!string.IsNullOrEmpty(file))
				{
					Console.WriteLine("Drop: " + file);
					if ((int)((UIElement)AIMenuContent).Visibility == 0 && menuPage != null)
					{
						menuPage.AddDropFilePath(file);
					}
				}
			}
			break;
		}
		case 689:
			try
			{
				switch (wParam.ToInt32())
				{
				case 1:
					viewModel.SessionChange(isChanged: true);
					break;
				case 2:
					viewModel.SessionChange(isChanged: false);
					break;
				}
			}
			catch
			{
			}
			break;
		case 1:
			GamingMonitor.Message.MsgSender.Send(2);
			break;
		case 537:
			_ = (IntPtr)msg;
			if (MonitorDeviceHelper.IsDeviceChanged(ref wParam))
			{
				viewModel.MonitorDeviceChange();
			}
			break;
		case 786:
			settingCtrl.ReceiveHotkey(wParam.ToInt32());
			break;
		case 4752:
			ShowInForeground();
			break;
		case 4757:
			viewModel.ReceiveLEDMsg((int)wParam, (int)lParam);
			break;
		case 4759:
			windowSettingControl.ReceiveMessage(msg, wParam, lParam);
			break;
		case 4758:
			((UIElement)TabContent).Visibility = (Visibility)2;
			((UIElement)AIMenuContent).Visibility = (Visibility)2;
			UpdateSelectMonitorUI();
			windowSettingControl.ReceiveMessage(msg, wParam, lParam);
			break;
		case 4865:
		{
			int selectedIndex = (int)wParam;
			if (!viewModel.CheckFWOnUpdating())
			{
				microkeyUnit.ChangeStatus(selectedIndex);
			}
			break;
		}
		case 32769:
			viewModel.ReceiveFWUpdatingMsg(wParam.ToInt32(), lParam.ToInt32());
			break;
		case 32778:
		{
			int wParam2 = (int)wParam;
			int lParam2 = (int)lParam;
			viewModel.ReceiveFWUpdatingMsg_NT68500(wParam2, lParam2, msg);
			Console.WriteLine("Updating... " + wParam2 + "/" + lParam2);
			break;
		}
		case 32780:
			viewModel.ReceiveFWUpdatingMsg_NT68500(wParam.ToInt32(), lParam.ToInt32(), msg);
			Console.WriteLine("Erasing...");
			break;
		case 32779:
		{
			int num = ((int)wParam * (int)lParam + 500) / 1000;
			viewModel.ReceiveFWUpdatingMsg_NT68500(wParam.ToInt32(), lParam.ToInt32(), msg);
			Console.WriteLine("...Erasing, Wait " + num);
			break;
		}
		case 32771:
			viewModel.ReceiveJoystickFWUpdateMessage((int)wParam, (int)lParam);
			break;
		case 32777:
			Console.WriteLine("Check ROM address fail");
			break;
		case 5713:
			MonitorControlLibrary.Helper.LogHelper.WriteLogList();
			break;
		}
		return IntPtr.Zero;
	}

	private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
	{
	}

	private void Window_SourceInitialized(object sender, EventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		hwndSrc = HwndSource.FromHwnd(new WindowInteropHelper((Window)(object)this).Handle);
		handle = hwndSrc.Handle;
		AppSetting.SetWindowHandle(handle);
		hwndSrc.AddHook(new HwndSourceHook(WndProc));
		MonitorDeviceHelper.RegisterHidNotification(handle);
		ElevatedDragDropManager.Instance.EnableDragDrop(handle);
		if (AppSetting.OnAutoStart)
		{
			((UIElement)this).Visibility = (Visibility)1;
		}
	}

	private void Window_Closed(object sender, EventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (hwndSrc != null)
		{
			hwndSrc.RemoveHook(new HwndSourceHook(WndProc));
		}
	}

	private void ControlRbtn_Checked(object sender, RoutedEventArgs e)
	{
	}

	private void RadioButton_Checked(object sender, RoutedEventArgs e)
	{
		if (!((ContentControl)((sender is RadioButton) ? sender : null)).Content.Equals("AIMenu"))
		{
			if (menuPage.GetProfileStatus())
			{
				((UIElement)AIMenuLeaveTipPanel).Visibility = (Visibility)0;
			}
			if (((Panel)TabContent).Children.Count > 0)
			{
				((ITabPage)((Panel)TabContent).Children[0]).Select();
			}
		}
	}

	private void Close_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)this).Visibility = (Visibility)1;
	}

	private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		try
		{
			if (CheckFWInfo.IsOpen)
			{
				CheckFWInfo.IsOpen = false;
			}
			((Window)this).DragMove();
		}
		catch
		{
		}
	}

	private void Button_Click_2(object sender, RoutedEventArgs e)
	{
		settingCtrl.SyncGlobalSetting();
		((Panel)SettingContent).Children.Clear();
		((Panel)SettingContent).Children.Add((UIElement)(object)settingCtrl);
		viewModel.SendSwitchMainPanelMsg();
		((UIElement)SettingContent).Visibility = (Visibility)0;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)0;
	}

	private void SelectMonitorBtn_Click(object sender, RoutedEventArgs e)
	{
		Button val = (Button)((sender is Button) ? sender : null);
		int value = 0;
		if (((FrameworkElement)val).Tag.ToString().Equals("left"))
		{
			value = -1;
		}
		else if (((FrameworkElement)val).Tag.ToString().Equals("right"))
		{
			value = 1;
		}
		if (viewModel.SelectMonitor(value))
		{
			((UIElement)DisablePanel).Visibility = (Visibility)0;
			((UIElement)ProfileDisablePanel).Visibility = (Visibility)0;
		}
	}

	private void UpdateUI()
	{
		UpdateUI_Init();
	}

	private void UpdateSelectMonitorUI()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (viewModel.SupportMonitors() && (int)((UIElement)LitePanel).Visibility == 2)
		{
			((UIElement)SelectMonitorPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)SelectMonitorPanel).Visibility = (Visibility)2;
		}
	}

	private void UpdateUI_Init()
	{
		if (AICtrl == null)
		{
			AICtrl = new MainPage();
			MainPage aICtrl = AICtrl;
			aICtrl.OnClosing = (MainPage.dlg_OnClosing)Delegate.Combine(aICtrl.OnClosing, new MainPage.dlg_OnClosing(AICtrl_OnClosing));
		}
		if (settingCtrl == null)
		{
			settingCtrl = new SettingControl();
			settingCtrl.OnCloseSetting += settingCtrl_OnCloseSetting;
			settingCtrl.OnSendingCommand += SettingCtrl_OnSendingCommand;
			settingCtrl.OnSendingCommandDone += SettingCtrl_OnSendingCommandDone;
			settingCtrl.OnFWUpdateOpen += SettingCtrl_OnFWUpdateOpen;
			settingCtrl.OnMCUUpdateOpen += SettingCtrl_OnMCUUpdateOpen;
			settingCtrl.OnJoystickFWUpdateOpen += SettingCtrl_OnJoystickFWUpdateOpen;
			settingCtrl.OnUpdateSpectrumBarStatus += SettingCtrl_OnUpdateSpectrumBarStatus;
			((Panel)SettingContent).Children.Add((UIElement)(object)settingCtrl);
		}
		settingCtrl.LoadMonitorSetting();
		settingCtrl.SetProfileInterface((IProfileCMDSending)((Panel)TabContent).Children[0]);
		viewModel.UpdateUI_RefreshText();
		UpdataUI_ExtendFunction();
	}

	private void MenuPage_OnShowImportWrongFile(object sender, EventArgs e)
	{
		((UIElement)AIMenuWrongFilePanel).Visibility = (Visibility)0;
	}

	private void MenuPage_OnShowOverridePanel(object sender, EventArgs e)
	{
		overrideProfile = (ProfileInfo)sender;
		((UIElement)AIMenuImportOverridePanel).Visibility = (Visibility)0;
	}

	private void MenuPage_OnShowAddAppPanel(object sender, EventArgs e)
	{
		((UIElement)AddAIMenuAppPanel).Visibility = (Visibility)0;
	}

	private void MenuPage_OnShowDeleteProfilePanel(object sender, EventArgs e)
	{
		((UIElement)CheckAIMenuDeletePanel).Visibility = (Visibility)0;
	}

	private void MenuPage_OnProfileApplyDone(object sender, EventArgs e)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)ProfileDisablePanel).Visibility = (Visibility)2;
		});
	}

	private void MenuPage_OnAppDetected(object sender, EventArgs e)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)ProfileDisablePanel).Visibility = (Visibility)0;
		});
	}

	private void SettingCtrl_OnUpdateSpectrumBarStatus(int value)
	{
		try
		{
			viewModel.SetMysticLightStatus(value);
		}
		catch
		{
		}
	}

	private void SettingCtrl_OnJoystickFWUpdateOpen()
	{
		viewModel.UpdateFirmwareUpdateTitle(LanguageProvider.FindString(LanguageProvider.ResourceType.Joystick));
		((UIElement)JoystickFWPanel).Visibility = (Visibility)0;
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)0;
		((UIElement)SettingContent).Visibility = (Visibility)2;
		viewModel.FWFileText = string.Empty;
		if (!viewModel.InitJoystickFWUpdateStatus())
		{
			((UIElement)InitUpdateFailPanel).Visibility = (Visibility)0;
			((UIElement)JoystickFWPanel).Visibility = (Visibility)2;
			((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)2;
		}
	}

	private void SettingCtrl_OnMCUUpdateOpen()
	{
		viewModel.UpdateFirmwareUpdateTitle("MCU");
		((UIElement)MCUPanel).Visibility = (Visibility)0;
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)0;
		((UIElement)SettingContent).Visibility = (Visibility)2;
		viewModel.FWFileText = string.Empty;
		if (!viewModel.InitMCUStatus())
		{
			((UIElement)InitUpdateFailPanel).Visibility = (Visibility)0;
			((UIElement)MCUPanel).Visibility = (Visibility)2;
			((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)2;
		}
	}

	private void SettingCtrl_OnFWUpdateOpen()
	{
		((UIElement)FWUpdateNoticePanel).Visibility = (Visibility)0;
		((UIElement)FWUpdateNoticeDisablePanel).Visibility = (Visibility)0;
	}

	private void ShowUpdateFWPanel()
	{
		viewModel.UpdateFirmwareUpdateTitle("Scaler");
		((UIElement)FWPanel).Visibility = (Visibility)0;
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)0;
		((UIElement)SettingContent).Visibility = (Visibility)2;
		viewModel.FWFileText = string.Empty;
		viewModel.EDIDFilesText = string.Empty;
		viewModel.UpdateFWUpdateUI();
		viewModel.InitFWStatus();
		if (viewModel.IsModelNeedToCheckPanelName())
		{
			viewModel.DisablePanelVisible = true;
			viewModel.CheckMonitorPanelName();
		}
	}

	private void SettingCtrl_OnSendingCommandDone(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)OnSettingSendDisablePanel).Visibility = (Visibility)2;
		});
	}

	private void SettingCtrl_OnSendingCommand(object sender, EventArgs e)
	{
		BaseCmdResult cmd = sender as BaseCmdResult;
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)OnSettingSendDisablePanel).Visibility = (Visibility)0;
			if (cmd != null && cmd.CmdType == CommandType.PenDriverSwitch)
			{
				viewModel.OneKeyCheckDone = false;
			}
		});
	}

	private void UpdataUI_ExtendFunction()
	{
		viewModel.UpdateUI_FuncWithUser();
		viewModel.UpdateUI_SmartRGB();
		viewModel.IsSupportAmbientLight();
		viewModel.IsSupportFaceRec();
		viewModel.ChangeLayoutByCulture();
		viewModel.CheckTrueColorSupport();
		ReadThemeType();
		settingCtrl.ChangeLayout(viewModel.GetCurModelType());
		if (viewModel.IsSupportOneKey())
		{
			viewModel.MicrokeyVisible = (Visibility)0;
		}
		else
		{
			viewModel.MicrokeyVisible = (Visibility)2;
		}
		if (GIModelFactory.CheckSupportJoystick(viewModel.GetCurModelType(), viewModel.GetUARTVersion()))
		{
			viewModel.JoystickVisible = (Visibility)0;
		}
		else
		{
			viewModel.JoystickVisible = (Visibility)2;
		}
		if (UpdateUI_FirmwareUpdate())
		{
			viewModel.FirmwareVisible = (Visibility)0;
		}
		else
		{
			viewModel.FirmwareVisible = (Visibility)2;
		}
	}

	private bool UpdateUI_FirmwareUpdate()
	{
		if (FWUpdaterDll.DeviceFactory.IsSupport(viewModel.GetCurModelType()))
		{
			return true;
		}
		if (MCUFWUpdateLibrary.DeviceFactory.IsSupported(viewModel.GetCurModelType()))
		{
			return true;
		}
		if (JoystickFWUpdateLibrary.DeviceFactory.IsSupported(viewModel.GetCurModelType()))
		{
			return true;
		}
		return false;
	}

	private void ReadThemeType()
	{
		string keyValue = string.Empty;
		RegistryUnit.TryGetKeyValue(RegistryUnit.ThemeSettingKeyPath, "Type", out keyValue);
		string text = "Resources\\Dictionary\\";
		switch (keyValue)
		{
		default:
			text += "RD_MainWindowDictionary_GI.xaml";
			curTheme = ThemeType.GI;
			break;
		case "MPG":
			text += "RD_MainWindowDictionary_MPG.xaml";
			curTheme = ThemeType.MPG;
			break;
		case "MAG":
			text += "RD_MainWindowDictionary_MAG.xaml";
			curTheme = ThemeType.MAG;
			break;
		case "MEG":
			text += "RD_MainWindowDictionary_MEG.xaml";
			curTheme = ThemeType.MEG;
			break;
		}
		ChangeTheme(text);
	}

	private void ChangeTheme(string filePath)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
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
		val.Source = new Uri(filePath, UriKind.Relative);
		((FrameworkElement)this).Resources.MergedDictionaries.Add(val);
	}

	private void AICtrl_OnClosing()
	{
		((UIElement)AIContent).Visibility = (Visibility)2;
		((UIElement)AIPageDiablePanel).Visibility = (Visibility)2;
	}

	private void UpdateUI_LEDBtn()
	{
		switch (viewModel.GetCurModelType())
		{
		case MonitorFactory.ModelType.MPG27C:
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
			if (viewModel.CheckSteelSeriesInstalled())
			{
				viewModel.SteelSeriesVisible = (Visibility)0;
			}
			else
			{
				viewModel.SteelSeriesVisible = (Visibility)2;
			}
			viewModel.MysticLightVisible = (Visibility)2;
			break;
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
			viewModel.SteelSeriesVisible = (Visibility)2;
			viewModel.MysticLightVisible = (Visibility)0;
			break;
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG271V:
		case MonitorFactory.ModelType.MAG272C:
		case MonitorFactory.ModelType.MAG272:
		case MonitorFactory.ModelType.MAG271CQP:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			viewModel.SteelSeriesVisible = (Visibility)2;
			viewModel.MysticLightVisible = (Visibility)2;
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

	private async Task AsyncUpdateUI_LEDBtn()
	{
		switch (viewModel.GetCurModelType())
		{
		case MonitorFactory.ModelType.MPG27C:
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
			if (viewModel.CheckSteelSeriesInstalled())
			{
				viewModel.SteelSeriesVisible = (Visibility)0;
			}
			else
			{
				viewModel.SteelSeriesVisible = (Visibility)2;
			}
			viewModel.MysticLightVisible = (Visibility)2;
			break;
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
			viewModel.SteelSeriesVisible = (Visibility)2;
			viewModel.MysticLightVisible = (Visibility)0;
			break;
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG271V:
		case MonitorFactory.ModelType.MAG272C:
		case MonitorFactory.ModelType.MAG272:
		case MonitorFactory.ModelType.MAG271CQP:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			viewModel.SteelSeriesVisible = (Visibility)2;
			viewModel.MysticLightVisible = (Visibility)2;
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

	private void settingCtrl_OnCloseSetting(object sender, EventArgs e)
	{
		((UIElement)SettingContent).Visibility = (Visibility)2;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
	}

	private void UpdateUI_Resize()
	{
		double num = 1.0;
		cSystemWidth = SystemParameters.PrimaryScreenWidth;
		if (SystemParameters.PrimaryScreenWidth <= 1920.0)
		{
			num = SystemParameters.PrimaryScreenWidth / 1920.0;
		}
		AppSetting.AppResizeFactor = num;
		defineHeight = 924.0 * num;
		defineWidth = 1512.0 * num;
		((FrameworkElement)this).Height = defineHeight;
		((FrameworkElement)this).Width = defineWidth;
	}

	private void viewModel_OnGetMonitorStatus(object sender, EventArgs e)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			if (((Panel)TabContent).Children.Count > 0)
			{
				((ITabPage)((Panel)TabContent).Children[0]).Unselect();
			}
			UserControl tabContent = viewModel.GetTabContent(LanguageProvider.FindString(LanguageProvider.ResourceType.Standard), sender);
			((Panel)TabContent).Children.Clear();
			((Panel)TabContent).Children.Add((UIElement)(object)tabContent);
			settingCtrl.SetProfileInterface((IProfileCMDSending)tabContent);
		});
		GamingMonitor.Message.MsgSender.LaunchWinDetector();
	}

	private void viewModel_OnLoadProfileDone(object sender, EventArgs e)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			MonitorControlLibrary.Helper.LogHelper.ConsoleLog("Collapse Refresh button panel start");
			((UIElement)DeviceLostTipPanel).Visibility = (Visibility)2;
			((UIElement)MonitorNotSupportTipPanel).Visibility = (Visibility)2;
			((UIElement)FreeSyncDisablePanel).Visibility = (Visibility)2;
			viewModel.SetRemoteStatus(enabled: true);
			MonitorControlLibrary.Helper.LogHelper.ConsoleLog("Collapse Refresh button panel end");
		});
	}

	private void Init()
	{
		UpdateUI();
	}

	private void DisplaySettingTimer_Tick(object sender, EventArgs e)
	{
	}

	private void InitialTray()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		if (notifyIcon == null)
		{
			notifyIcon = new NotifyIcon();
			notifyIcon.Text = "Gaming Intelligence";
			notifyIcon.Icon = Resources.GI_OSD_SW_APP_icon;
			notifyIcon.BalloonTipText = "Gaming Intelligence";
			notifyIcon.MouseClick += new MouseEventHandler(notifyIcon_MouseClick);
			notifyIcon.ContextMenu = new ContextMenu(InitMenuItems());
			notifyIcon.Visible = true;
			notifyIcon.ShowBalloonTip(500);
		}
	}

	private MenuItem[] InitMenuItems()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		MenuItem val = new MenuItem(LanguageProvider.FindString(LanguageProvider.ResourceType.Open));
		val.Click += mnOpen_Click;
		MenuItem val2 = new MenuItem("-");
		MenuItem val3 = new MenuItem(LanguageProvider.FindString(LanguageProvider.ResourceType.Exit));
		val3.Click += mnExit_Click;
		return (MenuItem[])(object)new MenuItem[3] { val, val2, val3 };
	}

	private void mnOpen_Click(object sender, EventArgs e)
	{
		if (StopFore())
		{
			StartFore();
		}
	}

	private void mnExit_Click(object sender, EventArgs e)
	{
		Dispose();
		CloseApp();
	}

	private void CloseApp()
	{
		App.IsShutdown = true;
		try
		{
			if (App.mutex != null)
			{
				App.mutex.Close();
				App.mutex.Dispose();
			}
		}
		catch
		{
		}
		try
		{
			if (App.standardMutex != null)
			{
				App.standardMutex.Close();
				App.standardMutex.Dispose();
			}
		}
		catch
		{
		}
		((Window)this).Close();
		Application.Current.Shutdown();
	}

	private void notifyIcon_MouseClick(object sender, MouseEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)e.Button != 2097152 && StopFore())
		{
			StartFore();
		}
	}

	private void RunFore()
	{
		try
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0015: Invalid comparison between Unknown and I4
				if (!((UIElement)this).IsVisible)
				{
					((Window)this).Show();
				}
				if ((int)((Window)this).WindowState == 1)
				{
					((Window)this).WindowState = (WindowState)0;
				}
			});
			Win32Api.FocusWindow(handle);
		}
		catch
		{
		}
	}

	private void StartFore()
	{
		StartForeThread = new Thread(RunFore);
		StartForeThread.IsBackground = true;
		StartForeThread.Start();
	}

	private bool StopFore()
	{
		if (StartForeThread != null)
		{
			if (StartForeThread.IsAlive)
			{
				return false;
			}
			try
			{
				StartForeThread.Abort();
			}
			catch
			{
			}
			finally
			{
				StartForeThread = null;
			}
			return true;
		}
		return true;
	}

	private void ShowInForeground()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		try
		{
			if (!((UIElement)this).IsVisible)
			{
				((Window)this).Show();
			}
			if ((int)((Window)this).WindowState == 1)
			{
				((Window)this).WindowState = (WindowState)0;
			}
			Win32Api.FocusWindow(handle);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	private void SetForegroundWindowInternal()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		try
		{
			if (!((UIElement)this).IsVisible)
			{
				((UIElement)this).Visibility = (Visibility)0;
			}
			Win32Api.PrepareSetForeground(handle);
			Win32Api.SetForegroundWindowInternal(handle);
			if ((int)((Window)this).WindowState == 1)
			{
				((Window)this).WindowState = (WindowState)0;
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	private void addProfileCtrl_OnCancel(object sender, EventArgs e)
	{
		((UIElement)AddProfilePanel).Visibility = (Visibility)2;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
	}

	private void addProfileCtrl_OnAddProfile(object sender, bool isImport)
	{
		ProfileInfo profileInfo = sender as ProfileInfo;
		viewModel.AddTabItem(profileInfo, isImport);
		UserControl tabContent = viewModel.GetTabContent(profileInfo.FileName, null);
		settingCtrl.SetProfileInterface((IProfileCMDSending)tabContent);
		try
		{
			((ITabPage)((Panel)TabContent).Children[0]).Unselect();
			((Panel)TabContent).Children.Clear();
			((Panel)TabContent).Children.Add((UIElement)(object)tabContent);
			((UIElement)AddProfilePanel).Visibility = (Visibility)2;
			((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
			((ITabPage)tabContent).Select();
			viewModel.SetPreProfile(profileInfo.FileName);
		}
		catch
		{
		}
	}

	private void Minize_Click(object sender, RoutedEventArgs e)
	{
		((Window)this).WindowState = (WindowState)1;
	}

	private void DeleteCancelBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)DeleteProfilePanel).Visibility = (Visibility)2;
	}

	private void DeleteBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.DeleteProfile();
		((UIElement)DeleteProfilePanel).Visibility = (Visibility)2;
	}

	private void SteelSeriesBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.LaunchSteelSeries();
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		pincodeWindow = new PopupWindow();
		((Window)pincodeWindow).Owner = (Window)(object)this;
	}

	private void ProfileDisablePanel_MouseDown(object sender, MouseButtonEventArgs e)
	{
		((RoutedEventArgs)e).Handled = true;
	}

	private void OptimizeRateBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void OnCheckRefreshRateSupport()
	{
	}

	private void ApplyDisplaySettingBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void CancelDisplaySettingBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void DisplaySettingFail_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)DisplaySettingFailPanel).Visibility = (Visibility)2;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
	}

	private void MysticLightBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.LaunchMysticLight();
	}

	private void Window_Closing(object sender, CancelEventArgs e)
	{
		if (!App.IsShutdown)
		{
			e.Cancel = true;
			((UIElement)this).Visibility = (Visibility)1;
		}
	}

	private void btn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void DisplaySettingNotSupport_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)DisplaySettingNotSupport).Visibility = (Visibility)2;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
	}

	private void DisplaySettingOptimized_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)DisplaySettingOptimized).Visibility = (Visibility)2;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
	}

	private void SplitWindowBtn_OnClick(object sender, RoutedEventArgs e)
	{
	}

	private void SettingWindowBtn_OnClick(object sender, RoutedEventArgs e)
	{
	}

	private void MainSwitchBtn_Click(object sender, RoutedEventArgs e)
	{
		SwitchToMainPage();
	}

	private void SwitchToMainPage()
	{
		viewModel.SendSwitchMainPanelMsg();
		((UIElement)LitePanel).Visibility = (Visibility)2;
		((UIElement)TabContent).Visibility = (Visibility)0;
		((UIElement)AIMenuContent).Visibility = (Visibility)0;
		UpdateSelectMonitorUI();
		viewModel.SetFunctionStatus(WindowViewModel.FunctionStatus.Main);
	}

	private void UserRecBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.SendSwitchMainPanelMsg();
		if (!RegistryUnit.GetFaceGDPRChecked())
		{
			((ToggleButton)GPDRCheckbox).IsChecked = false;
			((UIElement)GDPRPanel).Visibility = (Visibility)0;
			return;
		}
		((Panel)AIContent).Children.Clear();
		((Panel)AIContent).Children.Add((UIElement)(object)AICtrl);
		AICtrl.SwitchPage(0);
		((UIElement)AIContent).Visibility = (Visibility)0;
		((UIElement)AIPageDiablePanel).Visibility = (Visibility)0;
		InitFaceRec();
	}

	private void InitFaceRec()
	{
		Thread thread = new Thread(RunInitFaceRec);
		thread.IsBackground = true;
		thread.Start();
	}

	private void RunInitFaceRec()
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)ProfileDisablePanel).Visibility = (Visibility)0;
		});
		viewModel.CheckFaceRecEngine();
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)ProfileDisablePanel).Visibility = (Visibility)2;
		});
	}

	private void AmbientLightBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.SendSwitchMainPanelMsg();
		viewModel.StartAmbientLightDetection();
		viewModel.AmbientLightEnabled = true;
	}

	private void MicroKeyBtn_Click(object sender, RoutedEventArgs e)
	{
		((Panel)AIContent).Children.Clear();
		((Panel)AIContent).Children.Add((UIElement)(object)AICtrl);
		AICtrl.SwitchPage(1);
		((UIElement)AIContent).Visibility = (Visibility)0;
	}

	private void SmartRGBBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.SendSwitchMainPanelMsg();
		((Panel)AIContent).Children.Clear();
		((Panel)AIContent).Children.Add((UIElement)(object)AICtrl);
		AICtrl.SwitchPage(2);
		((UIElement)AIContent).Visibility = (Visibility)0;
		((UIElement)AIPageDiablePanel).Visibility = (Visibility)0;
	}

	private void OneKeyBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)LitePanel).Visibility = (Visibility)0;
		((UIElement)TabContent).Visibility = (Visibility)2;
		((UIElement)AIMenuContent).Visibility = (Visibility)2;
		UpdateSelectMonitorUI();
		viewModel.SetFunctionStatus(WindowViewModel.FunctionStatus.OneKey);
	}

	private void FaceDeleteCancelBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)FaceDeletePopupPanel).Visibility = (Visibility)2;
	}

	private void FaceDeleteBtn_Click(object sender, RoutedEventArgs e)
	{
		Button val = (Button)((sender is Button) ? sender : null);
		((UIElement)FaceDeletePopupPanel).Visibility = (Visibility)2;
		viewModel.OnDeleteFaceFileResult(result: true, Convert.ToInt32(((FrameworkElement)val).Tag));
	}

	private void GPDRCheckbox_Checked(object sender, RoutedEventArgs e)
	{
		((UIElement)GDPROKBtn).IsEnabled = true;
	}

	private void GPDRCheckbox_Unchecked(object sender, RoutedEventArgs e)
	{
		((UIElement)GDPROKBtn).IsEnabled = false;
	}

	private void GDPROKBtn_Click(object sender, RoutedEventArgs e)
	{
		RegistryUnit.SetGDPRCheck();
		((UIElement)GDPRPanel).Visibility = (Visibility)2;
		((Panel)AIContent).Children.Clear();
		((Panel)AIContent).Children.Add((UIElement)(object)AICtrl);
		AICtrl.SwitchPage(0);
		((UIElement)AIContent).Visibility = (Visibility)0;
		((UIElement)AIPageDiablePanel).Visibility = (Visibility)0;
		InitFaceRec();
	}

	private void GDPRCloseBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)GDPRPanel).Visibility = (Visibility)2;
	}

	private void OnStartFaceRec()
	{
		if (viewModel.GetFaceRecInitFailed())
		{
			((Panel)AIContent).Children.Clear();
			((Panel)AIContent).Children.Add((UIElement)(object)AICtrl);
			AICtrl.SwitchPage(0);
			((UIElement)AIContent).Visibility = (Visibility)0;
			((UIElement)AIPageDiablePanel).Visibility = (Visibility)0;
			return;
		}
		viewModel.OnSetLoginDone();
		if (viewModel.OnCheckExistFaceFile())
		{
			faceRecTimer.Start();
			((UIElement)OnRecognizationPanel).Visibility = (Visibility)0;
			viewModel.StartUserRecognization();
		}
		else
		{
			((Panel)AIContent).Children.Clear();
			((Panel)AIContent).Children.Add((UIElement)(object)AICtrl);
			AICtrl.SwitchPage(0);
			((UIElement)AIContent).Visibility = (Visibility)0;
			((UIElement)AIPageDiablePanel).Visibility = (Visibility)0;
		}
	}

	private void PolicyLink_RequestNavigate(object sender, RequestNavigateEventArgs e)
	{
		viewModel.OpenPolicyFile();
	}

	private void TermsLink_RequestNavigate(object sender, RequestNavigateEventArgs e)
	{
		viewModel.OpenTermsFile();
	}

	private void ArcSoftLink_RequestNavigate(object sender, RequestNavigateEventArgs e)
	{
		viewModel.NavigateToLink();
	}

	private void OnStartApplyDisplaySettingBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void OnStartCancelDisplaySettingBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void ECOCanel_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)ECOFriendlyPanel).Visibility = (Visibility)2;
		((UIElement)ECODisablePanel).Visibility = (Visibility)2;
	}

	private void ECOOFF_Click(object sender, RoutedEventArgs e)
	{
		settingCtrl.SetECOFriendlyOFF();
		((UIElement)ECOFriendlyPanel).Visibility = (Visibility)2;
		((UIElement)ECODisablePanel).Visibility = (Visibility)2;
	}

	private void DeviceRefreshBtn_Click(object sender, RoutedEventArgs e)
	{
		MonitorControlLibrary.Helper.LogHelper.ConsoleLog("Press Refresh button start");
		viewModel.RefreshDll();
		MonitorControlLibrary.Helper.LogHelper.ConsoleLog("Press Refresh button end");
	}

	private void CheckBox_Click(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked == true)
		{
			viewModel.AllowShowOptimizedRefreshRate(enable: false);
		}
		else
		{
			viewModel.AllowShowOptimizedRefreshRate(enable: true);
		}
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		viewModel.StopNonSleepForUpdateDone();
		((UIElement)StartUpdatingPanel).Visibility = (Visibility)2;
		((UIElement)UpdateFailPanel).Visibility = (Visibility)2;
		((UIElement)UpdateDonePanel).Visibility = (Visibility)2;
		((UIElement)UpdateDeviceChangePanel).Visibility = (Visibility)2;
		((UIElement)FWFileFailDisablePanel).Visibility = (Visibility)2;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)2;
		((UIElement)InitUpdateFailPanel).Visibility = (Visibility)2;
		if ((int)((UIElement)DisablePanel).Visibility == 0)
		{
			MonitorControlLibrary.Helper.LogHelper.ConsoleLog("Show refresh button panel for FW update");
			((UIElement)DeviceLostTipPanel).Visibility = (Visibility)0;
			((UIElement)MonitorNotSupportTipPanel).Visibility = (Visibility)2;
		}
	}

	private void FWClose_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)FWPanel).Visibility = (Visibility)2;
		((UIElement)StartUpdatingPanel).Visibility = (Visibility)2;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)2;
	}

	private void FWOpenBtn_Click(object sender, RoutedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		OpenFileDialog val = new OpenFileDialog
		{
			Filter = "(.hex, .bin)|*.hex;*.bin"
		};
		((FileDialog)val).FileOk += FDialog_FileOk;
		((CommonDialog)val).ShowDialog();
	}

	private void FDialog_FileOk(object sender, CancelEventArgs e)
	{
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		OpenFileDialog val = (OpenFileDialog)((sender is OpenFileDialog) ? sender : null);
		if (viewModel.IsCheckFWFileName())
		{
			int version = 0;
			if (viewModel.GetFWFileVersion(((FileDialog)val).FileName, out version))
			{
				if (!viewModel.CompareFWVersion(version))
				{
					((UIElement)WrongFWFilePanel).Visibility = (Visibility)0;
					((UIElement)FWFileFailDisablePanel).Visibility = ((UIElement)this).Visibility;
					return;
				}
			}
			else
			{
				string curFWName = string.Empty;
				if (!viewModel.CompareFileNameWithVersion(((FileDialog)val).SafeFileName, out curFWName))
				{
					((UIElement)WrongFWFilePanel).Visibility = (Visibility)0;
					((UIElement)FWFileFailDisablePanel).Visibility = ((UIElement)this).Visibility;
					Console.WriteLine("Wrong file to FW updated. Please download version:" + curFWName + " file.");
					return;
				}
			}
		}
		if (viewModel.OpenFWFile(((FileDialog)val).FileName))
		{
			if (viewModel.IsModelNeedToCheckPanelName() && !viewModel.CheckScalerFWFileCorrect())
			{
				((UIElement)CheckFWPanelNameFailPanel).Visibility = (Visibility)0;
				((UIElement)FWFileFailDisablePanel).Visibility = ((UIElement)this).Visibility;
				viewModel.FWFileText = string.Empty;
				viewModel.SetStartUpdateBtnEnabled(enable: false);
			}
			else if (viewModel.CheckIsRealtekScaler() && !viewModel.CheckScalerFWFileCorrect())
			{
				((UIElement)FWOpenFailPanel).Visibility = (Visibility)0;
				((UIElement)FWFileFailDisablePanel).Visibility = ((UIElement)this).Visibility;
				viewModel.FWFileText = string.Empty;
				viewModel.SetStartUpdateBtnEnabled(enable: false);
			}
			else
			{
				viewModel.FWFileText = ((FileDialog)val).FileName;
				viewModel.CheckReadyToUpdate();
			}
		}
		else
		{
			((UIElement)FWOpenFailPanel).Visibility = (Visibility)0;
			((UIElement)FWFileFailDisablePanel).Visibility = ((UIElement)this).Visibility;
			viewModel.FWFileText = string.Empty;
			viewModel.SetStartUpdateBtnEnabled(enable: false);
		}
	}

	private void FWStartBtn_Click(object sender, RoutedEventArgs e)
	{
		if (viewModel.StartFWUpdate())
		{
			((UIElement)FWProgressPanel).Visibility = (Visibility)0;
			((UIElement)StartUpdatingPanel).Visibility = (Visibility)2;
		}
	}

	private void CheckFWText_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		bool isOpen = CheckFWInfo.IsOpen;
		CheckFWInfo.IsOpen = !isOpen;
		((RoutedEventArgs)e).Handled = true;
	}

	private void FWInfoCloseButton_Click(object sender, RoutedEventArgs e)
	{
		CheckFWInfo.IsOpen = false;
	}

	private void CheckFWInfo_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		((RoutedEventArgs)e).Handled = true;
	}

	private void FWOpenFailBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)FWOpenFailPanel).Visibility = (Visibility)2;
		((UIElement)FWFileFailDisablePanel).Visibility = (Visibility)2;
	}

	private void EDIDOpenBtn_Click(object sender, RoutedEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		viewModel.EDIDFilesText = string.Empty;
		if ((int)((CommonDialog)fbDialog).ShowDialog() == 1 && !string.IsNullOrEmpty(fbDialog.SelectedPath))
		{
			if (viewModel.OpenEDIDFiles(fbDialog.SelectedPath))
			{
				viewModel.EDIDFilesText = fbDialog.SelectedPath;
			}
			else
			{
				((UIElement)FWOpenFailPanel).Visibility = (Visibility)0;
			}
		}
		viewModel.CheckReadyToUpdate();
	}

	private void ShowFWStartCheckBtn_Click(object sender, RoutedEventArgs e)
	{
		if (viewModel.CheckCurrentModelHasDPPort())
		{
			((UIElement)FWPanel).Visibility = (Visibility)2;
			((UIElement)StartUpdatingPanel).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)NotHasDPPanel).Visibility = (Visibility)0;
			((UIElement)FWFileFailDisablePanel).Visibility = (Visibility)0;
		}
	}

	private void NotHasDPBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)NotHasDPPanel).Visibility = (Visibility)2;
		((UIElement)FWFileFailDisablePanel).Visibility = (Visibility)2;
	}

	private void JoystickBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)LitePanel).Visibility = (Visibility)0;
		((UIElement)TabContent).Visibility = (Visibility)2;
		((UIElement)AIMenuContent).Visibility = (Visibility)2;
		UpdateSelectMonitorUI();
		viewModel.SetFunctionStatus(WindowViewModel.FunctionStatus.Joystick);
	}

	private void Window_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		try
		{
			_ = (bool)((DependencyPropertyChangedEventArgs)(ref e)).NewValue;
		}
		catch
		{
		}
	}

	private void TrueColorBtn_Click(object sender, RoutedEventArgs e)
	{
		Utility.LaunchApp();
	}

	private void MCUOpenBtn_Click(object sender, RoutedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		OpenFileDialog val = new OpenFileDialog
		{
			Filter = "(.bin)|*.bin"
		};
		((FileDialog)val).FileOk += FDialog_MCUFileOk;
		((CommonDialog)val).ShowDialog();
	}

	private void FDialog_MCUFileOk(object sender, CancelEventArgs e)
	{
		OpenFileDialog val = (OpenFileDialog)((sender is OpenFileDialog) ? sender : null);
		if (viewModel.OpenMCUFile(((FileDialog)val).FileName))
		{
			viewModel.FWFileText = ((FileDialog)val).FileName;
			viewModel.SetStartUpdateBtnEnabled(enable: true);
			return;
		}
		((UIElement)MCUFWOpenFailPanel).Visibility = (Visibility)0;
		((UIElement)MCUFWFileFailDisablePanel).Visibility = (Visibility)0;
		viewModel.FWFileText = string.Empty;
		viewModel.SetStartUpdateBtnEnabled(enable: false);
	}

	private void MCUStartBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)MCUPanel).Visibility = (Visibility)2;
		((UIElement)StartMCUUpdatingPanel).Visibility = (Visibility)0;
	}

	private void MCUClose_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)MCUPanel).Visibility = (Visibility)2;
		((UIElement)StartMCUUpdatingPanel).Visibility = (Visibility)2;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)2;
	}

	private void StartMCUUpdateButton_Click(object sender, RoutedEventArgs e)
	{
		if (viewModel.StartMCUUpdate(hwndSrc.Handle))
		{
			((UIElement)StartMCUUpdatingPanel).Visibility = (Visibility)2;
			((UIElement)MCUProgressPanel).Visibility = (Visibility)0;
		}
	}

	private void CancelMCUUpdateButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)StartMCUUpdatingPanel).Visibility = (Visibility)2;
		((UIElement)UpdateFailPanel).Visibility = (Visibility)2;
		((UIElement)UpdateDonePanel).Visibility = (Visibility)2;
		((UIElement)UpdateDeviceChangePanel).Visibility = (Visibility)2;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)2;
		if ((int)((UIElement)DisablePanel).Visibility == 0)
		{
			MonitorControlLibrary.Helper.LogHelper.ConsoleLog("Show refresh button panel for MCU FW update");
			((UIElement)DeviceLostTipPanel).Visibility = (Visibility)0;
			((UIElement)MonitorNotSupportTipPanel).Visibility = (Visibility)2;
		}
	}

	private void MCUFWOpenFailBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
		((UIElement)MCUFWOpenFailPanel).Visibility = (Visibility)2;
		((UIElement)MCUFWFileFailDisablePanel).Visibility = (Visibility)2;
	}

	private void JoystickFWOpenBtn_Click(object sender, RoutedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		OpenFileDialog val = new OpenFileDialog
		{
			Filter = "(.bin)|*.bin"
		};
		((FileDialog)val).FileOk += FDialog_JoystickFileOk;
		((CommonDialog)val).ShowDialog();
	}

	private void FDialog_JoystickFileOk(object sender, CancelEventArgs e)
	{
		OpenFileDialog val = (OpenFileDialog)((sender is OpenFileDialog) ? sender : null);
		if (viewModel.OpenJoystickFWFile(((FileDialog)val).FileName, hwndSrc.Handle))
		{
			viewModel.FWFileText = ((FileDialog)val).FileName;
			viewModel.SetStartUpdateBtnEnabled(enable: true);
			return;
		}
		((UIElement)JoystickFWOpenFailPanel).Visibility = (Visibility)0;
		((UIElement)JoystickFWFileFailDisablePanel).Visibility = (Visibility)0;
		viewModel.FWFileText = string.Empty;
		viewModel.SetStartUpdateBtnEnabled(enable: false);
	}

	private void JoystickFWStartBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)JoystickFWPanel).Visibility = (Visibility)2;
		((UIElement)StartJoystickFWUpdatingPanel).Visibility = (Visibility)0;
	}

	private void JoystickFWClose_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)JoystickFWPanel).Visibility = (Visibility)2;
		((UIElement)StartJoystickFWUpdatingPanel).Visibility = (Visibility)2;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)2;
	}

	private void StartJoystickFWUpdateButton_Click(object sender, RoutedEventArgs e)
	{
		if (viewModel.StartJoystickFWUpdate(hwndSrc.Handle))
		{
			((UIElement)StartJoystickFWUpdatingPanel).Visibility = (Visibility)2;
			((UIElement)JoystickFWProgressPanel).Visibility = (Visibility)0;
		}
	}

	private void CancelJoystickFWUpdateButton_Click(object sender, RoutedEventArgs e)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)StartJoystickFWUpdatingPanel).Visibility = (Visibility)2;
		((UIElement)UpdateFailPanel).Visibility = (Visibility)2;
		((UIElement)UpdateDonePanel).Visibility = (Visibility)2;
		((UIElement)UpdateDeviceChangePanel).Visibility = (Visibility)2;
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)2;
		if ((int)((UIElement)DisablePanel).Visibility == 0)
		{
			MonitorControlLibrary.Helper.LogHelper.ConsoleLog("Show refresh button panel for Joystick FW update");
			((UIElement)DeviceLostTipPanel).Visibility = (Visibility)0;
			((UIElement)MonitorNotSupportTipPanel).Visibility = (Visibility)2;
		}
	}

	private void JoystickFWOpenFailBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)SettingDisablePanel).Visibility = (Visibility)2;
		((UIElement)JoystickFWOpenFailPanel).Visibility = (Visibility)2;
		((UIElement)JoystickFWFileFailDisablePanel).Visibility = (Visibility)2;
	}

	private void SelectMonitorLeftBtn_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
	}

	private void SelectMonitorLeftBtn_PreviewMouseUp(object sender, MouseButtonEventArgs e)
	{
		Console.WriteLine("Pre Click Select Monitor");
		AppSetting.SetMonitorChange(value: true);
	}

	private void FWNoticeNextBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)0;
		((UIElement)SettingContent).Visibility = (Visibility)2;
		((UIElement)FWUpdateNoticePanel).Visibility = (Visibility)2;
		((UIElement)FWUpdateNoticeDisablePanel).Visibility = (Visibility)2;
		ShowUpdateFWPanel();
	}

	private void FWNoticeCanelBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)FWUpdateNoticePanel).Visibility = (Visibility)2;
		((UIElement)FWUpdateNoticeDisablePanel).Visibility = (Visibility)2;
		((UIElement)StartUpdatingPanel).Visibility = (Visibility)2;
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)2;
	}

	private void CheckFWPanelNameFailBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)CheckFWPanelNameFailPanel).Visibility = (Visibility)2;
		((UIElement)FWFileFailDisablePanel).Visibility = (Visibility)2;
	}

	private void NortonInstallBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.StartNortonInstall();
	}

	private void AIMenuButton_Checked(object sender, RoutedEventArgs e)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		if (menuPage == null)
		{
			if (viewModel.IsSupportLongCMD())
			{
				menuPage = new SyncPageControl_Long();
			}
			else
			{
				menuPage = new SyncPageControl_GI();
			}
			menuPage.Init();
			menuPage.OnAppDetected += MenuPage_OnAppDetected;
			menuPage.OnProfileApplyDone += MenuPage_OnProfileApplyDone;
			menuPage.OnShowDeleteProfilePanel += MenuPage_OnShowDeleteProfilePanel;
			menuPage.OnShowAddAppPanel += MenuPage_OnShowAddAppPanel;
			menuPage.OnShowOverridePanel += MenuPage_OnShowOverridePanel;
			menuPage.OnShowImportWrongFile += MenuPage_OnShowImportWrongFile;
		}
		else
		{
			menuPage.Init_UpdateUI();
			menuPage.UpdateResizeLayout();
		}
		menuPage.ChangeTheme(curTheme);
		((Panel)AIMenuContent).Children.Clear();
		((Panel)AIMenuContent).Children.Add((UIElement)(UserControl)menuPage);
		((UIElement)AIMenuContent).Visibility = (Visibility)0;
	}

	private void AIMenuButton_Unchecked(object sender, RoutedEventArgs e)
	{
		if (menuPage != null && menuPage.GetProfileStatus())
		{
			((UIElement)AIMenuLeaveTipPanel).Visibility = (Visibility)0;
		}
		((Panel)AIMenuContent).Children.Clear();
		((UIElement)AIMenuContent).Visibility = (Visibility)2;
	}

	private void AINoBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)AIMenuLeaveTipPanel).Visibility = (Visibility)2;
		menuPage.SetProfileChangeStatus(isChanged: false);
	}

	private void AIYesBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)AIMenuLeaveTipPanel).Visibility = (Visibility)2;
		menuPage.SaveProfileChanges();
	}

	private void AIDelCancelBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)CheckAIMenuDeletePanel).Visibility = (Visibility)2;
		menuPage.CancelDeleteProfile();
	}

	private void AIDelBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)CheckAIMenuDeletePanel).Visibility = (Visibility)2;
		menuPage.DeleteProfile();
	}

	private void WrongFWFilePanelButton_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)WrongFWFilePanel).Visibility = (Visibility)2;
		((UIElement)FWFileFailDisablePanel).Visibility = (Visibility)2;
	}

	private void MonitorControlRbtn_Checked(object sender, RoutedEventArgs e)
	{
		if (TabContent == null)
		{
			return;
		}
		((UIElement)TabContent).Visibility = (Visibility)0;
		if (((Panel)TabContent).Children.Count > 0)
		{
			((ITabPage)((Panel)TabContent).Children[0]).ChangeTheme(curTheme);
			if (!isChangeDevice)
			{
				((ITabPage)((Panel)TabContent).Children[0]).Select();
			}
			if (isChangeDevice)
			{
				isChangeDevice = false;
			}
		}
	}

	private void MonitorControlRbtn_Unchecked(object sender, RoutedEventArgs e)
	{
		((UIElement)TabContent).Visibility = (Visibility)2;
	}

	private void MysticLightRbtn_Checked(object sender, RoutedEventArgs e)
	{
		((UIElement)MysticLightDisable).Visibility = (Visibility)0;
		Task.Run(async delegate
		{
			await InitMysticLightCtrl();
			await UnShow();
		});
		if (mysticLightControl != null)
		{
			switch (curTheme)
			{
			default:
				mysticLightControl.MonitorType = MonitorType.GI;
				break;
			case ThemeType.MAG:
				mysticLightControl.MonitorType = MonitorType.MAG;
				break;
			case ThemeType.MEG:
				mysticLightControl.MonitorType = MonitorType.MEG;
				break;
			case ThemeType.MPG:
				mysticLightControl.MonitorType = MonitorType.MPG;
				break;
			}
		}
		((UIElement)MysticLightContent).Visibility = (Visibility)0;
	}

	private async Task UnShow()
	{
		await ((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)delegate
		{
			((UIElement)MysticLightDisable).Visibility = (Visibility)2;
		}, (DispatcherPriority)4, Array.Empty<object>());
	}

	private async Task InitMysticLightCtrlUI()
	{
		await ((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)delegate
		{
		}, (DispatcherPriority)4, Array.Empty<object>());
	}

	private async Task InitMysticLightCtrl()
	{
		await ((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)delegate
		{
			if (!viewModel.IsSupportMysticLight())
			{
				return;
			}
			try
			{
				if (mysticLightControl == null)
				{
					mysticLightControl = new MainUserControl();
					mysticLightControl.EditLedColorClicked += MysticLightControl_EditLedColorClicked;
					if (((Panel)MysticLightContent).Children.Count == 0)
					{
						((Panel)MysticLightContent).Children.Add((UIElement)(object)mysticLightControl);
					}
					switch (curTheme)
					{
					default:
						mysticLightControl.MonitorType = MonitorType.GI;
						break;
					case ThemeType.MAG:
						mysticLightControl.MonitorType = MonitorType.MAG;
						break;
					case ThemeType.MEG:
						mysticLightControl.MonitorType = MonitorType.MEG;
						break;
					case ThemeType.MPG:
						mysticLightControl.MonitorType = MonitorType.MPG;
						break;
					}
				}
			}
			catch
			{
			}
		}, (DispatcherPriority)4, Array.Empty<object>());
	}

	private async Task CloseMysticLightCtrl()
	{
		await ((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)delegate
		{
			try
			{
				if (mysticLightControl != null)
				{
					mysticLightControl = null;
				}
			}
			catch (Exception)
			{
			}
		}, (DispatcherPriority)4, Array.Empty<object>());
	}

	private void MysticLightControl_EditLedColorClicked(object sender, EventArgs e)
	{
		((FrameworkElement)this).Width = 1512.0;
		((FrameworkElement)this).Height = 924.0;
	}

	private void MysticLightRbtn_Unchecked(object sender, RoutedEventArgs e)
	{
		((UIElement)MysticLightContent).Visibility = (Visibility)2;
	}

	private void MonitorGKeyRbtn_Checked(object sender, RoutedEventArgs e)
	{
		if (((Panel)LitePanel).Children.Count > 0)
		{
			((Panel)LitePanel).Children.Clear();
		}
		if (ctrlOneKey == null)
		{
			ctrlOneKey = new CtrlOneKey();
		}
		((Panel)LitePanel).Children.Add((UIElement)(object)ctrlOneKey);
		ctrlOneKey.Select();
		ctrlOneKey.ChangeTheme(curTheme);
		((UIElement)LitePanel).Visibility = (Visibility)0;
		viewModel.SetFunctionStatus(WindowViewModel.FunctionStatus.OneKey);
	}

	private void MonitorGKeyRbtn_Unchecked(object sender, RoutedEventArgs e)
	{
		if (ctrlOneKey != null)
		{
			ctrlOneKey.Unselect();
		}
		((UIElement)LitePanel).Visibility = (Visibility)2;
	}

	private void KeyBoardHotketRbtn_Checked(object sender, RoutedEventArgs e)
	{
		if (keyboardHotkeyControl == null)
		{
			keyboardHotkeyControl = new KeyboardHotkeyControl();
			((Panel)KeyboardHotkeyContent).Children.Add((UIElement)(object)keyboardHotkeyControl);
		}
		if (keyboardHotkeyControl != null)
		{
			keyboardHotkeyControl.Init();
			((UIElement)KeyboardHotkeyContent).Visibility = (Visibility)0;
		}
		keyboardHotkeyControl.ChangeTheme(curTheme);
	}

	private void KeyBoardHotketRbtn_Unchecked(object sender, RoutedEventArgs e)
	{
		((UIElement)KeyboardHotkeyContent).Visibility = (Visibility)2;
	}

	private void JoystickSettingtRbtn_Checked(object sender, RoutedEventArgs e)
	{
		if (((Panel)LitePanel).Children.Count > 0)
		{
			((Panel)LitePanel).Children.Clear();
		}
		if (ctrlJoystick == null)
		{
			ctrlJoystick = new CtrlJoystick();
		}
		ctrlJoystick.ChangeTheme(curTheme);
		((Panel)LitePanel).Children.Add((UIElement)(object)ctrlJoystick);
		ctrlJoystick.Select();
		((UIElement)LitePanel).Visibility = (Visibility)0;
		viewModel.SetFunctionStatus(WindowViewModel.FunctionStatus.Joystick);
	}

	private void JoystickSettingtRbtn_Unchecked(object sender, RoutedEventArgs e)
	{
		if (ctrlJoystick != null)
		{
			ctrlJoystick.Unselect();
		}
		((UIElement)LitePanel).Visibility = (Visibility)2;
	}

	private void WindowsSettingRbtn_Checked(object sender, RoutedEventArgs e)
	{
		if (((Panel)LitePanel).Children.Count > 0)
		{
			((Panel)LitePanel).Children.Clear();
		}
		if (windowSettingControl == null)
		{
			windowSettingControl = new WindowSettingControl();
			windowSettingControl.onApplicationStart += WindowSettingControl_onApplicationStart;
			windowSettingControl.onApplicationDone += WindowSettingControl_onApplicationDone;
		}
		windowSettingControl.ChangeTheme(curTheme);
		((Panel)LitePanel).Children.Add((UIElement)(object)windowSettingControl);
		((UIElement)ContentBackground).Visibility = (Visibility)2;
		((UIElement)LitePanel).Visibility = (Visibility)0;
	}

	private void WindowSettingControl_onApplicationDone(object sender, EventArgs e)
	{
		Thread.Sleep(50);
		SetForegroundWindowInternal();
	}

	private void WindowSettingControl_onApplicationStart(object sender, EventArgs e)
	{
	}

	private void WindowsSettingRbtn_Unchecked(object sender, RoutedEventArgs e)
	{
		((UIElement)ContentBackground).Visibility = (Visibility)0;
		((UIElement)LitePanel).Visibility = (Visibility)2;
	}

	private void FirmwareUpdateRbtn_Checked(object sender, RoutedEventArgs e)
	{
		if (firmwareUpdateControl == null)
		{
			firmwareUpdateControl = new FirmwareUpdateControl();
			firmwareUpdateControl.OnFWUpdateOpen += FirmwareUpdateControl_OnFWUpdateOpen;
			firmwareUpdateControl.OnJoystickFWUpdateOpen += FirmwareUpdateControl_OnJoystickFWUpdateOpen;
			firmwareUpdateControl.OnMCUUpdateOpen += FirmwareUpdateControl_OnMCUUpdateOpen;
			((Panel)FirmwareUpdateContent).Children.Add((UIElement)(object)firmwareUpdateControl);
		}
		firmwareUpdateControl.ChangeTheme(curTheme);
		firmwareUpdateControl.Update();
		((UIElement)FirmwareUpdateContent).Visibility = (Visibility)0;
	}

	private void FirmwareUpdateRbtn_Unchecked(object sender, RoutedEventArgs e)
	{
		((UIElement)FirmwareUpdateContent).Visibility = (Visibility)2;
	}

	private void FirmwareUpdateControl_OnMCUUpdateOpen()
	{
		viewModel.UpdateFirmwareUpdateTitle("MCU");
		((UIElement)MCUPanel).Visibility = (Visibility)0;
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)0;
		((UIElement)SettingContent).Visibility = (Visibility)2;
		viewModel.FWFileText = string.Empty;
		if (!viewModel.InitMCUStatus())
		{
			((UIElement)InitUpdateFailPanel).Visibility = (Visibility)0;
			((UIElement)MCUPanel).Visibility = (Visibility)2;
			((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)2;
		}
	}

	private void FirmwareUpdateControl_OnJoystickFWUpdateOpen()
	{
		viewModel.UpdateFirmwareUpdateTitle(LanguageProvider.FindString(LanguageProvider.ResourceType.Joystick));
		((UIElement)JoystickFWPanel).Visibility = (Visibility)0;
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)0;
		((UIElement)SettingContent).Visibility = (Visibility)2;
		viewModel.FWFileText = string.Empty;
		if (!viewModel.InitJoystickFWUpdateStatus())
		{
			((UIElement)InitUpdateFailPanel).Visibility = (Visibility)0;
			((UIElement)JoystickFWPanel).Visibility = (Visibility)2;
			((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)2;
		}
	}

	private void FirmwareUpdateControl_OnFWUpdateOpen()
	{
		((UIElement)FWUpdateDisablePanel).Visibility = (Visibility)0;
		((UIElement)SettingContent).Visibility = (Visibility)2;
		((UIElement)FWUpdateNoticePanel).Visibility = (Visibility)2;
		((UIElement)FWUpdateNoticeDisablePanel).Visibility = (Visibility)2;
		ShowUpdateFWPanel();
	}

	private void ThemeSettingRbtn_Checked(object sender, RoutedEventArgs e)
	{
		if (themeSettingControl == null)
		{
			themeSettingControl = new ThemeSettingControl();
			themeSettingControl.OnThemeChange += ThemeSettingControl_OnThemeChange;
			((Panel)ThemeSettingContent).Children.Add((UIElement)(object)themeSettingControl);
		}
		themeSettingControl.Init();
		((UIElement)ThemeSettingContent).Visibility = (Visibility)0;
	}

	private void ThemeSettingControl_OnThemeChange(ThemeType type)
	{
		string text = "Resources\\Dictionary\\";
		text = type switch
		{
			ThemeType.MPG => text + "RD_MainWindowDictionary_MPG.xaml", 
			ThemeType.MAG => text + "RD_MainWindowDictionary_MAG.xaml", 
			ThemeType.MEG => text + "RD_MainWindowDictionary_MEG.xaml", 
			_ => text + "RD_MainWindowDictionary_GI.xaml", 
		};
		curTheme = type;
		ChangeTheme(text);
	}

	private void ThemeSettingRbtn_Unchecked(object sender, RoutedEventArgs e)
	{
		((UIElement)ThemeSettingContent).Visibility = (Visibility)2;
	}

	private void NaviKeyRbtn_Checked(object sender, RoutedEventArgs e)
	{
		if (naviKeyControl == null)
		{
			naviKeyControl = new NaviKeyControl();
			naviKeyControl.OnChangeNaviKey += NaviKeyControl_OnChangeNaviKey;
			((Panel)NaviKeyContent).Children.Add((UIElement)(object)naviKeyControl);
		}
		naviKeyControl.ChangeTheme(curTheme);
		naviKeyControl.LoadMonitorSetting();
		((UIElement)NaviKeyContent).Visibility = (Visibility)0;
	}

	private void NaviKeyControl_OnChangeNaviKey(object sender, EventArgs e)
	{
		((ITabPage)((Panel)TabContent).Children[0]).ReceiveNaviKeySetting(sender);
	}

	private void NaviKeyRbtn_Unchecked(object sender, RoutedEventArgs e)
	{
		((UIElement)NaviKeyContent).Visibility = (Visibility)2;
	}

	private void AIAddCancelBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)AddAIMenuAppPanel).Visibility = (Visibility)2;
		((UIElement)AIMenuWrongFileText).Visibility = (Visibility)2;
		((UIElement)AIAddBtn).IsEnabled = false;
		selectedAppName.Text = string.Empty;
		selectedFile = string.Empty;
	}

	private void AIAddBtn_Click(object sender, RoutedEventArgs e)
	{
		if (menuPage.AddAIMenuProfile(selectedFile, PageFactory.ModeType.User))
		{
			((UIElement)AddAIMenuAppPanel).Visibility = (Visibility)2;
			((UIElement)AIMenuWrongFileText).Visibility = (Visibility)2;
			((UIElement)AIAddBtn).IsEnabled = false;
			selectedAppName.Text = string.Empty;
		}
		else
		{
			((UIElement)AIMenuWrongFileText).Visibility = (Visibility)0;
			((UIElement)AIAddBtn).IsEnabled = false;
		}
		selectedFile = string.Empty;
	}

	private void SelectAppBtn_Click(object sender, RoutedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		OpenFileDialog val = new OpenFileDialog
		{
			Filter = "Executable files|*.exe;*.url",
			DereferenceLinks = true
		};
		((FileDialog)val).FileOk += OpenFileDialog_FileOk;
		((CommonDialog)val).ShowDialog();
	}

	private void OpenFileDialog_FileOk(object sender, CancelEventArgs e)
	{
		OpenFileDialog val = (OpenFileDialog)((sender is OpenFileDialog) ? sender : null);
		if (menuPage.CheckAppExist(((FileDialog)val).FileName))
		{
			string oldValue = Path.GetExtension(((FileDialog)val).FileName).ToLowerInvariant();
			string text = ((FileDialog)val).FileName.Split(new char[1] { Path.DirectorySeparatorChar }).Last().Replace(oldValue, string.Empty);
			((UIElement)AIAddBtn).IsEnabled = true;
			((UIElement)AIMenuWrongFileText).Visibility = (Visibility)2;
			selectedAppName.Text = text;
			selectedFile = ((FileDialog)val).FileName;
		}
		else
		{
			((UIElement)AIMenuWrongFileText).Visibility = (Visibility)0;
			((UIElement)AIAddBtn).IsEnabled = false;
			selectedFile = string.Empty;
		}
	}

	private void AIMenuProfileModeCBX_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ModeInfo modeInfo = (ModeInfo)((Selector)((sender is ComboBox) ? sender : null)).SelectedItem;
		if (modeInfo != null)
		{
			selectedMode = modeInfo.Type;
		}
	}

	private void AIOverrideCancelBtn_Click(object sender, RoutedEventArgs e)
	{
		overrideProfile = null;
		((UIElement)AIMenuImportOverridePanel).Visibility = (Visibility)2;
	}

	private void AIOverrideBtn_Click(object sender, RoutedEventArgs e)
	{
		menuPage.ImportOverrideProfile(overrideProfile);
		((UIElement)AIMenuImportOverridePanel).Visibility = (Visibility)2;
	}

	private void AIWrongProfileBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)AIMenuWrongFilePanel).Visibility = (Visibility)2;
	}

	private void AppWindow_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		Console.WriteLine("AppWindow:W:" + ((FrameworkElement)AppWindow).Width + " H:" + ((FrameworkElement)AppWindow).Height);
		Console.WriteLine("MainBg:W:" + ((FrameworkElement)MainBg).Width + " H:" + ((FrameworkElement)MainBg).Height);
		Console.WriteLine("MonitorControlRbtn:W:" + ((FrameworkElement)MonitorControlRbtn).ActualWidth + " H:" + ((FrameworkElement)MonitorControlRbtn).ActualWidth);
	}

	private void SizeBtn_Checked(object sender, RoutedEventArgs e)
	{
		((FrameworkElement)this).MaxHeight = double.PositiveInfinity;
		((FrameworkElement)this).MaxWidth = double.PositiveInfinity;
		((Window)this).WindowState = (WindowState)2;
	}

	private void SizeBtn_Unchecked(object sender, RoutedEventArgs e)
	{
		((Window)this).WindowState = (WindowState)0;
		((FrameworkElement)this).MaxHeight = 1196.0;
		((FrameworkElement)this).MaxWidth = 1960.0;
	}

	private void ImportProfileErrorBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)ImportFileErrorPanel).Visibility = (Visibility)2;
	}

	private void SiteCopyBtn_Click(object sender, RoutedEventArgs e)
	{
		Clipboard.SetText("https://www.msi.com/Landing/MSI-Commander-Unit#romote");
		ClipboardPopup.IsOpen = true;
	}

	private void MonitorDeviceCombobox_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		monitorIndex = ((Selector)val).SelectedIndex;
	}

	private void MonitorDeviceCombobox_DropDownClosed(object sender, EventArgs e)
	{
		int selectedIndex = ((Selector)((sender is ComboBox) ? sender : null)).SelectedIndex;
		if (selectedIndex == monitorIndex)
		{
			return;
		}
		monitorIndex = selectedIndex;
		if (viewModel.SelectMonitor(monitorIndex))
		{
			RemoveAImenuCtrl();
			if (((ToggleButton)MonitorControlRbtn).IsChecked == false)
			{
				isChangeDevice = true;
				((ToggleButton)MonitorControlRbtn).IsChecked = true;
			}
			((UIElement)DisablePanel).Visibility = (Visibility)0;
			((UIElement)ProfileDisablePanel).Visibility = (Visibility)0;
			if (mysticLightControl != null)
			{
				mysticLightControl.Dispose();
			}
			if (((Panel)MysticLightContent).Children.Count != 0)
			{
				((Panel)MysticLightContent).Children.Remove((UIElement)(object)mysticLightControl);
			}
			mysticLightControl = null;
		}
		Console.WriteLine("Current selected device List count:" + viewModel.MonitorList.Count);
		Console.WriteLine("Current selected device:" + viewModel.MonitorDeviceIndex);
	}

	private void RemoveAImenuCtrl()
	{
		if (menuPage != null)
		{
			menuPage.OnAppDetected -= MenuPage_OnAppDetected;
			menuPage.OnProfileApplyDone -= MenuPage_OnProfileApplyDone;
			menuPage.OnShowDeleteProfilePanel -= MenuPage_OnShowDeleteProfilePanel;
			menuPage.OnShowAddAppPanel -= MenuPage_OnShowAddAppPanel;
			menuPage.OnShowOverridePanel -= MenuPage_OnShowOverridePanel;
			menuPage.OnShowImportWrongFile -= MenuPage_OnShowImportWrongFile;
			menuPage = null;
			viewModel.AIMenuVisible = false;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/mainwindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Expected O, but got Unknown
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Expected O, but got Unknown
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Expected O, but got Unknown
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Expected O, but got Unknown
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Expected O, but got Unknown
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Expected O, but got Unknown
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Expected O, but got Unknown
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Expected O, but got Unknown
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Expected O, but got Unknown
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Expected O, but got Unknown
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Expected O, but got Unknown
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Expected O, but got Unknown
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Expected O, but got Unknown
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Expected O, but got Unknown
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Expected O, but got Unknown
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Expected O, but got Unknown
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Expected O, but got Unknown
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Expected O, but got Unknown
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Expected O, but got Unknown
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Expected O, but got Unknown
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Expected O, but got Unknown
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Expected O, but got Unknown
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Expected O, but got Unknown
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Expected O, but got Unknown
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Expected O, but got Unknown
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Expected O, but got Unknown
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Expected O, but got Unknown
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Expected O, but got Unknown
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Expected O, but got Unknown
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Expected O, but got Unknown
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Expected O, but got Unknown
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Expected O, but got Unknown
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Expected O, but got Unknown
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Expected O, but got Unknown
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Expected O, but got Unknown
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Expected O, but got Unknown
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Expected O, but got Unknown
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Expected O, but got Unknown
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Expected O, but got Unknown
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Expected O, but got Unknown
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Expected O, but got Unknown
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Expected O, but got Unknown
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Expected O, but got Unknown
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Expected O, but got Unknown
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Expected O, but got Unknown
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Expected O, but got Unknown
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_064f: Expected O, but got Unknown
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Expected O, but got Unknown
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Expected O, but got Unknown
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Expected O, but got Unknown
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Expected O, but got Unknown
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Expected O, but got Unknown
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Expected O, but got Unknown
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Expected O, but got Unknown
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Expected O, but got Unknown
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Expected O, but got Unknown
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Expected O, but got Unknown
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Expected O, but got Unknown
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Expected O, but got Unknown
		//IL_073e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Expected O, but got Unknown
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0755: Expected O, but got Unknown
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Expected O, but got Unknown
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Expected O, but got Unknown
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Expected O, but got Unknown
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0789: Expected O, but got Unknown
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Expected O, but got Unknown
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Expected O, but got Unknown
		//IL_07a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Expected O, but got Unknown
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c7: Expected O, but got Unknown
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Expected O, but got Unknown
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Expected O, but got Unknown
		//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Expected O, but got Unknown
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Expected O, but got Unknown
		//IL_0807: Unknown result type (might be due to invalid IL or missing references)
		//IL_0813: Unknown result type (might be due to invalid IL or missing references)
		//IL_081d: Expected O, but got Unknown
		//IL_0820: Unknown result type (might be due to invalid IL or missing references)
		//IL_082a: Expected O, but got Unknown
		//IL_082c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0838: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Expected O, but got Unknown
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Expected O, but got Unknown
		//IL_0851: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0867: Expected O, but got Unknown
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Expected O, but got Unknown
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Expected O, but got Unknown
		//IL_088e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0898: Expected O, but got Unknown
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Expected O, but got Unknown
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Expected O, but got Unknown
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Expected O, but got Unknown
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e1: Expected O, but got Unknown
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ee: Expected O, but got Unknown
		//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Expected O, but got Unknown
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Expected O, but got Unknown
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Expected O, but got Unknown
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Expected O, but got Unknown
		//IL_092f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0939: Expected O, but got Unknown
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Expected O, but got Unknown
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_095d: Expected O, but got Unknown
		//IL_0960: Unknown result type (might be due to invalid IL or missing references)
		//IL_096a: Expected O, but got Unknown
		//IL_096d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0977: Expected O, but got Unknown
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_098e: Expected O, but got Unknown
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Expected O, but got Unknown
		//IL_09a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b2: Expected O, but got Unknown
		//IL_09b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bf: Expected O, but got Unknown
		//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d6: Expected O, but got Unknown
		//IL_09d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e3: Expected O, but got Unknown
		//IL_09f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fa: Expected O, but got Unknown
		//IL_09fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a07: Expected O, but got Unknown
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1e: Expected O, but got Unknown
		//IL_0a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Expected O, but got Unknown
		//IL_0a38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a42: Expected O, but got Unknown
		//IL_0a4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a59: Expected O, but got Unknown
		//IL_0a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a66: Expected O, but got Unknown
		//IL_0a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a73: Expected O, but got Unknown
		//IL_0a76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a80: Expected O, but got Unknown
		//IL_0a83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8d: Expected O, but got Unknown
		//IL_0a90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9a: Expected O, but got Unknown
		//IL_0aa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab1: Expected O, but got Unknown
		//IL_0ab4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abe: Expected O, but got Unknown
		//IL_0ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acb: Expected O, but got Unknown
		//IL_0ace: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad8: Expected O, but got Unknown
		//IL_0ae5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aef: Expected O, but got Unknown
		//IL_0af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afc: Expected O, but got Unknown
		//IL_0b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b13: Expected O, but got Unknown
		//IL_0b16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b20: Expected O, but got Unknown
		//IL_0b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2d: Expected O, but got Unknown
		//IL_0b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Expected O, but got Unknown
		//IL_0b47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b51: Expected O, but got Unknown
		//IL_0b54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5e: Expected O, but got Unknown
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b75: Expected O, but got Unknown
		//IL_0b78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b82: Expected O, but got Unknown
		//IL_0b85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8f: Expected O, but got Unknown
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba6: Expected O, but got Unknown
		//IL_0ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb3: Expected O, but got Unknown
		//IL_0bb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc0: Expected O, but got Unknown
		//IL_0bcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd7: Expected O, but got Unknown
		//IL_0bda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Expected O, but got Unknown
		//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf1: Expected O, but got Unknown
		//IL_0bfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c08: Expected O, but got Unknown
		//IL_0c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c15: Expected O, but got Unknown
		//IL_0c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2c: Expected O, but got Unknown
		//IL_0c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c39: Expected O, but got Unknown
		//IL_0c3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c46: Expected O, but got Unknown
		//IL_0c49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c53: Expected O, but got Unknown
		//IL_0c56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c60: Expected O, but got Unknown
		//IL_0c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c77: Expected O, but got Unknown
		//IL_0c7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c84: Expected O, but got Unknown
		//IL_0c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9b: Expected O, but got Unknown
		//IL_0c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca8: Expected O, but got Unknown
		//IL_0cb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbf: Expected O, but got Unknown
		//IL_0cc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccc: Expected O, but got Unknown
		//IL_0ccf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd9: Expected O, but got Unknown
		//IL_0ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf0: Expected O, but got Unknown
		//IL_0cf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfd: Expected O, but got Unknown
		//IL_0d0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d14: Expected O, but got Unknown
		//IL_0d17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d21: Expected O, but got Unknown
		//IL_0d24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2e: Expected O, but got Unknown
		//IL_0d3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d45: Expected O, but got Unknown
		//IL_0d48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d52: Expected O, but got Unknown
		//IL_0d5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d69: Expected O, but got Unknown
		//IL_0d6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d76: Expected O, but got Unknown
		//IL_0d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8e: Expected O, but got Unknown
		//IL_0d91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9b: Expected O, but got Unknown
		//IL_0d9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db3: Expected O, but got Unknown
		//IL_0db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc0: Expected O, but got Unknown
		//IL_0dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcd: Expected O, but got Unknown
		//IL_0dd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dda: Expected O, but got Unknown
		//IL_0ddd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de7: Expected O, but got Unknown
		//IL_0df4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfe: Expected O, but got Unknown
		//IL_0e01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0b: Expected O, but got Unknown
		//IL_0e18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e22: Expected O, but got Unknown
		//IL_0e25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2f: Expected O, but got Unknown
		//IL_0e32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3c: Expected O, but got Unknown
		//IL_0e49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e53: Expected O, but got Unknown
		//IL_0e56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e60: Expected O, but got Unknown
		//IL_0e6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e77: Expected O, but got Unknown
		//IL_0e79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8f: Expected O, but got Unknown
		//IL_0e92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9c: Expected O, but got Unknown
		//IL_0ea9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb3: Expected O, but got Unknown
		//IL_0eb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec0: Expected O, but got Unknown
		//IL_0ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed7: Expected O, but got Unknown
		//IL_0eda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee4: Expected O, but got Unknown
		//IL_0ef1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efb: Expected O, but got Unknown
		//IL_0efe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f08: Expected O, but got Unknown
		//IL_0f15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1f: Expected O, but got Unknown
		//IL_0f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2c: Expected O, but got Unknown
		//IL_0f2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f39: Expected O, but got Unknown
		//IL_0f46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f50: Expected O, but got Unknown
		//IL_0f53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5d: Expected O, but got Unknown
		//IL_0f5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f75: Expected O, but got Unknown
		//IL_0f78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f82: Expected O, but got Unknown
		//IL_0f84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9a: Expected O, but got Unknown
		//IL_0f9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa7: Expected O, but got Unknown
		//IL_0fa9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbf: Expected O, but got Unknown
		//IL_0fc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd7: Expected O, but got Unknown
		//IL_0fda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe4: Expected O, but got Unknown
		//IL_0fe7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff1: Expected O, but got Unknown
		//IL_0ff4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffe: Expected O, but got Unknown
		//IL_100b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1015: Expected O, but got Unknown
		//IL_1018: Unknown result type (might be due to invalid IL or missing references)
		//IL_1022: Expected O, but got Unknown
		//IL_1025: Unknown result type (might be due to invalid IL or missing references)
		//IL_102f: Expected O, but got Unknown
		//IL_103c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1046: Expected O, but got Unknown
		//IL_1049: Unknown result type (might be due to invalid IL or missing references)
		//IL_1053: Expected O, but got Unknown
		//IL_1055: Unknown result type (might be due to invalid IL or missing references)
		//IL_1061: Unknown result type (might be due to invalid IL or missing references)
		//IL_106b: Expected O, but got Unknown
		//IL_106e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1078: Expected O, but got Unknown
		//IL_107a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1086: Unknown result type (might be due to invalid IL or missing references)
		//IL_1090: Expected O, but got Unknown
		//IL_1093: Unknown result type (might be due to invalid IL or missing references)
		//IL_109d: Expected O, but got Unknown
		//IL_109f: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b5: Expected O, but got Unknown
		//IL_10b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c2: Expected O, but got Unknown
		//IL_10c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10da: Expected O, but got Unknown
		//IL_10dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e7: Expected O, but got Unknown
		//IL_10ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f4: Expected O, but got Unknown
		//IL_1101: Unknown result type (might be due to invalid IL or missing references)
		//IL_110b: Expected O, but got Unknown
		//IL_110e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1118: Expected O, but got Unknown
		//IL_1125: Unknown result type (might be due to invalid IL or missing references)
		//IL_112f: Expected O, but got Unknown
		//IL_1132: Unknown result type (might be due to invalid IL or missing references)
		//IL_113c: Expected O, but got Unknown
		//IL_1149: Unknown result type (might be due to invalid IL or missing references)
		//IL_1153: Expected O, but got Unknown
		//IL_1156: Unknown result type (might be due to invalid IL or missing references)
		//IL_1160: Expected O, but got Unknown
		//IL_1163: Unknown result type (might be due to invalid IL or missing references)
		//IL_116d: Expected O, but got Unknown
		//IL_116f: Unknown result type (might be due to invalid IL or missing references)
		//IL_117b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1185: Expected O, but got Unknown
		//IL_1187: Unknown result type (might be due to invalid IL or missing references)
		//IL_1193: Unknown result type (might be due to invalid IL or missing references)
		//IL_119d: Expected O, but got Unknown
		//IL_11a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11aa: Expected O, but got Unknown
		//IL_11ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b7: Expected O, but got Unknown
		//IL_11ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c4: Expected O, but got Unknown
		//IL_11d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11db: Expected O, but got Unknown
		//IL_11de: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e8: Expected O, but got Unknown
		//IL_11eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f5: Expected O, but got Unknown
		//IL_1202: Unknown result type (might be due to invalid IL or missing references)
		//IL_120c: Expected O, but got Unknown
		//IL_120f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1219: Expected O, but got Unknown
		//IL_1226: Unknown result type (might be due to invalid IL or missing references)
		//IL_1230: Expected O, but got Unknown
		//IL_1233: Unknown result type (might be due to invalid IL or missing references)
		//IL_123d: Expected O, but got Unknown
		//IL_124a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1254: Expected O, but got Unknown
		//IL_1257: Unknown result type (might be due to invalid IL or missing references)
		//IL_1261: Expected O, but got Unknown
		//IL_1264: Unknown result type (might be due to invalid IL or missing references)
		//IL_126e: Expected O, but got Unknown
		//IL_1270: Unknown result type (might be due to invalid IL or missing references)
		//IL_127c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1286: Expected O, but got Unknown
		//IL_1288: Unknown result type (might be due to invalid IL or missing references)
		//IL_1294: Unknown result type (might be due to invalid IL or missing references)
		//IL_129e: Expected O, but got Unknown
		//IL_12a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ab: Expected O, but got Unknown
		//IL_12ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b8: Expected O, but got Unknown
		//IL_12bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c5: Expected O, but got Unknown
		//IL_12d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12dc: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			AppWindow = (MainWindow)target;
			((Window)AppWindow).SourceInitialized += Window_SourceInitialized;
			((UIElement)AppWindow).MouseLeftButtonDown += new MouseButtonEventHandler(Window_MouseLeftButtonDown);
			((FrameworkElement)AppWindow).Loaded += new RoutedEventHandler(Window_Loaded);
			((Window)AppWindow).Closing += Window_Closing;
			((UIElement)AppWindow).IsVisibleChanged += new DependencyPropertyChangedEventHandler(Window_IsVisibleChanged);
			((FrameworkElement)AppWindow).SizeChanged += new SizeChangedEventHandler(AppWindow_SizeChanged);
			((Window)AppWindow).Closed += Window_Closed;
			break;
		case 2:
			MainBg = (Grid)target;
			break;
		case 5:
			Main = (Grid)target;
			break;
		case 6:
			ContentGridHeight = (RowDefinition)target;
			break;
		case 7:
			FuncBtnWidth = (ColumnDefinition)target;
			break;
		case 8:
			ContentGridWidth = (ColumnDefinition)target;
			break;
		case 9:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Minize_Click);
			break;
		case 10:
			SizeBtn = (ToggleButton)target;
			SizeBtn.Checked += new RoutedEventHandler(SizeBtn_Checked);
			SizeBtn.Unchecked += new RoutedEventHandler(SizeBtn_Unchecked);
			break;
		case 11:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Close_Click);
			break;
		case 12:
			QRCodePanel = (StackPanel)target;
			break;
		case 13:
			SelectMonitorPanel = (Grid)target;
			break;
		case 14:
			MonitorDeviceCombobox = (ComboBox)target;
			MonitorDeviceCombobox.DropDownOpened += MonitorDeviceCombobox_DropDownOpened;
			MonitorDeviceCombobox.DropDownClosed += MonitorDeviceCombobox_DropDownClosed;
			break;
		case 15:
			ContentBackground = (Border)target;
			break;
		case 16:
			TabContent = (Grid)target;
			break;
		case 17:
			AIMenuContent = (Grid)target;
			break;
		case 18:
			MysticLightContent = (Grid)target;
			break;
		case 19:
			MysticLightDisable = (Grid)target;
			break;
		case 20:
			KeyboardHotkeyContent = (Grid)target;
			break;
		case 21:
			LitePanel = (Grid)target;
			break;
		case 22:
			FirmwareUpdateContent = (Grid)target;
			break;
		case 23:
			ThemeSettingContent = (Grid)target;
			break;
		case 24:
			NaviKeyContent = (Grid)target;
			break;
		case 25:
			MonitorControlRbtn = (RadioButton)target;
			((ToggleButton)MonitorControlRbtn).Checked += new RoutedEventHandler(MonitorControlRbtn_Checked);
			((ToggleButton)MonitorControlRbtn).Unchecked += new RoutedEventHandler(MonitorControlRbtn_Unchecked);
			break;
		case 26:
			AIMenuRbtn = (RadioButton)target;
			((ToggleButton)AIMenuRbtn).Checked += new RoutedEventHandler(AIMenuButton_Checked);
			((ToggleButton)AIMenuRbtn).Unchecked += new RoutedEventHandler(AIMenuButton_Unchecked);
			break;
		case 27:
			MysticLightRbtn = (RadioButton)target;
			((ToggleButton)MysticLightRbtn).Checked += new RoutedEventHandler(MysticLightRbtn_Checked);
			((ToggleButton)MysticLightRbtn).Unchecked += new RoutedEventHandler(MysticLightRbtn_Unchecked);
			break;
		case 28:
			MonitorGKeyRbtn = (RadioButton)target;
			((ToggleButton)MonitorGKeyRbtn).Checked += new RoutedEventHandler(MonitorGKeyRbtn_Checked);
			((ToggleButton)MonitorGKeyRbtn).Unchecked += new RoutedEventHandler(MonitorGKeyRbtn_Unchecked);
			break;
		case 29:
			KeyBoardHotketRbtn = (RadioButton)target;
			((ToggleButton)KeyBoardHotketRbtn).Checked += new RoutedEventHandler(KeyBoardHotketRbtn_Checked);
			((ToggleButton)KeyBoardHotketRbtn).Unchecked += new RoutedEventHandler(KeyBoardHotketRbtn_Unchecked);
			break;
		case 30:
			JoystickSettingtRbtn = (RadioButton)target;
			((ToggleButton)JoystickSettingtRbtn).Checked += new RoutedEventHandler(JoystickSettingtRbtn_Checked);
			((ToggleButton)JoystickSettingtRbtn).Unchecked += new RoutedEventHandler(JoystickSettingtRbtn_Unchecked);
			break;
		case 31:
			WindowsSettingRbtn = (RadioButton)target;
			((ToggleButton)WindowsSettingRbtn).Checked += new RoutedEventHandler(WindowsSettingRbtn_Checked);
			((ToggleButton)WindowsSettingRbtn).Unchecked += new RoutedEventHandler(WindowsSettingRbtn_Unchecked);
			break;
		case 32:
			FirmwareUpdateRbtn = (RadioButton)target;
			((ToggleButton)FirmwareUpdateRbtn).Checked += new RoutedEventHandler(FirmwareUpdateRbtn_Checked);
			((ToggleButton)FirmwareUpdateRbtn).Unchecked += new RoutedEventHandler(FirmwareUpdateRbtn_Unchecked);
			break;
		case 33:
			ThemeSettingRbtn = (RadioButton)target;
			((ToggleButton)ThemeSettingRbtn).Checked += new RoutedEventHandler(ThemeSettingRbtn_Checked);
			((ToggleButton)ThemeSettingRbtn).Unchecked += new RoutedEventHandler(ThemeSettingRbtn_Unchecked);
			break;
		case 34:
			NaviKeyRbtn = (RadioButton)target;
			((ToggleButton)NaviKeyRbtn).Checked += new RoutedEventHandler(NaviKeyRbtn_Checked);
			((ToggleButton)NaviKeyRbtn).Unchecked += new RoutedEventHandler(NaviKeyRbtn_Unchecked);
			break;
		case 35:
			SmallQRCodeBtn = (ToggleButton)target;
			break;
		case 36:
			SiteCopyBtn = (Button)target;
			((ButtonBase)SiteCopyBtn).Click += new RoutedEventHandler(SiteCopyBtn_Click);
			break;
		case 37:
			ClipboardPopup = (Popup)target;
			break;
		case 38:
			FreeSyncDisablePanel = (Grid)target;
			break;
		case 39:
			SettingDisablePanel = (Grid)target;
			break;
		case 40:
			AddProfilePanel = (Grid)target;
			break;
		case 41:
			SettingContent = (Grid)target;
			break;
		case 42:
			OnSettingSendDisablePanel = (Grid)target;
			break;
		case 43:
			DisplaySettingPanel = (Grid)target;
			break;
		case 44:
			ApplyDisplaySettingBtn = (Button)target;
			((ButtonBase)ApplyDisplaySettingBtn).Click += new RoutedEventHandler(ApplyDisplaySettingBtn_Click);
			break;
		case 45:
			CancelDisplaySettingBtn = (Button)target;
			((ButtonBase)CancelDisplaySettingBtn).Click += new RoutedEventHandler(CancelDisplaySettingBtn_Click);
			break;
		case 46:
			DisplaySettingText = (TextBlock)target;
			break;
		case 47:
			DisplaySettingNotSupport = (Grid)target;
			break;
		case 48:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(DisplaySettingNotSupport_Click);
			break;
		case 49:
			DisplaySettingOptimized = (Grid)target;
			break;
		case 50:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(DisplaySettingOptimized_Click);
			break;
		case 51:
			DisplaySettingFailPanel = (Grid)target;
			break;
		case 52:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(DisplaySettingFail_Click);
			break;
		case 53:
			OnStartDisplaySettingPanel = (Grid)target;
			break;
		case 54:
			OnStartApplyDisplaySettingBtn = (Button)target;
			((ButtonBase)OnStartApplyDisplaySettingBtn).Click += new RoutedEventHandler(OnStartApplyDisplaySettingBtn_Click);
			break;
		case 55:
			OnStartCancelDisplaySettingBtn = (Button)target;
			((ButtonBase)OnStartCancelDisplaySettingBtn).Click += new RoutedEventHandler(OnStartCancelDisplaySettingBtn_Click);
			break;
		case 56:
			OnStartRefreshCheckBox = (StackPanel)target;
			break;
		case 57:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(CheckBox_Click);
			break;
		case 58:
			AIPageDiablePanel = (Grid)target;
			break;
		case 59:
			AIContent = (Grid)target;
			break;
		case 60:
			OnRecognizationPanel = (Grid)target;
			break;
		case 61:
			FaceDeletePopupPanel = (Grid)target;
			break;
		case 62:
			FaceDeleteCancelBtn = (Button)target;
			((ButtonBase)FaceDeleteCancelBtn).Click += new RoutedEventHandler(FaceDeleteCancelBtn_Click);
			break;
		case 63:
			FaceDeleteBtn = (Button)target;
			((ButtonBase)FaceDeleteBtn).Click += new RoutedEventHandler(FaceDeleteBtn_Click);
			break;
		case 64:
			GDPRPanel = (Grid)target;
			break;
		case 65:
			GDPRCloseBtn = (Button)target;
			((ButtonBase)GDPRCloseBtn).Click += new RoutedEventHandler(GDPRCloseBtn_Click);
			break;
		case 66:
			PolicyLink = (Hyperlink)target;
			PolicyLink.RequestNavigate += new RequestNavigateEventHandler(PolicyLink_RequestNavigate);
			break;
		case 67:
			TermsLink = (Hyperlink)target;
			TermsLink.RequestNavigate += new RequestNavigateEventHandler(TermsLink_RequestNavigate);
			break;
		case 68:
			ArcSoftLink = (Hyperlink)target;
			ArcSoftLink.RequestNavigate += new RequestNavigateEventHandler(ArcSoftLink_RequestNavigate);
			break;
		case 69:
			GPDRCheckbox = (CheckBox)target;
			((ToggleButton)GPDRCheckbox).Checked += new RoutedEventHandler(GPDRCheckbox_Checked);
			((ToggleButton)GPDRCheckbox).Unchecked += new RoutedEventHandler(GPDRCheckbox_Unchecked);
			break;
		case 70:
			GDPROKBtn = (Button)target;
			((ButtonBase)GDPROKBtn).Click += new RoutedEventHandler(GDPROKBtn_Click);
			break;
		case 71:
			OnAmbientLightPanel = (Grid)target;
			break;
		case 72:
			OnLocationPanel = (Grid)target;
			break;
		case 73:
			OneKeyCheckStatus = (Grid)target;
			break;
		case 74:
			DisablePanel = (Grid)target;
			break;
		case 75:
			ProfileDisablePanel = (Grid)target;
			((UIElement)ProfileDisablePanel).MouseDown += new MouseButtonEventHandler(ProfileDisablePanel_MouseDown);
			break;
		case 76:
			OnCheckDisablePanel = (Grid)target;
			break;
		case 77:
			DeleteProfilePanel = (Grid)target;
			break;
		case 78:
			DeleteCancelBtn = (Button)target;
			((ButtonBase)DeleteCancelBtn).Click += new RoutedEventHandler(DeleteCancelBtn_Click);
			break;
		case 79:
			DeleteBtn = (Button)target;
			((ButtonBase)DeleteBtn).Click += new RoutedEventHandler(DeleteBtn_Click);
			break;
		case 80:
			ECODisablePanel = (Grid)target;
			break;
		case 81:
			ECOFriendlyPanel = (Grid)target;
			break;
		case 82:
			ECOCancel = (Button)target;
			((ButtonBase)ECOCancel).Click += new RoutedEventHandler(ECOCanel_Click);
			break;
		case 83:
			ECOOFF = (Button)target;
			((ButtonBase)ECOOFF).Click += new RoutedEventHandler(ECOOFF_Click);
			break;
		case 84:
			ImportFileErrorPanel = (Grid)target;
			break;
		case 85:
			ImportProfileErrorBtn = (Button)target;
			((ButtonBase)ImportProfileErrorBtn).Click += new RoutedEventHandler(ImportProfileErrorBtn_Click);
			break;
		case 86:
			AIMenuWrongFilePanel = (Grid)target;
			break;
		case 87:
			AIWrongProfileBtn = (Button)target;
			((ButtonBase)AIWrongProfileBtn).Click += new RoutedEventHandler(AIWrongProfileBtn_Click);
			break;
		case 88:
			AIMenuImportOverridePanel = (Grid)target;
			break;
		case 89:
			AIOverrideCancelBtn = (Button)target;
			((ButtonBase)AIOverrideCancelBtn).Click += new RoutedEventHandler(AIOverrideCancelBtn_Click);
			break;
		case 90:
			AIOverrideBtn = (Button)target;
			((ButtonBase)AIOverrideBtn).Click += new RoutedEventHandler(AIOverrideBtn_Click);
			break;
		case 91:
			AddAIMenuAppPanel = (Grid)target;
			break;
		case 92:
			AIMenuWrongFileText = (TextBlock)target;
			break;
		case 93:
			selectedAppName = (TextBlock)target;
			break;
		case 94:
			SelectAppBtn = (Button)target;
			((ButtonBase)SelectAppBtn).Click += new RoutedEventHandler(SelectAppBtn_Click);
			break;
		case 95:
			AIAddCancelBtn = (Button)target;
			((ButtonBase)AIAddCancelBtn).Click += new RoutedEventHandler(AIAddCancelBtn_Click);
			break;
		case 96:
			AIAddBtn = (Button)target;
			((ButtonBase)AIAddBtn).Click += new RoutedEventHandler(AIAddBtn_Click);
			break;
		case 97:
			CheckAIMenuDeletePanel = (Grid)target;
			break;
		case 98:
			AIDelCancelBtn = (Button)target;
			((ButtonBase)AIDelCancelBtn).Click += new RoutedEventHandler(AIDelCancelBtn_Click);
			break;
		case 99:
			AIDelBtn = (Button)target;
			((ButtonBase)AIDelBtn).Click += new RoutedEventHandler(AIDelBtn_Click);
			break;
		case 100:
			AIMenuLeaveTipPanel = (Grid)target;
			break;
		case 101:
			AINoBtn = (Button)target;
			((ButtonBase)AINoBtn).Click += new RoutedEventHandler(AINoBtn_Click);
			break;
		case 102:
			AIYesBtn = (Button)target;
			((ButtonBase)AIYesBtn).Click += new RoutedEventHandler(AIYesBtn_Click);
			break;
		case 103:
			DeviceLostTipPanel = (Grid)target;
			break;
		case 104:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(DeviceRefreshBtn_Click);
			break;
		case 105:
			MonitorNotSupportTipPanel = (Grid)target;
			break;
		case 106:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(DeviceRefreshBtn_Click);
			break;
		case 107:
			FWUpdateDisablePanel = (Grid)target;
			break;
		case 108:
			FWUpdateNoticeDisablePanel = (Grid)target;
			break;
		case 109:
			FWUpdateNoticePanel = (Grid)target;
			break;
		case 110:
			FWNoticeCanelBtn = (Button)target;
			((ButtonBase)FWNoticeCanelBtn).Click += new RoutedEventHandler(FWNoticeCanelBtn_Click);
			break;
		case 111:
			FWNoticeNextBtn = (Button)target;
			((ButtonBase)FWNoticeNextBtn).Click += new RoutedEventHandler(FWNoticeNextBtn_Click);
			break;
		case 112:
			FWPanel = (Grid)target;
			break;
		case 113:
			CheckFWText = (TextBlock)target;
			((UIElement)CheckFWText).PreviewMouseDown += new MouseButtonEventHandler(CheckFWText_PreviewMouseDown);
			break;
		case 114:
			CheckFWInfo = (Popup)target;
			((UIElement)CheckFWInfo).MouseLeftButtonDown += new MouseButtonEventHandler(CheckFWInfo_MouseLeftButtonDown);
			break;
		case 115:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(FWInfoCloseButton_Click);
			break;
		case 116:
			FWOpenBtn = (Button)target;
			((ButtonBase)FWOpenBtn).Click += new RoutedEventHandler(FWOpenBtn_Click);
			break;
		case 117:
			EDIDOpenBtn = (Button)target;
			((ButtonBase)EDIDOpenBtn).Click += new RoutedEventHandler(EDIDOpenBtn_Click);
			break;
		case 118:
			FWClose = (Button)target;
			((ButtonBase)FWClose).Click += new RoutedEventHandler(FWClose_Click);
			break;
		case 119:
			FWStartBtn = (Button)target;
			((ButtonBase)FWStartBtn).Click += new RoutedEventHandler(ShowFWStartCheckBtn_Click);
			break;
		case 120:
			FWFileFailDisablePanel = (Border)target;
			break;
		case 121:
			GetPanelNameDisablePanel = (Grid)target;
			((UIElement)GetPanelNameDisablePanel).MouseDown += new MouseButtonEventHandler(ProfileDisablePanel_MouseDown);
			break;
		case 122:
			WrongFWFilePanel = (Grid)target;
			break;
		case 123:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(WrongFWFilePanelButton_Click);
			break;
		case 124:
			NotHasDPPanel = (Grid)target;
			break;
		case 125:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(NotHasDPBtn_Click);
			break;
		case 126:
			StartUpdatingPanel = (Grid)target;
			break;
		case 127:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Button_Click);
			break;
		case 128:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(FWStartBtn_Click);
			break;
		case 129:
			FWProgressPanel = (Grid)target;
			break;
		case 130:
			FWOpenFailPanel = (Grid)target;
			break;
		case 131:
			FWOpenFailBtn = (Button)target;
			((ButtonBase)FWOpenFailBtn).Click += new RoutedEventHandler(FWOpenFailBtn_Click);
			break;
		case 132:
			CheckFWPanelNameFailPanel = (Grid)target;
			break;
		case 133:
			CheckFWPanelNameFailBtn = (Button)target;
			((ButtonBase)CheckFWPanelNameFailBtn).Click += new RoutedEventHandler(CheckFWPanelNameFailBtn_Click);
			break;
		case 134:
			UpdateFailPanel = (Grid)target;
			break;
		case 135:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Button_Click);
			break;
		case 136:
			UpdateDonePanel = (Grid)target;
			break;
		case 137:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Button_Click);
			break;
		case 138:
			UpdateDeviceChangePanel = (Grid)target;
			break;
		case 139:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Button_Click);
			break;
		case 140:
			InitUpdateFailPanel = (Grid)target;
			break;
		case 141:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Button_Click);
			break;
		case 142:
			MCUPanel = (Grid)target;
			break;
		case 143:
			MCUOpenBtn = (Button)target;
			((ButtonBase)MCUOpenBtn).Click += new RoutedEventHandler(MCUOpenBtn_Click);
			break;
		case 144:
			MCUClose = (Button)target;
			((ButtonBase)MCUClose).Click += new RoutedEventHandler(MCUClose_Click);
			break;
		case 145:
			MCUStartBtn = (Button)target;
			((ButtonBase)MCUStartBtn).Click += new RoutedEventHandler(MCUStartBtn_Click);
			break;
		case 146:
			MCUFWFileFailDisablePanel = (Border)target;
			break;
		case 147:
			StartMCUUpdatingPanel = (Grid)target;
			break;
		case 148:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(CancelMCUUpdateButton_Click);
			break;
		case 149:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(StartMCUUpdateButton_Click);
			break;
		case 150:
			MCUProgressPanel = (Grid)target;
			break;
		case 151:
			MCUFWOpenFailPanel = (Grid)target;
			break;
		case 152:
			MCUFWOpenFailBtn = (Button)target;
			((ButtonBase)MCUFWOpenFailBtn).Click += new RoutedEventHandler(MCUFWOpenFailBtn_Click);
			break;
		case 153:
			JoystickFWPanel = (Grid)target;
			break;
		case 154:
			JoystickFWOpenBtn = (Button)target;
			((ButtonBase)JoystickFWOpenBtn).Click += new RoutedEventHandler(JoystickFWOpenBtn_Click);
			break;
		case 155:
			JoystickFWClose = (Button)target;
			((ButtonBase)JoystickFWClose).Click += new RoutedEventHandler(JoystickFWClose_Click);
			break;
		case 156:
			JoystickFWStartBtn = (Button)target;
			((ButtonBase)JoystickFWStartBtn).Click += new RoutedEventHandler(JoystickFWStartBtn_Click);
			break;
		case 157:
			JoystickFWFileFailDisablePanel = (Border)target;
			break;
		case 158:
			StartJoystickFWUpdatingPanel = (Grid)target;
			break;
		case 159:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(CancelJoystickFWUpdateButton_Click);
			break;
		case 160:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(StartJoystickFWUpdateButton_Click);
			break;
		case 161:
			JoystickFWProgressPanel = (Grid)target;
			break;
		case 162:
			JoystickFWOpenFailPanel = (Grid)target;
			break;
		case 163:
			JoystickFWOpenFailBtn = (Button)target;
			((ButtonBase)JoystickFWOpenFailBtn).Click += new RoutedEventHandler(JoystickFWOpenFailBtn_Click);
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
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		switch (connectionId)
		{
		case 3:
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(RadioButton_Checked);
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(btn_Click);
			break;
		case 4:
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(RadioButton_Checked);
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(btn_Click);
			break;
		}
	}
}
