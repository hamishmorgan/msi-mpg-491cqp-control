using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace GamingMonitor.Monitor.Remote.UDP;

internal class UDPClient
{
	public delegate void dlg_OnRecievedData(byte[] data, EndPoint remoteEndpoint);

	private const int DefaultLocalPort = 45210;

	private Thread mListenThread;

	private int mRecieveBuffer = 1024;

	private Socket mSocket;

	private bool IsListening = true;

	public string Ip { get; private set; }

	public int Port { get; private set; }

	public int RecieveBuffer
	{
		get
		{
			return mRecieveBuffer;
		}
		set
		{
			mRecieveBuffer = value;
		}
	}

	public event dlg_OnRecievedData OnRecievedData;

	public void Start(int port)
	{
		Port = port;
		StartListening();
	}

	public void Start()
	{
		Port = 45210;
		StartListening();
	}

	public void Stop()
	{
		mSocket.Close();
		StopListening();
	}

	public void Send(byte[] data, IPEndPoint ipEndPoint)
	{
		try
		{
			EndPoint remoteEP = new IPEndPoint(ipEndPoint.Address, ipEndPoint.Port);
			if (mSocket != null)
			{
				mSocket.SendTo(data, remoteEP);
			}
		}
		catch (Exception)
		{
		}
	}

	public void Broadcast(byte[] data, int port)
	{
		try
		{
			EndPoint remoteEP = new IPEndPoint(IPAddress.Broadcast, port);
			if (mSocket != null)
			{
				mSocket.SendTo(data, remoteEP);
			}
		}
		catch (Exception)
		{
		}
	}

	private void TrdRecieveDataFunc(object sender)
	{
		IPEndPoint localEP = new IPEndPoint(IPAddress.Any, Port);
		mSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
		mSocket.EnableBroadcast = true;
		mSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Broadcast, optionValue: true);
		mSocket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, optionValue: true);
		mSocket.Bind(localEP);
		EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
		while (IsListening)
		{
			try
			{
				byte[] array = new byte[mRecieveBuffer];
				mSocket.ReceiveFrom(array, ref remoteEP);
				if (this.OnRecievedData != null)
				{
					this.OnRecievedData(array, remoteEP);
				}
			}
			catch (ThreadAbortException)
			{
				IsListening = false;
			}
			catch (SocketException)
			{
			}
			catch (Exception ex3)
			{
				_ = ex3.Message;
			}
		}
	}

	private void StartListening()
	{
		if (mListenThread != null)
		{
			StopListening();
		}
		mListenThread = new Thread(TrdRecieveDataFunc);
		mListenThread.Start();
	}

	private void StopListening()
	{
		IsListening = false;
		try
		{
			if (mListenThread != null && mListenThread.IsAlive)
			{
				mListenThread.Abort();
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			mListenThread = null;
		}
	}
}
