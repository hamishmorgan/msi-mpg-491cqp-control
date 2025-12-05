using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using GamingMonitor.Helper;
using GamingMonitor.Message;
using GamingMonitor.Monitor.MysticLight;
using GamingMonitor.Monitor.Remote.TCP;
using GamingMonitor.Monitor.Remote.UDP;
using MonitorControlLibrary;

namespace GamingMonitor.Monitor.Remote;

public class Unit
{
	public delegate void Remote_OnRemote(int Cmd, int value);

	public enum SystemStatus
	{
		InitDone,
		OnStartUp
	}

	public enum RemoteStatus
	{
		None,
		Send,
		Check
	}

	private UDPClient udpClient;

	private TCPServer tcpServer;

	private TCPSession tcpSession;

	private string currentUserName = Environment.UserName;

	private bool isTCPConnected;

	private string LEDtype = string.Empty;

	private bool isCanBeRemoted = true;

	private DispatcherTimer DetectClientTimer = new DispatcherTimer();

	private bool checkLEDAlive;

	public static bool allColorEnable;

	private Thread TCPReceiveThread;

	private bool isReceiveRunning = true;

	private AutoResetEvent receiveResetEvent = new AutoResetEvent(initialState: false);

	private Package package;

	private static Unit instance;

	private ProfileConvert profileConvert;

	private Thread TCPWriteThread;

	private bool isWriteRunning = true;

	private object writeLockObj = new object();

	private Package.ConnectType curConnectType;

	private CommandType curCommandType;

	private string curCommandValue = string.Empty;

	private bool needCheckCmd;

	private object checkCmdObj = new object();

	private MonitorCtrlUnit monitorCtrlUnit;

	private RemoteStatus status;

	private DeviceCoordinator deviceCoordinator;

	private AutoResetEvent pincodeResetEvent = new AutoResetEvent(initialState: false);

	private object pincodeLock = new object();

	private bool pincodeAccepted;

	private Sender LEDSender;

	private Receiver LEDReceiver;

	private GamingMonitor.Monitor.MysticLight.Unit LEDUnit;

	private Thread WriteQueueThread;

	private Thread ReceiveQueueThread;

	private bool isQueueThreadRunning = true;

	private object writequeuelock = new object();

	private object receivequeuelock = new object();

	private Queue<byte[]> writeQueue;

	private Queue<byte[]> receiveQueue;

	private bool DCInstalled;

	private object sysStatusObj = new object();

	private SystemStatus sysStatus = SystemStatus.OnStartUp;

	private int writeCount;

	public event Remote_OnRemote OnRemote;

	public event EventHandler ShowPinCodeEvent;

	public event EventHandler ClosePinCodeEvent;

	public static Unit GetInstance()
	{
		if (instance == null)
		{
			instance = new Unit();
		}
		return instance;
	}

	public void Init()
	{
		package = Package.GetInstance();
		package.LoadPairedList();
		receiveQueue = new Queue<byte[]>();
		LEDtype = CheckLEDType();
		DetectClientTimer.Interval = TimeSpan.FromSeconds(10.0);
		DetectClientTimer.Tick += DetectClientTimer_Tick;
		isReceiveRunning = true;
		TCPReceiveThread = new Thread(Run_Receive);
		TCPReceiveThread.IsBackground = true;
		TCPReceiveThread.Start();
		isWriteRunning = true;
		isQueueThreadRunning = true;
		ReceiveQueueThread = new Thread(Run_Queue);
		ReceiveQueueThread.IsBackground = true;
		ReceiveQueueThread.Start();
		deviceCoordinator = DeviceCoordinator.GetInstance();
		monitorCtrlUnit = MonitorCtrlUnit.GetInstance();
		profileConvert = ProfileConvert.GetInstance();
		profileConvert.Init();
		LEDSender = Sender.GetInstance();
		LEDReceiver = Receiver.GetInstance();
		LEDReceiver.OnInitialize += LEDReceiver_OnInitialize;
		LEDReceiver.OnRelease += LEDReceiver_OnRelease;
		LEDReceiver.OnSwitch += LEDReceiver_OnSwitch;
		LEDReceiver.OnCommandDone += LEDReceiver_OnCommandDone;
		LEDUnit = GamingMonitor.Monitor.MysticLight.Unit.GetInstance();
	}

