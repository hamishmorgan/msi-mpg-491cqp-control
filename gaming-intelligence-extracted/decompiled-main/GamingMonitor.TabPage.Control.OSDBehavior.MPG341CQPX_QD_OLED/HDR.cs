using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQPX_QD_OLED;

internal class HDR : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.Brightness,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Brightness,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.Contrast,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Contrast,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.ColorTemperature,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ColorTemperature,
				Enabled = false,
				CmdValue = 1,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.Color,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Color,
				Enabled = false,
				CmdValue = 1,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.Nightvision,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Nightvision,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.EyeCare,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.EyeCare,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.OptixScope,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.OptixScope,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.PIPPBPOff,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.AI_Vision,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AI_Vision,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.Nightvision,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Nightvision,
				Enabled = true,
				CmdValue = 0,
				Visible = true
			}, _valueChanged: false)
		},
		{
			CommandType.AI_Vision,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AI_Vision,
				Enabled = true,
				CmdValue = 0,
				Visible = true
			}, _valueChanged: false)
		}
	};

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		PageFactory.ModeType modeType = ConvertFactory.GetInstance().ConvertCmdValueToModeType(profile.CurMode.CmdValue, version);
		string text = ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue);
		if (CmdValue == 1)
		{
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType != relatedCmd)
				{
					continue;
				}
				if (relatedCmd == CommandType.PIPPBPOff)
				{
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
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.PIPPBPOff,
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
				case CommandType.Brightness:
					profile.Image.Brightness.Visible = true;
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.Brightness,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: false);
				case CommandType.Contrast:
					if ((uint)(modeType - 8) <= 2u)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = false,
							CmdValue = 70,
							Visible = true
						}, _valueChanged: true);
					}
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.Contrast,
						Enabled = true,
						CmdValue = 70,
						Visible = true
					}, _valueChanged: false);
				case CommandType.EyeCare:
					if ((uint)(modeType - 8) <= 2u)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.EyeCare,
							Enabled = false,
							CmdValue = 0,
							Visible = true
						}, _valueChanged: false);
					}
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.EyeCare,
						Enabled = true,
						CmdValue = 0,
						Visible = true
					}, _valueChanged: false);
				case CommandType.PIPPBPOff:
					profile.PIPPBP.PIPPBPOff.Visible = true;
					if (profile.Gaming.DSC.CmdValue == 0)
					{
						profile.PIPPBP.PIPPBPOff.Enabled = true;
						if (profile.Gaming.AdaptiveSync.CmdValue == 0 && (!text.Equals("1:1") || !text.Equals("16:10") || text.Equals("24.5\"") || text.Equals("27\"")))
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.PIPPBPOff,
								Enabled = true,
								CmdValue = 0,
								Visible = true
							}, _valueChanged: false);
						}
					}
					else
					{
						profile.PIPPBP.PIPPBPOff.Enabled = false;
						if (profile.Gaming.AdaptiveSync.CmdValue == 0 && (!text.Equals("1:1") || !text.Equals("16:10") || text.Equals("24.5\"") || text.Equals("27\"")))
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.PIPPBPOff,
								Enabled = false,
								CmdValue = 0,
								Visible = true
							}, _valueChanged: false);
						}
					}
					break;
				case CommandType.OptixScope:
					if (profile.Gaming.AdaptiveSync.CmdValue == 0 && (!text.Equals("1:1") || text.Equals("24.5\"") || text.Equals("27\"")))
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.OptixScope,
							Enabled = true,
							CmdValue = 0,
							Visible = true
						}, _valueChanged: false);
					}
					break;
				case CommandType.ColorTemperature:
					if ((uint)(modeType - 8) <= 2u)
					{
						profile.Image.ColorAll.Enabled = false;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ColorTemperature,
							Enabled = false,
							CmdValue = 1,
							Visible = true
						}, _valueChanged: true);
					}
					profile.Image.ColorAll.Enabled = true;
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.ColorTemperature,
						Enabled = true,
						CmdValue = 1,
						Visible = true
					}, _valueChanged: false);
				case CommandType.Nightvision:
					if (profile.Gaming.AI_Vision.CmdValue == 1)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Nightvision,
							Enabled = false,
							CmdValue = 0,
							Visible = true
						}, _valueChanged: false);
					}
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.Nightvision,
						Enabled = true,
						CmdValue = 0,
						Visible = true
					}, _valueChanged: false);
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
