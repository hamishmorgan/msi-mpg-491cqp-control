using System.Collections.Generic;
using MonitorControlLibrary;

namespace GamingMonitor.Monitor.IconOnScreen;

internal class IconPositionFactory
{
	private const int MPG341CQRSupportVersion = 9;

	private static Dictionary<MonitorFactory.ModelType, SupportPosInfo> ModelIconPosDictionary = new Dictionary<MonitorFactory.ModelType, SupportPosInfo>
	{
		{
			MonitorFactory.ModelType.MAG272C,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG272CR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG341CQR,
			new SupportPosInfo(9, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG341CQRV,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG272,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG272QP,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG272QR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG272R,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG272CQR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG271QR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG272CRX,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG322CQR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG322CR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG322C,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG270CR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG251RX,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG240CR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG301CR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG273,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG273R,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG274,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG274R,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG271VCR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG274QRF,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG343CQR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.AG321CQR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.AG321CR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG272CQP,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG322CQP,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.PAG304CR2,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG301CR3,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG274R2,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG2742,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG273R2,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG2732,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG301RF,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG323CQR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG273CQR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG341QR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG324CP,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG321QRF_QD,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG321QR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG274CP,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG321UR_QD,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG281URV,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG281URF,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG273CQRX_QD,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG274QRX,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG273CQR_QD,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG273CQR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG401QR,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG321QR_QD,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MEG342C_QD_OLED,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG325CQRF_QD,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG275CQRF_QD,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG274UPF,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG325CQRXF,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG275CQRXF,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG323UPF,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD_E2,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG341CQP_QD_OLED,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG491CQP_QD_OLED,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG322UPF,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG274URF_QD,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG271QRX_QD_OLED,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG321URX_QD_OLED,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD_E2_MH,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG341CQPX_QD_OLED,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG275CQRXF,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG275CQRF_QD_E2,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG345CQR_QD,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG325CQRF_QD_E2,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG325CQRXF,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG321CURX_QD_OLED,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG491CQPX_QD_OLED,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG321URXW_QD_OLED,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG322URX_QD_OLED,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG272URX_QD_OLED,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG272URDFE16,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MAG322URDFE16,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG274URDFWE16M,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG346CQRFX24,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG242RX60N,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition
			})
		},
		{
			MonitorFactory.ModelType.MPG271QR_QD_OLED_X50,
			new SupportPosInfo(0, new List<CommandType>
			{
				CommandType.ScreenAssistancePosition,
				CommandType.AlarmClockCustomPosition,
				CommandType.RefreshRateCustomPosition,
				CommandType.PIPCustomPosition,
				CommandType.OSDPosition
			})
		}
	};

	private static Dictionary<MonitorFactory.ModelType, List<PositionInfo>> PosMaximumDictionary = new Dictionary<MonitorFactory.ModelType, List<PositionInfo>>
	{
		{
			MonitorFactory.ModelType.MAG272C,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG272CR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG272,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MPG341CQR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3344, 1350, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 3236, 1350, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 3308, 1350, 0)
			}
		},
		{
			MonitorFactory.ModelType.MPG341CQRV,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3344, 1344, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 89, 36, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 92, 37, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG272QR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 1344, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 37, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 68, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG272QP,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 1344, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 37, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 68, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG272R,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG272CQR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 1344, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 37, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 68, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG271QR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 1344, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 37, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 68, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG272CRX,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG322CQR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 1344, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 37, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 68, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG322CR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG322C,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG270CR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 990, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 1716, 990, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 1788, 990, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG251RX,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG240CR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 990, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 1716, 990, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 1788, 990, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG273,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG273R,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG301CR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 68, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG274,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG274R,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG271VCR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 990, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 1716, 990, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 1788, 990, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG274QRF,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 1344, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 37, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 68, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 1344, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 37, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 68, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MPG343CQR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3344, 1350, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 3236, 1368, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 3308, 1368, 0)
			}
		},
		{
			MonitorFactory.ModelType.AG321CQR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 1350, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 2356, 1368, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 2428, 1368, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1664, 936, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1536, 864, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1408, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.AG321CR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 990, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 1788, 1026, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 1824, 1026, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG272CQP,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 1344, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 37, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 68, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG322CQP,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 1344, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 37, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 68, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.PAG304CR2,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 990, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 2356, 1008, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 2428, 1008, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG301CR3,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 972, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 68, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG274R2,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG2742,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG273R2,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG2732,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1824, 984, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 47, 27, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG301RF,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2506, 1029, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 67, 28, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 68, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MPG273CQR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MPG323CQR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MPG341QR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3380, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 90, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 92, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2800, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2544, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2288, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG324CP,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1872, 1029, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 49, 28, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MPG321QRF_QD,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1920, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1664, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1408, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG321QR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG274CP,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1872, 1029, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 49, 28, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MPG321UR_QD,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3720, 2034, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 49, 28, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 29, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2880, 1620, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2496, 1404, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2112, 1188, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG281URV,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3720, 2034, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 49, 28, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG281URF,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3720, 2034, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 49, 28, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2880, 1620, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2496, 1404, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2112, 1188, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3720, 2034, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 49, 28, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 29, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2880, 1620, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2496, 1404, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2112, 1188, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG273CQRX_QD,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1920, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1664, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1408, 791, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG274QRX,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1920, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1664, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1408, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG273CQR_QD,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG273CQR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 1350, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 2356, 1368, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 2428, 1368, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1664, 936, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1536, 864, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1408, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG401QR,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3344, 1350, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 3252, 1368, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 3324, 1368, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2252, 932, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2080, 860, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1908, 788, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG321QR_QD,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MEG342C_QD_OLED,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3380, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 89, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 91, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2800, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2544, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2288, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG325CQRF_QD,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG275CQRF_QD,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG274UPF,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3754, 2074, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 149, 57, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 76, 57, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2880, 1620, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2496, 1404, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2112, 1188, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG325CQRXF,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1920, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1664, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1408, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG275CQRXF,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1920, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1664, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1408, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG323UPF,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3745, 2052, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 49, 28, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2880, 1620, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2496, 1404, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2112, 1188, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD_E2,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 1350, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 2356, 1368, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 2428, 1368, 0)
			}
		},
		{
			MonitorFactory.ModelType.MAG341CQP_QD_OLED,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3380, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 89, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 91, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2576, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2240, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1888, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG491CQP_QD_OLED,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 5060, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 136, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 138, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 3328, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2816, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG322UPF,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3745, 2052, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 49, 28, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2880, 1620, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2496, 1404, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2112, 1188, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG274URF_QD,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3746, 2052, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 49, 28, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2880, 1620, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2496, 1404, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2112, 1188, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG271QRX_QD_OLED,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1920, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1664, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1408, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG321URX_QD_OLED,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3746, 2052, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 49, 28, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2880, 1620, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2496, 1404, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2112, 1188, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD_E2_MH,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2464, 1350, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 2356, 1368, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 2428, 1368, 0)
			}
		},
		{
			MonitorFactory.ModelType.MPG341CQPX_QD_OLED,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3380, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 89, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 91, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2576, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2240, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1888, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG275CQRXF,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1920, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1664, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1408, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG275CQRF_QD_E2,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1920, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1664, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1408, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG345CQR_QD,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3380, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 89, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 91, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2576, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2240, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1888, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG325CQRF_QD_E2,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 65, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 67, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1920, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1664, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1408, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG325CQRXF,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2500, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 66, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 68, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1920, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1664, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1408, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG321CURX_QD_OLED,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3746, 2052, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 49, 28, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2880, 1620, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2496, 1404, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2112, 1188, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG491CQPX_QD_OLED,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 5060, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 136, 38, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 138, 38, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 3328, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2816, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG321URXW_QD_OLED,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3746, 2052, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 49, 28, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 50, 28, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2880, 1620, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2496, 1404, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2112, 1188, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG322URX_QD_OLED,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 156, 56, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 148, 57, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 152, 57, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 2160, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 2160, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 2160, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG272URX_QD_OLED,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 156, 56, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 148, 57, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 152, 57, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 2160, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 2160, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 2160, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG272URDFE16,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1872, 1026, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 148, 57, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 152, 57, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 2160, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 2160, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 2160, 2)
			}
		},
		{
			MonitorFactory.ModelType.MAG322URDFE16,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1872, 1026, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 148, 57, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 152, 57, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 2160, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 2160, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 3840, 2160, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG274URDFWE16M,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3742, 2051, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 3552, 2052, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 3648, 2052, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2496, 1404, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2304, 1296, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 2112, 1188, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG346CQRFX24,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 3380, 1368, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 269, 76, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 275, 76, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2576, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 2240, 936, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1888, 792, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG242RX60N,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 1872, 1026, 0),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 148, 57, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 152, 57, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1920, 1080, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 1920, 1080, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 1920, 1080, 2)
			}
		},
		{
			MonitorFactory.ModelType.MPG271QR_QD_OLED_X50,
			new List<PositionInfo>
			{
				new PositionInfo(CommandType.ScreenAssistancePosition, 2560, 1440, 0),
				new PositionInfo(CommandType.ScreenAssistancePosition, 2560, 1440, 1),
				new PositionInfo(CommandType.ScreenAssistancePosition, 2560, 1446, 2),
				new PositionInfo(CommandType.AlarmClockCustomPosition, 202, 77, 0),
				new PositionInfo(CommandType.RefreshRateCustomPosition, 205, 77, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 100, 100, 0),
				new PositionInfo(CommandType.PIPCustomPosition, 100, 100, 1),
				new PositionInfo(CommandType.PIPCustomPosition, 100, 100, 2),
				new PositionInfo(CommandType.OSDPosition, 100, 100, 0)
			}
		}
	};

	private const int UWQHDWidth = 3440;

	private const int UWQHDHeight = 1440;

	private const int UHDWidth = 3840;

	private const int UHDHeight = 2160;

	private const int WQHDWidth = 3440;

	private const int WQHDHeight = 1440;

	private const int QHDWidth = 2560;

	private const int QHDHeight = 1440;

	private const int WFHDWidth = 2560;

	private const int WFHDHeight = 1080;

	private const int FHDWidth = 1920;

	private const int FHDHeight = 1080;

	private const int ScreenAssistanceWidth = 96;

	private const int ScreenAssistanceHeight = 108;

	private const int AlarmClockWidth = 204;

	private const int AlarmClockHeight = 90;

	private const int RefreshRateWidth = 96;

	private const int RefreshRateHeight = 72;

	private const int posLevel = 36;

	private const int SmallPIPWidth = 896;

	private const int SmallPIPHeight = 504;

	private const int MediumPIPWidth = 1024;

	private const int MediumPIPHeight = 576;

	private const int LargePIPWidth = 1152;

	private const int LargePIPHeight = 648;

	private static int iconXSmallMiddleDiff = 12;

	private static int iconXMiddleLargeDiff = 18;

	private static int iconYSmallMiddleDiff = 18;

	private static int iconYMiddleLargeDiff = 18;

	public static bool IsSupported(MonitorFactory.ModelType model, int version)
	{
		if (ModelIconPosDictionary.ContainsKey(model) && ModelIconPosDictionary[model].Version <= version)
		{
			return true;
		}
		return false;
	}

	public static bool IsCommandSupported(MonitorFactory.ModelType model, CommandType cmdtype, int version)
	{
		if (IsSupported(model, version))
		{
			return ModelIconPosDictionary[model].PosType.Contains(cmdtype);
		}
		return false;
	}

	public static List<IconPosition> GetIconPositionList(MonitorFactory.ModelType model)
	{
		if (ModelIconPosDictionary.ContainsKey(model))
		{
			List<IconPosition> list = new List<IconPosition>();
			{
				foreach (CommandType item in ModelIconPosDictionary[model].PosType)
				{
					IconPosition iconPosition = new IconPosition(item);
					switch (item)
					{
					case CommandType.ScreenAssistancePosition:
						iconPosition.PosX = ScreenAssistanceMidPosX(model);
						iconPosition.PosY = ScreenAssistanceMidPosY(model);
						break;
					case CommandType.OSDPosition:
						iconPosition.PosX = OSDPositionDefaultPosX(model);
						iconPosition.PosY = OSDPositionDefaultPosY(model);
						break;
					}
					list.Add(iconPosition);
				}
				return list;
			}
		}
		return null;
	}

	public static List<PositionInfo> GetPosMaximumList(MonitorFactory.ModelType model)
	{
		if (PosMaximumDictionary.ContainsKey(model))
		{
			return PosMaximumDictionary[model];
		}
		return null;
	}

	public static int ConvertScreenSizePosXWithSize(MonitorFactory.ModelType model, int size, int previewSize, int x)
	{
		if (model == MonitorFactory.ModelType.MPG271QR_QD_OLED_X50)
		{
			int result = x;
			switch (previewSize)
			{
			case 0:
				switch (size)
				{
				case 1:
					result = x + iconXSmallMiddleDiff;
					break;
				case 2:
					result = x + (iconXSmallMiddleDiff + iconXMiddleLargeDiff);
					break;
				}
				break;
			case 1:
				switch (size)
				{
				case 0:
					result = x - iconXSmallMiddleDiff;
					break;
				case 2:
					result = x + iconXMiddleLargeDiff;
					break;
				}
				break;
			case 2:
				switch (size)
				{
				case 0:
					result = x - (iconXSmallMiddleDiff + iconXMiddleLargeDiff);
					break;
				case 1:
					result = x - iconXMiddleLargeDiff;
					break;
				}
				break;
			}
			return result;
		}
		return x;
	}

	public static int ConvertScreenSizePosYWithSize(MonitorFactory.ModelType model, int size, int previewSize, int y)
	{
		if (model == MonitorFactory.ModelType.MPG271QR_QD_OLED_X50)
		{
			int result = y;
			switch (previewSize)
			{
			case 0:
				switch (size)
				{
				case 1:
					result = y + iconYSmallMiddleDiff;
					break;
				case 2:
					result = y + (iconYSmallMiddleDiff + iconYMiddleLargeDiff);
					break;
				}
				break;
			case 1:
				switch (size)
				{
				case 0:
					result = y - iconYSmallMiddleDiff;
					break;
				case 2:
					result = y + iconYMiddleLargeDiff;
					break;
				}
				break;
			case 2:
				switch (size)
				{
				case 0:
					result = y - (iconYSmallMiddleDiff + iconYMiddleLargeDiff);
					break;
				case 1:
					result = y - iconYMiddleLargeDiff;
					break;
				}
				break;
			}
			return result;
		}
		return y;
	}

	public static int ScreenAssistanceMidPosX(MonitorFactory.ModelType model)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			return 1298;
		case MonitorFactory.ModelType.MPG346CQRFX24:
			return 1690;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG242RX60N:
			return 936;
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
			return 78;
		case MonitorFactory.ModelType.MAG401QR:
			return 1674;
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			return 1234;
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			return 1871;
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			return 1872;
		case MonitorFactory.ModelType.MAG274UPF:
			return 1876;
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG343CQR:
			return 1672;
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			return 1232;
		case MonitorFactory.ModelType.MAG301CR3:
			return 1230;
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			return 1690;
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			return 2530;
		case MonitorFactory.ModelType.MPG341CQRV:
			return 1670;
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
			return 1230;
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			return 1871;
		case MonitorFactory.ModelType.MAG301RF:
			return 1256;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG325CQRXF:
			return 1250;
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			return 1251;
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
			return 912;
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG274CP:
			return 937;
		default:
			return 908;
		}
	}

	public static int ScreenAssistanceMidPosY(MonitorFactory.ModelType model)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			return 760;
		case MonitorFactory.ModelType.MPG346CQRFX24:
			return 683;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG242RX60N:
			return 513;
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
			return 28;
		case MonitorFactory.ModelType.MAG401QR:
			return 665;
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			return 666;
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			return 1026;
		case MonitorFactory.ModelType.MAG274UPF:
			return 1036;
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG343CQR:
			return 675;
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			return 675;
		case MonitorFactory.ModelType.MAG301CR3:
			return 484;
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			return 685;
		case MonitorFactory.ModelType.MPG341QR:
			return 682;
		case MonitorFactory.ModelType.MPG341CQRV:
			return 665;
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
			return 659;
		case MonitorFactory.ModelType.MPG321QRF_QD:
			return 684;
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			return 1026;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MPG273CQR_QD:
			return 684;
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			return 684;
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
			return 495;
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG274CP:
			return 513;
		case MonitorFactory.ModelType.MAG301RF:
			return 513;
		default:
			return 485;
		}
	}

	public static int ScreenAssistanceMidPosXWithSize(MonitorFactory.ModelType model, int size)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			return size switch
			{
				0 => 1298, 
				2 => 1328, 
				_ => 1310, 
			};
		case MonitorFactory.ModelType.MPG346CQRFX24:
			return 1690;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG242RX60N:
			return 936;
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
			return 78;
		case MonitorFactory.ModelType.MAG401QR:
			return 1674;
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			return 1234;
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			return 1871;
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			return 1872;
		case MonitorFactory.ModelType.MAG274UPF:
			return 1876;
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG343CQR:
			return 1672;
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			return 1232;
		case MonitorFactory.ModelType.MAG301CR3:
			return 1230;
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			return 1690;
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			return 2530;
		case MonitorFactory.ModelType.MPG341CQRV:
			return 1670;
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
			return 1230;
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			return 1871;
		case MonitorFactory.ModelType.MAG301RF:
			return 1256;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG325CQRXF:
			return 1250;
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			return 1251;
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
			return 912;
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG274CP:
			return 937;
		default:
			return 908;
		}
	}

	public static int ScreenAssistanceMidPosYWithSize(MonitorFactory.ModelType model, int size)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			return size switch
			{
				0 => 738, 
				2 => 774, 
				_ => 756, 
			};
		case MonitorFactory.ModelType.MPG346CQRFX24:
			return 683;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG242RX60N:
			return 513;
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
			return 28;
		case MonitorFactory.ModelType.MAG401QR:
			return 665;
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			return 666;
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			return 1026;
		case MonitorFactory.ModelType.MAG274UPF:
			return 1036;
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG343CQR:
			return 675;
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			return 675;
		case MonitorFactory.ModelType.MAG301CR3:
			return 484;
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			return 685;
		case MonitorFactory.ModelType.MPG341QR:
			return 682;
		case MonitorFactory.ModelType.MPG341CQRV:
			return 665;
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
			return 659;
		case MonitorFactory.ModelType.MPG321QRF_QD:
			return 684;
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			return 1026;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MPG273CQR_QD:
			return 684;
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			return 684;
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
			return 495;
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG274CP:
			return 513;
		case MonitorFactory.ModelType.MAG301RF:
			return 513;
		default:
			return 485;
		}
	}

	public static int OSDPositionDefaultPosX(MonitorFactory.ModelType model)
	{
		return 50;
	}

	public static int OSDPositionDefaultPosY(MonitorFactory.ModelType model)
	{
		return 4;
	}
}
