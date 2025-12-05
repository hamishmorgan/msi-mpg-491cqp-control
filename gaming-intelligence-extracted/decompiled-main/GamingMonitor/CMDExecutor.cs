using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using GamingMonitor.SettingPage;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.CombineCommand;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;
using MonitorControlLibrary.Helper;

namespace GamingMonitor;

internal class CMDExecutor
{
	public delegate void dlg_OnGetOSDFunctionStatus(List<BaseCmd> GetCmdValues, int SetCmdValue);

	public delegate void dlg_OneKeyCheckStatus(List<BaseCmd> cmds, int setValue);

	public delegate void dlg_OneKeyValuesCheckStatus(List<BaseCmd> cmds, List<int> setValue);

	public delegate void dlg_HotkeyCheckStatus(List<BaseCmd> cmds, HotkeyUnit.HotkeyFunction hotkey);

	public delegate void dlg_AppLinkCheckStatus(List<BaseCmd> cmds, HotkeyUnit.HotkeyFunction hotkey);

	public delegate void dlg_MacrokeyCheckStatus(List<BaseCmd> cmds, MicroKeyUnit.FuncActive macrokey, int value);

	public delegate void dlg_ECOModeChanged();

	public delegate void dlg_SettingStatusChanged(List<BaseCmd> cmds, BaseCmd sendCmd);

	public delegate void dlg_CheckHDRStatus(List<BaseCmd> cmds);

	public delegate void dlg_CheckGlobalStatus(List<BaseCmd> cmds);

	public delegate void dlg_GetMonitorPanelName(string name);

	public delegate void dlg_SystemSettingChanged(BaseCmdResult cmdResult);

	public delegate void dlg_SystemSettingCheckd(List<BaseCmd> cmdResult);

	public delegate void dlg_DelayCMDCheckd(List<BaseCmd> cmdResult);

	public delegate void dlg_ResolutionCMDCheckd(List<BaseCmd> cmdResult);

	public delegate void dlg_AIMenuCMDCheckd(List<BaseCmd> cmdResult, string appName);

	public delegate void dlg_SetLongCMD(byte[] buff, byte[] Getbuff, byte[] Behbuff, int HDRStatus);

	public delegate void dlg_InitGetLongCMD(byte[] Getbuff, byte[] Behbuff, int HDRStatus);

	private enum Method
	{
		None,
		Set,
		Get,
		Check,
		AfterCheck,
		InitGet,
		CheckInput,
		OneKey,
		AudioDisplay,
		OSDFunction,
		HotkeyChecking,
		AppLinkChecking,
		MacrokeyChecking,
		ECOModeSwith,
		SettingCMDChecking,
		SendAdaptiveSyncAfterCheck,
		MultiOnekeyValue,
		CheckHDR,
		GetPanelName,
		CheckGlobalSetting,
		SystemSettingChange,
		SystemSettingCheck,
		CheckDelayCMD,
		DisplaySettingChange,
		AIMenuApply,
		CheckAIMenuStatus,
		SetLongCommand,
		GetLongCommand,
		GetStatusLongCommand,
		InitGetLongCommand,
		AIMenuSetLongCommand,
		SetLongCommandByOtherDeviceInAIMenu
	}

	private enum State
	{
		Running,
		Idle
	}

	private static CMDExecutor Instance;

	private bool IsTrdRunning = true;

	private Thread TrdController;

	private AutoResetEvent mResetEvent;

	private object LockObj = new object();

	private object LockStateObj = new object();

	private object LockMethodObj = new object();

	private object lockQueue = new object();

	private object lockCMD = new object();

	private State CurrentState;

	private Method CurrentMethod;

	private int MonitorIndex;

	private int GettingValue;

	private byte[] GettingCmdByte;

	private HotkeyUnit.HotkeyFunction curHotkey = HotkeyUnit.HotkeyFunction.NULL;

	private MicroKeyUnit.FuncActive curMacrokey;

	private BaseCmd curSettingCMD;

	private List<BaseCmd> GetCMDValue = new List<BaseCmd>();

	private bool DeviceChange;

	private DeviceUnit.DeviceStatus devStatus = DeviceUnit.DeviceStatus.Release;

	public static DeviceUnit.DeviceStatus dllStatus = DeviceUnit.DeviceStatus.Release;

	public bool IsInitialLab;

	private Queue<DeviceUnit.DeviceStatus> dllQueue = new Queue<DeviceUnit.DeviceStatus>();

	private CMDs curCMDs;

	private CMDs gCmds;

	private string detectdApp = string.Empty;

	private byte[] curLongCMD;

	private byte[] curGetLongCMD;

	private byte[] curGetBehaviorLongCMD;

	private ProfileInfo curProfileInfo;

	private MonitorUnit monitorUnit = new MonitorUnit();

	private DeviceCoordinator devCoordinator = DeviceCoordinator.GetInstance();

	private object HighPriorityObj = new object();

	private bool HighPriorityEnabled;

	private CMDs HighPriorityCMDS;

	private bool OnSending;

	private CMDs RemoteCMDs;

	private Method CurrentRemoteMethod;

	private object remoteLock = new object();

	private object remoteMethodLock = new object();

	private List<BaseCmd> GetRemoteCMDValue = new List<BaseCmd>();

	private object OneKeyLock = new object();

	private int currentOneKeyValue;

	private int currentOSDFunctionValue;

	private List<int> currentOneKeyValues;

	private int curDelayTimeForLongCMD = -1;

	public event EventHandler OnGetMonitorStatus;

	public event EventHandler OnApplySettingDone;

	public event EventHandler OnOneSettingDone;

	public event EventHandler OnCheckFreeSyncStatus;

	public event EventHandler OnCheckMonitorStatus;

	public event EventHandler OnCheckInputSource;

	public event EventHandler OnSendAdaptiveSync;

	public event EventHandler OnRemoteApplySettingDone;

	public event EventHandler OnRemoteCheckMonitorStatus;

	public event EventHandler OnRemoteCheckInputSource;

	public event EventHandler OnRemoteSendAdaptiveSync;

	public event EventHandler OnCommandSent;

	public event EventHandler OnRemoteCheckFreeSyncStatus;

	public event EventHandler OnSettingRGBLED;

	public event EventHandler OnAfterCheckingProfileSetting;

	public event EventHandler OnAfterCheckingCommandSetting;

	public event EventHandler OnRemoteAfterCheckingProfileSetting;

	public event EventHandler OnRemoteAfterCheckingCommandSetting;

	public event EventHandler OnInitGetMonitorStatusDone;

	public event EventHandler OnCheckAudioDipslayStatus;

	public event EventHandler OnClosePBPModeCustomizePanel;

	public event dlg_OnGetOSDFunctionStatus OnGetOSDFunctionStatus;

	public event dlg_OneKeyCheckStatus OnCheckOneKeyStatus;

	public event dlg_OneKeyValuesCheckStatus OnCheckOneKeyValuesStatus;

	public event dlg_HotkeyCheckStatus OnHotkeyCheckMonitorStatus;

	public event dlg_AppLinkCheckStatus OnAppLinkCheckMonitorStatus;

	public event dlg_MacrokeyCheckStatus OnMacrokeyCheckMonitorStatus;

	public event dlg_ECOModeChanged OnECOModeChanged;

	public event dlg_SettingStatusChanged OnSettingStatusChanged;

