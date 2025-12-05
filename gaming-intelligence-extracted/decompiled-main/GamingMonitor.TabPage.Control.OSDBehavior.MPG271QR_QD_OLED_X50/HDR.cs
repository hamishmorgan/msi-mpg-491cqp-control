using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG271QR_QD_OLED_X50;

public class HDR : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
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
			CommandType.PIPSwitch,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.PIPSwitch,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.PBPSwitch,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.PBPSwitch,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.AILightSensor,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AILightSensor,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.AIBrightness,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AIBrightness,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.AICareSensorAdaptiveDim,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AICareSensorAdaptiveDim,
				Enabled = false,
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.AI_Vision,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AI_Vision,
				Enabled = true,
				CmdValue = 0,
				Visible = true
			}, _valueChanged: false)
		},
		{
			CommandType.OptixScope,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.OptixScope,
				Enabled = true,
				CmdValue = 0,
				Visible = true
			}, _valueChanged: false)
		},
		{
			CommandType.AICareSensorAdaptiveDim,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AICareSensorAdaptiveDim,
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
				case CommandType.EyeCare:
					profile.Perfessional.EyeCare.Visible = true;
					if (profile.Gaming.AILightSensor.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.EyeCare,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					if (profile.Gaming.AILightSensor.CmdValue == 1)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.EyeCare,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.Brightness:
					profile.Image.Brightness.Visible = true;
					if (profile.Gaming.AIBrightness.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Brightness,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					if (profile.Gaming.AIBrightness.CmdValue == 1)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Brightness,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.Contrast:
					if ((uint)(modeType - 8) <= 2u)
					{
						profile.Image.Contrast.Visible = true;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = false,
							CmdValue = 70
						}, _valueChanged: false);
					}
					if (profile.Gaming.AILightSensor.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = true,
							CmdValue = 70,
							Visible = true
						}, _valueChanged: false);
					}
					if (profile.Gaming.AILightSensor.CmdValue == 1)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = false,
							CmdValue = 70,
							Visible = true
						}, _valueChanged: false);
					}
					break;
				case CommandType.ColorTemperature:
					if ((uint)(modeType - 8) <= 2u)
					{
						profile.Image.ColorTemperauter.Visible = true;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ColorTemperature,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					profile.Image.ColorTemperauter.Visible = true;
					if (profile.Gaming.AILightSensor.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ColorTemperature,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					if (profile.Gaming.AILightSensor.CmdValue == 1)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ColorTemperature,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.PIPSwitch:
					profile.PIPPBP.PIPSwitch.Visible = true;
					if (profile.Gaming.DSC.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.PIPSwitch,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					if (profile.Gaming.DSC.CmdValue == 1)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.PIPSwitch,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.PBPSwitch:
					profile.PIPPBP.PBPSwitch.Visible = true;
					if (profile.Gaming.DSC.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.PBPSwitch,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					if (profile.Gaming.DSC.CmdValue == 1)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.PBPSwitch,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.AILightSensor:
					if ((uint)(modeType - 8) <= 2u)
					{
						profile.Gaming.AILightSensor.Visible = true;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AILightSensor,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.AILightSensor,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: false);
				case CommandType.AIBrightness:
					if ((uint)(modeType - 8) <= 2u)
					{
						profile.Gaming.AIBrightness.Visible = true;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AIBrightness,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					profile.Gaming.AIBrightness.Visible = true;
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.AIBrightness,
						Enabled = true,
						CmdValue = 0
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
