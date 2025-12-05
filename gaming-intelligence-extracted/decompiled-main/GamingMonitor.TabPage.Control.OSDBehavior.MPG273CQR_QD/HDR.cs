using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQR_QD;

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
			CommandType.AutoBrightnessControl,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AutoBrightnessControl,
				Enabled = true,
				CmdValue = 0,
				Visible = true
			}, _valueChanged: false)
		},
		{
			CommandType.AutoBrightnessCustom,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AutoBrightnessCustom,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.AmbientRGBLight,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AmbientRGBLight,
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
				if (item2.CmdType != relatedCmd)
				{
					continue;
				}
				switch (relatedCmd)
				{
				case CommandType.Brightness:
					if ((uint)(modeType - 12) <= 2u)
					{
						return null;
					}
					profile.Image.Brightness.Visible = true;
					if (profile.Perfessional.ImageAntiBlur.CmdValue == 0 && profile.Perfessional.HDCR.CmdValue == 0 && profile.Global.AutoBrightnessControl.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Brightness,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					continue;
				case CommandType.Contrast:
					switch (modeType)
					{
					case PageFactory.ModeType.Calibration1:
					case PageFactory.ModeType.Calibration2:
					case PageFactory.ModeType.Calibration3:
						return null;
					case PageFactory.ModeType.HDR:
					case PageFactory.ModeType.AdobeRGB:
					case PageFactory.ModeType.DisplayP3:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = false,
							CmdValue = 70,
							Visible = true
						}, _valueChanged: true);
					default:
						if (profile.Global.AmbientRGBLight.CmdValue == 1)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.Contrast,
								Enabled = false,
								CmdValue = 70,
								Visible = true
							}, _valueChanged: false);
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = true,
							CmdValue = 70,
							Visible = true
						}, _valueChanged: false);
					}
				case CommandType.ImageAntiBlur:
					if ((uint)(modeType - 12) <= 2u)
					{
						return null;
					}
					profile.Perfessional.ImageAntiBlur.Visible = true;
					if (profile.Gaming.AdaptiveSync.CmdValue == 0 && profile.Perfessional.HDCR.CmdValue == 0 && profile.RefreshRateHz.CmdValue >= 85)
					{
						if (profile.Perfessional.ImageAntiBlur.CmdValue == 1)
						{
							profile.Gaming.ResponseTime.Enabled = false;
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					continue;
				case CommandType.HDCR:
					if ((uint)(modeType - 12) <= 2u)
					{
						return null;
					}
					profile.Perfessional.HDCR.Visible = true;
					if (profile.Perfessional.ImageAntiBlur.CmdValue == 0 && profile.Global.AutoBrightnessControl.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.HDCR,
							Enabled = true,
							CmdValue = 0,
							Visible = true
						}, _valueChanged: false);
					}
					continue;
				case CommandType.EyeCare:
					switch (modeType)
					{
					case PageFactory.ModeType.Calibration1:
					case PageFactory.ModeType.Calibration2:
					case PageFactory.ModeType.Calibration3:
						return null;
					case PageFactory.ModeType.HDR:
					case PageFactory.ModeType.AdobeRGB:
					case PageFactory.ModeType.DisplayP3:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.EyeCare,
							Enabled = false,
							CmdValue = 0,
							Visible = true
						}, _valueChanged: false);
					default:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.EyeCare,
							Enabled = true,
							CmdValue = 0,
							Visible = true
						}, _valueChanged: false);
					}
				case CommandType.ColorTemperature:
					switch (modeType)
					{
					case PageFactory.ModeType.Calibration1:
					case PageFactory.ModeType.Calibration2:
					case PageFactory.ModeType.Calibration3:
						return null;
					case PageFactory.ModeType.HDR:
					case PageFactory.ModeType.AdobeRGB:
					case PageFactory.ModeType.DisplayP3:
						profile.Image.ColorAll.Enabled = false;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ColorTemperature,
							Enabled = false,
							CmdValue = 0,
							Visible = true
						}, _valueChanged: false);
					default:
						if (profile.Global.AmbientRGBLight.CmdValue == 1)
						{
							profile.Image.ColorAll.Enabled = false;
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ColorTemperature,
								Enabled = false,
								CmdValue = 0,
								Visible = true
							}, _valueChanged: false);
						}
						profile.Image.ColorAll.Enabled = true;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ColorTemperature,
							Enabled = true,
							CmdValue = 0,
							Visible = true
						}, _valueChanged: false);
					}
				case CommandType.AmbientRGBLight:
					switch (modeType)
					{
					case PageFactory.ModeType.Calibration1:
					case PageFactory.ModeType.Calibration2:
					case PageFactory.ModeType.Calibration3:
						return null;
					case PageFactory.ModeType.HDR:
					case PageFactory.ModeType.AdobeRGB:
					case PageFactory.ModeType.DisplayP3:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AmbientRGBLight,
							Enabled = false,
							CmdValue = 0,
							Visible = true
						}, _valueChanged: false);
					default:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AmbientRGBLight,
							Enabled = true,
							CmdValue = 0,
							Visible = true
						}, _valueChanged: false);
					}
				}
				if (DisableBehaviorDictionary.ContainsKey(relatedCmd))
				{
					if ((uint)(modeType - 12) <= 2u)
					{
						return null;
					}
					return DisableBehaviorDictionary[relatedCmd];
				}
				return null;
			}
		}
		return null;
	}
}
