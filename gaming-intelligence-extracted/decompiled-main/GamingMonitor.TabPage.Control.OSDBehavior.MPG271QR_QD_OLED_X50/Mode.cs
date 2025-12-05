using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG271QR_QD_OLED_X50;

public class Mode : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		switch (ConvertFactory.GetInstance().ConvertUARTToMode((byte)CmdValue))
		{
		case PageFactory.ModeType.FPS:
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType == relatedCmd)
				{
					if (relatedCmd == CommandType.Saturation)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Saturation,
							Enabled = false,
							CmdValue = 70
						}, _valueChanged: true);
					}
					return null;
				}
			}
			break;
		case PageFactory.ModeType.BlackWhite:
			foreach (BaseCmd item2 in profile.BuildAllCMD(model, version))
			{
				if (item2.CmdType == relatedCmd)
				{
					switch (relatedCmd)
					{
					case CommandType.Saturation:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Saturation,
							Enabled = false,
							CmdValue = 70
						}, _valueChanged: true);
					case CommandType.SixAxisColorR:
						profile.Image.SixAxisColorR.Enabled = false;
						profile.Image.SixAxisColorG.Enabled = false;
						profile.Image.SixAxisColorB.Enabled = false;
						profile.Image.SixAxisColorC.Enabled = false;
						profile.Image.SixAxisColorM.Enabled = false;
						profile.Image.SixAxisColorY.Enabled = false;
						return null;
					default:
						return null;
					}
				}
			}
			break;
		case PageFactory.ModeType.HDR:
		case PageFactory.ModeType.AdobeRGB:
		case PageFactory.ModeType.DisplayP3:
			foreach (BaseCmd item3 in profile.BuildAllCMD(model, version))
			{
				if (item3.CmdType == relatedCmd)
				{
					switch (relatedCmd)
					{
					case CommandType.AILightSensor:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AILightSensor,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: true);
					case CommandType.AIBrightness:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AIBrightness,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: true);
					case CommandType.Contrast:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = false,
							CmdValue = 70
						}, _valueChanged: true);
					case CommandType.Saturation:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Saturation,
							Enabled = false,
							CmdValue = 70
						}, _valueChanged: false);
					case CommandType.SixAxisColorR:
						profile.Image.SixAxisColorR.Enabled = false;
						profile.Image.SixAxisColorG.Enabled = false;
						profile.Image.SixAxisColorB.Enabled = false;
						profile.Image.SixAxisColorC.Enabled = false;
						profile.Image.SixAxisColorM.Enabled = false;
						profile.Image.SixAxisColorY.Enabled = false;
						return null;
					case CommandType.ColorTemperature:
						profile.Image.ColorTemperatureCustomEnable = false;
						return null;
					default:
						return null;
					}
				}
			}
			break;
		default:
			foreach (BaseCmd item4 in profile.BuildAllCMD(model, version))
			{
				if (item4.CmdType == relatedCmd)
				{
					switch (relatedCmd)
					{
					case CommandType.AILightSensor:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AILightSensor,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					case CommandType.AIBrightness:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AIBrightness,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					case CommandType.Contrast:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Contrast,
							Enabled = true,
							CmdValue = 70
						}, _valueChanged: false);
					case CommandType.Saturation:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.Saturation,
							Enabled = true,
							CmdValue = 70
						}, _valueChanged: false);
					case CommandType.SixAxisColorR:
						profile.Image.SixAxisColorR.Enabled = true;
						profile.Image.SixAxisColorG.Enabled = true;
						profile.Image.SixAxisColorB.Enabled = true;
						profile.Image.SixAxisColorC.Enabled = true;
						profile.Image.SixAxisColorM.Enabled = true;
						profile.Image.SixAxisColorY.Enabled = true;
						return null;
					case CommandType.ColorTemperature:
						profile.Image.ColorTemperatureCustomEnable = true;
						return null;
					default:
						return null;
					}
				}
			}
			break;
		}
		return null;
	}
}
