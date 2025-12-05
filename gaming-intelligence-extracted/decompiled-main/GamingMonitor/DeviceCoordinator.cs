using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using GamingMonitor.Helper;
using MonitorControlLibrary;
using MonitorControlLibrary.Helper;

namespace GamingMonitor;

public class DeviceCoordinator
{
	public enum UARTVersionType
	{
		InitialMonitorMode = 0,
		AspectRatio_FW16 = 16,
		FreeSyncStatus_RefreshRate_FW17 = 17,
		FreeSyncNonDisable_FW19 = 19,
		MonitorsRGBMode_48 = 48,
		ECOSwitch_49 = 49,
		ECOMonitorMode_51 = 51,
		LocalDimming_54 = 54,
		PremiumColor_56 = 56,
		RTC58 = 58,
		AIfunction_59 = 59,
		ECOMonitorMode_NewScreenSizeItem_61 = 61,
		PremiumColor_NewScreenSizeItem_66 = 66,
		OLED_NewScreenSizeItem_69 = 69
	}

	public enum DeviceSelectStatus
	{
		Local,
		Remote
	}

	public enum DeviceInitRefreshStatus
	{
		None,
		Refresh
	}

	private DeviceSelectStatus deviceSelectStatus;

	private object devSelLock = new object();

	private static DeviceCoordinator instance;

	private MonitorUnit monitorUnit;

	private DeviceUnit devUnit;

	private HttpUnit httpUnit;

	private Dictionary<int, int> MonitorDeviceDictionary = new Dictionary<int, int>();

	private Dictionary<int, int> RevMonitorDeviceDictionary = new Dictionary<int, int>();

	private Dictionary<int, int> LEDDeviceDIctionary = new Dictionary<int, int>();

	private List<int> deviceModelList = new List<int>();

	private int curSelecedMonitor;

	private bool testTriggle;

	private string curBarCode = string.Empty;

	private DeviceInitRefreshStatus devInitRefreshStatus;

	private int tempIndex;

	private int selectTempIndex;

	public event EventHandler OnInitialDone;

	public event EventHandler OnGetModelFail;

	public void SetDevInitRefreshStatus(DeviceInitRefreshStatus status)
	{
		Console.WriteLine("DevInitRefreshStatus: " + status);
		devInitRefreshStatus = status;
	}

	public DeviceInitRefreshStatus GetDevInitRefreshStatus()
	{
		Console.WriteLine("GetDevInitRefreshStatus: " + devInitRefreshStatus);
		return devInitRefreshStatus;
	}

	public static DeviceCoordinator GetInstance()
	{
		if (instance == null)
		{
			instance = new DeviceCoordinator();
		}
		return instance;
	}

	public void Test()
	{
		if (!testTriggle)
		{
			devUnit.InitSuccess();
			testTriggle = true;
		}
		else
		{
			devUnit.InitFail();
			testTriggle = false;
		}
	}

	public void Init()
	{
		monitorUnit = MonitorUnit.GetInstance();
		devUnit = new DeviceUnit();
		devUnit.OnInitialDone += devUnit_OnInitialDone;
		devUnit.OnGetModelFail += devUnit_OnGetModelFail;
		devUnit.Start();
		httpUnit = new HttpUnit();
		httpUnit.OnCheckDone += httpUnit_OnCheckDone;
		httpUnit.Start();
	}

	private void devUnit_OnGetModelFail(object sender, EventArgs e)
	{
		if (this.OnGetModelFail != null)
		{
			this.OnGetModelFail(null, null);
		}
	}

