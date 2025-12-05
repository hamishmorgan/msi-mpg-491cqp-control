using System.Collections.Generic;

namespace MonitorControlLibrary.Helper;

public class MonitorHelper
{
	public static List<string> MonitorModel = new List<string>
	{
		"MSI MPG27C", "MSI MPG27CQ", "MSI MAG241C", "MSI MAG271C", "MSI MAG241CR", "MSI MAG271CR", "MSI MPG27CQ2", "MSI MAG271CQR", "MSI MAG321CQR", "MAG271R",
		"MAG271V", "MSI MAG321CURV", "MAG322CQRV", "MSI MPG341CQR", "MSI MAG271CQP", "MSI MAG272C", "MSI MAG272CR", "MSI MAG272CRX", "MPG341CQRV", "MSI MAG272",
		"MSI MAG272QR", "MSI MAG272QP", "MSI MAG272R", "MSI MAG272CQR", "MSI MAG271QR", "MSI MAG322CQR", "MSI MAG322CR", "MSI MAG322C", "MSI MAG270CR", "MSI MAG251RX",
		"MSI MAG240CR", "MSI MAG301CR", "MSI MAG273", "MSI MAG273R", "MSI MAG274", "MSI MAG274R", "MSI MAG271VCR", "MSI MAG274QRF", "MAG274QRF-QD", "AG321CQR",
		"AG321CR", "MPG343CQR", "MAG272CQP", "MAG322CQP", "PAG304CR2", "MAG245R", "MAG275R", "MAG301CR3", "MAG274R2", "MAG273R2",
		"MAG2732", "MAG301RF", "MPG323CQR", "MPG273CQR", "MPG341QR", "MAG324CP", "MAG245R2", "MAG321QR", "MAG275R2", "MAG274CP",
		"MPG321QRF-QD", "MPG321UR-QD", "MPG321QRF", "MPG321UR", "MAG281URF", "MAG281URV", "MPG273CQRX-QD", "MAG274QRX", "MPG273CQR-QD", "MAG273CQR",
		"MAG401QR", "MAG321QR-QD", "MEG 342C", "MEG342C QD-OLED", "MAG325CQRF-QD", "MAG 325CQRF-QD", "MAG275CQRF-QD", "MAG 275CQRF-QD", "MAG 274UPF", "MAG274UPF",
		"MAG 325CQRX", "MAG325CQRX", "MAG 275CQRX", "MAG275CQRX", "MAG 323UPF", "MAG323UPF", "MAG274QRF QD E2", "MAG274Q QD E2", "MAG 341C OLED", "MAG341C OLED",
		"MPG491C OLED", "MPG 491C OLED", "MSI MAG322UPF", "MAG322UPF", "MAG 322UPF", "MPG274URF QD", "MPG 274URF QD", "MPG271QX OLED", "MPG 271QX OLED", "MPG321UX OLED",
		"MPG 321UX OLED", "MAG274QRF QD E2 MONSTER HUNTER EDITION", "MPG341CX OLED", "MPG 275CQRXF", "MAG275C QD E2", "MPG 345CQR QD", "MAG325C QD E2", "MPG 325CQRXF", "MPG491CX OLED", "MPG321CX OLED",
		"MPG321UX OLED", "MPG322UX OLED", "MPG272UX OLED", "MAG 272URDF", "MAG 322URDF", "MPG 274U E16M"
	};

	private static List<string> supportDevList = new List<string> { "VID_0416&PID_5020", "VID_1038&PID_1126", "VID_1462&PID_3FA4", "VID_1462&PID_3FA3" };

	private static object lockObj = new object();

	private static bool IsDeviceDetected = false;

	private static string CurrentDeviceName = string.Empty;

	private static int CurrentDeviceNumber = -1;

	private static int tempNumber = 0;

	private static object deviceLockObj = new object();

	public static void Initialize()
	{
		SetDetected(FindDevice());
		CurrentDeviceNumber = tempNumber;
	}

	public static bool CheckDeviceChanged()
	{
		lock (deviceLockObj)
		{
			bool detected = false;
			if (FindDevice())
			{
				detected = true;
			}
			SetDetected(detected);
			if (CurrentDeviceNumber != tempNumber)
			{
				CurrentDeviceNumber = tempNumber;
				return true;
			}
			return false;
		}
	}

	public static bool IsDetected()
	{
		return IsDeviceDetected;
	}

	public static string GetDeviceName()
	{
		return CurrentDeviceName;
	}

	public static int GetDeviceNumber()
	{
		return CurrentDeviceNumber;
	}

	private static void SetDetected(bool bDetected)
	{
		if (IsDeviceDetected == bDetected)
		{
			return;
		}
		lock (lockObj)
		{
			IsDeviceDetected = bDetected;
		}
	}

	private static bool FindDevice()
	{
		List<string> devicePathList = MonitorDeviceHelper.GetDevicePathList();
		tempNumber = 0;
		CurrentDeviceName = string.Empty;
		if (devicePathList == null || devicePathList.Count == 0)
		{
			return false;
		}
		foreach (string item in devicePathList)
		{
			foreach (string supportDev in supportDevList)
			{
				if (!string.IsNullOrEmpty(item) && item.ToUpperInvariant().IndexOf(supportDev.ToUpperInvariant()) >= 0)
				{
					tempNumber++;
					CurrentDeviceName = supportDev;
					RegistryHelper.SetDeviceName(CurrentDeviceName);
					break;
				}
			}
		}
		if (!string.IsNullOrEmpty(CurrentDeviceName))
		{
			return true;
		}
		return false;
	}
}
