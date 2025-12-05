using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace GamingMonitor.Monitor.Remote.TCP;

internal class TCPServer
{
	public delegate void dlg_Disconnected(TCPSession session);

	public delegate void dlg_Connected(TCPSession session);

	private TcpListener tcpListener;

	private Thread listenThread;

	private bool IsListening = true;

	private object LockObj = new object();

	private int Port = 45010;

	private bool isConnected;

	public event dlg_Disconnected OnDisconnected;

	public event dlg_Connected OnConnected;

	public TCPServer()
	{
		tcpListener = new TcpListener(IPAddress.Any, Port);
		listenThread = new Thread(TrdListen);
	}

	public void Start()
	{
		listenThread.Start();
	}

	public void Close()
	{
		StopListener();
		CloseListenThread();
	}

	private void TrdListen()
	{
		try
		{
			tcpListener.Start();
			while (IsListening)
			{
				try
				{
					TCPSession tCPSession = new TCPSession(tcpListener.AcceptTcpClient());
					tCPSession.OnDisconnected += ReportDisconnected;
					if (this.OnConnected != null)
					{
						this.OnConnected(tCPSession);
					}
				}
				catch (ThreadAbortException)
				{
				}
				catch (SocketException)
				{
				}
				catch (Exception)
				{
				}
			}
		}
		catch
		{
		}
	}

	private void StopListener()
	{
		try
		{
			if (tcpListener != null)
			{
				tcpListener.Stop();
			}
		}
		catch (Exception)
		{
		}
	}

	private void CloseListenThread()
	{
		IsListening = false;
		if (listenThread == null || !listenThread.IsAlive)
		{
			return;
		}
		try
		{
			listenThread.Abort();
		}
		catch (Exception)
		{
		}
		finally
		{
			Console.WriteLine("TCP Server Thread Stop");
			listenThread = null;
		}
	}

	private void ReportDisconnected(TCPSession session)
	{
		if (this.OnDisconnected != null)
		{
			isConnected = false;
			this.OnDisconnected(session);
		}
	}
}
