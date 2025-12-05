using System;
using System.Collections.Generic;
using System.Linq;
using GamingMonitor.SettingPage;
using GamingMonitor.TabPage.Profile.CombineCommand.Behavior.Model;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile.CombineCommand;

public class Converter
{
	private static BaseCmd SetAllFuncCMDValue(int value, bool isEnable)
	{
		int cmdValue = 255;
		if (isEnable)
		{
			cmdValue = value;
		}
		return new BaseCmd
		{
			CmdType = CommandType.SetAllFunc,
			CmdValue = cmdValue
		};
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

	private static BaseCmd CreateLongCMD(CommandType type, int value)
	{
		return new BaseCmd
		{
			CmdType = type,
			CmdValue = value
		};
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

	public static byte[] SettingLongCommand(ProfileInfo profile, MonitorFactory.ModelType model)
	{
		return MPG271QR_QD_OLED_X50.SetLongCommand(profile);
	}

	private static byte ConvertToByte(int value)
	{
		int num = 48;
		return Convert.ToByte(value + num);
	}

	public static byte[] GettingLongCMD()
	{
		byte[] array = new byte[256];
		array[0] = 53;
		array[1] = 56;
		array[2] = 48;
		array[3] = 48;
		array[4] = 60;
		array[5] = 48;
		array[6] = 48;
		array[7] = 13;
		for (int i = 8; i <= 255; i++)
		{
			array[i] = 0;
		}
		return array;
	}

	public static byte[] GettingBehaviorLongCMD()
	{
		byte[] array = new byte[256];
		array[0] = 53;
		array[1] = 56;
		array[2] = 48;
		array[3] = 48;
		array[4] = 60;
		array[5] = 49;
		array[6] = 48;
		array[7] = 13;
		for (int i = 8; i <= 255; i++)
		{
			array[i] = 0;
		}
		return array;
	}

	private static int CheckUnDefineValue(byte value)
	{
		int num = value - 48;
		if (num < 0)
		{
			return 0;
		}
		return num;
	}

	private static int CheckUnMinTimeDefineValue(byte value)
	{
		int num = value - 48;
		if (num < 0)
		{
			return 0;
		}
		if (num > 99)
		{
			return 99;
		}
		return num;
	}

	private static int CheckUnSecTimeDefineValue(byte value)
	{
		int num = value - 48;
		if (num < 0)
		{
			return 0;
		}
		if (num > 59)
		{
			return 59;
		}
		return num;
	}

	public static void SyncDataToProfile(ProfileInfo profile, byte[] buff)
	{
		if (buff[0] == 53 && buff[1] == 98 && buff[2] == 48 && buff[3] == 48 && buff[4] == 49 && buff[5] == 113)
		{
			profile.Gaming.AICrosshairSwitch.CmdValue = CheckUnDefineValue(buff[6]);
			profile.Gaming.Crosshair.CmdValue = CheckUnDefineValue(buff[7]);
			profile.Gaming.AICrosshairColor.CmdValue = CheckUnDefineValue(buff[8]);
			profile.Gaming.AICrosshairIconSize.CmdValue = CheckUnDefineValue(buff[12]);
			profile.Gaming.ScreenAssistancePX = CheckUnDefineValue(buff[13]) * 1000 + CheckUnDefineValue(buff[14]) * 100 + CheckUnDefineValue(buff[15]) * 10 + CheckUnDefineValue(buff[16]);
			profile.Gaming.ScreenAssistancePY = CheckUnDefineValue(buff[17]) * 1000 + CheckUnDefineValue(buff[18]) * 100 + CheckUnDefineValue(buff[19]) * 10 + CheckUnDefineValue(buff[20]);
			profile.Gaming.AI_Vision.CmdValue = CheckUnDefineValue(buff[21]);
			profile.Gaming.AICareSensor.CmdValue = CheckUnDefineValue(buff[22]);
			if (profile.Gaming.AICareSensor.CmdValue == 1)
			{
				profile.Gaming.AICareSensorActiveMode.CmdValue = CheckUnDefineValue(buff[23]);
			}
			profile.Gaming.AICareSensorWoA.CmdValue = CheckUnDefineValue(buff[24]);
			profile.Gaming.WOATimeSetting.CmdValue = CheckUnDefineValue(buff[25]);
			profile.Gaming.AICareSensorLoL.CmdValue = CheckUnDefineValue(buff[26]);
			profile.Gaming.LOLTimeSetting.CmdValue = CheckUnDefineValue(buff[27]);
			profile.Gaming.AICareSensorAdaptiveDim.CmdValue = CheckUnDefineValue(buff[28]);
			profile.Gaming.AIBrightness.CmdValue = CheckUnDefineValue(buff[29]);
			profile.Gaming.AIBrightnessCustom.CmdValue = CheckUnDefineValue(buff[30]);
			profile.Gaming.AILightSensor.CmdValue = CheckUnDefineValue(buff[31]);
			profile.Gaming.KVM_Upstream.CmdValue = CheckUnDefineValue(buff[32]);
			profile.Gaming.KVM_TypeC.CmdValue = CheckUnDefineValue(buff[33]);
			profile.Perfessional.ImageAntiBlur.CmdValue = CheckUnDefineValue(buff[34]);
			profile.Gaming.OptixScope.CmdValue = CheckUnDefineValue(buff[35]);
			profile.Gaming.OptixScopeRatio.CmdValue = CheckUnDefineValue(buff[36]);
			profile.Image.DisplayHDR.CmdValue = CheckUnDefineValue(buff[37]);
			profile.Gaming.DSC.CmdValue = CheckUnDefineValue(buff[38]);
			profile.Global.HDMI2_1.CmdValue = CheckUnDefineValue(buff[39]);
			profile.Gaming.AdaptiveSync.CmdValue = CheckUnDefineValue(buff[40]);
			profile.Gaming.GameTimer.CmdValue = CheckUnDefineValue(buff[41]);
			profile.Gaming.GameMinTime1 = CheckUnMinTimeDefineValue(buff[42]);
			profile.Gaming.GameSecTime1 = CheckUnSecTimeDefineValue(buff[43]);
			profile.Gaming.GameMinTime2 = CheckUnMinTimeDefineValue(buff[44]);
			profile.Gaming.GameSecTime2 = CheckUnSecTimeDefineValue(buff[45]);
			profile.Gaming.GameMinTime3 = CheckUnMinTimeDefineValue(buff[46]);
			profile.Gaming.GameSecTime3 = CheckUnSecTimeDefineValue(buff[47]);
			profile.Gaming.GameMinTime4 = CheckUnMinTimeDefineValue(buff[48]);
			profile.Gaming.GameSecTime4 = CheckUnSecTimeDefineValue(buff[49]);
			profile.Gaming.GameTimerSelectedIndex = CheckUnDefineValue(buff[50]);
			profile.Gaming.GameTimerCounterLoc.CmdValue = CheckUnDefineValue(buff[51]);
			profile.Gaming.AlarmClockPX = CheckUnDefineValue(buff[52]) * 1000 + CheckUnDefineValue(buff[53]) * 100 + CheckUnDefineValue(buff[54]) * 10 + CheckUnDefineValue(buff[55]);
			profile.Gaming.AlarmClockPY = CheckUnDefineValue(buff[56]) * 1000 + CheckUnDefineValue(buff[57]) * 100 + CheckUnDefineValue(buff[58]) * 10 + CheckUnDefineValue(buff[59]);
			profile.Gaming.FPSCounter.CmdValue = CheckUnDefineValue(buff[60]);
			profile.Gaming.FPSCounterLoc.CmdValue = CheckUnDefineValue(buff[61]);
			profile.Gaming.RefreshRatePX = CheckUnDefineValue(buff[62]) * 1000 + CheckUnDefineValue(buff[63]) * 100 + CheckUnDefineValue(buff[64]) * 10 + CheckUnDefineValue(buff[65]);
			profile.Gaming.RefreshRatePY = CheckUnDefineValue(buff[66]) * 1000 + CheckUnDefineValue(buff[67]) * 100 + CheckUnDefineValue(buff[68]) * 10 + CheckUnDefineValue(buff[69]);
			profile.Image.ScreenSize.CmdValue = CheckUnDefineValue(buff[70]);
			profile.CurMode.CmdValue = CheckUnDefineValue(buff[71]);
			profile.Image.Brightness.CmdValue = CheckUnDefineValue(buff[72]);
			profile.Image.Contrast.CmdValue = CheckUnDefineValue(buff[73]);
			profile.Image.Sharpness.CmdValue = CheckUnDefineValue(buff[74]);
			profile.Perfessional.ContrastEnhance.CmdValue = CheckUnDefineValue(buff[75]);
			profile.Image.ColorTemperauter.CmdValue = CheckUnDefineValue(buff[76]);
			profile.Image.ColorR.CmdValue = CheckUnDefineValue(buff[77]);
			profile.Image.ColorG.CmdValue = CheckUnDefineValue(buff[78]);
			profile.Image.ColorB.CmdValue = CheckUnDefineValue(buff[79]);
			profile.Perfessional.EyeCare.CmdValue = CheckUnDefineValue(buff[80]);
			profile.Image.Saturation.CmdValue = CheckUnDefineValue(buff[81]);
			profile.Image.SixAxisColorR.CmdValue = CheckUnDefineValue(buff[82]);
			profile.Image.SixAxisColorG.CmdValue = CheckUnDefineValue(buff[83]);
			profile.Image.SixAxisColorB.CmdValue = CheckUnDefineValue(buff[84]);
			profile.Image.SixAxisColorC.CmdValue = CheckUnDefineValue(buff[85]);
			profile.Image.SixAxisColorM.CmdValue = CheckUnDefineValue(buff[86]);
			profile.Image.SixAxisColorY.CmdValue = CheckUnDefineValue(buff[87]);
			profile.Image.Gamma.CmdValue = CheckUnDefineValue(buff[88]);
			profile.Global.InputSource.CmdValue = CheckUnDefineValue(buff[89]);
			profile.Global.TypeCPDCharge.CmdValue = CheckUnDefineValue(buff[90]);
			profile.Global.Autoscan.CmdValue = CheckUnDefineValue(buff[91]);
			profile.PIPPBP.PIPSwitch.CmdValue = CheckUnDefineValue(buff[92]);
			profile.PIPPBP.PIPSource.CmdValue = CheckUnDefineValue(buff[93]);
			profile.PIPPBP.PIPSize.CmdValue = CheckUnDefineValue(buff[94]);
			profile.PIPPBP.PIPRatio.CmdValue = CheckUnDefineValue(buff[95]);
			profile.PIPPBP.PIPLoc.CmdValue = CheckUnDefineValue(buff[96]);
			profile.PIPPBP.PIPPX = CheckUnDefineValue(buff[97]) * 1000 + CheckUnDefineValue(buff[98]) * 100 + CheckUnDefineValue(buff[99]) * 10 + CheckUnDefineValue(buff[100]);
			profile.PIPPBP.PIPPY = CheckUnDefineValue(buff[101]) * 1000 + CheckUnDefineValue(buff[102]) * 100 + CheckUnDefineValue(buff[103]) * 10 + CheckUnDefineValue(buff[104]);
			profile.PIPPBP.AudioSwitch.CmdValue = 0;
			profile.PIPPBP.DisplaySwitch.CmdValue = 0;
			profile.PIPPBP.PBPSwitch.CmdValue = CheckUnDefineValue(buff[107]);
			profile.PIPPBP.PBPMode.CmdValue = CheckUnDefineValue(buff[108]);
			profile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 0;
			profile.PIPPBP.PBPSource.CmdValue = CheckUnDefineValue(buff[110]);
			profile.MSIOLEDCare.PixelShift.CmdValue = CheckUnDefineValue(buff[113]);
			profile.MSIOLEDCare.ProtectNotice.CmdValue = CheckUnDefineValue(buff[114]);
			profile.MSIOLEDCare.StaticScreenDetection.CmdValue = CheckUnDefineValue(buff[115]);
			profile.MSIOLEDCare.StaticScreenDetectionStartin.CmdValue = CheckUnDefineValue(buff[116]);
			profile.MSIOLEDCare.StaticScreenDetectionTimerequired.CmdValue = CheckUnDefineValue(buff[117]);
			profile.MSIOLEDCare.StaticScreenDetectionReducingLevel.CmdValue = CheckUnDefineValue(buff[118]);
			profile.MSIOLEDCare.MultiLogoDetection.CmdValue = CheckUnDefineValue(buff[119]);
			profile.MSIOLEDCare.MultiLogoDetectionReducingLevel.CmdValue = CheckUnDefineValue(buff[120]);
			profile.MSIOLEDCare.TaskbarDetection.CmdValue = CheckUnDefineValue(buff[121]);
			profile.MSIOLEDCare.TaskbarDetectionReducingLevel.CmdValue = CheckUnDefineValue(buff[122]);
			profile.MSIOLEDCare.BoundaryDetection.CmdValue = CheckUnDefineValue(buff[123]);
			profile.MSIOLEDCare.BoundaryDetectionReducingLevel.CmdValue = CheckUnDefineValue(buff[124]);
			profile.MSIOLEDCare.V_SplitDetection.CmdValue = CheckUnDefineValue(buff[125]);
			profile.MSIOLEDCare.V_SplitDetectionReducingLevel.CmdValue = CheckUnDefineValue(buff[126]);
			profile.MSIOLEDCare.AutoDIMControl.CmdValue = CheckUnDefineValue(buff[127]);
			profile.MSIOLEDCare.AutoDIMControlStartingSpeed.CmdValue = CheckUnDefineValue(buff[128]);
			profile.MSIOLEDCare.AutoDIMControlReducingSpeed.CmdValue = CheckUnDefineValue(buff[129]);
			profile.MSIOLEDCare.AutoDIMControlReducingLevel.CmdValue = CheckUnDefineValue(buff[130]);
			profile.Global.PowerLED.CmdValue = CheckUnDefineValue(buff[131]);
			profile.Global.MysticLight.CmdValue = CheckUnDefineValue(buff[132]);
			profile.Global.RGBBrightness.CmdValue = CheckUnDefineValue(buff[133]);
			profile.Global.OSDPositionX = CheckUnDefineValue(buff[134]) * 1000 + CheckUnDefineValue(buff[135]) * 100 + CheckUnDefineValue(buff[136]) * 10 + CheckUnDefineValue(buff[137]);
			profile.Global.OSDPositionY = CheckUnDefineValue(buff[138]) * 1000 + CheckUnDefineValue(buff[139]) * 100 + CheckUnDefineValue(buff[140]) * 10 + CheckUnDefineValue(buff[141]);
			profile.Global.OSDRotate.CmdValue = CheckUnDefineValue(buff[142]);
			profile.Global.Transparency.CmdValue = CheckUnDefineValue(buff[143]);
			profile.Global.OSDTimerOut.CmdValue = CheckUnDefineValue(buff[144]);
			profile.Global.UltraLowPower.CmdValue = CheckUnDefineValue(buff[145]);
			profile.Global.HDMICEC.CmdValue = CheckUnDefineValue(buff[146]);
			profile.Global.FiveWayHotkeyUp.CmdValue = CheckUnDefineValue(buff[147]);
			profile.Global.FiveWayHotkeyDown.CmdValue = CheckUnDefineValue(buff[148]);
			profile.Global.FiveWayHotkeyLeft.CmdValue = CheckUnDefineValue(buff[149]);
			profile.Global.FiveWayHotkeyRight.CmdValue = CheckUnDefineValue(buff[150]);
			profile.Global.Information.CmdValue = CheckUnDefineValue(buff[151]);
			profile.Gaming.AICrosshairColorR.CmdValue = CheckUnDefineValue(buff[152]) * 100 + CheckUnDefineValue(buff[153]) * 10 + CheckUnDefineValue(buff[154]);
			profile.Gaming.AICrosshairColorG.CmdValue = CheckUnDefineValue(buff[155]) * 100 + CheckUnDefineValue(buff[156]) * 10 + CheckUnDefineValue(buff[157]);
			profile.Gaming.AICrosshairColorB.CmdValue = CheckUnDefineValue(buff[158]) * 100 + CheckUnDefineValue(buff[159]) * 10 + CheckUnDefineValue(buff[160]);
		}
	}

	public static bool SyncDataBeforeSendLongCommand(MonitorFactory.ModelType model, ProfileInfo profile, byte[] getBuff, byte[] behBuff, int HDRStatus, out byte[] DisabledCommand)
	{
		DisabledCommand = null;
		bool result = false;
		if (getBuff[0] != 53 || getBuff[1] != 98 || getBuff[2] != 48 || getBuff[3] != 48 || getBuff[4] != 49 || getBuff[5] != 113)
		{
			return false;
		}
		if (HDRStatus == 1)
		{
			profile.Gaming.AI_Vision.CmdValue = CheckUnDefineValue(getBuff[21]);
			profile.Gaming.AICareSensorAdaptiveDim.CmdValue = CheckUnDefineValue(getBuff[28]);
			profile.Gaming.AIBrightness.CmdValue = CheckUnDefineValue(getBuff[29]);
			profile.Gaming.AIBrightnessCustom.CmdValue = CheckUnDefineValue(getBuff[30]);
			profile.Gaming.AILightSensor.CmdValue = CheckUnDefineValue(getBuff[31]);
			profile.Gaming.OptixScope.CmdValue = CheckUnDefineValue(getBuff[35]);
			profile.Gaming.OptixScopeRatio.CmdValue = CheckUnDefineValue(getBuff[36]);
			profile.Image.Brightness.CmdValue = CheckUnDefineValue(getBuff[72]);
			profile.Image.Contrast.CmdValue = CheckUnDefineValue(getBuff[73]);
			profile.Image.ColorTemperauter.CmdValue = CheckUnDefineValue(getBuff[76]);
			profile.Image.ColorR.CmdValue = CheckUnDefineValue(getBuff[77]);
			profile.Image.ColorG.CmdValue = CheckUnDefineValue(getBuff[78]);
			profile.Image.ColorB.CmdValue = CheckUnDefineValue(getBuff[79]);
			profile.Perfessional.EyeCare.CmdValue = CheckUnDefineValue(getBuff[80]);
			profile.Image.Saturation.CmdValue = CheckUnDefineValue(getBuff[81]);
			profile.Image.SixAxisColorR.CmdValue = CheckUnDefineValue(getBuff[82]);
			profile.Image.SixAxisColorG.CmdValue = CheckUnDefineValue(getBuff[83]);
			profile.Image.SixAxisColorB.CmdValue = CheckUnDefineValue(getBuff[84]);
			profile.Image.SixAxisColorC.CmdValue = CheckUnDefineValue(getBuff[85]);
			profile.Image.SixAxisColorM.CmdValue = CheckUnDefineValue(getBuff[86]);
			profile.Image.SixAxisColorY.CmdValue = CheckUnDefineValue(getBuff[87]);
			profile.Image.Gamma.CmdValue = CheckUnDefineValue(getBuff[88]);
			profile.PIPPBP.PIPSwitch.CmdValue = CheckUnDefineValue(getBuff[92]);
			profile.PIPPBP.PIPSource.CmdValue = CheckUnDefineValue(getBuff[93]);
			profile.PIPPBP.PIPSize.CmdValue = CheckUnDefineValue(getBuff[94]);
			profile.PIPPBP.PIPRatio.CmdValue = CheckUnDefineValue(getBuff[95]);
			profile.PIPPBP.PIPLoc.CmdValue = CheckUnDefineValue(getBuff[96]);
			profile.PIPPBP.PIPPX = CheckUnDefineValue(getBuff[97]) * 1000 + CheckUnDefineValue(getBuff[98]) * 100 + CheckUnDefineValue(getBuff[99]) * 10 + CheckUnDefineValue(getBuff[100]);
			profile.PIPPBP.PIPPY = CheckUnDefineValue(getBuff[101]) * 1000 + CheckUnDefineValue(getBuff[102]) * 100 + CheckUnDefineValue(getBuff[103]) * 10 + CheckUnDefineValue(getBuff[104]);
			profile.PIPPBP.AudioSwitch.CmdValue = 0;
			profile.PIPPBP.DisplaySwitch.CmdValue = 0;
			profile.PIPPBP.PBPSwitch.CmdValue = CheckUnDefineValue(getBuff[107]);
			profile.PIPPBP.PBPMode.CmdValue = CheckUnDefineValue(getBuff[108]);
			profile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 0;
			profile.PIPPBP.PBPSource.CmdValue = CheckUnDefineValue(getBuff[110]);
		}
		else
		{
			if (profile.Gaming.AI_Vision.CmdValue > 0 && profile.Gaming.AI_Vision.Enabled && CheckUnDefineValue(getBuff[107]) == 1 && CheckUnDefineValue(getBuff[108]) == 2)
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[21] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[108] = 48;
				result = true;
			}
			if (profile.Global.HDMICEC.CmdValue == 1 && profile.Global.HDMICEC.Enabled && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[146] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if (profile.Image.ScreenSize.CmdValue == 3)
			{
				if (behBuff[35] == 31)
				{
					if (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1)
					{
						if (DisabledCommand == null)
						{
							DisabledCommand = SettingLongCommand(profile, model);
						}
						DisabledCommand[70] = 48;
						DisabledCommand[107] = 48;
						DisabledCommand[92] = 48;
						result = true;
					}
				}
				else
				{
					profile.Image.ScreenSize.CmdValue = CheckUnDefineValue(getBuff[70]);
				}
			}
			if (profile.Image.ScreenSize.CmdValue == 5 && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1 || CheckUnDefineValue(getBuff[38]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[70] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				DisabledCommand[38] = 48;
				result = true;
			}
			if (profile.Image.ScreenSize.CmdValue == 7 && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[70] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if (profile.Gaming.DSC.CmdValue == 1 && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[38] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if (profile.Global.HDMI2_1.Enabled && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if (profile.Image.DisplayHDR.Enabled && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if ((profile.PIPPBP.PIPSwitch.CmdValue == 1 || profile.PIPPBP.PBPSwitch.CmdValue == 1) && CheckUnDefineValue(getBuff[38]) == 1)
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				DisabledCommand[38] = 48;
				DisabledCommand[40] = 48;
				result = true;
			}
		}
		if (behBuff[24] == 48)
		{
			profile.Perfessional.ImageAntiBlur.CmdValue = CheckUnDefineValue(getBuff[34]);
		}
		profile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 0;
		return result;
	}

	public static bool AIMenuSyncDataBeforeSendLongCommandByOtherDevice(MonitorFactory.ModelType model, ProfileInfo profile, byte[] getBuff, byte[] behBuff, int HDRStatus, out byte[] DisabledCommand)
	{
		DisabledCommand = null;
		bool result = false;
		if (getBuff[0] != 53 || getBuff[1] != 98 || getBuff[2] != 48 || getBuff[3] != 48 || getBuff[4] != 49 || getBuff[5] != 113)
		{
			return false;
		}
		if (HDRStatus == 1)
		{
			if (!MPG271QR_QD_OLED_X50.CheckProfileModeInHDRCanChange(profile.Type))
			{
				profile.Type = ConvertFactory.GetInstance().ConvertUARTToMode(getBuff[71]);
			}
			profile.Gaming.AI_Vision.CmdValue = CheckUnDefineValue(getBuff[21]);
			profile.Gaming.AICareSensorAdaptiveDim.CmdValue = CheckUnDefineValue(getBuff[28]);
			profile.Gaming.AIBrightness.CmdValue = CheckUnDefineValue(getBuff[29]);
			profile.Gaming.AIBrightnessCustom.CmdValue = CheckUnDefineValue(getBuff[30]);
			profile.Gaming.AILightSensor.CmdValue = CheckUnDefineValue(getBuff[31]);
			profile.Gaming.OptixScope.CmdValue = CheckUnDefineValue(getBuff[35]);
			profile.Gaming.OptixScopeRatio.CmdValue = CheckUnDefineValue(getBuff[36]);
			profile.Image.Brightness.CmdValue = CheckUnDefineValue(getBuff[72]);
			profile.Image.Contrast.CmdValue = CheckUnDefineValue(getBuff[73]);
			profile.Image.ColorTemperauter.CmdValue = CheckUnDefineValue(getBuff[76]);
			profile.Image.ColorR.CmdValue = CheckUnDefineValue(getBuff[77]);
			profile.Image.ColorG.CmdValue = CheckUnDefineValue(getBuff[78]);
			profile.Image.ColorB.CmdValue = CheckUnDefineValue(getBuff[79]);
			profile.Perfessional.EyeCare.CmdValue = CheckUnDefineValue(getBuff[80]);
			profile.Image.Saturation.CmdValue = CheckUnDefineValue(getBuff[81]);
			profile.Image.SixAxisColorR.CmdValue = CheckUnDefineValue(getBuff[82]);
			profile.Image.SixAxisColorG.CmdValue = CheckUnDefineValue(getBuff[83]);
			profile.Image.SixAxisColorB.CmdValue = CheckUnDefineValue(getBuff[84]);
			profile.Image.SixAxisColorC.CmdValue = CheckUnDefineValue(getBuff[85]);
			profile.Image.SixAxisColorM.CmdValue = CheckUnDefineValue(getBuff[86]);
			profile.Image.SixAxisColorY.CmdValue = CheckUnDefineValue(getBuff[87]);
			profile.Image.Gamma.CmdValue = CheckUnDefineValue(getBuff[88]);
			profile.PIPPBP.PIPSwitch.CmdValue = CheckUnDefineValue(getBuff[92]);
			profile.PIPPBP.PIPSource.CmdValue = CheckUnDefineValue(getBuff[93]);
			profile.PIPPBP.PIPSize.CmdValue = CheckUnDefineValue(getBuff[94]);
			profile.PIPPBP.PIPRatio.CmdValue = CheckUnDefineValue(getBuff[95]);
			profile.PIPPBP.PIPLoc.CmdValue = CheckUnDefineValue(getBuff[96]);
			profile.PIPPBP.PIPPX = CheckUnDefineValue(getBuff[97]) * 1000 + CheckUnDefineValue(getBuff[98]) * 100 + CheckUnDefineValue(getBuff[99]) * 10 + CheckUnDefineValue(getBuff[100]);
			profile.PIPPBP.PIPPY = CheckUnDefineValue(getBuff[101]) * 1000 + CheckUnDefineValue(getBuff[102]) * 100 + CheckUnDefineValue(getBuff[103]) * 10 + CheckUnDefineValue(getBuff[104]);
			profile.PIPPBP.AudioSwitch.CmdValue = 0;
			profile.PIPPBP.DisplaySwitch.CmdValue = 0;
			profile.PIPPBP.PBPSwitch.CmdValue = CheckUnDefineValue(getBuff[107]);
			profile.PIPPBP.PBPMode.CmdValue = CheckUnDefineValue(getBuff[108]);
			profile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 0;
			profile.PIPPBP.PBPSource.CmdValue = CheckUnDefineValue(getBuff[110]);
		}
		else
		{
			if (profile.Gaming.AI_Vision.CmdValue > 0 && profile.Gaming.AI_Vision.Enabled && CheckUnDefineValue(getBuff[107]) == 1 && CheckUnDefineValue(getBuff[108]) == 2)
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[21] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[108] = 48;
				result = true;
			}
			if (profile.Global.HDMICEC.CmdValue == 1 && profile.Global.HDMICEC.Enabled && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[146] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if (profile.Image.ScreenSize.CmdValue == 3)
			{
				if (behBuff[35] == 31)
				{
					if (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1)
					{
						if (DisabledCommand == null)
						{
							DisabledCommand = SettingLongCommand(profile, model);
						}
						DisabledCommand[70] = 48;
						DisabledCommand[107] = 48;
						DisabledCommand[92] = 48;
						result = true;
					}
				}
				else
				{
					profile.Image.ScreenSize.CmdValue = CheckUnDefineValue(getBuff[70]);
				}
			}
			if (profile.Image.ScreenSize.CmdValue == 5 && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1 || CheckUnDefineValue(getBuff[38]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[70] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				DisabledCommand[38] = 48;
				result = true;
			}
			if (profile.Image.ScreenSize.CmdValue == 7 && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[70] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if (profile.Gaming.DSC.CmdValue == 1 && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[38] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if (profile.Global.HDMI2_1.Enabled && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if (profile.Image.DisplayHDR.Enabled && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if ((profile.PIPPBP.PIPSwitch.CmdValue == 1 || profile.PIPPBP.PBPSwitch.CmdValue == 1) && CheckUnDefineValue(getBuff[38]) == 1)
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				DisabledCommand[38] = 48;
				DisabledCommand[40] = 48;
				result = true;
			}
		}
		profile.Gaming.KVM_Upstream.CmdValue = CheckUnDefineValue(getBuff[32]);
		profile.Gaming.KVM_TypeC.CmdValue = CheckUnDefineValue(getBuff[33]);
		if (behBuff[24] == 48)
		{
			profile.Perfessional.ImageAntiBlur.CmdValue = CheckUnDefineValue(getBuff[34]);
		}
		profile.Global.Autoscan.CmdValue = CheckUnDefineValue(getBuff[91]);
		profile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 0;
		profile.MSIOLEDCare.PixelShift.CmdValue = CheckUnDefineValue(getBuff[113]);
		profile.MSIOLEDCare.ProtectNotice.CmdValue = CheckUnDefineValue(getBuff[114]);
		profile.MSIOLEDCare.StaticScreenDetection.CmdValue = CheckUnDefineValue(getBuff[115]);
		profile.MSIOLEDCare.StaticScreenDetectionStartin.CmdValue = CheckUnDefineValue(getBuff[116]);
		profile.MSIOLEDCare.StaticScreenDetectionTimerequired.CmdValue = CheckUnDefineValue(getBuff[117]);
		profile.MSIOLEDCare.StaticScreenDetectionReducingLevel.CmdValue = CheckUnDefineValue(getBuff[118]);
		profile.MSIOLEDCare.MultiLogoDetection.CmdValue = CheckUnDefineValue(getBuff[119]);
		profile.MSIOLEDCare.MultiLogoDetectionReducingLevel.CmdValue = CheckUnDefineValue(getBuff[120]);
		profile.MSIOLEDCare.TaskbarDetection.CmdValue = CheckUnDefineValue(getBuff[121]);
		profile.MSIOLEDCare.TaskbarDetectionReducingLevel.CmdValue = CheckUnDefineValue(getBuff[122]);
		profile.MSIOLEDCare.BoundaryDetection.CmdValue = CheckUnDefineValue(getBuff[123]);
		profile.MSIOLEDCare.BoundaryDetectionReducingLevel.CmdValue = CheckUnDefineValue(getBuff[124]);
		profile.MSIOLEDCare.V_SplitDetection.CmdValue = CheckUnDefineValue(getBuff[125]);
		profile.MSIOLEDCare.V_SplitDetectionReducingLevel.CmdValue = CheckUnDefineValue(getBuff[126]);
		profile.MSIOLEDCare.AutoDIMControl.CmdValue = CheckUnDefineValue(getBuff[127]);
		profile.MSIOLEDCare.AutoDIMControlStartingSpeed.CmdValue = CheckUnDefineValue(getBuff[128]);
		profile.MSIOLEDCare.AutoDIMControlReducingSpeed.CmdValue = CheckUnDefineValue(getBuff[129]);
		profile.MSIOLEDCare.AutoDIMControlReducingLevel.CmdValue = CheckUnDefineValue(getBuff[130]);
		profile.Global.FiveWayHotkeyUp.CmdValue = CheckUnDefineValue(getBuff[147]);
		profile.Global.FiveWayHotkeyDown.CmdValue = CheckUnDefineValue(getBuff[148]);
		profile.Global.FiveWayHotkeyLeft.CmdValue = CheckUnDefineValue(getBuff[149]);
		profile.Global.FiveWayHotkeyRight.CmdValue = CheckUnDefineValue(getBuff[150]);
		return result;
	}

	public static bool AIMenuSyncDataBeforeSendLongCommand(MonitorFactory.ModelType model, ProfileInfo profile, byte[] getBuff, byte[] behBuff, int HDRStatus, out byte[] DisabledCommand)
	{
		DisabledCommand = null;
		bool result = false;
		if (getBuff[0] != 53 || getBuff[1] != 98 || getBuff[2] != 48 || getBuff[3] != 48 || getBuff[4] != 49 || getBuff[5] != 113)
		{
			return false;
		}
		if (HDRStatus == 1)
		{
			if (!MPG271QR_QD_OLED_X50.CheckProfileModeInHDRCanChange(profile.Type))
			{
				profile.Type = ConvertFactory.GetInstance().ConvertUARTToMode(getBuff[71]);
			}
			profile.Gaming.AI_Vision.CmdValue = CheckUnDefineValue(getBuff[21]);
			profile.Gaming.AICareSensorAdaptiveDim.CmdValue = CheckUnDefineValue(getBuff[28]);
			profile.Gaming.AIBrightness.CmdValue = CheckUnDefineValue(getBuff[29]);
			profile.Gaming.AIBrightnessCustom.CmdValue = CheckUnDefineValue(getBuff[30]);
			profile.Gaming.AILightSensor.CmdValue = CheckUnDefineValue(getBuff[31]);
			profile.Gaming.OptixScope.CmdValue = CheckUnDefineValue(getBuff[35]);
			profile.Gaming.OptixScopeRatio.CmdValue = CheckUnDefineValue(getBuff[36]);
			profile.Image.Brightness.CmdValue = CheckUnDefineValue(getBuff[72]);
			profile.Image.Contrast.CmdValue = CheckUnDefineValue(getBuff[73]);
			profile.Image.ColorTemperauter.CmdValue = CheckUnDefineValue(getBuff[76]);
			profile.Image.ColorR.CmdValue = CheckUnDefineValue(getBuff[77]);
			profile.Image.ColorG.CmdValue = CheckUnDefineValue(getBuff[78]);
			profile.Image.ColorB.CmdValue = CheckUnDefineValue(getBuff[79]);
			profile.Perfessional.EyeCare.CmdValue = CheckUnDefineValue(getBuff[80]);
			profile.Image.Saturation.CmdValue = CheckUnDefineValue(getBuff[81]);
			profile.Image.SixAxisColorR.CmdValue = CheckUnDefineValue(getBuff[82]);
			profile.Image.SixAxisColorG.CmdValue = CheckUnDefineValue(getBuff[83]);
			profile.Image.SixAxisColorB.CmdValue = CheckUnDefineValue(getBuff[84]);
			profile.Image.SixAxisColorC.CmdValue = CheckUnDefineValue(getBuff[85]);
			profile.Image.SixAxisColorM.CmdValue = CheckUnDefineValue(getBuff[86]);
			profile.Image.SixAxisColorY.CmdValue = CheckUnDefineValue(getBuff[87]);
			profile.Image.Gamma.CmdValue = CheckUnDefineValue(getBuff[88]);
			profile.PIPPBP.PIPSwitch.CmdValue = CheckUnDefineValue(getBuff[92]);
			profile.PIPPBP.PIPSource.CmdValue = CheckUnDefineValue(getBuff[93]);
			profile.PIPPBP.PIPSize.CmdValue = CheckUnDefineValue(getBuff[94]);
			profile.PIPPBP.PIPRatio.CmdValue = CheckUnDefineValue(getBuff[95]);
			profile.PIPPBP.PIPLoc.CmdValue = CheckUnDefineValue(getBuff[96]);
			profile.PIPPBP.PIPPX = CheckUnDefineValue(getBuff[97]) * 1000 + CheckUnDefineValue(getBuff[98]) * 100 + CheckUnDefineValue(getBuff[99]) * 10 + CheckUnDefineValue(getBuff[100]);
			profile.PIPPBP.PIPPY = CheckUnDefineValue(getBuff[101]) * 1000 + CheckUnDefineValue(getBuff[102]) * 100 + CheckUnDefineValue(getBuff[103]) * 10 + CheckUnDefineValue(getBuff[104]);
			profile.PIPPBP.AudioSwitch.CmdValue = 0;
			profile.PIPPBP.DisplaySwitch.CmdValue = 0;
			profile.PIPPBP.PBPSwitch.CmdValue = CheckUnDefineValue(getBuff[107]);
			profile.PIPPBP.PBPMode.CmdValue = CheckUnDefineValue(getBuff[108]);
			profile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 0;
			profile.PIPPBP.PBPSource.CmdValue = CheckUnDefineValue(getBuff[110]);
		}
		else
		{
			if (profile.Gaming.AI_Vision.CmdValue > 0 && profile.Gaming.AI_Vision.Enabled && CheckUnDefineValue(getBuff[107]) == 1 && CheckUnDefineValue(getBuff[108]) == 2)
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[21] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[108] = 48;
				result = true;
			}
			if (profile.Global.HDMICEC.CmdValue == 1 && profile.Global.HDMICEC.Enabled && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[146] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if (profile.Image.ScreenSize.CmdValue == 3)
			{
				if (behBuff[35] == 31)
				{
					if (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1)
					{
						if (DisabledCommand == null)
						{
							DisabledCommand = SettingLongCommand(profile, model);
						}
						DisabledCommand[70] = 48;
						DisabledCommand[107] = 48;
						DisabledCommand[92] = 48;
						result = true;
					}
				}
				else
				{
					profile.Image.ScreenSize.CmdValue = CheckUnDefineValue(getBuff[70]);
				}
			}
			if (profile.Image.ScreenSize.CmdValue == 5 && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1 || CheckUnDefineValue(getBuff[38]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[70] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				DisabledCommand[38] = 48;
				result = true;
			}
			if (profile.Image.ScreenSize.CmdValue == 7 && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[70] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if (profile.Gaming.DSC.CmdValue == 1 && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[38] = 48;
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if (profile.Global.HDMI2_1.Enabled && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if (profile.Image.DisplayHDR.Enabled && (CheckUnDefineValue(getBuff[107]) == 1 || CheckUnDefineValue(getBuff[92]) == 1))
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				result = true;
			}
			if ((profile.PIPPBP.PIPSwitch.CmdValue == 1 || profile.PIPPBP.PBPSwitch.CmdValue == 1) && CheckUnDefineValue(getBuff[38]) == 1)
			{
				if (DisabledCommand == null)
				{
					DisabledCommand = SettingLongCommand(profile, model);
				}
				DisabledCommand[107] = 48;
				DisabledCommand[92] = 48;
				DisabledCommand[38] = 48;
				DisabledCommand[40] = 48;
				result = true;
			}
		}
		profile.Gaming.KVM_Upstream.CmdValue = CheckUnDefineValue(getBuff[32]);
		profile.Gaming.KVM_TypeC.CmdValue = CheckUnDefineValue(getBuff[33]);
		if (behBuff[24] == 48)
		{
			profile.Perfessional.ImageAntiBlur.CmdValue = CheckUnDefineValue(getBuff[34]);
		}
		profile.Global.InputSource.CmdValue = CheckUnDefineValue(getBuff[89]);
		profile.Global.Autoscan.CmdValue = CheckUnDefineValue(getBuff[91]);
		profile.PIPPBP.PBPCustomizeAdjustment.CmdValue = 0;
		profile.MSIOLEDCare.PixelShift.CmdValue = CheckUnDefineValue(getBuff[113]);
		profile.MSIOLEDCare.ProtectNotice.CmdValue = CheckUnDefineValue(getBuff[114]);
		profile.MSIOLEDCare.StaticScreenDetection.CmdValue = CheckUnDefineValue(getBuff[115]);
		profile.MSIOLEDCare.StaticScreenDetectionStartin.CmdValue = CheckUnDefineValue(getBuff[116]);
		profile.MSIOLEDCare.StaticScreenDetectionTimerequired.CmdValue = CheckUnDefineValue(getBuff[117]);
		profile.MSIOLEDCare.StaticScreenDetectionReducingLevel.CmdValue = CheckUnDefineValue(getBuff[118]);
		profile.MSIOLEDCare.MultiLogoDetection.CmdValue = CheckUnDefineValue(getBuff[119]);
		profile.MSIOLEDCare.MultiLogoDetectionReducingLevel.CmdValue = CheckUnDefineValue(getBuff[120]);
		profile.MSIOLEDCare.TaskbarDetection.CmdValue = CheckUnDefineValue(getBuff[121]);
		profile.MSIOLEDCare.TaskbarDetectionReducingLevel.CmdValue = CheckUnDefineValue(getBuff[122]);
		profile.MSIOLEDCare.BoundaryDetection.CmdValue = CheckUnDefineValue(getBuff[123]);
		profile.MSIOLEDCare.BoundaryDetectionReducingLevel.CmdValue = CheckUnDefineValue(getBuff[124]);
		profile.MSIOLEDCare.V_SplitDetection.CmdValue = CheckUnDefineValue(getBuff[125]);
		profile.MSIOLEDCare.V_SplitDetectionReducingLevel.CmdValue = CheckUnDefineValue(getBuff[126]);
		profile.MSIOLEDCare.AutoDIMControl.CmdValue = CheckUnDefineValue(getBuff[127]);
		profile.MSIOLEDCare.AutoDIMControlStartingSpeed.CmdValue = CheckUnDefineValue(getBuff[128]);
		profile.MSIOLEDCare.AutoDIMControlReducingSpeed.CmdValue = CheckUnDefineValue(getBuff[129]);
		profile.MSIOLEDCare.AutoDIMControlReducingLevel.CmdValue = CheckUnDefineValue(getBuff[130]);
		profile.Global.FiveWayHotkeyUp.CmdValue = CheckUnDefineValue(getBuff[147]);
		profile.Global.FiveWayHotkeyDown.CmdValue = CheckUnDefineValue(getBuff[148]);
		profile.Global.FiveWayHotkeyLeft.CmdValue = CheckUnDefineValue(getBuff[149]);
		profile.Global.FiveWayHotkeyRight.CmdValue = CheckUnDefineValue(getBuff[150]);
		return result;
	}

	private static void ConvertStatusToBaseCmd(BaseCmd cmd, byte status)
	{
		int num = status - 48;
		if (num < 0)
		{
			num = 0;
		}
		switch (num)
		{
		case 0:
			cmd.Enabled = false;
			cmd.Visible = true;
			break;
		case 2:
			cmd.Enabled = false;
			cmd.Visible = false;
			break;
		default:
			cmd.Enabled = true;
			cmd.Visible = true;
			break;
		}
	}

	private static bool ConvertStatusToItemEnabled(byte status)
	{
		int num = status - 48;
		if (num < 0)
		{
			num = 0;
		}
		return num switch
		{
			0 => false, 
			2 => false, 
			_ => true, 
		};
	}

	public static void SyncStatusToProfile(ProfileInfo profile, List<ModeInfo> modeList, byte[] buff)
	{
		ConvertStatusToBaseCmd(profile.Gaming.AI_Vision, buff[14]);
		if (!ConvertStatusToItemEnabled(buff[15]))
		{
			profile.Gaming.AICareSensor.Enabled = false;
			profile.Gaming.AICareSensorActiveMode.Enabled = false;
			profile.Gaming.AICareSensorWoA.Enabled = false;
			profile.Gaming.WOATimeSetting.Enabled = false;
			profile.Gaming.AICareSensorLoL.Enabled = false;
			profile.Gaming.LOLTimeSetting.Enabled = false;
			profile.Gaming.AICareSensorAdaptiveDim.Enabled = false;
		}
		else
		{
			profile.Gaming.AICareSensor.Enabled = true;
			ConvertStatusToBaseCmd(profile.Gaming.AICareSensorActiveMode, buff[16]);
			ConvertStatusToBaseCmd(profile.Gaming.AICareSensorWoA, buff[17]);
			ConvertStatusToBaseCmd(profile.Gaming.AICareSensorLoL, buff[18]);
			ConvertStatusToBaseCmd(profile.Gaming.AICareSensorAdaptiveDim, buff[19]);
		}
		ConvertStatusToBaseCmd(profile.Gaming.AIBrightness, buff[20]);
		ConvertStatusToBaseCmd(profile.Gaming.AILightSensor, buff[21]);
		ConvertStatusToBaseCmd(profile.Perfessional.ImageAntiBlur, buff[24]);
		ConvertStatusToBaseCmd(profile.Gaming.OptixScope, buff[25]);
		ConvertStatusToBaseCmd(profile.Image.DisplayHDR, buff[26]);
		ConvertStatusToBaseCmd(profile.Gaming.DSC, buff[27]);
		ConvertStatusToBaseCmd(profile.Gaming.AdaptiveSync, buff[29]);
		ConvertStatusToBaseCmd(profile.Gaming.GameTimer, buff[30]);
		ConvertStatusToBaseCmd(profile.Gaming.FPSCounter, buff[31]);
		profile.Image.Screensize_Auto = ConvertStatusToItemEnabled(buff[32]);
		profile.Image.Screensize_43 = ConvertStatusToItemEnabled(buff[33]);
		profile.Image.Screensize_169 = ConvertStatusToItemEnabled(buff[34]);
		profile.Image.Screensize_11 = ConvertStatusToItemEnabled(buff[35]);
		profile.Image.Screensize_219 = ConvertStatusToItemEnabled(buff[36]);
		profile.Image.Screensize_1610 = ConvertStatusToItemEnabled(buff[37]);
		profile.Image.Screensize_329 = ConvertStatusToItemEnabled(buff[38]);
		profile.Image.Screensize_245 = ConvertStatusToItemEnabled(buff[39]);
		profile.Image.Screensize_27 = ConvertStatusToItemEnabled(buff[40]);
		foreach (ModeInfo mode in modeList)
		{
			switch (mode.Type)
			{
			case PageFactory.ModeType.ECO:
				if (ConvertStatusToItemEnabled(buff[42]))
				{
					mode.Enabled = true;
				}
				else
				{
					mode.Enabled = false;
				}
				break;
			case PageFactory.ModeType.User:
				if (ConvertStatusToItemEnabled(buff[43]))
				{
					mode.Enabled = true;
				}
				else
				{
					mode.Enabled = false;
				}
				break;
			case PageFactory.ModeType.PremiumColor:
				if (ConvertStatusToItemEnabled(buff[44]))
				{
					mode.Enabled = true;
				}
				else
				{
					mode.Enabled = false;
				}
				break;
			case PageFactory.ModeType.FPS:
				if (ConvertStatusToItemEnabled(buff[45]))
				{
					mode.Enabled = true;
				}
				else
				{
					mode.Enabled = false;
				}
				break;
			case PageFactory.ModeType.Racing:
				if (ConvertStatusToItemEnabled(buff[46]))
				{
					mode.Enabled = true;
				}
				else
				{
					mode.Enabled = false;
				}
				break;
			case PageFactory.ModeType.RTS:
				if (ConvertStatusToItemEnabled(buff[47]))
				{
					mode.Enabled = true;
				}
				else
				{
					mode.Enabled = false;
				}
				break;
			case PageFactory.ModeType.RPG:
				if (ConvertStatusToItemEnabled(buff[48]))
				{
					mode.Enabled = true;
				}
				else
				{
					mode.Enabled = false;
				}
				break;
			case PageFactory.ModeType.BlackWhite:
				if (ConvertStatusToItemEnabled(buff[49]))
				{
					mode.Enabled = true;
				}
				else
				{
					mode.Enabled = false;
				}
				break;
			case PageFactory.ModeType.HDR:
				if (ConvertStatusToItemEnabled(buff[50]))
				{
					mode.Enabled = true;
				}
				else
				{
					mode.Enabled = false;
				}
				break;
			case PageFactory.ModeType.AdobeRGB:
				if (ConvertStatusToItemEnabled(buff[51]))
				{
					mode.Enabled = true;
				}
				else
				{
					mode.Enabled = false;
				}
				break;
			case PageFactory.ModeType.DisplayP3:
				if (ConvertStatusToItemEnabled(buff[52]))
				{
					mode.Enabled = true;
				}
				else
				{
					mode.Enabled = false;
				}
				break;
			}
		}
		ConvertStatusToBaseCmd(profile.Image.Brightness, buff[53]);
		ConvertStatusToBaseCmd(profile.Image.Contrast, buff[54]);
		ConvertStatusToBaseCmd(profile.Image.Sharpness, buff[55]);
		ConvertStatusToBaseCmd(profile.Perfessional.ContrastEnhance, buff[56]);
		ConvertStatusToBaseCmd(profile.Image.ColorTemperauter, buff[57]);
		ConvertStatusToBaseCmd(profile.Perfessional.EyeCare, buff[58]);
		ConvertStatusToBaseCmd(profile.Image.Saturation, buff[59]);
		ConvertStatusToBaseCmd(profile.Image.SixAxisColorR, buff[60]);
		ConvertStatusToBaseCmd(profile.Image.SixAxisColorG, buff[60]);
		ConvertStatusToBaseCmd(profile.Image.SixAxisColorB, buff[60]);
		ConvertStatusToBaseCmd(profile.Image.SixAxisColorC, buff[60]);
		ConvertStatusToBaseCmd(profile.Image.SixAxisColorM, buff[60]);
		ConvertStatusToBaseCmd(profile.Image.SixAxisColorY, buff[60]);
		ConvertStatusToBaseCmd(profile.Image.Gamma, buff[61]);
		ConvertStatusToBaseCmd(profile.Global.TypeCPDCharge, buff[64]);
		ConvertStatusToBaseCmd(profile.PIPPBP.PIPSwitch, buff[66]);
		ConvertStatusToBaseCmd(profile.PIPPBP.PBPSwitch, buff[66]);
		if (profile.PIPPBP.PIPSwitch.CmdValue == 1)
		{
			if (profile.Global.InputSource.CmdValue == profile.PIPPBP.PIPSource.CmdValue)
			{
				profile.PIPPBP.DisplaySwitch.Enabled = false;
				profile.PIPPBP.AudioSwitch.Enabled = false;
			}
			else
			{
				profile.PIPPBP.DisplaySwitch.Enabled = true;
				profile.PIPPBP.AudioSwitch.Enabled = true;
			}
		}
		else if (profile.PIPPBP.PBPSwitch.CmdValue == 1)
		{
			if (profile.Global.InputSource.CmdValue == profile.PIPPBP.PBPSource.CmdValue)
			{
				profile.PIPPBP.DisplaySwitch.Enabled = false;
				profile.PIPPBP.AudioSwitch.Enabled = false;
			}
			else
			{
				profile.PIPPBP.DisplaySwitch.Enabled = true;
				profile.PIPPBP.AudioSwitch.Enabled = true;
			}
		}
		else if (profile.PIPPBP.PIPSwitch.CmdValue == 0 && profile.PIPPBP.PBPSwitch.CmdValue == 0)
		{
			profile.PIPPBP.DisplaySwitch.Enabled = false;
			profile.PIPPBP.AudioSwitch.Enabled = false;
		}
		ConvertStatusToBaseCmd(profile.Global.PowerLED, buff[88]);
		ConvertStatusToBaseCmd(profile.Global.MysticLight, buff[89]);
		ConvertStatusToBaseCmd(profile.Global.OSDRotate, buff[91]);
		ConvertStatusToBaseCmd(profile.Global.UltraLowPower, buff[94]);
		ConvertStatusToBaseCmd(profile.Global.Information, buff[97]);
		profile.Image.ColorTemperatureCustomEnable = ConvertStatusToItemEnabled(buff[98]);
	}

	public static void SyncModeStatus(ProfileInfo profile, List<ModeInfo> modeList)
	{
		if (profile.HDRStatus.CmdValue == 0)
		{
			if (profile.Gaming.AILightSensor.CmdValue == 1)
			{
				foreach (ModeInfo mode in modeList)
				{
					if (mode.Type == PageFactory.ModeType.HDR || mode.Type == PageFactory.ModeType.AdobeRGB || mode.Type == PageFactory.ModeType.DisplayP3)
					{
						mode.Enabled = false;
					}
				}
				return;
			}
			if (profile.Gaming.AILightSensor.CmdValue != 0)
			{
				return;
			}
			{
				foreach (ModeInfo mode2 in modeList)
				{
					mode2.Enabled = true;
				}
				return;
			}
		}
		if (profile.HDRStatus.CmdValue != 1)
		{
			return;
		}
		foreach (ModeInfo mode3 in modeList)
		{
			if (mode3.Type == PageFactory.ModeType.HDR || mode3.Type == PageFactory.ModeType.AdobeRGB || mode3.Type == PageFactory.ModeType.DisplayP3)
			{
				mode3.Enabled = false;
			}
		}
	}

	public static List<BaseCmd> GetLongCMDList(ProfileInfo local)
	{
		return new List<BaseCmd>
		{
			local.Gaming.AICrosshairSwitch,
			local.Gaming.Crosshair,
			local.Gaming.AICrosshairColor,
			local.Gaming.AICrosshairColorR,
			local.Gaming.AICrosshairColorG,
			local.Gaming.AICrosshairColorB,
			local.Gaming.AICrosshairIconSize,
			local.Gaming.AI_Vision,
			local.Gaming.AICareSensor,
			local.Gaming.AICareSensorActiveMode,
			local.Gaming.AICareSensorWoA,
			local.Gaming.WOATimeSetting,
			local.Gaming.AICareSensorLoL,
			local.Gaming.LOLTimeSetting,
			local.Gaming.AICareSensorAdaptiveDim,
			local.Gaming.AIBrightness,
			local.Gaming.AIBrightnessCustom,
			local.Gaming.AILightSensor,
			local.Perfessional.ImageAntiBlur,
			local.Gaming.OptixScope,
			local.Gaming.OptixScopeRatio,
			local.Image.DisplayHDR,
			local.Gaming.DSC,
			local.Global.HDMI2_1,
			local.Gaming.AdaptiveSync,
			local.Gaming.GameTimer,
			local.Gaming.GameTimerCounterLoc,
			local.Gaming.FPSCounter,
			local.Gaming.FPSCounterLoc,
			local.Image.ScreenSize,
			local.CurMode,
			local.Image.Brightness,
			local.Image.Contrast,
			local.Image.Sharpness,
			local.Perfessional.ContrastEnhance,
			local.Image.ColorTemperauter,
			local.Image.ColorR,
			local.Image.ColorG,
			local.Image.ColorB,
			local.Perfessional.EyeCare,
			local.Image.Saturation,
			local.Image.SixAxisColorR,
			local.Image.SixAxisColorG,
			local.Image.SixAxisColorB,
			local.Image.SixAxisColorC,
			local.Image.SixAxisColorM,
			local.Image.SixAxisColorY,
			local.Image.Gamma,
			local.Global.TypeCPDCharge,
			local.Global.Autoscan,
			local.PIPPBP.PIPSwitch,
			local.PIPPBP.PIPSource,
			local.PIPPBP.PIPSize,
			local.PIPPBP.PIPRatio,
			local.PIPPBP.PIPLoc,
			local.PIPPBP.PBPSwitch,
			local.PIPPBP.PBPMode,
			local.PIPPBP.PBPSource,
			local.Global.PowerLED,
			local.Global.MysticLight,
			local.Global.RGBBrightness,
			local.Global.OSDRotate,
			local.Global.Transparency,
			local.Global.OSDTimerOut,
			local.Global.UltraLowPower,
			local.Global.HDMICEC,
			local.Global.Information,
			local.Gaming.AICrosshairColorR,
			local.Gaming.AICrosshairColorG,
			local.Gaming.AICrosshairColorB
		};
	}

	public static void UpdateAllBehavior(ProfileInfo local, List<ModeInfo> modeList)
	{
		MPG271QR_QD_OLED_X50.MPRT_Behavior(local, local.Perfessional.ImageAntiBlur.CmdValue);
		MPG271QR_QD_OLED_X50.AdaptiveSync_Behavior(local, local.Gaming.AdaptiveSync.CmdValue);
		MPG271QR_QD_OLED_X50.OptixScope_Behavior(local, local.Gaming.OptixScope.CmdValue);
		MPG271QR_QD_OLED_X50.PIPSwitch_Behavior(local, local.PIPPBP.PIPSwitch.CmdValue);
		MPG271QR_QD_OLED_X50.PBPSwitch_Behavior(local, local.PIPPBP.PBPSwitch.CmdValue);
		MPG271QR_QD_OLED_X50.PBPCustom_Behavior(local, local.PIPPBP.PBPMode.CmdValue);
		MPG271QR_QD_OLED_X50.DSC_Behavior(local, local.Gaming.DSC.CmdValue);
		MPG271QR_QD_OLED_X50.Mode_Behavior(local, ConvertFactory.GetInstance().ConvertModeTypeToIndex(local.Type));
		MPG271QR_QD_OLED_X50.AILightSensor_Behavior(local, modeList, local.Gaming.AILightSensor.CmdValue);
		MPG271QR_QD_OLED_X50.AIBrightness_Behavior(local, local.Gaming.AIBrightness.CmdValue);
		MPG271QR_QD_OLED_X50.AdaptiveDim_Behavior(local, local.Gaming.AICareSensorAdaptiveDim.CmdValue);
		MPG271QR_QD_OLED_X50.AICareSensor_Behavior(local, local.Gaming.AICareSensor.CmdValue);
		MPG271QR_QD_OLED_X50.AICareSensorActiveMode_Behavior(local, local.Gaming.AICareSensorActiveMode.CmdValue);
	}

	public static void UpdateBehavior(ProfileInfo local, CommandType type, List<ModeInfo> modeList, int value)
	{
		switch (type)
		{
		case CommandType.ImageAntiBlur:
			MPG271QR_QD_OLED_X50.MPRT_Behavior(local, value);
			break;
		case CommandType.AdaptiveSync:
			MPG271QR_QD_OLED_X50.AdaptiveSync_Behavior(local, value);
			break;
		case CommandType.OptixScope:
			MPG271QR_QD_OLED_X50.OptixScope_Behavior(local, value);
			break;
		case CommandType.PIPSwitch:
			MPG271QR_QD_OLED_X50.PIPSwitch_Behavior(local, value);
			break;
		case CommandType.PBPSwitch:
			MPG271QR_QD_OLED_X50.PBPSwitch_Behavior(local, value);
			break;
		case CommandType.PBPMode:
			MPG271QR_QD_OLED_X50.PBPCustom_Behavior(local, value);
			break;
		case CommandType.DSC:
			MPG271QR_QD_OLED_X50.DSC_Behavior(local, value);
			break;
		case CommandType.CurMode:
			MPG271QR_QD_OLED_X50.Mode_Behavior(local, value);
			break;
		case CommandType.AILightSensor:
			MPG271QR_QD_OLED_X50.AILightSensor_Behavior(local, modeList, value);
			break;
		case CommandType.AIBrightness:
			MPG271QR_QD_OLED_X50.AIBrightness_Behavior(local, value);
			break;
		case CommandType.AICareSensorAdaptiveDim:
			MPG271QR_QD_OLED_X50.AdaptiveDim_Behavior(local, value);
			break;
		case CommandType.AICareSensor:
			MPG271QR_QD_OLED_X50.AICareSensor_Behavior(local, value);
			break;
		case CommandType.AICareSensorActiveMode:
			MPG271QR_QD_OLED_X50.AICareSensorActiveMode_Behavior(local, value);
			break;
		}
	}

	public static void CheckKVMSettingCorrect(ProfileInfo newP, ProfileInfo savedP, MonitorFactory.ModelType model)
	{
		if (model == MonitorFactory.ModelType.MPG271QR_QD_OLED_X50)
		{
			MPG271QR_QD_OLED_X50.CheckKVMSetting(newP, savedP);
		}
	}

	public static bool SyncHotkeySendValue(ProfileInfo profile, MonitorFactory.ModelType model, HotkeyUnit.HotkeyFunction hotkeyType, out bool isHotPlug)
	{
		bool result = false;
		isHotPlug = false;
		if (model == MonitorFactory.ModelType.MPG271QR_QD_OLED_X50)
		{
			result = MPG271QR_QD_OLED_X50.SyncHotkeyValue(profile, hotkeyType, out isHotPlug);
		}
		return result;
	}

	public static bool CheckModeInHDRCanChange(PageFactory.ModeType mode, MonitorFactory.ModelType model)
	{
		if (model == MonitorFactory.ModelType.MPG271QR_QD_OLED_X50)
		{
			return MPG271QR_QD_OLED_X50.CheckProfileModeInHDRCanChange(mode);
		}
		return true;
	}

	public static int RemoteModeValueConvert(MonitorFactory.ModelType model, int value)
	{
		_ = 135;
		return MPG271QR_QD_OLED_X50.RemoteModeValueConvert(value);
	}
}
