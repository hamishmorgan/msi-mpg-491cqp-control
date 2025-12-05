using System;
using System.Collections.Generic;
using GamingMonitor.Monitor.Remote.ValueConvert.Model;
using GamingMonitor.MutilLanguage;
using GamingMonitor.TabPage;
using GamingMonitor.TabPage.Profile;
using MonitorControlLibrary;

namespace GamingMonitor.Monitor.Remote;

public class ProfileConvert
{
	public static int DisableMask_Hundreds = 128;

	public static int DisableMask_Tens = 8;

	public static int DisableMask_Units = 2;

	public static int ZeroFill = 240;

	public static string reservedValue = "FFFFF\n";

	private ProfileEditor profileEditor;

	private MonitorCtrlUnit monitorCtrlUnit;

	private static ProfileConvert instance;

	private DeviceCoordinator devCoordinator;

	public static ProfileConvert GetInstance()
	{
		if (instance == null)
		{
			instance = new ProfileConvert();
		}
		return instance;
	}

	public void Init()
	{
		profileEditor = ProfileEditor.GetInstance();
		monitorCtrlUnit = MonitorCtrlUnit.GetInstance();
		devCoordinator = DeviceCoordinator.GetInstance();
	}

	public string GetStandardUserData(MonitorFactory.ModelType model, ProfileInfo info)
	{
		string text = string.Empty;
		try
		{
			List<ProfileInfo> standardProfiles = profileEditor.GetStandardProfiles();
			string monitorStatus = ConvertMonitorNumbers();
			switch (model)
			{
			case MonitorFactory.ModelType.MPG27C:
				text = MPG27C.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MPG27CQ:
			case MonitorFactory.ModelType.MAG271CQR:
			case MonitorFactory.ModelType.MPG27CQ2:
			case MonitorFactory.ModelType.MAG321CQR:
			case MonitorFactory.ModelType.MAG271CQP:
				text = MPG27CQ.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MAG241C:
			case MonitorFactory.ModelType.MAG271C:
			case MonitorFactory.ModelType.MAG241CR:
			case MonitorFactory.ModelType.MAG271CR:
				text = MPG27C.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MAG271R:
			case MonitorFactory.ModelType.MAG271V:
				text = MAG271R.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MAG321CURV:
				text = MAG321CUR.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MPG341CQR:
				text = MPG341CQR.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MPG341CQRV:
				text = MPG341CQRV.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MAG322CQRV:
				text = MAG322CQRV.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MAG274QRF_QD:
				text = MAG274QRF_QD.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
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
			case MonitorFactory.ModelType.MAG272QP:
			case MonitorFactory.ModelType.MAG272CR:
			case MonitorFactory.ModelType.MAG322C:
			case MonitorFactory.ModelType.MAG301CR:
			case MonitorFactory.ModelType.MAG273:
			case MonitorFactory.ModelType.MAG273R:
			case MonitorFactory.ModelType.MAG274:
			case MonitorFactory.ModelType.MAG274R:
			case MonitorFactory.ModelType.MAG274QRF:
			case MonitorFactory.ModelType.MAG272CQP:
			case MonitorFactory.ModelType.MAG322CQP:
			case MonitorFactory.ModelType.MAG274R2:
			case MonitorFactory.ModelType.MAG2742:
				text = MAG272C.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MPG273CQR:
			case MonitorFactory.ModelType.MPG323CQR:
			case MonitorFactory.ModelType.MAG324CP:
			case MonitorFactory.ModelType.MAG301RF:
			case MonitorFactory.ModelType.MAG273R2:
			case MonitorFactory.ModelType.MAG301CR3:
			case MonitorFactory.ModelType.MAG2732:
			case MonitorFactory.ModelType.MAG321QR:
			case MonitorFactory.ModelType.MAG274CP:
			case MonitorFactory.ModelType.MAG281URV:
			case MonitorFactory.ModelType.MPG273CQR_QD:
			case MonitorFactory.ModelType.MAG321QR_QD:
			case MonitorFactory.ModelType.MAG325CQRF_QD:
			case MonitorFactory.ModelType.MAG275CQRF_QD:
				text = MAG273R2.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MAG245R:
			case MonitorFactory.ModelType.MAG275R:
			case MonitorFactory.ModelType.MAG245R2:
			case MonitorFactory.ModelType.MAG275R2:
				text = MAG245R.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MAG270CR:
			case MonitorFactory.ModelType.MAG240CR:
			case MonitorFactory.ModelType.MAG271VCR:
				text = MAG270CR.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.AG321CR:
				text = AG321CR.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MPG343CQR:
			case MonitorFactory.ModelType.AG321CQR:
			case MonitorFactory.ModelType.PAG304CR2:
				text = MPG343CQR.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MPG273CQRX_QD:
			case MonitorFactory.ModelType.MAG273CQR:
			case MonitorFactory.ModelType.MPG341QR:
			case MonitorFactory.ModelType.MPG321QRF_QD:
			case MonitorFactory.ModelType.MPG321UR_QD:
			case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			case MonitorFactory.ModelType.MAG401QR:
			case MonitorFactory.ModelType.MAG275CQRXF:
			case MonitorFactory.ModelType.MEG342C_QD_OLED:
			case MonitorFactory.ModelType.MAG325CQRXF:
			case MonitorFactory.ModelType.MAG323UPF:
			case MonitorFactory.ModelType.MAG274UPF:
			case MonitorFactory.ModelType.MAG322UPF:
			case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
			case MonitorFactory.ModelType.MAG274QRF_QD_E2:
			case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			case MonitorFactory.ModelType.MPG274URF_QD:
			case MonitorFactory.ModelType.MPG275CQRXF:
			case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
			case MonitorFactory.ModelType.MPG345CQR_QD:
				text = MPG341QR.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MPG325CQRXF:
			case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
				text = WithCustomProfileStatus.ConvertValue(info, monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
			case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			case MonitorFactory.ModelType.MPG322URX_QD_OLED:
			case MonitorFactory.ModelType.MPG272URX_QD_OLED:
			case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			case MonitorFactory.ModelType.MAG322URDFE16:
			case MonitorFactory.ModelType.MAG272URDFE16:
			case MonitorFactory.ModelType.MPG346CQRFX24:
			case MonitorFactory.ModelType.MPG274URDFWE16M:
			case MonitorFactory.ModelType.MPG242RX60N:
				text = WithCustomProfileStatusV2.ConvertValue(info, monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
				text = LongCommandConvert.ConvertValue(info, monitorStatus);
				break;
			case MonitorFactory.ModelType.MAG274QRX:
			case MonitorFactory.ModelType.MAG281URF:
				text = MAG281URF.ConvertValue(standardProfiles[0], monitorCtrlUnit.GetCurProfiles(), monitorStatus);
				break;
			}
			return text + reservedValue;
		}
		catch
		{
			text = string.Empty;
			ProfileInfo modeTemplate = PageFactory.GetModeTemplate(PageFactory.ModeType.User, LanguageProvider.FindString(LanguageProvider.ResourceType.Standard), model, devCoordinator.GetUARTVersion());
			string monitorStatus2 = ConvertMonitorNumbers();
			switch (model)
			{
			case MonitorFactory.ModelType.MPG27C:
				text = MPG27C.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MPG27CQ:
			case MonitorFactory.ModelType.MAG271CQR:
			case MonitorFactory.ModelType.MPG27CQ2:
			case MonitorFactory.ModelType.MAG321CQR:
			case MonitorFactory.ModelType.MAG271CQP:
				text = MPG27CQ.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MAG241C:
			case MonitorFactory.ModelType.MAG271C:
			case MonitorFactory.ModelType.MAG241CR:
			case MonitorFactory.ModelType.MAG271CR:
				text = MPG27C.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MAG271R:
			case MonitorFactory.ModelType.MAG271V:
				text = MAG271R.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MAG321CURV:
				text = MAG321CUR.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MPG341CQR:
				text = MPG341CQR.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MPG341CQRV:
				text = MPG341CQRV.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MAG322CQRV:
				text = MAG322CQRV.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MAG274QRF_QD:
				text = MAG274QRF_QD.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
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
			case MonitorFactory.ModelType.MAG272QP:
			case MonitorFactory.ModelType.MAG272CR:
			case MonitorFactory.ModelType.MAG322C:
			case MonitorFactory.ModelType.MAG301CR:
			case MonitorFactory.ModelType.MAG273:
			case MonitorFactory.ModelType.MAG273R:
			case MonitorFactory.ModelType.MAG274:
			case MonitorFactory.ModelType.MAG274R:
			case MonitorFactory.ModelType.MAG274QRF:
			case MonitorFactory.ModelType.MAG272CQP:
			case MonitorFactory.ModelType.MAG322CQP:
			case MonitorFactory.ModelType.MAG274R2:
			case MonitorFactory.ModelType.MAG2742:
				text = MAG272C.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MPG273CQR:
			case MonitorFactory.ModelType.MPG323CQR:
			case MonitorFactory.ModelType.MAG324CP:
			case MonitorFactory.ModelType.MAG301RF:
			case MonitorFactory.ModelType.MAG273R2:
			case MonitorFactory.ModelType.MAG301CR3:
			case MonitorFactory.ModelType.MAG2732:
			case MonitorFactory.ModelType.MAG321QR:
			case MonitorFactory.ModelType.MAG274CP:
			case MonitorFactory.ModelType.MAG281URV:
			case MonitorFactory.ModelType.MPG273CQR_QD:
			case MonitorFactory.ModelType.MAG321QR_QD:
			case MonitorFactory.ModelType.MAG325CQRF_QD:
			case MonitorFactory.ModelType.MAG275CQRF_QD:
				text = MAG273R2.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MAG245R:
			case MonitorFactory.ModelType.MAG275R:
			case MonitorFactory.ModelType.MAG245R2:
			case MonitorFactory.ModelType.MAG275R2:
				text = MAG245R.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MAG270CR:
			case MonitorFactory.ModelType.MAG240CR:
			case MonitorFactory.ModelType.MAG271VCR:
				text = MAG270CR.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.AG321CR:
				text = AG321CR.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MPG343CQR:
			case MonitorFactory.ModelType.AG321CQR:
			case MonitorFactory.ModelType.PAG304CR2:
				text = MPG343CQR.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MPG273CQRX_QD:
			case MonitorFactory.ModelType.MAG273CQR:
			case MonitorFactory.ModelType.MPG341QR:
			case MonitorFactory.ModelType.MPG321QRF_QD:
			case MonitorFactory.ModelType.MPG321UR_QD:
			case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			case MonitorFactory.ModelType.MAG401QR:
			case MonitorFactory.ModelType.MAG275CQRXF:
			case MonitorFactory.ModelType.MEG342C_QD_OLED:
			case MonitorFactory.ModelType.MAG325CQRXF:
			case MonitorFactory.ModelType.MAG323UPF:
			case MonitorFactory.ModelType.MAG274UPF:
			case MonitorFactory.ModelType.MAG322UPF:
			case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
			case MonitorFactory.ModelType.MAG274QRF_QD_E2:
			case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			case MonitorFactory.ModelType.MPG274URF_QD:
			case MonitorFactory.ModelType.MPG275CQRXF:
			case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
			case MonitorFactory.ModelType.MPG345CQR_QD:
				text = MPG341QR.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MPG325CQRXF:
			case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
				text = WithCustomProfileStatus.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
			case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			case MonitorFactory.ModelType.MPG322URX_QD_OLED:
			case MonitorFactory.ModelType.MPG272URX_QD_OLED:
			case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			case MonitorFactory.ModelType.MAG322URDFE16:
			case MonitorFactory.ModelType.MAG272URDFE16:
			case MonitorFactory.ModelType.MPG346CQRFX24:
			case MonitorFactory.ModelType.MPG274URDFWE16M:
			case MonitorFactory.ModelType.MPG242RX60N:
				text = WithCustomProfileStatusV2.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
				text = LongCommandConvert.ConvertValue(modeTemplate, monitorStatus2);
				break;
			case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
				text = ((devCoordinator.GetUARTVersion() < 21) ? MPG341QR.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2) : MPG321URX_QD_OLED.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2));
				break;
			case MonitorFactory.ModelType.MAG274QRX:
			case MonitorFactory.ModelType.MAG281URF:
				text = MAG281URF.ConvertValue(modeTemplate, monitorCtrlUnit.GetCurProfiles(), monitorStatus2);
				break;
			}
			return text + reservedValue;
		}
	}

	private string ConvertMonitorNumbers()
	{
		string empty = string.Empty;
		int monitors = devCoordinator.GetMonitors();
		string text = empty + Convert.ToByte(monitors).ToString("X2");
		monitors = devCoordinator.GetMonitorIndex();
		return text + Convert.ToByte(monitors).ToString("X2");
	}
}
