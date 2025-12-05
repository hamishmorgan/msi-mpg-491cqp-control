using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED;

internal class PanelResolutionType : IBehaviorChanged
{
	private Dictionary<CommandType, BaseCmdRule> EnableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	private Dictionary<CommandType, BaseCmdRule> DisableBehaviorDictionary = new Dictionary<CommandType, BaseCmdRule>();

	public BaseCmdRule ChangeValue(int CmdValue, CommandType relatedCmd, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		string text = ScreenSizeItemConverter.ValueConvertToItem(profile.Image.ScreenSize.CmdValue);
		ScreenSizeItemConverter.ResolutionType resolutionType = ScreenSizeItemConverter.ResolutionType.R_3840X2160;
		if (model == MonitorFactory.ModelType.MPG271QRX_QD_OLED)
		{
			resolutionType = ScreenSizeItemConverter.ResolutionType.R_2560X1440;
		}
		if (CmdValue == (int)resolutionType)
		{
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
		}
		else if (profile.PIPPBP.PIPPBPOff.CmdValue == 0)
		{
			profile.PanelResolutionType.Enabled = true;
		}
		return null;
	}
}
