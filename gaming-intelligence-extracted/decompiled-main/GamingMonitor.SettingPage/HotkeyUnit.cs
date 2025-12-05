using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Input;
using GamingMonitor.MutilLanguage;
using GamingMonitor.TabPage.Profile;
using MonitorControlLibrary;

namespace GamingMonitor.SettingPage;

public class HotkeyUnit
{
	public enum KeyModifiers
	{
		None = 0,
		MOD_ALT = 1,
		MOD_CONTROL = 2,
		MOD_SHIFT = 4,
		MOD_WIN = 8
	}

	public enum HotkeyFunction
	{
		BrightnessIn,
		PIPPBPMode,
		BrightnessDe,
		PIPLocSwitch,
		BlackEqualizerIn,
		InputSource,
		BlackEqualizerDe,
		FPSCounter,
		GameTimerOff,
		ScreenSize,
		GameTimerOn,
		MysticLight,
		Crosshair,
		AppLaunch,
		GamingMode,
		GamingProfile1,
		GamingProfile2,
		GamingProfile3,
		GamingProfile4,
		GamingProfile5,
		OptixScope,
		HDMICEC,
		NULL,
		KVM,
		SmartCrosshair,
		KVM_Auto,
		KVM_Upstream,
		KVM_TypeC,
		AutoBrightnessControl_OFF,
		AutoBrightnessControl_Auto,
		AutoBrightnessControl_Custom,
		AmbientRGBLight_On,
		AmbientRGBLight_Off,
		SoundTune_On,
		SoundTune_Off,
		OptixScopeSize,
		OptixScopeRatio,
		InputSource_HDMI1,
		InputSource_HDMI2,
		InputSource_DP,
		InputSource_TypeC,
		DPOverClocking,
		KVM_Upstream1,
		KVM_Upstream2,
		KVM_Upstream3,
		KVM_TypeC2,
		DSCOn,
		DSCOff,
		ScreenSize24_5Inch,
		ScreenSize27Inch
	}

	private static HotkeyUnit instance;

	private ProfileEditor editor = ProfileEditor.GetInstance();

	private HotkeyFunction currentApplyHotkey = HotkeyFunction.NULL;

	private object lockObject = new object();

	private List<BaseHotkeySetting> enableFunctionList;

