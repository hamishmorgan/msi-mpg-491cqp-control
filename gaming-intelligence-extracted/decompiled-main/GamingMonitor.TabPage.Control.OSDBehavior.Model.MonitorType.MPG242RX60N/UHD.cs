using System.Collections.Generic;
using GamingMonitor.Interface;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.Model.MonitorType.MPG242RX60N;

internal class UHD : IBehavior
{
	private List<BehaviorInfo> ECOFriendly_behavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ECOFriendly, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ECOFriendly, CommandType.Contrast, _isKeyCmd: false)
	};

	private List<BehaviorInfo> RefreshRate_behavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.RefreshRateHz, CommandType.ImageAntiBlur, _isKeyCmd: false)
	};

	private List<BehaviorInfo> ImageAntiBlur_behavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.ResponseTime, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.OptixScope, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.AI_Vision, _isKeyCmd: false)
	};

	private List<BehaviorInfo> HDCR_behavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.HDCR, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDCR, CommandType.ImageAntiBlur, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AIDualMode_behavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AIDualMode, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AIDualMode, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AIDualMode, CommandType.DSC, _isKeyCmd: false)
	};

	private List<BehaviorInfo> PanelResolution_1behavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.PanelResolutionType, CommandType.ScreenSize, _isKeyCmd: false)
	};

	private List<BehaviorInfo> DSCbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.DSC, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.DSC, CommandType.PIPPBPOff, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AI_Visionbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AI_Vision, CommandType.Nightvision, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AI_Vision, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AI_Vision, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AI_Vision, CommandType.Brightness, _isKeyCmd: false)
	};

	private List<BehaviorInfo> FreeSyncbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> ScreenSizebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ScreenSize, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> PIPPBPbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ResponseTime, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.OptixScope, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.HDMICEC, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.AIDualMode, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.DSC, _isKeyCmd: false)
	};

	private List<BehaviorInfo> OptixScopebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.OptixScope, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.PIPPBPOff, _isKeyCmd: false)
	};

	private List<BehaviorInfo> Modebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.CurMode, CommandType.Contrast, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.ColorTemperature, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.Color, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.EyeCare, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.Saturation, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.Hue, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.Gamma, _isKeyCmd: false)
	};

	private List<BehaviorInfo> HDRbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.HDR, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Sharpness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Nightvision, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.EyeCare, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Contrast, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.ColorTemperature, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Color, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.OptixScope, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.AI_Vision, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Saturation, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Hue, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Gamma, _isKeyCmd: false)
	};

	public List<BehaviorInfo> GetBehavior(CommandType cmd)
	{
		return cmd switch
		{
			CommandType.HDR => HDRbehavior, 
			CommandType.AdaptiveSync => FreeSyncbehavior, 
			CommandType.CurMode => Modebehavior, 
			CommandType.ScreenSize => ScreenSizebehavior, 
			CommandType.PIPPBPOff => PIPPBPbehavior, 
			CommandType.OptixScope => OptixScopebehavior, 
			CommandType.AI_Vision => AI_Visionbehavior, 
			CommandType.AIDualMode => AIDualMode_behavior, 
			CommandType.DSC => DSCbehavior, 
			CommandType.PanelResolutionType => PanelResolution_1behavior, 
			CommandType.HDCR => HDCR_behavior, 
			CommandType.ImageAntiBlur => ImageAntiBlur_behavior, 
			CommandType.RefreshRateHz => RefreshRate_behavior, 
			CommandType.ECOFriendly => ECOFriendly_behavior, 
			_ => null, 
		};
	}
}
