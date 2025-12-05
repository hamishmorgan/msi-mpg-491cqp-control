using System.Collections.Generic;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.AIMenu.GrayOutItem.Model;

internal class MEG342C_QD_OLED : IGrayOutItem
{
	public List<BaseCmd> GetGrayOutItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType, int value)
	{
		return cmdType switch
		{
			CommandType.Brightness => BrightnessGrayOutItem(model, uartVersion), 
			CommandType.ScreenSize => ScreenSizeGrayOutItem(model, uartVersion, value), 
			CommandType.ColorTemperature => ColorTemperautreGrayOutItem(model, uartVersion), 
			CommandType.Nightvision => NightVisionGrayOutItem(model, uartVersion), 
			_ => null, 
		};
	}

	public bool hasGrayItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType)
	{
		if (model == MonitorFactory.ModelType.MPG491CQP_QD_OLED)
		{
			if (cmdType == CommandType.ScreenSize || cmdType == CommandType.Nightvision)
			{
				return true;
			}
		}
		else if (cmdType == CommandType.ScreenSize || cmdType == CommandType.Brightness || cmdType == CommandType.ColorTemperature)
		{
			return true;
		}
		return false;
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
		if (model == MonitorFactory.ModelType.MPG491CQP_QD_OLED)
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
		if (uartVersion >= 59)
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
			default:
				return null;
			}
		}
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
}
