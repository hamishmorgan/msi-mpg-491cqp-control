using System.Collections.Generic;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.AIMenu.GrayOutItem.Model;

internal class MAG281URF : IGrayOutItem
{
	public List<BaseCmd> GetGrayOutItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType, int value)
	{
		return cmdType switch
		{
			CommandType.ResponseTime => ResponseTimeGrayOutItem(model, uartVersion), 
			CommandType.ScreenSize => ScreenSizeGrayOutItem(model, uartVersion, value), 
			CommandType.HDMI2_1 => HDMI21GrayOutItem(model, uartVersion, value), 
			_ => null, 
		};
	}

	public bool hasGrayItem(MonitorFactory.ModelType model, int uartVersion, CommandType cmdType)
	{
		if (model == MonitorFactory.ModelType.MAG274QRX || model == MonitorFactory.ModelType.MAG275CQRXF || model == MonitorFactory.ModelType.MAG325CQRXF)
		{
			if (cmdType == CommandType.ResponseTime || cmdType == CommandType.ScreenSize)
			{
				return true;
			}
		}
		else if (cmdType == CommandType.ResponseTime || cmdType == CommandType.ScreenSize || cmdType == CommandType.HDMI2_1)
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
			},
			new BaseCmd
			{
				CmdType = CommandType.PIPPBPOff,
				CmdValue = 0
			}
		};
	}

	private List<BaseCmd> ScreenSizeGrayOutItem(MonitorFactory.ModelType model, int uartVersion, int value)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MAG274QRX:
			if (uartVersion >= 61)
			{
				string text2 = ScreenSizeItemConverter.ValueConvertToItem(value);
				if (text2 == "1:1" || text2 == "16:10")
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
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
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
		default:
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
