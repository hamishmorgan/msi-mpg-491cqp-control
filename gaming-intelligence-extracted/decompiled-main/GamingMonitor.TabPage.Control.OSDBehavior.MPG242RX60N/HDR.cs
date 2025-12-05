using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N;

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
			CommandType.ImageAntiBlur,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ImageAntiBlur,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.HDCR,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.HDCR,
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
		},
		{
			CommandType.Saturation,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Saturation,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.Hue,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Hue,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.Gamma,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Gamma,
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
				case CommandType.PIPPBPOff:
					profile.Image.ScreenSize.Enabled = true;
					profile.Gaming.ResponseTime.Enabled = true;
					profile.Global.HDMICEC.Enabled = true;
					profile.Gaming.DSC.Enabled = true;
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.PIPPBPOff,
						Enabled = false,
						CmdValue = 0,
						Visible = false
					}, _valueChanged: false);
				case CommandType.Saturation:
					profile.Image.SaturationRGB.Enabled = false;
					profile.Image.SaturationCMY.Enabled = false;
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.Saturation,
						Enabled = false,
						CmdValue = 50,
						Visible = false
					}, _valueChanged: false);
				case CommandType.Hue:
					profile.Image.HueRGB.Enabled = false;
					profile.Image.HueCMY.Enabled = false;
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.Hue,
						Enabled = false,
						CmdValue = 50,
						Visible = false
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
				case CommandType.Brightness:
					profile.Image.Brightness.Visible = true;
					if (profile.Perfessional.ImageAntiBlur.CmdValue == 0 && profile.Perfessional.HDCR.CmdValue == 0 && profile.Gaming.AI_Vision.CmdValue == 0 && profile.Global.ECOFriendly.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Brightness,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.Contrast:
					if (modeType == PageFactory.ModeType.HDR)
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
				case CommandType.Saturation:
					if (modeType == PageFactory.ModeType.HDR)
					{
						profile.Image.SaturationRGB.Enabled = false;
						profile.Image.SaturationCMY.Enabled = false;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Saturation,
							Enabled = false,
							CmdValue = 70,
							Visible = true
						}, _valueChanged: true);
					}
					profile.Image.SaturationRGB.Enabled = true;
					profile.Image.SaturationCMY.Enabled = true;
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.Saturation,
						Enabled = true,
						CmdValue = 70,
						Visible = true
					}, _valueChanged: false);
				case CommandType.Hue:
					if (modeType == PageFactory.ModeType.HDR)
					{
						profile.Image.HueRGB.Enabled = false;
						profile.Image.HueCMY.Enabled = false;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Hue,
							Enabled = false,
							CmdValue = 70,
							Visible = true
						}, _valueChanged: true);
					}
					profile.Image.HueRGB.Enabled = true;
					profile.Image.HueCMY.Enabled = true;
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.Hue,
						Enabled = true,
						CmdValue = 70,
						Visible = true
					}, _valueChanged: false);
				case CommandType.Gamma:
					if (modeType == PageFactory.ModeType.HDR)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Gamma,
							Enabled = false,
							CmdValue = 70,
							Visible = true
						}, _valueChanged: true);
					}
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.Gamma,
						Enabled = true,
						CmdValue = 70,
						Visible = true
					}, _valueChanged: false);
				case CommandType.ImageAntiBlur:
					profile.Perfessional.ImageAntiBlur.Visible = true;
					if (profile.Perfessional.ImageAntiBlur.CmdValue == 1)
					{
						profile.Gaming.ResponseTime.Enabled = false;
					}
					if (profile.Gaming.AdaptiveSync.CmdValue == 0)
					{
						if (profile.RefreshRateHz.CmdValue >= 85)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: false);
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					if (profile.Gaming.AdaptiveSync.CmdValue == 1)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.HDCR:
					profile.Perfessional.HDCR.Visible = true;
					profile.Perfessional.HDCR.Enabled = true;
					if (profile.Gaming.AI_Vision.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.HDCR,
							Enabled = true,
							CmdValue = 0,
							Visible = true
						}, _valueChanged: false);
					}
					break;
				case CommandType.EyeCare:
					if (modeType == PageFactory.ModeType.HDR)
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
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.PIPPBPOff,
							Enabled = true,
							CmdValue = 0,
							Visible = true
						}, _valueChanged: false);
					}
					break;
				case CommandType.OptixScope:
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.OptixScope,
						Enabled = true,
						CmdValue = 0,
						Visible = true
					}, _valueChanged: false);
				case CommandType.ColorTemperature:
					if (modeType == PageFactory.ModeType.HDR)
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
