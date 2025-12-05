using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG343CQR;

internal class FreeSync : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule> { 
	{
		CommandType.GameLatencyFree,
		new BaseCmdRule(new BaseCmd
		{
			CmdType = CommandType.GameLatencyFree,
			Enabled = true,
			CmdValue = 1
		}, _valueChanged: true)
	} };

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		profile.Gaming.AdaptiveSync.Enabled = true;
		if (CmdValue == 1)
		{
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType != relatedCmd)
				{
					continue;
				}
				if (version <= 16 && relatedCmd == CommandType.ImageAntiBlur && profile.RefreshRateHz.CmdValue >= 85)
				{
					profile.Gaming.ResponseTime.Enabled = true;
					if (profile.HDRStatus.CmdValue == 0)
					{
						if (profile.Perfessional.HDCR.CmdValue == 0)
						{
							profile.Image.Brightness.Enabled = true;
						}
						if (profile.Perfessional.ImageAntiBlur.CmdValue == 1)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
						continue;
					}
					return null;
				}
				switch (relatedCmd)
				{
				case CommandType.PIPPBPOff:
					profile.Image.ScreenSize.Enabled = true;
					if (profile.HDRStatus.CmdValue != 0)
					{
						continue;
					}
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.PIPPBPOff,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: true);
				case CommandType.OptixScope:
					if (profile.HDRStatus.CmdValue != 0)
					{
						continue;
					}
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.OptixScope,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: true);
				case CommandType.ScreenSize:
					if (profile.Image.ScreenSize.CmdValue == 4)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				}
				if (EnableBehaviorDictionary.ContainsKey(relatedCmd))
				{
					return EnableBehaviorDictionary[relatedCmd];
				}
				return null;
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
