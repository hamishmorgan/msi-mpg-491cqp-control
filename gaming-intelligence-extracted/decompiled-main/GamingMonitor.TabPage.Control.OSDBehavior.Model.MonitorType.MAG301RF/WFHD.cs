using System.Collections.Generic;
using GamingMonitor.Interface;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.Model.MonitorType.MAG301RF;

internal class WFHD : IBehavior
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
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.AdaptiveSync, _isKeyCmd: false)
	};

	private List<BehaviorInfo> FreeSyncbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.ImageAntiBlur, _isKeyCmd: false)
	};

	private List<BehaviorInfo> HDCRbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.HDCR, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDCR, CommandType.ImageAntiBlur, _isKeyCmd: false)
	};

	private List<BehaviorInfo> Modebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.CurMode, CommandType.Contrast, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.EyeCare, _isKeyCmd: false)
	};

	private List<BehaviorInfo> ECOModebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ECOMode, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ECOMode, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ECOMode, CommandType.DeepSleep, _isKeyCmd: false)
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
		new BehaviorInfo(CommandType.HDR, CommandType.HDCR, _isKeyCmd: false)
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
			_ => null, 
		};
	}
}
