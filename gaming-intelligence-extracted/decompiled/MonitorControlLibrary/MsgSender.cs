using System;
using System.Runtime.InteropServices;

namespace MonitorControlLibrary;

public class MsgSender
{
	private const string ReceiveWindowTitle = "MSI Monitor Controller";

	public const int MonitorMsg = 5906;

	[DllImport("User32.dll")]
	private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

	[DllImport("User32.dll")]
	private static extern int PostMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

	public static void Send(int msg, int cmd, int value)
	{
		IntPtr hWnd = FindWindow(null, "MSI Monitor Controller");
		if (!hWnd.Equals((object?)(nint)IntPtr.Zero))
		{
			PostMessage(hWnd, msg, cmd, value);
		}
	}

	public static bool PostMsgToWindow(string windowName, int msg, int wParam, int lParam)
	{
		IntPtr hWnd = FindWindow(null, windowName);
		if (!hWnd.Equals((object?)(nint)IntPtr.Zero))
		{
			PostMessage(hWnd, msg, wParam, lParam);
			return true;
		}
		return false;
	}

	public static string CmdConvertStr(CommandType type)
	{
		return type switch
		{
			CommandType.AdaptiveSync => "AdaptiveSync", 
			CommandType.BlackEqualizer => "BlackEqualizer", 
			CommandType.Brightness => "Brightness", 
			CommandType.ColorB => "ColorB", 
			CommandType.ColorG => "ColorG", 
			CommandType.ColorR => "ColorR", 
			CommandType.ColorTemperature => "ColorTemperautre", 
			CommandType.Contrast => "Contrast", 
			CommandType.ContrastEnhance => "ContrastEnhance", 
			CommandType.Crosshair => "Crosshair", 
			CommandType.EyeCare => "EyeCare", 
			CommandType.FPSCounter => "FPSCounter", 
			CommandType.FPSCounterLoc => "FPSCounterLoc", 
			CommandType.GameLatencyFree => "GameLatencyFree", 
			CommandType.GameTimer => "GameTimer", 
			CommandType.GameTimerCounter1 => "GameTimerCounter", 
			CommandType.GameTimerCounterLoc => "GameTimerCounterLoc", 
			CommandType.GameTimerSettingSelection => "GameTimerSettingSelection", 
			CommandType.GamingMode => "GamingMode", 
			CommandType.HDCR => "HDCR", 
			CommandType.Hotkey => "Hotkey", 
			CommandType.ImageAntiBlur => "ImageAntiBlur", 
			CommandType.InputSource => "InputSource", 
			CommandType.Language => "Language", 
			CommandType.MotionBlurFree => "MotionBlurFree", 
			CommandType.OSDTimeOut => "OSDTimeOut", 
			CommandType.PBPSource => "PBPSource", 
			CommandType.PIPLoc => "PIPLoc", 
			CommandType.PIPPBPOff => "PIPPBPOff", 
			CommandType.PIPSize => "PIPSize", 
			CommandType.PIPSource => "PIPSource", 
			CommandType.Perfessional => "Professional", 
			CommandType.Reset => "Reset", 
			CommandType.ResponseTime => "ResponseTime", 
			CommandType.ScreenSize => "ScreenSize", 
			CommandType.Sharpness => "Sharpness", 
			CommandType.Transparency => "Transparency", 
			_ => string.Empty, 
		};
	}

	public static CommandType StrConvertCmd(string type)
	{
		return type switch
		{
			"AdaptiveSync" => CommandType.AdaptiveSync, 
			"BlackEqualizer" => CommandType.BlackEqualizer, 
			"Brightness" => CommandType.Brightness, 
			"ColorB" => CommandType.ColorB, 
			"ColorG" => CommandType.ColorG, 
			"ColorR" => CommandType.ColorR, 
			"ColorTemperautre" => CommandType.ColorTemperature, 
			"Contrast" => CommandType.Contrast, 
			"ContrastEnhance" => CommandType.ContrastEnhance, 
			"Crosshair" => CommandType.Crosshair, 
			"EyeCare" => CommandType.EyeCare, 
			"FPSCounter" => CommandType.FPSCounter, 
			"FPSCounterLoc" => CommandType.FPSCounterLoc, 
			"GameLatencyFree" => CommandType.GameLatencyFree, 
			"GameTimer" => CommandType.GameTimer, 
			"GameTimerCounter" => CommandType.GameTimerCounter1, 
			"GameTimerCounterLoc" => CommandType.GameTimerCounterLoc, 
			"GameTimerSettingSelection" => CommandType.GameTimerSettingSelection, 
			"GamingMode" => CommandType.GamingMode, 
			"HDCR" => CommandType.HDCR, 
			"Hotkey" => CommandType.Hotkey, 
			"ImageAntiBlur" => CommandType.ImageAntiBlur, 
			"InputSource" => CommandType.InputSource, 
			"Language" => CommandType.Language, 
			"MotionBlurFree" => CommandType.MotionBlurFree, 
			"OSDTimeOut" => CommandType.OSDTimeOut, 
			"PBPSource" => CommandType.PBPSource, 
			"PIPLoc" => CommandType.PIPLoc, 
			"PIPPBPOff" => CommandType.PIPPBPOff, 
			"PIPSize" => CommandType.PIPSize, 
			"PIPSource" => CommandType.PIPSource, 
			"Professional" => CommandType.Perfessional, 
			"Reset" => CommandType.Reset, 
			"ResponseTime" => CommandType.ResponseTime, 
			"ScreenSize" => CommandType.ScreenSize, 
			"Sharpness" => CommandType.Sharpness, 
			"Transparency" => CommandType.Transparency, 
			_ => CommandType.None, 
		};
	}
}
