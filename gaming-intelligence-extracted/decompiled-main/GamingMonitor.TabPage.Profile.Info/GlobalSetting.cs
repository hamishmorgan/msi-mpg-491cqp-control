using System.Collections.Generic;
using System.ComponentModel;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile.Info;

public class GlobalSetting : INotifyPropertyChanged
{
	private BaseCmd osdRotate = new BaseCmd
	{
		CmdType = CommandType.OSDRotate,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd ultraLowPower = new BaseCmd
	{
		CmdType = CommandType.UltraLowPower,
		CmdValue = 0,
		DelayTime = 200
	};

	private int osdPositionX;

	private int osdPositionY;

	private BaseCmd ai_DualMode = new BaseCmd
	{
		CmdType = CommandType.AIDualMode,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd powerLED = new BaseCmd
	{
		CmdType = CommandType.PowerLED,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd kvmSettingChanged = new BaseCmd
	{
		CmdType = CommandType.KVMSettingChanged
	};

	private BaseCmd hdmi1KVMSetting = new BaseCmd
	{
		CmdType = CommandType.HDMI1KVMSetting,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd hdmi2KVMSetting = new BaseCmd
	{
		CmdType = CommandType.HDMI2KVMSetting,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd dpKVMSetting = new BaseCmd
	{
		CmdType = CommandType.DPKVMSetting,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd typeCKVMSetting = new BaseCmd
	{
		CmdType = CommandType.TypeCKVMSetting,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd mysticLight = new BaseCmd
	{
		CmdType = CommandType.MysticLight,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd rgbBrightness = new BaseCmd
	{
		CmdType = CommandType.RGBBrightness,
		CmdValue = 40,
		DelayTime = 200
	};

	private BaseCmd typeCPDCharge = new BaseCmd
	{
		CmdType = CommandType.TypeCPDCharge,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd hdmi2_1 = new BaseCmd
	{
		CmdType = CommandType.HDMI2_1,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd autoBrightnessCustom = new BaseCmd
	{
		CmdType = CommandType.AutoBrightnessCustom,
		CmdValue = 70,
		DelayTime = 200
	};

	private BaseCmd autoBrightnessControl = new BaseCmd
	{
		CmdType = CommandType.AutoBrightnessControl,
		CmdValue = 0,
		DelayTime = 200,
		Visible = false
	};

	private BaseCmd ambientRGBLight = new BaseCmd
	{
		CmdType = CommandType.AmbientRGBLight,
		CmdValue = 0,
		DelayTime = 200,
		Visible = false
	};

	private BaseCmd soundTune = new BaseCmd
	{
		CmdType = CommandType.SoundTune,
		CmdValue = 0,
		DelayTime = 200,
		Visible = false
	};

	private BaseCmd kvm = new BaseCmd
	{
		CmdType = CommandType.KVM,
		CmdValue = 0,
		DelayTime = 200,
		Visible = false
	};

	private BaseCmd dpOverClocking = new BaseCmd
	{
		CmdType = CommandType.DPOverClocking,
		CmdValue = 0,
		DelayTime = 200,
		Visible = false
	};

	private BaseCmd ecoMode = new BaseCmd
	{
		CmdType = CommandType.ECOMode,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd hdmicec = new BaseCmd
	{
		CmdType = CommandType.HDMICEC,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd autoscan = new BaseCmd
	{
		CmdType = CommandType.AutoScan,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd powerbutton = new BaseCmd
	{
		CmdType = CommandType.DeepSleep,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd audioVolume = new BaseCmd
	{
		CmdType = CommandType.AudioVolume,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd quickcharger = new BaseCmd
	{
		CmdType = CommandType.QuickCharger,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd ecofriendly = new BaseCmd
	{
		CmdType = CommandType.ECOFriendly,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd audioSelect = new BaseCmd
	{
		CmdType = CommandType.AudioSelect,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd inputSource = new BaseCmd
	{
		CmdType = CommandType.InputSource,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd language = new BaseCmd
	{
		CmdType = CommandType.Language,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd transparency = new BaseCmd
	{
		CmdType = CommandType.Transparency,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd osdTimeOut = new BaseCmd
	{
		CmdType = CommandType.OSDTimeOut,
		CmdValue = 10,
		DelayTime = 200
	};

	private BaseCmd information = new BaseCmd
	{
		CmdType = CommandType.Information,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd reset = new BaseCmd
	{
		CmdType = CommandType.Reset,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd fiveWayHotkeyUp = new BaseCmd
	{
		CmdType = CommandType.NaviKeyUp,
		CmdValue = 2,
		DelayTime = 200
	};

	private BaseCmd fiveWayHotkeyDown = new BaseCmd
	{
		CmdType = CommandType.NaviKeyDown,
		CmdValue = 3,
		DelayTime = 200
	};

	private BaseCmd fiveWayHotkeyLeft = new BaseCmd
	{
		CmdType = CommandType.NaviKeyLeft,
		CmdValue = 4,
		DelayTime = 200
	};

	private BaseCmd fiveWayHotkeyRight = new BaseCmd
	{
		CmdType = CommandType.NaviKeyRight,
		CmdValue = 5,
		DelayTime = 200
	};

	public BaseCmd OSDRotate
	{
		get
		{
			return osdRotate;
		}
		set
		{
			osdRotate = value;
			OnPropertyChanged("OSDRotate");
		}
	}

	public BaseCmd UltraLowPower
	{
		get
		{
			return ultraLowPower;
		}
		set
		{
			ultraLowPower = value;
			OnPropertyChanged("UltraLowPower");
		}
	}

	public int OSDPositionX
	{
		get
		{
			return osdPositionX;
		}
		set
		{
			osdPositionX = value;
			OnPropertyChanged("OSDPositionX");
		}
	}

	public int OSDPositionY
	{
		get
		{
			return osdPositionY;
		}
		set
		{
			osdPositionY = value;
			OnPropertyChanged("OSDPositionY");
		}
	}

	public BaseCmd AI_DualMode
	{
		get
		{
			return ai_DualMode;
		}
		set
		{
			ai_DualMode = value;
			OnPropertyChanged("AI_DualMode");
		}
	}

	public BaseCmd PowerLED
	{
		get
		{
			return powerLED;
		}
		set
		{
			powerLED = value;
			OnPropertyChanged("PowerLED");
		}
	}

	public BaseCmd KVMSettingChanged
	{
		get
		{
			return kvmSettingChanged;
		}
		set
		{
			kvmSettingChanged = value;
			OnPropertyChanged("KVMSettingChanged");
		}
	}

	public BaseCmd HDMI1KVMSetting
	{
		get
		{
			return hdmi1KVMSetting;
		}
		set
		{
			hdmi1KVMSetting = value;
			OnPropertyChanged("HDMI1KVMSetting");
		}
	}

	public BaseCmd HDMI2KVMSetting
	{
		get
		{
			return hdmi2KVMSetting;
		}
		set
		{
			hdmi2KVMSetting = value;
			OnPropertyChanged("HDMI2KVMSetting");
		}
	}

	public BaseCmd DPKVMSetting
	{
		get
		{
			return dpKVMSetting;
		}
		set
		{
			dpKVMSetting = value;
			OnPropertyChanged("DPKVMSetting");
		}
	}

	public BaseCmd TypeCKVMSetting
	{
		get
		{
			return typeCKVMSetting;
		}
		set
		{
			typeCKVMSetting = value;
			OnPropertyChanged("TypeCKVMSetting");
		}
	}

	public BaseCmd MysticLight
	{
		get
		{
			return mysticLight;
		}
		set
		{
			mysticLight = value;
			OnPropertyChanged("MysticLight");
		}
	}

	public BaseCmd RGBBrightness
	{
		get
		{
			return rgbBrightness;
		}
		set
		{
			rgbBrightness = value;
			OnPropertyChanged("RGBBrightness");
		}
	}

	public BaseCmd TypeCPDCharge
	{
		get
		{
			return typeCPDCharge;
		}
		set
		{
			typeCPDCharge = value;
			OnPropertyChanged("TypeCPDCharge");
		}
	}

	public BaseCmd HDMI2_1
	{
		get
		{
			return hdmi2_1;
		}
		set
		{
			hdmi2_1 = value;
			OnPropertyChanged("HDMI2_1");
		}
	}

	public BaseCmd AutoBrightnessCustom
	{
		get
		{
			return autoBrightnessCustom;
		}
		set
		{
			autoBrightnessCustom = value;
			OnPropertyChanged("AutoBrightnessCustom");
		}
	}

	public BaseCmd AutoBrightnessControl
	{
		get
		{
			return autoBrightnessControl;
		}
		set
		{
			autoBrightnessControl = value;
			OnPropertyChanged("AutoBrightnessControl");
		}
	}

	public BaseCmd AmbientRGBLight
	{
		get
		{
			return ambientRGBLight;
		}
		set
		{
			ambientRGBLight = value;
			OnPropertyChanged("AmbientRGBLight");
		}
	}

	public BaseCmd SoundTune
	{
		get
		{
			return soundTune;
		}
		set
		{
			soundTune = value;
			OnPropertyChanged("SoundTune");
		}
	}

	public BaseCmd KVM
	{
		get
		{
			return kvm;
		}
		set
		{
			kvm = value;
			OnPropertyChanged("KVM");
		}
	}

	public BaseCmd DPOverClocking
	{
		get
		{
			return dpOverClocking;
		}
		set
		{
			dpOverClocking = value;
			OnPropertyChanged("DPOverClocking");
		}
	}

	public BaseCmd ECOMode
	{
		get
		{
			return ecoMode;
		}
		set
		{
			ecoMode = value;
			OnPropertyChanged("ECOMode");
		}
	}

	public BaseCmd HDMICEC
	{
		get
		{
			return hdmicec;
		}
		set
		{
			hdmicec = value;
			OnPropertyChanged("HDMICEC");
		}
	}

	public BaseCmd Autoscan
	{
		get
		{
			return autoscan;
		}
		set
		{
			autoscan = value;
			OnPropertyChanged("Autoscan");
		}
	}

	public BaseCmd PowerButton
	{
		get
		{
			return powerbutton;
		}
		set
		{
			powerbutton = value;
			OnPropertyChanged("PowerButton");
		}
	}

	public BaseCmd AudioVolume
	{
		get
		{
			return audioVolume;
		}
		set
		{
			audioVolume = value;
			OnPropertyChanged("AudioVolume");
		}
	}

	public BaseCmd QuickCharger
	{
		get
		{
			return quickcharger;
		}
		set
		{
			quickcharger = value;
			OnPropertyChanged("QuickCharger");
		}
	}

	public BaseCmd ECOFriendly
	{
		get
		{
			return ecofriendly;
		}
		set
		{
			ecofriendly = value;
			OnPropertyChanged("ECOFriendly");
		}
	}

	public BaseCmd AudioSelect
	{
		get
		{
			return audioSelect;
		}
		set
		{
			audioSelect = value;
			OnPropertyChanged("AudioSelect");
		}
	}

	public BaseCmd InputSource
	{
		get
		{
			return inputSource;
		}
		set
		{
			inputSource = value;
			OnPropertyChanged("InputSource");
		}
	}

	public BaseCmd Language
	{
		get
		{
			return language;
		}
		set
		{
			language = value;
			OnPropertyChanged("Language");
		}
	}

	public BaseCmd Transparency
	{
		get
		{
			return transparency;
		}
		set
		{
			transparency = value;
			OnPropertyChanged("Transparency");
		}
	}

	public BaseCmd OSDTimerOut
	{
		get
		{
			return osdTimeOut;
		}
		set
		{
			osdTimeOut = value;
			OnPropertyChanged("OSDTimerOut");
		}
	}

	public BaseCmd Information
	{
		get
		{
			return information;
		}
		set
		{
			information = value;
			OnPropertyChanged("Information");
		}
	}

	public BaseCmd Reset
	{
		get
		{
			return reset;
		}
		set
		{
			reset = value;
			OnPropertyChanged("Reset");
		}
	}

	public BaseCmd FiveWayHotkeyUp
	{
		get
		{
			return fiveWayHotkeyUp;
		}
		set
		{
			fiveWayHotkeyUp = value;
			OnPropertyChanged("FiveWayHotkeyUp");
		}
	}

	public BaseCmd FiveWayHotkeyDown
	{
		get
		{
			return fiveWayHotkeyDown;
		}
		set
		{
			fiveWayHotkeyDown = value;
			OnPropertyChanged("FiveWayHotkeyDown");
		}
	}

	public BaseCmd FiveWayHotkeyLeft
	{
		get
		{
			return fiveWayHotkeyLeft;
		}
		set
		{
			fiveWayHotkeyLeft = value;
			OnPropertyChanged("FiveWayHotkeyLeft");
		}
	}

	public BaseCmd FiveWayHotkeyRight
	{
		get
		{
			return fiveWayHotkeyRight;
		}
		set
		{
			fiveWayHotkeyRight = value;
			OnPropertyChanged("FiveWayHotkeyRight");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public List<BaseCmd> GetKVMSettingCommands()
	{
		return new List<BaseCmd> { HDMI1KVMSetting, HDMI2KVMSetting, DPKVMSetting, TypeCKVMSetting };
	}

	public List<BaseCmd> GetNonGIProfileCMDs(MonitorFactory.ModelType mode, int UARTVersion)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.AddRange(GetCmds(mode, UARTVersion));
		if (list.Contains(AutoBrightnessControl))
		{
			list.Remove(AutoBrightnessControl);
		}
		if (list.Contains(AutoBrightnessCustom))
		{
			list.Remove(AutoBrightnessCustom);
		}
		if (list.Contains(AmbientRGBLight))
		{
			list.Remove(AmbientRGBLight);
		}
		if (list.Contains(SoundTune))
		{
			list.Remove(SoundTune);
		}
		return list;
	}

	public List<BaseCmd> SetCmds()
	{
		return new List<BaseCmd> { OSDTimerOut, InputSource, AudioSelect, Transparency, Language, FiveWayHotkeyUp, FiveWayHotkeyDown, FiveWayHotkeyLeft, FiveWayHotkeyRight };
	}

	public List<BaseCmd> GetCmds(MonitorFactory.ModelType mode, int UARTVersion)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(OSDTimerOut);
		list.Add(InputSource);
		switch (mode)
		{
		case MonitorFactory.ModelType.MPG27C:
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			list.Add(AudioSelect);
			break;
		}
		list.Add(Transparency);
		list.Add(FiveWayHotkeyUp);
		list.Add(FiveWayHotkeyDown);
		list.Add(FiveWayHotkeyLeft);
		list.Add(FiveWayHotkeyRight);
		switch (mode)
		{
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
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
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			list.Add(PowerButton);
			list.Add(Information);
			list.Add(Autoscan);
			break;
		case MonitorFactory.ModelType.MAG251RX:
			if (UARTVersion < 49)
			{
				list.Add(ECOFriendly);
			}
			break;
		case MonitorFactory.ModelType.MAG272URDFE16:
			list.Add(PowerButton);
			list.Add(Information);
			list.Add(Autoscan);
			if (UARTVersion > 20)
			{
				list.Add(ECOFriendly);
			}
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MPG242RX60N:
			list.Add(PowerButton);
			list.Add(Information);
			list.Add(Autoscan);
			list.Add(ECOFriendly);
			break;
		}
		switch (mode)
		{
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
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
			list.Add(HDMICEC);
			break;
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			if (UARTVersion >= 48)
			{
				list.Add(HDMICEC);
			}
			break;
		}
		if (mode == MonitorFactory.ModelType.MAG301CR3)
		{
			list.Add(ECOMode);
		}
		else if (UARTVersion == 49)
		{
			list.Add(ECOMode);
		}
		switch (mode)
		{
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG273CQR_QD:
			list.Add(AutoBrightnessControl);
			list.Add(AutoBrightnessCustom);
			list.Add(AmbientRGBLight);
			list.Add(SoundTune);
			list.Add(KVM);
			break;
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			list.Add(KVM);
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			list.Add(KVM);
			if (UARTVersion >= 21)
			{
				list.Add(HDMI2_1);
			}
			break;
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG346CQRFX24:
			list.Add(KVM);
			list.Add(HDMI2_1);
			break;
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			list.Add(KVM);
			break;
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			list.Add(DPOverClocking);
			break;
		case MonitorFactory.ModelType.MPG321QRF_QD:
			list.Add(AutoBrightnessControl);
			list.Add(AutoBrightnessCustom);
			list.Add(AmbientRGBLight);
			list.Add(SoundTune);
			list.Add(KVM);
			list.Add(DPOverClocking);
			break;
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			list.Add(AutoBrightnessControl);
			list.Add(AutoBrightnessCustom);
			list.Add(AmbientRGBLight);
			list.Add(SoundTune);
			list.Add(KVM);
			list.Add(HDMI2_1);
			break;
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			list.Add(KVM);
			list.Add(DPOverClocking);
			break;
		}
		switch (mode)
		{
		case MonitorFactory.ModelType.MAG275CQRXF:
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
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG346CQRFX24:
			list.Add(TypeCPDCharge);
			break;
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			list.Add(MysticLight);
			list.Add(RGBBrightness);
			list.Add(TypeCPDCharge);
			break;
		}
		switch (mode)
		{
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG242RX60N:
			list.Add(PowerLED);
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			if (UARTVersion >= 21)
			{
				list.Add(PowerLED);
			}
			break;
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			if (UARTVersion >= 59)
			{
				list.Add(PowerLED);
			}
			break;
		}
		if ((uint)(mode - 129) <= 1u || mode == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			list.Add(AI_DualMode);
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
