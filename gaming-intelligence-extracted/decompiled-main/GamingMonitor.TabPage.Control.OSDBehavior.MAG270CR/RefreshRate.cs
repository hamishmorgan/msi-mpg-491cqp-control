using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MAG270CR;

internal class RefreshRate : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		profile.Gaming.AdaptiveSync.Enabled = true;
		if (CmdValue > 75)
		{
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType != relatedCmd)
				{
					continue;
				}
				if (relatedCmd == CommandType.ImageAntiBlur)
				{
					if (profile.Perfessional.ImageAntiBlur.CmdValue == 1)
					{
						profile.Gaming.ResponseTime.Enabled = false;
					}
					else if (profile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						profile.Gaming.ResponseTime.Enabled = true;
					}
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.ImageAntiBlur,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: false);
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
					if (relatedCmd == CommandType.ImageAntiBlur)
					{
						profile.Gaming.ResponseTime.Enabled = true;
						profile.Perfessional.ImageAntiBlur.CmdValue = 0;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: true);
					}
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
