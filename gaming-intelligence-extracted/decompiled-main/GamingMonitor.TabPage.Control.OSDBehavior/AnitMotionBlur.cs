using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior;

internal class AnitMotionBlur : IBehaviorChanged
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
				Enabled = true,
				CmdValue = 2
			}, _valueChanged: true)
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
			CommandType.ScreenSize,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ScreenSize,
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
			}, _valueChanged: true)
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
					switch (relatedCmd)
					{
					case CommandType.ResponseTime:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ResponseTime,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					case CommandType.Brightness:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Brightness,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					case CommandType.GameLatencyFree:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.GameLatencyFree,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					case CommandType.ScreenSize:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = false,
							CmdValue = 0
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
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ResponseTime,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: false);
						case CommandType.Brightness:
							if (profile.Perfessional.HDCR.CmdValue == 1)
							{
								return null;
							}
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.Brightness,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: false);
						case CommandType.ScreenSize:
							if (profile.FreeSyncStatus.CmdValue == 0)
							{
								return new BaseCmdRule(new BaseCmd
								{
									CmdType = CommandType.ScreenSize,
									Enabled = true,
									CmdValue = 0
								}, _valueChanged: false);
							}
							return null;
						}
						break;
					case MonitorFactory.ModelType.MAG321CURV:
						if (item2.CmdType == CommandType.ResponseTime && (profile.Perfessional.HDCR.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0 || profile.FreeSyncStatus.CmdValue == 1))
						{
							return null;
						}
						break;
					default:
						if (item2.CmdType == CommandType.ResponseTime && (profile.Perfessional.HDCR.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0 || profile.RefreshRateHz.CmdValue < 75 || profile.FreeSyncStatus.CmdValue == 1))
						{
							return null;
						}
						break;
					}
					if (item2.CmdType == CommandType.ScreenSize && (profile.FreeSyncStatus.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0))
					{
						return null;
					}
				}
				else
				{
					if (item2.CmdType == CommandType.ScreenSize && (profile.Gaming.AdaptiveSync.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0))
					{
						return null;
					}
					if (item2.CmdType == CommandType.ResponseTime && (profile.Perfessional.HDCR.CmdValue == 1 || profile.PIPPBP.PIPPBPOff.CmdValue > 0 || profile.Gaming.FPSCounter.CmdValue == 0 || profile.Gaming.AdaptiveSync.CmdValue == 1))
					{
						return null;
					}
				}
				if (item2.CmdType == CommandType.GameLatencyFree && profile.PIPPBP.PIPPBPOff.CmdValue >= 1)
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
