using System.Collections.Generic;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.AIMenu.GrayOutItem.Model;

internal class MPG321URXW_QD_OLED : IGrayOutItem
{
	public List<BaseCmd> GetGrayOutItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType, int value)
	{
		return cmdType switch
		{
			CommandType.PIPPBPOff => PIPPBPGrayOutItem(model, uartVersion), 
			CommandType.DisplayHDR => DisplayHDRGrayOutItem(model, uartVersion), 
			CommandType.ScreenSize => ScreenSizeGrayOutItem(model, uartVersion, value), 
			CommandType.DSC => DSCRGrayOutItem(model, uartVersion), 
			CommandType.Nightvision => NightVisionGrayOutItem(model, uartVersion), 
			CommandType.HDMI2_1 => HDMI21GrayOutItem(model, uartVersion, value), 
			_ => null, 
		};
	}

	public bool hasGrayItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
			switch (cmdType)
			{
			case CommandType.ScreenSize:
			case CommandType.PIPPBPOff:
			case CommandType.Nightvision:
			case CommandType.DisplayHDR:
				return true;
			}
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			switch (cmdType)
			{
			case CommandType.ScreenSize:
			case CommandType.PIPPBPOff:
			case CommandType.Nightvision:
			case CommandType.HDMI2_1:
			case CommandType.DisplayHDR:
			case CommandType.DSC:
				return true;
			}
			break;
		default:
			switch (cmdType)
			{
			case CommandType.ScreenSize:
			case CommandType.PIPPBPOff:
			case CommandType.Nightvision:
			case CommandType.DisplayHDR:
			case CommandType.DSC:
				return true;
			}
			break;
		}
		return false;
	}

	private List<BaseCmd> PIPPBPGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.DSC,
				CmdValue = 0
			}
		};
	}

	private List<BaseCmd> DisplayHDRGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				CmdValue = 0
			}
		};
	}

	private List<BaseCmd> DSCRGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				CmdValue = 0
			}
		};
	}

	private List<BaseCmd> HDMI21GrayOutItem(MonitorFactory.ModelType model, int uartVersion, int screensizeValue)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				CmdValue = 0
			},
			new BaseCmd
			{
				CmdType = CommandType.ScreenSize,
				CmdValue = screensizeValue
			}
		};
	}

	private List<BaseCmd> NightVisionGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.AI_Vision,
				CmdValue = 0
			}
		};
	}

	private List<BaseCmd> ScreenSizeGrayOutItem(MonitorFactory.ModelType model, int uartVersion, int value)
	{
		if (model == MonitorFactory.ModelType.MAG341CQP_QD_OLED)
		{
			if (value == 4)
			{
				return new List<BaseCmd>
				{
					new BaseCmd
					{
						CmdType = CommandType.PIPPBPOff,
						CmdValue = 0
					}
				};
			}
			return null;
		}
		switch (ScreenSizeItemConverter.ValueConvertToItem(value))
		{
		case "1:1":
		case "24.5\"":
		case "27\"":
			return new List<BaseCmd>
			{
				new BaseCmd
				{
					CmdType = CommandType.PIPPBPOff,
					CmdValue = 0
				}
			};
		case "16:10":
			return new List<BaseCmd>
			{
				new BaseCmd
				{
					CmdType = CommandType.PIPPBPOff,
					CmdValue = 0
				},
				new BaseCmd
				{
					CmdType = CommandType.DSC,
					CmdValue = 0
				}
			};
		default:
			return null;
		}
	}
}
