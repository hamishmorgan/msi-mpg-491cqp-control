using System.Collections.Generic;
using MonitorControlLibrary.Helper;
using MonitorControlLibrary.Interface;

namespace MonitorControlLibrary;

public class MonitorFactory
{
	public enum ModelType
	{
		None = -1,
		MPG27C = 0,
		MPG27CQ = 1,
		MAG241C = 2,
		MAG271C = 3,
		MAG241CR = 4,
		MAG271CR = 5,
		MAG271CQR = 6,
		MPG27CQ2 = 9,
		MAG321CQR = 10,
		MAG321CURV = 11,
		MAG271R = 12,
		MAG322CQRV = 13,
		MPG341CQR = 14,
		MAG271V = 16,
		MPG341CQRV = 17,
		MAG251RX = 18,
		MAG271QR = 19,
		MAG272CRX = 20,
		MAG272CQR = 21,
		MAG272R = 22,
		MAG272QR = 23,
		MAG322CQR = 24,
		MAG322CR = 26,
		MAG272C = 27,
		MAG272 = 28,
		MAG270CR = 29,
		MAG271CQP = 30,
		MAG272QP = 31,
		MAG272CR = 32,
		MAG322C = 33,
		MAG301CR = 34,
		MAG273 = 36,
		MAG273R = 37,
		MAG240CR = 38,
		MAG274 = 41,
		MAG274R = 42,
		MPG273CQR = 43,
		MPG273CQRX_QD = 44,
		MPG323CQR = 45,
		MAG271VCR = 48,
		MAG273CQR = 49,
		MPG343CQR = 50,
		MAG274QRF = 52,
		MAG274QRF_QD = 53,
		AG321CR = 54,
		AG321CQR = 55,
		MAG324CP = 56,
		PAG304CR2 = 58,
		MAG272CQP = 60,
		MAG322CQP = 61,
		MAG301RF = 62,
		MAG245R = 63,
		MAG275R = 64,
		MPG341QR = 65,
		MAG273R2 = 66,
		MAG301CR3 = 67,
		MAG274R2 = 68,
		MAG2742 = 69,
		MPG321QRF_QD = 70,
		MPG321UR_QD = 71,
		MAG2732 = 72,
		MAG321QR = 75,
		MAG274QRX = 76,
		MAG245R2 = 77,
		MAG275R2 = 78,
		MAG274CP = 79,
		MAG281URF = 80,
		MAG281URV = 81,
		MPG273CQR_QD = 82,
		MPG321UR_QD_Xbox_Edition = 83,
		MAG401QR = 91,
		MAG321QR_QD = 94,
		MAG275CQRXF = 95,
		MEG342C_QD_OLED = 96,
		MAG325CQRXF = 97,
		MAG325CQRF_QD = 98,
		MAG275CQRF_QD = 99,
		MAG323UPF = 100,
		MAG274UPF = 101,
		MAG322UPF = 104,
		MAG341CQP_QD_OLED = 105,
		MAG274QRF_QD_E2 = 106,
		MPG491CQP_QD_OLED = 107,
		MPG274URF_QD = 109,
		MPG271QRX_QD_OLED = 110,
		MPG321URX_QD_OLED = 111,
		MPG275CQRXF = 114,
		MPG325CQRXF = 115,
		MPG341CQPX_QD_OLED = 117,
		MAG274QRF_QD_E2_MH = 118,
		MAG275CQRF_QD_E2 = 119,
		MPG345CQR_QD = 120,
		MAG325CQRF_QD_E2 = 123,
		MPG491CQPX_QD_OLED = 124,
		MPG321CURX_QD_OLED = 125,
		MPG322URX_QD_OLED = 126,
		MPG272URX_QD_OLED = 127,
		MPG321URXW_QD_OLED = 128,
		MAG322URDFE16 = 129,
		MAG272URDFE16 = 130,
		MPG346CQRFX24 = 131,
		MPG274URDFWE16M = 132,
		MPG242RX60N = 134,
		MPG271QR_QD_OLED_X50 = 135
	}

	private enum MonitorType
	{
		None,
		Nuvoton
	}

	private static Dictionary<string, MonitorType> DeviceInfoDictionary;

	private static MonitorType curMonitorType;

	static MonitorFactory()
	{
		DeviceInfoDictionary = new Dictionary<string, MonitorType>
		{
			{
				"VID_0416&PID_5020",
				MonitorType.Nuvoton
			},
			{
				"VID_1038&PID_1126",
				MonitorType.Nuvoton
			},
			{
				"VID_1462&PID_3FA4",
				MonitorType.Nuvoton
			},
			{
				"VID_1462&PID_3FA3",
				MonitorType.Nuvoton
			}
		};
		curMonitorType = MonitorType.None;
		MonitorHelper.Initialize();
	}

	public static IMonitor newInstance()
	{
		string deviceName = MonitorHelper.GetDeviceName();
		curMonitorType = InitMonitorType(MonitorHelper.GetDeviceName());
		LogHelper.ConsoleLog("newInstance device name" + deviceName);
		if (GetMonitorType() == MonitorType.Nuvoton)
		{
			return new MonitorControl();
		}
		return null;
	}

	private static MonitorType InitMonitorType(string deviceName)
	{
		foreach (KeyValuePair<string, MonitorType> item in DeviceInfoDictionary)
		{
			if (item.Key.ToLower() == deviceName.ToLower())
			{
				return item.Value;
			}
		}
		return MonitorType.None;
	}

	private static MonitorType GetMonitorType()
	{
		return curMonitorType;
	}
}
