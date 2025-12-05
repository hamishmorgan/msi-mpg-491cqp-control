using System;
using System.Collections.ObjectModel;
using GamingMonitor.TabPage;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.UAC;

namespace GamingMonitor.Monitor.Remote.ValueConvert.Model;

internal class WithCustomProfileStatusV2
{
	public static string ConvertValue(ProfileInfo Info, ObservableCollection<TabInfo> profiles, string monitorStatus)
	{
		string empty = string.Empty;
		int num = CheckValue(Info.Image.Brightness.CmdValue);
		int num2 = 0;
		if (!Info.Image.Brightness.Enabled)
		{
			num |= ProfileConvert.DisableMask_Hundreds;
		}
		empty += Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Image.Contrast.CmdValue);
		if (!Info.Image.Contrast.Enabled)
		{
			num |= ProfileConvert.DisableMask_Hundreds;
		}
		empty += Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Image.Sharpness.CmdValue);
		empty += Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Gaming.Nightvision.CmdValue);
		if (!Info.Gaming.Nightvision.Enabled)
		{
			num |= ProfileConvert.DisableMask_Hundreds;
		}
		empty += Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Gaming.ResponseTime.CmdValue);
		if (!Info.Gaming.ResponseTime.Enabled)
		{
			num |= ProfileConvert.DisableMask_Tens;
		}
		num <<= 4;
		num += CheckValue(Info.Perfessional.ContrastEnhance.CmdValue);
		empty += Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Image.ColorTemperauter.CmdValue);
		if (!Info.Image.ColorTemperauter.Enabled)
		{
			num |= ProfileConvert.DisableMask_Hundreds;
		}
		empty += Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Gaming.GameTimer.CmdValue);
		num |= ProfileConvert.ZeroFill;
		empty += Convert.ToByte(num).ToString("X2");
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
		empty += Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.PIPPBP.PIPPBPOff.CmdValue);
		if (!Info.PIPPBP.PIPPBPOff.Enabled)
		{
			num |= ProfileConvert.DisableMask_Tens;
		}
		empty += Convert.ToByte(num).ToString("X");
		num = ((Info.Gaming.CrosshairEnable.CmdValue != 1) ? CheckValue(Info.Gaming.CrosshairEnable.CmdValue) : CheckValue(Info.Gaming.Crosshair.CmdValue));
		num |= ProfileConvert.ZeroFill;
		empty += Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Gaming.FPSCounter.CmdValue);
		num |= ProfileConvert.ZeroFill;
		empty += Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Image.ScreenSize.CmdValue);
		if (!Info.Image.ScreenSize.Enabled)
		{
			num |= ProfileConvert.DisableMask_Hundreds;
		}
		empty += Convert.ToByte(num).ToString("X2");
		foreach (TabInfo profile in profiles)
		{
			if (profile.TabSelected)
			{
				if (profile.Type == PageFactory.PageType.Standard)
				{
					empty += GetModeValue(profile.Info.Type).ToString("X2");
				}
				else if (profile.Type == PageFactory.PageType.Custom)
				{
					empty += (Convert.ToUInt32(profile.Tag) | ProfileConvert.DisableMask_Hundreds).ToString("X2");
				}
				break;
			}
		}
		if (profiles.Count > 0)
		{
			empty += (profiles.Count - 1).ToString("X2");
		}
		empty += monitorStatus;
		num = CheckValue(Info.HDRStatus.CmdValue);
		empty += Convert.ToByte(num).ToString("X2");
		num2 = (int)UACUtility.GetInstance().GetCurrentFuncStatus();
		empty += Convert.ToByte(num2).ToString("X2");
		foreach (TabInfo profile2 in profiles)
		{
			if (profile2.Type == PageFactory.PageType.Custom)
			{
				empty = ((!profile2.IsEnabled) ? (empty + Convert.ToByte(0).ToString("X2")) : (empty + Convert.ToByte(1).ToString("X2")));
			}
		}
		for (int i = 0; i < 6 - profiles.Count; i++)
		{
			empty += Convert.ToByte(0).ToString("X2");
		}
		num = CheckValueEnable(Info.PanelResolutionType.Enabled);
		empty += Convert.ToByte(num).ToString("X2");
		num = CheckValue(Info.Gaming.DSC.CmdValue);
		return empty + Convert.ToByte(num).ToString("X2");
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
			_ => 0, 
		};
	}
}
