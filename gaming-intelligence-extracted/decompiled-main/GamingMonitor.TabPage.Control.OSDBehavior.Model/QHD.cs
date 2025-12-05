using System.Collections.Generic;
using GamingMonitor.Interface;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.Model;

internal class QHD : IBehavior
{
	private List<BehaviorInfo> InputSourcebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.InputSource, CommandType.AdaptiveSync, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AdaptiveSyncbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.ResponseTime, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.FPSCounter, _isKeyCmd: true)
	};

	private List<BehaviorInfo> FreeSyncbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.PIPPBPOff, _isKeyCmd: false),
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.ResponseTime, _isKeyCmd: false),
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.RefreshRateHz, _isKeyCmd: true)
	};

	private List<BehaviorInfo> RefreshRatebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.RefreshRateHz, CommandType.PIPPBPOff, _isKeyCmd: true),
		new BehaviorInfo(CommandType.RefreshRateHz, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.RefreshRateHz, CommandType.ResponseTime, _isKeyCmd: false)
	};

	private List<BehaviorInfo> PIPPBPbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ScreenSize, _isKeyCmd: true),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.GameLatencyFree, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ResponseTime, _isKeyCmd: false)
	};

	private List<BehaviorInfo> ScreenSizebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ScreenSize, CommandType.ResponseTime, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.ImageAntiBlur, _isKeyCmd: true),
		new BehaviorInfo(CommandType.ScreenSize, CommandType.GameLatencyFree, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AntiMotionBlurbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.ResponseTime, _isKeyCmd: true),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.GameLatencyFree, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.HDCR, _isKeyCmd: false)
	};

	private List<BehaviorInfo> ResponseTimebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ResponseTime, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ResponseTime, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ResponseTime, CommandType.GameLatencyFree, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ResponseTime, CommandType.HDCR, _isKeyCmd: true),
		new BehaviorInfo(CommandType.ResponseTime, CommandType.ScreenSize, _isKeyCmd: false)
	};

	private List<BehaviorInfo> HDCRbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.HDCR, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDCR, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDCR, CommandType.ResponseTime, _isKeyCmd: false)
	};

	public List<BehaviorInfo> GetBehavior(CommandType cmd)
	{
		return cmd switch
		{
			CommandType.InputSource => InputSourcebehavior, 
			CommandType.AdaptiveSync => AdaptiveSyncbehavior, 
			CommandType.FreeSyncStatus => FreeSyncbehavior, 
			CommandType.RefreshRateHz => RefreshRatebehavior, 
			CommandType.PIPPBPOff => PIPPBPbehavior, 
			CommandType.ScreenSize => ScreenSizebehavior, 
			CommandType.ImageAntiBlur => AntiMotionBlurbehavior, 
			CommandType.ResponseTime => ResponseTimebehavior, 
			CommandType.HDCR => HDCRbehavior, 
			_ => null, 
		};
	}
}
