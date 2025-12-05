using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

namespace GamingMonitor.Monitor.Remote;

public class Package
{
	public enum AppVersionType
	{
		None = 0,
		MPG27C_NoAspectRatio = 1,
		MPG27C_AspectRatio = 2,
		MPG27CQ = 3,
		MAG241C = 4,
		MAG271C = 5,
		MAG241CR = 6,
		MAG271CR = 7,
		MPG27CQ2 = 8,
		MAG271CQR = 9,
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
		StandardFunc = 39,
		ECOMode = 40,
		MAG274V48 = 41,
		CrosshairAckStatus = 42,
		MysticLightV2 = 43,
		MysticLightV3 = 44,
		PanelTypeV4 = 45,
		AIMenuV5 = 46,
		GI4 = 47
	}

	public enum ConnectType
	{
		None,
		ClientSearch,
		ServerACKSearch,
		ClientConnect,
		ServerACKConnect,
		ServerACKConnectPaired,
		ServerAcceptConnect,
		ClientRemote,
		ServerRemoteACK,
		ClientCheckConnected,
		ServerCheckConnected,
		ClientAliveAck,
		ServerAliveCheck,
		ClientAliveCheck,
		ServerAckStatus,
		ClientSendCheckCommand,
		ServerNotAcceptConnect,
		ServerAckProfileDone,
		ServerAckNoneProfile,
		ServerDeviceChanged,
		ServerDeviceChangeDone,
		ServerNonDeviceActive,
		ServerProfileChanged,
		ServerWaitFreeSyncStatus,
		ServerWaitFreeSyncStatusDone,
		RemoteServerDeviceChangeDone,
		ClientLEDModeChange,
		ClientLEDDeviceChange,
		ServerLEDModeChangeAck,
		ServerLEDDeviceChangeDone,
		ServerLEDDeviceLost,
		ClientStartLEDRemote,
		ServerAckLEDStatus,
		ServerAckAlive,
		ServerAckDCStatus,
		ServerWaitPIPPBPModeChanged,
		ClientAskStatus
	}

	public string CurAppVersion = string.Empty;

	public string CurUARTVersion = string.Empty;

	public string CurDeviceName = string.Empty;

	public string CurPinCode = string.Empty;

	public string CurConnectType = string.Empty;

	public string CurCommandType = string.Empty;

	public string CurCommandValue = string.Empty;

	public Dictionary<string, string> PairedList = new Dictionary<string, string>();

	public string rdata = string.Empty;

	private string fileName = AppSetting.AppDataFolder + "\\Setting.xml";

	public int Command;

	public string ColorBarIndex = string.Empty;

	public string LEDNumber = string.Empty;

	private static Package instance;

	private DeviceCoordinator devCoordinator = DeviceCoordinator.GetInstance();

	public static Package GetInstance()
	{
		if (instance == null)
		{
			instance = new Package();
		}
		return instance;
	}

	public int GetCurrentUARTVersion()
	{
		return devCoordinator.GetUARTVersion();
	}

	public int GetCurrentAppVersion()
	{
		devCoordinator.GetCurrentModel();
		return 47;
	}

	public int AnalysisCommandType_TCP(byte[] data)
	{
		try
		{
			return Convert.ToInt32(Encoding.UTF8.GetString(data).Split(new char[1] { '\n' })[4]);
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public int AnalysisMessage_TCP(byte[] data)
	{
		try
		{
			string[] array = Encoding.UTF8.GetString(data).Split(new char[1] { '\n' });
			if (!array[0].Equals("@FF"))
			{
				CurAppVersion = array[1];
			}
			if (!array[1].Equals("@FF"))
			{
				CurUARTVersion = array[1];
			}
			if (!array[2].Equals("@FF"))
			{
				CurDeviceName = array[2];
			}
			if (!array[3].Equals("@FF"))
			{
				CurPinCode = array[3];
			}
			if (!array[4].Equals("@FF"))
			{
				CurConnectType = array[4];
			}
			if (!array[5].Equals("@FF"))
			{
				CurCommandType = array[5];
			}
			if (!array[6].Equals("@FF"))
			{
				CurCommandValue = array[6];
			}
			return 0;
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public int AnalysisMessage_UDP(byte[] data)
	{
		try
		{
			rdata = string.Empty;
			string[] array = Encoding.UTF8.GetString(data).Split(new char[1] { '\n' });
			for (int i = 0; i < array.Count() - 1; i++)
			{
				rdata = rdata + array[i] + " ";
			}
			return int.Parse(array[0]);
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public string CreatePinCode()
	{
		Random random = new Random();
		string text = string.Empty;
		for (int i = 0; i < 6; i++)
		{
			text += random.Next(0, 9);
		}
		return text;
	}

	public void SavePairedList()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		try
		{
			XmlDocument val = new XmlDocument();
			XmlElement val2 = val.CreateElement("PairedList");
			((XmlNode)val).AppendChild((XmlNode)(object)val2);
			foreach (KeyValuePair<string, string> paired in PairedList)
			{
				XmlElement val3 = val.CreateElement("Client");
				val3.SetAttribute("ID", paired.Key);
				val3.SetAttribute("PinCode", paired.Value);
				((XmlNode)val2).AppendChild((XmlNode)(object)val3);
			}
			val.Save(fileName);
		}
		catch
		{
		}
	}

	public void LoadPairedList()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		try
		{
			if (!File.Exists(fileName))
			{
				return;
			}
			XmlDocument val = new XmlDocument();
			val.Load(fileName);
			foreach (XmlElement childNode in ((XmlNode)(XmlElement)((XmlNode)val).SelectSingleNode("PairedList")).ChildNodes)
			{
				XmlElement val2 = childNode;
				PairedList.Add(val2.GetAttribute("ID"), val2.GetAttribute("PinCode"));
			}
		}
		catch
		{
		}
	}

	private void CreateXmlFile(XmlDocument xml)
	{
		XmlElement val = xml.CreateElement("PairedList");
		((XmlNode)xml).AppendChild((XmlNode)(object)val);
		xml.Save("Setting.xml");
	}

	public bool CheckDevicePaired()
	{
		if (PairedList.ContainsKey(CurDeviceName))
		{
			CurPinCode = PairedList[CurDeviceName];
			return true;
		}
		return false;
	}
}
