using System;
using System.Collections.Generic;
using System.Linq;
using GamingMonitor.SettingPage;
using GamingMonitor.TabPage.Profile.ModeType;

namespace GamingMonitor.TabPage.Profile.CombineCommand.Behavior.Model;

public class MPG271QR_QD_OLED_X50
{
	public static void MPRT_Behavior(ProfileInfo profile, int changeValue)
	{
		if (changeValue == 1)
		{
			profile.Gaming.AdaptiveSync.CmdValue = 0;
		}
	}

	public static void AdaptiveSync_Behavior(ProfileInfo profile, int changeValue)
	{
		if (changeValue == 1)
		{
			profile.Perfessional.ImageAntiBlur.CmdValue = 0;
			profile.Gaming.OptixScope.CmdValue = 0;
			profile.PIPPBP.PIPSwitch.CmdValue = 0;
			profile.PIPPBP.PBPSwitch.CmdValue = 0;
			if (profile.Gaming.DSC.CmdValue == 0)
			{
				profile.Image.Screensize_1610 = true;
			}
			profile.Image.Screensize_245 = true;
			profile.Image.ScreenSize.Enabled = true;
			profile.Gaming.DSC.Enabled = true;
			profile.Global.HDMI2_1.Enabled = true;
			profile.Global.HDMICEC.Enabled = true;
			profile.Image.DisplayHDR.Enabled = true;
			if (profile.Image.ScreenSize.CmdValue == 3 || profile.Image.ScreenSize.CmdValue == 7)
			{
				profile.Image.ScreenSize.CmdValue = 0;
			}
		}
	}

	public static void OptixScope_Behavior(ProfileInfo profile, int changeValue)
	{
		if (changeValue == 1)
		{
			profile.Gaming.AdaptiveSync.CmdValue = 0;
			profile.PIPPBP.PIPSwitch.CmdValue = 0;
			profile.PIPPBP.PBPSwitch.CmdValue = 0;
			if (profile.Gaming.DSC.CmdValue == 0)
			{
				profile.Image.Screensize_1610 = true;
			}
			profile.Image.Screensize_245 = true;
			profile.Image.ScreenSize.Enabled = true;
			profile.Gaming.DSC.Enabled = true;
			profile.Global.HDMI2_1.Enabled = true;
			profile.Global.HDMICEC.Enabled = true;
			profile.Image.DisplayHDR.Enabled = true;
		}
	}

	public static void PIPSwitch_Behavior(ProfileInfo profile, int changeValue)
	{
		switch (changeValue)
		{
		case 1:
			profile.PIPPBP.PBPSwitch.CmdValue = 0;
			profile.Gaming.AI_Vision.Enabled = true;
			profile.Gaming.AdaptiveSync.CmdValue = 0;
			profile.Gaming.OptixScope.CmdValue = 0;
			profile.Global.HDMICEC.CmdValue = 0;
			profile.Global.HDMICEC.Enabled = false;
			if (profile.Image.ScreenSize.CmdValue == 3 || profile.Image.ScreenSize.CmdValue == 5 || profile.Image.ScreenSize.CmdValue == 7)
			{
				profile.Image.ScreenSize.CmdValue = 0;
			}
			profile.Image.Screensize_11 = false;
			profile.Image.Screensize_1610 = false;
			profile.Image.Screensize_245 = false;
			profile.Gaming.DSC.CmdValue = 0;
			profile.Gaming.DSC.Enabled = false;
			profile.Global.HDMI2_1.Enabled = false;
			profile.Image.DisplayHDR.Enabled = false;
			break;
		case 0:
			profile.Image.Screensize_11 = true;
			profile.Image.Screensize_1610 = true;
			profile.Image.Screensize_245 = true;
			if (profile.PIPPBP.PBPSwitch.CmdValue == 0)
			{
				profile.Global.HDMICEC.Enabled = true;
				profile.Gaming.DSC.Enabled = true;
				profile.Global.HDMI2_1.Enabled = true;
				profile.Image.DisplayHDR.Enabled = true;
			}
			break;
		}
	}

