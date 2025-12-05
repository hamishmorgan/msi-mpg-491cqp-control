using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQPX_QD_OLED;

internal class FreeSync : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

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
				switch (relatedCmd)
				{
				case CommandType.ScreenSize:
				{
					string text = ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue);
					if (text.Equals("1:1") || text.Equals("24.5\"") || text.Equals("27\""))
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
				case CommandType.PIPPBPOff:
					if (profile.HDRStatus.CmdValue != 0)
					{
						break;
					}
					if (version >= 21)
					{
						profile.Global.HDMI2_1.Enabled = true;
						if (profile.Global.InputSource.CmdValue != 0 && profile.Global.InputSource.CmdValue != 1)
						{
							profile.Gaming.DSC.Enabled = true;
						}
					}
					if (profile.Gaming.DSC.CmdValue == 0)
					{
						profile.Image.ScreenSize.Enabled = true;
					}
					profile.Global.HDMICEC.Enabled = true;
					profile.Image.DisplayHDR.Enabled = true;
					if (profile.Gaming.DSC.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.PIPPBPOff,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.PIPPBPOff,
						Enabled = false,
						CmdValue = 0
					}, _valueChanged: true);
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
