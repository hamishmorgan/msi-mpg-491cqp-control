using System.Collections.Generic;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.AIMenu.GrayOutItem.Model;

internal class BaseItem : IGrayOutItem
{
	public List<BaseCmd> GetGrayOutItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType, int value)
	{
		return cmdType switch
		{
			CommandType.PIPPBPOff => PIPPBPGrayOutItem(model, uartVersion), 
			CommandType.ImageAntiBlur => ImageAntiBlurGrayOutItem(model, uartVersion), 
			CommandType.ResponseTime => ResponseTimeGrayOutItem(model, uartVersion), 
			CommandType.GameLatencyFree => GameLatencyFreeGrayOutItem(model, uartVersion), 
			CommandType.ScreenSize => ScreenSizeGrayOutItem(model, uartVersion), 
			_ => null, 
		};
	}

	public bool hasGrayItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType)
	{
		switch (cmdType)
		{
		case CommandType.ResponseTime:
		case CommandType.GameLatencyFree:
		case CommandType.ScreenSize:
		case CommandType.ImageAntiBlur:
		case CommandType.Brightness:
		case CommandType.PIPPBPOff:
			return true;
		default:
			return false;
		}
	}

	private List<BaseCmd> PIPPBPGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.AdaptiveSync,
				CmdValue = 0
			}
		};
	}

	private List<BaseCmd> ImageAntiBlurGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.AdaptiveSync,
				CmdValue = 0
			},
			new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				CmdValue = 0
			}
		};
	}

	private List<BaseCmd> ScreenSizeGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.AdaptiveSync,
				CmdValue = 0
			},
			new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				CmdValue = 0
			},
			new BaseCmd
			{
				CmdType = CommandType.ImageAntiBlur,
				CmdValue = 0
			}
		};
	}

	private List<BaseCmd> GameLatencyFreeGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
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
				CmdType = CommandType.ImageAntiBlur,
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
				CmdType = CommandType.AdaptiveSync,
				CmdValue = 0
			},
			new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				CmdValue = 0
			},
			new BaseCmd
			{
				CmdType = CommandType.ImageAntiBlur,
				CmdValue = 0
			}
		};
	}
}