	public static void PBPSwitch_Behavior(ProfileInfo profile, int changeValue)
	{
		switch (changeValue)
		{
		case 1:
			profile.PIPPBP.PIPSwitch.CmdValue = 0;
			profile.Image.Screensize_11 = true;
			profile.Image.Screensize_1610 = true;
			profile.Image.Screensize_245 = true;
			profile.Gaming.AdaptiveSync.CmdValue = 0;
			profile.Gaming.OptixScope.CmdValue = 0;
			profile.Global.HDMICEC.CmdValue = 0;
			profile.Global.HDMICEC.Enabled = false;
			profile.Image.ScreenSize.CmdValue = 0;
			profile.Image.ScreenSize.Enabled = false;
			profile.Gaming.DSC.CmdValue = 0;
			profile.Gaming.DSC.Enabled = false;
			profile.Global.HDMI2_1.Enabled = false;
			profile.Image.DisplayHDR.Enabled = false;
			break;
		case 0:
			profile.Image.ScreenSize.Enabled = true;
			if (profile.PIPPBP.PIPSwitch.CmdValue == 0)
			{
				profile.Global.HDMICEC.Enabled = true;
				profile.Gaming.DSC.Enabled = true;
				profile.Global.HDMI2_1.Enabled = true;
				profile.Image.DisplayHDR.Enabled = true;
			}
			break;
		}
	}

	public static void PBPCustom_Behavior(ProfileInfo profile, int changeValue)
	{
		if (changeValue == 2)
		{
			if (profile.PIPPBP.PBPSwitch.CmdValue == 1)
			{
				profile.Gaming.AI_Vision.Enabled = false;
			}
			if (profile.PIPPBP.PBPSwitch.CmdValue == 0)
			{
				profile.Gaming.AI_Vision.Enabled = true;
			}
		}
		else if (changeValue < 2)
		{
			profile.Gaming.AI_Vision.Enabled = true;
		}
	}

	public static void DSC_Behavior(ProfileInfo profile, int changeValue)
	{
		switch (changeValue)
		{
		case 1:
			profile.PIPPBP.PIPSwitch.CmdValue = 0;
			profile.PIPPBP.PBPSwitch.CmdValue = 0;
			profile.PIPPBP.PIPPBPOff.Enabled = false;
			if (profile.Image.ScreenSize.CmdValue == 5)
			{
				profile.Image.ScreenSize.CmdValue = 0;
			}
			profile.Image.Screensize_1610 = false;
			profile.Image.Screensize_245 = true;
			profile.Image.ScreenSize.Enabled = true;
			profile.Global.HDMI2_1.Enabled = true;
			profile.Global.HDMICEC.Enabled = true;
			profile.Image.DisplayHDR.Enabled = true;
			break;
		case 0:
			profile.PIPPBP.PIPPBPOff.Enabled = true;
			profile.Image.Screensize_1610 = true;
			break;
		}
	}

	public static void Mode_Behavior(ProfileInfo profile, int changeValue)
	{
		byte value = (byte)(changeValue + 48);
		switch (ConvertFactory.GetInstance().ConvertUARTToMode(value))
		{
		case PageFactory.ModeType.FPS:
			profile.Image.Saturation.Enabled = false;
			break;
		case PageFactory.ModeType.BlackWhite:
			profile.Image.Saturation.Enabled = false;
			profile.Image.SixAxisColorR.Enabled = false;
			profile.Image.SixAxisColorG.Enabled = false;
			profile.Image.SixAxisColorB.Enabled = false;
			profile.Image.SixAxisColorC.Enabled = false;
			profile.Image.SixAxisColorM.Enabled = false;
			profile.Image.SixAxisColorY.Enabled = false;
			break;
		case PageFactory.ModeType.HDR:
		case PageFactory.ModeType.AdobeRGB:
		case PageFactory.ModeType.DisplayP3:
			profile.Gaming.AILightSensor.CmdValue = 0;
			profile.Gaming.AILightSensor.Enabled = false;
			profile.Gaming.AIBrightness.CmdValue = 0;
			profile.Gaming.AIBrightness.Enabled = false;
			profile.Image.Contrast.Enabled = false;
			profile.Image.Saturation.Enabled = false;
			profile.Image.SixAxisColorR.Enabled = false;
			profile.Image.SixAxisColorG.Enabled = false;
			profile.Image.SixAxisColorB.Enabled = false;
			profile.Image.SixAxisColorC.Enabled = false;
			profile.Image.SixAxisColorM.Enabled = false;
			profile.Image.SixAxisColorY.Enabled = false;
			profile.Image.ColorTemperatureCustomEnable = false;
			break;
		default:
			profile.Gaming.AILightSensor.Enabled = true;
			profile.Gaming.AIBrightness.Enabled = true;
			if (profile.Gaming.AILightSensor.CmdValue == 0)
			{
				profile.Image.Contrast.Enabled = true;
			}
			profile.Image.Saturation.Enabled = true;
			profile.Image.SixAxisColorR.Enabled = true;
			profile.Image.SixAxisColorG.Enabled = true;
			profile.Image.SixAxisColorB.Enabled = true;
			profile.Image.SixAxisColorC.Enabled = true;
			profile.Image.SixAxisColorM.Enabled = true;
			profile.Image.SixAxisColorY.Enabled = true;
			profile.Image.ColorTemperatureCustomEnable = true;
			break;
		}
	}

