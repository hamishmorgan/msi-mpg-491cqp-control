using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using GamingMonitor.Helper;
using GamingMonitor.Interface;
using GamingMonitor.Monitor;
using GamingMonitor.Monitor.Display;
using GamingMonitor.Monitor.IconOnScreen;
using GamingMonitor.Monitor.Remote;
using GamingMonitor.MutilLanguage;
using GamingMonitor.SettingPage;
using GamingMonitor.TabPage;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor;

public class MonitorCtrlUnit : IMicroKey
{
	public delegate void dlg_OnGetOSDFunctionStatus(List<BaseCmd> GetCmdValues, int SetCmdValue);

	public delegate void dlg_OnOneKeySwitchProfile();

	public delegate void dlg_OneKeyChecking(bool isDone);

	public delegate void dlg_OnOneKeyStartAmbientLight();

	public delegate void dlg_CheckGlobalStatus(List<BaseCmd> cmds);

	public delegate void dlg_CheckDisplaySettingStatus(List<BaseCmd> cmds);

	public delegate void dlg_CheckAIMenuStatus(List<BaseCmd> cmds, string detectApp);

	public delegate void dlg_OnHotkeyReceived_LongCMD(HotkeyUnit.HotkeyFunction hotkeyType);

	public delegate void Remote_OnRemote(int Cmd, int value);

	public delegate void dlg_OnHotkeySendCMD(CommandType type, int value);

	public delegate void dlg_ECOModeChange();

	public delegate void dlg_CheckHDRStatus(List<BaseCmd> cmds);

	public delegate void dlg_OnSettingCMDWithOSDBehavior(BaseCmd cmd);

	public delegate void dlg_OnGetPanelName(string name);

	public delegate void dlg_SystemSettingResult(BaseCmdResult cmdResult);

	public delegate void dlg_SystemSettingChecked(List<BaseCmd> cmdResult);

	public delegate void dlg_DelayCMDChecked(List<BaseCmd> cmdResult);

	public delegate void dlg_RemoteSetGlobalSetting();

	public delegate void dlg_AICrosshair(int icon, int color, int size);

	public delegate void dlg_SetLongCMD(byte[] buff, byte[] Getbuff, byte[] Behbuff, int HDRStatus);

	public delegate void dlg_InitGetLongCMD(byte[] Getbuff, byte[] Behbuff, int HDRStatus);

	public delegate void dlg_LongCMDReceiveRemote(int CMDType, int CMDValue);

	public delegate void dlg_OnLongCMDMarcoInputSource(MicroKeyUnit.FuncActive CMDType, int CMDValue);

	public enum ControlType
	{
		MonitorControl,
		AIMenu
	}

	public enum PageInitStatus
	{
		Init,
		Uninit
	}

	public enum ControlSource
	{
		Local,
		Remote
	}

	private static MonitorCtrlUnit Instance;

	private ProfileInfo CurProfile;

	private object lockObj = new object();

	private bool IsSending;

	private ObservableCollection<TabInfo> CurProfileCollection;

	private object lockPFIle = new object();

	private string AppName = string.Empty;

	private AppLinkFilter appLinkFilter;

	private CMDExecutor cmdExecutor;

	private DeviceCoordinator devCoordinator = DeviceCoordinator.GetInstance();

	private bool freeSyncEnabled;

	private RefreshRateHandler refreshRateHandler;

	private CommandType CurrentCmdType;

	private int CurrentCmdValue;

	private object CmdLockObj = new object();

	private Unit remoteUnit;

	private object Initlock = new object();

	private PageInitStatus curInitStatus = PageInitStatus.Uninit;

	private int refreshRate_FHD;

	private PageUnit pageUnit;

	private MicroKeyUnit microKeyUnit;

	private PIPPBPSetting pippbpSetting = new PIPPBPSetting();

	private int inputSourceStatus;

	private Dictionary<string, List<IconPosition>> ModeIconPosDictionary = new Dictionary<string, List<IconPosition>>();

	private string customPosSubName = "_custom";

	private int currentPBPMode = 2;

	public FWUpdater fwUpdater;

	public MCUUpdater mcuUpdater;

	public JoystickFWUpdater JoystickFWUpdater;

	public HotkeyUnit hotkeyUnit;

	public bool profileApplying;

	public dlg_ECOModeChange OnECOModeChange;

	private ConvertFactory modeConvertFactory;

	private int alarmClockValue;

	private int alarmClockEnable;

	private int alarmClockCMDValue;

	private int minTime1;

	private int secTime1;

	private int minTime2;

	private int secTime2;

	private int minTime3;

	private int secTime3;

	private int minTime4;

	private int secTime4;

	private int timeLoc;

	private int timePosX;

	private int timePosY;

	private int dpOverClocking;

	private int kvm;

	private int optixScope;

	private int scopeSize;

	private int scopeRatio;

	private int crosshairPosX;

	private int crosshairPosY;

	private ProfileInfo CurAIMenuProfile;

	private ControlType controlType;

