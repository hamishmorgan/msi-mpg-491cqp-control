using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQRV;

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
				CmdValue = 0,
				Visible = false
			}, _valueChanged: false)
		},
		{
			CommandType.Color,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Color,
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
			CommandType.EyeCare,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.EyeCare,
				Enabled = true,
				CmdValue = 0,
				Visible = true
			}, _valueChanged: false)
		},
		{
			CommandType.Contrast,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Contrast,
				Enabled = true,
				CmdValue = 0,
				Visible = true
			}, _valueChanged: false)
		},
		{
			CommandType.ColorTemperature,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ColorTemperature,
				Enabled = true,
				CmdValue = 0,
				Visible = true
			}, _valueChanged: false)
		},
		{
			CommandType.Color,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Color,
				Enabled = true,
				CmdValue = 0,
				Visible = true
			}, _valueChanged: false)
		},
		{
			CommandType.PIPPBPOff,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		}
	};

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
				case CommandType.ImageAntiBlur:
					profile.Gaming.ResponseTime.Enabled = true;
					profile.Gaming.LatencyFree.Enabled = true;
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.ImageAntiBlur,
						Enabled = false,
						CmdValue = 0,
						Visible = false
					}, _valueChanged: false);
				case CommandType.PIPPBPOff:
					profile.Image.ScreenSize.Enabled = true;
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.PIPPBPOff,
						Enabled = false,
						CmdValue = 0,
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
					if (profile.Perfessional.ImageAntiBlur.CmdValue == 0 && profile.Perfessional.HDCR.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Brightness,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.HDCR:
					profile.Perfessional.HDCR.Visible = true;
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.HDCR,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: false);
				case CommandType.ImageAntiBlur:
					profile.Perfessional.ImageAntiBlur.Visible = true;
					if (profile.RefreshRateHz.CmdValue > 75 && profile.Image.ScreenSize.CmdValue != 4 && profile.Perfessional.HDCR.CmdValue == 0)
					{
						if (profile.Perfessional.ImageAntiBlur.CmdValue == 0)
						{
							profile.Gaming.ResponseTime.Enabled = true;
							profile.Perfessional.HDCR.Enabled = true;
							profile.Image.Brightness.Enabled = true;
							profile.Gaming.LatencyFree.Enabled = true;
						}
						else if (profile.Perfessional.ImageAntiBlur.CmdValue == 1)
						{
							profile.Gaming.ResponseTime.Enabled = false;
							profile.Perfessional.HDCR.Enabled = false;
							profile.Image.Brightness.Enabled = false;
							profile.Gaming.LatencyFree.CmdValue = 0;
							profile.Gaming.LatencyFree.Enabled = false;
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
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
