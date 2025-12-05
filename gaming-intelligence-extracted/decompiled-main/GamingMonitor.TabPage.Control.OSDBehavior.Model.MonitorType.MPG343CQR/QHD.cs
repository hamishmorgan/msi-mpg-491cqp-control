using System.Collections.Generic;
using GamingMonitor.Interface;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.Model.MonitorType.MPG343CQR;

internal class QHD : IBehavior
{
	private List<BehaviorInfo> Modebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.CurMode, CommandType.Contrast, _isKeyCmd: false)
	};

	private List<BehaviorInfo> HDRbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.HDR, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Contrast, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.ColorTemperature, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Color, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Nightvision, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.EyeCare, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> RefreshRatebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.RefreshRateHz, CommandType.ImageAntiBlur, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AntiMotionBlurbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.ResponseTime, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.HDCR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.GameLatencyFree, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> ZeroLatencybehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.GameLatencyFree, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.GameLatencyFree, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.GameLatencyFree, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.GameLatencyFree, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> FreeSyncbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.GameLatencyFree, _isKeyCmd: false),
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.RefreshRateHz, _isKeyCmd: false),
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> HDCRbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.HDCR, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDCR, CommandType.ImageAntiBlur, _isKeyCmd: false)
	};

	private List<BehaviorInfo> ScreenSizebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ScreenSize, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.GameLatencyFree, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> PIPPBPbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.GameLatencyFree, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.OptixScope, _isKeyCmd: false)
	};

	private List<BehaviorInfo> OptixScopebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.OptixScope, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.GameLatencyFree, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.OptixScope, CommandType.PIPPBPOff, _isKeyCmd: false)
	};

	public List<BehaviorInfo> GetBehavior(CommandType cmd)
	{
		return cmd switch
		{
			CommandType.HDR => HDRbehavior, 
			CommandType.AdaptiveSync => FreeSyncbehavior, 
			CommandType.FreeSyncStatus => FreeSyncbehavior, 
			CommandType.RefreshRateHz => RefreshRatebehavior, 
			CommandType.PIPPBPOff => PIPPBPbehavior, 
			CommandType.ScreenSize => ScreenSizebehavior, 
			CommandType.ImageAntiBlur => AntiMotionBlurbehavior, 
			CommandType.HDCR => HDCRbehavior, 
			CommandType.GameLatencyFree => ZeroLatencybehavior, 
			CommandType.OptixScope => OptixScopebehavior, 
			CommandType.CurMode => Modebehavior, 
			_ => null, 
		};
	}
}
