using System.Collections.Generic;
using GamingMonitor.Interface;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.Model.MonitorType.MPG321QRF;

internal class WQHD : IBehavior
{
	private List<BehaviorInfo> RefreshRatebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.RefreshRateHz, CommandType.ImageAntiBlur, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AntiMotionBlurbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.ResponseTime, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.AutoBrightnessControl, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> FreeSyncbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> HDCRbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.HDCR, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDCR, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDCR, CommandType.AutoBrightnessControl, _isKeyCmd: false)
	};

	private List<BehaviorInfo> ScreenSizebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ScreenSize, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.OptixScope, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.DPOverClocking, _isKeyCmd: false)
	};

	private List<BehaviorInfo> PIPPBPbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ResponseTime, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.OptixScope, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.DPOverClocking, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.HDMICEC, _isKeyCmd: false)
	};

	private List<BehaviorInfo> OptixScopebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.OptixScope, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.PIPPBPOff, _isKeyCmd: false)
	};

	private List<BehaviorInfo> Modebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.CurMode, CommandType.Contrast, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.ColorTemperature, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.Color, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.AmbientRGBLight, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.EyeCare, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.AutoBrightnessControl, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.SoundTune, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.Sharpness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.ContrastEnhance, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.Nightvision, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.ResponseTime, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.LocalDimming, _isKeyCmd: false)
	};

	private List<BehaviorInfo> HDRbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.HDR, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Sharpness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Nightvision, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.EyeCare, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Contrast, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.ColorTemperature, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Color, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.AutoBrightnessControl, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.AutoBrightnessCustom, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.AmbientRGBLight, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.OptixScope, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.LocalDimming, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AutoBrightnessLightbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AutoBrightnessControl, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AutoBrightnessControl, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AutoBrightnessControl, CommandType.Brightness, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AmbientRGBLightbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AmbientRGBLight, CommandType.EyeCare, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AmbientRGBLight, CommandType.ColorTemperature, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AmbientRGBLight, CommandType.Color, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AmbientRGBLight, CommandType.Contrast, _isKeyCmd: false)
	};

	private List<BehaviorInfo> EyeCarebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.EyeCare, CommandType.AmbientRGBLight, _isKeyCmd: false)
	};

	private List<BehaviorInfo> DPOverClockingbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.DPOverClocking, CommandType.PIPPBPOff, _isKeyCmd: false)
	};

	private List<BehaviorInfo> LocalDimmingbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.LocalDimming, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.LocalDimming, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.LocalDimming, CommandType.AutoBrightnessControl, _isKeyCmd: false)
	};

	public List<BehaviorInfo> GetBehavior(CommandType cmd)
	{
		return cmd switch
		{
			CommandType.HDR => HDRbehavior, 
			CommandType.AdaptiveSync => FreeSyncbehavior, 
			CommandType.RefreshRateHz => RefreshRatebehavior, 
			CommandType.ImageAntiBlur => AntiMotionBlurbehavior, 
			CommandType.HDCR => HDCRbehavior, 
			CommandType.CurMode => Modebehavior, 
			CommandType.AutoBrightnessControl => AutoBrightnessLightbehavior, 
			CommandType.AmbientRGBLight => AmbientRGBLightbehavior, 
			CommandType.EyeCare => EyeCarebehavior, 
			CommandType.ScreenSize => ScreenSizebehavior, 
			CommandType.PIPPBPOff => PIPPBPbehavior, 
			CommandType.OptixScope => OptixScopebehavior, 
			CommandType.DPOverClocking => DPOverClockingbehavior, 
			_ => null, 
		};
	}
}
