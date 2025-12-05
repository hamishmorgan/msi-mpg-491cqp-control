using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED;

internal class Mode : IBehaviorChanged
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
			CommandType.AutoBrightnessControl,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AutoBrightnessControl,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.AutoBrightnessCustom,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AutoBrightnessCustom,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.AmbientRGBLight,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AmbientRGBLight,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.LocalDimming,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.LocalDimming,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.SoundTune,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.SoundTune,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.AdaptiveSync,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AdaptiveSync,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.Sharpness,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Sharpness,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.ContrastEnhance,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ContrastEnhance,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		PageFactory.ModeType modeType = ConvertFactory.GetInstance().ConvertCmdValueToModeType(CmdValue, version);
		if ((uint)(modeType - 8) <= 2u)
		{
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType != relatedCmd)
				{
					continue;
				}
				switch (relatedCmd)
				{
				case CommandType.Contrast:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = false,
							CmdValue = 70
						}, _valueChanged: true);
					}
					break;
				case CommandType.EyeCare:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.EyeCare,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.ColorTemperature:
					if (profile.HDRStatus.CmdValue == 0)
					{
						profile.Image.ColorAll.Enabled = false;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ColorTemperature,
							Enabled = false,
							CmdValue = 1
						}, _valueChanged: true);
					}
					break;
				case CommandType.AmbientRGBLight:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AmbientRGBLight,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				default:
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
				case CommandType.Contrast:
					if (profile.HDRStatus.CmdValue == 0 && profile.Global.AmbientRGBLight.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = true,
							CmdValue = 70
						}, _valueChanged: false);
					}
					break;
				case CommandType.EyeCare:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.EyeCare,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.ColorTemperature:
					if (profile.HDRStatus.CmdValue == 0 && profile.Global.AmbientRGBLight.CmdValue == 0)
					{
						profile.Image.ColorAll.Enabled = true;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ColorTemperature,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.AmbientRGBLight:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AmbientRGBLight,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.AutoBrightnessControl:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AutoBrightnessControl,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.SoundTune:
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.SoundTune,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: false);
				case CommandType.AdaptiveSync:
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.AdaptiveSync,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: false);
				case CommandType.Brightness:
					if (profile.HDRStatus.CmdValue == 0)
					{
						if (profile.Global.AutoBrightnessControl.CmdValue == 0)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.Brightness,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: false);
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Brightness,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.Sharpness:
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.Sharpness,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: false);
				case CommandType.ContrastEnhance:
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.ContrastEnhance,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: false);
				case CommandType.Nightvision:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Nightvision,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.LocalDimming:
					if (profile.HDRStatus.CmdValue == 1)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.LocalDimming,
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
