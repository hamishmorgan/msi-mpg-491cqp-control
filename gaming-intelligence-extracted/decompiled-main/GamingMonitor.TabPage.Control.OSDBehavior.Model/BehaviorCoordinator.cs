using GamingMonitor.Interface;
using GamingMonitor.TabPage.Control.OSDBehavior.Model.MonitorType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.Model;

public class BehaviorCoordinator
{
	public static IBehavior newInstance(MonitorFactory.ModelType model)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MPG27C:
			return new MPG27C();
		case MonitorFactory.ModelType.MPG27CQ:
			return new MPG27CQ();
		case MonitorFactory.ModelType.MPG27CQ2:
			return new MPG27CQ2();
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MAG271CQP:
			return new MAG271CQR();
		case MonitorFactory.ModelType.MAG321CQR:
			return new MAG321CQR();
		case MonitorFactory.ModelType.MAG241C:
			return new MAG241C();
		case MonitorFactory.ModelType.MAG241CR:
			return new MAG241CR();
		case MonitorFactory.ModelType.MAG271C:
			return new MAG271C();
		case MonitorFactory.ModelType.MAG271CR:
			return new MAG271CR();
		case MonitorFactory.ModelType.MAG271R:
			return new MAG271R();
		case MonitorFactory.ModelType.MAG321CURV:
			return new MAG321CUR();
		case MonitorFactory.ModelType.MAG271V:
			return new MAG271V();
		case MonitorFactory.ModelType.MAG322CQRV:
			return new MAG322CQR();
		case MonitorFactory.ModelType.MPG341CQR:
			return new MPG341CQR();
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272R:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG322CR:
		case MonitorFactory.ModelType.MAG272C:
		case MonitorFactory.ModelType.MAG272:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
			return new MAG272C();
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG2732:
			return new MAG273R2();
		case MonitorFactory.ModelType.MAG251RX:
			return new MAG251RX();
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
			return new MAG301RF();
		case MonitorFactory.ModelType.MAG301CR3:
			return new MAG301CR3();
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			return new MAG245R2();
		case MonitorFactory.ModelType.MPG341CQRV:
			return new MPG341CQRV();
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
			return new MAG270CR();
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
			return new MAG274QRF();
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
			return new MAG245R();
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			return new MAG2742();
		case MonitorFactory.ModelType.MPG343CQR:
			return new MPG343CQR();
		case MonitorFactory.ModelType.AG321CQR:
			return new AG321CQR();
		case MonitorFactory.ModelType.AG321CR:
			return new AG321CR();
		case MonitorFactory.ModelType.PAG304CR2:
			return new PAG304CR2();
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
			return new MPG323CQR();
		case MonitorFactory.ModelType.MPG341QR:
			return new MPG341QR();
		case MonitorFactory.ModelType.MPG321QRF_QD:
			return new MPG321QRF();
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			return new MPG321UR();
		case MonitorFactory.ModelType.MAG281URV:
			return new MAG281URV();
		case MonitorFactory.ModelType.MAG281URF:
			return new MAG281URF();
		case MonitorFactory.ModelType.MPG273CQRX_QD:
			return new MPG273CQRX_QD();
		case MonitorFactory.ModelType.MAG274QRX:
			return new MAG274QRX();
		case MonitorFactory.ModelType.MPG273CQR_QD:
			return new MPG273CQR_QD();
		case MonitorFactory.ModelType.MAG273CQR:
			return new MAG273CQR();
		case MonitorFactory.ModelType.MAG401QR:
			return new MAG401QR();
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			return new MAG321QR_QD();
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
			return new MEG342C_QD_OLED();
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			return new MPG491CQP_QD_OLED();
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			return new MPG341CQPX_QD_OLED();
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
			return new MPG271QRX_QD_OLED();
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			return new MPG321URXW_QD_OLED();
		case MonitorFactory.ModelType.MAG274UPF:
			return new MAG274UPF();
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
			return new MAG323UPF();
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
			return new MAG325CQRX();
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
			return new MAG274QRF_QD_E2();
		case MonitorFactory.ModelType.MPG274URF_QD:
			return new MPG274URF_QD();
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			return new MPG275CQRXF();
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			return new MAG274QRF_QD_E2_MH();
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			return new MAG275CQRF_QD_E2();
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
			return new MAG272URDFE16();
		case MonitorFactory.ModelType.MPG346CQRFX24:
			return new MPG346CQRFX24();
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			return new MPG272URDFWE16M();
		case MonitorFactory.ModelType.MPG242RX60N:
			return new MPG242RX60N();
		default:
			return new NonType();
		}
	}
}
