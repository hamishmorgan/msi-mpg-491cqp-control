using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED;

internal class LowLightBlue : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		if (CmdValue == 1)
		{
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType == relatedCmd)
				{
					if (relatedCmd != CommandType.AmbientRGBLight)
					{
						return null;
					}
					if (profile.HDRStatus.CmdValue == 0)
					{
						profile.Image.ColorTemperauter.Enabled = true;
						profile.Image.Contrast.Enabled = true;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AmbientRGBLight,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
				}
			}
		}
		return null;
	}
}
