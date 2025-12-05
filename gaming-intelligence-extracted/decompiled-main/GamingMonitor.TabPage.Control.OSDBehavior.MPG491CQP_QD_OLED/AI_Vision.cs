using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQP_QD_OLED;

internal class AI_Vision : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule> { 
	{
		CommandType.Nightvision,
		new BaseCmdRule(new BaseCmd
		{
			CmdType = CommandType.Nightvision,
			Enabled = false,
			CmdValue = 0
		}, _valueChanged: false)
	} };

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule> { 
	{
		CommandType.Nightvision,
		new BaseCmdRule(new BaseCmd
		{
			CmdType = CommandType.Nightvision,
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
				if (item.CmdType == relatedCmd)
				{
					if (profile.HDRStatus.CmdValue == 1)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Nightvision,
							Enabled = false,
							CmdValue = 0,
							Visible = false
						}, _valueChanged: false);
					}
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
					if (profile.HDRStatus.CmdValue == 1)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Nightvision,
							Enabled = false,
							CmdValue = 0,
							Visible = false
						}, _valueChanged: false);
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
