using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using MonitorControlLibrary.Helper;
using MonitorControlLibrary.Helper.ModelType;

namespace MonitorControlLibrary;

public class Nuvoton
{
	private delegate int _Initial(int index);

	private delegate int _Release(int index);

	private delegate int _SetCMD(int index, byte[] cmd);

	private delegate int _GetCMD(int index, byte[] cmd);

	private delegate int _GetID(int index, out int id);

	private delegate int _SetID(int index, int id);

	private delegate int _GetICNumber(out int num);

	private delegate int _LongCMD(int index, byte[] cmd);

	public enum LibarayStatus
	{
		Initial = 1,
		Release = 0
	}

	private enum ColorTemperatureStatus
	{
		User,
		None
	}

	public Dictionary<CommandType, byte[]> SetCmdDictionary = new Dictionary<CommandType, byte[]>
	{
		{
			CommandType.GamingMode,
			new byte[11]
			{
				53, 98, 48, 48, 50, 48, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.BlackEqualizer,
			new byte[11]
			{
				53, 98, 48, 48, 50, 49, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.ResponseTime,
			new byte[11]
			{
				53, 98, 48, 48, 50, 50, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.MotionBlurFree,
			new byte[11]
			{
				53, 98, 48, 48, 50, 51, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.HDCR,
			new byte[11]
			{
				53, 98, 48, 48, 50, 52, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.FPSCounter,
			new byte[11]
			{
				53, 98, 48, 48, 50, 53, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.FPSCounterLoc,
			new byte[11]
			{
				53, 98, 48, 48, 50, 53, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.GameTimer,
			new byte[11]
			{
				53, 98, 48, 48, 50, 54, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.GameTimerSettingSelection,
			new byte[11]
			{
				53, 98, 48, 48, 50, 54, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.GameTimerCounter1,
			new byte[11]
			{
				53, 98, 48, 48, 50, 54, 50, 48, 48, 48,
				13
			}
		},
		{
			CommandType.GameTimerCounter2,
			new byte[11]
			{
				53, 98, 48, 48, 50, 54, 50, 48, 48, 48,
				13
			}
		},
		{
			CommandType.GameTimerCounter3,
			new byte[11]
			{
				53, 98, 48, 48, 50, 54, 50, 48, 48, 48,
				13
			}
		},
		{
			CommandType.GameTimerCounter4,
			new byte[11]
			{
				53, 98, 48, 48, 50, 54, 50, 48, 48, 48,
				13
			}
		},
		{
			CommandType.GameTimerCounterLoc,
			new byte[11]
			{
				53, 98, 48, 48, 50, 54, 51, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Crosshair,
			new byte[11]
			{
				53, 98, 48, 48, 50, 55, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.AdaptiveSync,
			new byte[11]
			{
				53, 98, 48, 48, 50, 56, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.GameLatencyFree,
			new byte[11]
			{
				53, 98, 48, 48, 50, 57, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.ScreenSize,
			new byte[11]
			{
				53, 98, 48, 48, 50, 58, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Perfessional,
			new byte[11]
			{
				53, 98, 48, 48, 51, 48, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.EyeCare,
			new byte[11]
			{
				53, 98, 48, 48, 51, 49, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.ImageAntiBlur,
			new byte[11]
			{
				53, 98, 48, 48, 50, 51, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.ContrastEnhance,
			new byte[11]
			{
				53, 98, 48, 48, 51, 52, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Brightness,
			new byte[11]
			{
				53, 98, 48, 48, 52, 48, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Contrast,
			new byte[11]
			{
				53, 98, 48, 48, 52, 49, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Sharpness,
			new byte[11]
			{
				53, 98, 48, 48, 52, 50, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.ColorTemperature,
			new byte[11]
			{
				53, 98, 48, 48, 52, 51, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.ColorR,
			new byte[11]
			{
				53, 98, 48, 48, 52, 51, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.ColorG,
			new byte[11]
			{
				53, 98, 48, 48, 52, 51, 50, 48, 48, 48,
				13
			}
		},
		{
			CommandType.ColorB,
			new byte[11]
			{
				53, 98, 48, 48, 52, 51, 51, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Color,
			new byte[11]
			{
				53, 98, 48, 48, 52, 51, 52, 48, 48, 48,
				13
			}
		},
		{
			CommandType.InputSource,
			new byte[11]
			{
				53, 98, 48, 48, 53, 48, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PIPPBPOff,
			new byte[11]
			{
				53, 98, 48, 48, 54, 48, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PBPSource,
			new byte[11]
			{
				53, 98, 48, 48, 54, 49, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PIPSource,
			new byte[11]
			{
				53, 98, 48, 48, 54, 50, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PIPSize,
			new byte[11]
			{
				53, 98, 48, 48, 54, 51, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PIPLoc,
			new byte[11]
			{
				53, 98, 48, 48, 54, 52, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Language,
			new byte[11]
			{
				53, 98, 48, 48, 56, 48, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Transparency,
			new byte[11]
			{
				53, 98, 48, 48, 56, 49, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.OSDTimeOut,
			new byte[11]
			{
				53, 98, 48, 48, 56, 50, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Reset,
			new byte[11]
			{
				53, 98, 48, 48, 56, 52, 48, 48, 48, 49,
				13
			}
		},
		{
			CommandType.NaviKeyUp,
			new byte[11]
			{
				53, 98, 48, 48, 57, 48, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.NaviKeyDown,
			new byte[11]
			{
				53, 98, 48, 48, 57, 49, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.NaviKeyLeft,
			new byte[11]
			{
				53, 98, 48, 48, 57, 50, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.NaviKeyRight,
			new byte[11]
			{
				53, 98, 48, 48, 57, 51, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.CrosshairEnable,
			new byte[11]
			{
				53, 98, 48, 48, 50, 55, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.AudioSelect,
			new byte[11]
			{
				53, 98, 48, 48, 56, 53, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.SetSpecial,
			new byte[6] { 53, 98, 48, 48, 49, 101 }
		},
		{
			CommandType.SetSpecialGameTime,
			new byte[6] { 53, 98, 48, 48, 49, 102 }
		},
		{
			CommandType.PIPDisplaySwitch,
			new byte[11]
			{
				53, 98, 48, 48, 54, 53, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PIPAudioSwitch,
			new byte[11]
			{
				53, 98, 48, 48, 54, 54, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PIPSpecial,
			new byte[6] { 53, 98, 48, 48, 49, 103 }
		},
		{
			CommandType.ScreenSizeSpecial,
			new byte[6] { 53, 98, 48, 48, 49, 104 }
		},
		{
			CommandType.AspectRatio,
			new byte[11]
			{
				53, 98, 48, 48, 52, 52, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PowerOn,
			new byte[11]
			{
				53, 98, 48, 48, 49, 48, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.RGBLED,
			new byte[11]
			{
				53, 98, 48, 48, 56, 54, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PenDriverSwitch,
			new byte[11]
			{
				208, 98, 48, 48, 49, 48, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Nightvision,
			new byte[11]
			{
				53, 98, 48, 48, 50, 59, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.FourSourceAudioSwitch,
			new byte[11]
			{
				53, 98, 48, 48, 54, 59, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.ScreenAssistancePosition,
			new byte[6] { 53, 98, 48, 48, 50, 60 }
		},
		{
			CommandType.ScreenAssistancePositionReset,
			new byte[11]
			{
				53, 98, 48, 48, 50, 61, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.AlarmClockCustomPosition,
			new byte[6] { 53, 98, 48, 48, 50, 62 }
		},
		{
			CommandType.RefreshRateCustomPosition,
			new byte[6] { 53, 98, 48, 48, 50, 63 }
		},
		{
			CommandType.DeepSleep,
			new byte[11]
			{
				53, 98, 48, 48, 56, 56, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.ECOFriendly,
			new byte[11]
			{
				53, 98, 48, 48, 56, 57, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.AudioVolume,
			new byte[11]
			{
				53, 98, 48, 48, 56, 55, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Information,
			new byte[11]
			{
				53, 98, 48, 48, 56, 51, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.QuickCharger,
			new byte[11]
			{
				53, 98, 48, 48, 49, 49, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.AutoScan,
			new byte[11]
			{
				53, 98, 48, 48, 53, 49, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.HDMICEC,
			new byte[11]
			{
				53, 98, 48, 48, 56, 58, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PIPCustomPosition,
			new byte[6] { 53, 98, 48, 48, 54, 60 }
		},
		{
			CommandType.PBPMode,
			new byte[11]
			{
				53, 98, 48, 48, 54, 61, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.OptixScope,
			new byte[11]
			{
				53, 98, 48, 48, 50, 65, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.OptixScopeSize,
			new byte[11]
			{
				53, 98, 48, 48, 50, 65, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.OptixScopeRatio,
			new byte[11]
			{
				53, 98, 48, 48, 50, 65, 50, 48, 48, 48,
				13
			}
		},
		{
			CommandType.ECOMode,
			new byte[11]
			{
				53, 98, 48, 48, 56, 63, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.DPOverClocking,
			new byte[11]
			{
				53, 98, 48, 48, 56, 59, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.AutoBrightnessControl,
			new byte[11]
			{
				53, 98, 48, 48, 56, 60, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.AmbientRGBLight,
			new byte[11]
			{
				53, 98, 48, 48, 56, 60, 50, 48, 48, 48,
				13
			}
		},
		{
			CommandType.AutoBrightnessCustom,
			new byte[11]
			{
				53, 98, 48, 48, 56, 60, 51, 48, 48, 48,
				13
			}
		},
		{
			CommandType.SoundTune,
			new byte[11]
			{
				53, 98, 48, 48, 56, 61, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.KVM,
			new byte[11]
			{
				53, 98, 48, 48, 56, 62, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.SmartCrosshairColor,
			new byte[11]
			{
				53, 98, 48, 48, 50, 55, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PBPSource1,
			new byte[11]
			{
				53, 98, 48, 48, 54, 49, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PBPSource2,
			new byte[11]
			{
				53, 98, 48, 48, 54, 49, 50, 48, 48, 48,
				13
			}
		},
		{
			CommandType.HDMI2_1,
			new byte[11]
			{
				53, 98, 48, 48, 56, 64, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.LocalDimming,
			new byte[11]
			{
				53, 98, 48, 48, 52, 57, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.MysticLight,
			new byte[11]
			{
				53, 98, 48, 48, 56, 54, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.RGBBrightness,
			new byte[11]
			{
				53, 98, 48, 48, 55, 52, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.DisplayHDR,
			new byte[11]
			{
				53, 98, 48, 48, 52, 58, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.TypeCPDCharge,
			new byte[11]
			{
				53, 98, 48, 48, 56, 65, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PixelShift,
			new byte[11]
			{
				53, 98, 48, 48, 59, 48, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.StaticScreenDetection,
			new byte[11]
			{
				53, 98, 48, 48, 59, 50, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.StaticScreenDetectionStartin,
			new byte[11]
			{
				53, 98, 48, 48, 59, 50, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.StaticScreenDetectionTimerequired,
			new byte[11]
			{
				53, 98, 48, 48, 59, 50, 50, 48, 48, 48,
				13
			}
		},
		{
			CommandType.StaticScreenDetectionReducingLevel,
			new byte[11]
			{
				53, 98, 48, 48, 59, 50, 51, 48, 48, 48,
				13
			}
		},
		{
			CommandType.SetSpecialStaticScreenDetection,
			new byte[6] { 53, 98, 48, 48, 49, 110 }
		},
		{
			CommandType.HDMI1KVMSetting,
			new byte[11]
			{
				53, 98, 48, 48, 56, 62, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.HDMI2KVMSetting,
			new byte[11]
			{
				53, 98, 48, 48, 56, 62, 50, 48, 48, 48,
				13
			}
		},
		{
			CommandType.DPKVMSetting,
			new byte[11]
			{
				53, 98, 48, 48, 56, 62, 51, 48, 48, 48,
				13
			}
		},
		{
			CommandType.TypeCKVMSetting,
			new byte[11]
			{
				53, 98, 48, 48, 56, 62, 52, 48, 48, 48,
				13
			}
		},
		{
			CommandType.MultiLogoDetection,
			new byte[11]
			{
				53, 98, 48, 48, 59, 53, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.MultiLogoDetectionReducingLevel,
			new byte[11]
			{
				53, 98, 48, 48, 59, 53, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.TaskbarDetection,
			new byte[11]
			{
				53, 98, 48, 48, 59, 54, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.TaskbarDetectionReducingLevel,
			new byte[11]
			{
				53, 98, 48, 48, 59, 54, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.BoundaryDetection,
			new byte[11]
			{
				53, 98, 48, 48, 59, 55, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.BoundaryDetectionReducingLevel,
			new byte[11]
			{
				53, 98, 48, 48, 59, 55, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PBPCustomizeAdjustment,
			new byte[11]
			{
				53, 98, 48, 48, 54, 62, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.AI_Vision,
			new byte[11]
			{
				53, 98, 48, 48, 50, 66, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.ProtectNotice,
			new byte[11]
			{
				53, 98, 48, 48, 59, 57, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.HotkeyOptixScope,
			new byte[11]
			{
				53, 98, 48, 48, 50, 65, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.HotkeyOptixScopeSize,
			new byte[11]
			{
				53, 98, 48, 48, 50, 65, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.HotkeyOptixScopeRatio,
			new byte[11]
			{
				53, 98, 48, 48, 50, 65, 50, 48, 48, 48,
				13
			}
		},
		{
			CommandType.DSC,
			new byte[11]
			{
				53, 98, 48, 48, 50, 68, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.PowerLED,
			new byte[11]
			{
				53, 98, 48, 48, 56, 66, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.AIDualMode,
			new byte[11]
			{
				53, 98, 48, 48, 50, 69, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.V_SplitDetection,
			new byte[11]
			{
				53, 98, 48, 48, 59, 56, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.V_SplitDetectionReducingLevel,
			new byte[11]
			{
				53, 98, 48, 48, 59, 56, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.BrightnessUniformity,
			new byte[11]
			{
				53, 98, 48, 48, 52, 63, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.HaloDimming,
			new byte[11]
			{
				53, 98, 48, 48, 52, 65, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Saturation,
			new byte[11]
			{
				53, 98, 48, 48, 52, 59, 50, 48, 48, 48,
				13
			}
		},
		{
			CommandType.SaturationCMY,
			new byte[11]
			{
				53, 98, 48, 48, 52, 59, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.SaturationRGB,
			new byte[11]
			{
				53, 98, 48, 48, 52, 59, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Hue,
			new byte[11]
			{
				53, 98, 48, 48, 52, 60, 50, 48, 48, 48,
				13
			}
		},
		{
			CommandType.HueCMY,
			new byte[11]
			{
				53, 98, 48, 48, 52, 60, 49, 48, 48, 48,
				13
			}
		},
		{
			CommandType.HueRGB,
			new byte[11]
			{
				53, 98, 48, 48, 52, 60, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.Gamma,
			new byte[11]
			{
				53, 98, 48, 48, 52, 64, 48, 48, 48, 48,
				13
			}
		},
		{
			CommandType.SetAllFunc,
			new byte[6] { 53, 98, 48, 48, 49, 113 }
		},
		{
			CommandType.LocalDimming_Custom,
			new byte[11]
			{
				53, 98, 48, 48, 52, 57, 49, 48, 48, 48,
				13
			}
		}
	};

	public Dictionary<CommandType, byte[]> GetCmdDictionary = new Dictionary<CommandType, byte[]>
	{
		{
			CommandType.GamingMode,
			new byte[8] { 53, 56, 48, 48, 50, 48, 48, 13 }
		},
		{
			CommandType.BlackEqualizer,
			new byte[8] { 53, 56, 48, 48, 50, 49, 48, 13 }
		},
		{
			CommandType.ResponseTime,
			new byte[8] { 53, 56, 48, 48, 50, 50, 48, 13 }
		},
		{
			CommandType.MotionBlurFree,
			new byte[8] { 53, 56, 48, 48, 50, 51, 48, 13 }
		},
		{
			CommandType.HDCR,
			new byte[8] { 53, 56, 48, 48, 50, 52, 48, 13 }
		},
		{
			CommandType.FPSCounter,
			new byte[8] { 53, 56, 48, 48, 50, 53, 48, 13 }
		},
		{
			CommandType.FPSCounterLoc,
			new byte[8] { 53, 56, 48, 48, 50, 53, 49, 13 }
		},
		{
			CommandType.GameTimer,
			new byte[8] { 53, 56, 48, 48, 50, 54, 48, 13 }
		},
		{
			CommandType.GameTimerSettingSelection,
			new byte[8] { 53, 56, 48, 48, 50, 54, 49, 13 }
		},
		{
			CommandType.GameTimerCounter1,
			new byte[8] { 53, 56, 48, 48, 50, 54, 50, 13 }
		},
		{
			CommandType.GameTimerCounter2,
			new byte[8] { 53, 56, 48, 48, 50, 54, 50, 13 }
		},
		{
			CommandType.GameTimerCounter3,
			new byte[8] { 53, 56, 48, 48, 50, 54, 50, 13 }
		},
		{
			CommandType.GameTimerCounter4,
			new byte[8] { 53, 56, 48, 48, 50, 54, 50, 13 }
		},
		{
			CommandType.GameTimerCounterLoc,
			new byte[8] { 53, 56, 48, 48, 50, 54, 51, 13 }
		},
		{
			CommandType.Crosshair,
			new byte[8] { 53, 56, 48, 48, 50, 55, 48, 13 }
		},
		{
			CommandType.AdaptiveSync,
			new byte[8] { 53, 56, 48, 48, 50, 56, 48, 13 }
		},
		{
			CommandType.GameLatencyFree,
			new byte[8] { 53, 56, 48, 48, 50, 57, 48, 13 }
		},
		{
			CommandType.ScreenSize,
			new byte[8] { 53, 56, 48, 48, 50, 58, 48, 13 }
		},
		{
			CommandType.Perfessional,
			new byte[8] { 53, 56, 48, 48, 51, 48, 48, 13 }
		},
		{
			CommandType.EyeCare,
			new byte[8] { 53, 56, 48, 48, 51, 49, 48, 13 }
		},
		{
			CommandType.ImageAntiBlur,
			new byte[8] { 53, 56, 48, 48, 50, 51, 48, 13 }
		},
		{
			CommandType.ContrastEnhance,
			new byte[8] { 53, 56, 48, 48, 51, 52, 48, 13 }
		},
		{
			CommandType.Brightness,
			new byte[8] { 53, 56, 48, 48, 52, 48, 48, 13 }
		},
		{
			CommandType.Contrast,
			new byte[8] { 53, 56, 48, 48, 52, 49, 48, 13 }
		},
		{
			CommandType.Sharpness,
			new byte[8] { 53, 56, 48, 48, 52, 50, 48, 13 }
		},
		{
			CommandType.ColorTemperature,
			new byte[8] { 53, 56, 48, 48, 52, 51, 48, 13 }
		},
		{
			CommandType.ColorR,
			new byte[8] { 53, 56, 48, 48, 52, 51, 49, 13 }
		},
		{
			CommandType.ColorG,
			new byte[8] { 53, 56, 48, 48, 52, 51, 50, 13 }
		},
		{
			CommandType.ColorB,
			new byte[8] { 53, 56, 48, 48, 52, 51, 51, 13 }
		},
		{
			CommandType.Color,
			new byte[8] { 53, 56, 48, 48, 52, 51, 52, 13 }
		},
		{
			CommandType.InputSource,
			new byte[8] { 53, 56, 48, 48, 53, 48, 48, 13 }
		},
		{
			CommandType.PIPPBPOff,
			new byte[8] { 53, 56, 48, 48, 54, 48, 48, 13 }
		},
		{
			CommandType.PBPSource,
			new byte[8] { 53, 56, 48, 48, 54, 49, 48, 13 }
		},
		{
			CommandType.PIPSource,
			new byte[8] { 53, 56, 48, 48, 54, 50, 48, 13 }
		},
		{
			CommandType.PIPSize,
			new byte[8] { 53, 56, 48, 48, 54, 51, 48, 13 }
		},
		{
			CommandType.PIPLoc,
			new byte[8] { 53, 56, 48, 48, 54, 52, 48, 13 }
		},
		{
			CommandType.Language,
			new byte[8] { 53, 56, 48, 48, 56, 48, 48, 13 }
		},
		{
			CommandType.Transparency,
			new byte[8] { 53, 56, 48, 48, 56, 49, 48, 13 }
		},
		{
			CommandType.OSDTimeOut,
			new byte[8] { 53, 56, 48, 48, 56, 50, 48, 13 }
		},
		{
			CommandType.Reset,
			new byte[8] { 53, 56, 48, 48, 56, 52, 48, 13 }
		},
		{
			CommandType.NaviKeyUp,
			new byte[8] { 53, 56, 48, 48, 57, 48, 48, 13 }
		},
		{
			CommandType.NaviKeyDown,
			new byte[8] { 53, 56, 48, 48, 57, 49, 48, 13 }
		},
		{
			CommandType.NaviKeyLeft,
			new byte[8] { 53, 56, 48, 48, 57, 50, 48, 13 }
		},
		{
			CommandType.NaviKeyRight,
			new byte[8] { 53, 56, 48, 48, 57, 51, 48, 13 }
		},
		{
			CommandType.AudioSelect,
			new byte[8] { 53, 56, 48, 48, 56, 53, 48, 13 }
		},
		{
			CommandType.CurMode,
			new byte[8] { 53, 56, 48, 48, 49, 50, 48, 13 }
		},
		{
			CommandType.EDID,
			new byte[8] { 53, 56, 48, 48, 49, 51, 48, 13 }
		},
		{
			CommandType.Model,
			new byte[8] { 53, 56, 48, 48, 49, 52, 48, 13 }
		},
		{
			CommandType.AspectRatio,
			new byte[8] { 53, 56, 48, 48, 52, 51, 53, 13 }
		},
		{
			CommandType.UARTVersion,
			new byte[8] { 53, 56, 48, 48, 49, 53, 48, 13 }
		},
		{
			CommandType.FreeSyncStatus,
			new byte[8] { 53, 56, 48, 48, 49, 54, 48, 13 }
		},
		{
			CommandType.RefreshRateHz,
			new byte[8] { 53, 56, 48, 48, 49, 55, 48, 13 }
		},
		{
			CommandType.Nightvision,
			new byte[8] { 53, 56, 48, 48, 50, 59, 48, 13 }
		},
		{
			CommandType.P1Source,
			new byte[8] { 53, 56, 48, 48, 54, 53, 48, 13 }
		},
		{
			CommandType.P2Source,
			new byte[8] { 53, 56, 48, 48, 54, 54, 48, 13 }
		},
		{
			CommandType.P3Source,
			new byte[8] { 53, 56, 48, 48, 54, 55, 48, 13 }
		},
		{
			CommandType.P4Source,
			new byte[8] { 53, 56, 48, 48, 54, 56, 48, 13 }
		},
		{
			CommandType.HDR,
			new byte[8] { 53, 56, 48, 48, 49, 57, 48, 13 }
		},
		{
			CommandType.DeepSleep,
			new byte[8] { 53, 56, 48, 48, 56, 56, 48, 13 }
		},
		{
			CommandType.ECOFriendly,
			new byte[8] { 53, 56, 48, 48, 56, 57, 48, 13 }
		},
		{
			CommandType.QuickCharger,
			new byte[8] { 53, 56, 48, 48, 49, 56, 48, 13 }
		},
		{
			CommandType.Information,
			new byte[8] { 53, 56, 48, 48, 56, 51, 48, 13 }
		},
		{
			CommandType.AudioVolume,
			new byte[8] { 53, 56, 48, 48, 56, 55, 48, 13 }
		},
		{
			CommandType.AutoScan,
			new byte[8] { 53, 56, 48, 48, 53, 49, 48, 13 }
		},
		{
			CommandType.HDMICEC,
			new byte[8] { 53, 56, 48, 48, 56, 58, 48, 13 }
		},
		{
			CommandType.PBPMode,
			new byte[8] { 53, 56, 48, 48, 54, 61, 48, 13 }
		},
		{
			CommandType.OptixScope,
			new byte[8] { 53, 56, 48, 48, 50, 65, 48, 13 }
		},
		{
			CommandType.OptixScopeSize,
			new byte[8] { 53, 56, 48, 48, 50, 65, 49, 13 }
		},
		{
			CommandType.OptixScopeRatio,
			new byte[8] { 53, 56, 48, 48, 50, 65, 50, 13 }
		},
		{
			CommandType.ECOMode,
			new byte[8] { 53, 56, 48, 48, 56, 63, 48, 13 }
		},
		{
			CommandType.DPOverClocking,
			new byte[8] { 53, 56, 48, 48, 56, 59, 48, 13 }
		},
		{
			CommandType.AutoBrightnessControl,
			new byte[8] { 53, 56, 48, 48, 56, 60, 49, 13 }
		},
		{
			CommandType.AmbientRGBLight,
			new byte[8] { 53, 56, 48, 48, 56, 60, 50, 13 }
		},
		{
			CommandType.AutoBrightnessCustom,
			new byte[8] { 53, 56, 48, 48, 56, 60, 51, 13 }
		},
		{
			CommandType.SoundTune,
			new byte[8] { 53, 56, 48, 48, 56, 61, 48, 13 }
		},
		{
			CommandType.KVM,
			new byte[8] { 53, 56, 48, 48, 56, 62, 48, 13 }
		},
		{
			CommandType.SmartCrosshairColor,
			new byte[8] { 53, 56, 48, 48, 50, 55, 49, 13 }
		},
		{
			CommandType.PBPSource1,
			new byte[8] { 53, 56, 48, 48, 54, 49, 49, 13 }
		},
		{
			CommandType.PBPSource2,
			new byte[8] { 53, 56, 48, 48, 54, 49, 50, 13 }
		},
		{
			CommandType.PanelName,
			new byte[8] { 53, 56, 48, 48, 49, 63, 48, 13 }
		},
		{
			CommandType.HDMI2_1,
			new byte[8] { 53, 56, 48, 48, 56, 64, 48, 13 }
		},
		{
			CommandType.LocalDimming,
			new byte[8] { 53, 56, 48, 48, 52, 57, 48, 13 }
		},
		{
			CommandType.MysticLight,
			new byte[8] { 53, 56, 48, 48, 56, 54, 48, 13 }
		},
		{
			CommandType.RGBBrightness,
			new byte[8] { 53, 56, 48, 48, 55, 52, 48, 13 }
		},
		{
			CommandType.DisplayHDR,
			new byte[8] { 53, 56, 48, 48, 52, 58, 48, 13 }
		},
		{
			CommandType.TypeCPDCharge,
			new byte[8] { 53, 56, 48, 48, 56, 65, 48, 13 }
		},
		{
			CommandType.PixelShift,
			new byte[8] { 53, 56, 48, 48, 59, 48, 48, 13 }
		},
		{
			CommandType.StaticScreenDetection,
			new byte[8] { 53, 56, 48, 48, 59, 50, 48, 13 }
		},
		{
			CommandType.StaticScreenDetectionStartin,
			new byte[8] { 53, 56, 48, 48, 59, 50, 49, 13 }
		},
		{
			CommandType.StaticScreenDetectionTimerequired,
			new byte[8] { 53, 56, 48, 48, 59, 50, 50, 13 }
		},
		{
			CommandType.StaticScreenDetectionReducingLevel,
			new byte[8] { 53, 56, 48, 48, 59, 50, 51, 13 }
		},
		{
			CommandType.HDMI1KVMSetting,
			new byte[8] { 53, 56, 48, 48, 56, 62, 49, 13 }
		},
		{
			CommandType.HDMI2KVMSetting,
			new byte[8] { 53, 56, 48, 48, 56, 62, 50, 13 }
		},
		{
			CommandType.DPKVMSetting,
			new byte[8] { 53, 56, 48, 48, 56, 62, 51, 13 }
		},
		{
			CommandType.TypeCKVMSetting,
			new byte[8] { 53, 56, 48, 48, 56, 52, 49, 13 }
		},
		{
			CommandType.MultiLogoDetection,
			new byte[8] { 53, 56, 48, 48, 59, 53, 48, 13 }
		},
		{
			CommandType.MultiLogoDetectionReducingLevel,
			new byte[8] { 53, 56, 48, 48, 59, 53, 49, 13 }
		},
		{
			CommandType.TaskbarDetection,
			new byte[8] { 53, 56, 48, 48, 59, 54, 48, 13 }
		},
		{
			CommandType.TaskbarDetectionReducingLevel,
			new byte[8] { 53, 56, 48, 48, 59, 54, 49, 13 }
		},
		{
			CommandType.BoundaryDetection,
			new byte[8] { 53, 56, 48, 48, 59, 55, 48, 13 }
		},
		{
			CommandType.BoundaryDetectionReducingLevel,
			new byte[8] { 53, 56, 48, 48, 59, 55, 49, 13 }
		},
		{
			CommandType.AI_Vision,
			new byte[8] { 53, 56, 48, 48, 50, 66, 48, 13 }
		},
		{
			CommandType.ProtectNotice,
			new byte[8] { 53, 56, 48, 48, 59, 57, 48, 13 }
		},
		{
			CommandType.HotkeyOptixScope,
			new byte[8] { 53, 56, 48, 48, 50, 65, 48, 13 }
		},
		{
			CommandType.HotkeyOptixScopeSize,
			new byte[8] { 53, 56, 48, 48, 50, 65, 49, 13 }
		},
		{
			CommandType.HotkeyOptixScopeRatio,
			new byte[8] { 53, 56, 48, 48, 50, 65, 50, 13 }
		},
		{
			CommandType.DSC,
			new byte[8] { 53, 56, 48, 48, 50, 68, 48, 13 }
		},
		{
			CommandType.PowerLED,
			new byte[8] { 53, 56, 48, 48, 56, 66, 48, 13 }
		},
		{
			CommandType.PanelResolutionType,
			new byte[8] { 53, 56, 48, 48, 49, 59, 48, 13 }
		},
		{
			CommandType.AIDualMode,
			new byte[8] { 53, 56, 48, 48, 50, 69, 48, 13 }
		},
		{
			CommandType.V_SplitDetection,
			new byte[8] { 53, 56, 48, 48, 59, 56, 48, 13 }
		},
		{
			CommandType.V_SplitDetectionReducingLevel,
			new byte[8] { 53, 56, 48, 48, 59, 56, 49, 13 }
		},
		{
			CommandType.GetFWVersion,
			new byte[8] { 53, 56, 48, 48, 49, 60, 48, 13 }
		},
		{
			CommandType.BrightnessUniformity,
			new byte[8] { 53, 56, 48, 48, 52, 63, 48, 13 }
		},
		{
			CommandType.HaloDimming,
			new byte[8] { 53, 56, 48, 48, 52, 65, 48, 13 }
		},
		{
			CommandType.Saturation,
			new byte[8] { 53, 56, 48, 48, 52, 59, 50, 13 }
		},
		{
			CommandType.SaturationCMY,
			new byte[8] { 53, 56, 48, 48, 52, 59, 49, 13 }
		},
		{
			CommandType.SaturationRGB,
			new byte[8] { 53, 56, 48, 48, 52, 59, 48, 13 }
		},
		{
			CommandType.Hue,
			new byte[8] { 53, 56, 48, 48, 52, 60, 50, 13 }
		},
		{
			CommandType.HueCMY,
			new byte[8] { 53, 56, 48, 48, 52, 60, 49, 13 }
		},
		{
			CommandType.HueRGB,
			new byte[8] { 53, 56, 48, 48, 52, 60, 48, 13 }
		},
		{
			CommandType.Gamma,
			new byte[8] { 53, 56, 48, 48, 52, 64, 48, 13 }
		},
		{
			CommandType.GetAllFunc,
			new byte[8] { 53, 56, 48, 48, 60, 48, 48, 13 }
		},
		{
			CommandType.GetAllBeh,
			new byte[8] { 53, 56, 48, 48, 60, 49, 48, 13 }
		},
		{
			CommandType.LocalDimming_Custom,
			new byte[8] { 53, 56, 48, 48, 52, 57, 49, 13 }
		}
	};

	private int cards;

	private List<int> MonitorIDs = new List<int>();

	private ColorTemperatureStatus curColorStatus = ColorTemperatureStatus.None;

	private object lockObj = new object();

	private IntPtr hwnd = IntPtr.Zero;

	private int hModule;

	private int BaseCMDValue = 48;

	private int OnEndIndex = 9;

	private int ReturnValueNum = 3;

	private int longCMDheadlen = 6;

	private int longCMDCount;

	private int ModeBaseValue = 4;

	private int endCMD = 13;

	private int specialCMDLength = 25;

	private byte[] SetLongCMD = new byte[64];

	private List<MonitorDevice> MonitorStatusList = new List<MonitorDevice>();

	private List<byte> asciiByteArray = new List<byte>();

	private ASCIIEncoding asciiEncoding = new ASCIIEncoding();

	private int EDIDStartIndex = 7;

	private int EDIDEndIndex = 20;

	private string EDID;

	private List<string> EDIDBlackList = new List<string> { "\0\0\0\0\0\0\0\0\0\0\0\0\0", "?????????????", "0000000000000" };

	public static LibarayStatus status;

	private _Initial initial;

	private _Release release;

	private _SetCMD setCMD;

	private _GetCMD getCMD;

	private _SetID setID;

	private _GetID getID;

	private _GetICNumber getICNumber;

	private _LongCMD longCMD;

	public event EventHandler OnInitialDone;

	public event EventHandler OnGetModelFail;

	[DllImport("kernel32.dll")]
	private static extern int LoadLibrary([MarshalAs(UnmanagedType.LPStr)] string lpLibFileName);

	[DllImport("kernel32.dll")]
	private static extern IntPtr GetProcAddress(int hModule, [MarshalAs(UnmanagedType.LPStr)] string lpProcName);

	[DllImport("kernel32.dll")]
	private static extern bool FreeLibrary(int hModule);

	public bool Init()
	{
		bool flag = false;
		cards = 0;
		try
		{
			for (int i = 0; i < 3; i++)
			{
				try
				{
					Thread.Sleep(500);
					bool flag2 = false;
					if (!InitDll())
					{
						status = LibarayStatus.Release;
					}
					LogHelper.ConsoleLog("Init library start");
					lock (lockObj)
					{
						if (status == LibarayStatus.Initial)
						{
							flag = Convert.ToBoolean(getICNumber(out cards));
						}
					}
					LogHelper.ConsoleLog("Init library device number:" + cards);
					if (status == LibarayStatus.Initial)
					{
						lock (lockObj)
						{
							flag = Convert.ToBoolean(initial(0));
							LogHelper.ConsoleLog("Init library initial");
						}
					}
					if (flag)
					{
						bool allowEmptyDevice = true;
						if (i < 2)
						{
							allowEmptyDevice = false;
						}
						if (GetDeviceList(cards, allowEmptyDevice, out MonitorStatusList))
						{
							if (this.OnInitialDone != null)
							{
								this.OnInitialDone(null, null);
							}
							LogHelper.ConsoleLog("Init library initial done");
							break;
						}
						flag2 = true;
					}
					if (!(!flag || flag2))
					{
						continue;
					}
					try
					{
						MonitorStatusList.Clear();
					}
					catch
					{
					}
					ReleaseDll();
					if (i == 2)
					{
						if (this.OnGetModelFail != null)
						{
							this.OnGetModelFail(null, null);
						}
						LogHelper.ConsoleLog("Init library fail");
					}
					else
					{
						Thread.Sleep(5000);
					}
				}
				catch (AccessViolationException ex)
				{
					LogHelper.ConsoleLog("inside Init library AccessViolationException" + ex.Message);
					status = LibarayStatus.Release;
					ReleaseDll();
				}
				catch (Exception ex2)
				{
					LogHelper.ConsoleLog("inside Init library Exception" + ex2.Message);
					status = LibarayStatus.Release;
					ReleaseDll();
				}
			}
		}
		catch (AccessViolationException ex3)
		{
			LogHelper.ConsoleLog("outside Init library AccessViolationException" + ex3.Message);
			status = LibarayStatus.Release;
		}
		catch (Exception ex4)
		{
			LogHelper.ConsoleLog("outside Init library Exception" + ex4.Message);
			status = LibarayStatus.Release;
		}
		return true;
	}

	private bool GetDeviceList(int cards, bool allowEmptyDevice, out List<MonitorDevice> mntrStatusList)
	{
		bool result = false;
		mntrStatusList = new List<MonitorDevice>();
		for (int i = 0; i < cards; i++)
		{
			if (GetModelStatus(i, out var dev))
			{
				result = true;
			}
			else if (!allowEmptyDevice)
			{
				return false;
			}
			mntrStatusList.Add(dev);
		}
		return result;
	}

	private bool GetModelStatus(int idx, out MonitorDevice dev)
	{
		bool result = false;
		int value = 0;
		dev = new MonitorDevice(MonitorDevice.status.Release, idx, -1, 0);
		try
		{
			if (GetUartCommand(CommandType.Model, idx, out value, out var _))
			{
				result = true;
				int value2 = 0;
				string edid = string.Empty;
				GetUartCommand(CommandType.UARTVersion, idx, out value2, out var _);
				GetEDIDSN(idx, out edid);
				dev.model = value;
				dev.uartVersion = value2;
				dev.DeviceStatus = MonitorDevice.status.Initial;
				dev.edid = edid;
				LogHelper.ConsoleLog("Model Index:" + value);
			}
		}
		catch
		{
		}
		return result;
	}

	public bool InitMonitor(int number)
	{
		bool flag = false;
		if (MonitorStatusList[number].DeviceStatus == MonitorDevice.status.Initial)
		{
			if (this.OnInitialDone != null)
			{
				this.OnInitialDone(number, null);
			}
			return true;
		}
		try
		{
			for (int i = 0; i < 3; i++)
			{
				try
				{
					bool flag2 = false;
					if (status == LibarayStatus.Initial)
					{
						lock (lockObj)
						{
							flag = Convert.ToBoolean(initial(number));
						}
					}
					if (flag)
					{
						bool allowEmptyDevice = true;
						if (i < 2)
						{
							allowEmptyDevice = false;
						}
						if (GetDeviceList(cards, allowEmptyDevice, out MonitorStatusList))
						{
							if (this.OnInitialDone != null)
							{
								this.OnInitialDone(null, null);
							}
							break;
						}
						flag2 = true;
					}
					if (!(!flag || flag2))
					{
						continue;
					}
					try
					{
						MonitorStatusList.Clear();
					}
					catch
					{
					}
					ReleaseDll();
					if (i == 2)
					{
						if (this.OnGetModelFail != null)
						{
							this.OnGetModelFail(null, null);
						}
					}
					else
					{
						Thread.Sleep(5000);
					}
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
		return true;
	}

	public bool Release()
	{
		bool result = false;
		status = LibarayStatus.Release;
		try
		{
			MonitorStatusList.Clear();
			MonitorIDs.Clear();
			ReleaseDll();
		}
		catch (Exception ex)
		{
			LogHelper.ConsoleLog("inside Release library Exception" + ex.Message);
			status = LibarayStatus.Release;
		}
		return result;
	}

	public string GetEDID(int index)
	{
		return MonitorStatusList[index].edid;
	}

	public int GetMonitorNumber()
	{
		return cards;
	}

	public int GetMonitorID(int index)
	{
		int id = 0;
		lock (lockObj)
		{
			try
			{
				if (status == LibarayStatus.Initial)
				{
					getID(index, out id);
				}
			}
			catch
			{
			}
		}
		return id;
	}

	public List<int> GetMonitorModelList()
	{
		List<int> list = new List<int>();
		foreach (MonitorDevice monitorStatus in MonitorStatusList)
		{
			list.Add(monitorStatus.model);
		}
		return list;
	}

	public int GetUARTVersion(int index)
	{
		try
		{
			return MonitorStatusList[index].uartVersion;
		}
		catch
		{
			return 0;
		}
	}

	public Stack<int> NumberIn(int value)
	{
		if (value == 0)
		{
			return new Stack<int>();
		}
		Stack<int> stack = NumberIn(value / 10);
		stack.Push(value % 10);
		return stack;
	}

	public Stack<int> TenNumberIn(int value)
	{
		if (value == 0)
		{
			return new Stack<int>();
		}
		Stack<int> stack = TenNumberIn(value / 100);
		stack.Push(value % 100);
		return stack;
	}

	public Stack<int> HundredNumberIn(int value)
	{
		if (value == 0)
		{
			return new Stack<int>();
		}
		Stack<int> stack = HundredNumberIn(value / 1000);
		stack.Push(value % 1000);
		return stack;
	}

	public bool SendUartCommand(CommandType type, int value, int index)
	{
		lock (lockObj)
		{
			try
			{
				switch (type)
				{
				case CommandType.SetSpecial:
				case CommandType.SetSpecialGameTime:
				case CommandType.PIPSpecial:
				case CommandType.ScreenSizeSpecial:
				case CommandType.ScreenAssistancePosition:
				case CommandType.AlarmClockCustomPosition:
				case CommandType.RefreshRateCustomPosition:
				case CommandType.PIPCustomPosition:
				case CommandType.SetSpecialStaticScreenDetection:
				case CommandType.SetAllFunc:
					return SetSpecialCommand(type, value, index);
				default:
				{
					byte[] array = new byte[64];
					Array.Clear(array, 0, array.Count());
					longCMDCount = 0;
					byte[] array2 = SetCommandValue(type, value);
					for (int i = 0; i < array2.Count(); i++)
					{
						array[i] = array2[i];
					}
					if (status == LibarayStatus.Release)
					{
						return false;
					}
					MonitorMutex.Acquire();
					bool result = Convert.ToBoolean(setCMD(index, array));
					MonitorMutex.Release();
					Console.WriteLine(result + ":" + type.ToString() + " " + value);
					return result;
				}
				}
			}
			catch (AccessViolationException)
			{
				return false;
			}
			catch (Exception)
			{
				return false;
			}
		}
	}

	public void ClearSpecialCommandCount()
	{
		longCMDCount = 0;
	}

	private bool SetSpecialCommand(CommandType type, int value, int index)
	{
		try
		{
			if (longCMDCount == specialCMDLength)
			{
				SetLongCMD[longCMDCount] = (byte)endCMD;
				Console.WriteLine(type.ToString() + " :" + SetLongCMD[6].ToString("X2") + "," + SetLongCMD[7].ToString("X2") + "," + SetLongCMD[8].ToString("X2") + "," + SetLongCMD[9].ToString("X2") + "," + SetLongCMD[10].ToString("X2") + "," + SetLongCMD[11].ToString("X2") + "," + SetLongCMD[12].ToString("X2") + "," + SetLongCMD[13].ToString("X2") + ",");
				MonitorMutex.Acquire();
				int num = setCMD(index, SetLongCMD);
				MonitorMutex.Release();
				Console.WriteLine(type.ToString() + " :" + num);
				longCMDCount = 0;
			}
			else
			{
				if (longCMDCount == 0)
				{
					longCMDCount = longCMDheadlen;
					Array.Clear(SetLongCMD, 0, SetLongCMD.Count());
					for (int i = 0; i < SetCmdDictionary[type].Count(); i++)
					{
						SetLongCMD[i] = SetCmdDictionary[type][i];
					}
				}
				SetLongCMD[longCMDCount] = (byte)(value + BaseCMDValue);
				longCMDCount++;
			}
			return true;
		}
		catch (AccessViolationException)
		{
			return false;
		}
		catch
		{
			return false;
		}
	}

	private byte[] SetCommandValue(CommandType type, int value)
	{
		List<int> list = new List<int>();
		switch (type)
		{
		case CommandType.Color:
		case CommandType.SaturationRGB:
		case CommandType.SaturationCMY:
		case CommandType.HueRGB:
		case CommandType.HueCMY:
			list.AddRange(HundredNumberIn(value).ToArray());
			break;
		case CommandType.GameTimerCounter1:
		case CommandType.GameTimerCounter2:
		case CommandType.GameTimerCounter3:
		case CommandType.GameTimerCounter4:
			list.AddRange(TenNumberIn(value).ToArray());
			break;
		default:
			list.AddRange(NumberIn(value).ToArray());
			break;
		}
		byte[] array = new byte[SetCmdDictionary[type].Count()];
		Array.Copy(SetCmdDictionary[type], array, SetCmdDictionary[type].Count());
		int num = array.Count() - 2;
		switch (type)
		{
		case CommandType.BlackEqualizer:
		case CommandType.Brightness:
		case CommandType.Contrast:
		case CommandType.OSDTimeOut:
		case CommandType.GameTimerCounter1:
		case CommandType.ColorR:
		case CommandType.ColorG:
		case CommandType.ColorB:
		case CommandType.Color:
		case CommandType.GameTimerCounter2:
		case CommandType.GameTimerCounter3:
		case CommandType.GameTimerCounter4:
		case CommandType.NaviKeyUp:
		case CommandType.NaviKeyDown:
		case CommandType.NaviKeyLeft:
		case CommandType.NaviKeyRight:
		case CommandType.AutoBrightnessCustom:
		case CommandType.RGBBrightness:
		case CommandType.HaloDimming:
		case CommandType.Saturation:
		case CommandType.SaturationRGB:
		case CommandType.SaturationCMY:
		case CommandType.Hue:
		case CommandType.HueRGB:
		case CommandType.HueCMY:
		case CommandType.LocalDimming_Custom:
		{
			for (int i = 0; i < list.Count(); i++)
			{
				array[num - i] = (byte)(array[num - i] + list[i]);
			}
			break;
		}
		default:
			array[array.Count() - 2] = (byte)(array[array.Count() - 2] + value);
			break;
		}
		return array;
	}

	public bool GetUartCommand(CommandType type, int index, out int value, out byte[] cmdbyte)
	{
		lock (lockObj)
		{
			try
			{
				bool result = false;
				value = 0;
				cmdbyte = new byte[3];
				byte[] array = new byte[64];
				for (int i = 0; i < 3; i++)
				{
					bool flag = false;
					Array.Clear(array, 0, array.Count());
					for (int j = 0; j < GetCmdDictionary[type].Count(); j++)
					{
						array[j] = GetCmdDictionary[type][j];
					}
					if (status == LibarayStatus.Release)
					{
						return false;
					}
					MonitorMutex.Acquire();
					int value2 = getCMD(index, array);
					MonitorMutex.Release();
					result = Convert.ToBoolean(value2);
					cmdbyte[0] = array[7];
					cmdbyte[1] = array[8];
					cmdbyte[2] = array[9];
					value = GetReturnValue(type, value, array, index);
					if (array[0] != 53 || value < 0)
					{
						flag = true;
						Thread.Sleep(100);
						LogHelper.ConsoleLog("retry" + type);
					}
					if (!flag)
					{
						break;
					}
				}
				LogHelper.ConsoleLog("Get " + type.ToString() + " " + result + " Value:" + value + "Header:" + array[0] + "R/W:" + array[1] + "CMD7:" + array[7] + "CMD8:" + array[8] + "CMD9:" + array[9]);
				Console.WriteLine("Get " + type.ToString() + " " + result + " Value:" + value);
				return result;
			}
			catch (AccessViolationException)
			{
				value = 0;
				cmdbyte = new byte[3];
				return false;
			}
			catch (Exception)
			{
				value = 0;
				cmdbyte = new byte[3];
				return false;
			}
		}
	}

	public bool GetAllValueUartCommand(CommandType type, int index, out byte[] cmdbyte)
	{
		lock (lockObj)
		{
			try
			{
				bool result = false;
				byte[] array = new byte[64];
				cmdbyte = null;
				for (int i = 0; i < 3; i++)
				{
					bool flag = false;
					Array.Clear(array, 0, array.Count());
					for (int j = 0; j < GetCmdDictionary[type].Count(); j++)
					{
						array[j] = GetCmdDictionary[type][j];
					}
					if (status == LibarayStatus.Release)
					{
						return false;
					}
					MonitorMutex.Acquire();
					int value = getCMD(index, array);
					MonitorMutex.Release();
					result = Convert.ToBoolean(value);
					if (array[0] != 53)
					{
						flag = true;
						Thread.Sleep(100);
						LogHelper.ConsoleLog("retry" + type);
					}
					cmdbyte = array;
					if (!flag)
					{
						break;
					}
				}
				return result;
			}
			catch (AccessViolationException)
			{
				cmdbyte = new byte[1];
				return false;
			}
			catch (Exception)
			{
				cmdbyte = new byte[1];
				return false;
			}
		}
	}

	private bool GetEDIDSN(int index, out string edid)
	{
		lock (lockObj)
		{
			try
			{
				edid = string.Empty;
				byte[] array = new byte[64];
				Array.Clear(array, 0, array.Count());
				for (int i = 0; i < GetCmdDictionary[CommandType.EDID].Count(); i++)
				{
					array[i] = GetCmdDictionary[CommandType.EDID][i];
				}
				if (status == LibarayStatus.Release)
				{
					return false;
				}
				MonitorMutex.Acquire();
				int value = getCMD(index, array);
				MonitorMutex.Release();
				bool result = Convert.ToBoolean(value);
				edid = ByteToEDID(array);
				Console.WriteLine("Get EDID:" + edid);
				return result;
			}
			catch (AccessViolationException)
			{
				edid = string.Empty;
				return false;
			}
			catch (Exception)
			{
				edid = string.Empty;
				return false;
			}
		}
	}

	public string GetPanelName(int index)
	{
		lock (lockObj)
		{
			try
			{
				string text = string.Empty;
				byte[] array = new byte[64];
				Array.Clear(array, 0, array.Count());
				for (int i = 0; i < GetCmdDictionary[CommandType.PanelName].Count(); i++)
				{
					array[i] = GetCmdDictionary[CommandType.PanelName][i];
				}
				if (status == LibarayStatus.Release)
				{
					return string.Empty;
				}
				MonitorMutex.Acquire();
				int num = getCMD(index, array);
				MonitorMutex.Release();
				if (num == 1)
				{
					Convert.ToBoolean(num);
					text = ByteToString(array);
				}
				Console.WriteLine("Get PanelName:" + text);
				return text;
			}
			catch (AccessViolationException)
			{
				return string.Empty;
			}
			catch (Exception)
			{
				return string.Empty;
			}
		}
	}

	public string GetFWVersion(int index)
	{
		lock (lockObj)
		{
			try
			{
				string text = string.Empty;
				byte[] array = new byte[64];
				Array.Clear(array, 0, array.Count());
				for (int i = 0; i < GetCmdDictionary[CommandType.GetFWVersion].Count(); i++)
				{
					array[i] = GetCmdDictionary[CommandType.GetFWVersion][i];
				}
				if (status == LibarayStatus.Release)
				{
					return string.Empty;
				}
				MonitorMutex.Acquire();
				int num = getCMD(index, array);
				MonitorMutex.Release();
				if (num == 1)
				{
					Convert.ToBoolean(num);
					asciiByteArray.Clear();
					asciiByteArray.Add(array[7]);
					asciiByteArray.Add(array[8]);
					asciiByteArray.Add(array[9]);
					text = asciiEncoding.GetString(asciiByteArray.ToArray());
				}
				Console.WriteLine("Get FW version:" + text);
				return text;
			}
			catch (AccessViolationException)
			{
				return string.Empty;
			}
			catch (Exception)
			{
				return string.Empty;
			}
		}
	}

	public bool LongCMD(int index, ref byte[] buff, ref byte[] Getbuff, ref byte[] Behbuff)
	{
		lock (lockObj)
		{
			try
			{
				bool result = false;
				for (int i = 0; i < 2; i++)
				{
					bool flag = false;
					byte[] array = new byte[256];
					buff.CopyTo(array, 0);
					if (status == LibarayStatus.Release)
					{
						buff = null;
						return false;
					}
					Console.WriteLine("Set Long Command");
					for (int j = 0; j < array.Length; j++)
					{
						Console.WriteLine(j + " " + array[j].ToString("X2"));
					}
					MonitorMutex.Acquire();
					int num = longCMD(index, array);
					MonitorMutex.Release();
					result = Convert.ToBoolean(num);
					Console.WriteLine("SetLongCMD :" + DateTime.Now);
					if (array[0] != 53 || array[1] != 54 || array[2] != 48 || array[3] != 48 || array[4] != 43 || array[5] != 13)
					{
						flag = true;
						Thread.Sleep(2000);
					}
					if (num == 0)
					{
						flag = true;
						Thread.Sleep(2000);
					}
					else if (flag)
					{
						Thread.Sleep(2000);
					}
					if (!flag)
					{
						array.CopyTo(buff, 0);
						break;
					}
				}
				return result;
			}
			catch (AccessViolationException)
			{
				buff = null;
				Getbuff = null;
				return false;
			}
			catch (Exception)
			{
				buff = null;
				Getbuff = null;
				return false;
			}
		}
	}

	public bool GetLongCMD(int index, ref byte[] Getbuff, ref byte[] Behbuff, int delayTime)
	{
		lock (lockObj)
		{
			try
			{
				bool result = false;
				for (int i = 0; i < 4; i++)
				{
					bool flag = false;
					byte[] array = new byte[256];
					Getbuff.CopyTo(array, 0);
					if (status == LibarayStatus.Release)
					{
						Getbuff = null;
						return false;
					}
					MonitorMutex.Acquire();
					int num = longCMD(index, array);
					MonitorMutex.Release();
					result = Convert.ToBoolean(num);
					Console.WriteLine("GetLongCMD :" + DateTime.Now);
					if (array[0] != 53 || array[1] != 98 || array[2] != 48 || array[3] != 48 || array[4] != 49 || array[5] != 113)
					{
						flag = true;
						array = null;
						Thread.Sleep(1000);
					}
					if (num == 0)
					{
						flag = true;
						array = null;
						Thread.Sleep(1000);
					}
					else if (flag)
					{
						array = null;
						Thread.Sleep(1000);
					}
					if (!flag)
					{
						array.CopyTo(Getbuff, 0);
						Console.WriteLine("Get Long Command:");
						for (int j = 0; j < array.Length; j++)
						{
							Console.WriteLine(j + " " + array[j].ToString("X2"));
						}
						break;
					}
				}
				for (int k = 0; k < 4; k++)
				{
					bool flag2 = false;
					byte[] array2 = new byte[256];
					Behbuff.CopyTo(array2, 0);
					if (status == LibarayStatus.Release)
					{
						Behbuff = null;
						return false;
					}
					MonitorMutex.Acquire();
					int num2 = longCMD(index, array2);
					MonitorMutex.Release();
					result = Convert.ToBoolean(num2);
					Console.WriteLine("GetBehLongCMD :" + DateTime.Now);
					if (array2[0] != 53 || array2[1] != 98 || array2[2] != 48 || array2[3] != 48 || array2[4] != 60 || array2[5] != 49)
					{
						flag2 = true;
						array2 = null;
						Thread.Sleep(1000);
					}
					if (num2 == 0)
					{
						flag2 = true;
						array2 = null;
						Thread.Sleep(1000);
					}
					else if (flag2)
					{
						array2 = null;
						Thread.Sleep(1000);
					}
					if (!flag2)
					{
						array2.CopyTo(Behbuff, 0);
						break;
					}
				}
				return result;
			}
			catch (AccessViolationException)
			{
				Getbuff = null;
				Behbuff = null;
				return false;
			}
			catch (Exception)
			{
				Getbuff = null;
				Behbuff = null;
				return false;
			}
		}
	}

	private int GetReturnValue(CommandType type, int value, byte[] cmd, int index)
	{
		int num = 0;
		switch (type)
		{
		case CommandType.Color:
		case CommandType.SaturationRGB:
		case CommandType.SaturationCMY:
		case CommandType.HueRGB:
		case CommandType.HueCMY:
		{
			for (int k = 0; k < ReturnValueNum; k++)
			{
				num += (int)(Math.Pow(1000.0, k) * (double)(cmd[OnEndIndex - k] - BaseCMDValue));
			}
			break;
		}
		case CommandType.GameTimerCounter1:
		case CommandType.GameTimerCounter2:
		case CommandType.GameTimerCounter3:
		case CommandType.GameTimerCounter4:
		{
			for (int j = 0; j < ReturnValueNum; j++)
			{
				num += (int)(Math.Pow(100.0, j) * (double)(cmd[OnEndIndex - j] - BaseCMDValue));
			}
			break;
		}
		case CommandType.CurMode:
		{
			int num2 = cmd[OnEndIndex - 1] - BaseCMDValue;
			int num3 = cmd[OnEndIndex] - BaseCMDValue;
			Console.WriteLine(MonitorStatusList.Count);
			if (MonitorStatusList != null && MonitorStatusList.Count != 0)
			{
				try
				{
					ConvertFactory.Init(MonitorStatusList[index].model);
					num = ConvertFactory.ConvertCMDByteToValue(cmd, MonitorStatusList[index].uartVersion);
				}
				catch
				{
					switch (num2)
					{
					case 0:
						num = num3;
						break;
					case 1:
						num = ((num3 != 0) ? (num3 + ModeBaseValue) : 0);
						break;
					}
				}
			}
			else
			{
				switch (num2)
				{
				case 0:
					num = num3;
					break;
				case 1:
					num = ((num3 != 0) ? (num3 + ModeBaseValue) : 0);
					break;
				}
			}
			break;
		}
		case CommandType.EDID:
			EDID = ByteToEDID(cmd);
			break;
		case CommandType.UARTVersion:
		{
			int num4 = 7;
			if (cmd[num4] != 86)
			{
				value = 0;
				break;
			}
			List<byte> list = new List<byte>();
			list.Add(cmd[num4 + 1]);
			list.Add(cmd[num4 + 2]);
			num = Convert.ToInt32(asciiEncoding.GetString(list.ToArray()));
			break;
		}
		case CommandType.Crosshair:
		case CommandType.PIPPBPOff:
		case CommandType.Model:
			num += cmd[OnEndIndex] - BaseCMDValue;
			break;
		default:
		{
			for (int i = 0; i < ReturnValueNum; i++)
			{
				num += (int)(Math.Pow(10.0, i) * (double)(cmd[OnEndIndex - i] - BaseCMDValue));
			}
			break;
		}
		}
		value = num;
		return value;
	}

	private string ByteToEDID(byte[] cmd)
	{
		asciiByteArray.Clear();
		string empty = string.Empty;
		for (int i = EDIDStartIndex; i < EDIDEndIndex; i++)
		{
			asciiByteArray.Add(cmd[i]);
		}
		empty = asciiEncoding.GetString(asciiByteArray.ToArray());
		foreach (string eDIDBlack in EDIDBlackList)
		{
			if (empty.Equals(eDIDBlack))
			{
				empty = string.Empty;
				break;
			}
		}
		return empty;
	}

	private string ByteToString(byte[] cmd)
	{
		asciiByteArray.Clear();
		_ = string.Empty;
		for (int i = 0; i < cmd[7]; i++)
		{
			asciiByteArray.Add(cmd[8 + i]);
		}
		return asciiEncoding.GetString(asciiByteArray.ToArray());
	}

	private void SetColorTemperatureStatus(bool isUserMode)
	{
		if (isUserMode)
		{
			curColorStatus = ColorTemperatureStatus.User;
		}
		else
		{
			curColorStatus = ColorTemperatureStatus.None;
		}
	}

	private bool InitDll()
	{
		try
		{
			for (int i = 0; i < 3; i++)
			{
				lock (lockObj)
				{
					try
					{
						status = LibarayStatus.Release;
						if (hModule != 0)
						{
							return false;
						}
						Thread.Sleep(1000);
						hModule = LoadLibrary(AppDomain.CurrentDomain.BaseDirectory + "\\MSILedDll.dll");
						if (hModule == 0)
						{
							return false;
						}
						hwnd = GetProcAddress(hModule, "_Initial");
						initial = (_Initial)Marshal.GetDelegateForFunctionPointer(hwnd, typeof(_Initial));
						hwnd = GetProcAddress(hModule, "_SetCMD");
						setCMD = (_SetCMD)Marshal.GetDelegateForFunctionPointer(hwnd, typeof(_SetCMD));
						hwnd = GetProcAddress(hModule, "_GetCMD");
						getCMD = (_GetCMD)Marshal.GetDelegateForFunctionPointer(hwnd, typeof(_GetCMD));
						hwnd = GetProcAddress(hModule, "_GetICNumber");
						getICNumber = (_GetICNumber)Marshal.GetDelegateForFunctionPointer(hwnd, typeof(_GetICNumber));
						if (hwnd == IntPtr.Zero)
						{
							return false;
						}
						hwnd = GetProcAddress(hModule, "_LongCMD");
						longCMD = (_LongCMD)Marshal.GetDelegateForFunctionPointer(hwnd, typeof(_LongCMD));
						if (hwnd == IntPtr.Zero)
						{
							return false;
						}
						status = LibarayStatus.Initial;
						return true;
					}
					catch (Exception)
					{
						Thread.Sleep(300);
					}
				}
			}
			if (hModule == 0 || hwnd == IntPtr.Zero)
			{
				return false;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	private bool ReleaseDll()
	{
		lock (lockObj)
		{
			try
			{
				bool num = FreeLibrary(hModule);
				if (num)
				{
					hModule = 0;
				}
				return num;
			}
			catch
			{
				return false;
			}
		}
	}
}
