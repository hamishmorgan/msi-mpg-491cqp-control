using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR;

internal class DPOverClocking : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (CmdValue == 1 && !profile.Global.DPOverClocking.ForCheck && (profile.Global.InputSource.CmdValue == 2 || profile.Global.InputSource.CmdValue == 3))
		{
			int num = 0;
			if (profile.Gaming.GameTimer.CmdValue > 0)
			{
				num++;
			}
			if (profile.Gaming.FPSCounter.CmdValue > 0)
			{
				num++;
			}
			if (profile.Gaming.Crosshair.CmdValue > 0)
			{
				num++;
			}
			if (profile.Global.Information.CmdValue > 0)
			{
				num++;
			}
			if (num > 1)
			{
				profile.Gaming.CrosshairEnable.CmdValue = 0;
				profile.Gaming.Crosshair.CmdValue = 0;
				profile.Gaming.FPSCounter.CmdValue = 0;
				profile.Gaming.GameTimerEnabled = 0;
				profile.Gaming.GameTimer.CmdValue = 0;
				profile.Global.Information.CmdValue = 0;
			}
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType == relatedCmd)
				{
					if (EnableBehaviorDictionary.ContainsKey(relatedCmd))
					{
						return EnableBehaviorDictionary[relatedCmd];
					}
					return null;
				}
			}
		}
		else
		{
			foreach (BaseCmd item2 in profile.BuildAllCMD(model, version))
			{
				if (item2.CmdType == relatedCmd)
				{
					if (DisableBehaviorDictionary.ContainsKey(relatedCmd))
					{
						return DisableBehaviorDictionary[relatedCmd];
					}
					return null;
				}
			}
		}
		return null;
	}
}