	private List<string> nightvisionList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Normal),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Strong),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Strongest),
		"A.I."
	};

	private List<string> inputSourceList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI1),
		LanguageProvider.FindString(LanguageProvider.ResourceType.HDMI2),
		LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayPort)
	};

	private ControlSource controlSource;

	private object controlSourceLock = new object();

	private string savedProfileName = string.Empty;

	public event EventHandler OnHotkeyCrosshair;

	public event EventHandler OnGetMonitorStatus;

	public event EventHandler OnApplySettingDone;

	public event EventHandler OnOneSettingDone;

	public event EventHandler OnInitialDone;

	public event EventHandler OnHotkeySwitchMode;

	public event EventHandler OnCheckMonitorStatus;

	public event EventHandler OnCheckInputSource;

	public event EventHandler OnSendAdaptiveSync;

	public event EventHandler OnCheckFreeSyncStatus;

	public event EventHandler OnRemoteApplySettingDone;

	public event EventHandler OnRemoteCheckMonitorStatus;

	public event EventHandler OnRemoteCheckInputSource;

	public event EventHandler OnRemoteSendAdaptiveSync;

	public event EventHandler OnRemoteCheckFreeSyncStatus;

	public event EventHandler OnCommandSent;

	public event EventHandler ClosePinCodeWindowsEvent;

	public event EventHandler OnDisplayFrequencyChange;

	public event EventHandler RemotePowerOn;

	public event EventHandler RemoteDeviceChange;

	public event EventHandler OnSettingRGBLED;

	public event EventHandler OnAfterCheckingProfileSetting;

	public event EventHandler OnAfterCheckingCommandSetting;

	public event EventHandler OnRemoteAfterCheckingProfileSetting;

	public event EventHandler OnRemoteAfterCheckingCommandSetting;

	public event EventHandler OnInitGetMonitorStatusDone;

	public event EventHandler OnCheckAudioDipslayStatus;

	public event EventHandler OnMacroKeySetPIPPBPMode;

	public event EventHandler OnClosePBPModeCustomziePanel;

	public event dlg_OnGetOSDFunctionStatus OnGetOSDFunctionStatus;

	public event EventHandler OnHotkeyChangeOSDFunction;

	public event EventHandler OnECOModeChangeSetting;

	public event EventHandler OnSystemSettingChange;

	public event dlg_OnOneKeySwitchProfile OnOneKeySwitchProfile;

	public event dlg_OneKeyChecking OnOneKeyChecking;

	public event dlg_OnOneKeyStartAmbientLight OnOneKeyStartAmbientLight;

	public event dlg_CheckGlobalStatus OnCheckGlobalStatus;

	public event dlg_CheckDisplaySettingStatus OnCheckDisplaySettingStatus;

	public event dlg_CheckAIMenuStatus OnCheckAIMenuStatus;

	public event dlg_OnHotkeyReceived_LongCMD OnHotkeyReceived_LongCMD;

	public event Remote_OnRemote OnRemote;

	public event dlg_OnHotkeySendCMD OnHotkeySendCMD;

	public event dlg_CheckHDRStatus OnCheckHDRStatus;

	public event dlg_OnSettingCMDWithOSDBehavior OnSettingCMDWithOSDBehavior;

	public event dlg_OnGetPanelName OnGetPanelName;

	public event dlg_SystemSettingResult OnSystemSettingResult;

	public event dlg_SystemSettingChecked OnSystemSettingChecked;

	public event dlg_DelayCMDChecked OnDelayCMDChecked;

	public event dlg_RemoteSetGlobalSetting OnRemoteSetGlobalSetting;

	public event dlg_AICrosshair OnMicroKeySendAICrosshair;

	public event EventHandler OnAIMenuApplyDone;

	public event EventHandler OnAIMenuSending;

	public event dlg_SetLongCMD OnSetLongCMD;

	public event dlg_InitGetLongCMD OnInitGetLongCMD;

	public event dlg_LongCMDReceiveRemote OnLongCMDReceiveRemote;

	public event dlg_OnLongCMDMarcoInputSource OnLongCMDSendMacroInputSource;

	public void SetAIMenuProfile(ProfileInfo profile)
	{
		CurAIMenuProfile = profile;
	}

	public ProfileInfo GetAIMenuProfile()
	{
		return CurAIMenuProfile;
	}

	public void SetCurrentControlType(ControlType type)
	{
		controlType = type;
	}

	public ControlType GetCurrentControlType()
	{
		return controlType;
	}

	public void SetCrosshairPos(int x, int y)
	{
		crosshairPosX = x;
		crosshairPosY = y;
	}

	public void GetCrosshairPos(out int x, out int y)
	{
		x = crosshairPosX;
		y = crosshairPosY;
	}

	public void SetOptixScope(int value, int size, int ratio)
	{
		optixScope = value;
		scopeSize = size;
		scopeRatio = ratio;
	}

	public void GetOptixScope(out int value, out int size, out int ratio)
	{
		value = optixScope;
		size = scopeSize;
		ratio = scopeRatio;
	}

	public void SetDPOverClocking(int value)
	{
		dpOverClocking = value;
	}

	public int GetDPOverClocking()
	{
		return dpOverClocking;
	}

	public void SetKVM(int value)
	{
		kvm = value;
	}

	public int GetKVM()
	{
		return kvm;
	}

	public void SetAlarmClock(int enable, int index, int min1, int sec1, int min2, int sec2, int min3, int sec3, int min4, int sec4, int loc, int x, int y, int cmdValue)
	{
		alarmClockEnable = enable;
		alarmClockValue = index;
		minTime1 = min1;
		secTime1 = sec1;
		minTime2 = min2;
		secTime2 = sec2;
		minTime3 = min3;
		secTime3 = sec3;
		minTime4 = min4;
		secTime4 = sec4;
		timeLoc = loc;
		timePosX = x;
		timePosY = y;
		alarmClockCMDValue = cmdValue;
	}

	public void GetAlarmClock(out int enable, out int index, out int min1, out int sec1, out int min2, out int sec2, out int min3, out int sec3, out int min4, out int sec4, out int loc, out int x, out int y, out int cmdValue)
	{
		enable = alarmClockEnable;
		index = alarmClockValue;
		min1 = minTime1;
		sec1 = secTime1;
		min2 = minTime2;
		sec2 = secTime2;
		min3 = minTime3;
		sec3 = secTime3;
		min4 = minTime4;
		sec4 = secTime4;
		loc = timeLoc;
		x = timePosX;
		y = timePosY;
		cmdValue = alarmClockCMDValue;
	}

	public void SetProfileApplying(bool applying)
	{
		profileApplying = applying;
	}

	public void SetPIPPBP(PIPPBPSetting setting, int InputSource)
	{
		Console.WriteLine("Set PIPPBP " + setting.PIPPBPOff.CmdValue);
		pippbpSetting.PIPPBPOff.CmdValue = setting.PIPPBPOff.CmdValue;
		pippbpSetting.PIPSource.CmdValue = setting.PIPSource.CmdValue;
		pippbpSetting.PBPSource.CmdValue = setting.PBPSource.CmdValue;
		pippbpSetting.P1Source.CmdValue = setting.P1Source.CmdValue;
		pippbpSetting.P2Source.CmdValue = setting.P2Source.CmdValue;
		pippbpSetting.P3Source.CmdValue = setting.P3Source.CmdValue;
		pippbpSetting.P4Source.CmdValue = setting.P4Source.CmdValue;
		pippbpSetting.PIPLoc.CmdValue = setting.PIPLoc.CmdValue;
		pippbpSetting.PIPSize.CmdValue = setting.PIPSize.CmdValue;
		pippbpSetting.PBPMode.CmdValue = setting.PBPMode.CmdValue;
		pippbpSetting.PIPPX = setting.PIPPX;
		pippbpSetting.PIPPY = setting.PIPPY;
		inputSourceStatus = InputSource;
		pippbpSetting.PBPSource1.CmdValue = setting.PBPSource1.CmdValue;
		pippbpSetting.PBPSource2.CmdValue = setting.PBPSource2.CmdValue;
	}

	public PIPPBPSetting GetPIPPBP()
	{
		return pippbpSetting;
	}

	public int GetInputSourceStatus()
	{
		return inputSourceStatus;
	}

	public void SetInputSourceStatus(int index)
	{
		inputSourceStatus = index;
	}

	public static MonitorCtrlUnit GetInstance()
	{
		if (Instance == null)
		{
			Instance = new MonitorCtrlUnit();
		}
		return Instance;
	}

	public MonitorCtrlUnit()
	{
		hotkeyUnit = HotkeyUnit.newInstance();
		fwUpdater = FWUpdater.GetInstance();
		mcuUpdater = MCUUpdater.GetInstance();
		JoystickFWUpdater = JoystickFWUpdater.GetInstance();
		appLinkFilter = AppLinkFilter.GetInstance();
		cmdExecutor = CMDExecutor.GetInstance();
		if (cmdExecutor != null)
		{
			cmdExecutor.OnGetMonitorStatus += iMonitorCtrl_OnGetMonitorStatus;
			cmdExecutor.OnApplySettingDone += iMonitorCtrl_OnApplySettingDone;
			cmdExecutor.OnOneSettingDone += iMonitorCtrl_OnOneSettingDone;
			cmdExecutor.OnCheckMonitorStatus += cmdExecutor_OnCheckMonitorStatus;
			cmdExecutor.OnCheckInputSource += cmdExecutor_OnCheckInputSource;
			cmdExecutor.OnSendAdaptiveSync += cmdExecutor_OnSendAdaptiveSync;
			cmdExecutor.OnCheckFreeSyncStatus += cmdExecutor_OnCheckFreeSyncStatus;
			cmdExecutor.OnRemoteApplySettingDone += cmdExecutor_OnRemoteApplySettingDone;
			cmdExecutor.OnRemoteCheckMonitorStatus += cmdExecutor_OnRemoteCheckMonitorStatus;
			cmdExecutor.OnRemoteCheckInputSource += cmdExecutor_OnRemoteCheckInputSource;
			cmdExecutor.OnRemoteSendAdaptiveSync += cmdExecutor_OnRemoteSendAdaptiveSync;
			cmdExecutor.OnRemoteCheckFreeSyncStatus += cmdExecutor_OnRemoteCheckFreeSyncStatus;
			cmdExecutor.OnCommandSent += cmdExecutor_OnCommandSent;
			cmdExecutor.OnSettingRGBLED += cmdExecutor_OnSettingRGBLED;
			cmdExecutor.OnAfterCheckingCommandSetting += cmdExecutor_OnAfterCheckingCommandSetting;
			cmdExecutor.OnAfterCheckingProfileSetting += cmdExecutor_OnAfterCheckingProfileSetting;
			cmdExecutor.OnRemoteAfterCheckingCommandSetting += cmdExecutor_OnRemoteAfterCheckingCommandSetting;
			cmdExecutor.OnRemoteAfterCheckingProfileSetting += cmdExecutor_OnRemoteAfterCheckingProfileSetting;
			cmdExecutor.OnInitGetMonitorStatusDone += cmdExecutor_OnInitGetMonitorStatusDone;
			cmdExecutor.OnCheckOneKeyStatus += CmdExecutor_OnOneKeyCheckStatus;
			cmdExecutor.OnCheckOneKeyValuesStatus += CmdExecutor_OnCheckOneKeyValuesStatus;
			cmdExecutor.OnCheckAudioDipslayStatus += cmdExecutor_OnCheckAudioDipslayStatus;
			cmdExecutor.OnGetOSDFunctionStatus += CmdExecutor_OnGetOSDFunctionStatus;
			cmdExecutor.OnHotkeyCheckMonitorStatus += CmdExecutor_OnHotkeyCheckMonitorStatus;
			cmdExecutor.OnAppLinkCheckMonitorStatus += CmdExecutor_OnAppLinkCheckMonitorStatus;
			cmdExecutor.OnMacrokeyCheckMonitorStatus += CmdExecutor_OnMacrokeyCheckMonitorStatus;
			cmdExecutor.OnECOModeChanged += CmdExecutor_OnECOModeChanged;
			cmdExecutor.OnSettingStatusChanged += CmdExecutor_OnSettingStatusChanged;
			cmdExecutor.OnCheckHDRStatus += CmdExecutor_OnCheckHDRStatus;
			cmdExecutor.OnGetMonitorPanelName += CmdExecutor_OnGetMonitorPanelName;
			cmdExecutor.OnCheckGlobalStatus += CmdExecutor_OnCheckGlobalStatus;
			cmdExecutor.OnClosePBPModeCustomizePanel += CmdExecutor_OnClosePBPModeCustomizePanel;
			cmdExecutor.OnSystemSettingChanged += CmdExecutor_OnSystemSettingChanged;
			cmdExecutor.OnSystemSettingChecked += CmdExecutor_OnSystemSettingChecked;
			cmdExecutor.OnDelayCMDChecked += CmdExecutor_OnDelayCMDChecked;
			cmdExecutor.OnResolutionCMDChecked += CmdExecutor_OnResolutionCMDChecked;
			cmdExecutor.AIMenuProfileSet += CmdExecutor_AIMenuProfileSet;
			cmdExecutor.OnAIMenuCMDChecked += CmdExecutor_OnAIMenuCMDChecked;
			cmdExecutor.OnSetLongCMD += CmdExecutor_OnSetLongCMD;
			cmdExecutor.OnInitGetLongCMD += CmdExecutor_OnInitGetLongCMD;
			refreshRateHandler = RefreshRateHandler.GetInstance();
			refreshRateHandler.SendRefreshRate += refreshRateHandler_SendRefreshRate;
			refreshRateHandler.EndShowEvent += refreshRateHandler_EndShowEvent;
			refreshRateHandler.Init();
			remoteUnit = Unit.GetInstance();
			remoteUnit.OnRemote += remoteUnit_OnRemote;
			remoteUnit.ClosePinCodeEvent += remoteUnit_ClosePinCodeEvent;
			pageUnit = PageUnit.GetInstance();
			microKeyUnit = MicroKeyUnit.GetInstance();
			modeConvertFactory = ConvertFactory.GetInstance();
			microKeyUnit.AddKeyFunction(this);
		}
	}

	private void CmdExecutor_OnInitGetLongCMD(byte[] Getbuff, byte[] Behbuff, int HDRStatus)
	{
		InitModelIconPos();
		if (this.OnInitGetLongCMD != null)
		{
			this.OnInitGetLongCMD(Getbuff, Behbuff, HDRStatus);
		}
	}

	private void CmdExecutor_OnSetLongCMD(byte[] buff, byte[] Getbuff, byte[] Behbuff, int HDRStatus)
	{
		if (this.OnSetLongCMD != null)
		{
			this.OnSetLongCMD(buff, Getbuff, Behbuff, HDRStatus);
		}
	}

	private void CmdExecutor_OnAIMenuCMDChecked(List<BaseCmd> cmdResult, string detectApp)
	{
		if (this.OnCheckAIMenuStatus != null)
		{
			this.OnCheckAIMenuStatus(cmdResult, detectApp);
		}
	}

	private void CmdExecutor_AIMenuProfileSet(object sender, EventArgs e)
	{
		if (this.OnAIMenuApplyDone != null)
		{
			this.OnAIMenuApplyDone(null, null);
		}
	}

	private void CmdExecutor_OnResolutionCMDChecked(List<BaseCmd> cmdResult)
	{
		if (this.OnCheckDisplaySettingStatus != null)
		{
			this.OnCheckDisplaySettingStatus(cmdResult);
		}
		SetSendStatus(isSending: false);
	}

	private void CmdExecutor_OnDelayCMDChecked(List<BaseCmd> cmdResult)
	{
		if (this.OnDelayCMDChecked != null)
		{
			this.OnDelayCMDChecked(cmdResult);
		}
		SetSendStatus(isSending: false);
	}

	private void CmdExecutor_OnSystemSettingChanged(BaseCmdResult cmdResult)
	{
		if (this.OnSystemSettingResult != null)
		{
			this.OnSystemSettingResult(cmdResult);
		}
	}

	private void CmdExecutor_OnSystemSettingChecked(List<BaseCmd> cmdResult)
	{
		if (this.OnSystemSettingChecked != null)
		{
			this.OnSystemSettingChecked(cmdResult);
		}
		SetSendStatus(isSending: false);
	}

	private void CmdExecutor_OnClosePBPModeCustomizePanel(object sender, EventArgs e)
	{
		if (this.OnClosePBPModeCustomziePanel != null)
		{
			this.OnClosePBPModeCustomziePanel(null, null);
		}
	}

	private void CmdExecutor_OnCheckGlobalStatus(List<BaseCmd> cmds)
	{
		SetSendStatus(isSending: false);
		if (this.OnCheckGlobalStatus != null)
		{
			this.OnCheckGlobalStatus(cmds);
		}
	}

	private void CmdExecutor_OnGetMonitorPanelName(string name)
	{
		SetSendStatus(isSending: false);
		if (this.OnGetPanelName != null)
		{
			this.OnGetPanelName(name);
		}
	}

	private void CmdExecutor_OnCheckHDRStatus(List<BaseCmd> cmds)
	{
		if (this.OnCheckHDRStatus != null)
		{
			this.OnCheckHDRStatus(cmds);
		}
	}

	private void CmdExecutor_OnCheckOneKeyValuesStatus(List<BaseCmd> cmds, List<int> setValue)
	{
		if (cmds != null && cmds.First().CmdType == CommandType.SmartCrosshairColor)
		{
			List<BaseCmd> list = new List<BaseCmd>();
			BaseCmd baseCmd = new BaseCmd
			{
				CmdType = CommandType.Crosshair,
				DelayTime = 200
			};
			BaseCmd baseCmd2 = cmds.Find((BaseCmd c) => c.CmdType == CommandType.Crosshair);
			if (baseCmd2 != null)
			{
				if (baseCmd2.CmdValue == 0)
				{
					baseCmd.CmdValue = setValue[0];
					CurProfile.Gaming.Crosshair.CmdValue = setValue[0];
					CurProfile.Gaming.CrosshairEnable.CmdValue = 1;
				}
				else
				{
					baseCmd.CmdValue = 0;
					CurProfile.Gaming.CrosshairEnable.CmdValue = 0;
				}
			}
			CurProfile.Gaming.SmartCrosshairColor.CmdValue = setValue[1];
			list.Add(baseCmd);
			list.Add(CurProfile.Gaming.SmartCrosshairColor);
			CMDs cMDs = new CMDs();
			cMDs.SetCMDs(list);
			SendCMD(cMDs, GetMonitorIndex());
		}
		if (this.OnOneKeyChecking != null)
		{
			this.OnOneKeyChecking(isDone: true);
		}
	}

	private void CmdExecutor_OnSettingStatusChanged(List<BaseCmd> cmds, BaseCmd sendCmd)
	{
		BaseCmd baseCmd = cmds.Find((BaseCmd c) => c.CmdType == CommandType.ECOMode);
		CMDs cMDs = new CMDs();
		switch (sendCmd.CmdType)
		{
		case CommandType.DeepSleep:
			if (devCoordinator.GetCurrentModel() == 67)
			{
				if (baseCmd != null && baseCmd.CmdValue == 1)
				{
					if (this.OnECOModeChangeSetting != null)
					{
						this.OnECOModeChangeSetting(null, null);
					}
				}
				else if (baseCmd != null && baseCmd.CmdValue == 0)
				{
					cMDs.SetCMDs(sendCmd);
					SendCMD(cMDs, GetMonitorIndex());
				}
			}
			else if (devCoordinator.GetUARTVersion() == 49)
			{
				if (baseCmd != null && baseCmd.CmdValue == 1)
				{
					if (this.OnECOModeChangeSetting != null)
					{
						this.OnECOModeChangeSetting(null, null);
					}
				}
				else if (baseCmd != null && baseCmd.CmdValue == 0)
				{
					cMDs.SetCMDs(sendCmd);
					SendCMD(cMDs, GetMonitorIndex());
				}
			}
			else
			{
				cMDs.SetCMDs(sendCmd);
				SendCMD(cMDs, GetMonitorIndex());
			}
			break;
		case CommandType.Information:
			if (this.OnSettingCMDWithOSDBehavior != null)
			{
				this.OnSettingCMDWithOSDBehavior(sendCmd);
			}
			break;
		case CommandType.InputSource:
			if (this.OnSettingCMDWithOSDBehavior != null)
			{
				this.OnSettingCMDWithOSDBehavior(sendCmd);
			}
			break;
		default:
			cMDs.SetCMDs(sendCmd);
			SendCMD(cMDs, GetMonitorIndex());
			break;
		}
	}

	private void CmdExecutor_OnECOModeChanged()
	{
		if (OnECOModeChange != null)
		{
			OnECOModeChange();
		}
	}

	private void CmdExecutor_OnMacrokeyCheckMonitorStatus(List<BaseCmd> cmds, MicroKeyUnit.FuncActive macrokey, int value)
	{
		BaseCmd baseCmd = cmds.Find((BaseCmd c) => c.CmdType == CommandType.ECOMode);
		if ((uint)(macrokey - 3) > 1u)
		{
			return;
		}
		if (baseCmd != null && baseCmd.CmdValue == 1)
		{
			if (CurProfile.Global.ECOMode.CmdValue != 0)
			{
				return;
			}
			if (CurProfileCollection[0].TabSelected)
			{
				if (this.OnHotkeySwitchMode != null)
				{
					this.OnHotkeySwitchMode(null, null);
				}
			}
			else
			{
				CurProfileCollection[0].TabSelected = true;
				SetPreProfile(CurProfileCollection[0].Info.FileName);
			}
		}
		else
		{
			if (baseCmd == null || baseCmd.CmdValue != 0)
			{
				return;
			}
			if (CurProfile.Global.ECOMode.CmdValue == 1)
			{
				if (this.OnHotkeySwitchMode != null)
				{
					this.OnHotkeySwitchMode(null, null);
				}
			}
			else if (CurProfileCollection[value].IsEnabled)
			{
				CurProfileCollection[value].TabSelected = true;
				SetPreProfile(CurProfileCollection[value].Info.FileName);
			}
		}
	}

	private void CmdExecutor_OnAppLinkCheckMonitorStatus(List<BaseCmd> cmds, HotkeyUnit.HotkeyFunction hotkey)
	{
		BaseCmd baseCmd = cmds.Find((BaseCmd c) => c.CmdType == CommandType.ECOMode);
		if (hotkey == HotkeyUnit.HotkeyFunction.GamingMode && ((baseCmd != null && baseCmd.CmdValue != 1) || CurProfile.Global.ECOMode.CmdValue != 1))
		{
			AppLinkChangeProfile(hotkey);
		}
	}

	private void CmdExecutor_OnHotkeyCheckMonitorStatus(List<BaseCmd> cmds, HotkeyUnit.HotkeyFunction hotkey)
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
		if ((uint)(currentModel - 63) <= 1u || (uint)(currentModel - 66) <= 1u || currentModel == MonitorFactory.ModelType.MAG2732)
		{
			BaseCmd baseCmd = cmds.Find((BaseCmd c) => c.CmdType == CommandType.ECOMode);
			if (hotkey == HotkeyUnit.HotkeyFunction.GamingMode && ((baseCmd != null && baseCmd.CmdValue != 1) || CurProfile.Global.ECOMode.CmdValue != 1))
			{
				HotkeyChangeProfile(hotkey);
			}
		}
	}

	private void CmdExecutor_OnGetOSDFunctionStatus(List<BaseCmd> getCmdValues, int setValue)
	{
		if (this.OnGetOSDFunctionStatus != null)
		{
			this.OnGetOSDFunctionStatus(getCmdValues, setValue);
		}
	}

	private void cmdExecutor_OnCheckAudioDipslayStatus(object sender, EventArgs e)
	{
		if (this.OnCheckAudioDipslayStatus != null)
		{
			this.OnCheckAudioDipslayStatus(sender, e);
		}
	}

	private void CmdExecutor_OnOneKeyCheckStatus(List<BaseCmd> cmd, int setValue)
	{
		IEnumerable<BaseCmd> enumerable = cmd.Where((BaseCmd c) => c.CmdType == CommandType.HDR);
		IEnumerable<BaseCmd> enumerable2 = cmd.Where((BaseCmd c) => c.CmdType == CommandType.HDCR);
		IEnumerable<BaseCmd> enumerable3 = cmd.Where((BaseCmd c) => c.CmdType == CommandType.ImageAntiBlur);
		if (cmd != null)
		{
			switch (cmd.First().CmdType)
			{
			case CommandType.Crosshair:
			{
				BaseCmd baseCmd = new BaseCmd
				{
					CmdType = CommandType.Crosshair,
					DelayTime = 200
				};
				if (cmd.First().CmdValue > 0)
				{
					baseCmd.CmdValue = 0;
					CurProfile.Gaming.CrosshairEnable.CmdValue = 0;
				}
				else
				{
					baseCmd.CmdValue = setValue;
					CurProfile.Gaming.Crosshair.CmdValue = setValue;
					CurProfile.Gaming.CrosshairEnable.CmdValue = 1;
				}
				BuildOneKeyCmd(baseCmd);
				break;
			}
			case CommandType.PIPPBPOff:
				if (enumerable == null || enumerable.Count() == 0 || enumerable.First().CmdValue != 1)
				{
					int num = cmd.First().CmdValue;
					MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
					if ((currentModel == MonitorFactory.ModelType.MPG343CQR || currentModel == MonitorFactory.ModelType.PAG304CR2) && num > 2)
					{
						num = 2;
					}
					if (num == setValue)
					{
						CurProfile.PIPPBP.PIPPBPOff.CmdValue = 0;
						pippbpSetting.PIPPBPOff.CmdValue = 0;
					}
					else
					{
						CurProfile.PIPPBP.PIPPBPOff.CmdValue = setValue;
						pippbpSetting.PIPPBPOff.CmdValue = setValue;
					}
					if (this.OnMacroKeySetPIPPBPMode != null)
					{
						this.OnMacroKeySetPIPPBPMode(cmd, null);
					}
					List<BaseCmd> list = new List<BaseCmd>();
					switch ((MonitorFactory.ModelType)devCoordinator.GetCurrentModel())
					{
					case MonitorFactory.ModelType.MPG341CQR:
						list.AddRange(CurProfile.BuildPBPX4SpecialCMD());
						break;
					case MonitorFactory.ModelType.MPG343CQR:
					case MonitorFactory.ModelType.PAG304CR2:
						list.AddRange(CurProfile.BuildPIPSpecialCMD_Mstar((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()));
						break;
					default:
						list.AddRange(CurProfile.BuildPIPSpecialCMD(5000));
						break;
					}
					CMDs cMDs = new CMDs();
					cMDs.SetCMDs(list);
					SendCMD(cMDs, GetMonitorIndex());
				}
				break;
			case CommandType.Nightvision:
				if (enumerable == null || enumerable.Count() == 0 || enumerable.First().CmdValue != 1)
				{
					CurProfile.Gaming.Nightvision.CmdValue = setValue;
					BuildOneKeyCmd(CurProfile.Gaming.Nightvision);
				}
				break;
			case CommandType.Brightness:
				if (enumerable != null && enumerable.Count() != 0)
				{
					if (enumerable.First().CmdValue == 1)
					{
						break;
					}
				}
				else if (enumerable2 != null && enumerable2.Count() != 0)
				{
					if (enumerable2.First().CmdValue == 1)
					{
						break;
					}
				}
				else if (enumerable3 != null && enumerable3.Count() != 0 && enumerable3.First().CmdValue == 1)
				{
					break;
				}
				CurProfile.Image.Brightness.CmdValue = setValue;
				BuildOneKeyCmd(CurProfile.Image.Brightness);
				break;
			}
		}
		if (this.OnOneKeyChecking != null)
		{
			this.OnOneKeyChecking(isDone: true);
		}
	}

	private void cmdExecutor_OnInitGetMonitorStatusDone(object sender, EventArgs e)
	{
		InitModelIconPos();
		ClearCommand();
		SetSendStatus(isSending: false);
		if (this.OnInitGetMonitorStatusDone != null)
		{
			this.OnInitGetMonitorStatusDone(sender, null);
		}
	}

	private void InitModelIconPos()
	{
		try
		{
			ModeIconPosDictionary.Clear();
			if (!IconPositionFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion()))
			{
				return;
			}
			foreach (object value in Enum.GetValues(typeof(PageFactory.ModeType)))
			{
				ModeIconPosDictionary.Add(value.ToString(), IconPositionFactory.GetIconPositionList((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()));
			}
			for (int i = 1; i < CurProfileCollection.Count; i++)
			{
				ModeIconPosDictionary.Add(CurProfileCollection[i].Info.FileName + customPosSubName, IconPositionFactory.GetIconPositionList((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()));
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("InitModelIconPos  " + ex.Message);
		}
	}

	public bool IsCustomPositionSupport(MonitorFactory.ModelType model, CommandType cmdtype)
	{
		return IconPositionFactory.IsCommandSupported(model, cmdtype, devCoordinator.GetUARTVersion());
	}

	public void LoadModelIconPosData(Dictionary<string, List<IconPosition>> IconDatas)
	{
		if (IconDatas == null)
		{
			return;
		}
		foreach (KeyValuePair<string, List<IconPosition>> IconData in IconDatas)
		{
			if (!ModeIconPosDictionary.ContainsKey(IconData.Key))
			{
				continue;
			}
			foreach (IconPosition pos in IconData.Value)
			{
				if (ModeIconPosDictionary[IconData.Key] == null)
				{
					break;
				}
				IEnumerable<IconPosition> source = ModeIconPosDictionary[IconData.Key].Where((IconPosition p) => p.CmdType == pos.CmdType);
				if (source.Count() > 0)
				{
					source.First().PosX = pos.PosX;
					source.First().PosY = pos.PosY;
				}
			}
		}
	}

	public void AddNewPorifleWithIconPos(bool isImport)
	{
		try
		{
			ModeIconPosDictionary.Add(CurProfileCollection[CurProfileCollection.Count - 1].Info.FileName + "_custom", IconPositionFactory.GetIconPositionList((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()));
			if (isImport)
			{
				SetIconPosX(CurProfileCollection[CurProfileCollection.Count - 1].Info, CommandType.ScreenAssistancePosition, CurProfileCollection[CurProfileCollection.Count - 1].Info.Gaming.ScreenAssistancePX);
				SetIconPosY(CurProfileCollection[CurProfileCollection.Count - 1].Info, CommandType.ScreenAssistancePosition, CurProfileCollection[CurProfileCollection.Count - 1].Info.Gaming.ScreenAssistancePY);
				SetIconPosX(CurProfileCollection[CurProfileCollection.Count - 1].Info, CommandType.RefreshRateCustomPosition, CurProfileCollection[CurProfileCollection.Count - 1].Info.Gaming.RefreshRatePX);
				SetIconPosY(CurProfileCollection[CurProfileCollection.Count - 1].Info, CommandType.RefreshRateCustomPosition, CurProfileCollection[CurProfileCollection.Count - 1].Info.Gaming.RefreshRatePY);
				SetIconPosX(CurProfileCollection[CurProfileCollection.Count - 1].Info, CommandType.AlarmClockCustomPosition, CurProfileCollection[CurProfileCollection.Count - 1].Info.Gaming.AlarmClockPX);
				SetIconPosY(CurProfileCollection[CurProfileCollection.Count - 1].Info, CommandType.AlarmClockCustomPosition, CurProfileCollection[CurProfileCollection.Count - 1].Info.Gaming.AlarmClockPY);
				if (devCoordinator.GetCurrentModel() == 55)
				{
					SetIconPosX(CurProfileCollection[CurProfileCollection.Count - 1].Info, CommandType.PIPCustomPosition, CurProfileCollection[CurProfileCollection.Count - 1].Info.PIPPBP.PIPPX);
					SetIconPosY(CurProfileCollection[CurProfileCollection.Count - 1].Info, CommandType.PIPCustomPosition, CurProfileCollection[CurProfileCollection.Count - 1].Info.PIPPBP.PIPPY);
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("AddNewPorifleWithIconPos  " + ex.Message);
		}
	}

	public int IconPosXMaximum(CommandType commandType, int iconSize)
	{
		if (!IconPositionFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion()))
		{
			return 0;
		}
		List<PositionInfo> posMaximumList = IconPositionFactory.GetPosMaximumList((MonitorFactory.ModelType)devCoordinator.GetCurrentModel());
		if (posMaximumList != null)
		{
			IEnumerable<PositionInfo> enumerable = posMaximumList.Where((PositionInfo p) => p.Type == commandType && p.IconSize == iconSize);
			if (enumerable != null && enumerable.Count() > 0)
			{
				return enumerable.First().MaximumPosX;
			}
			IEnumerable<PositionInfo> enumerable2 = posMaximumList.Where((PositionInfo p) => p.Type == commandType && p.IconSize == 0);
			if (enumerable2 != null && enumerable2.Count() > 0)
			{
				return enumerable2.First().MaximumPosX;
			}
		}
		return 0;
	}

	public int IconPosYMaximum(CommandType commandType, int iconSize)
	{
		if (!IconPositionFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion()))
		{
			return 0;
		}
		List<PositionInfo> posMaximumList = IconPositionFactory.GetPosMaximumList((MonitorFactory.ModelType)devCoordinator.GetCurrentModel());
		if (posMaximumList != null)
		{
			IEnumerable<PositionInfo> enumerable = posMaximumList.Where((PositionInfo p) => p.Type == commandType && p.IconSize == iconSize);
			if (enumerable != null && enumerable.Count() > 0)
			{
				return enumerable.First().MaximumPosY;
			}
			IEnumerable<PositionInfo> enumerable2 = posMaximumList.Where((PositionInfo p) => p.Type == commandType && p.IconSize == 0);
			if (enumerable2 != null && enumerable2.Count() > 0)
			{
				return enumerable2.First().MaximumPosY;
			}
		}
		return 0;
	}

	public int GetIconPosX(ProfileInfo pInfo, CommandType type)
	{
		if (!IconPositionFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion()))
		{
			return 0;
		}
		string empty = string.Empty;
		empty = ((!pInfo.FileName.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Standard))) ? (pInfo.FileName + customPosSubName) : ((PageFactory.ModeType)pInfo.CurMode.CmdValue/*cast due to .constrained prefix*/).ToString());
		if (ModeIconPosDictionary.ContainsKey(empty))
		{
			IEnumerable<IconPosition> enumerable = ModeIconPosDictionary.First().Value.Where((IconPosition c) => c.CmdType == type);
			if (enumerable != null && enumerable.Count() != 0)
			{
				return enumerable.First().PosX;
			}
			return 0;
		}
		return 0;
	}

	public int GetIconPosY(ProfileInfo pInfo, CommandType type)
	{
		if (!IconPositionFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion()))
		{
			return 0;
		}
		string empty = string.Empty;
		empty = ((!pInfo.FileName.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Standard))) ? (pInfo.FileName + customPosSubName) : ((PageFactory.ModeType)pInfo.CurMode.CmdValue/*cast due to .constrained prefix*/).ToString());
		if (ModeIconPosDictionary.ContainsKey(empty))
		{
			IEnumerable<IconPosition> enumerable = ModeIconPosDictionary.First().Value.Where((IconPosition c) => c.CmdType == type);
			if (enumerable != null && enumerable.Count() != 0)
			{
				return enumerable.First().PosY;
			}
			return 0;
		}
		return 0;
	}

	public void SetIconPosX(ProfileInfo pInfo, CommandType type, int value)
	{
		if (!IconPositionFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion()))
		{
			return;
		}
		string empty = string.Empty;
		empty = ((!pInfo.FileName.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Standard))) ? (pInfo.FileName + customPosSubName) : ((PageFactory.ModeType)pInfo.CurMode.CmdValue/*cast due to .constrained prefix*/).ToString());
		if (ModeIconPosDictionary.ContainsKey(empty))
		{
			IEnumerable<IconPosition> enumerable = ModeIconPosDictionary.First().Value.Where((IconPosition c) => c.CmdType == type);
			if (enumerable != null && enumerable.Count() != 0)
			{
				enumerable.First().PosX = value;
			}
		}
	}

	public void SetIconPosY(ProfileInfo pInfo, CommandType type, int value)
	{
		if (!IconPositionFactory.IsSupported((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion()))
		{
			return;
		}
		string empty = string.Empty;
		empty = ((!pInfo.FileName.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Standard))) ? (pInfo.FileName + customPosSubName) : ((PageFactory.ModeType)pInfo.CurMode.CmdValue/*cast due to .constrained prefix*/).ToString());
		if (ModeIconPosDictionary.ContainsKey(empty))
		{
			IEnumerable<IconPosition> enumerable = ModeIconPosDictionary.First().Value.Where((IconPosition c) => c.CmdType == type);
			if (enumerable != null && enumerable.Count() != 0)
			{
				enumerable.First().PosY = value;
			}
		}
	}

	public void ChangeNameWithPosData(ProfileInfo pInfo, string reName)
	{
		string mode = pInfo.FileName + customPosSubName;
		string key = reName + customPosSubName;
		IEnumerable<KeyValuePair<string, List<IconPosition>>> enumerable = ModeIconPosDictionary.Where((KeyValuePair<string, List<IconPosition>> d) => d.Key.Equals(mode));
		if (enumerable != null && enumerable.Count() != 0 && !ModeIconPosDictionary.ContainsKey(key))
		{
			ModeIconPosDictionary.Add(key, enumerable.First().Value);
			ModeIconPosDictionary.Remove(mode);
		}
	}

	public Dictionary<string, List<IconPosition>> GetModeIconPosDatas()
	{
		return ModeIconPosDictionary;
	}

	public int GetMidScreenAssistancePosX(MonitorFactory.ModelType model)
	{
		return IconPositionFactory.ScreenAssistanceMidPosX(model);
	}

	public int GetMidScreenAssistancePosY(MonitorFactory.ModelType model)
	{
		return IconPositionFactory.ScreenAssistanceMidPosY(model);
	}

	public int GetMidScreenAssistancePosXWithSize(MonitorFactory.ModelType model, int size)
	{
		return IconPositionFactory.ScreenAssistanceMidPosXWithSize(model, size);
	}

	public int GetMidScreenAssistancePosYWithSize(MonitorFactory.ModelType model, int size)
	{
		return IconPositionFactory.ScreenAssistanceMidPosYWithSize(model, size);
	}

	public int ConvertScreenAssistancePosXWithSize(MonitorFactory.ModelType model, int size, int preSize, int x)
	{
		return IconPositionFactory.ConvertScreenSizePosXWithSize(model, size, preSize, x);
	}

	public int ConvertScreenAssistancePosYWithSize(MonitorFactory.ModelType model, int size, int preSize, int y)
	{
		return IconPositionFactory.ConvertScreenSizePosYWithSize(model, size, preSize, y);
	}

	public int GetDefaultOSDPositionPosX(MonitorFactory.ModelType model)
	{
		return IconPositionFactory.OSDPositionDefaultPosX(model);
	}

	public int GetDefaultOSDPositionPosY(MonitorFactory.ModelType model)
	{
		return IconPositionFactory.OSDPositionDefaultPosY(model);
	}

	private void cmdExecutor_OnRemoteAfterCheckingProfileSetting(object sender, EventArgs e)
	{
		ClearControlSource();
		SetSendStatus(isSending: false);
		if (this.OnRemoteAfterCheckingProfileSetting != null)
		{
			this.OnRemoteAfterCheckingProfileSetting(null, null);
		}
	}

	private void cmdExecutor_OnRemoteAfterCheckingCommandSetting(object sender, EventArgs e)
	{
		ClearControlSource();
		if (this.OnRemoteAfterCheckingCommandSetting != null)
		{
			this.OnRemoteAfterCheckingCommandSetting(null, null);
		}
	}

	private void cmdExecutor_OnAfterCheckingProfileSetting(object sender, EventArgs e)
	{
		SetSendStatus(isSending: false);
		if (this.OnAfterCheckingProfileSetting != null)
		{
			this.OnAfterCheckingProfileSetting(null, null);
		}
	}

	private void cmdExecutor_OnAfterCheckingCommandSetting(object sender, EventArgs e)
	{
		if (this.OnAfterCheckingCommandSetting != null)
		{
			this.OnAfterCheckingCommandSetting(sender, null);
		}
	}

	private void cmdExecutor_OnSettingRGBLED(object sender, EventArgs e)
	{
		if (this.OnSettingRGBLED != null)
		{
			this.OnSettingRGBLED(null, null);
		}
	}

	private void cmdExecutor_OnCheckFreeSyncStatus(object sender, EventArgs e)
	{
		if (this.OnCheckFreeSyncStatus != null)
		{
			this.OnCheckFreeSyncStatus(sender, null);
		}
	}

	private void cmdExecutor_OnRemoteCheckFreeSyncStatus(object sender, EventArgs e)
	{
		if (this.OnRemoteCheckFreeSyncStatus != null)
		{
			this.OnRemoteCheckFreeSyncStatus(sender, null);
		}
	}

	private void remoteUnit_ClosePinCodeEvent(object sender, EventArgs e)
	{
		if (this.ClosePinCodeWindowsEvent != null)
		{
			this.ClosePinCodeWindowsEvent(null, null);
		}
	}

	private void cmdExecutor_OnCommandSent(object sender, EventArgs e)
	{
		Console.WriteLine("cmdExecutor_OnCommandSent");
		if (this.OnCommandSent != null)
		{
			this.OnCommandSent(null, null);
		}
	}

	private void cmdExecutor_OnRemoteSendAdaptiveSync(object sender, EventArgs e)
	{
		ClearCommand();
		if (this.OnRemoteSendAdaptiveSync != null)
		{
			this.OnRemoteSendAdaptiveSync(sender, null);
		}
	}

	private void cmdExecutor_OnRemoteCheckInputSource(object sender, EventArgs e)
	{
		if (this.OnRemoteCheckInputSource != null)
		{
			this.OnRemoteCheckInputSource(sender, null);
		}
	}

	private void cmdExecutor_OnRemoteCheckMonitorStatus(object sender, EventArgs e)
	{
		ClearCommand();
		if (this.OnRemoteCheckMonitorStatus != null)
		{
			this.OnRemoteCheckMonitorStatus(sender, null);
		}
	}

	private void cmdExecutor_OnRemoteApplySettingDone(object sender, EventArgs e)
	{
		ClearCommand();
		ClearControlSource();
		SetSendStatus(isSending: false);
		if (this.OnRemoteApplySettingDone != null)
		{
			this.OnRemoteApplySettingDone(null, null);
		}
	}

	private void remoteUnit_OnRemote(int Cmd, int value)
	{
		if (onFWUpdating())
		{
			return;
		}
		if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			switch ((CommandType)Cmd)
			{
			case CommandType.PowerOff:
				Win32Api.CloseMonitor();
				break;
			case CommandType.PowerOn:
				if (this.RemotePowerOn != null)
				{
					this.RemotePowerOn(null, null);
				}
				Win32Api.OpenMonitor();
				break;
			case CommandType.DeviceChange:
				if (this.RemoteDeviceChange != null)
				{
					this.RemoteDeviceChange(value, null);
				}
				break;
			default:
				if (this.OnLongCMDReceiveRemote != null)
				{
					this.OnLongCMDReceiveRemote(Cmd, value);
				}
				break;
			}
		}
		else
		{
			ReceiveCommand_Remote(Cmd, value);
		}
	}

	private void ReceiveCommand_Remote(int Cmd, int value)
	{
		switch (Cmd)
		{
		case 50:
			ChangeProfile(value, (MonitorMode)value);
			if (this.OnRemote != null)
			{
				this.OnRemote(Cmd, value);
			}
			break;
		case 20:
			if (devCoordinator.GetCurrentModel() == 117)
			{
				if (this.OnRemoteSetGlobalSetting != null)
				{
					this.OnRemoteSetGlobalSetting();
				}
				CMDs cMDs = new CMDs();
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.InputSource,
					CmdValue = value,
					DelayTime = 10000
				});
				SendSystemSettingCMD(cMDs, GetMonitorIndex());
			}
			else
			{
				ChangeInputSource(value);
			}
			break;
		case 49:
			ChangeAudioSource(value);
			break;
		case 69:
			if (!CurProfileCollection[0].TabSelected)
			{
				RegistryUnit.SetKeyValue(RegistryUnit.path, RegistryUnit.standardModeKey, "0");
				ProfileInfo profileInfo = pageUnit.GetProfileInfo(CurProfileCollection[0].Info.Type, CurProfileCollection[0].Info.FileName);
				profileInfo.Tag = "0";
				CurProfileCollection[0].Info = profileInfo;
				CurProfileCollection[0].TabSelected = true;
				SetPreProfile(CurProfileCollection[0].Info.FileName);
			}
			if (this.OnRemote != null)
			{
				this.OnRemote(Cmd, value);
			}
			break;
		case 71:
			Win32Api.CloseMonitor();
			break;
		case 70:
			if (this.RemotePowerOn != null)
			{
				this.RemotePowerOn(null, null);
			}
			Win32Api.OpenMonitor();
			break;
		case 72:
			if (this.RemoteDeviceChange != null)
			{
				this.RemoteDeviceChange(value, null);
			}
			break;
		default:
			if (!CurProfileCollection[0].TabSelected)
			{
				CurProfileCollection[0].TabSelected = true;
				SetPreProfile(CurProfileCollection[0].Info.FileName);
			}
			if (this.OnRemote != null)
			{
				this.OnRemote(Cmd, value);
			}
			break;
		}
	}

	public MicroKeyUnit.FunctionType GetMicroKeyType()
	{
		return MicroKeyUnit.FunctionType.OSDFunction;
	}

	public void onMicroKeyPressed(MicroKeyUnit.FuncActive act, int value)
	{
		if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			if (act == MicroKeyUnit.FuncActive.InputSource && this.OnLongCMDSendMacroInputSource != null)
			{
				this.OnLongCMDSendMacroInputSource(act, value);
			}
			return;
		}
		CMDs cMDs = new CMDs();
		List<BaseCmd> list = new List<BaseCmd>();
		switch (act)
		{
		case MicroKeyUnit.FuncActive.Profile:
			if (!profileApplying && CurProfileCollection[value + 1].IsEnabled)
			{
				CurProfileCollection[value + 1].TabSelected = true;
				SetPreProfile(CurProfileCollection[value + 1].Info.FileName);
			}
			break;
		case MicroKeyUnit.FuncActive.Brightness:
			if (this.OnOneKeyChecking != null)
			{
				this.OnOneKeyChecking(isDone: false);
			}
			CurProfile.Image.Brightness.CmdValue = value;
			list.Add(CurProfile.Image.Brightness);
			switch ((MonitorFactory.ModelType)devCoordinator.GetCurrentModel())
			{
			case MonitorFactory.ModelType.MPG341CQR:
			case MonitorFactory.ModelType.MPG341CQRV:
			case MonitorFactory.ModelType.MPG343CQR:
			case MonitorFactory.ModelType.PAG304CR2:
			case MonitorFactory.ModelType.MAG301CR3:
				list.Add(CurProfile.HDRStatus);
				list.Add(CurProfile.Perfessional.HDCR);
				list.Add(CurProfile.Perfessional.ImageAntiBlur);
				break;
			}
			cMDs.SetCMDs(list);
			cmdExecutor.OneKeyCheckMonitorStatus(cMDs, devCoordinator.GetRealDeviceIndex(), value);
			break;
		case MicroKeyUnit.FuncActive.AmbientLight:
			if (CurProfile.Image.Brightness.Enabled)
			{
				if (this.OnOneKeyStartAmbientLight != null)
				{
					this.OnOneKeyStartAmbientLight();
				}
			}
			else if (this.OnOneKeyChecking != null)
			{
				this.OnOneKeyChecking(isDone: true);
			}
			break;
		case MicroKeyUnit.FuncActive.NightVision:
			if (this.OnOneKeyChecking != null)
			{
				this.OnOneKeyChecking(isDone: false);
			}
			CurProfile.Gaming.Nightvision.CmdValue = value;
			list.Add(CurProfile.Gaming.Nightvision);
			switch ((MonitorFactory.ModelType)devCoordinator.GetCurrentModel())
			{
			case MonitorFactory.ModelType.MPG341CQR:
			case MonitorFactory.ModelType.MPG341CQRV:
			case MonitorFactory.ModelType.MPG273CQR:
			case MonitorFactory.ModelType.MPG273CQRX_QD:
			case MonitorFactory.ModelType.MPG323CQR:
			case MonitorFactory.ModelType.MPG343CQR:
			case MonitorFactory.ModelType.MAG324CP:
			case MonitorFactory.ModelType.PAG304CR2:
			case MonitorFactory.ModelType.MPG341QR:
			case MonitorFactory.ModelType.MAG301CR3:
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
			case MonitorFactory.ModelType.MAG322URDFE16:
			case MonitorFactory.ModelType.MAG272URDFE16:
			case MonitorFactory.ModelType.MPG346CQRFX24:
			case MonitorFactory.ModelType.MPG274URDFWE16M:
			case MonitorFactory.ModelType.MPG242RX60N:
				list.Add(CurProfile.HDRStatus);
				break;
			}
			cMDs.SetCMDs(list);
			cmdExecutor.OneKeyCheckMonitorStatus(cMDs, devCoordinator.GetRealDeviceIndex(), value);
			break;
		case MicroKeyUnit.FuncActive.InputSource:
			if (devCoordinator.GetCurrentModel() == 117)
			{
				if (this.OnRemoteSetGlobalSetting != null)
				{
					this.OnRemoteSetGlobalSetting();
				}
				cMDs.SetCMDs(new BaseCmd
				{
					CmdType = CommandType.InputSource,
					CmdValue = value,
					DelayTime = 10000
				});
				SendSystemSettingCMD(cMDs, GetMonitorIndex());
			}
			else
			{
				CurProfile.Global.InputSource.CmdValue = value;
				BuildOneKeyCmd(CurProfile.Global.InputSource);
			}
			break;
		case MicroKeyUnit.FuncActive.Crosshair:
		case MicroKeyUnit.FuncActive.PIP:
		case MicroKeyUnit.FuncActive.PBP:
		case MicroKeyUnit.FuncActive.SmartCrosshair:
			if (this.OnOneKeyChecking != null)
			{
				this.OnOneKeyChecking(isDone: false);
			}
			switch (act)
			{
			case MicroKeyUnit.FuncActive.PIP:
				list.Add(CurProfile.PIPPBP.PIPPBPOff);
				list.Add(CurProfile.Global.InputSource);
				list.Add(CurProfile.HDRStatus);
				cMDs.SetCMDs(list);
				cmdExecutor.OneKeyCheckMonitorStatus(cMDs, devCoordinator.GetRealDeviceIndex(), 1);
				break;
			case MicroKeyUnit.FuncActive.PBP:
			{
				MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
				if (currentModel == MonitorFactory.ModelType.MPG343CQR || currentModel == MonitorFactory.ModelType.PAG304CR2)
				{
					CurProfile.PIPPBP.PIPPBPOff.CmdValue = 2;
				}
				list.Add(CurProfile.PIPPBP.PIPPBPOff);
				list.Add(CurProfile.Global.InputSource);
				list.Add(CurProfile.HDRStatus);
				cMDs.SetCMDs(list);
				if (CurProfile.PIPPBP.PIPPBPOff.CmdValue <= 1)
				{
					cmdExecutor.OneKeyCheckMonitorStatus(cMDs, devCoordinator.GetRealDeviceIndex(), currentPBPMode);
				}
				else
				{
					cmdExecutor.OneKeyCheckMonitorStatus(cMDs, devCoordinator.GetRealDeviceIndex(), CurProfile.PIPPBP.PIPPBPOff.CmdValue);
				}
				break;
			}
			case MicroKeyUnit.FuncActive.Crosshair:
				cMDs.SetCMDs(CurProfile.Gaming.Crosshair);
				cmdExecutor.OneKeyCheckMonitorStatus(cMDs, devCoordinator.GetRealDeviceIndex(), value);
				break;
			case MicroKeyUnit.FuncActive.SmartCrosshair:
				list.Add(CurProfile.Gaming.Crosshair);
				list.Add(CurProfile.Gaming.SmartCrosshairColor);
				cMDs.SetCMDs(list);
				cmdExecutor.OneKeyCheckMonitorStatus(cMDs, devCoordinator.GetRealDeviceIndex(), value);
				break;
			}
			break;
		case MicroKeyUnit.FuncActive.ProfileSwitch:
		{
			if (profileApplying)
			{
				break;
			}
			for (int i = 0; i < CurProfileCollection.Count; i++)
			{
				if (CurProfileCollection[i].TabSelected)
				{
					if (i >= CurProfileCollection.Count - 1)
					{
					}
					break;
				}
			}
			for (int j = 0; j < CurProfileCollection.Count; j++)
			{
				if (!CurProfileCollection[j].TabSelected)
				{
					continue;
				}
				int num = j;
				if (j == CurProfileCollection.Count - 1)
				{
					if (!CurProfileCollection[1].IsEnabled)
					{
						for (int k = 1; k < CurProfileCollection.Count; k++)
						{
							if (CurProfileCollection[k].IsEnabled)
							{
								CurProfileCollection[k].TabSelected = true;
								SetPreProfile(CurProfileCollection[k].Info.FileName);
							}
						}
					}
					else
					{
						CurProfileCollection[1].TabSelected = true;
						SetPreProfile(CurProfileCollection[1].Info.FileName);
					}
				}
				else if (!CurProfileCollection[j + 1].IsEnabled)
				{
					for (int l = j + 1; l < CurProfileCollection.Count; l++)
					{
						if (CurProfileCollection[l].IsEnabled)
						{
							CurProfileCollection[l].TabSelected = true;
							SetPreProfile(CurProfileCollection[l].Info.FileName);
							return;
						}
					}
					if (num == 1)
					{
						break;
					}
					for (int m = 1; m < num; m++)
					{
						if (CurProfileCollection[m].IsEnabled)
						{
							CurProfileCollection[m].TabSelected = true;
							SetPreProfile(CurProfileCollection[m].Info.FileName);
							break;
						}
					}
				}
				else
				{
					CurProfileCollection[j + 1].TabSelected = true;
					SetPreProfile(CurProfileCollection[j + 1].Info.FileName);
				}
				break;
			}
			break;
		}
		case MicroKeyUnit.FuncActive.SmartProfile:
		case MicroKeyUnit.FuncActive.RefreshRate:
			break;
		}
	}

	public void onMultiKeyValueFunctionAct(MicroKeyUnit.FuncActive act, List<int> value)
	{
		CMDs cMDs = new CMDs();
		List<BaseCmd> list = new List<BaseCmd>();
		switch (act)
		{
		case MicroKeyUnit.FuncActive.SmartCrosshair:
			if (this.OnOneKeyChecking != null)
			{
				this.OnOneKeyChecking(isDone: false);
			}
			list.Add(CurProfile.Gaming.SmartCrosshairColor);
			list.Add(CurProfile.Gaming.Crosshair);
			cMDs.SetCMDs(list);
			cmdExecutor.OneKeyCheckMonitorStatus(cMDs, devCoordinator.GetRealDeviceIndex(), value);
			break;
		case MicroKeyUnit.FuncActive.AICrosshair:
			if (this.OnMicroKeySendAICrosshair != null)
			{
				this.OnMicroKeySendAICrosshair(value[0], value[1], value[2]);
			}
			break;
		}
	}

	private CMDs BuildOneKeyCmd(BaseCmd cmd)
	{
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(cmd);
		SendCMD(cMDs, GetMonitorIndex());
		return cMDs;
	}

	public List<string> GetKeySubValues(MicroKeyUnit.FuncActive act)
	{
		List<string> list = new List<string>();
		switch (act)
		{
		case MicroKeyUnit.FuncActive.Profile:
		{
			for (int i = 1; i < CurProfileCollection.Count; i++)
			{
				list.Add(CurProfileCollection[i].Info.FileName);
			}
			break;
		}
		case MicroKeyUnit.FuncActive.InputSource:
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
			case MonitorFactory.ModelType.MPG274URDFWE16M:
			case MonitorFactory.ModelType.MPG242RX60N:
			case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
				foreach (string inputSource in inputSourceList)
				{
					list.Add(inputSource);
				}
				list.Add("Type-C");
				break;
			case MonitorFactory.ModelType.PAG304CR2:
				list.Add("HDMI");
				list.Add("DP");
				list.Add("Type-C");
				break;
			default:
				foreach (string inputSource2 in inputSourceList)
				{
					list.Add(inputSource2);
				}
				break;
			}
			break;
		case MicroKeyUnit.FuncActive.NightVision:
			foreach (string nightvision in nightvisionList)
			{
				list.Add(nightvision);
			}
			break;
		case MicroKeyUnit.FuncActive.KVM:
			list.Add(LanguageProvider.FindString(LanguageProvider.ResourceType.Auto));
			list.Add(LanguageProvider.FindString(LanguageProvider.ResourceType.Upstream));
			list.Add("Type-C");
			break;
		case MicroKeyUnit.FuncActive.AutoBrightnessControl:
			list.Add(LanguageProvider.FindString(LanguageProvider.ResourceType.OFF));
			list.Add(LanguageProvider.FindString(LanguageProvider.ResourceType.Auto));
			list.Add(LanguageProvider.FindString(LanguageProvider.ResourceType.Customize));
			break;
		}
		return list;
	}

	private void ChangeAudioSource(int value)
	{
		CurProfile.Global.AudioSelect.CmdValue = value;
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(CurProfile.Global.AudioSelect);
		if (cmdExecutor != null)
		{
			cmdExecutor.RemoteMonitorStatus(cMDs, GetMonitorIndex());
		}
	}

	private void ChangeInputSource(int value)
	{
		CurProfile.Global.InputSource.CmdValue = value;
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(CurProfile.Global.InputSource);
		if (cmdExecutor != null)
		{
			cmdExecutor.RemoteMonitorStatus(cMDs, GetMonitorIndex());
		}
	}

	private void ChangeProfile(int value, MonitorMode CmdValue)
	{
		ChangeControlSource(ControlSource.Remote);
		switch (CmdValue)
		{
		case MonitorMode.User:
		case MonitorMode.FPS:
		case MonitorMode.Racing:
		case MonitorMode.RTS:
		case MonitorMode.RPG:
		case MonitorMode.Reader:
		case MonitorMode.Cinema:
		case MonitorMode.Designer:
		case MonitorMode.HDR:
		case MonitorMode.AdobeRGB:
		case MonitorMode.DisplayP3:
		case MonitorMode.ECO:
		case MonitorMode.Calibration1:
		case MonitorMode.Calibration2:
		case MonitorMode.Calibration3:
		case MonitorMode.PremiumColor:
			RegistryUnit.SetKeyValue(RegistryUnit.path, RegistryUnit.standardModeKey, value.ToString());
			if (!CurProfileCollection[0].TabSelected)
			{
				CurProfileCollection[0].TabSelected = true;
				SetPreProfile(CurProfileCollection[0].Info.FileName);
			}
			break;
		case MonitorMode.Profile1:
			if (CurProfileCollection.Count > 1)
			{
				if (!CurProfileCollection[1].TabSelected && CurProfileCollection[1].IsEnabled)
				{
					CurProfileCollection[1].TabSelected = true;
					SetPreProfile(CurProfileCollection[1].Info.FileName);
				}
				else
				{
					ChangeRemoteCheckStatus(Unit.RemoteStatus.Check);
					SendMessageToClient(Package.ConnectType.ServerAckNoneProfile, CommandType.None, "");
				}
			}
			else
			{
				ChangeRemoteCheckStatus(Unit.RemoteStatus.Check);
				SendMessageToClient(Package.ConnectType.ServerAckNoneProfile, CommandType.None, "");
			}
			break;
		case MonitorMode.Profile2:
			if (CurProfileCollection.Count > 2)
			{
				if (!CurProfileCollection[2].TabSelected && CurProfileCollection[2].IsEnabled)
				{
					CurProfileCollection[2].TabSelected = true;
					SetPreProfile(CurProfileCollection[2].Info.FileName);
				}
				else
				{
					ChangeRemoteCheckStatus(Unit.RemoteStatus.Check);
					SendMessageToClient(Package.ConnectType.ServerAckNoneProfile, CommandType.None, "");
				}
			}
			else
			{
				ChangeRemoteCheckStatus(Unit.RemoteStatus.Check);
				SendMessageToClient(Package.ConnectType.ServerAckNoneProfile, CommandType.None, "");
			}
			break;
		case MonitorMode.Profile3:
			if (CurProfileCollection.Count > 3)
			{
				if (!CurProfileCollection[3].TabSelected && CurProfileCollection[3].IsEnabled)
				{
					CurProfileCollection[3].TabSelected = true;
					SetPreProfile(CurProfileCollection[3].Info.FileName);
				}
				else
				{
					ChangeRemoteCheckStatus(Unit.RemoteStatus.Check);
					SendMessageToClient(Package.ConnectType.ServerAckNoneProfile, CommandType.None, "");
				}
			}
			else
			{
				ChangeRemoteCheckStatus(Unit.RemoteStatus.Check);
				SendMessageToClient(Package.ConnectType.ServerAckNoneProfile, CommandType.None, "");
			}
			break;
		case MonitorMode.Profile4:
			if (CurProfileCollection.Count > 4)
			{
				if (!CurProfileCollection[4].TabSelected && CurProfileCollection[4].IsEnabled)
				{
					CurProfileCollection[4].TabSelected = true;
					SetPreProfile(CurProfileCollection[4].Info.FileName);
				}
				else
				{
					ChangeRemoteCheckStatus(Unit.RemoteStatus.Check);
					SendMessageToClient(Package.ConnectType.ServerAckNoneProfile, CommandType.None, "");
				}
			}
			else
			{
				ChangeRemoteCheckStatus(Unit.RemoteStatus.Check);
				SendMessageToClient(Package.ConnectType.ServerAckNoneProfile, CommandType.None, "");
			}
			break;
		case MonitorMode.Profile5:
			if (CurProfileCollection.Count > 5)
			{
				if (!CurProfileCollection[5].TabSelected && CurProfileCollection[5].IsEnabled)
				{
					CurProfileCollection[5].TabSelected = true;
					SetPreProfile(CurProfileCollection[5].Info.FileName);
				}
				else
				{
					ChangeRemoteCheckStatus(Unit.RemoteStatus.Check);
					SendMessageToClient(Package.ConnectType.ServerAckNoneProfile, CommandType.None, "");
				}
			}
			else
			{
				ChangeRemoteCheckStatus(Unit.RemoteStatus.Check);
				SendMessageToClient(Package.ConnectType.ServerAckNoneProfile, CommandType.None, "");
			}
			break;
		}
		Console.WriteLine("Change Profile");
	}

	private void cmdExecutor_OnSendAdaptiveSync(object sender, EventArgs e)
	{
		Console.WriteLine("cmdExecutor_OnSendAdaptiveSync");
		ClearCommand();
		if (this.OnSendAdaptiveSync != null)
		{
			this.OnSendAdaptiveSync(sender, null);
		}
	}

	private void cmdExecutor_OnCheckInputSource(object sender, EventArgs e)
	{
		ClearCommand();
		if (this.OnCheckInputSource != null)
		{
			this.OnCheckInputSource(sender, null);
		}
	}

	private void cmdExecutor_OnCheckMonitorStatus(object sender, EventArgs e)
	{
		ClearCommand();
		SetSendStatus(isSending: false);
		if (this.OnCheckMonitorStatus != null)
		{
			this.OnCheckMonitorStatus(sender, null);
		}
	}

	private void refreshRateHandler_EndShowEvent(object sender, EventArgs e)
	{
	}

	private void refreshRateHandler_SendRefreshRate(object sender, EventArgs e)
	{
	}

	public void StopShowRefreshRate()
	{
		refreshRateHandler.Stop();
	}

	public void ChangeControlSource(ControlSource source)
	{
		lock (controlSourceLock)
		{
			controlSource = source;
		}
	}

	public void ClearControlSource()
	{
		lock (controlSourceLock)
		{
			controlSource = ControlSource.Local;
		}
	}

	public ControlSource GetControlSource()
	{
		return controlSource;
	}

	public void ChangeInitStatus(PageInitStatus status)
	{
		lock (Initlock)
		{
			curInitStatus = status;
		}
	}

	public PageInitStatus CheckInitStatus()
	{
		return curInitStatus;
	}

	private void ChangeCommand(CommandType type, int value)
	{
		lock (CmdLockObj)
		{
			CurrentCmdType = type;
			CurrentCmdValue = value;
		}
	}

	private void ClearCommand()
	{
		lock (CmdLockObj)
		{
			CurrentCmdType = CommandType.None;
			CurrentCmdValue = 0;
		}
	}

	public bool CheckAIMenuProfile(CMDs cmds, string appName)
	{
		try
		{
			if (devCoordinator.IsDllInitial() && !cmdExecutor.GetSendStatus() && !onFWUpdating())
			{
				devCoordinator.GetCurrentModel();
				if (cmds != null)
				{
					if (this.OnAIMenuSending != null)
					{
						this.OnAIMenuSending(null, null);
					}
					SetSendStatus(isSending: true);
					if (cmdExecutor != null)
					{
						cmdExecutor.CheckAIMenu(cmds, GetMonitorIndex(), appName);
						return true;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	public bool ApplyAIMenuProfile(CMDs cmds)
	{
		try
		{
			if (devCoordinator.IsDllInitial())
			{
				devCoordinator.GetCurrentModel();
				if (cmds != null)
				{
					if (this.OnAIMenuSending != null)
					{
						this.OnAIMenuSending(null, null);
					}
					SetSendStatus(isSending: true);
					if (cmdExecutor != null)
					{
						cmdExecutor.ApplyAIMenu(cmds, GetMonitorIndex());
						return true;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	public string GetCurrenAIProfileName()
	{
		return savedProfileName;
	}

	public bool SetCurrentProfileName(string name)
	{
		if (!savedProfileName.Equals(name))
		{
			savedProfileName = name;
			Console.WriteLine("saved name:" + savedProfileName);
			return true;
		}
		return false;
	}

	public void CheckAppNameInProfile(string name)
	{
		try
		{
			lock (lockPFIle)
			{
				AppName = name;
				Console.WriteLine("AppLink:" + AppName);
				if (devCoordinator.IsDllInitial() && !cmdExecutor.GetSendStatus() && !onFWUpdating())
				{
					devCoordinator.GetCurrentModel();
					appLinkFilter.ApplyAppLinkProfile(AppName);
					ClearAppName();
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void CheckAppLinkQueue()
	{
		Thread.Sleep(500);
		if (!string.IsNullOrEmpty(AppName))
		{
			appLinkFilter.ApplyAppLinkProfile(AppName);
			ClearAppName();
		}
	}

	private void ClearAppName()
	{
		lock (lockPFIle)
		{
			Console.WriteLine("Clear AppLink:" + AppName);
			AppName = string.Empty;
		}
	}

	public void InitProfileCollection(ObservableCollection<TabInfo> pCollection)
	{
		CurProfileCollection = pCollection;
		appLinkFilter.InitApplinkFilterStatus(pCollection);
	}

	private void iMonitorCtrl_OnInitialDone(object sender, EventArgs e)
	{
		if (this.OnInitialDone != null)
		{
			this.OnInitialDone(null, null);
		}
	}

	private void iMonitorCtrl_OnOneSettingDone(object sender, EventArgs e)
	{
		Console.WriteLine("iMonitorCtrl_OnOneSettingDone");
		ClearCommand();
		if (this.OnOneSettingDone != null)
		{
			this.OnOneSettingDone(sender, null);
		}
	}

	private void iMonitorCtrl_OnApplySettingDone(object sender, EventArgs e)
	{
		Console.WriteLine("iMonitorCtrl_OnApplySettingDone");
		ClearCommand();
		SetSendStatus(isSending: false);
		if (this.OnApplySettingDone != null)
		{
			this.OnApplySettingDone(null, null);
		}
	}

	private void iMonitorCtrl_OnGetMonitorStatus(object sender, EventArgs e)
	{
		ClearCommand();
		SetSendStatus(isSending: false);
		if (this.OnGetMonitorStatus != null)
		{
			this.OnGetMonitorStatus(sender, null);
		}
	}

	public void Initial()
	{
		if (cmdExecutor != null)
		{
			cmdExecutor.Initial();
		}
	}

	public void Release()
	{
		if (cmdExecutor != null)
		{
			cmdExecutor.Release();
		}
	}

	private void SendHPCMD(CMDs cmds)
	{
		if (cmdExecutor != null)
		{
			cmdExecutor.HPSettingChange(cmds);
		}
	}

	public void SendRemoteCMD(CMDs cmds, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 0)
			{
				ChangeCommand(cmds.GetCMDs().First().CmdType, cmds.GetCMDs().First().CmdValue);
			}
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.RemoteMonitorStatus(cmds, index);
			}
		}
	}

	public void SendCMD(CMDs cmds, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 0)
			{
				ChangeCommand(cmds.GetCMDs().First().CmdType, cmds.GetCMDs().First().CmdValue);
			}
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.SettingChange(cmds, index);
			}
		}
	}

	public void SendSystemSettingCMD(CMDs cmds, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.SystemSettingChange(cmds, index);
			}
		}
	}

	public void CheckSystemSettingStatus(CMDs cmds, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.SystemSettingCheck(cmds, index);
			}
		}
	}

	public void CheckDelayCMDStatus(CMDs cmds, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.DelayCMDCheck(cmds, index);
			}
		}
	}

	public void AfterCheckingSendCMD(CMDs cmds, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.AfterCheckingChange(cmds, index);
			}
		}
	}

	public void RemoteAfterCheckingSendCMD(CMDs cmds, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.RemoteAfterCheckingChange(cmds, index);
			}
		}
	}

	public void CheckInputSendCMD(CMDs cmds, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.CheckInputChange(cmds, index);
			}
		}
	}

	public void RemoteCheckInputSendCMD(CMDs cmds, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.RemoteCheckInputChange(cmds, index);
			}
		}
	}

	public void GetMonitorStatus(CMDs cmds, int index)
	{
		ChangeCommand(CommandType.Get, 0);
		SetSendStatus(isSending: true);
		if (cmdExecutor != null)
		{
			cmdExecutor.GetMonitorStatus(cmds, index);
		}
	}

	public void InitMonitorStatus(CMDs cmds, int index)
	{
		ChangeCommand(CommandType.Get, 0);
		SetSendStatus(isSending: true);
		if (cmdExecutor != null)
		{
			cmdExecutor.InitGetMonitorStatus(cmds, index);
		}
	}

	public void Start()
	{
		if (cmdExecutor != null)
		{
			cmdExecutor.Start();
		}
	}

	public void ChangeStatus(bool isRunning)
	{
		if (cmdExecutor != null)
		{
			cmdExecutor.ChangeStatus(isRunning);
		}
	}

	public void Dispose()
	{
		try
		{
			if (cmdExecutor != null)
			{
				cmdExecutor.Dispose();
			}
		}
		catch (Exception)
		{
		}
	}

	public void SetFreeSyncEnabled(bool value)
	{
		freeSyncEnabled = value;
	}

	public bool GetFreeSyncEnabled()
	{
		return freeSyncEnabled;
	}

	public int GetMonitorIndex()
	{
		return devCoordinator.GetRealDeviceIndex();
	}

	public int GetSelectedMonitorIndex()
	{
		return devCoordinator.GetMonitorIndex();
	}

	public int GetUARTVersion()
	{
		return devCoordinator.GetUARTVersion();
	}

	public void SetProfile(ProfileInfo info)
	{
		CurProfile = info;
		foreach (TabInfo item in CurProfileCollection)
		{
			if (item.Tag.Equals(CurProfile.Tag))
			{
				item.Info = CurProfile;
				break;
			}
		}
	}

	public void SendHotkeyFunction(HotkeyUnit.HotkeyFunction type)
	{
		if (!devCoordinator.IsDllInitial())
		{
			return;
		}
		if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			if (!cmdExecutor.GetSendStatus() && !microKeyUnit.GetRefreshRateCheckingStatus() && !onFWUpdating() && CurProfile != null && this.OnHotkeyReceived_LongCMD != null)
			{
				this.OnHotkeyReceived_LongCMD(type);
			}
		}
		else
		{
			if (cmdExecutor.GetSendStatus() || microKeyUnit.GetRefreshRateCheckingStatus() || onFWUpdating() || CurProfile == null)
			{
				return;
			}
			CMDs cMDs = new CMDs();
			if (type == HotkeyUnit.HotkeyFunction.BrightnessIn || type == HotkeyUnit.HotkeyFunction.BrightnessDe || (uint)(type - 28) <= 6u)
			{
				PageFactory.ModeType type2 = CurProfile.Type;
				if ((uint)(type2 - 12) <= 2u)
				{
					return;
				}
			}
			switch (type)
			{
			case HotkeyUnit.HotkeyFunction.AutoBrightnessControl_OFF:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.AutoBrightnessControl, 0);
				}
				break;
			case HotkeyUnit.HotkeyFunction.AutoBrightnessControl_Auto:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.AutoBrightnessControl, 1);
				}
				break;
			case HotkeyUnit.HotkeyFunction.AutoBrightnessControl_Custom:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.AutoBrightnessControl, 2);
				}
				break;
			case HotkeyUnit.HotkeyFunction.AmbientRGBLight_On:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.AmbientRGBLight, 1);
				}
				break;
			case HotkeyUnit.HotkeyFunction.AmbientRGBLight_Off:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.AmbientRGBLight, 0);
				}
				break;
			case HotkeyUnit.HotkeyFunction.SoundTune_On:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.SoundTune, 1);
				}
				break;
			case HotkeyUnit.HotkeyFunction.SoundTune_Off:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.SoundTune, 0);
				}
				break;
			case HotkeyUnit.HotkeyFunction.KVM_Auto:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.KVM, 0);
				}
				break;
			case HotkeyUnit.HotkeyFunction.KVM_Upstream:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.KVM, 1);
				}
				break;
			case HotkeyUnit.HotkeyFunction.KVM_TypeC:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.KVM, 2);
				}
				break;
			case HotkeyUnit.HotkeyFunction.KVM_Upstream1:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.KVM, 1);
				}
				break;
			case HotkeyUnit.HotkeyFunction.KVM_Upstream2:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.KVM, 2);
				}
				break;
			case HotkeyUnit.HotkeyFunction.KVM_Upstream3:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.KVM, 3);
				}
				break;
			case HotkeyUnit.HotkeyFunction.KVM_TypeC2:
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.KVM, 4);
				}
				break;
			case HotkeyUnit.HotkeyFunction.OptixScopeRatio:
				if (this.OnHotkeyChangeOSDFunction != null)
				{
					this.OnHotkeyChangeOSDFunction(type, null);
				}
				break;
			case HotkeyUnit.HotkeyFunction.OptixScopeSize:
				if (this.OnHotkeyChangeOSDFunction != null)
				{
					this.OnHotkeyChangeOSDFunction(type, null);
				}
				break;
			case HotkeyUnit.HotkeyFunction.InputSource_HDMI1:
				if (devCoordinator.GetCurrentModel() == 117)
				{
					if (this.OnRemoteSetGlobalSetting != null)
					{
						this.OnRemoteSetGlobalSetting();
					}
					CMDs cMDs5 = new CMDs();
					cMDs5.SetCMDs(new BaseCmd
					{
						CmdType = CommandType.InputSource,
						CmdValue = 0,
						DelayTime = 10000
					});
					SendSystemSettingCMD(cMDs5, GetMonitorIndex());
				}
				else if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.InputSource, 0);
				}
				break;
			case HotkeyUnit.HotkeyFunction.InputSource_HDMI2:
				if (devCoordinator.GetCurrentModel() == 117)
				{
					if (this.OnRemoteSetGlobalSetting != null)
					{
						this.OnRemoteSetGlobalSetting();
					}
					CMDs cMDs4 = new CMDs();
					cMDs4.SetCMDs(new BaseCmd
					{
						CmdType = CommandType.InputSource,
						CmdValue = 1,
						DelayTime = 10000
					});
					SendSystemSettingCMD(cMDs4, GetMonitorIndex());
				}
				else if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.InputSource, 1);
				}
				break;
			case HotkeyUnit.HotkeyFunction.InputSource_DP:
				if (devCoordinator.GetCurrentModel() == 117)
				{
					if (this.OnRemoteSetGlobalSetting != null)
					{
						this.OnRemoteSetGlobalSetting();
					}
					CMDs cMDs3 = new CMDs();
					cMDs3.SetCMDs(new BaseCmd
					{
						CmdType = CommandType.InputSource,
						CmdValue = 2,
						DelayTime = 10000
					});
					SendSystemSettingCMD(cMDs3, GetMonitorIndex());
				}
				else if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.InputSource, 2);
				}
				break;
			case HotkeyUnit.HotkeyFunction.InputSource_TypeC:
				if (devCoordinator.GetCurrentModel() == 117)
				{
					if (this.OnRemoteSetGlobalSetting != null)
					{
						this.OnRemoteSetGlobalSetting();
					}
					CMDs cMDs2 = new CMDs();
					cMDs2.SetCMDs(new BaseCmd
					{
						CmdType = CommandType.InputSource,
						CmdValue = 3,
						DelayTime = 10000
					});
					SendSystemSettingCMD(cMDs2, GetMonitorIndex());
				}
				else if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.InputSource, 3);
				}
				break;
			case HotkeyUnit.HotkeyFunction.HDMICEC:
				if (CurProfile.Global.HDMICEC.CmdValue == 1)
				{
					CurProfile.Global.HDMICEC.CmdValue = 0;
				}
				else
				{
					CurProfile.Global.HDMICEC.CmdValue = 1;
				}
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.HDMICEC, CurProfile.Global.HDMICEC.CmdValue);
				}
				break;
			case HotkeyUnit.HotkeyFunction.BrightnessIn:
				if (CurProfile.Image.Brightness.CmdValue < 100 && CurProfile.Image.Brightness.Enabled && this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.Brightness, CurProfile.Image.Brightness.CmdValue + 1);
				}
				break;
			case HotkeyUnit.HotkeyFunction.BrightnessDe:
				if (CurProfile.Image.Brightness.CmdValue > 0 && CurProfile.Image.Brightness.Enabled && this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.Brightness, CurProfile.Image.Brightness.CmdValue - 1);
				}
				break;
			case HotkeyUnit.HotkeyFunction.BlackEqualizerIn:
				if (CurProfile.Gaming.BlackEqualizer.CmdValue < 20 && CurProfile.Gaming.BlackEqualizer.Enabled)
				{
					CurProfile.Gaming.BlackEqualizer.CmdValue++;
					cMDs.SetCMDs(CurProfile.Gaming.BlackEqualizer);
				}
				break;
			case HotkeyUnit.HotkeyFunction.BlackEqualizerDe:
				if (CurProfile.Gaming.BlackEqualizer.CmdValue > 0 && CurProfile.Gaming.BlackEqualizer.Enabled)
				{
					CurProfile.Gaming.BlackEqualizer.CmdValue--;
					cMDs.SetCMDs(CurProfile.Gaming.BlackEqualizer);
				}
				break;
			case HotkeyUnit.HotkeyFunction.Crosshair:
				if (CurProfile.Gaming.CrosshairEnable.CmdValue == 0)
				{
					CurProfile.Gaming.CrosshairEnable.CmdValue = 1;
					if (CurProfile.Gaming.Crosshair.CmdValue == 0)
					{
						CurProfile.Gaming.Crosshair.CmdValue = 1;
					}
					if (this.OnHotkeySendCMD != null)
					{
						this.OnHotkeySendCMD(CommandType.Crosshair, CurProfile.Gaming.Crosshair.CmdValue);
					}
				}
				else
				{
					CurProfile.Gaming.CrosshairEnable.CmdValue = 0;
					if (this.OnHotkeySendCMD != null)
					{
						this.OnHotkeySendCMD(CommandType.CrosshairEnable, CurProfile.Gaming.CrosshairEnable.CmdValue);
					}
				}
				break;
			case HotkeyUnit.HotkeyFunction.SmartCrosshair:
				if (CurProfile.Gaming.CrosshairEnable.CmdValue == 0)
				{
					if (CurProfile.Gaming.Crosshair.CmdValue == 0)
					{
						CurProfile.Gaming.Crosshair.CmdValue = 1;
					}
					if (this.OnHotkeyChangeOSDFunction != null)
					{
						this.OnHotkeyChangeOSDFunction(type, null);
					}
				}
				else
				{
					CurProfile.Gaming.CrosshairEnable.CmdValue = 0;
					if (this.OnHotkeySendCMD != null)
					{
						this.OnHotkeySendCMD(CommandType.CrosshairEnable, CurProfile.Gaming.CrosshairEnable.CmdValue);
					}
				}
				break;
			case HotkeyUnit.HotkeyFunction.FPSCounter:
			{
				bool flag = Convert.ToBoolean(CurProfile.Gaming.FPSCounter.CmdValue);
				CurProfile.Gaming.FPSCounter.CmdValue = Convert.ToInt32(!flag);
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.FPSCounter, CurProfile.Gaming.FPSCounter.CmdValue);
				}
				break;
			}
			case HotkeyUnit.HotkeyFunction.GameTimerOn:
				CurProfile.Gaming.GameTimerEnabled = 1;
				if (this.OnHotkeyChangeOSDFunction != null)
				{
					this.OnHotkeyChangeOSDFunction(type, null);
				}
				break;
			case HotkeyUnit.HotkeyFunction.GameTimerOff:
				CurProfile.Gaming.GameTimerEnabled = 0;
				CurProfile.Gaming.GameTimer.CmdValue = 0;
				if (this.OnHotkeyChangeOSDFunction != null)
				{
					this.OnHotkeyChangeOSDFunction(type, null);
				}
				break;
			case HotkeyUnit.HotkeyFunction.InputSource:
			{
				int num = 2;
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
					num = 3;
					break;
				default:
					num = 2;
					break;
				}
				if (CurProfile.Global.InputSource.CmdValue >= num || CurProfile.Global.InputSource.CmdValue < 0)
				{
					CurProfile.Global.InputSource.CmdValue = 0;
				}
				else
				{
					CurProfile.Global.InputSource.CmdValue++;
				}
				if (this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.InputSource, CurProfile.Global.InputSource.CmdValue);
				}
				break;
			}
			case HotkeyUnit.HotkeyFunction.GamingMode:
				HotkeyChangeProfile(type);
				break;
			case HotkeyUnit.HotkeyFunction.OptixScope:
				if (this.OnHotkeyChangeOSDFunction != null)
				{
					this.OnHotkeyChangeOSDFunction(type, null);
				}
				break;
			case HotkeyUnit.HotkeyFunction.DSCOn:
				if (CurProfile.Gaming.DSC.Enabled && this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.DSC, 1);
				}
				break;
			case HotkeyUnit.HotkeyFunction.DSCOff:
				if (CurProfile.Gaming.DSC.Enabled && this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.DSC, 0);
				}
				break;
			case HotkeyUnit.HotkeyFunction.ScreenSize24_5Inch:
				if (CurProfile.Image.ScreenSize.Enabled && CurProfile.PIPPBP.PIPPBPOff.CmdValue == 0 && this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.ScreenSize, GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.ItemConvertToValue("24.5\""));
				}
				break;
			case HotkeyUnit.HotkeyFunction.ScreenSize27Inch:
				if (CurProfile.Image.ScreenSize.Enabled && CurProfile.PIPPBP.PIPPBPOff.CmdValue == 0 && this.OnHotkeySendCMD != null)
				{
					this.OnHotkeySendCMD(CommandType.ScreenSize, GamingMonitor.TabPage.Profile.ScreenSizeItemConverter.ItemConvertToValue("27\""));
				}
				break;
			}
			if (cMDs.GetCMDs().Count != 0)
			{
				SendCMD(cMDs, GetMonitorIndex());
			}
		}
	}

	public void SetSendStatus(bool isSending)
	{
		lock (lockObj)
		{
			IsSending = isSending;
		}
	}

	public bool GetSending()
	{
		return cmdExecutor.GetSendStatus();
	}

	public void AddAppLink(string appPath, string profileName)
	{
		appLinkFilter.AddLink(appPath, profileName);
	}

	public void RemoveAppLink(string FileName)
	{
		appLinkFilter.RemoveLink(FileName.ToLowerInvariant());
	}

	public bool CheckAppExist(string name)
	{
		return appLinkFilter.CheckAppLinkExist(name);
	}

	public ObservableCollection<LinkAppInfo> ModifyAppList(ObservableCollection<LinkAppInfo> list, ProfileInfo profile)
	{
		ObservableCollection<LinkAppInfo> observableCollection = new ObservableCollection<LinkAppInfo>
		{
			new LinkAppInfo("AddBtn")
		};
		int num = 2;
		foreach (LinkAppInfo item in list)
		{
			if (!CheckAppExist(item.Path) && !item.Path.Equals("AddBtn"))
			{
				item.Index = num;
				observableCollection.Add(item);
				AddAppLink(item.Path, profile.FileName);
				num++;
			}
		}
		return observableCollection;
	}

	public void UpdateProfileNameWithAppLink(string newName, string oldName)
	{
		try
		{
			lock (lockPFIle)
			{
				appLinkFilter.ReNameAppLink(newName, oldName);
			}
		}
		catch
		{
		}
	}

	public bool CheckProfileNameExist(ProfileInfo profile, string newName)
	{
		foreach (TabInfo item in CurProfileCollection)
		{
			if (!item.Info.Tag.Equals(profile.Tag) && item.Info.FileName.Equals(newName))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckDefaultProfileNameExist(string name)
	{
		foreach (TabInfo item in CurProfileCollection)
		{
			if (item.Info.FileName.Equals(name) && !item.TabSelected)
			{
				return true;
			}
		}
		return false;
	}

	public void CheckFreeSyncStatus()
	{
		CMDs cMDs = new CMDs();
		if (devCoordinator.GetUARTVersion() >= 17)
		{
			List<BaseCmd> list = new List<BaseCmd>();
			list.Add(CurProfile.Global.InputSource);
			list.Add(CurProfile.FreeSyncStatus);
			list.Add(CurProfile.RefreshRateHz);
			list.Add(CurProfile.PIPPBP.PIPPBPOff);
			list.Add(CurProfile.Image.ScreenSize);
			cMDs.SetCMDs(list);
		}
		else
		{
			cMDs.SetCMDs(CurProfile.Gaming.AdaptiveSync);
		}
		CheckMonitorStatus(cMDs, GetMonitorIndex());
	}

	public void RemoteCheckMonitorStatus(CMDs cmds, int index)
	{
		SetSendStatus(isSending: true);
		if (cmdExecutor != null)
		{
			cmdExecutor.RemoteCheckMonitorStatus(cmds, index);
		}
	}

	public void CheckDisplaySettingStatus(CMDs cmds, int index)
	{
		SetSendStatus(isSending: true);
		if (cmdExecutor != null)
		{
			cmdExecutor.CheckMonitorStatus(cmds, index);
		}
	}

	public void CheckMonitorStatus(CMDs cmds, int index)
	{
		SetSendStatus(isSending: true);
		if (cmdExecutor != null)
		{
			cmdExecutor.CheckMonitorStatus(cmds, index);
		}
	}

	public void SendAdaptiveSyncAfterCheckMonitorStatus(CMDs cmds, int index)
	{
		SetSendStatus(isSending: true);
		if (cmdExecutor != null)
		{
			cmdExecutor.SendAdaptiveSyncAfterCheckMonitorStatus(cmds, index);
		}
	}

	public void SendMessageToClient(Package.ConnectType connectType, CommandType commandType, string commandValue)
	{
		remoteUnit.ChangeWriteStatus(connectType, commandType, commandValue);
	}

	public void ChangeRemoteCheckStatus(Unit.RemoteStatus status)
	{
		remoteUnit.ChangeCheckStatus(status);
	}

	public void SetRemoteStatus(bool enabled)
	{
		if (enabled)
		{
			remoteUnit.SetSystemStatus(Unit.SystemStatus.InitDone);
		}
		else
		{
			remoteUnit.SetSystemStatus(Unit.SystemStatus.OnStartUp);
		}
	}

	public void SetRemotePinCodeStatus(bool accepted)
	{
		remoteUnit.ChangePinCodeStatus(accepted);
	}

	public ObservableCollection<TabInfo> GetCurProfiles()
	{
		return CurProfileCollection;
	}

	public void SetRefreshRateValue(int value)
	{
		refreshRate_FHD = value;
		if (this.OnDisplayFrequencyChange != null)
		{
			this.OnDisplayFrequencyChange(null, null);
		}
	}

	public int GetRefreshRateValue()
	{
		return refreshRate_FHD;
	}

	public void CheckAudioDisplayStatus(CMDs cmds, int index)
	{
		SetSendStatus(isSending: true);
		if (cmdExecutor != null)
		{
			cmdExecutor.GetInputSourceForAudioDisplayStatus(cmds, index);
		}
	}

	public void CheckOSDFunctionStatus(CMDs cmds, int index, int cmdValue)
	{
		SetSendStatus(isSending: true);
		if (cmdExecutor != null)
		{
			cmdExecutor.GetOSDFunctionStatus(cmds, index, cmdValue);
		}
	}

	public void SetPreProfile(string name)
	{
		foreach (TabInfo item in CurProfileCollection)
		{
			if (item.Info.FileName.Equals(name))
			{
				appLinkFilter.SetPreProfile(item.Info);
				break;
			}
		}
	}

	public void SetPBPModeValue(int mode)
	{
		if (mode > 1)
		{
			MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
			if ((currentModel == MonitorFactory.ModelType.MPG343CQR || currentModel == MonitorFactory.ModelType.PAG304CR2) && mode > 2)
			{
				mode = 2;
			}
			currentPBPMode = mode;
		}
	}

	public void CheckMonitorStatusByMacrokey(CMDs cmds, MicroKeyUnit.FuncActive macrokey, int value, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.CheckMacrokeyMonitorStatus(cmds, macrokey, value, index);
			}
		}
	}

	public void CheckMonitorStatusByAppLink(CMDs cmds, HotkeyUnit.HotkeyFunction hotkey, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.CheckAppLinkMonitorStatus(cmds, hotkey, index);
			}
		}
	}

	public void CheckMonitorStatusByHotkey(CMDs cmds, HotkeyUnit.HotkeyFunction hotkey, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.CheckHotkeyMonitorStatus(cmds, hotkey, index);
			}
		}
	}

	public void ChangeHotkeyCmd(HotkeyUnit.HotkeyFunction hotkey)
	{
		hotkeyUnit.ChangeSendingHotkey(hotkey);
	}

	public void AfterCheckOSDStatusSendingHotkey()
	{
		HotkeyUnit.HotkeyFunction currentSendHotkey = hotkeyUnit.GetCurrentSendHotkey();
		if (currentSendHotkey == HotkeyUnit.HotkeyFunction.GamingMode)
		{
			HotkeyChangeProfile(currentSendHotkey);
		}
		hotkeyUnit.ClearSendingHotkey();
	}

	private void HotkeyChangeProfile(HotkeyUnit.HotkeyFunction type)
	{
		if (type != HotkeyUnit.HotkeyFunction.GamingMode)
		{
			return;
		}
		if (CurProfileCollection[0].TabSelected)
		{
			if (this.OnHotkeySwitchMode != null)
			{
				this.OnHotkeySwitchMode(null, null);
			}
		}
		else
		{
			CurProfileCollection[0].TabSelected = true;
			SetPreProfile(CurProfileCollection[0].Info.FileName);
		}
	}

	private void AppLinkChangeProfile(HotkeyUnit.HotkeyFunction type)
	{
		if (type != HotkeyUnit.HotkeyFunction.GamingMode)
		{
			return;
		}
		if (CurProfileCollection[0].TabSelected)
		{
			if (this.OnHotkeySwitchMode != null)
			{
				this.OnHotkeySwitchMode(null, null);
			}
		}
		else
		{
			CurProfileCollection[0].TabSelected = true;
		}
	}

	public void SyncECOMode(int value)
	{
		foreach (TabInfo item in CurProfileCollection)
		{
			item.Info.Global.ECOMode.CmdValue = value;
		}
	}

	public void SendECOMode(CMDs cmds, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.ECOModeChange(cmds, index);
			}
		}
	}

	public void SendSettingCMD(CMDs cmds, BaseCmd cmd, int index)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.SettingCMDChange(cmds, cmd, index);
			}
		}
	}

	public void InitModeConverter()
	{
		modeConvertFactory.Init((MonitorFactory.ModelType)devCoordinator.GetCurrentModel());
	}

	public int ConvertModeTypeToModeIndex(PageFactory.ModeType mode)
	{
		return modeConvertFactory.ConvertModeTypeToModeIndex(mode, devCoordinator.GetUARTVersion());
	}

	public int ConvertModeTypeToValue(PageFactory.ModeType mode)
	{
		return modeConvertFactory.ConvertModeTypeToModeUIOrder(mode, devCoordinator.GetUARTVersion());
	}

	public PageFactory.ModeType ConvertCmdToModeType(byte[] cmd)
	{
		return modeConvertFactory.ConvertCMDByteToMode(cmd, devCoordinator.GetUARTVersion());
	}

	public PageFactory.ModeType ConvertTagValueToModeType(int value)
	{
		return modeConvertFactory.ConvertTagValueToModeType(value, devCoordinator.GetUARTVersion());
	}

	public byte[] ConvertModeTypeToCmd(PageFactory.ModeType mode)
	{
		return modeConvertFactory.ConvertModeToByte(mode, devCoordinator.GetUARTVersion());
	}

	public void ResetProfileModeIndex(PageFactory.ModeType mode, ProfileInfo profile)
	{
		modeConvertFactory.ResetProfileModeIndex(mode, profile, devCoordinator.GetUARTVersion());
	}

	public PageFactory.ModeType ConvertHotkeyValueToModeType(int index)
	{
		return modeConvertFactory.ConvertHotkeyValueToModeType(index, devCoordinator.GetUARTVersion());
	}

	public int ConvertModeToHotkey(PageFactory.ModeType mode)
	{
		return modeConvertFactory.ConvertModeTypeToHotkeyIndex(mode, devCoordinator.GetUARTVersion());
	}

	public ProfileInfo GetCurProfile()
	{
		return CurProfile;
	}

	private bool onFWUpdating()
	{
		if (fwUpdater.IsFWUpdating() || mcuUpdater.IsFWUpdating() || JoystickFWUpdater.IsFWUpdating())
		{
			return true;
		}
		return false;
	}

	public void ConvertAddProfileMode(ProfileInfo profile)
	{
		int uARTVersion = devCoordinator.GetUARTVersion();
		int index = modeConvertFactory.ConvertModeTypeToHotkeyIndex(profile.Type, uARTVersion);
		profile.Type = modeConvertFactory.ConvertHotkeyValueToModeType(index, uARTVersion);
		modeConvertFactory.ResetProfileModeIndex(profile.Type, profile, uARTVersion);
	}

	public void CheckMonitorHDRStatus(CMDs cmds, int index)
	{
		SetSendStatus(isSending: true);
		if (cmdExecutor != null)
		{
			cmdExecutor.CheckMonitorHDRStatus(cmds, index);
		}
	}

	public void GetMonitorPanelName(int index)
	{
		SetSendStatus(isSending: true);
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(new BaseCmd
		{
			CmdType = CommandType.PanelName,
			CmdValue = 0
		});
		if (cmdExecutor != null)
		{
			cmdExecutor.CheckMonitorPanelName(cMDs, index);
		}
	}

	public void SyncGlobalSettingStatus(CMDs cmds)
	{
		if (cmds != null)
		{
			if (cmds.GetCMDs().Count > 1)
			{
				SetSendStatus(isSending: true);
			}
			if (cmdExecutor != null)
			{
				cmdExecutor.CheckingGlobalCMDChange(cmds, devCoordinator.GetRealDeviceIndex());
			}
		}
	}

	public PageFactory.ModeType ConvertUARTToMode(byte value)
	{
		return modeConvertFactory.ConvertUARTToMode(value);
	}

	public int ConvertModeTypeToIndex(PageFactory.ModeType mode)
	{
		return modeConvertFactory.ConvertModeTypeToIndex(mode);
	}

	public void SendLongCMDByOtherDevice(ProfileInfo p, int index, int delayTime)
	{
		if (cmdExecutor != null)
		{
			cmdExecutor.SetLongCMDChangeByOtherDeviceInAIMenu(p, index, delayTime);
		}
	}

	public void SendLongCMD(ProfileInfo p, int index, int delayTime)
	{
		if (cmdExecutor != null)
		{
			cmdExecutor.SetLongCMDChange(p, index, delayTime);
		}
	}

	public void AIMenuSendLongCMD(ProfileInfo p, int index)
	{
		if (cmdExecutor != null)
		{
			cmdExecutor.AIMenuSetLongCMDChange(p, index);
		}
	}

	public void SendGetStatusLongCMD(byte[] GetReturnBuff, byte[] GetBehaviorBuff, int index)
	{
		if (cmdExecutor != null)
		{
			cmdExecutor.InitGetLongCMDChange(GetReturnBuff, GetBehaviorBuff, index);
		}
	}
}