	public event dlg_CheckHDRStatus OnCheckHDRStatus;

	public event dlg_CheckGlobalStatus OnCheckGlobalStatus;

	public event dlg_GetMonitorPanelName OnGetMonitorPanelName;

	public event dlg_SystemSettingChanged OnSystemSettingChanged;

	public event dlg_SystemSettingCheckd OnSystemSettingChecked;

	public event dlg_DelayCMDCheckd OnDelayCMDChecked;

	public event dlg_ResolutionCMDCheckd OnResolutionCMDChecked;

	public event EventHandler AIMenuProfileSet;

	public event dlg_AIMenuCMDCheckd OnAIMenuCMDChecked;

	public event dlg_SetLongCMD OnSetLongCMD;

	public event dlg_InitGetLongCMD OnInitGetLongCMD;

	public bool GetSendStatus()
	{
		return OnSending;
	}

	public static CMDExecutor GetInstance()
	{
		if (Instance == null)
		{
			Instance = new CMDExecutor();
		}
		return Instance;
	}

	public void Start()
	{
		monitorUnit = MonitorUnit.GetInstance();
		StartThread();
	}

	public void Dispose()
	{
		try
		{
			IsTrdRunning = false;
			if (mResetEvent != null)
			{
				mResetEvent.Dispose();
			}
			CloseThread();
		}
		catch
		{
		}
	}

	public void close()
	{
	}

	public void ChangeStatus(bool isRunning)
	{
		lock (LockStateObj)
		{
			if (isRunning)
			{
				CurrentState = State.Running;
			}
			else
			{
				CurrentState = State.Idle;
			}
		}
	}

	public void HPSettingChange(CMDs cmds)
	{
		OnHPSettingChanged(cmds);
	}

