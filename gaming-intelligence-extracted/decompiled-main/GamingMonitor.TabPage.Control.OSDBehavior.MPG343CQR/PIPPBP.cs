using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG343CQR;

internal class PIPPBP : IBehaviorChanged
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
			CommandType.GameLatencyFree,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.GameLatencyFree,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: true)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule> { 
	{
		CommandType.ScreenSize,
		new BaseCmdRule(new BaseCmd
		{
			CmdType = CommandType.ScreenSize,
			Enabled = true,
			CmdValue = 0
		}, _valueChanged: false)
	} };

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
				if (relatedCmd == CommandType.ScreenSize && profile.Image.ScreenSize.CmdValue == 4)
				{
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.ScreenSize,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: true);
				}
				if (relatedCmd == CommandType.ImageAntiBlur && profile.RefreshRateHz.CmdValue >= 85)
				{
					profile.Gaming.ResponseTime.Enabled = true;
					if (profile.HDRStatus.CmdValue == 0)
					{
						profile.Image.Brightness.Enabled = true;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					continue;
				}
				if (relatedCmd == CommandType.OptixScope)
				{
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.OptixScope,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					continue;
				}
				if (EnableBehaviorDictionary.ContainsKey(relatedCmd))
				{
					return EnableBehaviorDictionary[relatedCmd];
				}
				return null;
			}
		}
		else if (CmdValue > 1)
		{
			foreach (BaseCmd item2 in profile.BuildAllCMD(model, version))
			{
				if (item2.CmdType != relatedCmd)
				{
					continue;
				}
				switch (relatedCmd)
				{
				case CommandType.ScreenSize:
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.ScreenSize,
						Enabled = false,
						CmdValue = 0
					}, _valueChanged: true);
				case CommandType.ImageAntiBlur:
					if (profile.RefreshRateHz.CmdValue >= 85)
					{
						profile.Gaming.ResponseTime.Enabled = true;
						if (profile.HDRStatus.CmdValue != 0)
						{
							continue;
						}
						profile.Image.Brightness.Enabled = true;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				}
				if (relatedCmd == CommandType.OptixScope)
				{
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.OptixScope,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					continue;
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
			foreach (BaseCmd item3 in profile.BuildAllCMD(model, version))
			{
				if (item3.CmdType == relatedCmd)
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
