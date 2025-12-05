using System;
using GamingMonitor.TabPage;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.UAC;

namespace GamingMonitor.Monitor.Remote.ValueConvert.Model;

public class LongCommandConvert
{
	public static string ConvertValue(ProfileInfo Info, string monitorStatus)
	{
		string empty = string.Empty;
		int num = CheckValue(Info.Image.Brightness.CmdValue);
		int num2 = 0;
		if (!Info.Image.Brightness.Enabled)
		{
			num |= ProfileConvert.DisableMask_Hundreds;
		}
		string text = empty + Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Image.Contrast.CmdValue);
		if (!Info.Image.Contrast.Enabled)
		{
			num |= ProfileConvert.DisableMask_Hundreds;
		}
		string text2 = text + Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Image.Sharpness.CmdValue);
		string text3 = text2 + Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Perfessional.ContrastEnhance.CmdValue);
		string text4 = text3 + Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Image.ColorTemperauter.CmdValue);
		if (!Info.Image.ColorTemperauter.Enabled)
		{
			num |= ProfileConvert.DisableMask_Hundreds;
		}
		string text5 = text4 + Convert.ToByte(num).ToString("X2");
		if (Info.Gaming.GameTimer.CmdValue == 0)
		{
			num = CheckValue(Info.Gaming.GameTimer.CmdValue);
		}
		else if (Info.Gaming.GameTimer.CmdValue > 0)
		{
			num = CheckValue(Info.Gaming.GameTimerSelectedIndex + 1);
		}
		num |= ProfileConvert.ZeroFill;
		string text6 = text5 + Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Perfessional.HDCR.CmdValue);
		if (!Info.Perfessional.HDCR.Enabled)
		{
			num |= ProfileConvert.DisableMask_Units;
		}
		num <<= 6;
		num2 = CheckValue(Info.Gaming.AdaptiveSync.CmdValue);
		if (!Info.Gaming.AdaptiveSync.Enabled)
		{
			num2 |= ProfileConvert.DisableMask_Units;
		}
		num2 <<= 4;
		num += num2;
		num2 = CheckValue(Info.Perfessional.ImageAntiBlur.CmdValue);
		if (!Info.Perfessional.ImageAntiBlur.Enabled)
		{
			num2 |= ProfileConvert.DisableMask_Units;
		}
		num2 <<= 2;
		num += num2;
		num2 = CheckValue(Info.Perfessional.EyeCare.CmdValue);
		if (!Info.Perfessional.EyeCare.Enabled)
		{
			num2 |= ProfileConvert.DisableMask_Units;
		}
		num += num2;
		string text7 = text6 + Convert.ToByte(num).ToString("X2");
		if (Info.PIPPBP.PIPSwitch.CmdValue == 0 && Info.PIPPBP.PBPSwitch.CmdValue == 0)
		{
			num = 0;
		}
		else if (Info.PIPPBP.PIPSwitch.CmdValue == 1)
		{
			num = 1;
		}
		else if (Info.PIPPBP.PBPSwitch.CmdValue == 1)
		{
			num = 2;
		}
		if (!Info.PIPPBP.PIPSwitch.Enabled || !Info.PIPPBP.PBPSwitch.Enabled)
		{
			num |= ProfileConvert.DisableMask_Tens;
		}
		string text8 = text7 + Convert.ToByte(num).ToString("X");
		num = ((Info.Gaming.AICrosshairSwitch.CmdValue != 1) ? CheckValue(Info.Gaming.AICrosshairSwitch.CmdValue) : CheckValue(Info.Gaming.Crosshair.CmdValue + 1));
		num |= ProfileConvert.ZeroFill;
		string text9 = text8 + Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Gaming.FPSCounter.CmdValue);
		num |= ProfileConvert.ZeroFill;
		string text10 = text9 + Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Image.ScreenSize.CmdValue);
		if (!Info.Image.ScreenSize.Enabled)
		{
			num |= ProfileConvert.DisableMask_Hundreds;
		}
		string text11 = string.Concat(string.Concat(text10 + Convert.ToByte(num).ToString("X2"), GetModeValue(Info.Type).ToString("X2")), monitorStatus);
		num = CheckValue(Info.HDRStatus.CmdValue);
		string text12 = text11 + Convert.ToByte(num).ToString("X2");
		num2 = (int)UACUtility.GetInstance().GetCurrentFuncStatus();
		string text13 = text12 + Convert.ToByte(num2).ToString("X2");
		num = CheckValueEnable(Info.Image.Screensize_11);
		string text14 = text13 + Convert.ToByte(num).ToString("X2");
		num = CheckValueEnable(Info.Image.Screensize_1610);
		string text15 = text14 + Convert.ToByte(num).ToString("X2");
		num = CheckValueEnable(Info.Image.Screensize_245);
		string text16 = text15 + Convert.ToByte(num).ToString("X2");
		num = CheckValueEnable(Info.Image.Screensize_27);
		return text16 + Convert.ToByte(num).ToString("X2");
	}

	private static int CheckValueEnable(bool isEnable)
	{
		if (isEnable)
		{
			return 1;
		}
		return 0;
	}

	private static int CheckValue(int value)
	{
		if (value < 0)
		{
			return 0;
		}
		return value;
	}

	private static int GetModeValue(PageFactory.ModeType mode)
	{
		return mode switch
		{
			PageFactory.ModeType.User => 0, 
			PageFactory.ModeType.FPS => 1, 
			PageFactory.ModeType.Racing => 2, 
			PageFactory.ModeType.RTS => 3, 
			PageFactory.ModeType.RPG => 4, 
			PageFactory.ModeType.Reader => 5, 
			PageFactory.ModeType.Cinema => 6, 
			PageFactory.ModeType.Designer => 7, 
			PageFactory.ModeType.HDR => 8, 
			PageFactory.ModeType.ECO => 9, 
			PageFactory.ModeType.AdobeRGB => 10, 
			PageFactory.ModeType.DisplayP3 => 11, 
			PageFactory.ModeType.Calibration1 => 12, 
			PageFactory.ModeType.Calibration2 => 13, 
			PageFactory.ModeType.Calibration3 => 14, 
			PageFactory.ModeType.PremiumColor => 15, 
			PageFactory.ModeType.BlackWhite => 16, 
			_ => 0, 
		};
	}
}
