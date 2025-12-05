using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQRV;

internal class ScreenSize : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.AdaptiveSync,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AdaptiveSync,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: true)
		},
		{
			CommandType.PIPPBPOff,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: true)
		},
		{
			CommandType.GameLatencyFree,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.GameLatencyFree,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: true)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (CmdValue == 4)
		{
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType != relatedCmd)
				{
					continue;
				}
				switch (relatedCmd)
				{
				case CommandType.ImageAntiBlur:
					if (profile.RefreshRateHz.CmdValue > 75 && profile.HDRStatus.CmdValue == 0 && profile.PIPPBP.PIPPBPOff.CmdValue == 0)
					{
						profile.Gaming.ResponseTime.Enabled = true;
						profile.Perfessional.HDCR.Enabled = true;
						profile.Image.Brightness.Enabled = true;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.PIPPBPOff:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.PIPPBPOff,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				default:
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
				if (item2.CmdType != relatedCmd)
				{
					continue;
				}
				if (relatedCmd == CommandType.GameLatencyFree)
				{
					if (profile.Perfessional.ImageAntiBlur.CmdValue == 0 && profile.PIPPBP.PIPPBPOff.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.GameLatencyFree,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					continue;
				}
				if (DisableBehaviorDictionary.ContainsKey(relatedCmd))
				{
					return DisableBehaviorDictionary[relatedCmd];
				}
				return null;
			}
		}
		return null;
	}
}
