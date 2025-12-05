using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior;

internal class RefreshRate : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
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
			CommandType.ResponseTime,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ResponseTime,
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
				Enabled = false,
				CmdValue = 0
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
		}
	};

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (CmdValue > 75)
		{
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType != relatedCmd)
				{
					continue;
				}
				if (model == MonitorFactory.ModelType.MAG322CQRV)
				{
					if (relatedCmd == CommandType.ImageAntiBlur)
					{
						if (profile.FreeSyncStatus.CmdValue == 1 || profile.Perfessional.HDCR.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0 || profile.Image.ScreenSize.CmdValue == 3)
						{
							return null;
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					continue;
				}
				if (version >= 17)
				{
					if (item.CmdType == CommandType.ImageAntiBlur && (profile.FreeSyncStatus.CmdValue == 1 || profile.Perfessional.HDCR.CmdValue == 1 || profile.Image.ScreenSize.CmdValue <= 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0))
					{
						return null;
					}
					if (item.CmdType == CommandType.ResponseTime)
					{
						if (model == MonitorFactory.ModelType.MAG321CQR)
						{
							return null;
						}
						if (profile.FreeSyncStatus.CmdValue == 1 || profile.Perfessional.HDCR.CmdValue == 1 || profile.Image.ScreenSize.CmdValue <= 1 || profile.Perfessional.ImageAntiBlur.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0)
						{
							return null;
						}
					}
				}
				else
				{
					if (item.CmdType == CommandType.ImageAntiBlur && (profile.Gaming.AdaptiveSync.CmdValue == 1 || profile.Perfessional.HDCR.CmdValue == 1 || profile.Image.ScreenSize.CmdValue <= 1))
					{
						return null;
					}
					if (item.CmdType == CommandType.ResponseTime && (profile.Gaming.AdaptiveSync.CmdValue == 1 || profile.Perfessional.HDCR.CmdValue == 1 || profile.Image.ScreenSize.CmdValue <= 1 || profile.Perfessional.ImageAntiBlur.CmdValue == 1))
					{
						return null;
					}
				}
				if (item.CmdType == CommandType.PIPPBPOff)
				{
					return null;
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
				switch (model)
				{
				case MonitorFactory.ModelType.MAG322CQRV:
					if (relatedCmd == CommandType.ImageAntiBlur)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case MonitorFactory.ModelType.MAG321CQR:
					if (item2.CmdType == CommandType.PIPPBPOff)
					{
						return null;
					}
					if (item2.CmdType == CommandType.ResponseTime)
					{
						return null;
					}
					if (DisableBehaviorDictionary.ContainsKey(relatedCmd))
					{
						return DisableBehaviorDictionary[relatedCmd];
					}
					return null;
				default:
					if (item2.CmdType == CommandType.PIPPBPOff)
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
		}
		return null;
	}
}
