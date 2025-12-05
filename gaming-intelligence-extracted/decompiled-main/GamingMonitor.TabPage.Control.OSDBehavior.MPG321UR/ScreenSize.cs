using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR;

internal class ScreenSize : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule> { 
	{
		CommandType.AdaptiveSync,
		new BaseCmdRule(new BaseCmd
		{
			CmdType = CommandType.AdaptiveSync,
			Enabled = true,
			CmdValue = 0
		}, _valueChanged: true)
	} };

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		PageFactory.ModeType modeType = ConvertFactory.GetInstance().ConvertCmdValueToModeType(profile.CurMode.CmdValue, version);
		if (version >= 66)
		{
			string text = ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue);
			if (text.Equals("1:1"))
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
						if (profile.HDRStatus.CmdValue != 0)
						{
							break;
						}
						if ((uint)(modeType - 12) <= 2u)
						{
							return null;
						}
						if (profile.RefreshRateHz.CmdValue >= 85 && profile.Gaming.AdaptiveSync.CmdValue == 0 && profile.PIPPBP.PIPPBPOff.CmdValue == 0 && profile.Gaming.OptixScope.CmdValue == 0)
						{
							profile.Gaming.ResponseTime.Enabled = true;
							profile.Perfessional.HDCR.Enabled = true;
							if (profile.Perfessional.HDCR.CmdValue == 0 && profile.Global.AutoBrightnessControl.CmdValue == 0)
							{
								profile.Image.Brightness.Enabled = true;
							}
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
						if (profile.Gaming.AdaptiveSync.CmdValue == 1 && profile.PIPPBP.PIPPBPOff.CmdValue == 0 && profile.Gaming.OptixScope.CmdValue == 0)
						{
							profile.Gaming.ResponseTime.Enabled = true;
							profile.Perfessional.HDCR.Enabled = true;
							if (profile.Perfessional.HDCR.CmdValue == 0 && profile.Global.AutoBrightnessControl.CmdValue == 0)
							{
								profile.Image.Brightness.Enabled = true;
							}
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
						break;
					case CommandType.AdaptiveSync:
						if ((uint)(modeType - 12) <= 2u)
						{
							return null;
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.AdaptiveSync,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					case CommandType.PIPPBPOff:
						if (profile.HDRStatus.CmdValue == 0)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.PIPPBPOff,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
						break;
					case CommandType.OptixScope:
						if (profile.HDRStatus.CmdValue == 0)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.OptixScope,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
						break;
					case CommandType.HDMI2_1:
						if (profile.PIPPBP.PIPPBPOff.CmdValue == 0)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.HDMI2_1,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: false);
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
			else if (text.Equals("16:10"))
			{
				foreach (BaseCmd item2 in profile.BuildAllCMD(model, version))
				{
					if (item2.CmdType == relatedCmd)
					{
						if (relatedCmd == CommandType.HDMI2_1)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.HDMI2_1,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: false);
						}
						return null;
					}
				}
			}
			else
			{
				foreach (BaseCmd item3 in profile.BuildAllCMD(model, version))
				{
					if (item3.CmdType != relatedCmd)
					{
						continue;
					}
					if (relatedCmd == CommandType.HDMI2_1)
					{
						if (profile.PIPPBP.PIPPBPOff.CmdValue == 0)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.HDMI2_1,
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
		}
		else if (CmdValue == 3)
		{
			foreach (BaseCmd item4 in profile.BuildAllCMD(model, version))
			{
				if (item4.CmdType != relatedCmd)
				{
					continue;
				}
				switch (relatedCmd)
				{
				case CommandType.ImageAntiBlur:
					if (profile.HDRStatus.CmdValue != 0)
					{
						break;
					}
					if ((uint)(modeType - 12) <= 2u)
					{
						return null;
					}
					if (profile.RefreshRateHz.CmdValue >= 85 && profile.Gaming.AdaptiveSync.CmdValue == 0 && profile.PIPPBP.PIPPBPOff.CmdValue == 0 && profile.Gaming.OptixScope.CmdValue == 0)
					{
						profile.Gaming.ResponseTime.Enabled = true;
						profile.Perfessional.HDCR.Enabled = true;
						if (profile.Perfessional.HDCR.CmdValue == 0 && profile.Global.AutoBrightnessControl.CmdValue == 0)
						{
							profile.Image.Brightness.Enabled = true;
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					if (profile.Gaming.AdaptiveSync.CmdValue == 1 && profile.PIPPBP.PIPPBPOff.CmdValue == 0 && profile.Gaming.OptixScope.CmdValue == 0)
					{
						profile.Gaming.ResponseTime.Enabled = true;
						profile.Perfessional.HDCR.Enabled = true;
						if (profile.Perfessional.HDCR.CmdValue == 0 && profile.Global.AutoBrightnessControl.CmdValue == 0)
						{
							profile.Image.Brightness.Enabled = true;
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ImageAntiBlur,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.AdaptiveSync:
					if ((uint)(modeType - 12) <= 2u)
					{
						return null;
					}
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.AdaptiveSync,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: true);
				case CommandType.PIPPBPOff:
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.PIPPBPOff,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
					break;
				case CommandType.OptixScope:
					if (profile.HDRStatus.CmdValue == 0)
					{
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
			foreach (BaseCmd item5 in profile.BuildAllCMD(model, version))
			{
				if (item5.CmdType == relatedCmd)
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
