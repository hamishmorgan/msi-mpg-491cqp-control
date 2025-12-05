using System.Collections.Generic;
using GamingMonitor.Interface;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.Model.MonitorType.MPG491CQP_QD_OLED;

internal class DQHD : IBehavior
{
	private List<BehaviorInfo> AI_Visionbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.Nightvision, _isKeyCmd: false)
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
		new BehaviorInfo(CommandType.ScreenSize, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> PIPPBPbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.OptixScope, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.HDMICEC, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.HDMI2_1, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.DisplayHDR, _isKeyCmd: false)
	};

	private List<BehaviorInfo> OptixScopebehavior = new List<BehaviorInfo>
	{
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
		new BehaviorInfo(CommandType.HDR, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.AutoBrightnessControl, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.AutoBrightnessCustom, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.AmbientRGBLight, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.OptixScope, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.AI_Vision, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AutoBrightnessLightbehavior = new List<BehaviorInfo>
	{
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

	public List<BehaviorInfo> GetBehavior(CommandType cmd)
	{
		return cmd switch
		{
			CommandType.HDR => HDRbehavior, 
			CommandType.AdaptiveSync => FreeSyncbehavior, 
			CommandType.CurMode => Modebehavior, 
			CommandType.AutoBrightnessControl => AutoBrightnessLightbehavior, 
			CommandType.AmbientRGBLight => AmbientRGBLightbehavior, 
			CommandType.EyeCare => EyeCarebehavior, 
			CommandType.ScreenSize => ScreenSizebehavior, 
			CommandType.PIPPBPOff => PIPPBPbehavior, 
			CommandType.OptixScope => OptixScopebehavior, 
			CommandType.AI_Vision => AI_Visionbehavior, 
			_ => null, 
		};
	}
}
