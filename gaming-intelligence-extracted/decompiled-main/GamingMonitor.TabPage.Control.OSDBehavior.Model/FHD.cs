using System.Collections.Generic;
using GamingMonitor.Interface;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.Model;

internal class FHD : IBehavior
{
	private List<BehaviorInfo> InputSourcebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.InputSource, CommandType.AdaptiveSync, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AdaptiveSyncbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.ResponseTime, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.FPSCounter, _isKeyCmd: true)
	};

	private List<BehaviorInfo> FreeSyncbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.ResponseTime, _isKeyCmd: false),
		new BehaviorInfo(CommandType.FreeSyncStatus, CommandType.RefreshRateHz, _isKeyCmd: true)
	};

	private List<BehaviorInfo> RefreshRatebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.RefreshRateHz, CommandType.ImageAntiBlur, _isKeyCmd: true),
		new BehaviorInfo(CommandType.RefreshRateHz, CommandType.ResponseTime, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AntiMotionBlurbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.ResponseTime, _isKeyCmd: true),
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.HDCR, _isKeyCmd: false)
	};

	private List<BehaviorInfo> ResponseTimebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.HDCR, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ResponseTime, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.ResponseTime, CommandType.HDCR, _isKeyCmd: true)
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
			CommandType.ImageAntiBlur => AntiMotionBlurbehavior, 
			CommandType.ResponseTime => ResponseTimebehavior, 
			CommandType.HDCR => HDCRbehavior, 
			_ => null, 
		};
	}
}
