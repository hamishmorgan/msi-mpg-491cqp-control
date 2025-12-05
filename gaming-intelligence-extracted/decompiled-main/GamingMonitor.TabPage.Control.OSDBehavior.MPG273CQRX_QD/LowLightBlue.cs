using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD;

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
					PageFactory.ModeType modeType = ConvertFactory.GetInstance().ConvertCmdValueToModeType(CmdValue, version);
					if (profile.HDRStatus.CmdValue == 0 && modeType != PageFactory.ModeType.HDR && modeType != PageFactory.ModeType.AdobeRGB && modeType != PageFactory.ModeType.DisplayP3 && modeType != PageFactory.ModeType.Calibration1 && modeType != PageFactory.ModeType.Calibration2 && modeType != PageFactory.ModeType.Calibration3)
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
