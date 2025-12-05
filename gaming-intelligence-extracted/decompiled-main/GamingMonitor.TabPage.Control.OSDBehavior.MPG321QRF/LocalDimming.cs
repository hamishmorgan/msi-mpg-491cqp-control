using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF;

internal class LocalDimming : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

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
				case CommandType.ImageAntiBlur:
					if (profile.HDRStatus.CmdValue == 0)
					{
						if (profile.Gaming.AdaptiveSync.CmdValue == 0 && profile.RefreshRateHz.CmdValue >= 85)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
						if (profile.Gaming.AdaptiveSync.CmdValue == 1)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
					}
					break;
				case CommandType.HDCR:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.HDCR,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.AutoBrightnessControl:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AutoBrightnessControl,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				default:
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
					return null;
				}
			}
		}
		return null;
	}
}
