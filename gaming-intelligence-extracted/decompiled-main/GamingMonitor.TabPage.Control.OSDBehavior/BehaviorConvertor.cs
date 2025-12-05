using GamingMonitor.Interface;
using GamingMonitor.TabPage.Control.OSDBehavior.AG321CQR;
using GamingMonitor.TabPage.Control.OSDBehavior.AG321CR;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG245R;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG245R2;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG251RX;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG270CR;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG272C;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG273CQR;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG273R2;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG2742;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2_MH;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRX;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG274UPF;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG275CQRF_QD_E2;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG281URF;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG281URV;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG301CR3;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG301RF;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG321QR_QD;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG323UPF;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRF_QD;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRX;
using GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR;
using GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG271QR_QD_OLED_X50;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQR_QD;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG274URF_QD;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG275CQRXF;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG321CURX_QD_OLED;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG321URXW_QD_OLED;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG323CQR;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQPX_QD_OLED;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQRV;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG341QR;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG343CQR;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQPX_QD_OLED;
using GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQP_QD_OLED;
using GamingMonitor.TabPage.Control.OSDBehavior.PAG304CR2;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior;

public class BehaviorConvertor
{
	public static IBehaviorChanged Convertor(MonitorFactory.ModelType model, CommandType type)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			return type switch
			{
				CommandType.AICareSensorAdaptiveDim => new AdaptiveDim(), 
				CommandType.AIBrightness => new AIBrightness(), 
				CommandType.AILightSensor => new AILightSensor(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QR_QD_OLED_X50.FreeSync(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QR_QD_OLED_X50.HDR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QR_QD_OLED_X50.Mode(), 
				CommandType.ImageAntiBlur => new MPRT(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QR_QD_OLED_X50.OptixScope(), 
				CommandType.PIPSwitch => new PIPSwitch(), 
				CommandType.PBPSwitch => new PBPSwitch(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG341CQRV:
			switch (type)
			{
			case CommandType.HDR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQRV.HDR();
			case CommandType.AdaptiveSync:
			case CommandType.FreeSyncStatus:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQRV.FreeSync();
			case CommandType.ImageAntiBlur:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQRV.AntiMotionBlur();
			case CommandType.HDCR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQRV.HDCR();
			case CommandType.PIPPBPOff:
				return new PIPPBPOFF();
			case CommandType.GameLatencyFree:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQRV.ZeroLatency();
			case CommandType.ScreenSize:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQRV.ScreenSize();
			case CommandType.RefreshRateHz:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQRV.RefreshRate();
			default:
				return null;
			}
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
			switch (type)
			{
			case CommandType.HDR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG272C.HDR();
			case CommandType.RefreshRateHz:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG272C.RefreshRate();
			case CommandType.ImageAntiBlur:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG272C.AntiMotionBlur();
			case CommandType.HDCR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG272C.HDCR();
			case CommandType.AdaptiveSync:
			case CommandType.FreeSyncStatus:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG272C.FreeSync();
			default:
				return null;
			}
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG301RF.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG301RF.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG301RF.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG301RF.HDCR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG301RF.Mode(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG301RF.RefreshRate(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG281URV:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG281URV.HDR(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG281URV.HDCR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG281URV.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG301CR3:
			return type switch
			{
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG301CR3.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG301CR3.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG301CR3.HDCR(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG301CR3.HDR(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG301CR3.RefreshRate(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			return type switch
			{
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG245R2.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG245R2.AntiMotionBlur(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG245R2.RefreshRate(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG245R2.HDCR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG245R2.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG323CQR.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG323CQR.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MPG323CQR.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG323CQR.HDCR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG323CQR.Mode(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MPG323CQR.RefreshRate(), 
				CommandType.AutoBrightnessControl => new GamingMonitor.TabPage.Control.OSDBehavior.MPG323CQR.AutoBrightnessControl(), 
				CommandType.AmbientRGBLight => new GamingMonitor.TabPage.Control.OSDBehavior.MPG323CQR.AmbientRGBLight(), 
				CommandType.EyeCare => new GamingMonitor.TabPage.Control.OSDBehavior.MPG323CQR.LowBlueLight(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG2732:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273R2.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273R2.FreeSync(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273R2.RefreshRate(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273R2.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273R2.HDCR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273R2.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG251RX:
			switch (type)
			{
			case CommandType.HDR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG251RX.HDR();
			case CommandType.RefreshRateHz:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG251RX.RefreshRate();
			case CommandType.ImageAntiBlur:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG251RX.AntiMotionBlur();
			case CommandType.HDCR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG251RX.HDCR();
			case CommandType.AdaptiveSync:
			case CommandType.FreeSyncStatus:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG251RX.FreeSync();
			case CommandType.ECOFriendly:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG251RX.ECOFriendly();
			default:
				return null;
			}
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
			switch (type)
			{
			case CommandType.HDR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF.HDR();
			case CommandType.AdaptiveSync:
			case CommandType.FreeSyncStatus:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF.FreeSync();
			case CommandType.ImageAntiBlur:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF.AntiMotionBlur();
			case CommandType.RefreshRateHz:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF.RefreshRate();
			case CommandType.HDCR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF.HDCR();
			case CommandType.CurMode:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF.Mode();
			default:
				return null;
			}
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			switch (type)
			{
			case CommandType.HDR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG2742.HDR();
			case CommandType.AdaptiveSync:
			case CommandType.FreeSyncStatus:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG2742.FreeSync();
			case CommandType.ImageAntiBlur:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG2742.AntiMotionBlur();
			case CommandType.RefreshRateHz:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG2742.RefreshRate();
			case CommandType.HDCR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG2742.HDCR();
			case CommandType.CurMode:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG2742.Mode();
			default:
				return null;
			}
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
			return type switch
			{
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG245R.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG245R.AntiMotionBlur(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG245R.RefreshRate(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG245R.HDCR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG245R.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR.HDCR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR.Mode(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR.RefreshRate(), 
				CommandType.AutoBrightnessControl => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR.AutoBrightnessControl(), 
				CommandType.AmbientRGBLight => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR.AmbientRGBLight(), 
				CommandType.EyeCare => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR.LowLightBlue(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR.OptixScope(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321UR.ScreenSize(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG321QRF_QD:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF.HDCR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF.Mode(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF.RefreshRate(), 
				CommandType.AutoBrightnessControl => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF.AutoBrightnessControl(), 
				CommandType.AmbientRGBLight => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF.AmbientRGBLight(), 
				CommandType.EyeCare => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF.LowLightBlue(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF.OptixScope(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF.ScreenSize(), 
				CommandType.DPOverClocking => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321QRF.DPOverClocking(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG341QR:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341QR.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341QR.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341QR.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341QR.HDCR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341QR.Mode(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341QR.RefreshRate(), 
				CommandType.AutoBrightnessControl => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341QR.AutoBrightnessControl(), 
				CommandType.AmbientRGBLight => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341QR.AmbientRGBLight(), 
				CommandType.EyeCare => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341QR.LowLightBlue(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341QR.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341QR.OptixScope(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341QR.ScreenSize(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG281URF:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG281URF.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG281URF.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG281URF.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG281URF.HDCR(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MAG281URF.ScreenSize(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG281URF.RefreshRate(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MAG281URF.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MAG281URF.OptixScope(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG281URF.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG343CQR:
			switch (type)
			{
			case CommandType.HDR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG343CQR.HDR();
			case CommandType.AdaptiveSync:
			case CommandType.FreeSyncStatus:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG343CQR.FreeSync();
			case CommandType.ImageAntiBlur:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG343CQR.AntiMotionBlur();
			case CommandType.RefreshRateHz:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG343CQR.RefreshRate();
			case CommandType.HDCR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG343CQR.HDCR();
			case CommandType.PIPPBPOff:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG343CQR.PIPPBP();
			case CommandType.ScreenSize:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG343CQR.ScreenSize();
			case CommandType.GameLatencyFree:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG343CQR.ZeroLatency();
			case CommandType.OptixScope:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG343CQR.OptixScope();
			case CommandType.CurMode:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MPG343CQR.Mode();
			default:
				return null;
			}
		case MonitorFactory.ModelType.PAG304CR2:
			switch (type)
			{
			case CommandType.HDR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.PAG304CR2.HDR();
			case CommandType.AdaptiveSync:
			case CommandType.FreeSyncStatus:
				return new GamingMonitor.TabPage.Control.OSDBehavior.PAG304CR2.FreeSync();
			case CommandType.ImageAntiBlur:
				return new GamingMonitor.TabPage.Control.OSDBehavior.PAG304CR2.AntiMotionBlur();
			case CommandType.RefreshRateHz:
				return new GamingMonitor.TabPage.Control.OSDBehavior.PAG304CR2.RefreshRate();
			case CommandType.HDCR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.PAG304CR2.HDCR();
			case CommandType.PIPPBPOff:
				return new GamingMonitor.TabPage.Control.OSDBehavior.PAG304CR2.PIPPBP();
			case CommandType.ScreenSize:
				return new GamingMonitor.TabPage.Control.OSDBehavior.PAG304CR2.ScreenSize();
			case CommandType.GameLatencyFree:
				return new GamingMonitor.TabPage.Control.OSDBehavior.PAG304CR2.ZeroLatency();
			case CommandType.CurMode:
				return new GamingMonitor.TabPage.Control.OSDBehavior.PAG304CR2.Mode();
			default:
				return null;
			}
		case MonitorFactory.ModelType.AG321CQR:
			switch (type)
			{
			case CommandType.HDR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.AG321CQR.HDR();
			case CommandType.AdaptiveSync:
			case CommandType.FreeSyncStatus:
				return new GamingMonitor.TabPage.Control.OSDBehavior.AG321CQR.FreeSync();
			case CommandType.ImageAntiBlur:
				return new GamingMonitor.TabPage.Control.OSDBehavior.AG321CQR.AntiMotionBlur();
			case CommandType.HDCR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.AG321CQR.HDCR();
			case CommandType.RefreshRateHz:
				return new GamingMonitor.TabPage.Control.OSDBehavior.AG321CQR.RefreshRate();
			case CommandType.PIPPBPOff:
				return new GamingMonitor.TabPage.Control.OSDBehavior.AG321CQR.PIPPBP();
			case CommandType.ScreenSize:
				return new GamingMonitor.TabPage.Control.OSDBehavior.AG321CQR.ScreenSize();
			case CommandType.GameLatencyFree:
				return new GamingMonitor.TabPage.Control.OSDBehavior.AG321CQR.ZeroLatency();
			default:
				return null;
			}
		case MonitorFactory.ModelType.AG321CR:
			switch (type)
			{
			case CommandType.AdaptiveSync:
			case CommandType.FreeSyncStatus:
				return new GamingMonitor.TabPage.Control.OSDBehavior.AG321CR.FreeSync();
			case CommandType.ImageAntiBlur:
				return new GamingMonitor.TabPage.Control.OSDBehavior.AG321CR.AntiMotionBlur();
			case CommandType.HDCR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.AG321CR.HDCR();
			case CommandType.RefreshRateHz:
				return new GamingMonitor.TabPage.Control.OSDBehavior.AG321CR.RefreshRate();
			case CommandType.GameLatencyFree:
				return new GamingMonitor.TabPage.Control.OSDBehavior.AG321CR.ZeroLatency();
			default:
				return null;
			}
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
			switch (type)
			{
			case CommandType.AdaptiveSync:
			case CommandType.FreeSyncStatus:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG270CR.FreeSync();
			case CommandType.ImageAntiBlur:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG270CR.AntiMotionBlur();
			case CommandType.HDCR:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG270CR.HDCR();
			case CommandType.RefreshRateHz:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG270CR.RefreshRate();
			case CommandType.GameLatencyFree:
				return new GamingMonitor.TabPage.Control.OSDBehavior.MAG270CR.ZeroLatency();
			default:
				return null;
			}
		case MonitorFactory.ModelType.MPG341CQR:
			switch (type)
			{
			case CommandType.HDR:
				return new HDR();
			case CommandType.ImageAntiBlur:
				return new AntiMotionBlur2();
			case CommandType.AdaptiveSync:
			case CommandType.FreeSyncStatus:
				return new FreeSync2();
			case CommandType.HDCR:
				return new HDCR2();
			case CommandType.PIPPBPOff:
				return new PIPPBP2();
			case CommandType.RefreshRateHz:
				return new RefreshRate2();
			case CommandType.ScreenSize:
				return new ScreenSize2();
			case CommandType.InputSource:
				return new InputSource2();
			case CommandType.GameLatencyFree:
				return new ZeroLatency();
			default:
				return null;
			}
		case MonitorFactory.ModelType.MPG273CQR_QD:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQR_QD.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQR_QD.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQR_QD.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQR_QD.HDCR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQR_QD.Mode(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQR_QD.RefreshRate(), 
				CommandType.AutoBrightnessControl => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQR_QD.AutoBrightnessControl(), 
				CommandType.AmbientRGBLight => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQR_QD.AmbientRGBLight(), 
				CommandType.EyeCare => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQR_QD.LowBlueLight(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG401QR:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR.HDCR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR.Mode(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR.RefreshRate(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR.OptixScope(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR.ScreenSize(), 
				CommandType.DPOverClocking => new GamingMonitor.TabPage.Control.OSDBehavior.MAG401QR.DPOverClocking(), 
				CommandType.Crosshair => new ScreenAssistance(), 
				CommandType.GameTimer => new AlarmClock(), 
				CommandType.SetSpecialGameTime => new SpecialGameTime(), 
				CommandType.FPSCounter => new RefreshRateCounter(), 
				CommandType.Information => new Information(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG321QR_QD:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG321QR_QD.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG321QR_QD.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG321QR_QD.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG321QR_QD.HDCR(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MAG321QR_QD.ScreenSize(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG321QR_QD.RefreshRate(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG321QR_QD.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG273CQR:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273CQR.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273CQR.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273CQR.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273CQR.HDCR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273CQR.Mode(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273CQR.RefreshRate(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273CQR.PIPPBP(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MAG273CQR.ScreenSize(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG273CQRX_QD:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD.HDCR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD.Mode(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD.RefreshRate(), 
				CommandType.AutoBrightnessControl => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD.AutoBrightnessControl(), 
				CommandType.AmbientRGBLight => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD.AmbientRGBLight(), 
				CommandType.EyeCare => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD.LowLightBlue(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD.OptixScope(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG273CQRX_QD.ScreenSize(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG274QRX:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRX.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRX.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRX.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRX.HDCR(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRX.ScreenSize(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRX.RefreshRate(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRX.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRX.OptixScope(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRX.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.FreeSync(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.Mode(), 
				CommandType.AutoBrightnessControl => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.AutoBrightnessControl(), 
				CommandType.AmbientRGBLight => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.AmbientRGBLight(), 
				CommandType.EyeCare => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.LowLightBlue(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.OptixScope(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.ScreenSize(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			return type switch
			{
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRF_QD.AntiMotionBlur(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRF_QD.FreeSync(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRF_QD.HDCR(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRF_QD.HDR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRF_QD.Mode(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRF_QD.RefreshRate(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRF_QD.ScreenSize(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG274UPF:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274UPF.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274UPF.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274UPF.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274UPF.HDCR(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274UPF.ScreenSize(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274UPF.RefreshRate(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274UPF.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274UPF.OptixScope(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274UPF.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG323UPF.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG323UPF.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG323UPF.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG323UPF.HDCR(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MAG323UPF.ScreenSize(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG323UPF.RefreshRate(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MAG323UPF.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MAG323UPF.OptixScope(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG323UPF.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRX.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRX.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRX.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRX.HDCR(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRX.ScreenSize(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRX.RefreshRate(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRX.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRX.OptixScope(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG325CQRX.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2.HDCR(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2.ScreenSize(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2.RefreshRate(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2.PIPPBP(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			return type switch
			{
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2_MH.AI_Vision(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2_MH.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2_MH.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2_MH.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2_MH.HDCR(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2_MH.ScreenSize(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2_MH.RefreshRate(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2_MH.PIPPBP(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG274QRF_QD_E2.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			return type switch
			{
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MAG275CQRF_QD_E2.AI_Vision(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG275CQRF_QD_E2.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG275CQRF_QD_E2.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG275CQRF_QD_E2.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG275CQRF_QD_E2.HDCR(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MAG275CQRF_QD_E2.ScreenSize(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG275CQRF_QD_E2.RefreshRate(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MAG275CQRF_QD_E2.PIPPBP(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG275CQRF_QD_E2.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.FreeSync(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.Mode(), 
				CommandType.EyeCare => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.LowLightBlue(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.OptixScope(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.ScreenSize(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			return type switch
			{
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQP_QD_OLED.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.FreeSync(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.Mode(), 
				CommandType.EyeCare => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.LowLightBlue(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.OptixScope(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MEG342C_QD_OLED.ScreenSize(), 
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQP_QD_OLED.AI_Vision(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			return type switch
			{
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQPX_QD_OLED.AI_Vision(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQPX_QD_OLED.FreeSync(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQPX_QD_OLED.HDR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQPX_QD_OLED.Mode(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQPX_QD_OLED.OptixScope(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQPX_QD_OLED.PIPPBP(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG341CQPX_QD_OLED.ScreenSize(), 
				CommandType.DSC => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.DSC(), 
				CommandType.HDMI2_1 => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.HDMI2_1(), 
				CommandType.InputSource => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.InputSource(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			return type switch
			{
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQPX_QD_OLED.AI_Vision(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQPX_QD_OLED.FreeSync(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQPX_QD_OLED.HDR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQPX_QD_OLED.Mode(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQPX_QD_OLED.OptixScope(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQPX_QD_OLED.PIPPBP(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQPX_QD_OLED.ScreenSize(), 
				CommandType.DSC => new GamingMonitor.TabPage.Control.OSDBehavior.MPG491CQPX_QD_OLED.DSC(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			return type switch
			{
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.AI_Vision(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.FreeSync(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.HDR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.Mode(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.OptixScope(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.PIPPBP(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.ScreenSize(), 
				CommandType.DSC => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.DSC(), 
				CommandType.PanelResolutionType => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.PanelResolutionType(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
			return type switch
			{
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321CURX_QD_OLED.AI_Vision(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321CURX_QD_OLED.FreeSync(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321CURX_QD_OLED.HDR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321CURX_QD_OLED.Mode(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321CURX_QD_OLED.OptixScope(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321CURX_QD_OLED.PIPPBP(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321CURX_QD_OLED.ScreenSize(), 
				CommandType.DSC => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321CURX_QD_OLED.DSC(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			return type switch
			{
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321URXW_QD_OLED.AI_Vision(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321URXW_QD_OLED.FreeSync(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321URXW_QD_OLED.HDR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321URXW_QD_OLED.Mode(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321URXW_QD_OLED.OptixScope(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321URXW_QD_OLED.PIPPBP(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321URXW_QD_OLED.ScreenSize(), 
				CommandType.DSC => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321URXW_QD_OLED.DSC(), 
				CommandType.PanelResolutionType => new GamingMonitor.TabPage.Control.OSDBehavior.MPG321URXW_QD_OLED.PanelResolutionType(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
			return type switch
			{
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.AI_Vision(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.FreeSync(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.HDR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.Mode(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.OptixScope(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.PIPPBP(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.ScreenSize(), 
				CommandType.DSC => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.DSC(), 
				CommandType.PanelResolutionType => new GamingMonitor.TabPage.Control.OSDBehavior.MPG271QRX_QD_OLED.PanelResolutionType(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG274URF_QD:
			return type switch
			{
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MPG274URF_QD.AI_Vision(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG274URF_QD.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG274URF_QD.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MPG274URF_QD.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG274URF_QD.HDCR(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG274URF_QD.ScreenSize(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MPG274URF_QD.RefreshRate(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG274URF_QD.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG274URF_QD.OptixScope(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG274URF_QD.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			return type switch
			{
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MPG275CQRXF.AI_Vision(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG275CQRXF.HDR(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG275CQRXF.FreeSync(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MPG275CQRXF.AntiMotionBlur(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG275CQRXF.HDCR(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG275CQRXF.ScreenSize(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MPG275CQRXF.RefreshRate(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG275CQRXF.PIPPBP(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG275CQRXF.OptixScope(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG275CQRXF.Mode(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG346CQRFX24:
			return type switch
			{
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24.AI_Vision(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24.AntiMotionBlur(), 
				CommandType.DSC => new GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24.DSC(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24.FreeSync(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24.HDCR(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24.HDR(), 
				CommandType.InputSource => new GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24.InputSource(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24.Mode(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24.OptixScope(), 
				CommandType.PanelResolutionType => new GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24.PanelResolutionType(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24.PIPPBP(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24.RefreshRate(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG346CQRFX24.ScreenSize(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG242RX60N:
			return type switch
			{
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N.AntiMotionBlur(), 
				CommandType.DSC => new GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N.DSC(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N.FreeSync(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N.HDCR(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N.HDR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N.Mode(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N.OptixScope(), 
				CommandType.PanelResolutionType => new GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N.PanelResolutionType(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N.PIPPBP(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N.RefreshRate(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N.ScreenSize(), 
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N.AI_Vision(), 
				CommandType.ECOFriendly => new GamingMonitor.TabPage.Control.OSDBehavior.MPG242RX60N.ECOFriendly(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
			return type switch
			{
				CommandType.AIDualMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16.AI_DualMode(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16.AntiMotionBlur(), 
				CommandType.DSC => new GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16.DSC(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16.FreeSync(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16.HDCR(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16.HDR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16.Mode(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16.OptixScope(), 
				CommandType.PanelResolutionType => new GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16.PanelResolutionType(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16.PIPPBP(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16.RefreshRate(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16.ScreenSize(), 
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MAG272URDFE16.AI_Vision(), 
				_ => null, 
			};
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			return type switch
			{
				CommandType.AIDualMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.AI_DualMode(), 
				CommandType.ImageAntiBlur => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.AntiMotionBlur(), 
				CommandType.DSC => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.DSC(), 
				CommandType.AdaptiveSync => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.FreeSync(), 
				CommandType.HDCR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.HDCR(), 
				CommandType.HDR => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.HDR(), 
				CommandType.CurMode => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.Mode(), 
				CommandType.OptixScope => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.OptixScope(), 
				CommandType.PanelResolutionType => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.PanelResolutionType(), 
				CommandType.PIPPBPOff => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.PIPPBP(), 
				CommandType.RefreshRateHz => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.RefreshRate(), 
				CommandType.ScreenSize => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.ScreenSize(), 
				CommandType.AI_Vision => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.AI_Vision(), 
				CommandType.LocalDimming => new GamingMonitor.TabPage.Control.OSDBehavior.MPG272URDFWE16M.LocalDimming(), 
				_ => null, 
			};
		default:
			switch (type)
			{
			case CommandType.HDR:
				return new HDR_MAG321CURV();
			case CommandType.ImageAntiBlur:
				return new AnitMotionBlur();
			case CommandType.AdaptiveSync:
			case CommandType.FreeSyncStatus:
				return new FreeSync();
			case CommandType.HDCR:
				return new HDCR();
			case CommandType.InputSource:
				return new InputSource();
			case CommandType.PIPPBPOff:
				return new PIPPBP();
			case CommandType.RefreshRateHz:
				return new RefreshRate();
			case CommandType.ResponseTime:
				return new ResponseTime();
			case CommandType.ScreenSize:
				return new ScreenSize();
			default:
				return null;
			}
		}
	}
}
