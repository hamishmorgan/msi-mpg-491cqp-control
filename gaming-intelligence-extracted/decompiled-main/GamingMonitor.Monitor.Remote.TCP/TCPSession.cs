using System;
using System.Net.Sockets;
using System.Threading;

namespace GamingMonitor.Monitor.Remote.TCP;

internal class TCPSession
{
	public delegate void dlg_DataReceived(byte[] data, int datasize);

	public delegate void dlg_Disconnected(TCPSession session);

	public TcpClient tcpClient;

	public NetworkStream clientStream;

	private Thread clientThread;

	private object LockObj = new object();

	private static int bufferSize = 8192;

	private bool IsRunning = true;

	public event dlg_DataReceived OnDataReceived;

	public event dlg_Disconnected OnDisconnected;

	public TCPSession(TcpClient client)
	{
		tcpClient = client;
	}

	public void start()
	{
		if (tcpClient != null)
		{
			clientThread = new Thread(TrdClientRun);
			clientThread.Start(tcpClient);
		}
	}

	public bool Write(byte[] data, int offset, int size, string msg)
	{
		if (clientStream == null)
		{
			return false;
		}
		try
		{
			lock (LockObj)
			{
				clientStream.Write(data, offset, size);
			}
			return true;
		}
		catch (ObjectDisposedException)
		{
		}
		catch (Exception)
		{
		}
		return false;
	}

	public void Close()
	{
		IsRunning = false;
		if (clientStream != null)
		{
			try
			{
				clientStream.Dispose();
			}
			catch (Exception)
			{
			}
		}
		if (tcpClient != null)
		{
			try
			{
				tcpClient.Close();
			}
			catch (Exception)
			{
			}
		}
		CloseThread();
	}

	private void TrdClientRun(object client)
	{
		try
		{
			TcpClient tcpClient = (TcpClient)client;
			clientStream = tcpClient.GetStream();
			byte[] array = new byte[bufferSize];
			while (IsRunning)
			{
				int num = 0;
				try
				{
					num = clientStream.Read(array, 0, bufferSize);
				}
				catch (ObjectDisposedException)
				{
				}
				catch (Exception)
				{
				}
				if (num <= 0)
				{
					Console.WriteLine("");
					break;
				}
				ReportDataReceived(array, num);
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
		finally
		{
			clientStream.Dispose();
			this.tcpClient.Close();
			ReportDisconnected();
		}
	}

	private void CloseThread()
	{
		IsRunning = false;
		if (clientThread == null || !clientThread.IsAlive)
		{
			return;
		}
		try
		{
			clientThread.Abort();
		}
		catch (Exception)
		{
		}
		finally
		{
			Console.WriteLine("TCP Session Thread Stop");
			clientThread = null;
		}
	}

	private void ReportDataReceived(byte[] data, int datasize)
	{
		if (this.OnDataReceived != null)
		{
			this.OnDataReceived(data, datasize);
		}
	}

	private void ReportDisconnected()
	{
		if (this.OnDisconnected != null)
		{
			this.OnDisconnected(this);
		}
	}
}
