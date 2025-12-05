using System.Collections.Generic;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.AIMenu.GrayOutItem.Model;

internal class MPG321UR_QD : IGrayOutItem
{
	public List<BaseCmd> GetGrayOutItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType, int value)
	{
		return cmdType switch
		{
			CommandType.ResponseTime => ResponseTimeGrayOutItem(model, uartVersion), 
			CommandType.Brightness => BrightnessGrayOutItem(model, uartVersion), 
			CommandType.ScreenSize => ScreenSizeGrayOutItem(model, uartVersion, value), 
			CommandType.ColorTemperature => ColorTemperautreGrayOutItem(model, uartVersion), 
			CommandType.HDMI2_1 => HDMI21GrayOutItem(model, uartVersion, value), 
			_ => null, 
		};
	}

	public bool hasGrayItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType)
	{
		switch (cmdType)
		{
		case CommandType.ResponseTime:
		case CommandType.ScreenSize:
		case CommandType.Brightness:
		case CommandType.ColorTemperature:
		case CommandType.HDMI2_1:
			return true;
		default:
			return false;
		}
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

	private List<BaseCmd> BrightnessGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.AutoBrightnessControl,
				CmdValue = 0
			}
		};
	}

	private List<BaseCmd> ScreenSizeGrayOutItem(MonitorFactory.ModelType model, int uartVersion, int value)
	{
		if (uartVersion >= 66)
		{
			string text = ScreenSizeItemConverter.ValueConvertToItem(value);
			if (text == "1:1" || text == "16:10")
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
		if (value == 3)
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

	private List<BaseCmd> ColorTemperautreGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.AmbientRGBLight,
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
}
