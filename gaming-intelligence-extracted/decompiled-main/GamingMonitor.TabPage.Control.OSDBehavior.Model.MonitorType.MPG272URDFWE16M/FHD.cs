using System.Collections.Generic;
using GamingMonitor.Interface;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.Model.MonitorType.MPG272URDFWE16M;

internal class FHD : IBehavior
{
	private List<BehaviorInfo> AIDualMode_behavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AIDualMode, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AIDualMode, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AIDualMode, CommandType.DSC, _isKeyCmd: false)
	};

	private List<BehaviorInfo> DSCbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.DSC, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.DSC, CommandType.PIPPBPOff, _isKeyCmd: false)
	};

	private List<BehaviorInfo> OptixScopebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.OptixScope, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.PIPPBPOff, _isKeyCmd: false)
	};

	private List<BehaviorInfo> LocalDimmingbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.LocalDimming, CommandType.HaloDimming, _isKeyCmd: false)
	};

	private List<BehaviorInfo> PanelResolution_1behavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.PanelResolutionType, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PanelResolutionType, CommandType.RefreshRateHz, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AI_Visionbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AI_Vision, CommandType.Nightvision, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AI_Vision, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AI_Vision, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AI_Vision, CommandType.Brightness, _isKeyCmd: false)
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
		new BehaviorInfo(CommandType.HDR, CommandType.AI_Vision, _isKeyCmd: false)
	};

	private List<BehaviorInfo> RefreshRatebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.RefreshRateHz, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.RefreshRateHz, CommandType.ScreenSize, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AntiMotionBlurbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.ResponseTime, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.AI_Vision, _isKeyCmd: false),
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
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.OptixScope, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.DSC, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.HDMICEC, _isKeyCmd: false)
	};

	private List<BehaviorInfo> Modebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.CurMode, CommandType.Contrast, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.EyeCare, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.Brightness, _isKeyCmd: false)
	};

	public List<BehaviorInfo> GetBehavior(CommandType cmd)
	{
		return cmd switch
		{
			CommandType.AI_Vision => AI_Visionbehavior, 
			CommandType.HDR => HDRbehavior, 
			CommandType.AdaptiveSync => FreeSyncbehavior, 
			CommandType.RefreshRateHz => RefreshRatebehavior, 
			CommandType.ImageAntiBlur => AntiMotionBlurbehavior, 
			CommandType.HDCR => HDCRbehavior, 
			CommandType.CurMode => Modebehavior, 
			CommandType.ScreenSize => ScreenSizebehavior, 
			CommandType.PIPPBPOff => PIPPBPbehavior, 
			CommandType.PanelResolutionType => PanelResolution_1behavior, 
			CommandType.LocalDimming => LocalDimmingbehavior, 
			CommandType.DSC => DSCbehavior, 
			CommandType.AIDualMode => AIDualMode_behavior, 
			CommandType.OptixScope => OptixScopebehavior, 
			_ => null, 
		};
	}
}
