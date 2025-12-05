using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M;

internal class PanelResolutionType : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		string text = ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue);
		ScreenSizeItemConverter.ResolutionType resolutionType = ScreenSizeItemConverter.ResolutionType.Other;
		try
		{
			resolutionType = (ScreenSizeItemConverter.ResolutionType)CmdValue;
		}
		catch
		{
		}
		switch (resolutionType)
		{
		case ScreenSizeItemConverter.ResolutionType.R_3840X2160:
			profile.PanelResolutionType.Enabled = false;
			foreach (BaseCmd item in profile.BuildAllCMD(model, version))
			{
				if (item.CmdType == relatedCmd)
				{
					if (relatedCmd != CommandType.ScreenSize)
					{
						return null;
					}
					if (text.Equals("1:1"))
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
				}
			}
			break;
		case ScreenSizeItemConverter.ResolutionType.R_1920X1080:
			if (profile.PIPPBP.PIPPBPOff.CmdValue == 0)
			{
				profile.PanelResolutionType.Enabled = true;
			}
			foreach (BaseCmd item2 in profile.BuildAllCMD(model, version))
			{
				if (item2.CmdType == relatedCmd)
				{
					if (relatedCmd != CommandType.ScreenSize)
					{
						return null;
					}
					if (text.Equals("24.5\"") && profile.RefreshRateHz.CmdValue == 320)
					{
						return new BaseCmdRule(new BaseCmd
						{
							CmdType = CommandType.ScreenSize,
							Enabled = true,
							CmdValue = 0
						}, _valueChanged: true);
					}
				}
			}
			break;
		default:
			if (profile.PIPPBP.PIPPBPOff.CmdValue == 0)
			{
				profile.PanelResolutionType.Enabled = true;
			}
			break;
		}
		return null;
	}
}
