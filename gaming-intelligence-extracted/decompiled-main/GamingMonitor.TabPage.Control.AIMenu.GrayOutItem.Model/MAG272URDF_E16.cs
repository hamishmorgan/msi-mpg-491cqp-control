using System.Collections.Generic;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.AIMenu.GrayOutItem.Model;

internal class MAG272URDF_E16 : IGrayOutItem
{
	public List<BaseCmd> GetGrayOutItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType, int value)
	{
		return cmdType switch
		{
			CommandType.ResponseTime => ResponseTimeGrayOutItem(model, uartVersion), 
			CommandType.ScreenSize => ScreenSizeGrayOutItem(model, uartVersion, value), 
			CommandType.HDCR => HDCRGrayOutItem(model, uartVersion), 
			CommandType.Nightvision => NightVisionGrayOutItem(model, uartVersion), 
			CommandType.Brightness => BrightnessGrayOutItem(model, uartVersion), 
			CommandType.DSC => DSCGrayOutItem(model, uartVersion), 
			CommandType.AIDualMode => AIDualModeGrayOutItem(model, uartVersion), 
			CommandType.PIPPBPOff => PIPPBPGrayOutItem(model, uartVersion), 
			_ => null, 
		};
	}

	public bool hasGrayItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType)
	{
		switch (cmdType)
		{
		case CommandType.ResponseTime:
		case CommandType.HDCR:
		case CommandType.ScreenSize:
		case CommandType.Brightness:
		case CommandType.PIPPBPOff:
		case CommandType.Nightvision:
		case CommandType.DSC:
		case CommandType.AIDualMode:
			return true;
		default:
			return false;
		}
	}

	private List<BaseCmd> BrightnessGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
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

	private List<BaseCmd> ResponseTimeGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.ImageAntiBlur,
				CmdValue = 0
			},
			new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				CmdValue = 0
			}
		};
	}

	private List<BaseCmd> HDCRGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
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
					CmdType = CommandType.AIDualMode,
					CmdValue = 0
				},
				new BaseCmd
				{
					CmdType = CommandType.DSC,
					CmdValue = 0
				},
				new BaseCmd
				{
					CmdType = CommandType.PIPPBPOff,
					CmdValue = 0
				}
			};
		default:
			return null;
		}
	}

	private List<BaseCmd> PIPPBPGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.AIDualMode,
				CmdValue = 0
			},
			new BaseCmd
			{
				CmdType = CommandType.DSC,
				CmdValue = 0
			}
		};
	}

	private List<BaseCmd> DSCGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.AIDualMode,
				CmdValue = 0
			},
			new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				CmdValue = 0
			}
		};
	}

	private List<BaseCmd> AIDualModeGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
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
}