	private void httpUnit_OnCheckDone(object sender, EventArgs e)
	{
		if ((bool)sender)
		{
			return;
		}
		if (!RegistryUnit.GetRegisterEnabled())
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				MSIReminderLauncher.Launch(AppSetting.GetBarCode());
			});
			RegistryUnit.SetRegisterEnabled();
		}
		httpUnit.SendBarCode();
	}

	public void Dispose()
	{
		try
		{
			devUnit.Dispose();
			httpUnit.Dispose();
		}
		catch (Exception)
		{
		}
	}

	public void ChangeStatus(bool isChanged)
	{
		devUnit.ChangeStatus(isChanged);
	}

	public List<int> GetModeList()
	{
		return deviceModelList;
	}

	public int GetCurrentModel()
	{
		int num = GetMonitorIndex();
		if (num > deviceModelList.Count)
		{
			num = 0;
		}
		try
		{
			tempIndex = deviceModelList[num];
			return deviceModelList[num];
		}
		catch (Exception ex)
		{
			MonitorControlLibrary.Helper.LogHelper.ConsoleLog("GetCurrentModel error:" + ex.Message + " stackTrace:" + ex.StackTrace);
			return tempIndex;
		}
	}

	public int GetSelectedModel(int index)
	{
		try
		{
			if (RevMonitorDeviceDictionary.ContainsKey(index))
			{
				selectTempIndex = deviceModelList[RevMonitorDeviceDictionary[index]];
				return deviceModelList[RevMonitorDeviceDictionary[index]];
			}
			selectTempIndex = deviceModelList[GetMonitorIndex()];
			return deviceModelList[GetMonitorIndex()];
		}
		catch
		{
			return selectTempIndex;
		}
	}

	public bool CheckSelectedIndexIsSupport(int index)
	{
		foreach (int value in Enum.GetValues(typeof(MonitorFactory.ModelType)))
		{
			if (value == monitorUnit.GetMonitorModelList()[index])
			{
				return true;
			}
		}
		return false;
	}

	public int GetMonitors()
	{
		return deviceModelList.Count();
	}

	public int GetUARTVersion()
	{
		try
		{
			if (MonitorDeviceDictionary != null && MonitorDeviceDictionary.ContainsKey(GetMonitorIndex()))
			{
				return monitorUnit.GetUARTVersion(MonitorDeviceDictionary[GetMonitorIndex()]);
			}
			return 0;
		}
		catch
		{
			return 0;
		}
	}

	public void SelectMonitor(int index)
	{
		curSelecedMonitor = index;
	}

	public int GetMonitorIndex()
	{
		return curSelecedMonitor;
	}

	public int GetRealDeviceIndex()
	{
		try
		{
			if (MonitorDeviceDictionary != null && MonitorDeviceDictionary.ContainsKey(GetMonitorIndex()))
			{
				return MonitorDeviceDictionary[GetMonitorIndex()];
			}
			return 0;
		}
		catch
		{
			return 0;
		}
	}

	public void ChangeMonitor(int index)
	{
		try
		{
			if (MonitorDeviceDictionary != null && MonitorDeviceDictionary.ContainsKey(index))
			{
				devUnit.SelectMonitor(MonitorDeviceDictionary[index]);
			}
		}
		catch
		{
		}
	}

	public void RemoteChangeMonitor(int index)
	{
		ChangeDeviceSelectStatus();
		try
		{
			if (MonitorDeviceDictionary != null && MonitorDeviceDictionary.ContainsKey(index))
			{
				devUnit.SelectMonitor(MonitorDeviceDictionary[index]);
			}
		}
		catch
		{
		}
	}

	public void InitialSDK()
	{
		devUnit.SettingChange(DeviceUnit.DeviceStatus.Initial);
	}

	public void ReleaseSDK()
	{
		devUnit.SettingChange(DeviceUnit.DeviceStatus.Release);
	}

	public bool IsDllInitial()
	{
		if (devUnit.GetDllStatus() == DeviceUnit.DeviceStatus.Initial)
		{
			return true;
		}
		return false;
	}

	private void devUnit_OnInitialDone(object sender, EventArgs e)
	{
		MonitorControlLibrary.Helper.LogHelper.ConsoleLog("devUnit_OnInitialDone Start");
		MonitorDeviceDictionary.Clear();
		RevMonitorDeviceDictionary.Clear();
		LEDDeviceDIctionary.Clear();
		deviceModelList.Clear();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (int monitorModel in monitorUnit.GetMonitorModelList())
		{
			if (monitorModel != -1)
			{
				foreach (object value in Enum.GetValues(typeof(MonitorFactory.ModelType)))
				{
					if (!value.ToString().Contains("Temp") && monitorModel == (int)value)
					{
						MonitorDeviceDictionary.Add(num, num3);
						RevMonitorDeviceDictionary.Add(num3, num);
						deviceModelList.Add(monitorModel);
						if (CheckSupportLED(monitorModel))
						{
							LEDDeviceDIctionary.Add(num, num2);
							num2++;
						}
						num++;
						break;
					}
				}
			}
			num3++;
		}
		if (deviceModelList.Count == 0)
		{
			if (this.OnGetModelFail != null)
			{
				this.OnGetModelFail(null, null);
			}
			return;
		}
		int num4 = 0;
		num4 = ((sender == null) ? GetRealDeviceIndex() : ((int)sender));
		curBarCode = monitorUnit.GetBarCode(num4);
		AppSetting.SetBarCode(curBarCode);
		httpUnit.CheckBarCode();
		if (this.OnInitialDone != null)
		{
			this.OnInitialDone(null, null);
		}
	}

	public DeviceSelectStatus GetDeviceSelectStatus()
	{
		return deviceSelectStatus;
	}

	public void ClearDeviceSelectStatus()
	{
		lock (devSelLock)
		{
			deviceSelectStatus = DeviceSelectStatus.Local;
		}
	}

	private void ChangeDeviceSelectStatus()
	{
		lock (devSelLock)
		{
			deviceSelectStatus = DeviceSelectStatus.Remote;
		}
	}

	public string GetPanelName()
	{
		return monitorUnit.GetPanelName(MonitorDeviceDictionary[GetMonitorIndex()]);
	}

	public string GetFWVersion()
	{
		return monitorUnit.GetFWVersion(MonitorDeviceDictionary[GetMonitorIndex()]);
	}

	public string GetBarCode()
	{
		return curBarCode;
	}

	public int GetLEDDeviceIndex(int index)
	{
		if (LEDDeviceDIctionary.ContainsKey(index))
		{
			return LEDDeviceDIctionary[index];
		}
		return -1;
	}

	public int GetSupportDeviceIndex(int index)
	{
		if (deviceModelList.Count > index && index != -1)
		{
			return deviceModelList[index];
		}
		return -1;
	}

	private bool CheckSupportLED(int monitorIndex)
	{
		switch ((MonitorFactory.ModelType)monitorIndex)
		{
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MAG251RX:
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272R:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG322CR:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			return true;
		default:
			return false;
		}
	}
}
