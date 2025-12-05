using System;
using System.Collections.Generic;
using System.Threading;
using GamingMonitor.Features.Joystick.Info;
using JoystickLibrary.Info;
using JoystickLibrary.JoystickControl;
using JoystickLibrary.JoystickControl.Helper;

namespace GamingMonitor.Monitor.Joystick;

internal class JoystickDetector
{
	private enum State
	{
		Running,
		Idle
	}

	public delegate void dlg_OnDetectJoystick(List<JoystickDeviceInfo> devices, bool isChanged);

	private State CurrentState = State.Idle;

	private Thread TrdDll;

	private bool IsTrdRunning = true;

	private object lockObj = new object();

	private object lockStateObj = new object();

	private JoystickUnit joystickUnit;

	private static JoystickDetector instance;

	private int curDeviceIndex;

	private List<JoystickDeviceInfo> curDevices = new List<JoystickDeviceInfo>();

	private FWUpdater fwUpdater = FWUpdater.GetInstance();

	private MCUUpdater mcuUpdater = MCUUpdater.GetInstance();

	private JoystickFWUpdater JoystickFWUpdater = JoystickFWUpdater.GetInstance();

	public event dlg_OnDetectJoystick OnDetectJoystick;

	public static JoystickDetector GetInstance()
	{
		if (instance == null)
		{
			instance = new JoystickDetector();
		}
		return instance;
	}

	public void DetectDevice(int index)
	{
		ChangeStatus(isRunning: true);
		OnSettingChanged(index);
	}

	private void OnSettingChanged(int index)
	{
		lock (lockObj)
		{
			try
			{
				curDeviceIndex = index;
				if (CurrentState == State.Running)
				{
					NotifyThread();
				}
			}
			catch
			{
			}
		}
	}

	private void ClearSetting()
	{
		lock (lockObj)
		{
			try
			{
				curDeviceIndex = 0;
			}
			catch
			{
			}
		}
	}

	private void NotifyThread()
	{
	}

	public void Start()
	{
		joystickUnit = JoystickUnit.GetInstance();
		StartThread();
	}

	public void Dispose()
	{
		IsTrdRunning = false;
		if (joystickUnit != null)
		{
			joystickUnit.Release();
		}
		CloseThread();
	}

	public void ChangeStatus(bool isRunning)
	{
		lock (lockStateObj)
		{
			if (isRunning)
			{
				CurrentState = State.Running;
			}
			else
			{
				CurrentState = State.Idle;
			}
		}
	}

	private void StartThread()
	{
		IsTrdRunning = true;
		TrdDll = new Thread(Run);
		TrdDll.IsBackground = true;
		TrdDll.Start();
	}

	private void CloseThread()
	{
		IsTrdRunning = false;
		if (TrdDll != null && TrdDll.IsAlive)
		{
			try
			{
				TrdDll.Abort();
			}
			catch
			{
			}
			finally
			{
				TrdDll = null;
			}
		}
		curDevices.Clear();
	}

	private bool checkDeviceChange(List<DeviceInfo> devices)
	{
		List<JoystickDeviceInfo> list = new List<JoystickDeviceInfo>();
		for (int i = 0; i < devices.Count; i++)
		{
			if (devices[i].DetectResult != 1)
			{
				return false;
			}
			if (DeviceHelper.GetDeviceType(devices[i].HardwareID) != DeviceHelper.JoystickType.None)
			{
				list.Add(new JoystickDeviceInfo
				{
					HardwareID = devices[i].HardwareID,
					DevicePort = (byte)(i + 78),
					Name = DeviceHelper.GetGamePadName(DeviceHelper.GetDeviceType(devices[i].HardwareID))
				});
			}
		}
		if (list.Count != curDevices.Count)
		{
			curDevices.Clear();
			for (int j = 0; j < list.Count; j++)
			{
				curDevices.Add(new JoystickDeviceInfo
				{
					HardwareID = list[j].HardwareID,
					Name = list[j].Name,
					DevicePort = list[j].DevicePort
				});
				Console.WriteLine(list[j].HardwareID + " " + list[j].DevicePort);
			}
			return true;
		}
		for (int k = 0; k < list.Count; k++)
		{
			string text = list[k].HardwareID + list[k].DevicePort.ToString("X2");
			string text2 = curDevices[k].HardwareID + curDevices[k].DevicePort.ToString("X2");
			if (text != text2)
			{
				curDevices.Clear();
				for (int l = 0; l < list.Count; l++)
				{
					curDevices.Add(new JoystickDeviceInfo
					{
						HardwareID = list[l].HardwareID,
						Name = list[l].Name,
						DevicePort = list[l].DevicePort
					});
					Console.WriteLine(list[l].HardwareID + " " + list[l].DevicePort);
				}
				return true;
			}
		}
		return false;
	}

	private bool isFWUpdating()
	{
		if (fwUpdater.IsFWUpdating() || mcuUpdater.IsFWUpdating() || JoystickFWUpdater.IsFWUpdating())
		{
			return true;
		}
		return false;
	}

	private void Run()
	{
		try
		{
			while (IsTrdRunning)
			{
				if (CurrentState != State.Running || isFWUpdating())
				{
					Thread.Sleep(1000);
					continue;
				}
				int index = curDeviceIndex;
				bool isChanged = checkDeviceChange(joystickUnit.GetJoystickDevices(AppSetting.GetWindowHandle(), index));
				Console.WriteLine("checkDeviceChange :" + isChanged);
				if (this.OnDetectJoystick != null)
				{
					this.OnDetectJoystick(curDevices, isChanged);
				}
				Thread.Sleep(1000);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}
}