	private List<BaseHotkeySetting> functionList = new List<BaseHotkeySetting>
	{
		new BaseHotkeySetting
		{
			HotkeyID = 0,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.AddBrightness),
			OSDFunction = CommandType.Brightness
		},
		new BaseHotkeySetting
		{
			HotkeyID = 2,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.SubtractBrightness),
			OSDFunction = CommandType.Brightness
		},
		new BaseHotkeySetting
		{
			HotkeyID = 4,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.AddBlackEqualizer),
			OSDFunction = CommandType.BlackEqualizer
		},
		new BaseHotkeySetting
		{
			HotkeyID = 6,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.SubtractBlackEqualizer),
			OSDFunction = CommandType.BlackEqualizer
		},
		new BaseHotkeySetting
		{
			HotkeyID = 5,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.InputSource),
			OSDFunction = CommandType.InputSource
		},
		new BaseHotkeySetting
		{
			HotkeyID = 7,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
			OSDFunction = CommandType.FPSCounter
		},
		new BaseHotkeySetting
		{
			HotkeyID = 8,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.EndAlarmClock),
			OSDFunction = CommandType.GameTimer
		},
		new BaseHotkeySetting
		{
			HotkeyID = 10,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.StartAlarmClock),
			OSDFunction = CommandType.GameTimerCounter1
		},
		new BaseHotkeySetting
		{
			HotkeyID = 12,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
			OSDFunction = CommandType.Crosshair
		},
		new BaseHotkeySetting
		{
			HotkeyID = 24,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.SmartCrosshair),
			OSDFunction = CommandType.Crosshair
		},
		new BaseHotkeySetting
		{
			HotkeyID = 20,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope),
			OSDFunction = CommandType.OptixScope
		},
		new BaseHotkeySetting
		{
			HotkeyID = 21,
			FunctionName = "HDMI CEC",
			OSDFunction = CommandType.HDMICEC
		},
		new BaseHotkeySetting
		{
			HotkeyID = 14,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
			OSDFunction = CommandType.GamingMode
		},
		new BaseHotkeySetting
		{
			HotkeyID = 28,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.AutoBrightnessControl) + " " + LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
			OSDFunction = CommandType.AutoBrightnessControl
		},
		new BaseHotkeySetting
		{
			HotkeyID = 29,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.AutoBrightnessControl) + " " + LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
			OSDFunction = CommandType.AutoBrightnessControl
		},
		new BaseHotkeySetting
		{
			HotkeyID = 30,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.AutoBrightnessControl) + " " + LanguageProvider.FindString(LanguageProvider.ResourceType.Customization),
			OSDFunction = CommandType.AutoBrightnessControl
		},
		new BaseHotkeySetting
		{
			HotkeyID = 31,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.AmbientRGBLight) + " " + LanguageProvider.FindString(LanguageProvider.ResourceType.ON),
			OSDFunction = CommandType.AmbientRGBLight
		},
		new BaseHotkeySetting
		{
			HotkeyID = 32,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.AmbientRGBLight) + " " + LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
			OSDFunction = CommandType.AmbientRGBLight
		},
		new BaseHotkeySetting
		{
			HotkeyID = 33,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.SoundTune) + " " + LanguageProvider.FindString(LanguageProvider.ResourceType.ON),
			OSDFunction = CommandType.SoundTune
		},
		new BaseHotkeySetting
		{
			HotkeyID = 34,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.SoundTune) + " " + LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
			OSDFunction = CommandType.SoundTune
		},
		new BaseHotkeySetting
		{
			HotkeyID = 25,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.KVM) + " " + LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
			OSDFunction = CommandType.KVM
		},
		new BaseHotkeySetting
		{
			HotkeyID = 26,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.KVM) + " " + LanguageProvider.FindString(LanguageProvider.ResourceType.Upstream),
			OSDFunction = CommandType.KVM
		},
		new BaseHotkeySetting
		{
			HotkeyID = 27,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.KVM) + " Type C",
			OSDFunction = CommandType.KVM
		},
		new BaseHotkeySetting
		{
			HotkeyID = 42,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.KVM) + " Upstream 1",
			OSDFunction = CommandType.KVM
		},
		new BaseHotkeySetting
		{
			HotkeyID = 43,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.KVM) + " Upstream 2",
			OSDFunction = CommandType.KVM
		},
		new BaseHotkeySetting
		{
			HotkeyID = 44,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.KVM) + " Upstream 3",
			OSDFunction = CommandType.KVM
		},
		new BaseHotkeySetting
		{
			HotkeyID = 45,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.KVM) + " Type C",
			OSDFunction = CommandType.KVM
		},
		new BaseHotkeySetting
		{
			HotkeyID = 36,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.ScopeRatio),
			OSDFunction = CommandType.OptixScopeRatio
		},
		new BaseHotkeySetting
		{
			HotkeyID = 35,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.ScopeSize),
			OSDFunction = CommandType.OptixScopeSize
		},
		new BaseHotkeySetting
		{
			HotkeyID = 37,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.InputSource) + " HDMI1",
			OSDFunction = CommandType.InputSource
		},
		new BaseHotkeySetting
		{
			HotkeyID = 38,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.InputSource) + " HDMI2",
			OSDFunction = CommandType.InputSource
		},
		new BaseHotkeySetting
		{
			HotkeyID = 39,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.InputSource) + " DP",
			OSDFunction = CommandType.InputSource
		},
		new BaseHotkeySetting
		{
			HotkeyID = 40,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.InputSource) + " Type C",
			OSDFunction = CommandType.InputSource
		},
		new BaseHotkeySetting
		{
			HotkeyID = 46,
			FunctionName = "DSC " + LanguageProvider.FindString(LanguageProvider.ResourceType.ON),
			OSDFunction = CommandType.DSC
		},
		new BaseHotkeySetting
		{
			HotkeyID = 47,
			FunctionName = "DSC " + LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
			OSDFunction = CommandType.DSC
		},
		new BaseHotkeySetting
		{
			HotkeyID = 48,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenSize) + " 24.5\"",
			OSDFunction = CommandType.ScreenSize
		},
		new BaseHotkeySetting
		{
			HotkeyID = 49,
			FunctionName = LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenSize) + " 27\"",
			OSDFunction = CommandType.ScreenSize
		}
	};

	private List<Key> BlockKeyList = new List<Key>
	{
		(Key)116,
		(Key)117,
		(Key)120,
		(Key)121,
		(Key)119,
		(Key)118,
		(Key)70,
		(Key)71,
		(Key)32,
		(Key)2
	};

	private int baseVkeyValue = 21;

	private int KeyOnStart = 44;

	private int KeyOnEnd = 69;

	public const int WM_HOTKEY = 786;

	private List<MonitorFactory.ModelType> NightVisionSupModel = new List<MonitorFactory.ModelType>
	{
		MonitorFactory.ModelType.MAG271R,
		MonitorFactory.ModelType.MAG271V,
		MonitorFactory.ModelType.MAG322CQRV,
		MonitorFactory.ModelType.MAG321CURV,
		MonitorFactory.ModelType.MPG341CQR,
		MonitorFactory.ModelType.MAG272C,
		MonitorFactory.ModelType.MAG272CR,
		MonitorFactory.ModelType.MAG272,
		MonitorFactory.ModelType.MPG341CQRV,
		MonitorFactory.ModelType.MAG272QR,
		MonitorFactory.ModelType.MAG272QP,
		MonitorFactory.ModelType.MAG272R,
		MonitorFactory.ModelType.MAG272CQR,
		MonitorFactory.ModelType.MAG271QR,
		MonitorFactory.ModelType.MAG272CRX,
		MonitorFactory.ModelType.MAG322CQR,
		MonitorFactory.ModelType.MAG322CR,
		MonitorFactory.ModelType.MAG322C,
		MonitorFactory.ModelType.MAG270CR,
		MonitorFactory.ModelType.MAG251RX,
		MonitorFactory.ModelType.MAG240CR,
		MonitorFactory.ModelType.MAG301CR,
		MonitorFactory.ModelType.MAG273,
		MonitorFactory.ModelType.MAG273R,
		MonitorFactory.ModelType.MAG274,
		MonitorFactory.ModelType.MAG274R,
		MonitorFactory.ModelType.MAG271VCR,
		MonitorFactory.ModelType.MAG274QRF,
		MonitorFactory.ModelType.MAG274QRF_QD,
		MonitorFactory.ModelType.MPG343CQR,
		MonitorFactory.ModelType.AG321CQR,
		MonitorFactory.ModelType.AG321CR,
		MonitorFactory.ModelType.MAG272CQP,
		MonitorFactory.ModelType.MAG322CQP,
		MonitorFactory.ModelType.PAG304CR2,
		MonitorFactory.ModelType.MAG245R,
		MonitorFactory.ModelType.MAG275R,
		MonitorFactory.ModelType.MAG301CR3,
		MonitorFactory.ModelType.MAG274R2,
		MonitorFactory.ModelType.MAG2742,
		MonitorFactory.ModelType.MAG273R2,
		MonitorFactory.ModelType.MAG2732,
		MonitorFactory.ModelType.MAG301RF,
		MonitorFactory.ModelType.MPG273CQR,
		MonitorFactory.ModelType.MPG323CQR,
		MonitorFactory.ModelType.MPG341QR,
		MonitorFactory.ModelType.MAG245R2
	};

	private List<HotkeyFunction> functionSupportList;

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vlc);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

	private void ModelSupportedHotkey(MonitorFactory.ModelType model, int UARTversion)
	{
		if (functionSupportList != null)
		{
			functionSupportList.Clear();
		}
		switch (model)
		{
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
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MAG2732:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.Crosshair,
				HotkeyFunction.GamingMode
			};
			break;
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.Crosshair,
				HotkeyFunction.GamingMode
			};
			break;
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.Crosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP
			};
			break;
		case MonitorFactory.ModelType.MPG343CQR:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.OptixScope,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.Crosshair,
				HotkeyFunction.GamingMode
			};
			break;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MPG273CQR_QD:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.AutoBrightnessControl_OFF,
				HotkeyFunction.AutoBrightnessControl_Auto,
				HotkeyFunction.AutoBrightnessControl_Custom,
				HotkeyFunction.AmbientRGBLight_On,
				HotkeyFunction.AmbientRGBLight_Off,
				HotkeyFunction.SoundTune_On,
				HotkeyFunction.SoundTune_Off,
				HotkeyFunction.KVM_Auto,
				HotkeyFunction.KVM_Upstream,
				HotkeyFunction.KVM_TypeC,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.InputSource_TypeC
			};
			break;
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.KVM_Auto,
				HotkeyFunction.KVM_Upstream,
				HotkeyFunction.KVM_TypeC,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.InputSource_TypeC
			};
			break;
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.Crosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.KVM_Auto,
				HotkeyFunction.KVM_Upstream,
				HotkeyFunction.KVM_TypeC,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.InputSource_TypeC
			};
			break;
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.AutoBrightnessControl_OFF,
				HotkeyFunction.AutoBrightnessControl_Auto,
				HotkeyFunction.AutoBrightnessControl_Custom,
				HotkeyFunction.AmbientRGBLight_On,
				HotkeyFunction.AmbientRGBLight_Off,
				HotkeyFunction.SoundTune_On,
				HotkeyFunction.SoundTune_Off,
				HotkeyFunction.KVM_Auto,
				HotkeyFunction.KVM_Upstream,
				HotkeyFunction.KVM_TypeC,
				HotkeyFunction.OptixScope,
				HotkeyFunction.OptixScopeRatio,
				HotkeyFunction.OptixScopeSize,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.InputSource_TypeC
			};
			break;
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.KVM_Auto,
				HotkeyFunction.KVM_Upstream,
				HotkeyFunction.KVM_TypeC,
				HotkeyFunction.OptixScope,
				HotkeyFunction.OptixScopeRatio,
				HotkeyFunction.OptixScopeSize,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.InputSource_TypeC
			};
			break;
		case MonitorFactory.ModelType.MAG272URDFE16:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.OptixScope,
				HotkeyFunction.OptixScopeRatio,
				HotkeyFunction.OptixScopeSize,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.DSCOn,
				HotkeyFunction.DSCOff,
				HotkeyFunction.ScreenSize24_5Inch
			};
			break;
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG242RX60N:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.KVM_Auto,
				HotkeyFunction.KVM_Upstream,
				HotkeyFunction.KVM_TypeC,
				HotkeyFunction.OptixScope,
				HotkeyFunction.OptixScopeRatio,
				HotkeyFunction.OptixScopeSize,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.InputSource_TypeC,
				HotkeyFunction.DSCOn,
				HotkeyFunction.DSCOff
			};
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.OptixScope,
				HotkeyFunction.OptixScopeRatio,
				HotkeyFunction.OptixScopeSize,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.DSCOn,
				HotkeyFunction.DSCOff,
				HotkeyFunction.ScreenSize24_5Inch,
				HotkeyFunction.ScreenSize27Inch
			};
			break;
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.KVM_Auto,
				HotkeyFunction.KVM_Upstream,
				HotkeyFunction.KVM_TypeC,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.InputSource_TypeC
			};
			break;
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.AutoBrightnessControl_OFF,
				HotkeyFunction.AutoBrightnessControl_Auto,
				HotkeyFunction.AutoBrightnessControl_Custom,
				HotkeyFunction.AmbientRGBLight_On,
				HotkeyFunction.AmbientRGBLight_Off,
				HotkeyFunction.SoundTune_On,
				HotkeyFunction.SoundTune_Off,
				HotkeyFunction.KVM_Auto,
				HotkeyFunction.KVM_Upstream1,
				HotkeyFunction.KVM_Upstream2,
				HotkeyFunction.KVM_Upstream3,
				HotkeyFunction.KVM_TypeC2,
				HotkeyFunction.OptixScope,
				HotkeyFunction.OptixScopeRatio,
				HotkeyFunction.OptixScopeSize,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.InputSource_TypeC
			};
			break;
		case MonitorFactory.ModelType.MAG401QR:
			if (UARTversion <= 51)
			{
				functionSupportList = new List<HotkeyFunction>
				{
					HotkeyFunction.BrightnessIn,
					HotkeyFunction.BrightnessDe,
					HotkeyFunction.HDMICEC,
					HotkeyFunction.InputSource,
					HotkeyFunction.FPSCounter,
					HotkeyFunction.GameTimerOn,
					HotkeyFunction.GameTimerOff,
					HotkeyFunction.Crosshair,
					HotkeyFunction.GamingMode,
					HotkeyFunction.KVM_Auto,
					HotkeyFunction.KVM_Upstream,
					HotkeyFunction.KVM_TypeC,
					HotkeyFunction.OptixScope,
					HotkeyFunction.OptixScopeRatio,
					HotkeyFunction.OptixScopeSize,
					HotkeyFunction.InputSource_HDMI1,
					HotkeyFunction.InputSource_HDMI2,
					HotkeyFunction.InputSource_DP,
					HotkeyFunction.InputSource_TypeC
				};
			}
			else
			{
				functionSupportList = new List<HotkeyFunction>
				{
					HotkeyFunction.BrightnessIn,
					HotkeyFunction.BrightnessDe,
					HotkeyFunction.HDMICEC,
					HotkeyFunction.InputSource,
					HotkeyFunction.FPSCounter,
					HotkeyFunction.GameTimerOn,
					HotkeyFunction.GameTimerOff,
					HotkeyFunction.Crosshair,
					HotkeyFunction.GamingMode,
					HotkeyFunction.KVM_Auto,
					HotkeyFunction.KVM_Upstream,
					HotkeyFunction.KVM_TypeC,
					HotkeyFunction.InputSource_HDMI1,
					HotkeyFunction.InputSource_HDMI2,
					HotkeyFunction.InputSource_DP,
					HotkeyFunction.InputSource_TypeC
				};
			}
			break;
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.AutoBrightnessControl_OFF,
				HotkeyFunction.AutoBrightnessControl_Auto,
				HotkeyFunction.AutoBrightnessControl_Custom,
				HotkeyFunction.AmbientRGBLight_On,
				HotkeyFunction.AmbientRGBLight_Off,
				HotkeyFunction.SoundTune_On,
				HotkeyFunction.SoundTune_Off,
				HotkeyFunction.KVM_Auto,
				HotkeyFunction.KVM_Upstream,
				HotkeyFunction.KVM_TypeC,
				HotkeyFunction.OptixScope,
				HotkeyFunction.OptixScopeRatio,
				HotkeyFunction.OptixScopeSize,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.InputSource_TypeC
			};
			break;
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.KVM_Auto,
				HotkeyFunction.KVM_Upstream,
				HotkeyFunction.KVM_TypeC,
				HotkeyFunction.OptixScope,
				HotkeyFunction.OptixScopeRatio,
				HotkeyFunction.OptixScopeSize,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.InputSource_TypeC
			};
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
			if (UARTversion >= 21)
			{
				functionSupportList = new List<HotkeyFunction>
				{
					HotkeyFunction.BrightnessIn,
					HotkeyFunction.BrightnessDe,
					HotkeyFunction.HDMICEC,
					HotkeyFunction.InputSource,
					HotkeyFunction.FPSCounter,
					HotkeyFunction.GameTimerOn,
					HotkeyFunction.GameTimerOff,
					HotkeyFunction.SmartCrosshair,
					HotkeyFunction.GamingMode,
					HotkeyFunction.KVM_Auto,
					HotkeyFunction.KVM_Upstream,
					HotkeyFunction.KVM_TypeC,
					HotkeyFunction.OptixScope,
					HotkeyFunction.OptixScopeRatio,
					HotkeyFunction.OptixScopeSize,
					HotkeyFunction.InputSource_HDMI1,
					HotkeyFunction.InputSource_HDMI2,
					HotkeyFunction.InputSource_DP,
					HotkeyFunction.InputSource_TypeC,
					HotkeyFunction.DSCOn,
					HotkeyFunction.DSCOff,
					HotkeyFunction.ScreenSize24_5Inch
				};
			}
			else
			{
				functionSupportList = new List<HotkeyFunction>
				{
					HotkeyFunction.BrightnessIn,
					HotkeyFunction.BrightnessDe,
					HotkeyFunction.HDMICEC,
					HotkeyFunction.InputSource,
					HotkeyFunction.FPSCounter,
					HotkeyFunction.GameTimerOn,
					HotkeyFunction.GameTimerOff,
					HotkeyFunction.SmartCrosshair,
					HotkeyFunction.GamingMode,
					HotkeyFunction.KVM_Auto,
					HotkeyFunction.KVM_Upstream,
					HotkeyFunction.KVM_TypeC,
					HotkeyFunction.OptixScope,
					HotkeyFunction.OptixScopeRatio,
					HotkeyFunction.OptixScopeSize,
					HotkeyFunction.InputSource_HDMI1,
					HotkeyFunction.InputSource_HDMI2,
					HotkeyFunction.InputSource_DP,
					HotkeyFunction.InputSource_TypeC
				};
			}
			break;
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.KVM_Auto,
				HotkeyFunction.KVM_Upstream,
				HotkeyFunction.KVM_TypeC,
				HotkeyFunction.OptixScope,
				HotkeyFunction.OptixScopeRatio,
				HotkeyFunction.OptixScopeSize,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.InputSource_TypeC,
				HotkeyFunction.DSCOn,
				HotkeyFunction.DSCOff,
				HotkeyFunction.ScreenSize24_5Inch,
				HotkeyFunction.ScreenSize27Inch
			};
			break;
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.KVM_Auto,
				HotkeyFunction.KVM_Upstream,
				HotkeyFunction.KVM_TypeC,
				HotkeyFunction.OptixScope,
				HotkeyFunction.OptixScopeRatio,
				HotkeyFunction.OptixScopeSize,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.InputSource_TypeC,
				HotkeyFunction.DSCOn,
				HotkeyFunction.DSCOff,
				HotkeyFunction.ScreenSize24_5Inch
			};
			break;
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			if (UARTversion >= 21)
			{
				functionSupportList = new List<HotkeyFunction>
				{
					HotkeyFunction.BrightnessIn,
					HotkeyFunction.BrightnessDe,
					HotkeyFunction.HDMICEC,
					HotkeyFunction.InputSource,
					HotkeyFunction.FPSCounter,
					HotkeyFunction.GameTimerOn,
					HotkeyFunction.GameTimerOff,
					HotkeyFunction.SmartCrosshair,
					HotkeyFunction.GamingMode,
					HotkeyFunction.KVM_Auto,
					HotkeyFunction.KVM_Upstream,
					HotkeyFunction.KVM_TypeC,
					HotkeyFunction.OptixScope,
					HotkeyFunction.OptixScopeRatio,
					HotkeyFunction.OptixScopeSize,
					HotkeyFunction.InputSource_HDMI1,
					HotkeyFunction.InputSource_HDMI2,
					HotkeyFunction.InputSource_DP,
					HotkeyFunction.InputSource_TypeC,
					HotkeyFunction.DSCOn,
					HotkeyFunction.DSCOff,
					HotkeyFunction.ScreenSize24_5Inch,
					HotkeyFunction.ScreenSize27Inch
				};
			}
			else
			{
				functionSupportList = new List<HotkeyFunction>
				{
					HotkeyFunction.BrightnessIn,
					HotkeyFunction.BrightnessDe,
					HotkeyFunction.HDMICEC,
					HotkeyFunction.InputSource,
					HotkeyFunction.FPSCounter,
					HotkeyFunction.GameTimerOn,
					HotkeyFunction.GameTimerOff,
					HotkeyFunction.SmartCrosshair,
					HotkeyFunction.GamingMode,
					HotkeyFunction.KVM_Auto,
					HotkeyFunction.KVM_Upstream,
					HotkeyFunction.KVM_TypeC,
					HotkeyFunction.OptixScope,
					HotkeyFunction.OptixScopeRatio,
					HotkeyFunction.OptixScopeSize,
					HotkeyFunction.InputSource_HDMI1,
					HotkeyFunction.InputSource_HDMI2,
					HotkeyFunction.InputSource_DP,
					HotkeyFunction.InputSource_TypeC
				};
			}
			break;
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.HDMICEC,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.SmartCrosshair,
				HotkeyFunction.GamingMode,
				HotkeyFunction.OptixScope,
				HotkeyFunction.OptixScopeRatio,
				HotkeyFunction.InputSource_HDMI1,
				HotkeyFunction.InputSource_HDMI2,
				HotkeyFunction.InputSource_DP,
				HotkeyFunction.InputSource_TypeC,
				HotkeyFunction.DSCOn,
				HotkeyFunction.DSCOff
			};
			break;
		default:
			functionSupportList = new List<HotkeyFunction>
			{
				HotkeyFunction.BrightnessIn,
				HotkeyFunction.BrightnessDe,
				HotkeyFunction.BlackEqualizerIn,
				HotkeyFunction.BlackEqualizerDe,
				HotkeyFunction.InputSource,
				HotkeyFunction.FPSCounter,
				HotkeyFunction.GameTimerOn,
				HotkeyFunction.GameTimerOff,
				HotkeyFunction.Crosshair,
				HotkeyFunction.GamingMode
			};
			break;
		}
		enableFunctionList = new List<BaseHotkeySetting>();
		enableFunctionList.Clear();
		foreach (HotkeyFunction func in functionSupportList)
		{
			BaseHotkeySetting baseHotkeySetting = functionList.Find((BaseHotkeySetting f) => f.HotkeyID == (int)func);
			if (baseHotkeySetting != null)
			{
				enableFunctionList.Add(baseHotkeySetting);
			}
		}
	}

	public static HotkeyUnit newInstance()
	{
		if (instance == null)
		{
			instance = new HotkeyUnit();
		}
		return instance;
	}

	public void InitTable(MonitorFactory.ModelType type, int UARTversion)
	{
		ModelSupportedHotkey(type, UARTversion);
		foreach (BaseHotkeySetting function in functionList)
		{
			RemoveHotkey(function.HotkeyID);
			function.FunctionEnabled = false;
		}
		foreach (HotkeyFunction support in functionSupportList)
		{
			BaseHotkeySetting baseHotkeySetting = functionList.Find((BaseHotkeySetting k) => k.HotkeyID == (int)support);
			if (baseHotkeySetting != null)
			{
				baseHotkeySetting.FunctionEnabled = true;
			}
		}
	}

	public List<BaseHotkeySetting> GetFunctionList()
	{
		List<BaseHotkeySetting> list = editor.LoadHotkey();
		if (list != null)
		{
			foreach (BaseHotkeySetting item in list)
			{
				foreach (BaseHotkeySetting enableFunction in enableFunctionList)
				{
					if (item.HotkeyID == enableFunction.HotkeyID)
					{
						enableFunction.AltSelected = item.AltSelected;
						enableFunction.CtrlSelected = item.CtrlSelected;
						enableFunction.ShiftSelected = item.ShiftSelected;
						enableFunction.Combination = item.Combination;
						enableFunction.ModifierKey = item.ModifierKey;
						enableFunction.VirtualKey = item.VirtualKey;
					}
				}
			}
			return enableFunctionList;
		}
		return enableFunctionList;
	}

	public List<BaseHotkeySetting> GetDefaultHotkeyList()
	{
		return functionList;
	}

	public void ChangeSetting(int hotkeyIndex, List<BaseHotkeySetting> list)
	{
		string text = string.Empty;
		list[hotkeyIndex].ModifierKey.KeyValue = 0;
		if (list[hotkeyIndex].ShiftSelected)
		{
			list[hotkeyIndex].ModifierKey.KeyValue = list[hotkeyIndex].ModifierKey.KeyValue | 4;
			text += "Shift + ";
		}
		if (list[hotkeyIndex].CtrlSelected)
		{
			list[hotkeyIndex].ModifierKey.KeyValue = list[hotkeyIndex].ModifierKey.KeyValue | 2;
			text += "Ctrl + ";
		}
		if (list[hotkeyIndex].AltSelected)
		{
			list[hotkeyIndex].ModifierKey.KeyValue = list[hotkeyIndex].ModifierKey.KeyValue | 1;
			text += "Alt + ";
		}
		text += list[hotkeyIndex].VirtualKey.KeyName;
		foreach (BaseHotkeySetting item in list)
		{
			if (item.Combination == text && item.HotkeyID != list[hotkeyIndex].HotkeyID)
			{
				text = "None";
			}
		}
		list[hotkeyIndex].Combination = text;
	}

	public unsafe void SetHotkey(ModifierKeys mkey, Key key, Key sysKey, int hotkeyIndex, List<BaseHotkeySetting> list)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Invalid comparison between Unknown and I4
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Invalid comparison between Unknown and I4
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Invalid comparison between Unknown and I4
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Invalid comparison between Unknown and I4
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Invalid comparison between Unknown and I4
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Invalid comparison between Unknown and I4
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Invalid comparison between Unknown and I4
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Invalid comparison between Unknown and I4
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Invalid comparison between Unknown and I4
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Invalid comparison between Unknown and I4
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Invalid comparison between Unknown and I4
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Invalid comparison between Unknown and I4
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Invalid comparison between Unknown and I4
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Invalid comparison between Unknown and I4
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Invalid comparison between Unknown and I4
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Invalid comparison between Unknown and I4
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Invalid comparison between Unknown and I4
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Invalid comparison between Unknown and I4
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Invalid comparison between Unknown and I4
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Invalid comparison between Unknown and I4
		int num = KeyConvert(key);
		if (num != 0)
		{
			if ((int)key == 146)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "`";
			}
			else if ((int)key == 141)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "=";
			}
			else if ((int)key == 143)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "-";
			}
			else if ((int)key == 149)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "[";
			}
			else if ((int)key == 151)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "]";
			}
			else if ((int)key == 140)
			{
				list[hotkeyIndex].VirtualKey.KeyName = ";";
			}
			else if ((int)key == 152)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "'";
			}
			else if ((int)key == 142)
			{
				list[hotkeyIndex].VirtualKey.KeyName = ",";
			}
			else if ((int)key == 144)
			{
				list[hotkeyIndex].VirtualKey.KeyName = ".";
			}
			else if ((int)key == 145)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "/";
			}
			else if ((int)key == 150)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "\\";
			}
			else if ((int)key == 154)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "\\";
			}
			else if ((int)key == 89)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "/";
			}
			else if ((int)key == 84)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "*";
			}
			else if ((int)key == 87)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "-";
			}
			else if ((int)key == 85)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "+";
			}
			else if ((int)key == 34)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "0";
			}
			else if ((int)key == 35)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "1";
			}
			else if ((int)key == 36)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "2";
			}
			else if ((int)key == 37)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "3";
			}
			else if ((int)key == 38)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "4";
			}
			else if ((int)key == 39)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "5";
			}
			else if ((int)key == 40)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "6";
			}
			else if ((int)key == 41)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "7";
			}
			else if ((int)key == 42)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "8";
			}
			else if ((int)key == 43)
			{
				list[hotkeyIndex].VirtualKey.KeyName = "9";
			}
			else
			{
				list[hotkeyIndex].VirtualKey.KeyName = ((object)(*(Key*)(&key))/*cast due to .constrained prefix*/).ToString();
			}
			list[hotkeyIndex].VirtualKey.KeyValue = num;
		}
		string text = string.Empty;
		list[hotkeyIndex].ModifierKey.KeyValue = 0;
		if (list[hotkeyIndex].ShiftSelected)
		{
			list[hotkeyIndex].ModifierKey.KeyValue = list[hotkeyIndex].ModifierKey.KeyValue | 4;
			text += "Shift + ";
		}
		if (list[hotkeyIndex].CtrlSelected)
		{
			list[hotkeyIndex].ModifierKey.KeyValue = list[hotkeyIndex].ModifierKey.KeyValue | 2;
			text += "Ctrl + ";
		}
		if (list[hotkeyIndex].AltSelected)
		{
			list[hotkeyIndex].ModifierKey.KeyValue = list[hotkeyIndex].ModifierKey.KeyValue | 1;
			text += "Alt + ";
		}
		text += list[hotkeyIndex].VirtualKey.KeyName;
		foreach (BaseHotkeySetting item in list)
		{
			if (item.Combination == text && item.HotkeyID != list[hotkeyIndex].HotkeyID)
			{
				text = "None";
				break;
			}
		}
		list[hotkeyIndex].Combination = text;
	}

	public void AddHotkey(int id, int fsModifiers, int vlc)
	{
		if (MainWindow.handle != IntPtr.Zero)
		{
			RegisterHotKey(MainWindow.handle, id, fsModifiers, vlc);
		}
	}

	public void RemoveHotkey(int id)
	{
		UnregisterHotKey(MainWindow.handle, id);
	}

	public void SaveHotkey(List<BaseHotkeySetting> hotkeys)
	{
		editor.SaveHotkey(hotkeys);
	}

	private KeyModifiers KeyModifiersConvert(ModifierKeys key)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected I4, but got Unknown
		return (key - 1) switch
		{
			3 => KeyModifiers.MOD_SHIFT, 
			0 => KeyModifiers.MOD_ALT, 
			1 => KeyModifiers.MOD_CONTROL, 
			2 => (KeyModifiers)3, 
			4 => (KeyModifiers)5, 
			5 => (KeyModifiers)6, 
			6 => (KeyModifiers)7, 
			_ => KeyModifiers.MOD_ALT, 
		};
	}

	private int KeyConvert(Key key)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		foreach (Key blockKey in BlockKeyList)
		{
			if (blockKey == key)
			{
				return 0;
			}
		}
		return KeyInterop.VirtualKeyFromKey(key);
	}

	public Key ValueConvertToKey(int value)
	{
		return (Key)(value - baseVkeyValue);
	}

	public void ChangeSendingHotkey(HotkeyFunction hotkey)
	{
		lock (lockObject)
		{
			currentApplyHotkey = hotkey;
		}
	}

	public void ClearSendingHotkey()
	{
		lock (lockObject)
		{
			currentApplyHotkey = HotkeyFunction.NULL;
		}
	}

	public HotkeyFunction GetCurrentSendHotkey()
	{
		return currentApplyHotkey;
	}
}
