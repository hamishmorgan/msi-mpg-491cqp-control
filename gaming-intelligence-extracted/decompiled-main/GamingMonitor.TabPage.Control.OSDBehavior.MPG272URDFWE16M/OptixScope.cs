using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M;

internal class OptixScope : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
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
			CommandType.PIPPBPOff,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: true)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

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
				case CommandType.ScreenSize:
				{
					string text = ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue);
					if (text.Equals("1:1") || text.Equals("24.5\"") || text.Equals("27\""))
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				}
				case CommandType.AdaptiveSync:
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.AdaptiveSync,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: true);
				case CommandType.ImageAntiBlur:
					if (profile.HDRStatus.CmdValue == 0)
					{
						profile.Gaming.ResponseTime.Enabled = true;
						if (profile.Gaming.AI_Vision.CmdValue == 0)
						{
							profile.Perfessional.HDCR.Enabled = true;
							profile.Image.Brightness.Enabled = true;
						}
						if (profile.RefreshRateHz.CmdValue >= 85)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.PIPPBPOff:
					if (profile.HDRStatus.CmdValue == 0)
					{
						profile.Image.ScreenSize.Enabled = true;
						profile.Gaming.ResponseTime.Enabled = true;
						profile.Global.HDMICEC.Enabled = true;
						if (profile.Global.AI_DualMode.CmdValue == 0)
						{
							profile.Gaming.DSC.Enabled = true;
						}
						profile.Global.AI_DualMode.Enabled = true;
						if (profile.Global.AI_DualMode.CmdValue == 0 && profile.Gaming.DSC.CmdValue == 0)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.PIPPBPOff,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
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
				if (item2.CmdType == relatedCmd)
				{
					if (DisableBehaviorDictionary.ContainsKey(relatedCmd))
					{
						return EnableBehaviorDictionary[relatedCmd];
					}
					return null;
				}
			}
		}
		return null;
	}
}
