using DirectShowLib;

namespace GamingMonitor.Monitor;

internal class DsVideoDeviceHelper
{
	private DsVideoDeviceHelper()
	{
	}

	public static DsDevice[] getWebcamDevices()
	{
		try
		{
			return DsDevice.GetDevicesOfCat(FilterCategory.VideoInputDevice);
		}
		catch
		{
		}
		return null;
	}

	public static int getWebcamDeviceIndex(string devName)
	{
		int num = -1;
		try
		{
			DsDevice[] devicesOfCat = DsDevice.GetDevicesOfCat(FilterCategory.VideoInputDevice);
			foreach (DsDevice dsDevice in devicesOfCat)
			{
				num++;
				if (dsDevice.Name == devName)
				{
					return num;
				}
				dsDevice.Dispose();
			}
		}
		catch
		{
		}
		return num;
	}
}