	public static void AILightSensor_Behavior(ProfileInfo profile, List<ModeInfo> modeList, int changeValue)
	{
		if (changeValue == 1)
		{
			profile.Image.Contrast.Enabled = false;
			profile.Image.ColorTemperauter.Enabled = false;
			profile.Perfessional.EyeCare.Enabled = false;
			ModeInfo modeInfo = modeList.Find((ModeInfo m) => m.Type == PageFactory.ModeType.HDR);
			if (modeInfo != null)
			{
				modeInfo.Enabled = false;
			}
			modeInfo = modeList.Find((ModeInfo m) => m.Type == PageFactory.ModeType.DisplayP3);
			if (modeInfo != null)
			{
				modeInfo.Enabled = false;
			}
			modeInfo = modeList.Find((ModeInfo m) => m.Type == PageFactory.ModeType.AdobeRGB);
			if (modeInfo != null)
			{
				modeInfo.Enabled = false;
			}
			return;
		}
		if (profile.Type != PageFactory.ModeType.HDR && profile.Type != PageFactory.ModeType.AdobeRGB && profile.Type != PageFactory.ModeType.DisplayP3)
		{
			profile.Image.Contrast.Enabled = true;
		}
		profile.Image.ColorTemperauter.Enabled = true;
		profile.Perfessional.EyeCare.Enabled = true;
		ModeInfo modeInfo2 = modeList.Find((ModeInfo m) => m.Type == PageFactory.ModeType.HDR);
		if (modeInfo2 != null)
		{
			modeInfo2.Enabled = true;
		}
		modeInfo2 = modeList.Find((ModeInfo m) => m.Type == PageFactory.ModeType.DisplayP3);
		if (modeInfo2 != null)
		{
			modeInfo2.Enabled = true;
		}
		modeInfo2 = modeList.Find((ModeInfo m) => m.Type == PageFactory.ModeType.AdobeRGB);
		if (modeInfo2 != null)
		{
			modeInfo2.Enabled = true;
		}
	}

	public static void AIBrightness_Behavior(ProfileInfo profile, int changeValue)
	{
		switch (changeValue)
		{
		case 1:
		case 2:
			profile.Gaming.AICareSensorAdaptiveDim.CmdValue = 0;
			profile.Image.Brightness.Enabled = false;
			break;
		case 0:
			profile.Image.Brightness.Enabled = true;
			break;
		}
	}

	public static void AdaptiveDim_Behavior(ProfileInfo profile, int changeValue)
	{
		if (changeValue == 1)
		{
			profile.Gaming.AIBrightness.CmdValue = 0;
			profile.Image.Brightness.Enabled = true;
		}
	}

	public static void AICareSensor_Behavior(ProfileInfo profile, int changeValue)
	{
		switch (changeValue)
		{
		case 1:
			profile.Gaming.AICareSensorActiveMode.Enabled = true;
			if (profile.Gaming.AICareSensorActiveMode.CmdValue == 1)
			{
				profile.Gaming.AICareSensorLoL.Enabled = true;
				profile.Gaming.LOLTimeSetting.Enabled = true;
				profile.Gaming.AICareSensorWoA.Enabled = true;
				profile.Gaming.WOATimeSetting.Enabled = true;
				profile.Gaming.AICareSensorAdaptiveDim.Enabled = true;
			}
			break;
		case 0:
			profile.Gaming.AICareSensorActiveMode.Enabled = false;
			profile.Gaming.AICareSensorLoL.Enabled = false;
			profile.Gaming.LOLTimeSetting.Enabled = false;
			profile.Gaming.AICareSensorWoA.Enabled = false;
			profile.Gaming.WOATimeSetting.Enabled = false;
			profile.Gaming.AICareSensorAdaptiveDim.Enabled = false;
			break;
		}
	}

