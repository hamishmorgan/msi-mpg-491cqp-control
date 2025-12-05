using System;
using System.Collections.Generic;

namespace GamingMonitor.MutilLanguage;

internal class LanguageProvider
{
	public enum ResourceType
	{
		None,
		PersonalSetting,
		InputSource,
		InputSplit,
		SystemSetting,
		FiveWayHotkey,
		DefaultTabHeader,
		OFF,
		Weak,
		Medium,
		Strong,
		Strongest,
		Normal,
		Fast,
		Fastest,
		Cool,
		Warm,
		Customization,
		LeftTop,
		RightTop,
		LeftBottom,
		RightBottom,
		HDMI1,
		HDMI2,
		DisplayPort,
		Analog,
		Digital,
		Name,
		Standard,
		Monitor,
		Brightness,
		GamingModeSwitch,
		RefreshRate,
		AlarmClock,
		ScreenAssistance,
		InputSourceSwitch,
		AddBrightness,
		SubtractBrightness,
		AddBlackEqualizer,
		SubtractBlackEqualizer,
		StartAlarmClock,
		EndAlarmClock,
		GamingProfile1,
		GamingProfile2,
		GamingProfile3,
		GamingProfile4,
		GamingProfile5,
		Start,
		Stop,
		PIPPBPMode,
		Source,
		PIPSize,
		DisplaySwitch,
		AudioSwitch,
		Open,
		Exit,
		SmallSize,
		MediumSize,
		LargeSize,
		Second,
		ShutdownWarningText,
		minutes,
		Auto,
		SmartBrightnessDetecting,
		PleaseWait,
		FaceRecognizing,
		FaceRecognizingFailed,
		DetectedUser1,
		DetectedUser2,
		DetectedUser3,
		NotFindProfile,
		WebCamAlarm,
		FaceShotAlarm,
		Window,
		Application,
		Launchapp,
		SwitchProfile,
		AutoSwitchProfile,
		SwitchNightVision,
		SwitchScreenAssistance,
		PIPONOFF,
		PBPONOFF,
		SwitchInputSource,
		GamingOSDForWin7,
		Warning,
		Customize,
		Position,
		InformationOnScreen,
		AudioVolume,
		NormalColor,
		QuickCharger,
		PowerButton,
		Standby,
		FirmwareAndEDIDUpdateSucceed,
		FirmwareAndEDIDUpdateFailed,
		FirmwareUpdateSucceed,
		FirmwareUpdateFailed,
		EDIDUpdateSucceed,
		EDIDUpadteFailed,
		Antiblue,
		Movie,
		Office,
		Reader,
		Designer,
		Cinema,
		User,
		FPS,
		Racing,
		RTS,
		RPG,
		Mode1,
		Mode2,
		LowBlueLight,
		AntiMotionBlur,
		EyeSaver,
		OptixScope,
		NightVision,
		InfoOnScreen,
		AdobeRGB,
		DisplayP3,
		Calibration1,
		Calibration2,
		Calibration3,
		Eco,
		SmartCrosshair,
		SoundTune,
		AmbientRGBLight,
		AutoBrightnessControl,
		KVM,
		ScopeSize,
		ScopeRatio,
		Upstream,
		ON,
		OptixScopeOnOff,
		Mode3,
		GameModeChangeFPS,
		GameModeChangeRacing,
		GameModeChangeRTS,
		GameModeChangeRPG,
		GameModeChangeUser,
		ResponseTime,
		ShowOSDMenu,
		NightVisionToAI,
		NightVisionToOFF,
		NightVisionToStrongest,
		FirmwareFileError,
		FirmwareUpdate,
		Joystick,
		FWNotSupport,
		MCUFWVersion,
		JoystickFWIsLastest,
		JoystickFWNotLastest,
		JoystickFWVersion,
		FileFormatWrong,
		JoystickFWNotSupport,
		White,
		Red,
		AutoColor,
		AnotherInstallationRunning,
		Slow,
		SmartCrosshairSwitch,
		AmbientRGBLightSwitch,
		SoundTuneSwitch,
		Peak1000Nits,
		MultiLogoDetection,
		TaskbarDetection,
		BoundaryDetection,
		ProtectNotice,
		ScreenSize,
		AI_DualMode,
		V_SplitDetection,
		PremiumColor,
		PowerAndSleep,
		EOTFBoost,
		SystemMode,
		MonitorMode,
		Level1,
		Level2,
		Level3,
		Level4,
		Level5,
		Native,
		FullScreen,
		Usage24,
		ZeroDegree,
		Postive90Degree,
		Native90Degree,
		Forced,
		bypixel,
		bysize,
		forced4_3,
		forced16_9,
		pixel1_1,
		size245,
		size27,
		AICrosshair,
		AIVision,
		Mode,
		Timer,
		PIPPBP,
		FWVersion,
		SerialNumber,
		ExportProfile,
		Export,
		Collaspeall,
		Expandall,
		MacroSplitAction,
		MacroInputSource,
		MacroCrosshair,
		ScalerFWUpdate,
		MCUFWUpdate,
		JoystickFWUpdate,
		SplitWindow,
		SplitWindowAction,
		BlackWhite,
		Sec,
		MacroNightVision,
		MacroKVM,
		WrongFWVersion1,
		WrongFWVersion2
	}

	private static object lockObj = new object();

	private static Dictionary<string, string> LanguageDictionary = new Dictionary<string, string>();

	public static string LanguageName => LanguageResource.LanguageName;

	public static void Init()
	{
		LanguageResource.Init();
		foreach (ResourceType value in Enum.GetValues(typeof(ResourceType)))
		{
			TryAddString(value);
		}
	}

	public static string FindString(ResourceType type)
	{
		if (!TryAddString(type))
		{
			return string.Empty;
		}
		return LanguageDictionary[type.ToString()];
	}

	private static bool TryAddString(ResourceType type)
	{
		bool result = true;
		try
		{
			if (!LanguageDictionary.ContainsKey(type.ToString()))
			{
				lock (lockObj)
				{
					LanguageDictionary.Add(type.ToString(), LanguageResource.FindString(type.ToString()));
				}
			}
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}
}
