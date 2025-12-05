using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED;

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
		ConvertFactory.GetInstance().ConvertCmdValueToModeType(profile.CurMode.CmdValue, version);
		if (version >= 21)
		{
			switch (ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue))
			{
			case "1:1":
			case "24.5\"":
			case "27\"":
				foreach (BaseCmd item in profile.BuildAllCMD(model, version))
				{
					if (item.CmdType != relatedCmd)
					{
						continue;
					}
					switch (relatedCmd)
					{
					case CommandType.AdaptiveSync:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AdaptiveSync,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					case CommandType.PIPPBPOff:
						if (profile.HDRStatus.CmdValue == 0)
						{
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
				break;
			case "16:10":
				foreach (BaseCmd item2 in profile.BuildAllCMD(model, version))
				{
					if (item2.CmdType == relatedCmd)
					{
						if (relatedCmd == CommandType.HDMI2_1)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.HDMI2_1,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: false);
						}
						return null;
					}
				}
				break;
			default:
				foreach (BaseCmd item3 in profile.BuildAllCMD(model, version))
				{
					if (item3.CmdType != relatedCmd)
					{
						continue;
					}
					if (relatedCmd == CommandType.HDMI2_1)
					{
						if (profile.PIPPBP.PIPPBPOff.CmdValue == 0)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.HDMI2_1,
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
				break;
			}
		}
		else if (CmdValue == 4)
		{
			foreach (BaseCmd item4 in profile.BuildAllCMD(model, version))
			{
				if (item4.CmdType != relatedCmd)
				{
					continue;
				}
				switch (relatedCmd)
				{
				case CommandType.AdaptiveSync:
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.AdaptiveSync,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: true);
				case CommandType.PIPPBPOff:
					if (profile.HDRStatus.CmdValue == 0)
					{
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
			foreach (BaseCmd item5 in profile.BuildAllCMD(model, version))
			{
				if (item5.CmdType == relatedCmd)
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
