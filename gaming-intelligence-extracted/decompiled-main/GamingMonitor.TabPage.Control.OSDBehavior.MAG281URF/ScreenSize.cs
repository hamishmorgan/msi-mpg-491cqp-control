using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MAG281URF;

internal class ScreenSize : IBehaviorChanged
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

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (CmdValue == 3)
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
					if (profile.HDRStatus.CmdValue != 0)
					{
						break;
					}
					if (profile.RefreshRateHz.CmdValue >= 85 && profile.Gaming.AdaptiveSync.CmdValue == 0 && profile.PIPPBP.PIPPBPOff.CmdValue == 0 && profile.Gaming.OptixScope.CmdValue == 0)
					{
						profile.Gaming.ResponseTime.Enabled = true;
						profile.Perfessional.HDCR.Enabled = true;
						if (profile.CurMode.CmdValue != 6)
						{
							profile.Image.Brightness.Enabled = true;
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					if (profile.Gaming.AdaptiveSync.CmdValue == 1 && profile.PIPPBP.PIPPBPOff.CmdValue == 0 && profile.Gaming.OptixScope.CmdValue == 0)
					{
						profile.Gaming.ResponseTime.Enabled = true;
						profile.Perfessional.HDCR.Enabled = true;
						if (profile.CurMode.CmdValue != 6)
						{
							profile.Image.Brightness.Enabled = true;
						}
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
						profile.Gaming.ResponseTime.Enabled = true;
						profile.Global.HDMICEC.Enabled = true;
						profile.Global.HDMI2_1.Enabled = true;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.PIPPBPOff,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.OptixScope:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.OptixScope,
							Enabled = true,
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
