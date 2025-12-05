using System.Collections.Generic;
using GamingMonitor.Interface;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.Model.MonitorType.MAG401QR;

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
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> FreeSyncbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> HDCRbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.HDCR, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDCR, CommandType.ImageAntiBlur, _isKeyCmd: false)
	};

	private List<BehaviorInfo> ScreenSizebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ScreenSize, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> PIPPBPbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ResponseTime, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.DPOverClocking, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.HDMICEC, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> Modebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.CurMode, CommandType.Contrast, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.ColorTemperature, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.Color, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.EyeCare, _isKeyCmd: false)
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
		new BehaviorInfo(CommandType.HDR, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> OptixScopebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.OptixScope, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.PIPPBPOff, _isKeyCmd: false)
	};

	private List<BehaviorInfo> Crosshairbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.Crosshair, CommandType.Information, _isKeyCmd: false),
		new BehaviorInfo(CommandType.Crosshair, CommandType.GameTimer, _isKeyCmd: false),
		new BehaviorInfo(CommandType.Crosshair, CommandType.FPSCounter, _isKeyCmd: false)
	};

	private List<BehaviorInfo> FPSCounterbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.FPSCounter, CommandType.Information, _isKeyCmd: false),
		new BehaviorInfo(CommandType.FPSCounter, CommandType.GameTimer, _isKeyCmd: false),
		new BehaviorInfo(CommandType.FPSCounter, CommandType.Crosshair, _isKeyCmd: false)
	};

	private List<BehaviorInfo> Informationbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.Information, CommandType.FPSCounter, _isKeyCmd: false),
		new BehaviorInfo(CommandType.Information, CommandType.GameTimer, _isKeyCmd: false),
		new BehaviorInfo(CommandType.Information, CommandType.Crosshair, _isKeyCmd: false)
	};

	private List<BehaviorInfo> GameTimerbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.GameTimer, CommandType.FPSCounter, _isKeyCmd: false),
		new BehaviorInfo(CommandType.GameTimer, CommandType.Information, _isKeyCmd: false),
		new BehaviorInfo(CommandType.GameTimer, CommandType.Crosshair, _isKeyCmd: false)
	};

	private List<BehaviorInfo> SpecialGameTimerbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.SetSpecialGameTime, CommandType.FPSCounter, _isKeyCmd: false),
		new BehaviorInfo(CommandType.SetSpecialGameTime, CommandType.Information, _isKeyCmd: false),
		new BehaviorInfo(CommandType.SetSpecialGameTime, CommandType.Crosshair, _isKeyCmd: false)
	};

	private List<BehaviorInfo> DPOverClockingbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.DPOverClocking, CommandType.FPSCounter, _isKeyCmd: false),
		new BehaviorInfo(CommandType.DPOverClocking, CommandType.Information, _isKeyCmd: false),
		new BehaviorInfo(CommandType.DPOverClocking, CommandType.Crosshair, _isKeyCmd: false),
		new BehaviorInfo(CommandType.DPOverClocking, CommandType.GameTimer, _isKeyCmd: false)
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
			CommandType.ScreenSize => ScreenSizebehavior, 
			CommandType.PIPPBPOff => PIPPBPbehavior, 
			CommandType.OptixScope => OptixScopebehavior, 
			CommandType.DPOverClocking => DPOverClockingbehavior, 
			CommandType.SetSpecialGameTime => SpecialGameTimerbehavior, 
			CommandType.GameTimer => GameTimerbehavior, 
			CommandType.FPSCounter => FPSCounterbehavior, 
			CommandType.Information => Informationbehavior, 
			CommandType.Crosshair => Crosshairbehavior, 
			_ => null, 
		};
	}
}
