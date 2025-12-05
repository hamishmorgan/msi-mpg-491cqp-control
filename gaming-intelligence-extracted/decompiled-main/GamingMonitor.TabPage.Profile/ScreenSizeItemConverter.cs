using System.Collections.Generic;
using GamingMonitor.MutilLanguage;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile;

internal class ScreenSizeItemConverter
{
	public enum ResolutionType
	{
		Other,
		R_1024X768,
		R_1280X1024,
		R_1366X768,
		R_1400X1050,
		R_1400X900,
		R_1600X900,
		R_1680X1050,
		R_1920X1080,
		R_1920X1200,
		R_2560X1440,
		R_2560X1080,
		R_3840X2160,
		R_3840X1080,
		R_3440X1440
	}

	public static Dictionary<MonitorFactory.ModelType, int> SupportResolutionType = new Dictionary<MonitorFactory.ModelType, int>
	{
		{
			MonitorFactory.ModelType.MPG322URX_QD_OLED,
			20
		},
		{
			MonitorFactory.ModelType.MPG272URX_QD_OLED,
			20
		},
		{
			MonitorFactory.ModelType.MPG321URX_QD_OLED,
			0
		},
		{
			MonitorFactory.ModelType.MPG271QRX_QD_OLED,
			0
		},
		{
			MonitorFactory.ModelType.MPG321URXW_QD_OLED,
			0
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
			MonitorFactory.ModelType.MPG274URDFWE16M,
			0
		}
	};

