using System.Collections.Generic;
using GamingMonitor.Monitor.FunctionKey.Model;
using MonitorControlLibrary;

namespace GamingMonitor.Monitor.FunctionKey;

public class ModelFactory
{
	private static List<MonitorFactory.ModelType> supportOneKeyList = new List<MonitorFactory.ModelType>
	{
		MonitorFactory.ModelType.MAG271R,
		MonitorFactory.ModelType.MAG271V,
		MonitorFactory.ModelType.MPG341CQR,
		MonitorFactory.ModelType.MAG272C,
		MonitorFactory.ModelType.MPG341CQRV,
		MonitorFactory.ModelType.MAG272CR,
		MonitorFactory.ModelType.MAG272,
		MonitorFactory.ModelType.MAG272QP,
		MonitorFactory.ModelType.MAG272QR,
		MonitorFactory.ModelType.MAG272R,
		MonitorFactory.ModelType.MAG272CQR,
		MonitorFactory.ModelType.MAG271QR,
		MonitorFactory.ModelType.MAG272CRX,
		MonitorFactory.ModelType.MAG301CR,
		MonitorFactory.ModelType.MAG273,
		MonitorFactory.ModelType.MAG273R,
		MonitorFactory.ModelType.MAG274,
		MonitorFactory.ModelType.MAG274R,
		MonitorFactory.ModelType.MAG274QRF,
		MonitorFactory.ModelType.MAG274QRF_QD,
		MonitorFactory.ModelType.MPG343CQR,
		MonitorFactory.ModelType.MAG272CQP,
		MonitorFactory.ModelType.MAG301CR3,
		MonitorFactory.ModelType.MAG274R2,
		MonitorFactory.ModelType.MAG2742,
		MonitorFactory.ModelType.MAG273R2,
		MonitorFactory.ModelType.MAG2732,
		MonitorFactory.ModelType.MAG301RF,
		MonitorFactory.ModelType.MPG323CQR,
		MonitorFactory.ModelType.MPG273CQR,
		MonitorFactory.ModelType.MPG341QR,
		MonitorFactory.ModelType.MAG324CP,
		MonitorFactory.ModelType.MPG321QRF_QD,
		MonitorFactory.ModelType.MAG321QR,
		MonitorFactory.ModelType.MAG274CP,
		MonitorFactory.ModelType.MPG321UR_QD,
		MonitorFactory.ModelType.MAG281URF,
		MonitorFactory.ModelType.MAG281URV,
		MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition,
		MonitorFactory.ModelType.MPG273CQRX_QD,
		MonitorFactory.ModelType.MAG274QRX,
		MonitorFactory.ModelType.MPG273CQR_QD,
		MonitorFactory.ModelType.MAG401QR,
		MonitorFactory.ModelType.MAG321QR_QD,
		MonitorFactory.ModelType.MEG342C_QD_OLED,
		MonitorFactory.ModelType.MAG325CQRF_QD,
		MonitorFactory.ModelType.MAG275CQRF_QD,
		MonitorFactory.ModelType.MAG325CQRXF,
		MonitorFactory.ModelType.MAG275CQRXF,
		MonitorFactory.ModelType.MAG323UPF,
		MonitorFactory.ModelType.MAG341CQP_QD_OLED,
		MonitorFactory.ModelType.MPG491CQP_QD_OLED,
		MonitorFactory.ModelType.MAG322UPF,
		MonitorFactory.ModelType.MPG271QRX_QD_OLED,
		MonitorFactory.ModelType.MPG321URX_QD_OLED,
		MonitorFactory.ModelType.MPG341CQPX_QD_OLED,
		MonitorFactory.ModelType.MPG321CURX_QD_OLED,
		MonitorFactory.ModelType.MPG491CQPX_QD_OLED,
		MonitorFactory.ModelType.MPG321URXW_QD_OLED,
		MonitorFactory.ModelType.MPG322URX_QD_OLED,
		MonitorFactory.ModelType.MPG272URX_QD_OLED,
		MonitorFactory.ModelType.MPG271QR_QD_OLED_X50
	};

	private static List<MonitorFactory.ModelType> supportOneFunKeyList = new List<MonitorFactory.ModelType>
	{
		MonitorFactory.ModelType.MAG271R,
		MonitorFactory.ModelType.MAG271V
	};

	public static bool IsOneFunKey(MonitorFactory.ModelType model)
	{
		foreach (MonitorFactory.ModelType supportOneFunKey in supportOneFunKeyList)
		{
			if (supportOneFunKey == model)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsSupportOneKey(MonitorFactory.ModelType model)
	{
		foreach (MonitorFactory.ModelType supportOneKey in supportOneKeyList)
		{
			if (supportOneKey == model)
			{
				return true;
			}
		}
		return false;
	}

	public static BaseFunction GetModelFunctionList(MonitorFactory.ModelType model)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MPG343CQR:
			return new MPG343CQR();
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
			return new MPG341CQR();
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG271V:
			return new MAG271R();
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272R:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG272C:
		case MonitorFactory.ModelType.MAG272:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MAG2732:
			return new MAG272C();
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MPG273CQR_QD:
			return new MPG323CQR();
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			return new MPG341QR();
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			return new MAG324CP();
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			return new MAG281URF();
		case MonitorFactory.ModelType.MAG401QR:
			return new MAG401QR();
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			return new MPG271QR_QD_OLED();
		default:
			return new BaseFunction();
		}
	}
}
