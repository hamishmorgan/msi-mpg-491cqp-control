using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR;

internal class RefreshRateCounter : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.GameTimer,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.FPSCounter,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: true)
		},
		{
			CommandType.Crosshair,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Crosshair,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: true)
		},
		{
			CommandType.Information,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Information,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: true)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (CmdValue == 1)
		{
			if (profile.Global.DPOverClocking.CmdValue == 1 && profile.Global.DPOverClocking.ForCheck && (profile.Global.InputSource.CmdValue == 2 || profile.Global.InputSource.CmdValue == 3))
			{
				foreach (BaseCmd item in profile.BuildAllCMD(model, version))
				{
					if (item.CmdType != relatedCmd)
					{
						continue;
					}
					switch (relatedCmd)
					{
					case CommandType.Crosshair:
						profile.Gaming.CrosshairEnable.CmdValue = 0;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Crosshair,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					case CommandType.GameTimer:
						profile.Gaming.GameTimerEnabled = 0;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.GameTimer,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					default:
						if (EnableBehaviorDictionary.ContainsKey(relatedCmd))
						{
							return EnableBehaviorDictionary[relatedCmd];
						}
						return null;
					}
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
