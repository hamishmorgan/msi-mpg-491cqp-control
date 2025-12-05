using System;
using System.Collections.Generic;
using System.Threading;
using GamingMonitor.Features.OneKey;
using GamingMonitor.Helper;
using GamingMonitor.Interface;
using GamingMonitor.Monitor.FunctionKey;
using GamingMonitor.MutilLanguage;
using GamingMonitor.UAC;
using MonitorControlLibrary;

namespace GamingMonitor;

public class MicroKeyUnit
{
	public delegate void dlg_EditKeyFunction(FuncActive func);

	public delegate void dlg_ChangeControlMonitor(int index);

	public enum MonitorState
	{
		Different,
		Same
	}

	public enum FunctionType
	{
		ShowWindow,
		SplitAction,
		OSDFunction,
		ProfileFunction
	}

	public enum FuncActive
	{
		Foreground,
		SwitchSplitWindow,
		SplitAction,
		Profile,
		ProfileSwitch,
		NightVision,
		Crosshair,
		Brightness,
		PIP,
		PBP,
		InputSource,
		AmbientLight,
		SmartProfile,
		RefreshRate,
		SmartCrosshair,
		SoundTune,
		AutoBrightnessControl,
		AmbientRGBLight,
		KVM,
		OptixScope,
		OptixScopeRatio,
		OptixScopeSize,
		AICrosshair
	}

	private List<IMicroKey> InterfaceList = new List<IMicroKey>();

	private static MicroKeyUnit instance;

	private Dictionary<MonitorFactory.ModelType, MicroKeyData> FunctionDictionary = new Dictionary<MonitorFactory.ModelType, MicroKeyData>
	{
		{
			MonitorFactory.ModelType.MPG341CQR,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG271R,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG271V,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG272C,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG272CR,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG341CQRV,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG272,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG272QR,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG272QP,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG272R,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG272CQR,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG271QR,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG272CRX,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG301CR,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG273,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG273R,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG274,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG274R,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG274QRF,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG343CQR,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG272CQP,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG301CR3,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG274R2,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG2742,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG273R2,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG2732,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG301RF,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG323CQR,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG273CQR,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG341QR,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG324CP,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG321QRF_QD,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG321QR,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG274CP,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG321UR_QD,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG281URV,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG281URF,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG273CQRX_QD,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG274QRX,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG273CQR_QD,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG401QR,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG321QR_QD,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MEG342C_QD_OLED,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG325CQRF_QD,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG275CQRF_QD,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG323UPF,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG325CQRXF,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG275CQRXF,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG341CQP_QD_OLED,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG491CQP_QD_OLED,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MAG322UPF,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG271QRX_QD_OLED,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG321URX_QD_OLED,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG341CQPX_QD_OLED,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG321CURX_QD_OLED,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG491CQPX_QD_OLED,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG321URXW_QD_OLED,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG322URX_QD_OLED,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG272URX_QD_OLED,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		},
		{
			MonitorFactory.ModelType.MPG271QR_QD_OLED_X50,
			new MicroKeyData
			{
				KeyAct = FuncActive.Foreground
			}
		}
	};

	private Thread TrdKey;

	private ManualResetEvent OnStartResetEvent;

	private AutoResetEvent ReceiveResetEvent;

	private bool isRunning;

	private object keyLock = new object();

	private int CurIndex = -1;

	private DeviceCoordinator devCoordinator;

	private UACUtility uacUtility;

	private bool OnRefreshRateChecking;

	public event dlg_EditKeyFunction OnEditKeyFunction;

	public event dlg_ChangeControlMonitor OnChangeControlMonitor;

	public event EventHandler onMicroKeyPressed;

	public void SetRefreshRateChecking(bool enable)
	{
		OnRefreshRateChecking = enable;
	}

	public bool GetRefreshRateCheckingStatus()
	{
		return OnRefreshRateChecking;
	}

	public FunctionType FuncActiveConvertType(FuncActive act)
	{
		switch (act)
		{
		case FuncActive.SplitAction:
			return FunctionType.SplitAction;
		case FuncActive.Profile:
		case FuncActive.ProfileSwitch:
		case FuncActive.NightVision:
		case FuncActive.Crosshair:
		case FuncActive.Brightness:
		case FuncActive.InputSource:
		case FuncActive.AmbientLight:
		case FuncActive.SmartCrosshair:
		case FuncActive.AICrosshair:
			return FunctionType.OSDFunction;
		case FuncActive.PIP:
		case FuncActive.PBP:
		case FuncActive.SoundTune:
		case FuncActive.AutoBrightnessControl:
		case FuncActive.AmbientRGBLight:
		case FuncActive.KVM:
		case FuncActive.OptixScope:
		case FuncActive.OptixScopeRatio:
		case FuncActive.OptixScopeSize:
			return FunctionType.ProfileFunction;
		default:
			return FunctionType.ShowWindow;
		}
	}

