using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior;

internal class ResponseTime : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.GameLatencyFree,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.GameLatencyFree,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: true)
		},
		{
			CommandType.ImageAntiBlur,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ImageAntiBlur,
				Enabled = true,
				CmdValue = 1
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
			CommandType.Brightness,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Brightness,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.HDCR,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.HDCR,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: true)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.GameLatencyFree,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.GameLatencyFree,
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
			}, _valueChanged: true)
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
			CommandType.Brightness,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Brightness,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.HDCR,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.HDCR,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		}
	};

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (CmdValue == 2)
		{
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType != relatedCmd)
				{
					continue;
				}
				switch (model)
				{
				case MonitorFactory.ModelType.MAG321CQR:
					if (item.CmdType == CommandType.ImageAntiBlur)
					{
						if (profile.RefreshRateHz.CmdValue < 75)
						{
							return null;
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 1
						}, _valueChanged: true);
					}
					if (EnableBehaviorDictionary.ContainsKey(relatedCmd))
					{
						return EnableBehaviorDictionary[relatedCmd];
					}
					return null;
				default:
					if (EnableBehaviorDictionary.ContainsKey(relatedCmd))
					{
						return EnableBehaviorDictionary[relatedCmd];
					}
					return null;
				case MonitorFactory.ModelType.MAG322CQRV:
					break;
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
				if (version >= 17)
				{
					if (item2.CmdType == CommandType.ScreenSize && (profile.FreeSyncStatus.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0))
					{
						return null;
					}
					switch (model)
					{
					case MonitorFactory.ModelType.MAG322CQRV:
						return null;
					case MonitorFactory.ModelType.MAG321CURV:
						if (profile.PIPPBP.PIPPBPOff.CmdValue > 0 || profile.Perfessional.HDCR.CmdValue == 1 || profile.FreeSyncStatus.CmdValue == 1)
						{
							return null;
						}
						break;
					case MonitorFactory.ModelType.MAG321CQR:
						if (item2.CmdType == CommandType.ImageAntiBlur)
						{
							if (profile.RefreshRateHz.CmdValue < 75)
							{
								return null;
							}
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
						break;
					default:
						if (item2.CmdType == CommandType.ImageAntiBlur && (profile.RefreshRateHz.CmdValue < 75 || profile.PIPPBP.PIPPBPOff.CmdValue > 0 || profile.Perfessional.HDCR.CmdValue == 1 || profile.FreeSyncStatus.CmdValue == 1))
						{
							return null;
						}
						break;
					}
				}
				else
				{
					if (item2.CmdType == CommandType.ScreenSize && (profile.Gaming.AdaptiveSync.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0))
					{
						return null;
					}
					if (item2.CmdType == CommandType.ImageAntiBlur && (profile.Gaming.FPSCounter.CmdValue == 0 || profile.PIPPBP.PIPPBPOff.CmdValue > 0 || profile.Perfessional.HDCR.CmdValue == 1 || profile.Gaming.AdaptiveSync.CmdValue == 1))
					{
						return null;
					}
				}
				if (item2.CmdType == CommandType.Brightness && (profile.Perfessional.HDCR.CmdValue == 1 || profile.Perfessional.ImageAntiBlur.CmdValue == 1))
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
