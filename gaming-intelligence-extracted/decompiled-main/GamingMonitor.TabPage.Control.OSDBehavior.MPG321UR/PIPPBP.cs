using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR;

internal class PIPPBP : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>
	{
		{
			CommandType.ResponseTime,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.ResponseTime,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: false)
		},
		{
			CommandType.AdaptiveSync,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.AdaptiveSync,
				Enabled = true,
				CmdValue = 0
			}, _valueChanged: true)
		},
		{
			CommandType.HDMICEC,
			new BaseCmdRule(new BaseCmd
			{
				CmdType = CommandType.HDMICEC,
				Enabled = false,
				CmdValue = 0
			}, _valueChanged: true)
		}
	};

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule> { 
	{
		CommandType.HDMICEC,
		new BaseCmdRule(new BaseCmd
		{
			CmdType = CommandType.HDMICEC,
			Enabled = true,
			CmdValue = 0
		}, _valueChanged: false)
	} };

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		PageFactory.ModeType modeType = ConvertFactory.GetInstance().ConvertCmdValueToModeType(profile.CurMode.CmdValue, version);
		if (CmdValue > 0)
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
					if (version >= 66)
					{
						string text2 = ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue);
						switch (CmdValue)
						{
						case 2:
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ScreenSize,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: true);
						case 1:
							if (text2.Equals("1:1"))
							{
								return new BaseCmdRule(new BaseCmd
								{
									CmdType = CommandType.ScreenSize,
									Enabled = false,
									CmdValue = 0
								}, _valueChanged: true);
							}
							if (text2.Equals("16:10"))
							{
								profile.Global.HDMI2_1.Enabled = true;
								return new BaseCmdRule(new BaseCmd
								{
									CmdType = CommandType.ScreenSize,
									Enabled = false,
									CmdValue = 0
								}, _valueChanged: true);
							}
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ScreenSize,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: false);
						}
						break;
					}
					switch (CmdValue)
					{
					case 2:
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = false,
							CmdValue = 0
						}, _valueChanged: true);
					case 1:
						if (profile.Image.ScreenSize.CmdValue == 3)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ScreenSize,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: true);
						}
						if (profile.Image.ScreenSize.CmdValue < 3)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ScreenSize,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: false);
						}
						break;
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
				case CommandType.ResponseTime:
					if ((uint)(modeType - 12) <= 2u)
					{
						return null;
					}
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.ResponseTime,
						Enabled = false,
						CmdValue = 0
					}, _valueChanged: false);
				case CommandType.ImageAntiBlur:
					if (profile.HDRStatus.CmdValue != 0)
					{
						break;
					}
					if ((uint)(modeType - 12) <= 2u)
					{
						return null;
					}
					if (version >= 66)
					{
						string text = ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue);
						if (profile.RefreshRateHz.CmdValue >= 85 && profile.Gaming.AdaptiveSync.CmdValue == 0 && !text.Equals("1:1") && profile.Perfessional.HDCR.CmdValue == 0 && profile.Gaming.OptixScope.CmdValue == 0 && profile.Global.AutoBrightnessControl.CmdValue == 0)
						{
							profile.Gaming.ResponseTime.Enabled = true;
							profile.Perfessional.HDCR.Enabled = true;
							profile.Image.Brightness.Enabled = true;
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
						if (profile.Gaming.AdaptiveSync.CmdValue == 1 && !text.Equals("1:1") && profile.Perfessional.HDCR.CmdValue == 0 && profile.Gaming.OptixScope.CmdValue == 0 && profile.Global.AutoBrightnessControl.CmdValue == 0)
						{
							profile.Gaming.ResponseTime.Enabled = true;
							profile.Perfessional.HDCR.Enabled = true;
							profile.Image.Brightness.Enabled = true;
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
					}
					else
					{
						if (profile.RefreshRateHz.CmdValue >= 85 && profile.Gaming.AdaptiveSync.CmdValue == 0 && profile.Image.ScreenSize.CmdValue != 3 && profile.Perfessional.HDCR.CmdValue == 0 && profile.Gaming.OptixScope.CmdValue == 0 && profile.Global.AutoBrightnessControl.CmdValue == 0)
						{
							profile.Gaming.ResponseTime.Enabled = true;
							profile.Perfessional.HDCR.Enabled = true;
							profile.Image.Brightness.Enabled = true;
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
						if (profile.Gaming.AdaptiveSync.CmdValue == 1 && profile.Image.ScreenSize.CmdValue != 3 && profile.Perfessional.HDCR.CmdValue == 0 && profile.Gaming.OptixScope.CmdValue == 0 && profile.Global.AutoBrightnessControl.CmdValue == 0)
						{
							profile.Gaming.ResponseTime.Enabled = true;
							profile.Perfessional.HDCR.Enabled = true;
							profile.Image.Brightness.Enabled = true;
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ImageAntiBlur,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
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
					if (profile.HDRStatus.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.HDMI2_1,
							Enabled = false,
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
				case CommandType.ScreenSize:
					if (profile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.ResponseTime:
					if ((uint)(modeType - 12) <= 2u)
					{
						return null;
					}
					if (profile.Perfessional.ImageAntiBlur.CmdValue == 0)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ResponseTime,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
					}
					break;
				case CommandType.HDMI2_1:
					return new BaseCmdRule(new BaseCmd
					{
						CmdType = CommandType.HDMI2_1,
						Enabled = true,
						CmdValue = 0
					}, _valueChanged: false);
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