	private static List<ScreenSizeItemInfo> SupportModel = new List<ScreenSizeItemInfo>
	{
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MPG321UR_QD, 66),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition, 66),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MPG273CQRX_QD, 66),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MPG321QRF_QD, 66),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MAG274QRX, 61),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MAG321QR_QD, 66),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MAG325CQRF_QD, 66),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MAG275CQRF_QD, 66),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MAG274UPF, 61),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MAG325CQRXF, 61),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MAG275CQRXF, 61),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MAG323UPF, 61),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MAG322UPF, 61),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MPG491CQP_QD_OLED, 59),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MPG321URX_QD_OLED, 21),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MPG271QRX_QD_OLED, 21),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MPG341CQPX_QD_OLED, 20),
		new ScreenSizeItemInfo(MonitorFactory.ModelType.MEG342C_QD_OLED, 59)
	};

	public static bool CheckSupportResolutionType(MonitorFactory.ModelType model, int UARTVersion)
	{
		if (model >= MonitorFactory.ModelType.MPG321URXW_QD_OLED)
		{
			return true;
		}
		if (SupportResolutionType.ContainsKey(model) && SupportResolutionType[model] <= UARTVersion)
		{
			return true;
		}
		return false;
	}

	public static List<string> ScreenSizeItemList(MonitorFactory.ModelType model, int UARTVersion)
	{
		List<string> list = new List<string>();
		switch (model)
		{
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				LanguageProvider.FindString(LanguageProvider.ResourceType.forced4_3),
				LanguageProvider.FindString(LanguageProvider.ResourceType.forced16_9),
				"16:10",
				LanguageProvider.FindString(LanguageProvider.ResourceType.pixel1_1),
				LanguageProvider.FindString(LanguageProvider.ResourceType.size245)
			};
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			if (UARTVersion >= 21)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"21:9",
					"1:1",
					"24.5\"",
					"27\""
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"21:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"32:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"21:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"21:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			if (UARTVersion >= 59)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"21:9",
					"1:1",
					"24.5\"",
					"27\""
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"21:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG346CQRFX24:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"21:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			if (UARTVersion >= 66)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"16:10",
					"1:1"
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MAG281URF:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MAG274QRX:
			if (UARTVersion >= 61)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"16:10",
					"1:1"
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MAG251RX:
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272R:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG322CR:
		case MonitorFactory.ModelType.MAG272C:
		case MonitorFactory.ModelType.MAG272:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9"
			};
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG301CR3:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"21:9"
			};
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MPG273CQR_QD:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9"
			};
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			if (UARTVersion >= 66)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"16:10"
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9"
			};
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
			if (UARTVersion >= 21)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"16:10",
					"1:1",
					"24.5\""
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"16:10",
				"1:1"
			};
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MAG322URDFE16:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"16:10",
				"1:1",
				"24.5\"",
				"27\""
			};
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"16:10",
				"1:1",
				"24.5\""
			};
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			if (UARTVersion >= 21)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"16:10",
					"1:1",
					"24.5\"",
					"27\""
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"16:10",
				"1:1"
			};
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"32:9",
				"1:1",
				"24.5\"",
				"27\""
			};
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG242RX60N:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"16:10",
				"1:1"
			};
		default:
			return new List<string> { "19\"", "24\"", "4:3", "16:9" };
		}
	}

	public static List<string> AspectRatioItemList(MonitorFactory.ModelType model, int UARTVersion)
	{
		List<string> list = new List<string>();
		switch (model)
		{
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"32:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"21:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"21:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			if (UARTVersion >= 59)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"21:9",
					"1:1",
					"24.5\"",
					"27\""
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"21:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MPG341QR:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"21:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			if (UARTVersion >= 66)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"16:10",
					"1:1"
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MAG281URF:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MAG274QRX:
			if (UARTVersion >= 61)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"16:10",
					"1:1"
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MAG251RX:
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272R:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG322CR:
		case MonitorFactory.ModelType.MAG272C:
		case MonitorFactory.ModelType.MAG272:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9"
			};
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG301CR3:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"21:9"
			};
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MPG273CQR_QD:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9"
			};
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			if (UARTVersion >= 66)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"16:10"
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9"
			};
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			if (UARTVersion >= 21)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"21:9",
					"1:1",
					"24.5\"",
					"27\""
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"21:9",
				"1:1"
			};
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
			if (UARTVersion >= 21)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"16:10",
					"1:1",
					"24.5\""
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"16:10",
				"1:1"
			};
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"16:10",
				"1:1",
				"24.5\"",
				"27\""
			};
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"16:10",
				"1:1",
				"24.5\""
			};
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			if (UARTVersion >= 21)
			{
				return new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
					"4:3",
					"16:9",
					"16:10",
					"1:1",
					"24.5\"",
					"27\""
				};
			}
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"16:10",
				"1:1"
			};
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"32:9",
				"1:1",
				"24.5\"",
				"27\""
			};
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			return new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.Auto),
				"4:3",
				"16:9",
				"16:10",
				"1:1"
			};
		default:
			return new List<string> { "4:3", "16:9" };
		}
	}

	public static bool CheckModelHasToConvert(MonitorFactory.ModelType model, int UARTVersion)
	{
		if (model >= MonitorFactory.ModelType.MPG274URF_QD)
		{
			return true;
		}
		foreach (ScreenSizeItemInfo item in SupportModel)
		{
			if (item.Model == model && UARTVersion >= item.UARTVersion)
			{
				return true;
			}
		}
		return false;
	}

	public static int ItemConvertToValue(string item)
	{
		string text = item;
		if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.Auto)))
		{
			text = "Auto";
		}
		else if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.forced4_3)))
		{
			text = "4:3";
		}
		else if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.forced16_9)))
		{
			text = "16:9";
		}
		else if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.pixel1_1)))
		{
			text = "1:1";
		}
		else if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.size245)))
		{
			text = "24.5\"";
		}
		else if (text.Equals(LanguageProvider.FindString(LanguageProvider.ResourceType.size27)))
		{
			text = "27\"";
		}
		switch (text)
		{
		default:
			return 0;
		case "4:3":
		case "4:3 (Forced)":
			return 1;
		case "16:9":
		case "16:9 (Forced)":
			return 2;
		case "1:1":
		case "1:1 (by pixel)":
			return 3;
		case "21:9":
			return 4;
		case "16:10":
			return 5;
		case "32:9":
			return 6;
		case "24.5\"":
		case "24.5\" (by size)":
			return 7;
		case "27\"":
			return 8;
		}
	}

	public static string ValueConvertToItem(int value)
	{
		return value switch
		{
			1 => "4:3", 
			2 => "16:9", 
			3 => "1:1", 
			4 => "21:9", 
			5 => "16:10", 
			6 => "32:9", 
			7 => "24.5\"", 
			8 => "27\"", 
			_ => LanguageProvider.FindString(LanguageProvider.ResourceType.Auto), 
		};
	}

	public static string ValueConvertToItem(int value, MonitorFactory.ModelType model)
	{
		switch (value)
		{
		default:
			return LanguageProvider.FindString(LanguageProvider.ResourceType.Auto);
		case 1:
			if (model == MonitorFactory.ModelType.MPG271QR_QD_OLED_X50)
			{
				return LanguageProvider.FindString(LanguageProvider.ResourceType.forced4_3);
			}
			return "4:3";
		case 2:
			if (model == MonitorFactory.ModelType.MPG271QR_QD_OLED_X50)
			{
				return LanguageProvider.FindString(LanguageProvider.ResourceType.forced16_9);
			}
			return "16:9";
		case 3:
			if (model == MonitorFactory.ModelType.MPG271QR_QD_OLED_X50)
			{
				return LanguageProvider.FindString(LanguageProvider.ResourceType.pixel1_1);
			}
			return "1:1";
		case 4:
			return "21:9";
		case 5:
			return "16:10";
		case 6:
			return "32:9";
		case 7:
			if (model == MonitorFactory.ModelType.MPG271QR_QD_OLED_X50)
			{
				return LanguageProvider.FindString(LanguageProvider.ResourceType.size245);
			}
			return "24.5\"";
		case 8:
			return "27\"";
		}
	}
}
