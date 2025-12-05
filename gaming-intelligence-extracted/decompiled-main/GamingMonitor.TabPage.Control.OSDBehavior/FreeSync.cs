using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior;

internal class FreeSync : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.PIPPBPOff,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: true)
		},
		{
			CommandType.ImageAntiBlur,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ImageAntiBlur,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: true)
		},
		{
			CommandType.ScreenSize,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ScreenSize,
				Enabled = false,
				CmdValue = 3
			}, _valueChanged: true)
		},
		{
			CommandType.ResponseTime,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ResponseTime,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: true)
		},
		{
			CommandType.FPSCounter,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.FPSCounter,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.RefreshRateHz,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.RefreshRateHz,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.PIPPBPOff,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.ImageAntiBlur,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ImageAntiBlur,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.ScreenSize,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ScreenSize,
				Enabled = true,
				CmdValue = 3
			}, _valueChanged: false)
		},
		{
			CommandType.ResponseTime,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ResponseTime,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.FPSCounter,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.FPSCounter,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.RefreshRateHz,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.RefreshRateHz,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		}
	};

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (CmdValue == 1)
		{
			profile.Gaming.AdaptiveSync.CmdValue = 1;
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType != relatedCmd)
				{
					continue;
				}
				if (model == MonitorFactory.ModelType.MAG322CQRV)
				{
					profile.Gaming.AdaptiveSync.Enabled = true;
					switch (relatedCmd)
					{
					case CommandType.ImageAntiBlur:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: true);
					case CommandType.ResponseTime:
						return null;
					case CommandType.ScreenSize:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = false,
							CmdValue = 3
						}, _valueChanged: false);
					default:
						if (EnableBehaviorDictionary.ContainsKey(relatedCmd))
						{
							return EnableBehaviorDictionary[relatedCmd];
						}
						break;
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
			if (version < 19 && profile.Global.InputSource.CmdValue == 2)
			{
				profile.Gaming.AdaptiveSync.CmdValue = 0;
			}
			foreach (BaseCmd item2 in profile.BuildAllCMD(model, version))
			{
				if (item2.CmdType != relatedCmd)
				{
					continue;
				}
				if (version >= 17)
				{
					switch (model)
					{
					case MonitorFactory.ModelType.MAG322CQRV:
						profile.Gaming.AdaptiveSync.Enabled = true;
						switch (relatedCmd)
						{
						case CommandType.ImageAntiBlur:
							if (profile.Image.ScreenSize.CmdValue == 3 || profile.Perfessional.HDCR.CmdValue == 1 || profile.RefreshRateHz.CmdValue < 75 || profile.PIPPBP.PIPPBPOff.CmdValue >= 1)
							{
								return null;
							}
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: false);
						case CommandType.ResponseTime:
							return null;
						}
						break;
					case MonitorFactory.ModelType.MAG321CURV:
						if (item2.CmdType == CommandType.ResponseTime && (profile.Perfessional.HDCR.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue >= 1 || profile.Image.ScreenSize.CmdValue <= 1))
						{
							return null;
						}
						break;
					default:
						if (item2.CmdType == CommandType.ResponseTime && (profile.Perfessional.HDCR.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue >= 1 || profile.Image.ScreenSize.CmdValue <= 1 || profile.RefreshRateHz.CmdValue < 75 || profile.Perfessional.ImageAntiBlur.CmdValue == 1))
						{
							return null;
						}
						break;
					}
					if (item2.CmdType == CommandType.ImageAntiBlur && (profile.Perfessional.HDCR.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue >= 1 || profile.Image.ScreenSize.CmdValue <= 1 || profile.RefreshRateHz.CmdValue < 75))
					{
						return null;
					}
				}
				else
				{
					if (item2.CmdType == CommandType.ResponseTime && (profile.Perfessional.HDCR.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue >= 1 || profile.Image.ScreenSize.CmdValue <= 1 || profile.Gaming.FPSCounter.CmdValue == 0 || profile.Perfessional.ImageAntiBlur.CmdValue == 1))
					{
						return null;
					}
					if (item2.CmdType == CommandType.ImageAntiBlur && (profile.Perfessional.HDCR.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue >= 1 || profile.Image.ScreenSize.CmdValue <= 1 || profile.Gaming.FPSCounter.CmdValue == 0))
					{
						return null;
					}
				}
				if (item2.CmdType == CommandType.ScreenSize && (profile.PIPPBP.PIPPBPOff.CmdValue >= 1 || profile.Perfessional.ImageAntiBlur.CmdValue == 1))
				{
					return null;
				}
				if (DisableBehaviorDictionary.ContainsKey(relatedCmd))
				{
					return DisableBehaviorDictionary[relatedCmd];
				}
				return null;
			}
		}
		return null;
	}
}
