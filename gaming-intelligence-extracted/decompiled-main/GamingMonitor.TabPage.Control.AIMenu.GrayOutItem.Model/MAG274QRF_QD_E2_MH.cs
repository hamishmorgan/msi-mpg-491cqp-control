using System.Collections.Generic;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.AIMenu.GrayOutItem.Model;

internal class MAG274QRF_QD_E2_MH : IGrayOutItem
{
	public List<BaseCmd> GetGrayOutItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType, int value)
	{
		return cmdType switch
		{
			CommandType.ResponseTime => ResponseTimeGrayOutItem(model, uartVersion), 
			CommandType.ScreenSize => ScreenSizeGrayOutItem(model, uartVersion, value), 
			CommandType.HDCR => HDCRGrayOutItem(model, uartVersion), 
			CommandType.Nightvision => NightVisionGrayOutItem(model, uartVersion), 
			CommandType.HDMI2_1 => HDMI21GrayOutItem(model, uartVersion, value), 
			CommandType.Brightness => BrightnessGrayOutItem(model, uartVersion), 
			_ => null, 
		};
	}

	public bool hasGrayItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType)
	{
		if (model == MonitorFactory.ModelType.MAG275CQRF_QD_E2 || model == MonitorFactory.ModelType.MAG325CQRF_QD_E2)
		{
			switch (cmdType)
			{
			case CommandType.ResponseTime:
			case CommandType.HDCR:
			case CommandType.ScreenSize:
			case CommandType.Brightness:
			case CommandType.Nightvision:
			case CommandType.HDMI2_1:
				return true;
			}
		}
		else
		{
			switch (cmdType)
			{
			case CommandType.ResponseTime:
			case CommandType.HDCR:
			case CommandType.ScreenSize:
			case CommandType.Brightness:
			case CommandType.Nightvision:
				return true;
			}
		}
		return false;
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
		case "16:10":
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
		default:
			return null;
		}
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
}
