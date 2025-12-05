using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRF_QD;

internal class ScreenSize : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule> { 
	{
		CommandType.DPOverClocking,
		new BaseCmdRule(new BaseCmd
		{
			CmdType = CommandType.DPOverClocking,
			Enabled = false,
			CmdValue = 0
		}, _valueChanged: false)
	} };

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule> { 
	{
		CommandType.DPOverClocking,
		new BaseCmdRule(new BaseCmd
		{
			CmdType = CommandType.DPOverClocking,
			Enabled = true,
			CmdValue = 0
		}, _valueChanged: false)
	} };

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (ScreenSizeItemConverter.ValueConvertToItem(CmdValue).Equals("16:10"))
		{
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
