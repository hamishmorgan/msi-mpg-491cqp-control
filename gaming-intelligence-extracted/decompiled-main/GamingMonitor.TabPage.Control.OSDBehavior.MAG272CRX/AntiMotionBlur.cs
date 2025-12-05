using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MAG272CRX;

internal class AntiMotionBlur : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule> { 
	{
		CommandType.AdaptiveSync,
		new BaseCmdRule(new BaseCmd
		{
			CmdType = CommandType.AdaptiveSync,
			Enabled = true,
			CmdValue = 0
		}, _valueChanged: true)
	} };

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.ResponseTime,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ResponseTime,
				Enabled = true,
				CmdValue = 1
			}, _valueChanged: false)
		},
		{
			CommandType.GameLatencyFree,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.GameLatencyFree,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		}
	};

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (CmdValue == 1)
		{
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType != relatedCmd)
				{
					continue;
				}
				switch (relatedCmd)
				{
				case CommandType.HDCR:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.HDCR,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.Brightness:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Brightness,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.ResponseTime:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ResponseTime,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.GameLatencyFree:
					if (profile.FreeSyncStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.GameLatencyFree,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: true);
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
				switch (relatedCmd)
				{
				case CommandType.Brightness:
					if (profile.HDRStatus.CmdValue == 0 && profile.Perfessional.HDCR.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Brightness,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.HDCR:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.HDCR,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				default:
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
