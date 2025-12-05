using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior;

internal class PIPPBP : IBehaviorChanged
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
			CommandType.ScreenSize,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ScreenSize,
				Enabled = false,
				CmdValue = 3
			}, _valueChanged: false)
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
		}
	};

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (CmdValue >= 1)
		{
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType != relatedCmd)
				{
					continue;
				}
				switch (model)
				{
				case MonitorFactory.ModelType.MAG322CQRV:
					switch (relatedCmd)
					{
					case CommandType.GameLatencyFree:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.GameLatencyFree,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					case CommandType.ResponseTime:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ResponseTime,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					case CommandType.ScreenSize:
						if (profile.Image.ScreenSize.CmdValue == 3)
						{
							profile.Image.ScreenSize.CmdValue = 0;
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					case CommandType.ImageAntiBlur:
						profile.Perfessional.HDCR.Enabled = true;
						if (profile.Perfessional.HDCR.CmdValue == 0)
						{
							profile.Image.Brightness.Enabled = true;
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: true);
					default:
						if (EnableBehaviorDictionary.ContainsKey(relatedCmd))
						{
							return EnableBehaviorDictionary[relatedCmd];
						}
						break;
					}
					break;
				case MonitorFactory.ModelType.MAG321CURV:
					switch (relatedCmd)
					{
					case CommandType.ResponseTime:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ResponseTime,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					case CommandType.ScreenSize:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = false,
							CmdValue = 3
						}, _valueChanged: false);
					case CommandType.GameLatencyFree:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.GameLatencyFree,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					default:
						if (EnableBehaviorDictionary.ContainsKey(relatedCmd))
						{
							return EnableBehaviorDictionary[relatedCmd];
						}
						return null;
					}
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
				if (version >= 17)
				{
					switch (model)
					{
					case MonitorFactory.ModelType.MAG322CQRV:
						switch (relatedCmd)
						{
						case CommandType.GameLatencyFree:
							if (profile.Perfessional.ImageAntiBlur.CmdValue == 1 || profile.Image.ScreenSize.CmdValue == 3)
							{
								return null;
							}
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.GameLatencyFree,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: false);
						case CommandType.ImageAntiBlur:
							if (profile.Image.ScreenSize.CmdValue == 3 || profile.RefreshRateHz.CmdValue < 75 || profile.FreeSyncStatus.CmdValue == 1 || profile.Perfessional.HDCR.CmdValue == 1)
							{
								return null;
							}
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: false);
						case CommandType.ScreenSize:
							if (profile.FreeSyncStatus.CmdValue == 0 && profile.Perfessional.ImageAntiBlur.CmdValue == 0)
							{
								return new BaseCmdRule(new BaseCmd
								{
									CmdType = CommandType.ScreenSize,
									Enabled = true,
									CmdValue = 0
								}, _valueChanged: false);
							}
							return null;
						case CommandType.ResponseTime:
							if (profile.Perfessional.ImageAntiBlur.CmdValue == 0)
							{
								return new BaseCmdRule(new BaseCmd
								{
									CmdType = CommandType.ResponseTime,
									Enabled = true,
									CmdValue = 0
								}, _valueChanged: false);
							}
							return null;
						}
						break;
					case MonitorFactory.ModelType.MAG321CURV:
						if (relatedCmd == CommandType.ScreenSize)
						{
							profile.Gaming.LatencyFree.Enabled = true;
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ScreenSize,
								Enabled = true,
								CmdValue = 3
							}, _valueChanged: false);
						}
						break;
					default:
						if (item2.CmdType == CommandType.ScreenSize && (profile.Perfessional.ImageAntiBlur.CmdValue == 1 || profile.FreeSyncStatus.CmdValue == 1))
						{
							return null;
						}
						if (item2.CmdType == CommandType.ResponseTime && (profile.Perfessional.HDCR.CmdValue == 1 || profile.Image.ScreenSize.CmdValue <= 1 || profile.RefreshRateHz.CmdValue < 75 || profile.Perfessional.ImageAntiBlur.CmdValue == 1 || profile.FreeSyncStatus.CmdValue == 1))
						{
							return null;
						}
						if (item2.CmdType == CommandType.ImageAntiBlur && (profile.Perfessional.HDCR.CmdValue == 1 || profile.Image.ScreenSize.CmdValue <= 1 || profile.RefreshRateHz.CmdValue < 75 || profile.FreeSyncStatus.CmdValue == 1))
						{
							return null;
						}
						break;
					}
				}
				else
				{
					if (item2.CmdType == CommandType.ScreenSize && (profile.Perfessional.ImageAntiBlur.CmdValue == 1 || profile.Gaming.AdaptiveSync.CmdValue == 1))
					{
						return null;
					}
					if (item2.CmdType == CommandType.ResponseTime && (profile.Perfessional.HDCR.CmdValue == 1 || profile.Image.ScreenSize.CmdValue <= 1 || profile.Gaming.FPSCounter.CmdValue == 0 || profile.Perfessional.ImageAntiBlur.CmdValue == 1 || profile.Gaming.AdaptiveSync.CmdValue == 1))
					{
						return null;
					}
					if (item2.CmdType == CommandType.ImageAntiBlur && (profile.Perfessional.HDCR.CmdValue == 1 || profile.Image.ScreenSize.CmdValue <= 1 || profile.Gaming.FPSCounter.CmdValue == 0 || profile.Gaming.AdaptiveSync.CmdValue == 1))
					{
						return null;
					}
				}
				if (item2.CmdType == CommandType.GameLatencyFree && (profile.Image.ScreenSize.CmdValue <= 1 || profile.Perfessional.ImageAntiBlur.CmdValue == 1))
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
