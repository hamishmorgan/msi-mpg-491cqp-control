using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR;

internal class FreeSync : IBehaviorChanged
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
				case CommandType.ScreenSize:
					if (profile.Image.ScreenSize.CmdValue == 4)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.PIPPBPOff:
					if (profile.HDRStatus.CmdValue == 0)
					{
						profile.Image.ScreenSize.Enabled = true;
						profile.Global.DPOverClocking.Enabled = true;
						profile.Global.HDMICEC.Enabled = true;
						if (profile.Perfessional.ImageAntiBlur.CmdValue == 0)
						{
							profile.Gaming.ResponseTime.Enabled = true;
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.PIPPBPOff,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.ImageAntiBlur:
					if (profile.HDRStatus.CmdValue == 0)
					{
						profile.Perfessional.HDCR.Enabled = true;
					}
					profile.Gaming.ResponseTime.Enabled = true;
					if (profile.HDRStatus.CmdValue == 0 && profile.Perfessional.HDCR.CmdValue == 0)
					{
						profile.Image.Brightness.Enabled = true;
					}
					if (profile.RefreshRateHz.CmdValue >= 85 && profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.OptixScope:
					if (version <= 51 && profile.HDRStatus.CmdValue == 0)
					{
						if (profile.Perfessional.ImageAntiBlur.CmdValue == 0)
						{
							profile.Gaming.ResponseTime.Enabled = true;
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.OptixScope,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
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
						return DisableBehaviorDictionary[relatedCmd];
					}
					return null;
				}
			}
		}
		return null;
	}
}
