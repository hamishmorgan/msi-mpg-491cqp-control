using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M;

internal class RefreshRate : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (CmdValue >= 85)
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
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.ScreenSize:
				{
					string text = ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue);
					ScreenSizeItemConverter.ResolutionType resolutionType = ScreenSizeItemConverter.ResolutionType.Other;
					try
					{
						resolutionType = (ScreenSizeItemConverter.ResolutionType)profile.PanelResolutionType.CmdValue;
					}
					catch
					{
					}
					if (resolutionType == ScreenSizeItemConverter.ResolutionType.R_1920X1080 && text.Equals("24.5\"") && CmdValue == 320)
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
				if (relatedCmd == CommandType.ImageAntiBlur)
				{
					if (profile.Gaming.AdaptiveSync.CmdValue == 0)
					{
						profile.Gaming.ResponseTime.Enabled = true;
					}
					if (profile.HDRStatus.CmdValue == 1)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = false,
							CmdValue = 0,
							Visible = false
						}, _valueChanged: false);
					}
					if (profile.HDRStatus.CmdValue != 0)
					{
						continue;
					}
					if (profile.Gaming.AdaptiveSync.CmdValue == 0)
					{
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
					}
					if (profile.Gaming.AdaptiveSync.CmdValue == 1)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					continue;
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
