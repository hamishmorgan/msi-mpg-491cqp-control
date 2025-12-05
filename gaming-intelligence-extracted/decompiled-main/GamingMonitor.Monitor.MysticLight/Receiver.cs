using System;

namespace GamingMonitor.Monitor.MysticLight;

internal class Receiver
{
	private static Receiver instance;

	public event EventHandler OnInitialize;

	public event EventHandler OnRelease;

	public event EventHandler OnSwitch;

	public event EventHandler OnCommandDone;

	public static Receiver GetInstance()
	{
		if (instance == null)
		{
			instance = new Receiver();
		}
		return instance;
	}

	public void Receive(int state, int value)
	{
		switch (state)
		{
		case 2:
			if (this.OnInitialize != null)
			{
				this.OnInitialize(null, null);
			}
			break;
		case 1:
			if (this.OnRelease != null)
			{
				this.OnRelease(null, null);
			}
			break;
		case 3:
			if (this.OnSwitch != null)
			{
				this.OnSwitch(null, null);
			}
			break;
		case 256:
			if (this.OnCommandDone != null)
			{
				this.OnCommandDone(null, null);
			}
			break;
		}
	}
}
