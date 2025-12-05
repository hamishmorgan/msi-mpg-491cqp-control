using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED;

internal class HDMI2_1 : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (version >= 21)
		{
			if (CmdValue > 0)
			{
				foreach (BaseCmd item in profile.BuildAllCMD(model, version))
				{
					if (item.CmdType != relatedCmd)
					{
						continue;
					}
					if (relatedCmd == CommandType.DSC)
					{
						if (profile.PIPPBP.PIPPBPOff.CmdValue == 0)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.DSC,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: false);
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
					if (relatedCmd == CommandType.DSC)
					{
						if (profile.Global.InputSource.CmdValue < 2 && profile.Global.InputSource.CmdValue >= 0)
						{
							if (profile.HDRStatus.CmdValue == 0)
							{
								profile.PIPPBP.PIPPBPOff.Enabled = true;
							}
							if (profile.PIPPBP.PIPPBPOff.CmdValue == 0)
							{
								profile.Image.ScreenSize.Enabled = true;
							}
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.DSC,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: true);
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
		}
		return null;
	}
}
