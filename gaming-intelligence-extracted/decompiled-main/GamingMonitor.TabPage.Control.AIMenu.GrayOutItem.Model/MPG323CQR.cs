using System.Collections.Generic;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.AIMenu.GrayOutItem.Model;

internal class MPG323CQR : IGrayOutItem
{
	public List<BaseCmd> GetGrayOutItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType, int value)
	{
		return cmdType switch
		{
			CommandType.ResponseTime => ResponseTimeGrayOutItem(model, uartVersion), 
			CommandType.Brightness => BrightnessGrayOutItem(model, uartVersion), 
			CommandType.ColorTemperature => ColorTemperautreGrayOutItem(model, uartVersion), 
			_ => null, 
		};
	}

	public bool hasGrayItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType)
	{
		if (cmdType == CommandType.ResponseTime || cmdType == CommandType.Brightness || cmdType == CommandType.ColorTemperature)
		{
			return true;
		}
		return false;
	}

	private List<BaseCmd> ResponseTimeGrayOutItem(MonitorFactory.ModelType model, int uartVersion)
	{
		return new List<BaseCmd>
		{
			new BaseCmd
			{
				CmdType = CommandType.ImageAntiBlur,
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
}
