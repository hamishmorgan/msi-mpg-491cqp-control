using System.Collections.Generic;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.HDRMode;

public class Unit
{
	private static Dictionary<MonitorFactory.ModelType, List<PageFactory.ModeType>> HDRGrayOutDictionary = new Dictionary<MonitorFactory.ModelType, List<PageFactory.ModeType>>
	{
		{
			MonitorFactory.ModelType.MPG325CQRXF,
			new List<PageFactory.ModeType> { PageFactory.ModeType.HDR }
		},
		{
			MonitorFactory.ModelType.MAG325CQRF_QD_E2,
			new List<PageFactory.ModeType>
			{
				PageFactory.ModeType.HDR,
				PageFactory.ModeType.AdobeRGB,
				PageFactory.ModeType.DisplayP3
			}
		},
		{
			MonitorFactory.ModelType.MPG321CURX_QD_OLED,
			new List<PageFactory.ModeType>
			{
				PageFactory.ModeType.HDR,
				PageFactory.ModeType.AdobeRGB,
				PageFactory.ModeType.DisplayP3
			}
		},
		{
			MonitorFactory.ModelType.MPG491CQPX_QD_OLED,
			new List<PageFactory.ModeType>
			{
				PageFactory.ModeType.HDR,
				PageFactory.ModeType.AdobeRGB,
				PageFactory.ModeType.DisplayP3
			}
		},
		{
			MonitorFactory.ModelType.MPG321URXW_QD_OLED,
			new List<PageFactory.ModeType>
			{
				PageFactory.ModeType.HDR,
				PageFactory.ModeType.AdobeRGB,
				PageFactory.ModeType.DisplayP3
			}
		},
		{
			MonitorFactory.ModelType.MPG322URX_QD_OLED,
			new List<PageFactory.ModeType>
			{
				PageFactory.ModeType.HDR,
				PageFactory.ModeType.AdobeRGB,
				PageFactory.ModeType.DisplayP3
			}
		},
		{
			MonitorFactory.ModelType.MPG272URX_QD_OLED,
			new List<PageFactory.ModeType>
			{
				PageFactory.ModeType.HDR,
				PageFactory.ModeType.AdobeRGB,
				PageFactory.ModeType.DisplayP3
			}
		},
		{
			MonitorFactory.ModelType.MPG321URX_QD_OLED,
			new List<PageFactory.ModeType>
			{
				PageFactory.ModeType.HDR,
				PageFactory.ModeType.AdobeRGB,
				PageFactory.ModeType.DisplayP3
			}
		},
		{
			MonitorFactory.ModelType.MPG271QRX_QD_OLED,
			new List<PageFactory.ModeType>
			{
				PageFactory.ModeType.HDR,
				PageFactory.ModeType.AdobeRGB,
				PageFactory.ModeType.DisplayP3
			}
		},
		{
			MonitorFactory.ModelType.MAG272URDFE16,
			new List<PageFactory.ModeType> { PageFactory.ModeType.HDR }
		},
		{
			MonitorFactory.ModelType.MAG322URDFE16,
			new List<PageFactory.ModeType>
			{
				PageFactory.ModeType.HDR,
				PageFactory.ModeType.DisplayP3
			}
		},
		{
			MonitorFactory.ModelType.MPG346CQRFX24,
			new List<PageFactory.ModeType> { PageFactory.ModeType.HDR }
		},
		{
			MonitorFactory.ModelType.MPG242RX60N,
			new List<PageFactory.ModeType> { PageFactory.ModeType.HDR }
		},
		{
			MonitorFactory.ModelType.MPG274URDFWE16M,
			new List<PageFactory.ModeType>
			{
				PageFactory.ModeType.HDR,
				PageFactory.ModeType.AdobeRGB,
				PageFactory.ModeType.DisplayP3
			}
		}
	};

	private static Dictionary<MonitorFactory.ModelType, int> ModelUARTVersionDictionary = new Dictionary<MonitorFactory.ModelType, int>
	{
		{
			MonitorFactory.ModelType.MPG325CQRXF,
			0
		},
		{
			MonitorFactory.ModelType.MAG325CQRF_QD_E2,
			0
		},
		{
			MonitorFactory.ModelType.MPG321CURX_QD_OLED,
			0
		},
		{
			MonitorFactory.ModelType.MPG491CQPX_QD_OLED,
			0
		},
		{
			MonitorFactory.ModelType.MPG321URXW_QD_OLED,
			0
		},
		{
			MonitorFactory.ModelType.MPG322URX_QD_OLED,
			0
		},
		{
			MonitorFactory.ModelType.MPG272URX_QD_OLED,
			0
		},
		{
			MonitorFactory.ModelType.MPG321URX_QD_OLED,
			22
		},
		{
			MonitorFactory.ModelType.MPG271QRX_QD_OLED,
			22
		},
		{
			MonitorFactory.ModelType.MAG272URDFE16,
			0
		},
		{
			MonitorFactory.ModelType.MAG322URDFE16,
			0
		},
		{
			MonitorFactory.ModelType.MPG346CQRFX24,
			0
		}
	};

	public static bool CheckModelSupport(MonitorFactory.ModelType model, int version)
	{
		if (model >= MonitorFactory.ModelType.MPG321URXW_QD_OLED)
		{
			return true;
		}
		if (ModelUARTVersionDictionary.ContainsKey(model) && ModelUARTVersionDictionary[model] <= version)
		{
			return true;
		}
		return false;
	}

	public static bool CheckModeReLoadMonitorStatus(MonitorFactory.ModelType model, PageFactory.ModeType mode)
	{
		if (HDRGrayOutDictionary.ContainsKey(model))
		{
			foreach (PageFactory.ModeType item in HDRGrayOutDictionary[model])
			{
				if (item == mode)
				{
					return true;
				}
			}
		}
		return false;
	}
}
