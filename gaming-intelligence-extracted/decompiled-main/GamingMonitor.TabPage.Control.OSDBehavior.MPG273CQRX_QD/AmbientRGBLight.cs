using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD;

internal class AmbientRGBLight : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		PageFactory.ModeType modeType = ConvertFactory.GetInstance().ConvertCmdValueToModeType(profile.CurMode.CmdValue, version);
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
				case CommandType.ColorTemperature:
					if (profile.HDRStatus.CmdValue == 0)
					{
						profile.Image.ColorAll.Enabled = false;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ColorTemperature,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.EyeCare:
					if (profile.HDRStatus.CmdValue == 0 && modeType != PageFactory.ModeType.HDR && modeType != PageFactory.ModeType.AdobeRGB && modeType != PageFactory.ModeType.DisplayP3 && modeType != PageFactory.ModeType.Calibration1 && modeType != PageFactory.ModeType.Calibration2 && modeType != PageFactory.ModeType.Calibration3)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.EyeCare,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.Contrast:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: false);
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
				if (item2.CmdType != relatedCmd)
				{
					continue;
				}
				switch (relatedCmd)
				{
				case CommandType.ColorTemperature:
					if (profile.HDRStatus.CmdValue == 0 && modeType != PageFactory.ModeType.HDR && modeType != PageFactory.ModeType.AdobeRGB && modeType != PageFactory.ModeType.DisplayP3 && modeType != PageFactory.ModeType.Calibration1 && modeType != PageFactory.ModeType.Calibration2 && modeType != PageFactory.ModeType.Calibration3)
					{
						profile.Image.ColorAll.Enabled = true;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ColorTemperature,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.Contrast:
					if (profile.HDRStatus.CmdValue == 0 && modeType != PageFactory.ModeType.HDR && modeType != PageFactory.ModeType.AdobeRGB && modeType != PageFactory.ModeType.DisplayP3 && modeType != PageFactory.ModeType.Calibration1 && modeType != PageFactory.ModeType.Calibration2 && modeType != PageFactory.ModeType.Calibration3)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				default:
					return null;
				}
			}
		}
		return null;
	}
}