	public static void AICareSensorActiveMode_Behavior(ProfileInfo profile, int changeValue)
	{
		switch (changeValue)
		{
		case 1:
			if (profile.Gaming.AICareSensor.CmdValue == 1)
			{
				profile.Gaming.AICareSensorLoL.Enabled = true;
				profile.Gaming.LOLTimeSetting.Enabled = true;
				profile.Gaming.AICareSensorWoA.Enabled = true;
				profile.Gaming.WOATimeSetting.Enabled = true;
				profile.Gaming.AICareSensorAdaptiveDim.Enabled = true;
			}
			break;
		case 0:
			profile.Gaming.AICareSensorLoL.Enabled = false;
			profile.Gaming.LOLTimeSetting.Enabled = false;
			profile.Gaming.AICareSensorWoA.Enabled = false;
			profile.Gaming.WOATimeSetting.Enabled = false;
			profile.Gaming.AICareSensorAdaptiveDim.Enabled = false;
			break;
		}
	}

	public static bool CheckProfileModeInHDRCanChange(PageFactory.ModeType mode)
	{
		if ((uint)(mode - 8) <= 2u || mode == PageFactory.ModeType.BlackWhite)
		{
			return false;
		}
		return true;
	}

	public static void CheckKVMSetting(ProfileInfo newP, ProfileInfo savedP)
	{
		try
		{
			if (newP.Gaming.KVM_TypeC.CmdValue + newP.Gaming.KVM_Upstream.CmdValue != 15)
			{
				if (savedP.Gaming.KVM_TypeC.CmdValue + savedP.Gaming.KVM_Upstream.CmdValue != 15)
				{
					newP.Gaming.KVM_Upstream.CmdValue = 7;
					newP.Gaming.KVM_TypeC.CmdValue = 8;
				}
				else
				{
					newP.Gaming.KVM_Upstream.CmdValue = savedP.Gaming.KVM_Upstream.CmdValue;
					newP.Gaming.KVM_TypeC.CmdValue = savedP.Gaming.KVM_TypeC.CmdValue;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static bool SyncHotkeyValue(ProfileInfo profile, HotkeyUnit.HotkeyFunction hotkeyType, out bool isHotplug)
	{
		bool result = false;
		isHotplug = false;
		switch (hotkeyType)
		{
		case HotkeyUnit.HotkeyFunction.BrightnessIn:
			if (profile.Image.Brightness.Enabled && profile.Image.Brightness.CmdValue <= 99)
			{
				profile.Image.Brightness.CmdValue++;
				result = true;
			}
			break;
		case HotkeyUnit.HotkeyFunction.BrightnessDe:
			if (profile.Image.Brightness.Enabled && profile.Image.Brightness.CmdValue >= 1)
			{
				profile.Image.Brightness.CmdValue--;
				result = true;
			}
			break;
		case HotkeyUnit.HotkeyFunction.HDMICEC:
			if (profile.Global.HDMICEC.Enabled)
			{
				if (profile.Global.HDMICEC.CmdValue == 0)
				{
					profile.Global.HDMICEC.CmdValue = 1;
				}
				else
				{
					profile.Global.HDMICEC.CmdValue = 0;
				}
				result = true;
			}
			break;
		case HotkeyUnit.HotkeyFunction.InputSource:
			if (profile.Global.InputSource.CmdValue <= 2)
			{
				profile.Global.InputSource.CmdValue++;
			}
			else
			{
				profile.Global.InputSource.CmdValue = 0;
			}
			result = true;
			isHotplug = true;
			break;
		case HotkeyUnit.HotkeyFunction.FPSCounter:
			if (profile.Gaming.FPSCounter.CmdValue == 0)
			{
				profile.Gaming.FPSCounter.CmdValue = 1;
			}
			else
			{
				profile.Gaming.FPSCounter.CmdValue = 0;
			}
			result = true;
			break;
		case HotkeyUnit.HotkeyFunction.GameTimerOn:
			profile.Gaming.GameTimer.CmdValue = 1;
			result = true;
			break;
		case HotkeyUnit.HotkeyFunction.GameTimerOff:
			profile.Gaming.GameTimer.CmdValue = 0;
			result = true;
			break;
		case HotkeyUnit.HotkeyFunction.SmartCrosshair:
			if (profile.Gaming.AICrosshairSwitch.CmdValue == 0)
			{
				profile.Gaming.AICrosshairSwitch.CmdValue = 1;
			}
			else
			{
				profile.Gaming.AICrosshairSwitch.CmdValue = 0;
			}
			result = true;
			break;
		case HotkeyUnit.HotkeyFunction.OptixScope:
			if (profile.Gaming.OptixScope.Enabled)
			{
				if (profile.Gaming.OptixScope.CmdValue == 0)
				{
					profile.Gaming.OptixScope.CmdValue = 1;
					OptixScope_Behavior(profile, 1);
					isHotplug = true;
				}
				else
				{
					profile.Gaming.OptixScope.CmdValue = 0;
				}
				result = true;
			}
			break;
		case HotkeyUnit.HotkeyFunction.OptixScopeRatio:
			if (profile.Gaming.OptixScope.Enabled)
			{
				if (profile.Gaming.OptixScope.CmdValue == 0)
				{
					profile.Gaming.OptixScope.CmdValue = 1;
					OptixScope_Behavior(profile, 1);
					isHotplug = true;
				}
				if (profile.Gaming.OptixScopeRatio.CmdValue <= 3)
				{
					profile.Gaming.OptixScopeRatio.CmdValue++;
				}
				else
				{
					profile.Gaming.OptixScopeRatio.CmdValue = 0;
				}
				result = true;
			}
			break;
		case HotkeyUnit.HotkeyFunction.InputSource_HDMI1:
			profile.Global.InputSource.CmdValue = 0;
			result = true;
			isHotplug = true;
			break;
		case HotkeyUnit.HotkeyFunction.InputSource_HDMI2:
			profile.Global.InputSource.CmdValue = 1;
			result = true;
			isHotplug = true;
			break;
		case HotkeyUnit.HotkeyFunction.InputSource_DP:
			profile.Global.InputSource.CmdValue = 2;
			result = true;
			isHotplug = true;
			break;
		case HotkeyUnit.HotkeyFunction.InputSource_TypeC:
			profile.Global.InputSource.CmdValue = 3;
			result = true;
			isHotplug = true;
			break;
		case HotkeyUnit.HotkeyFunction.DSCOn:
			if (profile.Gaming.DSC.Enabled)
			{
				profile.Gaming.DSC.CmdValue = 1;
				DSC_Behavior(profile, 1);
				result = true;
				isHotplug = true;
			}
			break;
		case HotkeyUnit.HotkeyFunction.DSCOff:
			if (profile.Gaming.DSC.Enabled)
			{
				profile.Gaming.DSC.CmdValue = 0;
				DSC_Behavior(profile, 0);
				result = true;
				isHotplug = true;
			}
			break;
		}
		return result;
	}

	public static int RemoteModeValueConvert(int value)
	{
		return value switch
		{
			0 => 1, 
			1 => 3, 
			2 => 4, 
			3 => 5, 
			4 => 6, 
			15 => 2, 
			16 => 7, 
			8 => 8, 
			9 => 9, 
			10 => 10, 
			_ => 0, 
		};
	}

	private static byte ConvertToByte(int value)
	{
		int num = 48;
		return Convert.ToByte(value + num);
	}

	private static Stack<int> NumberIn(int value)
	{
		if (value == 0)
		{
			Stack<int> stack = new Stack<int>();
			stack.Push(0);
			return stack;
		}
		Stack<int> stack2 = NumberIn(value / 10);
		stack2.Push(value % 10);
		return stack2;
	}

	private static void AddColorCMD(int[] posNums, ref byte[] buff, int offset)
	{
		int num = 3;
		for (int i = 0; i < num; i++)
		{
			int num2 = num - 1 - i;
			if (posNums.Count() > num2)
			{
				buff[offset + i] = ConvertToByte(posNums[num2]);
			}
			else
			{
				buff[offset + i] = 48;
			}
		}
	}

	private static void AddPositionCMD(int[] posNums, ref byte[] buff, int offset)
	{
		int num = 4;
		for (int i = 0; i < num; i++)
		{
			int num2 = num - 1 - i;
			if (posNums.Count() > num2)
			{
				buff[offset + i] = ConvertToByte(posNums[num2]);
			}
			else
			{
				buff[offset + i] = 48;
			}
		}
	}

	public static byte[] SetLongCommand(ProfileInfo profile)
	{
		byte[] buff = new byte[256];
		buff[0] = 53;
		buff[1] = 98;
		buff[2] = 48;
		buff[3] = 48;
		buff[4] = 49;
		buff[5] = 113;
		buff[6] = ConvertToByte(profile.Gaming.AICrosshairSwitch.CmdValue);
		buff[7] = ConvertToByte(profile.Gaming.Crosshair.CmdValue);
		buff[8] = ConvertToByte(profile.Gaming.AICrosshairColor.CmdValue);
		buff[12] = ConvertToByte(profile.Gaming.AICrosshairIconSize.CmdValue);
		int[] posNums = NumberIn(profile.Gaming.ScreenAssistancePX).ToArray();
		int[] posNums2 = NumberIn(profile.Gaming.ScreenAssistancePY).ToArray();
		AddPositionCMD(posNums, ref buff, 13);
		AddPositionCMD(posNums2, ref buff, 17);
		buff[21] = ConvertToByte(profile.Gaming.AI_Vision.CmdValue);
		buff[22] = ConvertToByte(profile.Gaming.AICareSensor.CmdValue);
		buff[23] = ConvertToByte(profile.Gaming.AICareSensorActiveMode.CmdValue);
		buff[24] = ConvertToByte(profile.Gaming.AICareSensorWoA.CmdValue);
		buff[25] = ConvertToByte(profile.Gaming.WOATimeSetting.CmdValue);
		buff[26] = ConvertToByte(profile.Gaming.AICareSensorLoL.CmdValue);
		buff[27] = ConvertToByte(profile.Gaming.LOLTimeSetting.CmdValue);
		buff[28] = ConvertToByte(profile.Gaming.AICareSensorAdaptiveDim.CmdValue);
		buff[29] = ConvertToByte(profile.Gaming.AIBrightness.CmdValue);
		buff[30] = ConvertToByte(profile.Gaming.AIBrightnessCustom.CmdValue);
		buff[31] = ConvertToByte(profile.Gaming.AILightSensor.CmdValue);
		buff[32] = ConvertToByte(profile.Gaming.KVM_Upstream.CmdValue);
		buff[33] = ConvertToByte(profile.Gaming.KVM_TypeC.CmdValue);
		buff[34] = ConvertToByte(profile.Perfessional.ImageAntiBlur.CmdValue);
		buff[35] = ConvertToByte(profile.Gaming.OptixScope.CmdValue);
		buff[36] = ConvertToByte(profile.Gaming.OptixScopeRatio.CmdValue);
		buff[37] = ConvertToByte(profile.Image.DisplayHDR.CmdValue);
		buff[38] = ConvertToByte(profile.Gaming.DSC.CmdValue);
		buff[39] = ConvertToByte(profile.Global.HDMI2_1.CmdValue);
		buff[40] = ConvertToByte(profile.Gaming.AdaptiveSync.CmdValue);
		buff[41] = ConvertToByte(profile.Gaming.GameTimer.CmdValue);
		buff[42] = ConvertToByte(profile.Gaming.GameMinTime1);
		buff[43] = ConvertToByte(profile.Gaming.GameSecTime1);
		buff[44] = ConvertToByte(profile.Gaming.GameMinTime2);
		buff[45] = ConvertToByte(profile.Gaming.GameSecTime2);
		buff[46] = ConvertToByte(profile.Gaming.GameMinTime3);
		buff[47] = ConvertToByte(profile.Gaming.GameSecTime3);
		buff[48] = ConvertToByte(profile.Gaming.GameMinTime4);
		buff[49] = ConvertToByte(profile.Gaming.GameSecTime4);
		buff[50] = ConvertToByte(profile.Gaming.GameTimerSelectedIndex);
		buff[51] = ConvertToByte(profile.Gaming.GameTimerCounterLoc.CmdValue);
		posNums = NumberIn(profile.Gaming.AlarmClockPX).ToArray();
		int[] posNums3 = NumberIn(profile.Gaming.AlarmClockPY).ToArray();
		AddPositionCMD(posNums, ref buff, 52);
		AddPositionCMD(posNums3, ref buff, 56);
		buff[60] = ConvertToByte(profile.Gaming.FPSCounter.CmdValue);
		buff[61] = ConvertToByte(profile.Gaming.FPSCounterLoc.CmdValue);
		posNums = NumberIn(profile.Gaming.RefreshRatePX).ToArray();
		int[] posNums4 = NumberIn(profile.Gaming.RefreshRatePY).ToArray();
		AddPositionCMD(posNums, ref buff, 62);
		AddPositionCMD(posNums4, ref buff, 66);
		buff[70] = ConvertToByte(profile.Image.ScreenSize.CmdValue);
		int value = ConvertFactory.GetInstance().ConvertModeTypeToIndex(profile.Type);
		buff[71] = ConvertToByte(value);
		buff[72] = ConvertToByte(profile.Image.Brightness.CmdValue);
		buff[73] = ConvertToByte(profile.Image.Contrast.CmdValue);
		buff[74] = ConvertToByte(profile.Image.Sharpness.CmdValue);
		buff[75] = ConvertToByte(profile.Perfessional.ContrastEnhance.CmdValue);
		buff[76] = ConvertToByte(profile.Image.ColorTemperauter.CmdValue);
		buff[77] = ConvertToByte(profile.Image.ColorR.CmdValue);
		buff[78] = ConvertToByte(profile.Image.ColorG.CmdValue);
		buff[79] = ConvertToByte(profile.Image.ColorB.CmdValue);
		buff[80] = ConvertToByte(profile.Perfessional.EyeCare.CmdValue);
		buff[81] = ConvertToByte(profile.Image.Saturation.CmdValue);
		buff[82] = ConvertToByte(profile.Image.SixAxisColorR.CmdValue);
		buff[83] = ConvertToByte(profile.Image.SixAxisColorG.CmdValue);
		buff[84] = ConvertToByte(profile.Image.SixAxisColorB.CmdValue);
		buff[85] = ConvertToByte(profile.Image.SixAxisColorC.CmdValue);
		buff[86] = ConvertToByte(profile.Image.SixAxisColorM.CmdValue);
		buff[87] = ConvertToByte(profile.Image.SixAxisColorY.CmdValue);
		buff[88] = ConvertToByte(profile.Image.Gamma.CmdValue);
		buff[89] = ConvertToByte(profile.Global.InputSource.CmdValue);
		buff[90] = ConvertToByte(profile.Global.TypeCPDCharge.CmdValue);
		buff[91] = ConvertToByte(profile.Global.Autoscan.CmdValue);
		buff[92] = ConvertToByte(profile.PIPPBP.PIPSwitch.CmdValue);
		buff[93] = ConvertToByte(profile.PIPPBP.PIPSource.CmdValue);
		buff[94] = ConvertToByte(profile.PIPPBP.PIPSize.CmdValue);
		buff[95] = ConvertToByte(profile.PIPPBP.PIPRatio.CmdValue);
		buff[96] = ConvertToByte(profile.PIPPBP.PIPLoc.CmdValue);
		posNums = NumberIn(profile.PIPPBP.PIPPX).ToArray();
		int[] posNums5 = NumberIn(profile.PIPPBP.PIPPY).ToArray();
		AddPositionCMD(posNums, ref buff, 97);
		AddPositionCMD(posNums5, ref buff, 101);
		buff[105] = ConvertToByte(profile.PIPPBP.DisplaySwitch.CmdValue);
		buff[106] = ConvertToByte(profile.PIPPBP.AudioSwitch.CmdValue);
		buff[107] = ConvertToByte(profile.PIPPBP.PBPSwitch.CmdValue);
		buff[108] = ConvertToByte(profile.PIPPBP.PBPMode.CmdValue);
		buff[109] = ConvertToByte(profile.PIPPBP.PBPCustomizeAdjustment.CmdValue);
		buff[110] = ConvertToByte(profile.PIPPBP.PBPSource.CmdValue);
		buff[111] = ConvertToByte(profile.PIPPBP.DisplaySwitch.CmdValue);
		buff[112] = ConvertToByte(profile.PIPPBP.AudioSwitch.CmdValue);
		buff[113] = ConvertToByte(profile.MSIOLEDCare.PixelShift.CmdValue);
		buff[114] = ConvertToByte(profile.MSIOLEDCare.ProtectNotice.CmdValue);
		buff[115] = ConvertToByte(profile.MSIOLEDCare.StaticScreenDetection.CmdValue);
		buff[116] = ConvertToByte(profile.MSIOLEDCare.StaticScreenDetectionStartin.CmdValue);
		buff[117] = ConvertToByte(profile.MSIOLEDCare.StaticScreenDetectionTimerequired.CmdValue);
		buff[118] = ConvertToByte(profile.MSIOLEDCare.StaticScreenDetectionReducingLevel.CmdValue);
		buff[119] = ConvertToByte(profile.MSIOLEDCare.MultiLogoDetection.CmdValue);
		buff[120] = ConvertToByte(profile.MSIOLEDCare.MultiLogoDetectionReducingLevel.CmdValue);
		buff[121] = ConvertToByte(profile.MSIOLEDCare.TaskbarDetection.CmdValue);
		buff[122] = ConvertToByte(profile.MSIOLEDCare.TaskbarDetectionReducingLevel.CmdValue);
		buff[123] = ConvertToByte(profile.MSIOLEDCare.BoundaryDetection.CmdValue);
		buff[124] = ConvertToByte(profile.MSIOLEDCare.BoundaryDetectionReducingLevel.CmdValue);
		buff[125] = ConvertToByte(profile.MSIOLEDCare.V_SplitDetection.CmdValue);
		buff[126] = ConvertToByte(profile.MSIOLEDCare.V_SplitDetectionReducingLevel.CmdValue);
		buff[127] = ConvertToByte(profile.MSIOLEDCare.AutoDIMControl.CmdValue);
		buff[128] = ConvertToByte(profile.MSIOLEDCare.AutoDIMControlStartingSpeed.CmdValue);
		buff[129] = ConvertToByte(profile.MSIOLEDCare.AutoDIMControlReducingSpeed.CmdValue);
		buff[130] = ConvertToByte(profile.MSIOLEDCare.AutoDIMControlReducingLevel.CmdValue);
		buff[131] = ConvertToByte(profile.Global.PowerLED.CmdValue);
		buff[132] = ConvertToByte(profile.Global.MysticLight.CmdValue);
		buff[133] = ConvertToByte(profile.Global.RGBBrightness.CmdValue);
		posNums = NumberIn(profile.Global.OSDPositionX).ToArray();
		int[] posNums6 = NumberIn(profile.Global.OSDPositionY).ToArray();
		AddPositionCMD(posNums, ref buff, 134);
		AddPositionCMD(posNums6, ref buff, 138);
		buff[142] = ConvertToByte(profile.Global.OSDRotate.CmdValue);
		buff[143] = ConvertToByte(profile.Global.Transparency.CmdValue);
		buff[144] = ConvertToByte(profile.Global.OSDTimerOut.CmdValue);
		buff[145] = ConvertToByte(profile.Global.UltraLowPower.CmdValue);
		buff[146] = ConvertToByte(profile.Global.HDMICEC.CmdValue);
		buff[147] = ConvertToByte(profile.Global.FiveWayHotkeyUp.CmdValue);
		buff[148] = ConvertToByte(profile.Global.FiveWayHotkeyDown.CmdValue);
		buff[149] = ConvertToByte(profile.Global.FiveWayHotkeyLeft.CmdValue);
		buff[150] = ConvertToByte(profile.Global.FiveWayHotkeyRight.CmdValue);
		buff[151] = ConvertToByte(profile.Global.Information.CmdValue);
		AddColorCMD(NumberIn(profile.Gaming.AICrosshairColorR.CmdValue).ToArray(), ref buff, 152);
		AddColorCMD(NumberIn(profile.Gaming.AICrosshairColorG.CmdValue).ToArray(), ref buff, 155);
		AddColorCMD(NumberIn(profile.Gaming.AICrosshairColorB.CmdValue).ToArray(), ref buff, 158);
		buff[161] = 13;
		for (int i = 162; i <= 255; i++)
		{
			buff[i] = 0;
		}
		return buff;
	}
}
