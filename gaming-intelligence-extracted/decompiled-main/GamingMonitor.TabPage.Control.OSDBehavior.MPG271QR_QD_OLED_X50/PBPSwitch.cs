using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG271QR_QD_OLED_X50;

public class PBPSwitch : IBehaviorChanged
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
			CommandType.OptixScope,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.OptixScope,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: true)
		},
		{
			CommandType.HDMICEC,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.HDMICEC,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: true)
		},
		{
			CommandType.DSC,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.DSC,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.HDMI2_1,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.HDMI2_1,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: false)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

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
				if (relatedCmd == CommandType.ScreenSize)
				{
					string text = ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue);
					if (text.Equals("1:1") || text.Equals("24.5\"") || text.Equals("16:10"))
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = false,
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
