using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG321CURX_QD_OLED;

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
			CommandType.HDMICEC,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.HDMICEC,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: true)
		},
		{
			CommandType.DisplayHDR,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.DisplayHDR,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.DSC,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.DSC,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: false)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.HDMICEC,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.HDMICEC,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.DisplayHDR,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.DisplayHDR,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.DSC,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.DSC,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		}
	};

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		ConvertFactory.GetInstance().ConvertCmdValueToModeType(profile.CurMode.CmdValue, version);
		string text = ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue);
		if (CmdValue > 0)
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
					switch (CmdValue)
					{
					case 2:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: true);
					case 1:
						if (text.Equals("1:1") || text.Equals("16:10") || text.Equals("24.5\"") || text.Equals("27\""))
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ScreenSize,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: true);
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.AdaptiveSync:
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.AdaptiveSync,
						Enabled = true,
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
				case CommandType.HDMI2_1:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.HDMI2_1,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.DisplayHDR:
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.DisplayHDR,
						Enabled = false,
						CmdValue = 0
					}, _valueChanged: false);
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
				case CommandType.ScreenSize:
					if (profile.Gaming.DSC.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.HDMI2_1:
					if (!text.Equals("16:10"))
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.HDMI2_1,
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
