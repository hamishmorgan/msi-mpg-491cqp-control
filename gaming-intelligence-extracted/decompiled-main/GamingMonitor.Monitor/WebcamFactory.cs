using System.Collections.Generic;
using DirectShowLib;
using MonitorControlLibrary;

namespace GamingMonitor.Monitor;

internal class WebcamFactory
{
	private static List<MonitorFactory.ModelType> supportFaceList = new List<MonitorFactory.ModelType>
	{
		MonitorFactory.ModelType.MPG341CQR,
		MonitorFactory.ModelType.MPG341CQRV
	};

	private static List<MonitorFactory.ModelType> supportAmbientLightList = new List<MonitorFactory.ModelType>
	{
		MonitorFactory.ModelType.MPG341CQR,
		MonitorFactory.ModelType.MPG341CQRV
	};

	private static List<string> supportDevList = new List<string> { "VID_5986&PID_211C" };

	public static Dictionary<string, int> devIdxDictionary = new Dictionary<string, int>();

	public static bool CheckSupprtModel(MonitorFactory.ModelType model)
	{
		foreach (MonitorFactory.ModelType supportFace in supportFaceList)
		{
			if (supportFace == model)
			{
				return true;
			}
		}
		return false;
	}

	public static List<string> RefreshWebcamDevices()
	{
		List<string> list = new List<string>();
		DsDevice[] webcamDevices = DsVideoDeviceHelper.getWebcamDevices();
		int num = 0;
		DsDevice[] array = webcamDevices;
		foreach (DsDevice dsDevice in array)
		{
			foreach (string supportDev in supportDevList)
			{
				if (dsDevice.DevicePath.ToUpperInvariant().IndexOf(supportDev.ToUpperInvariant()) > 0 && !devIdxDictionary.ContainsKey(dsDevice.DevicePath))
				{
					devIdxDictionary.Add(dsDevice.DevicePath, num);
				}
			}
			num++;
		}
		foreach (KeyValuePair<string, int> item in devIdxDictionary)
		{
			list.Add(item.Key);
		}
		return list;
	}

	public static int GetDeviceIdx(string path)
	{
		return devIdxDictionary[path];
	}

	public static bool IsSupportFaceRec(MonitorFactory.ModelType model)
	{
		foreach (MonitorFactory.ModelType supportFace in supportFaceList)
		{
			if (supportFace == model)
			{
				List<string> list = RefreshWebcamDevices();
				if (list != null && list.Count != 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsSupportAmbientLight(MonitorFactory.ModelType model)
	{
		foreach (MonitorFactory.ModelType supportAmbientLight in supportAmbientLightList)
		{
			if (supportAmbientLight == model)
			{
				List<string> list = RefreshWebcamDevices();
				if (list != null && list.Count != 0)
				{
					return true;
				}
			}
		}
		return false;
	}
}
