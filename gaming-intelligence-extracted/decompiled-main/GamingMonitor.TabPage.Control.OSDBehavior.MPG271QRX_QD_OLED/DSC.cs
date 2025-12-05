using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED;

internal class DSC : IBehaviorChanged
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
					switch (relatedCmd)
					{
					case CommandType.PIPPBPOff:
						if (profile.HDRStatus.CmdValue == 0)
						{
							profile.Global.HDMICEC.Enabled = true;
							profile.Image.DisplayHDR.Enabled = true;
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.PIPPBPOff,
								Enabled = false,
								CmdValue = 0
							}, _valueChanged: true);
						}
						break;
					case CommandType.ScreenSize:
					{
						string text = ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue);
						if (text.Equals("16:10"))
						{
							if (version >= 22)
							{
								profile.PanelResolutionType.Enabled = false;
							}
							if (text.Equals("16:10"))
							{
								profile.Global.HDMI2_1.Enabled = true;
							}
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ScreenSize,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: true);
						}
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: false);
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
					switch (relatedCmd)
					{
					case CommandType.PIPPBPOff:
						if (profile.HDRStatus.CmdValue == 0)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.PIPPBPOff,
								Enabled = true,
								CmdValue = 0
							}, _valueChanged: false);
						}
						break;
					case CommandType.ScreenSize:
						if (profile.PIPPBP.PIPPBPOff.CmdValue == 0)
						{
							return new BaseCmdRule(new BaseCmd
							{
								CmdType = CommandType.ScreenSize,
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
		}
		return null;
	}
}