	private void LEDReceiver_OnCommandDone(object sender, EventArgs e)
	{
		if (tcpSession != null && package.CheckDevicePaired())
		{
			byte[] array = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 28.ToString(), "@FF", LEDUnit.ConvertLEDDeviceNumber());
			tcpSession.Write(array, 0, array.Length, 28.ToString());
		}
	}

	private void LEDReceiver_OnSwitch(object sender, EventArgs e)
	{
		if (tcpSession != null && package.CheckDevicePaired())
		{
			byte[] array = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 29.ToString(), "@FF", LEDUnit.ConvertLEDDeviceNumber());
			tcpSession.Write(array, 0, array.Length, 29.ToString());
		}
	}

	private void LEDReceiver_OnRelease(object sender, EventArgs e)
	{
		if (tcpSession != null && package.CheckDevicePaired())
		{
			byte[] array = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 30.ToString(), "@FF", LEDUnit.ConvertLEDDeviceNumber());
			tcpSession.Write(array, 0, array.Length, 30.ToString());
		}
	}

	private void LEDReceiver_OnInitialize(object sender, EventArgs e)
	{
		if (tcpSession != null && package.CheckDevicePaired())
		{
			byte[] array = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 29.ToString(), "@FF", LEDUnit.ConvertLEDDeviceNumber());
			tcpSession.Write(array, 0, array.Length, 29.ToString());
		}
	}

	public void Close()
	{
		isReceiveRunning = false;
		isQueueThreadRunning = false;
		try
		{
			pincodeResetEvent.Dispose();
			if (TCPReceiveThread != null && TCPReceiveThread.IsAlive)
			{
				TCPReceiveThread.Abort();
			}
			if (ReceiveQueueThread != null && ReceiveQueueThread.IsAlive)
			{
				ReceiveQueueThread.Abort();
			}
		}
		catch
		{
		}
		finally
		{
			TCPReceiveThread = null;
			ReceiveQueueThread = null;
		}
	}

	private void CheckDCStatus()
	{
		if (!File.Exists(RegistryUnit.GetDragonCenterPath() + "\\Mystic_Light\\LEDKeeper2.exe"))
		{
			if (string.IsNullOrEmpty(RegistryUnit.GetMysticLight3Path()))
			{
				DCInstalled = false;
			}
			else
			{
				DCInstalled = true;
			}
		}
		else
		{
			DCInstalled = true;
		}
	}

	public void ChangePinCodeStatus(bool accepted)
	{
		lock (pincodeLock)
		{
			pincodeAccepted = accepted;
			pincodeResetEvent.Set();
		}
	}

	private void ClearPinCodeStatus()
	{
		lock (pincodeLock)
		{
			pincodeAccepted = false;
		}
	}

	private void DetectClientTimer_Tick(object sender, EventArgs e)
	{
		DetectClientTimer.Stop();
		new Task(delegate
		{
			try
			{
				for (int i = 0; i < 3; i++)
				{
					GetColorBarIndex();
					GetColorData();
					string standardUserData = profileConvert.GetStandardUserData((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), monitorCtrlUnit.GetCurProfile());
					byte[] array = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 12.ToString(), "@FF", standardUserData);
					tcpSession.Write(array, 0, array.Length, 12.ToString());
					if (checkLEDAlive)
					{
						Console.WriteLine("Stop Alive");
						break;
					}
					Thread.Sleep(10000);
				}
				if (!checkLEDAlive)
				{
					TimeoutDisconnect();
				}
				checkLEDAlive = false;
			}
			catch
			{
			}
		}).Start();
	}

	public void Start(bool isRemote)
	{
		isCanBeRemoted = isRemote;
		InitUnit();
	}

	private void InitUnit()
	{
		new Thread((ThreadStart)delegate
		{
			try
			{
				udpClient = new UDPClient();
				udpClient.OnRecievedData += udpClient_OnRecievedData;
				udpClient.Start();
				tcpServer = new TCPServer();
				tcpServer.OnConnected += tcpServer_OnConnected;
				tcpServer.OnDisconnected += tcpServer_OnDisconnected;
				tcpServer.Start();
			}
			catch (Exception)
			{
				if (udpClient != null)
				{
					udpClient.Stop();
					udpClient = null;
				}
				if (tcpSession != null)
				{
					Console.WriteLine("Start Exception tcpSession");
					tcpSession.Close();
					tcpSession = null;
				}
				if (tcpServer != null)
				{
					Console.WriteLine("Start Exception tcpServer");
					tcpServer.Close();
					tcpServer = null;
				}
			}
		}).Start();
	}

	public void Start()
	{
		InitUnit();
	}

	public void Stop()
	{
		try
		{
			if (tcpSession != null)
			{
				Console.WriteLine("Stop Exception tcpSession");
				tcpSession.OnDataReceived -= tcpSession_OnDataReceived;
				tcpSession.OnDisconnected -= tcpSession_OnDisconnected;
				tcpSession.Close();
			}
			if (tcpServer != null)
			{
				Console.WriteLine("Stop Exception tcpServer");
				tcpServer.OnConnected -= tcpServer_OnConnected;
				tcpServer.OnDisconnected -= tcpServer_OnDisconnected;
				tcpServer.Close();
			}
			if (udpClient != null)
			{
				udpClient.OnRecievedData -= udpClient_OnRecievedData;
				udpClient.Stop();
			}
			isTCPConnected = false;
		}
		catch (Exception)
		{
		}
		finally
		{
			udpClient = null;
			tcpServer = null;
			tcpSession = null;
		}
	}

	private void StartTCPServer()
	{
		try
		{
			if (tcpServer == null)
			{
				tcpServer = new TCPServer();
				tcpServer.OnConnected += tcpServer_OnConnected;
				tcpServer.OnDisconnected += tcpServer_OnDisconnected;
				tcpServer.Start();
			}
		}
		catch
		{
			if (tcpServer != null)
			{
				tcpServer.Close();
				tcpServer = null;
			}
		}
	}

	private void StopTCPServer()
	{
		try
		{
			if (tcpServer != null)
			{
				tcpServer.OnConnected -= tcpServer_OnConnected;
				tcpServer.OnDisconnected -= tcpServer_OnDisconnected;
				tcpServer.Close();
			}
		}
		catch
		{
		}
		finally
		{
			tcpServer = null;
		}
	}

	public void EnableRemote()
	{
		isCanBeRemoted = true;
	}

	public void DisableRemote()
	{
	}

	public void SetSystemStatus(SystemStatus status)
	{
		lock (sysStatusObj)
		{
			sysStatus = status;
		}
	}

	public void ChangeWriteStatus(Package.ConnectType connect, CommandType command, string value)
	{
		lock (writeLockObj)
		{
			curConnectType = connect;
			curCommandType = command;
			curCommandValue = value;
			Run_Write();
		}
	}

	private void ClearWriteStatus()
	{
		lock (writeLockObj)
		{
			curConnectType = Package.ConnectType.None;
			curCommandType = CommandType.None;
			curCommandValue = string.Empty;
		}
	}

	private void tcpServer_OnDisconnected(TCPSession session)
	{
		isTCPConnected = false;
		checkLEDAlive = false;
	}

	private void tcpServer_OnConnected(TCPSession session)
	{
		tcpSession = session;
		tcpSession.OnDataReceived += tcpSession_OnDataReceived;
		tcpSession.OnDisconnected += tcpSession_OnDisconnected;
		session.start();
		DetectClientTimer.Start();
		StopTCPServer();
		writeCount = 0;
	}

	private void tcpSession_OnDisconnected(TCPSession session)
	{
		try
		{
			if (this.ClosePinCodeEvent != null)
			{
				this.ClosePinCodeEvent(null, null);
			}
			GamingMonitor.Message.MsgSender.CheckWindowExistToClose("Pincode");
			isTCPConnected = false;
			Console.WriteLine("tcpSession_OnDisconnected Close");
			session.Close();
			session = null;
			Stop();
			Start();
		}
		catch (Exception)
		{
		}
	}

	private void tcpSession_OnDataReceived(byte[] data, int datasize)
	{
		if (!isCanBeRemoted || sysStatus == SystemStatus.OnStartUp)
		{
			return;
		}
		switch ((Package.ConnectType)package.AnalysisCommandType_TCP(data))
		{
		case Package.ConnectType.ClientAliveAck:
			DetectClientTimer.Stop();
			DetectClientTimer.Start();
			if (package.CheckDevicePaired())
			{
				checkLEDAlive = true;
			}
			break;
		default:
			AddReceiveData(data);
			break;
		case Package.ConnectType.None:
			break;
		}
	}

	private void udpClient_OnRecievedData(byte[] data, EndPoint remoteEndpoint)
	{
		if (isCanBeRemoted && sysStatus != SystemStatus.OnStartUp)
		{
			int num = package.AnalysisMessage_UDP(data);
			IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Parse(((IPEndPoint)remoteEndpoint).Address.ToString()), 45210);
			if (num == 1 && (tcpSession == null || !tcpSession.tcpClient.Connected))
			{
				byte[] data2 = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 2.ToString(), 53.ToString(), "@FF");
				udpClient.Send(data2, ipEndPoint);
			}
		}
	}

	private void SwitchLEDMode(int mode)
	{
	}

	private string CheckLEDType()
	{
		return string.Empty;
	}

	private string GetColorData()
	{
		return string.Empty;
	}

	private int GetColorBarIndex()
	{
		try
		{
			double num = 1.0;
			if (num > 0.0)
			{
				num /= 10.0;
			}
			return (int)num;
		}
		catch
		{
			return 0;
		}
	}

	private void TimeoutDisconnect()
	{
		try
		{
			if (this.ClosePinCodeEvent != null)
			{
				this.ClosePinCodeEvent(null, null);
			}
			GamingMonitor.Message.MsgSender.CheckWindowExistToClose("Pincode");
			Stop();
			Start(isCanBeRemoted);
		}
		catch
		{
		}
	}

	private void GetCurProfile()
	{
	}

	public void ChangeCheckStatus(RemoteStatus _status)
	{
		lock (checkCmdObj)
		{
			status = _status;
		}
	}

	private void ClearCheckStatus()
	{
		lock (checkCmdObj)
		{
			status = RemoteStatus.None;
		}
	}

	private byte[] SendFormat(string AppVersion, string UARTVersion, string Model, string DeviceName, string PinCode, string ConnectType, string CmdType, string CmdValue)
	{
		return Encoding.UTF8.GetBytes(AppVersion + "\n" + UARTVersion + "\n" + Model + "\n" + DeviceName + "\n" + PinCode + "\n" + ConnectType + "\n" + CmdType + "\n" + CmdValue);
	}

	private void UDPClose()
	{
		try
		{
			if (udpClient != null)
			{
				udpClient.OnRecievedData -= udpClient_OnRecievedData;
				udpClient.Stop();
			}
		}
		catch
		{
		}
		finally
		{
			udpClient = null;
		}
	}

	private void Run_Write()
	{
		try
		{
			int num = (int)curConnectType;
			string text = num.ToString();
			num = (int)curCommandType;
			string cmdType = num.ToString();
			string text2 = curCommandValue;
			text2 = profileConvert.GetStandardUserData((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), monitorCtrlUnit.GetCurProfile());
			if (status == RemoteStatus.Check)
			{
				byte[] array = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, text, cmdType, text2);
				tcpSession.Write(array, 0, array.Length, text);
				Package.ConnectType connectType = curConnectType;
				Console.WriteLine("Connect Type: " + connectType.ToString() + " " + array.Length);
				ClearCheckStatus();
				writeCount++;
				Console.WriteLine("Write count " + writeCount);
			}
			ClearWriteStatus();
		}
		catch (Exception ex)
		{
			Console.WriteLine("Write" + ex.Message);
		}
	}

	private void Run_Receive()
	{
		try
		{
			while (isReceiveRunning)
			{
				receiveResetEvent.WaitOne();
				if (!isCanBeRemoted)
				{
					continue;
				}
				Package.ConnectType connectType = (Package.ConnectType)Convert.ToInt32(package.CurConnectType);
				Console.WriteLine(connectType);
				_ = package.ColorBarIndex;
				_ = package.LEDNumber;
				DetectClientTimer.Stop();
				DetectClientTimer.Start();
				switch (connectType)
				{
				case Package.ConnectType.ClientConnect:
				{
					GetColorBarIndex();
					GetColorData();
					if (package.CheckDevicePaired())
					{
						isTCPConnected = true;
						string standardUserData = profileConvert.GetStandardUserData((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), monitorCtrlUnit.GetCurProfile());
						byte[] array3 = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 5.ToString(), "@FF", standardUserData);
						tcpSession.Write(array3, 0, array3.Length, 5.ToString());
						break;
					}
					package.CurPinCode = package.CreatePinCode();
					byte[] cData = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 4.ToString(), "@FF", "@FF");
					tcpSession.Write(cData, 0, cData.Length, 4.ToString());
					new Task(delegate
					{
						bool flag = false;
						if (this.ClosePinCodeEvent != null)
						{
							this.ClosePinCodeEvent(null, null);
						}
						GamingMonitor.Message.MsgSender.CheckWindowExistToClose("Pincode");
						if (this.ShowPinCodeEvent != null)
						{
							this.ShowPinCodeEvent(package.CurPinCode, null);
						}
						pincodeResetEvent.WaitOne();
						if (pincodeAccepted)
						{
							if (package.PairedList.ContainsKey(package.CurDeviceName))
							{
								package.PairedList.Remove(package.CurDeviceName);
							}
							package.PairedList.Add(package.CurDeviceName, package.CurPinCode);
							package.SavePairedList();
							flag = true;
							if (isTCPConnected)
							{
								return;
							}
							isTCPConnected = true;
						}
						int num = 0;
						string standardUserData2 = profileConvert.GetStandardUserData((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), monitorCtrlUnit.GetCurProfile());
						num = ((!flag) ? 16 : 6);
						cData = null;
						cData = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, num.ToString(), "@FF", standardUserData2);
						tcpSession.Write(cData, 0, cData.Length, num.ToString());
						ClearPinCodeStatus();
					}).Start();
					break;
				}
				case Package.ConnectType.ClientRemote:
					GetColorBarIndex();
					GetColorData();
					if (package.CheckDevicePaired())
					{
						byte[] array9 = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 8.ToString(), "@FF", "@FF");
						tcpSession.Write(array9, 0, array9.Length, 8.ToString());
						Console.WriteLine("Remote receive " + package.CurCommandType + " " + package.CurCommandValue);
						if (this.OnRemote != null)
						{
							this.OnRemote(Convert.ToInt32(package.CurCommandType), Convert.ToInt32(package.CurCommandValue));
						}
					}
					break;
				case Package.ConnectType.ClientSendCheckCommand:
					if (package.CheckDevicePaired())
					{
						byte[] array7 = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 8.ToString(), "@FF", "@FF");
						tcpSession.Write(array7, 0, array7.Length, 8.ToString());
						ChangeCheckStatus(RemoteStatus.Check);
						if (this.OnRemote != null)
						{
							this.OnRemote(Convert.ToInt32(package.CurCommandType), Convert.ToInt32(package.CurCommandValue));
						}
					}
					break;
				case Package.ConnectType.ClientCheckConnected:
					GetColorBarIndex();
					GetColorData();
					if (package.CheckDevicePaired())
					{
						checkLEDAlive = true;
						byte[] array2 = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 10.ToString(), "@FF", "@FF");
						tcpSession.Write(array2, 0, array2.Length, 10.ToString());
					}
					break;
				case Package.ConnectType.ClientAliveAck:
					if (package.CheckDevicePaired())
					{
						checkLEDAlive = true;
					}
					break;
				case Package.ConnectType.ClientAliveCheck:
					GetColorBarIndex();
					if (package.CheckDevicePaired())
					{
						byte[] array6 = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 8.ToString(), "@FF", "@FF");
						tcpSession.Write(array6, 0, array6.Length, 8.ToString());
						checkLEDAlive = true;
					}
					break;
				case Package.ConnectType.ClientLEDModeChange:
					if (!package.CheckDevicePaired())
					{
						break;
					}
					if (!DCInstalled)
					{
						((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
						{
							LEDSender.Send(Convert.ToInt32(package.CurCommandType));
						});
					}
					else
					{
						Thread.Sleep(200);
						byte[] array8 = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 28.ToString(), "@FF", LEDUnit.ConvertLEDDeviceNumber());
						tcpSession.Write(array8, 0, array8.Length, 28.ToString());
					}
					break;
				case Package.ConnectType.ClientStartLEDRemote:
					if (package.CheckDevicePaired())
					{
						if (!DCInstalled)
						{
							LEDUnit.CheckMysticLightController();
							byte[] array4 = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 32.ToString(), "@FF", LEDUnit.ConvertLEDDeviceNumber());
							tcpSession.Write(array4, 0, array4.Length, 32.ToString());
						}
						else
						{
							byte[] array5 = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 34.ToString(), "@FF", Convert.ToByte(1).ToString("X2"));
							tcpSession.Write(array5, 0, array5.Length, 34.ToString());
						}
					}
					break;
				case Package.ConnectType.ClientLEDDeviceChange:
					if (package.CheckDevicePaired())
					{
						((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
						{
							LEDSender.SwitchMonitor(Convert.ToInt32(package.CurCommandType));
						});
					}
					break;
				case Package.ConnectType.ClientAskStatus:
					GetColorBarIndex();
					GetColorData();
					if (package.CheckDevicePaired())
					{
						byte[] array = SendFormat(package.GetCurrentAppVersion().ToString(), package.GetCurrentUARTVersion().ToString(), deviceCoordinator.GetCurrentModel().ToString(), currentUserName, package.CurPinCode, 14.ToString(), "@FF", "@FF");
						tcpSession.Write(array, 0, array.Length, 14.ToString());
						Console.WriteLine("Remote receive " + package.CurCommandType + " " + package.CurCommandValue);
					}
					break;
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	private void AddReceiveData(byte[] data)
	{
		try
		{
			lock (receivequeuelock)
			{
				receiveQueue.Enqueue(data);
			}
		}
		catch (Exception)
		{
		}
	}

	private void PutReceiveData()
	{
		try
		{
			lock (receivequeuelock)
			{
				package.AnalysisMessage_TCP(receiveQueue.Dequeue());
				receiveResetEvent.Set();
			}
		}
		catch
		{
		}
	}

	private void Run_Queue()
	{
		while (isQueueThreadRunning)
		{
			try
			{
				if (receiveQueue.Count > 0)
				{
					PutReceiveData();
				}
				Thread.Sleep(1);
			}
			catch
			{
			}
		}
	}

	private void AddWriteData(byte[] data)
	{
		try
		{
			lock (writequeuelock)
			{
				writeQueue.Enqueue(data);
			}
		}
		catch
		{
		}
	}

	private void PutWriteData()
	{
		try
		{
			lock (writequeuelock)
			{
				writeQueue.Dequeue();
			}
		}
		catch
		{
		}
	}
}
