using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior;

internal class HDCR : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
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
		},
		{
			CommandType.Brightness,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Brightness,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: false)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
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
		},
		{
			CommandType.Brightness,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.Brightness,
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
				if (model == MonitorFactory.ModelType.MAG322CQRV)
				{
					if (relatedCmd == CommandType.ResponseTime)
					{
						return null;
					}
					if (EnableBehaviorDictionary.ContainsKey(relatedCmd))
					{
						return EnableBehaviorDictionary[relatedCmd];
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
						switch (relatedCmd)
						{
						case CommandType.ResponseTime:
							return null;
						case CommandType.ImageAntiBlur:
							if (profile.Image.ScreenSize.CmdValue == 3 || profile.PIPPBP.PIPPBPOff.CmdValue > 0 || profile.FreeSyncStatus.CmdValue == 1 || profile.RefreshRateHz.CmdValue < 75)
							{
								return null;
							}
							break;
						case CommandType.Brightness:
							if (profile.Perfessional.ImageAntiBlur.CmdValue == 1)
							{
								return null;
							}
							break;
						}
						break;
					case MonitorFactory.ModelType.MAG321CURV:
						if ((profile.FreeSyncStatus.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue >= 1 || profile.Image.ScreenSize.CmdValue <= 1) && item2.CmdType == CommandType.ResponseTime)
						{
							return null;
						}
						if (relatedCmd == CommandType.Brightness)
						{
							if (profile.HDRStatus.CmdValue == 0)
							{
								return new BaseCmdRule(new BaseCmd
								{
									CmdType = CommandType.Brightness,
									Enabled = true,
									CmdValue = 0
								}, _valueChanged: false);
							}
							return null;
						}
						break;
					default:
						if ((profile.FreeSyncStatus.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue >= 1 || profile.Image.ScreenSize.CmdValue <= 1 || profile.RefreshRateHz.CmdValue < 75) && (item2.CmdType == CommandType.ResponseTime || item2.CmdType == CommandType.ImageAntiBlur))
						{
							return null;
						}
						break;
					}
				}
				else if ((profile.Gaming.AdaptiveSync.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue >= 1 || profile.Image.ScreenSize.CmdValue <= 1 || profile.Gaming.FPSCounter.CmdValue == 0) && (item2.CmdType == CommandType.ResponseTime || item2.CmdType == CommandType.ImageAntiBlur))
				{
					return null;
				}
				if (model != MonitorFactory.ModelType.MAG321CURV && item2.CmdType == CommandType.Brightness && profile.Gaming.ResponseTime.CmdValue == 2)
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
