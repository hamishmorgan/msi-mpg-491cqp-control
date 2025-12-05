using System.Collections.Generic;
using System.ComponentModel;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile.Info;

public class GamingSetting : INotifyPropertyChanged
{
	private BaseCmd aiCrosshairColor = new BaseCmd
	{
		CmdType = CommandType.AICrosshairColor,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aiCrosshairSwitch = new BaseCmd
	{
		CmdType = CommandType.AICrosshairSwitch,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aiCrosshairColorR = new BaseCmd
	{
		CmdType = CommandType.AICrosshairColorR,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aiCrosshairColorG = new BaseCmd
	{
		CmdType = CommandType.AICrosshairColorG,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aiCrosshairColorB = new BaseCmd
	{
		CmdType = CommandType.AICrosshairColorB,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aiCrosshairIconSize = new BaseCmd
	{
		CmdType = CommandType.AICrosshairIconSize,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aiCareSensor = new BaseCmd
	{
		CmdType = CommandType.AICareSensor,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aiCareSensorActiveMode = new BaseCmd
	{
		CmdType = CommandType.AICareSensorActiveMode,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aiCareSensorWoA = new BaseCmd
	{
		CmdType = CommandType.AICareSensorWoA,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd woaTimeSetting = new BaseCmd
	{
		CmdType = CommandType.WoATimeSetting,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aiCareSensorLoL = new BaseCmd
	{
		CmdType = CommandType.AICareSensorLoL,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd lolTimeSetting = new BaseCmd
	{
		CmdType = CommandType.LoLTimeSetting,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aiCareSensorAdaptiveDim = new BaseCmd
	{
		CmdType = CommandType.AICareSensorAdaptiveDim,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aiBrightness = new BaseCmd
	{
		CmdType = CommandType.AIBrightness,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aiBrightnessCustom = new BaseCmd
	{
		CmdType = CommandType.AIBrightnessCustom,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aiLightSensor = new BaseCmd
	{
		CmdType = CommandType.AILightSensor,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd kvm_Upstream = new BaseCmd
	{
		CmdType = CommandType.KVM_Upstream,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd kvm_TypeC = new BaseCmd
	{
		CmdType = CommandType.KVM_TypeC,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd dsc = new BaseCmd
	{
		CmdType = CommandType.DSC,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd ai_vision = new BaseCmd
	{
		CmdType = CommandType.AI_Vision,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd smartCrosshairColor = new BaseCmd
	{
		CmdType = CommandType.SmartCrosshairColor,
		CmdValue = 2,
		DelayTime = 200
	};

	private BaseCmd optixScope = new BaseCmd
	{
		CmdType = CommandType.OptixScope,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd optixScopeSize = new BaseCmd
	{
		CmdType = CommandType.OptixScopeSize,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd optixScopeRatio = new BaseCmd
	{
		CmdType = CommandType.OptixScopeRatio,
		CmdValue = 1,
		DelayTime = 200
	};

	private int screenAssistancePX;

	private int screenAssistancePY;

	private int alarmClockPX;

	private int alarmClockPY;

	private int refreshRatePX;

	private int refreshRatePY;

	private BaseCmd nightvision = new BaseCmd
	{
		CmdType = CommandType.Nightvision,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd crosshair = new BaseCmd
	{
		CmdType = CommandType.Crosshair,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd crosshairEnable = new BaseCmd
	{
		CmdType = CommandType.CrosshairEnable,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd blackEqualizer = new BaseCmd
	{
		CmdType = CommandType.BlackEqualizer,
		CmdValue = 9,
		DelayTime = 200
	};

	private BaseCmd responseTime = new BaseCmd
	{
		CmdType = CommandType.ResponseTime,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd motionBlurFree = new BaseCmd
	{
		CmdType = CommandType.MotionBlurFree,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd fpsCounter = new BaseCmd
	{
		CmdType = CommandType.FPSCounter,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd fpsCounterLoc = new BaseCmd
	{
		CmdType = CommandType.FPSCounterLoc,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd gameTimer = new BaseCmd
	{
		CmdType = CommandType.GameTimer,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd gameTimerSettingSelection = new BaseCmd
	{
		CmdType = CommandType.GameTimerSettingSelection,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd gameTimerSettingSelection1 = new BaseCmd
	{
		CmdType = CommandType.GameTimerSettingSelection,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd gameTimerSettingSelection2 = new BaseCmd
	{
		CmdType = CommandType.GameTimerSettingSelection,
		CmdValue = 2,
		DelayTime = 200
	};

	private BaseCmd gameTimerSettingSelection3 = new BaseCmd
	{
		CmdType = CommandType.GameTimerSettingSelection,
		CmdValue = 3,
		DelayTime = 200
	};

	private BaseCmd gameTimerSettingSelection4 = new BaseCmd
	{
		CmdType = CommandType.GameTimerSettingSelection,
		CmdValue = 4,
		DelayTime = 200
	};

	private BaseCmd gameTimerCounter1 = new BaseCmd
	{
		CmdType = CommandType.GameTimerCounter1,
		CmdValue = 1500,
		DelayTime = 200
	};

	private BaseCmd gameTimerCounter2 = new BaseCmd
	{
		CmdType = CommandType.GameTimerCounter2,
		CmdValue = 3000,
		DelayTime = 200
	};

	private BaseCmd gameTimerCounter3 = new BaseCmd
	{
		CmdType = CommandType.GameTimerCounter3,
		CmdValue = 4500,
		DelayTime = 200
	};

	private BaseCmd gameTimerCounter4 = new BaseCmd
	{
		CmdType = CommandType.GameTimerCounter4,
		CmdValue = 6000,
		DelayTime = 200
	};

	private int gameMinTime1 = 15;

	private int gameSecTime1;

	private int gameMinTime2 = 30;

	private int gameSecTime2;

	private int gameMinTime3 = 45;

	private int gameSecTime3;

	private int gameMinTime4 = 60;

	private int gameSecTime4;

	private int gameTimerSelectedIndex = 1;

	private int gameTimerEnabled;

	private BaseCmd gameTimerCounterLoc = new BaseCmd
	{
		CmdType = CommandType.GameTimerCounterLoc,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd adaptiveSync = new BaseCmd
	{
		CmdType = CommandType.AdaptiveSync,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd latencyFree = new BaseCmd
	{
		CmdType = CommandType.GameLatencyFree,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd mode = new BaseCmd
	{
		CmdType = CommandType.GamingMode,
		CmdValue = 0,
		DelayTime = 200
	};

	public BaseCmd AICrosshairColor
	{
		get
		{
			return aiCrosshairColor;
		}
		set
		{
			aiCrosshairColor = value;
			OnPropertyChanged("AICrosshairColor");
		}
	}

	public BaseCmd AICrosshairSwitch
	{
		get
		{
			return aiCrosshairSwitch;
		}
		set
		{
			aiCrosshairSwitch = value;
			OnPropertyChanged("AICrosshairSwitch");
		}
	}

	public BaseCmd AICrosshairColorR
	{
		get
		{
			return aiCrosshairColorR;
		}
		set
		{
			aiCrosshairColorR = value;
			OnPropertyChanged("AICrosshairColorR");
		}
	}

	public BaseCmd AICrosshairColorG
	{
		get
		{
			return aiCrosshairColorG;
		}
		set
		{
			aiCrosshairColorG = value;
			OnPropertyChanged("AICrosshairColorG");
		}
	}

	public BaseCmd AICrosshairColorB
	{
		get
		{
			return aiCrosshairColorB;
		}
		set
		{
			aiCrosshairColorB = value;
			OnPropertyChanged("AICrosshairColorB");
		}
	}

	public BaseCmd AICrosshairIconSize
	{
		get
		{
			return aiCrosshairIconSize;
		}
		set
		{
			aiCrosshairIconSize = value;
			OnPropertyChanged("AICrosshairIconSize");
		}
	}

	public BaseCmd AICareSensor
	{
		get
		{
			return aiCareSensor;
		}
		set
		{
			aiCareSensor = value;
			OnPropertyChanged("AICareSensor");
		}
	}

	public BaseCmd AICareSensorActiveMode
	{
		get
		{
			return aiCareSensorActiveMode;
		}
		set
		{
			aiCareSensorActiveMode = value;
			OnPropertyChanged("AICareSensorActiveMode");
		}
	}

	public BaseCmd AICareSensorWoA
	{
		get
		{
			return aiCareSensorWoA;
		}
		set
		{
			aiCareSensorWoA = value;
			OnPropertyChanged("AICareSensorWoA");
		}
	}

	public BaseCmd WOATimeSetting
	{
		get
		{
			return woaTimeSetting;
		}
		set
		{
			WOATimeSetting = value;
			OnPropertyChanged("WOATimeSetting");
		}
	}

	public BaseCmd AICareSensorLoL
	{
		get
		{
			return aiCareSensorLoL;
		}
		set
		{
			aiCareSensorLoL = value;
			OnPropertyChanged("AICareSensorLoL");
		}
	}

	public BaseCmd LOLTimeSetting
	{
		get
		{
			return lolTimeSetting;
		}
		set
		{
			lolTimeSetting = value;
			OnPropertyChanged("LOLTimeSetting");
		}
	}

	public BaseCmd AICareSensorAdaptiveDim
	{
		get
		{
			return aiCareSensorAdaptiveDim;
		}
		set
		{
			aiCareSensorAdaptiveDim = value;
		}
	}

	public BaseCmd AIBrightness
	{
		get
		{
			return aiBrightness;
		}
		set
		{
			aiBrightness = value;
			OnPropertyChanged("AIBrightness");
		}
	}

	public BaseCmd AIBrightnessCustom
	{
		get
		{
			return aiBrightnessCustom;
		}
		set
		{
			aiBrightnessCustom = value;
			OnPropertyChanged("AIBrightnessCustom");
		}
	}

	public BaseCmd AILightSensor
	{
		get
		{
			return aiLightSensor;
		}
		set
		{
			aiLightSensor = value;
			OnPropertyChanged("AILightSensor");
		}
	}

	public BaseCmd KVM_Upstream
	{
		get
		{
			return kvm_Upstream;
		}
		set
		{
			kvm_Upstream = value;
			OnPropertyChanged("KVM_Upstream");
		}
	}

	public BaseCmd KVM_TypeC
	{
		get
		{
			return kvm_TypeC;
		}
		set
		{
			kvm_TypeC = value;
			OnPropertyChanged("KVM_TypeC");
		}
	}

	public BaseCmd DSC
	{
		get
		{
			return dsc;
		}
		set
		{
			dsc = value;
			OnPropertyChanged("DSC");
		}
	}

	public BaseCmd AI_Vision
	{
		get
		{
			return ai_vision;
		}
		set
		{
			ai_vision = value;
			OnPropertyChanged("AI_Vision");
		}
	}

	public BaseCmd SmartCrosshairColor
	{
		get
		{
			return smartCrosshairColor;
		}
		set
		{
			smartCrosshairColor = value;
			OnPropertyChanged("SmartCrosshairColor");
		}
	}

	public BaseCmd OptixScope
	{
		get
		{
			return optixScope;
		}
		set
		{
			optixScope = value;
			OnPropertyChanged("OptixScope");
		}
	}

	public BaseCmd OptixScopeSize
	{
		get
		{
			return optixScopeSize;
		}
		set
		{
			optixScopeSize = value;
			OnPropertyChanged("OptixScopeSize");
		}
	}

	public BaseCmd OptixScopeRatio
	{
		get
		{
			return optixScopeRatio;
		}
		set
		{
			optixScopeRatio = value;
			OnPropertyChanged("OptixScopeRatio");
		}
	}

	public int ScreenAssistancePX
	{
		get
		{
			return screenAssistancePX;
		}
		set
		{
			screenAssistancePX = value;
			OnPropertyChanged("ScreenAssistancePX");
		}
	}

	public int ScreenAssistancePY
	{
		get
		{
			return screenAssistancePY;
		}
		set
		{
			screenAssistancePY = value;
			OnPropertyChanged("ScreenAssistancePY");
		}
	}

	public int AlarmClockPX
	{
		get
		{
			return alarmClockPX;
		}
		set
		{
			alarmClockPX = value;
			OnPropertyChanged("AlarmClockPX");
		}
	}

	public int AlarmClockPY
	{
		get
		{
			return alarmClockPY;
		}
		set
		{
			alarmClockPY = value;
			OnPropertyChanged("AlarmClockPY");
		}
	}

	public int RefreshRatePX
	{
		get
		{
			return refreshRatePX;
		}
		set
		{
			refreshRatePX = value;
			OnPropertyChanged("RefreshRatePX");
		}
	}

	public int RefreshRatePY
	{
		get
		{
			return refreshRatePY;
		}
		set
		{
			refreshRatePY = value;
			OnPropertyChanged("RefreshRatePY");
		}
	}

	public BaseCmd Nightvision
	{
		get
		{
			return nightvision;
		}
		set
		{
			nightvision = value;
			OnPropertyChanged("Nightvision");
		}
	}

	public BaseCmd Crosshair
	{
		get
		{
			return crosshair;
		}
		set
		{
			crosshair = value;
			OnPropertyChanged("Crosshair");
		}
	}

	public BaseCmd CrosshairEnable
	{
		get
		{
			return crosshairEnable;
		}
		set
		{
			crosshairEnable = value;
			OnPropertyChanged("CrosshairEnable");
		}
	}

	public BaseCmd BlackEqualizer
	{
		get
		{
			return blackEqualizer;
		}
		set
		{
			blackEqualizer = value;
			OnPropertyChanged("BlackEqualizer");
		}
	}

	public BaseCmd ResponseTime
	{
		get
		{
			return responseTime;
		}
		set
		{
			responseTime = value;
			OnPropertyChanged("ResponseTime");
		}
	}

	public BaseCmd MotionBlurFree
	{
		get
		{
			return motionBlurFree;
		}
		set
		{
			motionBlurFree = value;
			OnPropertyChanged("MotionBlurFree");
		}
	}

	public BaseCmd FPSCounter
	{
		get
		{
			return fpsCounter;
		}
		set
		{
			fpsCounter = value;
			OnPropertyChanged("FPSCounter");
		}
	}

	public BaseCmd FPSCounterLoc
	{
		get
		{
			return fpsCounterLoc;
		}
		set
		{
			fpsCounterLoc = value;
			OnPropertyChanged("FPSCounterLoc");
		}
	}

	public BaseCmd GameTimer
	{
		get
		{
			return gameTimer;
		}
		set
		{
			gameTimer = value;
			OnPropertyChanged("GameTimer");
		}
	}

	public BaseCmd GameTimerSettingSelection
	{
		get
		{
			return gameTimerSettingSelection;
		}
		set
		{
			gameTimerSettingSelection = value;
			OnPropertyChanged("GameTimerSettingSelection");
		}
	}

	public BaseCmd GameTimerSettingSelection1
	{
		get
		{
			return gameTimerSettingSelection1;
		}
		set
		{
			gameTimerSettingSelection1 = value;
			OnPropertyChanged("GameTimerSettingSelection1");
		}
	}

	public BaseCmd GameTimerSettingSelection2
	{
		get
		{
			return gameTimerSettingSelection2;
		}
		set
		{
			gameTimerSettingSelection2 = value;
			OnPropertyChanged("GameTimerSettingSelection2");
		}
	}

	public BaseCmd GameTimerSettingSelection3
	{
		get
		{
			return gameTimerSettingSelection3;
		}
		set
		{
			gameTimerSettingSelection3 = value;
			OnPropertyChanged("GameTimerSettingSelection3");
		}
	}

	public BaseCmd GameTimerSettingSelection4
	{
		get
		{
			return gameTimerSettingSelection4;
		}
		set
		{
			gameTimerSettingSelection4 = value;
			OnPropertyChanged("GameTimerSettingSelection4");
		}
	}

	public BaseCmd GameTimerCounter1
	{
		get
		{
			return gameTimerCounter1;
		}
		set
		{
			gameTimerCounter1 = value;
			OnPropertyChanged("GameTimerCounter");
		}
	}

	public BaseCmd GameTimerCounter2
	{
		get
		{
			return gameTimerCounter2;
		}
		set
		{
			gameTimerCounter2 = value;
			OnPropertyChanged("GameTimerCounter");
		}
	}

	public BaseCmd GameTimerCounter3
	{
		get
		{
			return gameTimerCounter3;
		}
		set
		{
			gameTimerCounter3 = value;
			OnPropertyChanged("GameTimerCounter");
		}
	}

	public BaseCmd GameTimerCounter4
	{
		get
		{
			return gameTimerCounter4;
		}
		set
		{
			gameTimerCounter4 = value;
			OnPropertyChanged("GameTimerCounter");
		}
	}

	public int GameMinTime1
	{
		get
		{
			return gameMinTime1;
		}
		set
		{
			gameMinTime1 = value;
			OnPropertyChanged("GameMinTime1");
		}
	}

	public int GameSecTime1
	{
		get
		{
			return gameSecTime1;
		}
		set
		{
			gameSecTime1 = value;
			OnPropertyChanged("GameSecTime1");
		}
	}

	public int GameMinTime2
	{
		get
		{
			return gameMinTime2;
		}
		set
		{
			gameMinTime2 = value;
			OnPropertyChanged("GameMinTime2");
		}
	}

	public int GameSecTime2
	{
		get
		{
			return gameSecTime2;
		}
		set
		{
			gameSecTime2 = value;
			OnPropertyChanged("GameSecTime2");
		}
	}

	public int GameMinTime3
	{
		get
		{
			return gameMinTime3;
		}
		set
		{
			gameMinTime3 = value;
			OnPropertyChanged("GameMinTime3");
		}
	}

	public int GameSecTime3
	{
		get
		{
			return gameSecTime3;
		}
		set
		{
			gameSecTime3 = value;
			OnPropertyChanged("GameSecTime3");
		}
	}

	public int GameMinTime4
	{
		get
		{
			return gameMinTime4;
		}
		set
		{
			gameMinTime4 = value;
			OnPropertyChanged("GameMinTime4");
		}
	}

	public int GameSecTime4
	{
		get
		{
			return gameSecTime4;
		}
		set
		{
			gameSecTime4 = value;
			OnPropertyChanged("GameSecTime4");
		}
	}

	public int GameTimerSelectedIndex
	{
		get
		{
			return gameTimerSelectedIndex;
		}
		set
		{
			gameTimerSelectedIndex = value;
			OnPropertyChanged("GameTimerSelectedIndex");
		}
	}

	public int GameTimerEnabled
	{
		get
		{
			return gameTimerEnabled;
		}
		set
		{
			gameTimerEnabled = value;
			OnPropertyChanged("GameTimerEnabled");
		}
	}

	public BaseCmd GameTimerCounterLoc
	{
		get
		{
			return gameTimerCounterLoc;
		}
		set
		{
			gameTimerCounterLoc = value;
			OnPropertyChanged("GameTimerCounterLoc");
		}
	}

	public BaseCmd AdaptiveSync
	{
		get
		{
			return adaptiveSync;
		}
		set
		{
			adaptiveSync = value;
			OnPropertyChanged("AdaptiveSync");
		}
	}

	public BaseCmd LatencyFree
	{
		get
		{
			return latencyFree;
		}
		set
		{
			latencyFree = value;
			OnPropertyChanged("LatencyFree");
		}
	}

	public BaseCmd Mode
	{
		get
		{
			return mode;
		}
		set
		{
			mode = value;
			OnPropertyChanged("Mode");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public List<BaseCmd> SetCmds(MonitorFactory.ModelType model)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(BlackEqualizer);
		list.Add(ResponseTime);
		list.Add(FPSCounter);
		list.Add(FPSCounterLoc);
		if (model != MonitorFactory.ModelType.MAG321CURV)
		{
			list.Add(AdaptiveSync);
		}
		return list;
	}

	public static List<BaseCmd> GetCalibrationCmds(MonitorFactory.ModelType mode)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(new BaseCmd
		{
			CmdType = CommandType.GamingMode,
			DelayTime = 200
		});
		list.Add(new BaseCmd
		{
			CmdType = CommandType.Crosshair,
			DelayTime = 200
		});
		list.Add(new BaseCmd
		{
			CmdType = CommandType.FPSCounter,
			DelayTime = 200
		});
		list.Add(new BaseCmd
		{
			CmdType = CommandType.FPSCounterLoc,
			DelayTime = 200
		});
		list.Add(new BaseCmd
		{
			CmdType = CommandType.GameTimer,
			DelayTime = 200
		});
		list.Add(new BaseCmd
		{
			CmdType = CommandType.GameTimerCounterLoc,
			DelayTime = 200
		});
		if (mode == MonitorFactory.ModelType.MPG273CQRX_QD || (uint)(mode - 70) <= 1u || mode == MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition)
		{
			list.Add(new BaseCmd
			{
				CmdType = CommandType.OptixScope,
				DelayTime = 200
			});
			list.Add(new BaseCmd
			{
				CmdType = CommandType.OptixScopeSize,
				DelayTime = 200
			});
			list.Add(new BaseCmd
			{
				CmdType = CommandType.OptixScopeRatio,
				DelayTime = 200
			});
		}
		switch (mode)
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			list.Add(new BaseCmd
			{
				CmdType = CommandType.SmartCrosshairColor,
				DelayTime = 200
			});
			break;
		}
		return list;
	}

	public List<BaseCmd> GetCmds(MonitorFactory.ModelType model, int UARTversion)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(Mode);
		list.Add(Crosshair);
		switch (model)
		{
		default:
			list.Add(ResponseTime);
			break;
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
			break;
		}
		list.Add(FPSCounter);
		list.Add(FPSCounterLoc);
		list.Add(GameTimer);
		list.Add(GameTimerCounterLoc);
		switch (model)
		{
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG271CQP:
			list.Add(AdaptiveSync);
			list.Add(BlackEqualizer);
			list.Add(LatencyFree);
			break;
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
			list.Add(AdaptiveSync);
			list.Add(Nightvision);
			break;
		case MonitorFactory.ModelType.MAG321CURV:
			list.Add(LatencyFree);
			list.Add(Nightvision);
			break;
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			list.Add(AdaptiveSync);
			list.Add(LatencyFree);
			list.Add(Nightvision);
			break;
		case MonitorFactory.ModelType.MPG343CQR:
			list.Add(AdaptiveSync);
			list.Add(LatencyFree);
			list.Add(Nightvision);
			break;
		default:
			list.Add(AdaptiveSync);
			list.Add(BlackEqualizer);
			break;
		}
		switch (model)
		{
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
			list.Add(OptixScope);
			list.Add(OptixScopeSize);
			list.Add(OptixScopeRatio);
			break;
		case MonitorFactory.ModelType.MAG401QR:
			if (UARTversion <= 51)
			{
				list.Add(OptixScope);
				list.Add(OptixScopeSize);
				list.Add(OptixScopeRatio);
			}
			break;
		}
		switch (model)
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
			list.Add(SmartCrosshairColor);
			break;
		}
		switch (model)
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
			list.Add(AI_Vision);
			break;
		}
		switch (model)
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
			list.Add(DSC);
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			if (UARTversion >= 21)
			{
				list.Add(DSC);
			}
			break;
		}
		return list;
	}

	public List<BaseCmd> AllCmds(MonitorFactory.ModelType model, int UARTversion)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(Mode);
		list.Add(Crosshair);
		list.Add(CrosshairEnable);
		switch (model)
		{
		default:
			list.Add(ResponseTime);
			break;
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
			break;
		}
		list.Add(FPSCounter);
		list.Add(FPSCounterLoc);
		list.Add(GameTimer);
		list.Add(GameTimerSettingSelection1);
		list.Add(GameTimerCounter1);
		list.Add(GameTimerSettingSelection2);
		list.Add(GameTimerCounter2);
		list.Add(GameTimerSettingSelection3);
		list.Add(GameTimerCounter3);
		list.Add(GameTimerSettingSelection4);
		list.Add(GameTimerCounter4);
		list.Add(GameTimerCounterLoc);
		switch (model)
		{
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG271CQP:
			list.Add(BlackEqualizer);
			list.Add(AdaptiveSync);
			list.Add(LatencyFree);
			break;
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
			list.Add(AdaptiveSync);
			list.Add(Nightvision);
			break;
		case MonitorFactory.ModelType.MAG321CURV:
			list.Add(LatencyFree);
			list.Add(Nightvision);
			break;
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			list.Add(AdaptiveSync);
			list.Add(LatencyFree);
			list.Add(Nightvision);
			break;
		case MonitorFactory.ModelType.MPG343CQR:
			list.Add(AdaptiveSync);
			list.Add(LatencyFree);
			list.Add(Nightvision);
			break;
		default:
			list.Add(BlackEqualizer);
			list.Add(AdaptiveSync);
			break;
		}
		switch (model)
		{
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
			list.Add(OptixScope);
			list.Add(OptixScopeSize);
			list.Add(OptixScopeRatio);
			break;
		case MonitorFactory.ModelType.MAG401QR:
			if (UARTversion <= 51)
			{
				list.Add(OptixScope);
				list.Add(OptixScopeSize);
				list.Add(OptixScopeRatio);
			}
			break;
		}
		switch (model)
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
			list.Add(SmartCrosshairColor);
			break;
		}
		switch (model)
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
			list.Add(AI_Vision);
			break;
		}
		switch (model)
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
			list.Add(DSC);
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			if (UARTversion >= 21)
			{
				list.Add(DSC);
			}
			break;
		}
		return list;
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