	public MicroKeyUnit()
	{
		devCoordinator = DeviceCoordinator.GetInstance();
		uacUtility = UACUtility.GetInstance();
	}

	public void LoadMicrokeySetting()
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
		if (FunctionDictionary.ContainsKey(currentModel))
		{
			string keyValue = string.Empty;
			RegistryUnit.TryGetKeyValue(RegistryUnit.MicroKeyPath + "\\" + currentModel, "SelectedFunction", out keyValue);
			FuncActive keyAct = FuncActive.Foreground;
			try
			{
				keyAct = (FuncActive)Convert.ToInt32(keyValue);
			}
			catch
			{
			}
			FunctionDictionary[currentModel].KeyAct = keyAct;
			RegistryUnit.TryGetKeyValue(RegistryUnit.MicroKeyPath + "\\" + currentModel, keyAct.ToString(), out keyValue);
			try
			{
				FunctionDictionary[currentModel].KeyActValue = keyValue;
			}
			catch
			{
				FunctionDictionary[currentModel].KeyActValue = string.Empty;
			}
			RegistryUnit.TryGetKeyValue(RegistryUnit.MicroKeyPath + "\\" + currentModel, keyAct.ToString() + "_sub", out keyValue);
			try
			{
				FunctionDictionary[currentModel].KeyActSubValue = keyValue;
			}
			catch
			{
				FunctionDictionary[currentModel].KeyActSubValue = string.Empty;
			}
		}
	}

	public FuncActive GetModelMicroKeyFun()
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
		if (FunctionDictionary.ContainsKey(currentModel))
		{
			return FunctionDictionary[currentModel].KeyAct;
		}
		return FuncActive.Foreground;
	}

	public string GetMicroKeySubValue()
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
		string keyValue = string.Empty;
		RegistryUnit.TryGetKeyValue(RegistryUnit.MicroKeyPath + "\\" + currentModel, "SelectedFunction", out keyValue);
		FuncActive funcActive = FuncActive.Foreground;
		try
		{
			funcActive = (FuncActive)Convert.ToInt32(keyValue);
		}
		catch
		{
		}
		RegistryUnit.TryGetKeyValue(RegistryUnit.MicroKeyPath + "\\" + currentModel, funcActive.ToString(), out keyValue);
		if (FunctionDictionary.ContainsKey(currentModel))
		{
			try
			{
				FunctionDictionary[currentModel].KeyActValue = keyValue;
			}
			catch
			{
				FunctionDictionary[currentModel].KeyActValue = string.Empty;
			}
		}
		return keyValue;
	}

	public string GetMicroKeySecondValue()
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
		string keyValue = string.Empty;
		RegistryUnit.TryGetKeyValue(RegistryUnit.MicroKeyPath + "\\" + currentModel, "SelectedFunction", out keyValue);
		FuncActive funcActive = FuncActive.Foreground;
		try
		{
			funcActive = (FuncActive)Convert.ToInt32(keyValue);
		}
		catch
		{
		}
		RegistryUnit.TryGetKeyValue(RegistryUnit.MicroKeyPath + "\\" + currentModel, funcActive.ToString() + "_sub", out keyValue);
		if (FunctionDictionary.ContainsKey(currentModel))
		{
			try
			{
				FunctionDictionary[currentModel].KeyActSubValue = keyValue;
			}
			catch
			{
				FunctionDictionary[currentModel].KeyActSubValue = string.Empty;
			}
		}
		return keyValue;
	}

	public string GetMicroKeyThirdValue()
	{
		MonitorFactory.ModelType currentModel = (MonitorFactory.ModelType)devCoordinator.GetCurrentModel();
		string keyValue = string.Empty;
		RegistryUnit.TryGetKeyValue(RegistryUnit.MicroKeyPath + "\\" + currentModel, "SelectedFunction", out keyValue);
		FuncActive funcActive = FuncActive.Foreground;
		try
		{
			funcActive = (FuncActive)Convert.ToInt32(keyValue);
		}
		catch
		{
		}
		RegistryUnit.TryGetKeyValue(RegistryUnit.MicroKeyPath + "\\" + currentModel, funcActive.ToString() + "_third", out keyValue);
		if (FunctionDictionary.ContainsKey(currentModel))
		{
			try
			{
				FunctionDictionary[currentModel].KeyActThirdValue = keyValue;
			}
			catch
			{
				FunctionDictionary[currentModel].KeyActThirdValue = string.Empty;
			}
		}
		return keyValue;
	}

	public void ChangeOneKeyFunction(MonitorFactory.ModelType model, FuncActive name)
	{
		if (FunctionDictionary.ContainsKey(model))
		{
			FunctionDictionary[model].KeyAct = name;
			string subKeyName = RegistryUnit.MicroKeyPath + "\\" + model;
			int keyAct = (int)FunctionDictionary[model].KeyAct;
			RegistryUnit.SetKeyValue(subKeyName, "SelectedFunction", keyAct.ToString());
		}
	}

	public void ChangeOneKeyFunValue(MonitorFactory.ModelType model, string value)
	{
		if (FunctionDictionary.ContainsKey(model))
		{
			FunctionDictionary[model].KeyActValue = value;
			RegistryUnit.SetKeyValue(RegistryUnit.MicroKeyPath + "\\" + model, FunctionDictionary[model].KeyAct.ToString(), FunctionDictionary[model].KeyActValue.ToString());
		}
	}

	public void ChangeOneKeyFunSubValue(MonitorFactory.ModelType model, string value)
	{
		if (FunctionDictionary.ContainsKey(model))
		{
			FunctionDictionary[model].KeyActSubValue = value;
			string value2 = FunctionDictionary[model].KeyActSubValue.ToString();
			RegistryUnit.SetKeyValue(RegistryUnit.MicroKeyPath + "\\" + model, FunctionDictionary[model].KeyAct.ToString() + "_sub", value2);
		}
	}

	public void ChangeOneKeyFunThirdValue(MonitorFactory.ModelType model, string value)
	{
		if (FunctionDictionary.ContainsKey(model))
		{
			FunctionDictionary[model].KeyActThirdValue = value;
			string value2 = FunctionDictionary[model].KeyActThirdValue.ToString();
			RegistryUnit.SetKeyValue(RegistryUnit.MicroKeyPath + "\\" + model, FunctionDictionary[model].KeyAct.ToString() + "_third", value2);
		}
	}

	public bool CheckKeyFunctionBelowFaceRec()
	{
		if (AppSetting.OnStartIndex > -1 && GetModelMicroKeyFun() == FuncActive.Foreground)
		{
			return true;
		}
		return false;
	}

	public List<OneKeyFuncInfo> GetFunctionKetList(int UARTversion)
	{
		List<OneKeyFuncInfo> list = new List<OneKeyFuncInfo>();
		foreach (FuncActive function in ModelFactory.GetModelFunctionList((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()).GetFunctionList(UARTversion))
		{
			switch (function)
			{
			case FuncActive.SmartProfile:
				if (!RegistryUnit.GetFaceGDPRChecked())
				{
					list.Add(new OneKeyFuncInfo
					{
						FuncName = ConvertActToName(function),
						FuncID = (int)function,
						Enabled = false
					});
				}
				else
				{
					list.Add(new OneKeyFuncInfo
					{
						FuncName = ConvertActToName(function),
						FuncID = (int)function,
						Enabled = true
					});
				}
				break;
			case FuncActive.SwitchSplitWindow:
			case FuncActive.SplitAction:
				if (uacUtility.GetCurrentFuncStatus() == UACUtility.AppFunction.Incomplete)
				{
					list.Add(new OneKeyFuncInfo
					{
						FuncName = ConvertActToName(function),
						FuncID = (int)function,
						EnableWithAdmin = false
					});
				}
				else
				{
					list.Add(new OneKeyFuncInfo
					{
						FuncName = ConvertActToName(function),
						FuncID = (int)function
					});
				}
				break;
			default:
				list.Add(new OneKeyFuncInfo
				{
					FuncName = ConvertActToName(function),
					FuncID = (int)function
				});
				break;
			}
		}
		return list;
	}

	public List<string> GetKeySubValueList(MonitorFactory.ModelType model)
	{
		try
		{
			foreach (IMicroKey @interface in InterfaceList)
			{
				if (@interface.GetMicroKeyType() == FuncActiveConvertType(FunctionDictionary[model].KeyAct))
				{
					return @interface.GetKeySubValues(FunctionDictionary[model].KeyAct);
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public List<string> GetKeySubValueList(FuncActive act)
	{
		foreach (IMicroKey @interface in InterfaceList)
		{
			if (@interface.GetMicroKeyType() == FuncActiveConvertType(act))
			{
				return @interface.GetKeySubValues(act);
			}
		}
		return null;
	}

	public void Start()
	{
		isRunning = true;
		ReceiveResetEvent = new AutoResetEvent(initialState: false);
		TrdKey = new Thread(Run);
		TrdKey.IsBackground = true;
		TrdKey.Start();
	}

	public void Stop()
	{
		if (TrdKey == null || !TrdKey.IsAlive)
		{
			return;
		}
		try
		{
			TrdKey.Abort();
		}
		catch
		{
		}
		finally
		{
			TrdKey = null;
		}
	}

	public static MicroKeyUnit GetInstance()
	{
		if (instance == null)
		{
			instance = new MicroKeyUnit();
		}
		return instance;
	}

	public void ReceiveKey(MonitorFactory.ModelType model)
	{
		FuncActive funcActive = FunctionDictionary[model].KeyAct;
		if (FunctionDictionary[model].KeyAct == FuncActive.SplitAction && UACUtility.GetInstance().GetCurrentFuncStatus() == UACUtility.AppFunction.Incomplete)
		{
			funcActive = FuncActive.SwitchSplitWindow;
		}
		foreach (IMicroKey @interface in InterfaceList)
		{
			if (@interface.GetMicroKeyType() != FuncActiveConvertType(funcActive))
			{
				continue;
			}
			int value = 0;
			List<string> keySubValueList = GetKeySubValueList(model);
			if (keySubValueList != null)
			{
				switch (funcActive)
				{
				case FuncActive.Crosshair:
					value = Convert.ToInt32(FunctionDictionary[model].KeyActValue);
					@interface.onMicroKeyPressed(funcActive, value);
					break;
				case FuncActive.SmartCrosshair:
					if (string.IsNullOrEmpty(FunctionDictionary[model].KeyActValue))
					{
						FunctionDictionary[model].KeyActValue = "1";
					}
					if (string.IsNullOrEmpty(FunctionDictionary[model].KeyActSubValue))
					{
						FunctionDictionary[model].KeyActSubValue = "2";
					}
					@interface.onMultiKeyValueFunctionAct(funcActive, new List<int>
					{
						Convert.ToInt32(FunctionDictionary[model].KeyActValue),
						Convert.ToInt32(FunctionDictionary[model].KeyActSubValue)
					});
					break;
				case FuncActive.AICrosshair:
					if (string.IsNullOrEmpty(FunctionDictionary[model].KeyActValue))
					{
						FunctionDictionary[model].KeyActValue = "1";
					}
					if (string.IsNullOrEmpty(FunctionDictionary[model].KeyActSubValue))
					{
						FunctionDictionary[model].KeyActSubValue = "2";
					}
					if (string.IsNullOrEmpty(FunctionDictionary[model].KeyActThirdValue))
					{
						FunctionDictionary[model].KeyActThirdValue = "2";
					}
					@interface.onMultiKeyValueFunctionAct(funcActive, new List<int>
					{
						Convert.ToInt32(FunctionDictionary[model].KeyActValue),
						Convert.ToInt32(FunctionDictionary[model].KeyActSubValue),
						Convert.ToInt32(FunctionDictionary[model].KeyActThirdValue)
					});
					break;
				case FuncActive.OptixScope:
					if (string.IsNullOrEmpty(FunctionDictionary[model].KeyActValue))
					{
						FunctionDictionary[model].KeyActValue = "0";
					}
					if (string.IsNullOrEmpty(FunctionDictionary[model].KeyActSubValue))
					{
						FunctionDictionary[model].KeyActSubValue = "0";
					}
					@interface.onMultiKeyValueFunctionAct(funcActive, new List<int>
					{
						Convert.ToInt32(FunctionDictionary[model].KeyActValue),
						Convert.ToInt32(FunctionDictionary[model].KeyActSubValue)
					});
					break;
				default:
					value = keySubValueList.FindIndex((string n) => n.Equals(FunctionDictionary[model].KeyActValue));
					@interface.onMicroKeyPressed(funcActive, value);
					break;
				}
			}
			else
			{
				@interface.onMicroKeyPressed(funcActive, value);
			}
			break;
		}
	}

	public void ReceiveKey(FuncActive act, string name)
	{
		int value = 0;
		if (!string.IsNullOrEmpty(name))
		{
			value = GetKeySubValueList(act).FindIndex((string n) => n == name);
		}
		foreach (IMicroKey @interface in InterfaceList)
		{
			if (@interface.GetMicroKeyType() == FuncActiveConvertType(act))
			{
				@interface.onMicroKeyPressed(act, value);
				break;
			}
		}
	}

	public void ReceiveKey(FuncActive act, int value)
	{
		foreach (IMicroKey @interface in InterfaceList)
		{
			if (@interface.GetMicroKeyType() == FuncActiveConvertType(act))
			{
				@interface.onMicroKeyPressed(act, value);
				break;
			}
		}
	}

	public void AddKeyFunction(IMicroKey _object)
	{
		if (!InterfaceList.Contains(_object))
		{
			InterfaceList.Add(_object);
		}
	}

	public void RemoveKeyFunction(IMicroKey _object)
	{
		foreach (IMicroKey @interface in InterfaceList)
		{
			if (@interface.GetMicroKeyType() == _object.GetMicroKeyType())
			{
				InterfaceList.Remove(@interface);
				break;
			}
		}
	}

	public void SwitchToFunctionPage(FuncActive func)
	{
		if (this.OnEditKeyFunction != null)
		{
			this.OnEditKeyFunction(func);
		}
	}

	public void ChangeOnStartStatus()
	{
	}

	public void ChangeStatus(int selectedIndex)
	{
		lock (keyLock)
		{
			CurIndex = selectedIndex;
			if (selectedIndex != devCoordinator.GetRealDeviceIndex())
			{
				if (this.OnChangeControlMonitor != null)
				{
					this.OnChangeControlMonitor(selectedIndex);
				}
			}
			else
			{
				ReceiveResetEvent.Set();
			}
		}
	}

	public void ClearStatus()
	{
		lock (keyLock)
		{
			CurIndex = -1;
		}
	}

	public void Dispose()
	{
		isRunning = false;
		Stop();
		ReceiveResetEvent.Dispose();
	}

	public string ConvertActToName(FuncActive active)
	{
		return active switch
		{
			FuncActive.Foreground => LanguageProvider.FindString(LanguageProvider.ResourceType.Launchapp), 
			FuncActive.SwitchSplitWindow => LanguageProvider.FindString(LanguageProvider.ResourceType.SplitWindow), 
			FuncActive.SplitAction => LanguageProvider.FindString(LanguageProvider.ResourceType.SplitWindowAction), 
			FuncActive.Profile => LanguageProvider.FindString(LanguageProvider.ResourceType.SwitchProfile), 
			FuncActive.ProfileSwitch => LanguageProvider.FindString(LanguageProvider.ResourceType.AutoSwitchProfile), 
			FuncActive.NightVision => LanguageProvider.FindString(LanguageProvider.ResourceType.SwitchNightVision), 
			FuncActive.Crosshair => LanguageProvider.FindString(LanguageProvider.ResourceType.SwitchScreenAssistance), 
			FuncActive.Brightness => "Brightness", 
			FuncActive.PIP => LanguageProvider.FindString(LanguageProvider.ResourceType.PIPONOFF), 
			FuncActive.PBP => LanguageProvider.FindString(LanguageProvider.ResourceType.PBPONOFF), 
			FuncActive.InputSource => LanguageProvider.FindString(LanguageProvider.ResourceType.SwitchInputSource), 
			FuncActive.AmbientLight => "Smart Brightness", 
			FuncActive.SmartProfile => "Smart Profile", 
			FuncActive.SmartCrosshair => LanguageProvider.FindString(LanguageProvider.ResourceType.SmartCrosshairSwitch), 
			FuncActive.AmbientRGBLight => LanguageProvider.FindString(LanguageProvider.ResourceType.AmbientRGBLightSwitch), 
			FuncActive.SoundTune => LanguageProvider.FindString(LanguageProvider.ResourceType.SoundTuneSwitch), 
			FuncActive.AutoBrightnessControl => LanguageProvider.FindString(LanguageProvider.ResourceType.AutoBrightnessControl), 
			FuncActive.KVM => LanguageProvider.FindString(LanguageProvider.ResourceType.KVM), 
			FuncActive.OptixScope => LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScopeOnOff), 
			FuncActive.OptixScopeRatio => LanguageProvider.FindString(LanguageProvider.ResourceType.ScopeRatio), 
			FuncActive.OptixScopeSize => LanguageProvider.FindString(LanguageProvider.ResourceType.ScopeSize), 
			FuncActive.AICrosshair => LanguageProvider.FindString(LanguageProvider.ResourceType.AICrosshair), 
			_ => "", 
		};
	}

	private void Run()
	{
		while (isRunning)
		{
			try
			{
				ReceiveResetEvent.WaitOne();
				int curIndex = CurIndex;
				if (devCoordinator.CheckSelectedIndexIsSupport(curIndex))
				{
					MonitorFactory.ModelType selectedModel = (MonitorFactory.ModelType)devCoordinator.GetSelectedModel(curIndex);
					Console.WriteLine("Receive Key Pressd");
					ReceiveKey(selectedModel);
				}
				ClearStatus();
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
		}
	}
}
