using System;
using System.IO.Pipes;
using System.Threading;
using GamingMonitor.Message;

namespace GamingMonitor;

public class NamedPipeClient
{
	private enum State
	{
		Running,
		Idle
	}

	private NamedPipeClientStream pipeClient;

	private StreamString clientStream;

	private Thread pipeThread;

	private bool IsTrdRunning = true;

	private object LockObj = new object();

	private object LockStateObj = new object();

	private State CurState;

	private string receiveString;

	private MonitorCtrlUnit monitorCtrlUnit;

	private static NamedPipeClient instance;

	public event EventHandler OnDisconnect;

	public event EventHandler OnReceiveMessage;

	public static NamedPipeClient GetInstance()
	{
		if (instance == null)
		{
			instance = new NamedPipeClient();
		}
		return instance;
	}

	private NamedPipeClient()
	{
		monitorCtrlUnit = MonitorCtrlUnit.GetInstance();
	}

	public void Start()
	{
		try
		{
			pipeThread = new Thread(Run);
			pipeThread.IsBackground = true;
			pipeThread.Start();
		}
		catch
		{
		}
	}

	public void Close()
	{
		IsTrdRunning = false;
		if (pipeThread == null || !pipeThread.IsAlive)
		{
			return;
		}
		try
		{
			pipeThread.Abort();
		}
		catch (Exception)
		{
		}
		finally
		{
			pipeThread = null;
		}
	}

	public void ChangeStatus(bool isRunning)
	{
		lock (LockStateObj)
		{
			if (isRunning)
			{
				CurState = State.Running;
			}
			else
			{
				CurState = State.Idle;
			}
		}
	}

	private void Run()
	{
		try
		{
			while (!MsgSender.FindDetector())
			{
				Thread.Sleep(5000);
			}
			pipeClient = new NamedPipeClientStream(".", "msigamingmonitorpipe", PipeDirection.InOut);
			pipeClient.Connect();
			clientStream = new StreamString(pipeClient);
			clientStream.OnDisconnect += clientStream_OnDisconnect;
			while (IsTrdRunning)
			{
				Thread.Sleep(500);
				if (CurState == State.Running)
				{
					string sender = clientStream.ReadString();
					if (this.OnReceiveMessage != null)
					{
						this.OnReceiveMessage(sender, null);
					}
				}
			}
		}
		catch (ObjectDisposedException)
		{
		}
		catch
		{
		}
		finally
		{
			if (pipeClient != null)
			{
				pipeClient.Dispose();
			}
		}
	}

	private void clientStream_OnDisconnect(object sender, EventArgs e)
	{
		if (this.OnDisconnect != null)
		{
			this.OnDisconnect(null, null);
		}
	}
}
