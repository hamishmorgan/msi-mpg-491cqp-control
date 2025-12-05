using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRX;

internal class PIPPBP : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.ResponseTime,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ResponseTime,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.AdaptiveSync,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AdaptiveSync,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: true)
		},
		{
			CommandType.HDMICEC,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.HDMICEC,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: false)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.HDMICEC,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.HDMICEC,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.KVM,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.KVM,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: false)
		}
	};

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (CmdValue > 0)
		{
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType != relatedCmd)
				{
					continue;
				}
				switch (relatedCmd)
				{
				case CommandType.ScreenSize:
					switch (CmdValue)
					{
					case 2:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: true);
					case 1:
						if (version >= 61)
						{
							string text = ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue);
							if (text == "1:1" || text == "16:10")
							{
								return new BaseCmdRule(new BaseCmd
								{
									CmdType = CommandType.ScreenSize,
									Enabled = false,
									CmdValue = 0
								}, _valueChanged: true);
							}
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ScreenSize,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: false);
						}
						if (profile.Image.ScreenSize.CmdValue == 3)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ScreenSize,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: true);
						}
						if (profile.Image.ScreenSize.CmdValue < 3)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ScreenSize,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: false);
						}
						break;
					}
					break;
				case CommandType.ImageAntiBlur:
					if (profile.HDRStatus.CmdValue == 0)
					{
						if (profile.RefreshRateHz.CmdValue >= 85 && profile.Gaming.AdaptiveSync.CmdValue == 0 && profile.Image.ScreenSize.CmdValue != 3 && profile.Perfessional.HDCR.CmdValue == 0 && profile.Gaming.OptixScope.CmdValue == 0)
						{
							profile.Gaming.ResponseTime.Enabled = true;
							profile.Perfessional.HDCR.Enabled = true;
							profile.Image.Brightness.Enabled = true;
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
						if (profile.Gaming.AdaptiveSync.CmdValue == 1 && profile.Image.ScreenSize.CmdValue != 3 && profile.Perfessional.HDCR.CmdValue == 0 && profile.Gaming.OptixScope.CmdValue == 0)
						{
							profile.Gaming.ResponseTime.Enabled = true;
							profile.Perfessional.HDCR.Enabled = true;
							profile.Image.Brightness.Enabled = true;
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
					}
					break;
				case CommandType.OptixScope:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.OptixScope,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.KVM:
					if (CmdValue == 2 && profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.KVM,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					if (CmdValue == 1 && profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.KVM,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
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
				case CommandType.ScreenSize:
					if (profile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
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
