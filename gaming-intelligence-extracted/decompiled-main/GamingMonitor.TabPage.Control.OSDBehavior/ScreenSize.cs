using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior;

internal class ScreenSize : IBehaviorChanged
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

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (model == MonitorFactory.ModelType.MAG322CQRV)
		{
			if (CmdValue == 3)
			{
				foreach (BaseCmd item in profile.BuildAllCMD(model, version))
				{
					if (item.CmdType == relatedCmd)
					{
						return relatedCmd switch
						{
							CommandType.GameLatencyFree => new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.GameLatencyFree,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: false), 
							CommandType.ImageAntiBlur => new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: false), 
							_ => null, 
						};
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
					case CommandType.GameLatencyFree:
						if (profile.Perfessional.ImageAntiBlur.CmdValue == 0)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.GameLatencyFree,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: false);
						}
						return null;
					case CommandType.ImageAntiBlur:
						if (profile.FreeSyncStatus.CmdValue == 1 || profile.Perfessional.HDCR.CmdValue == 1 || profile.RefreshRateHz.CmdValue < 75 || profile.PIPPBP.PIPPBPOff.CmdValue >= 1)
						{
							return null;
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					default:
						return null;
					}
				}
			}
		}
		else if (CmdValue <= 1)
		{
			foreach (BaseCmd item3 in profile.BuildAllCMD(model, version))
			{
				if (item3.CmdType == relatedCmd)
				{
					if (relatedCmd == CommandType.GameLatencyFree)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.GameLatencyFree,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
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
			foreach (BaseCmd item4 in profile.BuildAllCMD(model, version))
			{
				if (item4.CmdType != relatedCmd)
				{
					continue;
				}
				if (version >= 17)
				{
					if (model == MonitorFactory.ModelType.MAG321CURV)
					{
						if (profile.PIPPBP.PIPPBPOff.CmdValue > 0)
						{
							return null;
						}
						if (DisableBehaviorDictionary.ContainsKey(relatedCmd))
						{
							return DisableBehaviorDictionary[relatedCmd];
						}
						return null;
					}
					if (item4.CmdType == CommandType.ResponseTime && (profile.Perfessional.HDCR.CmdValue == 1 || profile.RefreshRateHz.CmdValue < 75 || profile.Perfessional.ImageAntiBlur.CmdValue == 1 || profile.FreeSyncStatus.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0))
					{
						return null;
					}
					if (item4.CmdType == CommandType.ImageAntiBlur && (profile.Perfessional.HDCR.CmdValue == 1 || profile.RefreshRateHz.CmdValue < 75 || profile.FreeSyncStatus.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0))
					{
						return null;
					}
				}
				else
				{
					if (item4.CmdType == CommandType.ResponseTime && (profile.Perfessional.HDCR.CmdValue == 1 || profile.Gaming.FPSCounter.CmdValue == 0 || profile.Perfessional.ImageAntiBlur.CmdValue == 1 || profile.Gaming.AdaptiveSync.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0))
					{
						return null;
					}
					if (item4.CmdType == CommandType.ImageAntiBlur && (profile.Perfessional.HDCR.CmdValue == 1 || profile.Gaming.FPSCounter.CmdValue == 0 || profile.Gaming.AdaptiveSync.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0))
					{
						return null;
					}
				}
				if (item4.CmdType == CommandType.GameLatencyFree && (profile.PIPPBP.PIPPBPOff.CmdValue >= 1 || profile.Perfessional.ImageAntiBlur.CmdValue == 1))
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
