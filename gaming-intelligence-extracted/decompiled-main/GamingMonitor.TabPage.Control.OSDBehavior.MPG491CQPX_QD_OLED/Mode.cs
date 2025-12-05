using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQPX_QD_OLED;

internal class Mode : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		PageFactory.ModeType modeType = ConvertFactory.GetInstance().ConvertCmdValueToModeType(CmdValue, version);
		if ((uint)(modeType - 8) <= 2u)
		{
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType != relatedCmd)
				{
					continue;
				}
				switch (relatedCmd)
				{
				case CommandType.Contrast:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = false,
							CmdValue = 70
						}, _valueChanged: true);
					}
					break;
				case CommandType.EyeCare:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.EyeCare,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.ColorTemperature:
					if (profile.HDRStatus.CmdValue == 0)
					{
						profile.Image.ColorAll.Enabled = false;
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ColorTemperature,
							Enabled = false,
							CmdValue = 1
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
				if (item2.CmdType != relatedCmd)
				{
					continue;
				}
				switch (relatedCmd)
				{
				case CommandType.Contrast:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = true,
							CmdValue = 70
						}, _valueChanged: false);
					}
					break;
				case CommandType.EyeCare:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.EyeCare,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.ColorTemperature:
					if (profile.HDRStatus.CmdValue == 0)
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