	public void SettingChange(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.Set);
		OnSettingChanged(cmds, index);
	}

	public void SystemSettingChange(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.SystemSettingChange);
		OnSettingChanged(cmds, index);
	}

	public void SystemSettingCheck(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.SystemSettingCheck);
		OnSettingChanged(cmds, index);
	}

	public void DelayCMDCheck(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.CheckDelayCMD);
		OnSettingChanged(cmds, index);
	}

	public void CheckAIMenu(CMDs cmds, int index, string appName)
	{
		ChangeMethodStatus(Method.CheckAIMenuStatus);
		OnCheckingAIMenu(cmds, index, appName);
	}

	public void ApplyAIMenu(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.AIMenuApply);
		OnAIMenuSettingChanged(cmds, index);
	}

	public void AfterCheckingChange(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.AfterCheck);
		OnSettingChanged(cmds, index);
	}

	public void RemoteAfterCheckingChange(CMDs cmds, int index)
	{
		ChangeRemoteMethodStatus(Method.AfterCheck);
		OnRemoteSettingChanged(cmds, index);
	}

	public void CheckInputChange(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.CheckInput);
		OnSettingChanged(cmds, index);
	}

	public void RemoteCheckInputChange(CMDs cmds, int index)
	{
		ChangeRemoteMethodStatus(Method.CheckInput);
		OnRemoteSettingChanged(cmds, index);
	}

	public void GetInputSourceForAudioDisplayStatus(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.AudioDisplay);
		OnGettingChange(cmds, index);
	}

	public void RemoteGetInputSourceForAudioDisplayStatus(CMDs cmds, int index)
	{
	}

	public void GetOSDFunctionStatus(CMDs cmds, int index, int cmdValue)
	{
		ChangeMethodStatus(Method.OSDFunction);
		OnOSDFunctionGettingChange(cmds, index, cmdValue);
	}

	public void CheckMacrokeyMonitorStatus(CMDs cmds, MicroKeyUnit.FuncActive macrokey, int value, int index)
	{
		ChangeMethodStatus(Method.MacrokeyChecking);
		OnMacrokeySettingChanged(cmds, macrokey, value, index);
	}

	public void CheckHotkeyMonitorStatus(CMDs cmds, HotkeyUnit.HotkeyFunction hotkey, int index)
	{
		ChangeMethodStatus(Method.HotkeyChecking);
		OnHotkeySettingChanged(cmds, hotkey, index);
	}

	public void CheckAppLinkMonitorStatus(CMDs cmds, HotkeyUnit.HotkeyFunction hotkey, int index)
	{
		ChangeMethodStatus(Method.AppLinkChecking);
		OnHotkeySettingChanged(cmds, hotkey, index);
	}

	public void ECOModeChange(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.ECOModeSwith);
		OnSettingChanged(cmds, index);
	}

	public void CheckingGlobalCMDChange(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.CheckGlobalSetting);
		OnSettingChanged(cmds, index);
	}

	public void SettingCMDChange(CMDs cmds, BaseCmd cmd, int index)
	{
		ChangeMethodStatus(Method.SettingCMDChecking);
		OnSettingCMDChanged(cmds, cmd, index);
	}

	public void GetMonitorStatus(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.Get);
		OnGettingChange(cmds, index);
	}

	public void InitGetMonitorStatus(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.InitGet);
		OnGettingChange(cmds, index);
	}

	public void CheckDisplaySettingStatus(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.DisplaySettingChange);
		OnGettingChange(cmds, index);
	}

	public void CheckMonitorStatus(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.Check);
		OnGettingChange(cmds, index);
	}

	public void CheckMonitorHDRStatus(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.CheckHDR);
		OnGettingChange(cmds, index);
	}

	public void SendAdaptiveSyncAfterCheckMonitorStatus(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.SendAdaptiveSyncAfterCheck);
		OnGettingChange(cmds, index);
	}

	public void CheckMonitorPanelName(CMDs cmds, int index)
	{
		ChangeMethodStatus(Method.GetPanelName);
		OnGettingChange(cmds, index);
	}

	public void RemoteMonitorStatus(CMDs cmds, int index)
	{
		ChangeRemoteMethodStatus(Method.Set);
		OnRemoteSettingChanged(cmds, index);
	}

	public void RemoteCheckMonitorStatus(CMDs cmds, int index)
	{
		ChangeRemoteMethodStatus(Method.Check);
		OnRemoteGettingChange(cmds, index);
	}

	public void OneKeyCheckMonitorStatus(CMDs cmds, int index, int setValue)
	{
		ChangeOneKeyMethodStatus(Method.OneKey, setValue);
		OnSettingChanged(cmds, index);
	}

	public void OneKeyCheckMonitorStatus(CMDs cmds, int index, List<int> setValue)
	{
		ChangeMultiOneKeyValueMethodStatus(Method.MultiOnekeyValue, setValue);
		OnSettingChanged(cmds, index);
	}

	public void DeviceStatusChange(bool isEnabled)
	{
		if (isEnabled)
		{
			devStatus = DeviceUnit.DeviceStatus.Initial;
		}
		else
		{
			devStatus = DeviceUnit.DeviceStatus.Release;
		}
	}

	public void Initial()
	{
		DeviceChange = true;
		devStatus = DeviceUnit.DeviceStatus.Initial;
	}

	public void Release()
	{
		DeviceChange = true;
		devStatus = DeviceUnit.DeviceStatus.Release;
	}

	private void Run()
	{
		try
		{
			while (IsTrdRunning)
			{
				mResetEvent.WaitOne();
				try
				{
					if (CurrentState != State.Running)
					{
						LogHelper.ConsoleLog("CMDEx notrunning");
						continue;
					}
					CMDs cMDs = curCMDs;
					_ = gCmds;
					int monitorIndex = MonitorIndex;
					bool highPriorityEnabled = HighPriorityEnabled;
					CMDs highPriorityCMDS = HighPriorityCMDS;
					int num = currentOneKeyValue;
					HotkeyUnit.HotkeyFunction hotkey = curHotkey;
					MicroKeyUnit.FuncActive macrokey = curMacrokey;
					BaseCmd sendCmd = curSettingCMD;
					CMDs remoteCMDs = RemoteCMDs;
					List<int> setValue = currentOneKeyValues;
					int setCmdValue = currentOSDFunctionValue;
					string appName = detectdApp;
					byte[] buff = curLongCMD;
					byte[] Getbuff = curGetLongCMD;
					byte[] Behbuff = curGetBehaviorLongCMD;
					ProfileInfo profileInfo = curProfileInfo;
					int num2 = curDelayTimeForLongCMD;
					LogHelper.ConsoleLog("CMDEx Start");
					ClearHPSetting();
					ClearCurrentSetting();
					ClearCurrentRemoteSetting();
					ClearHotkeySetting();
					ClearMacrokeySetting();
					ClearSettingCMD();
					ClearCurrentLongCMD();
					detectdApp = string.Empty;
					gCmds = null;
					LogHelper.ConsoleLog("CurrentMethod:" + CurrentMethod);
					if (highPriorityEnabled)
					{
						monitorUnit.SettingChanged(highPriorityCMDS.GetCMDs().First().CmdType, highPriorityCMDS.GetCMDs().First().CmdValue, monitorIndex);
					}
					OnSending = true;
					monitorUnit.ClearSpecialCommandCount();
					if (remoteCMDs != null)
					{
						Console.WriteLine("CMDExecutor Remote");
						if (CurrentRemoteMethod == Method.Check)
						{
							BaseCmd[] array = remoteCMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd in array)
							{
								if (!devCoordinator.IsDllInitial())
								{
									continue;
								}
								if (baseCmd.CmdType == CommandType.GameTimerSettingSelection)
								{
									monitorUnit.SettingChanged(baseCmd.CmdType, baseCmd.CmdValue, monitorIndex);
									continue;
								}
								if (baseCmd.CmdType == CommandType.FreeSyncStatus && baseCmd.DelayTime > 0)
								{
									Thread.Sleep(baseCmd.DelayTime);
								}
								monitorUnit.GetMonitorStatus(baseCmd.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
								GetRemoteCMDValue.Add(new BaseCmd
								{
									CmdType = baseCmd.CmdType,
									CmdValue = GettingValue,
									CmdByte = GettingCmdByte
								});
							}
							if (GetRemoteCMDValue.Count != 0 && GetRemoteCMDValue.First().CmdType == CommandType.FreeSyncStatus)
							{
								if (this.OnRemoteCheckFreeSyncStatus != null)
								{
									this.OnRemoteCheckFreeSyncStatus(GetRemoteCMDValue, null);
								}
								if (this.OnRemoteCheckMonitorStatus != null)
								{
									Console.WriteLine("OnCMDExecutorRemoteCheck");
									this.OnRemoteCheckMonitorStatus(GetRemoteCMDValue, null);
								}
							}
							else if (this.OnRemoteCheckMonitorStatus != null)
							{
								Console.WriteLine("OnCMDExecutorRemoteCheck");
								this.OnRemoteCheckMonitorStatus(GetRemoteCMDValue, null);
							}
						}
						else if (CurrentRemoteMethod == Method.CheckInput)
						{
							BaseCmd[] array = remoteCMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd2 in array)
							{
								if (!devCoordinator.IsDllInitial())
								{
									continue;
								}
								if (baseCmd2.CmdType == CommandType.GameTimerSettingSelection)
								{
									monitorUnit.SettingChanged(baseCmd2.CmdType, baseCmd2.CmdValue, monitorIndex);
									continue;
								}
								if (baseCmd2.CmdType == CommandType.FreeSyncStatus && baseCmd2.DelayTime > 0)
								{
									Thread.Sleep(baseCmd2.DelayTime);
								}
								monitorUnit.GetMonitorStatus(baseCmd2.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
								GetRemoteCMDValue.Add(new BaseCmd
								{
									CmdType = baseCmd2.CmdType,
									CmdValue = GettingValue,
									CmdByte = GettingCmdByte
								});
							}
							if (this.OnRemoteCheckInputSource != null)
							{
								this.OnRemoteCheckInputSource(GetRemoteCMDValue, null);
							}
						}
						else if (CurrentRemoteMethod == Method.AfterCheck)
						{
							bool flag = false;
							BaseCmdResult baseCmdResult = new BaseCmdResult();
							BaseCmd[] array = remoteCMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd3 in array)
							{
								if (devCoordinator.IsDllInitial() && (baseCmd3.Enabled || baseCmd3.CmdType == CommandType.ColorTemperature))
								{
									if (baseCmd3.DelayTime > 0)
									{
										Thread.Sleep(baseCmd3.DelayTime);
									}
									baseCmdResult.CmdResult = monitorUnit.SettingChanged(baseCmd3.CmdType, baseCmd3.CmdValue, monitorIndex);
									if (baseCmd3.CmdType == CommandType.SetSpecial || baseCmd3.CmdType == CommandType.Perfessional)
									{
										flag = true;
									}
									baseCmdResult.CmdType = baseCmd3.CmdType;
									baseCmdResult.CmdValue = baseCmd3.CmdValue;
								}
							}
							if (flag)
							{
								if (this.OnRemoteAfterCheckingProfileSetting != null)
								{
									this.OnRemoteAfterCheckingProfileSetting(null, null);
								}
							}
							else if (this.OnRemoteAfterCheckingCommandSetting != null)
							{
								this.OnRemoteAfterCheckingCommandSetting(null, null);
							}
						}
						else if (CurrentRemoteMethod == Method.Set)
						{
							bool flag2 = false;
							BaseCmdResult baseCmdResult2 = new BaseCmdResult();
							BaseCmd[] array = remoteCMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd4 in array)
							{
								if (devCoordinator.IsDllInitial() && (baseCmd4.Enabled || baseCmd4.CmdType == CommandType.ColorTemperature))
								{
									baseCmdResult2.CmdResult = monitorUnit.SettingChanged(baseCmd4.CmdType, baseCmd4.CmdValue, monitorIndex);
									if (baseCmd4.DelayTime > 0)
									{
										Thread.Sleep(baseCmd4.DelayTime);
									}
									if (baseCmd4.CmdType == CommandType.SetSpecial)
									{
										flag2 = true;
									}
									baseCmdResult2.CmdType = baseCmd4.CmdType;
									baseCmdResult2.CmdValue = baseCmd4.CmdValue;
								}
							}
							if (this.OnRemoteSendAdaptiveSync != null && remoteCMDs.GetCMDs().Count == 1 && remoteCMDs.GetCMDs().First().CmdType == CommandType.AdaptiveSync)
							{
								this.OnRemoteSendAdaptiveSync(null, null);
							}
							if (this.OnRemoteApplySettingDone != null && flag2)
							{
								Console.WriteLine("OnCMDExecutorRemoteApplySettingDone");
								this.OnRemoteApplySettingDone(null, null);
							}
							else if (this.OnOneSettingDone != null && remoteCMDs.GetCMDs().Count == 1)
							{
								this.OnOneSettingDone(baseCmdResult2, null);
							}
						}
					}
					if (cMDs != null)
					{
						Console.WriteLine("CMDExecutor Local");
						if (CurrentMethod == Method.Check)
						{
							Console.WriteLine("GetCMDs count:" + cMDs.GetCMDs().Count);
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd5 in array)
							{
								if (!devCoordinator.IsDllInitial())
								{
									continue;
								}
								if (baseCmd5.CmdType == CommandType.GameTimerSettingSelection)
								{
									monitorUnit.SettingChanged(baseCmd5.CmdType, baseCmd5.CmdValue, monitorIndex);
									continue;
								}
								if ((baseCmd5.CmdType == CommandType.FreeSyncStatus || baseCmd5.CmdType == CommandType.RefreshRateHz || baseCmd5.CmdType == CommandType.DSC) && baseCmd5.DelayTime > 0)
								{
									Thread.Sleep(baseCmd5.DelayTime);
								}
								monitorUnit.GetMonitorStatus(baseCmd5.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
								Console.WriteLine("Get cmd : " + baseCmd5.CmdType.ToString() + " Value : " + GettingValue);
								GetCMDValue.Add(new BaseCmd
								{
									CmdType = baseCmd5.CmdType,
									CmdValue = GettingValue,
									CmdByte = GettingCmdByte
								});
							}
							Console.WriteLine("GetReturnCMDValue count:" + GetCMDValue.Count);
							if (GetCMDValue.Count != 0 && GetCMDValue.First().CmdType == CommandType.FreeSyncStatus)
							{
								if (this.OnCheckFreeSyncStatus != null)
								{
									this.OnCheckFreeSyncStatus(GetCMDValue, null);
								}
								if (this.OnCheckMonitorStatus != null)
								{
									this.OnCheckMonitorStatus(GetCMDValue, null);
								}
							}
							else if (this.OnCheckMonitorStatus != null)
							{
								this.OnCheckMonitorStatus(GetCMDValue, null);
							}
						}
						else if (CurrentMethod == Method.DisplaySettingChange)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd6 in array)
							{
								if (!devCoordinator.IsDllInitial())
								{
									continue;
								}
								if (baseCmd6.CmdType == CommandType.GameTimerSettingSelection)
								{
									monitorUnit.SettingChanged(baseCmd6.CmdType, baseCmd6.CmdValue, monitorIndex);
									continue;
								}
								if (baseCmd6.DelayTime > 0)
								{
									Thread.Sleep(baseCmd6.DelayTime);
								}
								monitorUnit.GetMonitorStatus(baseCmd6.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
								Console.WriteLine("Get cmd : " + baseCmd6.CmdType.ToString() + " Value : " + GettingValue);
								GetCMDValue.Add(new BaseCmd
								{
									CmdType = baseCmd6.CmdType,
									CmdValue = GettingValue,
									CmdByte = GettingCmdByte
								});
							}
							Console.WriteLine("GetReturnCMDValue count:" + GetCMDValue.Count);
							if (GetCMDValue.Count != 0 && this.OnResolutionCMDChecked != null)
							{
								this.OnResolutionCMDChecked(GetCMDValue);
							}
						}
						else if (CurrentMethod == Method.SendAdaptiveSyncAfterCheck)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd7 in array)
							{
								if (!devCoordinator.IsDllInitial())
								{
									continue;
								}
								if (baseCmd7.CmdType == CommandType.GameTimerSettingSelection)
								{
									monitorUnit.SettingChanged(baseCmd7.CmdType, baseCmd7.CmdValue, monitorIndex);
									continue;
								}
								if ((baseCmd7.CmdType == CommandType.FreeSyncStatus || baseCmd7.CmdType == CommandType.RefreshRateHz || baseCmd7.CmdType == CommandType.AdaptiveSync) && baseCmd7.DelayTime > 0)
								{
									Thread.Sleep(baseCmd7.DelayTime);
								}
								monitorUnit.GetMonitorStatus(baseCmd7.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
								GetCMDValue.Add(new BaseCmd
								{
									CmdType = baseCmd7.CmdType,
									CmdValue = GettingValue,
									CmdByte = GettingCmdByte
								});
							}
							if (this.OnCheckFreeSyncStatus != null)
							{
								this.OnCheckFreeSyncStatus(GetCMDValue, null);
							}
							if (this.OnCheckMonitorStatus != null)
							{
								this.OnCheckMonitorStatus(GetCMDValue, null);
							}
						}
						else if (CurrentMethod == Method.CheckInput)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd8 in array)
							{
								if (!devCoordinator.IsDllInitial())
								{
									continue;
								}
								if (baseCmd8.CmdType == CommandType.GameTimerSettingSelection)
								{
									monitorUnit.SettingChanged(baseCmd8.CmdType, baseCmd8.CmdValue, monitorIndex);
									continue;
								}
								if (baseCmd8.CmdType == CommandType.FreeSyncStatus && baseCmd8.DelayTime > 0)
								{
									Thread.Sleep(baseCmd8.DelayTime);
								}
								monitorUnit.GetMonitorStatus(baseCmd8.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
								GetCMDValue.Add(new BaseCmd
								{
									CmdType = baseCmd8.CmdType,
									CmdValue = GettingValue,
									CmdByte = GettingCmdByte
								});
							}
							if (this.OnCheckInputSource != null)
							{
								this.OnCheckInputSource(GetCMDValue, null);
							}
						}
						else if (CurrentMethod == Method.AfterCheck)
						{
							bool flag3 = false;
							BaseCmdResult baseCmdResult3 = new BaseCmdResult();
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd9 in array)
							{
								if (devCoordinator.IsDllInitial() && baseCmd9.Enabled)
								{
									baseCmdResult3.CmdResult = monitorUnit.SettingChanged(baseCmd9.CmdType, baseCmd9.CmdValue, monitorIndex);
									if (baseCmd9.DelayTime > 0)
									{
										Thread.Sleep(baseCmd9.DelayTime);
									}
									if (baseCmd9.CmdType == CommandType.SetSpecial || baseCmd9.CmdType == CommandType.Perfessional)
									{
										flag3 = true;
									}
									baseCmdResult3.CmdType = baseCmd9.CmdType;
									baseCmdResult3.CmdValue = baseCmd9.CmdValue;
								}
							}
							if (flag3)
							{
								if (this.OnAfterCheckingProfileSetting != null)
								{
									this.OnAfterCheckingProfileSetting(null, null);
								}
							}
							else if (this.OnAfterCheckingCommandSetting != null)
							{
								this.OnAfterCheckingCommandSetting(baseCmdResult3, null);
							}
							foreach (BaseCmd cMD in cMDs.GetCMDs())
							{
								bool flag4 = false;
								switch (cMD.CmdType)
								{
								case CommandType.FPSCounter:
								case CommandType.GameTimer:
								case CommandType.FPSCounterLoc:
								case CommandType.GameTimerCounterLoc:
								case CommandType.PIPSource:
								case CommandType.Information:
								case CommandType.CrosshairEnable:
								case CommandType.SetSpecial:
								case CommandType.SetSpecialGameTime:
								case CommandType.OptixScope:
								case CommandType.OptixScopeSize:
								case CommandType.OptixScopeRatio:
								case CommandType.PBPMode:
								case CommandType.PBPSource1:
									if (this.OnClosePBPModeCustomizePanel != null)
									{
										this.OnClosePBPModeCustomizePanel(null, null);
										flag4 = true;
									}
									break;
								}
								if (flag4)
								{
									break;
								}
							}
						}
						else if (CurrentMethod == Method.AIMenuApply)
						{
							BaseCmdResult baseCmdResult4 = new BaseCmdResult();
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd10 in array)
							{
								if (devCoordinator.IsDllInitial() && baseCmd10.Enabled)
								{
									baseCmdResult4.CmdResult = monitorUnit.SettingChanged(baseCmd10.CmdType, baseCmd10.CmdValue, monitorIndex);
									if (baseCmd10.DelayTime > 0)
									{
										Thread.Sleep(baseCmd10.DelayTime);
									}
									baseCmdResult4.CmdType = baseCmd10.CmdType;
									baseCmdResult4.CmdValue = baseCmd10.CmdValue;
								}
							}
							if (this.AIMenuProfileSet != null)
							{
								this.AIMenuProfileSet(null, null);
							}
						}
						else if (CurrentMethod == Method.CheckAIMenuStatus)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd11 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									monitorUnit.GetMonitorStatus(baseCmd11.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd11.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							if (this.OnAIMenuCMDChecked != null)
							{
								this.OnAIMenuCMDChecked(GetCMDValue, appName);
							}
						}
						else if (CurrentMethod == Method.SystemSettingChange)
						{
							BaseCmdResult baseCmdResult5 = new BaseCmdResult();
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd12 in array)
							{
								if (devCoordinator.IsDllInitial() && (baseCmd12.Enabled || baseCmd12.CmdType == CommandType.ColorTemperature))
								{
									baseCmdResult5.CmdResult = monitorUnit.SettingChanged(baseCmd12.CmdType, baseCmd12.CmdValue, monitorIndex);
									if (baseCmd12.DelayTime > 0)
									{
										Thread.Sleep(baseCmd12.DelayTime);
									}
									baseCmdResult5.CmdType = baseCmd12.CmdType;
									baseCmdResult5.CmdValue = baseCmd12.CmdValue;
								}
							}
							if (this.OnSystemSettingChanged != null)
							{
								this.OnSystemSettingChanged(baseCmdResult5);
							}
						}
						else if (CurrentMethod == Method.SystemSettingCheck)
						{
							Console.WriteLine("GetCMDs count:" + cMDs.GetCMDs().Count);
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd13 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									if (baseCmd13.DelayTime > 0)
									{
										Thread.Sleep(baseCmd13.DelayTime);
									}
									monitorUnit.GetMonitorStatus(baseCmd13.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									Console.WriteLine("Get cmd : " + baseCmd13.CmdType.ToString() + " Value : " + GettingValue);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd13.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							Console.WriteLine("GetReturnCMDValue count:" + GetCMDValue.Count);
							if (this.OnSystemSettingChecked != null)
							{
								this.OnSystemSettingChecked(GetCMDValue);
							}
						}
						else if (CurrentMethod == Method.CheckDelayCMD)
						{
							Console.WriteLine("GetCMDs count:" + cMDs.GetCMDs().Count);
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd14 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									if (baseCmd14.DelayTime > 0)
									{
										Thread.Sleep(baseCmd14.DelayTime);
									}
									monitorUnit.GetMonitorStatus(baseCmd14.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									Console.WriteLine("Get cmd : " + baseCmd14.CmdType.ToString() + " Value : " + GettingValue);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd14.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							Console.WriteLine("GetReturnCMDValue count:" + GetCMDValue.Count);
							if (this.OnDelayCMDChecked != null)
							{
								this.OnDelayCMDChecked(GetCMDValue);
							}
						}
						else if (CurrentMethod == Method.Set)
						{
							bool flag5 = false;
							BaseCmdResult baseCmdResult6 = new BaseCmdResult();
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd15 in array)
							{
								if (devCoordinator.IsDllInitial() && (baseCmd15.Enabled || baseCmd15.CmdType == CommandType.ColorTemperature))
								{
									baseCmdResult6.CmdResult = monitorUnit.SettingChanged(baseCmd15.CmdType, baseCmd15.CmdValue, monitorIndex);
									if (baseCmd15.DelayTime > 0)
									{
										Thread.Sleep(baseCmd15.DelayTime);
									}
									if (baseCmd15.CmdType == CommandType.SetSpecial)
									{
										flag5 = true;
									}
									baseCmdResult6.CmdType = baseCmd15.CmdType;
									baseCmdResult6.CmdValue = baseCmd15.CmdValue;
								}
							}
							if (this.OnSendAdaptiveSync != null && cMDs.GetCMDs().Count == 1 && cMDs.GetCMDs().First().CmdType == CommandType.AdaptiveSync)
							{
								Console.WriteLine("OnSendAdaptiveSync");
								this.OnSendAdaptiveSync(null, null);
							}
							else if (this.OnApplySettingDone != null && flag5)
							{
								this.OnApplySettingDone(null, null);
								Console.WriteLine("CMDExecutor OnApplySettingDone");
							}
							else if (this.OnSettingRGBLED != null && cMDs.GetCMDs().Count == 1 && cMDs.GetCMDs().First().CmdType == CommandType.RGBLED)
							{
								this.OnSettingRGBLED(null, null);
							}
							else if (this.OnOneSettingDone != null && cMDs.GetCMDs().Count == 1)
							{
								Console.WriteLine("OnOneSettingDone");
								this.OnOneSettingDone(baseCmdResult6, null);
							}
							else if (this.OnCommandSent != null)
							{
								Console.WriteLine("OnCommandSent");
								this.OnCommandSent(null, null);
							}
							foreach (BaseCmd cMD2 in cMDs.GetCMDs())
							{
								bool flag6 = false;
								switch (cMD2.CmdType)
								{
								case CommandType.FPSCounter:
								case CommandType.GameTimer:
								case CommandType.Crosshair:
								case CommandType.FPSCounterLoc:
								case CommandType.GameTimerCounterLoc:
								case CommandType.PIPPBPOff:
								case CommandType.PIPSource:
								case CommandType.Information:
								case CommandType.SetSpecial:
								case CommandType.SetSpecialGameTime:
								case CommandType.PIPDisplaySwitch:
								case CommandType.PIPSpecial:
								case CommandType.ScreenAssistancePosition:
								case CommandType.OptixScope:
								case CommandType.OptixScopeSize:
								case CommandType.OptixScopeRatio:
								case CommandType.SmartCrosshairColor:
									if (this.OnClosePBPModeCustomizePanel != null)
									{
										this.OnClosePBPModeCustomizePanel(null, null);
										flag6 = true;
									}
									break;
								}
								if (flag6)
								{
									break;
								}
							}
						}
						else if (CurrentMethod == Method.InitGet)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd16 in array)
							{
								if (!devCoordinator.IsDllInitial())
								{
									continue;
								}
								switch (baseCmd16.CmdType)
								{
								case CommandType.ECOMode:
									monitorUnit.GetMonitorStatus(baseCmd16.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									if (GettingValue == 1)
									{
										monitorUnit.SettingChanged(baseCmd16.CmdType, baseCmd16.CmdValue, monitorIndex);
										if (baseCmd16.DelayTime > 0)
										{
											Thread.Sleep(baseCmd16.DelayTime);
										}
									}
									break;
								case CommandType.GameTimerSettingSelection:
									monitorUnit.SettingChanged(baseCmd16.CmdType, baseCmd16.CmdValue, monitorIndex);
									if (baseCmd16.DelayTime > 0)
									{
										Thread.Sleep(baseCmd16.DelayTime);
									}
									break;
								default:
									Thread.Sleep(100);
									Console.WriteLine("InitGetSleep");
									monitorUnit.GetMonitorStatus(baseCmd16.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd16.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
									break;
								}
							}
							if (this.OnInitGetMonitorStatusDone != null)
							{
								this.OnInitGetMonitorStatusDone(GetCMDValue, null);
							}
						}
						else if (CurrentMethod == Method.Get)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd17 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									if (baseCmd17.CmdType == CommandType.GameTimerSettingSelection)
									{
										monitorUnit.SettingChanged(baseCmd17.CmdType, baseCmd17.CmdValue, monitorIndex);
										continue;
									}
									monitorUnit.GetMonitorStatus(baseCmd17.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd17.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							if (this.OnGetMonitorStatus != null)
							{
								this.OnGetMonitorStatus(GetCMDValue, null);
							}
						}
						else if (CurrentMethod == Method.OneKey)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd18 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									monitorUnit.GetMonitorStatus(baseCmd18.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd18.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							if (this.OnCheckOneKeyStatus != null)
							{
								this.OnCheckOneKeyStatus(GetCMDValue, num);
							}
						}
						else if (CurrentMethod == Method.MultiOnekeyValue)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd19 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									monitorUnit.GetMonitorStatus(baseCmd19.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd19.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							if (this.OnCheckOneKeyValuesStatus != null)
							{
								this.OnCheckOneKeyValuesStatus(GetCMDValue, setValue);
							}
						}
						else if (CurrentMethod == Method.AudioDisplay)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd20 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									if (baseCmd20.CmdType == CommandType.GameTimerSettingSelection)
									{
										monitorUnit.SettingChanged(baseCmd20.CmdType, baseCmd20.CmdValue, monitorIndex);
										continue;
									}
									monitorUnit.GetMonitorStatus(baseCmd20.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd20.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							if (this.OnCheckAudioDipslayStatus != null)
							{
								this.OnCheckAudioDipslayStatus(GetCMDValue, null);
							}
						}
						else if (CurrentMethod == Method.OSDFunction)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd21 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									if (baseCmd21.CmdType == CommandType.GameTimerSettingSelection)
									{
										monitorUnit.SettingChanged(baseCmd21.CmdType, baseCmd21.CmdValue, monitorIndex);
										continue;
									}
									monitorUnit.GetMonitorStatus(baseCmd21.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd21.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							if (this.OnGetOSDFunctionStatus != null)
							{
								this.OnGetOSDFunctionStatus(GetCMDValue, setCmdValue);
							}
						}
						else if (CurrentMethod == Method.HotkeyChecking)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd22 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									monitorUnit.GetMonitorStatus(baseCmd22.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd22.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							if (this.OnHotkeyCheckMonitorStatus != null)
							{
								this.OnHotkeyCheckMonitorStatus(GetCMDValue, hotkey);
							}
						}
						else if (CurrentMethod == Method.AppLinkChecking)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd23 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									monitorUnit.GetMonitorStatus(baseCmd23.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd23.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							if (this.OnAppLinkCheckMonitorStatus != null)
							{
								this.OnAppLinkCheckMonitorStatus(GetCMDValue, hotkey);
							}
						}
						else if (CurrentMethod == Method.MacrokeyChecking)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd24 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									monitorUnit.GetMonitorStatus(baseCmd24.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd24.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							if (this.OnMacrokeyCheckMonitorStatus != null)
							{
								this.OnMacrokeyCheckMonitorStatus(GetCMDValue, macrokey, num);
							}
						}
						else if (CurrentMethod == Method.ECOModeSwith)
						{
							BaseCmdResult baseCmdResult7 = new BaseCmdResult();
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd25 in array)
							{
								if (devCoordinator.IsDllInitial() && (baseCmd25.Enabled || baseCmd25.CmdType == CommandType.ColorTemperature))
								{
									baseCmdResult7.CmdResult = monitorUnit.SettingChanged(baseCmd25.CmdType, baseCmd25.CmdValue, monitorIndex);
									if (baseCmd25.DelayTime > 0)
									{
										Thread.Sleep(baseCmd25.DelayTime);
									}
									baseCmdResult7.CmdType = baseCmd25.CmdType;
									baseCmdResult7.CmdValue = baseCmd25.CmdValue;
								}
							}
							if (this.OnECOModeChanged != null)
							{
								this.OnECOModeChanged();
							}
						}
						else if (CurrentMethod == Method.SettingCMDChecking)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd26 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									monitorUnit.GetMonitorStatus(baseCmd26.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd26.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							if (this.OnSettingStatusChanged != null)
							{
								this.OnSettingStatusChanged(GetCMDValue, sendCmd);
							}
						}
						else if (CurrentMethod == Method.CheckHDR)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd27 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									if ((baseCmd27.CmdType == CommandType.FreeSyncStatus || baseCmd27.CmdType == CommandType.RefreshRateHz) && baseCmd27.DelayTime > 0)
									{
										Thread.Sleep(baseCmd27.DelayTime);
									}
									monitorUnit.GetMonitorStatus(baseCmd27.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									Console.WriteLine("Get cmd : " + baseCmd27.CmdType.ToString() + " Value : " + GettingValue);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd27.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							if (this.OnCheckHDRStatus != null)
							{
								this.OnCheckHDRStatus(GetCMDValue);
							}
						}
						else if (CurrentMethod == Method.GetPanelName)
						{
							string empty = string.Empty;
							empty = monitorUnit.GetPanelName(monitorIndex);
							if (this.OnGetMonitorPanelName != null)
							{
								this.OnGetMonitorPanelName(empty);
							}
						}
						else if (CurrentMethod == Method.CheckGlobalSetting)
						{
							BaseCmd[] array = cMDs.GetCMDs().ToArray();
							foreach (BaseCmd baseCmd28 in array)
							{
								if (devCoordinator.IsDllInitial())
								{
									if ((baseCmd28.CmdType == CommandType.FreeSyncStatus || baseCmd28.CmdType == CommandType.RefreshRateHz) && baseCmd28.DelayTime > 0)
									{
										Thread.Sleep(baseCmd28.DelayTime);
									}
									monitorUnit.GetMonitorStatus(baseCmd28.CmdType, monitorIndex, out GettingValue, out GettingCmdByte);
									Console.WriteLine("Get cmd : " + baseCmd28.CmdType.ToString() + " Value : " + GettingValue);
									GetCMDValue.Add(new BaseCmd
									{
										CmdType = baseCmd28.CmdType,
										CmdValue = GettingValue,
										CmdByte = GettingCmdByte
									});
								}
							}
							if (this.OnCheckGlobalStatus != null)
							{
								this.OnCheckGlobalStatus(GetCMDValue);
							}
						}
					}
					if (buff == null && Getbuff == null && profileInfo == null)
					{
						goto IL_2473;
					}
					if (CurrentMethod == Method.SetLongCommand)
					{
						if (!devCoordinator.IsDllInitial())
						{
							continue;
						}
						int value = 0;
						monitorUnit.GetMonitorStatus(CommandType.HDR, monitorIndex, out value, out var _);
						if (value == 1 && !Converter.CheckModeInHDRCanChange(profileInfo.Type, (MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
						{
							monitorUnit.GetLongCommand(monitorIndex, ref Getbuff, ref Behbuff, 500);
							if (this.OnSetLongCMD != null)
							{
								this.OnSetLongCMD(buff, Getbuff, Behbuff, value);
							}
							OnSending = false;
							continue;
						}
						monitorUnit.GetLongCommand(monitorIndex, ref Getbuff, ref Behbuff, 500);
						if (Converter.SyncDataBeforeSendLongCommand((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), profileInfo, Getbuff, Behbuff, value, out var DisabledCommand))
						{
							monitorUnit.LongCommand(monitorIndex, ref DisabledCommand, ref Getbuff, ref Behbuff);
							Thread.Sleep(5000);
						}
						monitorUnit.LongCommand(monitorIndex, ref buff, ref Getbuff, ref Behbuff);
						if (num2 > 0)
						{
							Thread.Sleep(num2);
						}
						Getbuff = Converter.GettingLongCMD();
						Behbuff = Converter.GettingBehaviorLongCMD();
						monitorUnit.GetLongCommand(monitorIndex, ref Getbuff, ref Behbuff, 500);
						if (this.OnSetLongCMD != null)
						{
							this.OnSetLongCMD(buff, Getbuff, Behbuff, 0);
						}
						goto IL_2473;
					}
					if (CurrentMethod == Method.SetLongCommandByOtherDeviceInAIMenu)
					{
						if (devCoordinator.IsDllInitial())
						{
							int value2 = 0;
							monitorUnit.GetMonitorStatus(CommandType.HDR, monitorIndex, out value2, out var _);
							monitorUnit.GetLongCommand(monitorIndex, ref Getbuff, ref Behbuff, 500);
							if (Converter.AIMenuSyncDataBeforeSendLongCommandByOtherDevice((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), profileInfo, Getbuff, Behbuff, value2, out var DisabledCommand2))
							{
								monitorUnit.LongCommand(monitorIndex, ref DisabledCommand2, ref Getbuff, ref Behbuff);
								Thread.Sleep(5000);
							}
							buff = Converter.SettingLongCommand(profileInfo, (MonitorFactory.ModelType)devCoordinator.GetCurrentModel());
							monitorUnit.LongCommand(monitorIndex, ref buff, ref Getbuff, ref Behbuff);
							if (num2 > 0)
							{
								Thread.Sleep(num2);
							}
							Getbuff = Converter.GettingLongCMD();
							Behbuff = Converter.GettingBehaviorLongCMD();
							monitorUnit.GetLongCommand(monitorIndex, ref Getbuff, ref Behbuff, 500);
							if (this.OnSetLongCMD != null)
							{
								this.OnSetLongCMD(buff, Getbuff, Behbuff, 0);
							}
							profileInfo = null;
							goto IL_2473;
						}
						continue;
					}
					if (CurrentMethod == Method.AIMenuSetLongCommand)
					{
						if (devCoordinator.IsDllInitial())
						{
							int value3 = 0;
							monitorUnit.GetMonitorStatus(CommandType.HDR, monitorIndex, out value3, out var _);
							monitorUnit.GetLongCommand(monitorIndex, ref Getbuff, ref Behbuff, 500);
							if (Converter.AIMenuSyncDataBeforeSendLongCommand((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), profileInfo, Getbuff, Behbuff, value3, out var DisabledCommand3))
							{
								monitorUnit.LongCommand(monitorIndex, ref DisabledCommand3, ref Getbuff, ref Behbuff);
								Thread.Sleep(5000);
							}
							buff = Converter.SettingLongCommand(profileInfo, (MonitorFactory.ModelType)devCoordinator.GetCurrentModel());
							monitorUnit.LongCommand(monitorIndex, ref buff, ref Getbuff, ref Behbuff);
							Thread.Sleep(5000);
							if (this.OnSetLongCMD != null)
							{
								this.OnSetLongCMD(null, null, null, value3);
							}
							profileInfo = null;
							goto IL_2473;
						}
						continue;
					}
					if (CurrentMethod != Method.InitGetLongCommand)
					{
						goto IL_2473;
					}
					if (!devCoordinator.IsDllInitial())
					{
						continue;
					}
					int value4 = 0;
					monitorUnit.GetMonitorStatus(CommandType.HDR, monitorIndex, out value4, out var _);
					monitorUnit.GetLongCommand(monitorIndex, ref Getbuff, ref Behbuff, 500);
					if (this.OnInitGetLongCMD != null)
					{
						this.OnInitGetLongCMD(Getbuff, Behbuff, value4);
					}
					goto IL_2473;
					IL_2473:
					OnSending = false;
					LogHelper.ConsoleLog("CMDEx End");
				}
				catch (Exception ex)
				{
					LogHelper.ConsoleLog("CMDEx thread inside Exception:" + ex.Message);
				}
			}
		}
		catch (AccessViolationException ex2)
		{
			LogHelper.ConsoleLog("CMDEx AccessViolationException:" + ex2.Message);
		}
		catch (Exception ex3)
		{
			OnSending = false;
			LogHelper.ConsoleLog("CMDEx Exception:" + ex3.Message);
			Console.WriteLine("CMDExecutor Error:" + ex3.Message + " " + ex3.StackTrace);
		}
	}

	private void ClearCurrentLongCMD()
	{
		lock (LockObj)
		{
			curLongCMD = null;
			curGetLongCMD = null;
			curGetBehaviorLongCMD = null;
			curProfileInfo = null;
			MonitorIndex = 0;
		}
	}

	private void ClearCurrentSetting()
	{
		lock (LockObj)
		{
			curCMDs = null;
			MonitorIndex = 0;
			GetCMDValue.Clear();
			currentOneKeyValue = 0;
		}
	}

	private void ClearCurrentRemoteSetting()
	{
		lock (remoteLock)
		{
			RemoteCMDs = null;
			MonitorIndex = 0;
			GetRemoteCMDValue.Clear();
		}
	}

	private void ClearMacrokeySetting()
	{
		lock (LockObj)
		{
			curCMDs = null;
			MonitorIndex = 0;
			curMacrokey = MicroKeyUnit.FuncActive.Foreground;
			curHotkey = HotkeyUnit.HotkeyFunction.NULL;
			GetCMDValue.Clear();
			currentOneKeyValue = 0;
		}
	}

	private void ClearHotkeySetting()
	{
		lock (LockObj)
		{
			curCMDs = null;
			MonitorIndex = 0;
			curHotkey = HotkeyUnit.HotkeyFunction.NULL;
			GetCMDValue.Clear();
			currentOneKeyValue = 0;
		}
	}

	private void ClearSettingCMD()
	{
		lock (LockObj)
		{
			curCMDs = null;
			MonitorIndex = 0;
			curSettingCMD = null;
			GetCMDValue.Clear();
			currentOneKeyValue = 0;
		}
	}

	private void OnMacrokeySettingChanged(CMDs cmds, MicroKeyUnit.FuncActive macrokey, int value, int index)
	{
		lock (LockObj)
		{
			try
			{
				curCMDs = cmds;
				MonitorIndex = index;
				curMacrokey = macrokey;
				currentOneKeyValue = value;
				if (CurrentState == State.Running)
				{
					NotifyController();
				}
			}
			catch
			{
			}
		}
	}

	private void OnHotkeySettingChanged(CMDs cmds, HotkeyUnit.HotkeyFunction hotkey, int index)
	{
		lock (LockObj)
		{
			try
			{
				curCMDs = cmds;
				MonitorIndex = index;
				curHotkey = hotkey;
				if (CurrentState == State.Running)
				{
					NotifyController();
				}
			}
			catch
			{
			}
		}
	}

	private void OnSettingCMDChanged(CMDs cmds, BaseCmd cmd, int index)
	{
		lock (LockObj)
		{
			try
			{
				curCMDs = cmds;
				MonitorIndex = index;
				curSettingCMD = cmd;
				if (CurrentState == State.Running)
				{
					NotifyController();
				}
			}
			catch
			{
			}
		}
	}

	private void OnSettingChanged(CMDs cmds, int index)
	{
		lock (LockObj)
		{
			try
			{
				curCMDs = cmds;
				MonitorIndex = index;
				if (CurrentState == State.Running)
				{
					NotifyController();
				}
			}
			catch
			{
			}
		}
	}

	private void OnRemoteSettingChanged(CMDs cmds, int index)
	{
		lock (remoteLock)
		{
			try
			{
				RemoteCMDs = cmds;
				MonitorIndex = index;
				if (CurrentState == State.Running)
				{
					NotifyController();
				}
			}
			catch
			{
			}
		}
	}

	private void OnCheckingAIMenu(CMDs cmds, int index, string appName)
	{
		lock (LockObj)
		{
			try
			{
				curCMDs = cmds;
				MonitorIndex = index;
				detectdApp = appName;
				if (CurrentState == State.Running)
				{
					NotifyController();
				}
			}
			catch
			{
			}
		}
	}

	private void OnAIMenuSettingChanged(CMDs cmds, int index)
	{
		lock (LockObj)
		{
			try
			{
				curCMDs = cmds;
				MonitorIndex = index;
				if (CurrentState == State.Running)
				{
					NotifyController();
				}
			}
			catch
			{
			}
		}
	}

	private void OnHPSettingChanged(CMDs cmds)
	{
		lock (HighPriorityObj)
		{
			try
			{
				HighPriorityCMDS = cmds;
				HighPriorityEnabled = true;
				if (CurrentState == State.Running)
				{
					NotifyController();
				}
			}
			catch
			{
			}
		}
	}

	private void ClearHPSetting()
	{
		lock (HighPriorityObj)
		{
			try
			{
				HighPriorityCMDS = null;
				HighPriorityEnabled = false;
			}
			catch
			{
			}
		}
	}

	private void NotifyController()
	{
		try
		{
			mResetEvent.Set();
		}
		catch (ObjectDisposedException)
		{
		}
		catch
		{
		}
	}

	private void OnRemoteGettingChange(CMDs cmds, int index)
	{
		lock (LockObj)
		{
			try
			{
				RemoteCMDs = cmds;
				MonitorIndex = index;
				if (CurrentState == State.Running)
				{
					NotifyController();
				}
			}
			catch
			{
			}
		}
	}

	private void OnOSDFunctionGettingChange(CMDs cmds, int index, int cmdValue)
	{
		lock (LockObj)
		{
			try
			{
				curCMDs = cmds;
				MonitorIndex = index;
				currentOSDFunctionValue = cmdValue;
				if (CurrentState == State.Running)
				{
					NotifyController();
				}
			}
			catch
			{
			}
		}
	}

	private void OnGettingChange(CMDs cmds, int index)
	{
		lock (LockObj)
		{
			try
			{
				curCMDs = cmds;
				MonitorIndex = index;
				if (CurrentState == State.Running)
				{
					NotifyController();
				}
			}
			catch
			{
			}
		}
	}

	private void ChangeRemoteMethodStatus(Method method)
	{
		lock (remoteMethodLock)
		{
			CurrentRemoteMethod = method;
		}
	}

	private void ChangeMethodStatus(Method method)
	{
		lock (LockMethodObj)
		{
			CurrentMethod = method;
		}
	}

	private void ChangeOneKeyMethodStatus(Method method, int setValue)
	{
		lock (OneKeyLock)
		{
			CurrentMethod = method;
			currentOneKeyValue = setValue;
		}
	}

	private void ChangeMultiOneKeyValueMethodStatus(Method method, List<int> setValue)
	{
		lock (OneKeyLock)
		{
			CurrentMethod = method;
			currentOneKeyValues = setValue;
		}
	}

	private void ClearMethodStatus()
	{
		lock (LockMethodObj)
		{
			CurrentMethod = Method.None;
		}
	}

	private void StartThread()
	{
		IsTrdRunning = true;
		if (TrdController == null)
		{
			mResetEvent = new AutoResetEvent(initialState: false);
			TrdController = new Thread(Run);
			TrdController.IsBackground = true;
			TrdController.Start();
			LogHelper.ConsoleLog("Create CMDEx thread");
		}
	}

	private void CloseThread()
	{
		IsTrdRunning = false;
		if (TrdController != null && TrdController.IsAlive)
		{
			try
			{
				TrdController.Abort();
			}
			catch
			{
			}
			finally
			{
				TrdController = null;
			}
		}
		LogHelper.ConsoleLog("Close CMDEx thread");
	}

	public void SetLongCMDChangeByOtherDeviceInAIMenu(ProfileInfo p, int index, int delayTime)
	{
		ChangeMethodStatus(Method.SetLongCommandByOtherDeviceInAIMenu);
		OnLongCMDChanged(p, index, delayTime);
	}

	public void SetLongCMDChange(ProfileInfo p, int index, int delayTime)
	{
		ChangeMethodStatus(Method.SetLongCommand);
		OnLongCMDChanged(p, index, delayTime);
	}

	public void AIMenuSetLongCMDChange(ProfileInfo p, int index)
	{
		ChangeMethodStatus(Method.AIMenuSetLongCommand);
		OnLongCMDChanged(p, index, 0);
	}

	public void InitGetLongCMDChange(byte[] GetReturnBuff, byte[] GetBehaviorBuff, int index)
	{
		ChangeMethodStatus(Method.InitGetLongCommand);
		OnLongCMDChanged(null, GetReturnBuff, GetBehaviorBuff, index);
	}

	private void OnLongCMDChanged(ProfileInfo p, int index, int delayTime)
	{
		lock (LockObj)
		{
			try
			{
				curProfileInfo = p;
				curLongCMD = Converter.SettingLongCommand(p, (MonitorFactory.ModelType)devCoordinator.GetCurrentModel());
				curGetLongCMD = Converter.GettingLongCMD();
				curGetBehaviorLongCMD = Converter.GettingBehaviorLongCMD();
				curDelayTimeForLongCMD = delayTime;
				MonitorIndex = index;
				if (CurrentState == State.Running)
				{
					NotifyController();
				}
			}
			catch
			{
			}
		}
	}

	private void OnLongCMDChanged(byte[] buff, byte[] Getbuff, byte[] Behbuff, int index)
	{
		lock (LockObj)
		{
			try
			{
				curLongCMD = buff;
				curGetLongCMD = Getbuff;
				curGetBehaviorLongCMD = Behbuff;
				MonitorIndex = index;
				if (CurrentState == State.Running)
				{
					NotifyController();
				}
			}
			catch
			{
			}
		}
	}
}
