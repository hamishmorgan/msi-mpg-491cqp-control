using System;
using System.Collections.Generic;
using System.Threading;
using JoystickLibrary.JoystickControl;

namespace GamingMonitor.Monitor.Joystick;

internal class JoystickSettingUpdater
{
	private enum Method
	{
		None,
		SetHotkeySets,
		SetMacrokeys,
		GetHotkeySets,
		GetMacrokeys,
		ApplyJoystickSet,
		SetFunctionEnable,
		GetFunctionEnable
	}

	private enum State
	{
		Running,
		Idle
	}

	public delegate void dlg_GetHotkeySets(List<byte[]> sets);

	public delegate void dlg_GetMacrokeys(byte[] keys);

	public delegate void dlg_SetJoystickDone();

	public delegate void dlg_GetJoystickEnable(Dictionary<byte, bool> status);

	private static JoystickSettingUpdater instance;

	private bool IsTrdRunning;

	private Thread TrdUpdater;

	private AutoResetEvent uResetEvent;

	private object lockObj = new object();

	private object lockStateObj = new object();

	private State CurrentState;

	private Method CurrentMethod;

	private JoystickUnit joystickUnit;

	private IntPtr mainHwnd = IntPtr.Zero;

	private byte[] getMacrokeys;

	private List<byte[]> getHotkeys;

	private int curDevIndex;

	private List<byte> curPorts;

	private byte curPort;

	private byte[] curHotkey;

	private byte[] curMacrokey;

	private ushort curEnable;

	public event dlg_GetHotkeySets OnGetHotkeySets;

	public event dlg_GetMacrokeys OnGetMacrokeys;

	public event dlg_SetJoystickDone OnSetJoystickDone;

	public event dlg_GetJoystickEnable OnGetJoystickEnable;

	public static JoystickSettingUpdater GetInstance()
	{
		if (instance == null)
		{
			instance = new JoystickSettingUpdater();
		}
		return instance;
	}

	public void Start()
	{
		joystickUnit = JoystickUnit.GetInstance();
		uResetEvent = new AutoResetEvent(initialState: false);
		StartThread();
	}

	public void Dispose()
	{
		IsTrdRunning = false;
		uResetEvent.Dispose();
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

	public List<byte[]> GetJoystickStatus(IntPtr hwnd, int index, int slaveAddr)
	{
		List<byte[]> joystickSets = new List<byte[]>();
		joystickUnit.GetJoystickStatus(hwnd, index, slaveAddr, out joystickSets);
		return joystickSets;
	}

	public void GetMacrokeys()
	{
		OnSettingChanged(Method.GetMacrokeys);
	}

	public void GetHotkeySets()
	{
		OnSettingChanged(Method.GetHotkeySets);
	}

	public void SetJoystickEnable(int index, byte port, bool enable)
	{
		ChangeJoystickEnable(index, port, enable);
		OnSettingChanged(Method.SetFunctionEnable);
	}

	public void SetJoystickHotkey(int index, byte port, byte[] hotkey, byte[] macrokey)
	{
		ChangeJoystickSet(index, port, hotkey, macrokey);
		OnSettingChanged(Method.ApplyJoystickSet);
	}

	public void GetJoystickEnable(int index, List<byte> port)
	{
		GetJoysticksEnable(index, port);
		OnSettingChanged(Method.GetFunctionEnable);
	}

	private void GetJoysticksEnable(int index, List<byte> ports)
	{
		lock (lockObj)
		{
			curDevIndex = index;
			curPorts = ports;
		}
	}

	private void ChangeJoystickEnable(int index, byte port, bool enable)
	{
		lock (lockObj)
		{
			curDevIndex = index;
			curPort = port;
			if (enable)
			{
				curEnable = 1;
			}
			else
			{
				curEnable = 0;
			}
		}
	}

	private void ChangeJoystickSet(int index, byte port, byte[] hotkey, byte[] macrokey)
	{
		lock (lockObj)
		{
			curDevIndex = index;
			curPort = port;
			curHotkey = hotkey;
			curMacrokey = macrokey;
		}
	}

	private void OnSettingChanged(Method method)
	{
		lock (lockObj)
		{
			try
			{
				CurrentMethod = method;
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

	private void ClearCurJoystickSet()
	{
		lock (lockObj)
		{
			curDevIndex = 0;
			curHotkey = null;
			curMacrokey = null;
			curPort = 0;
			curEnable = 0;
		}
	}

	private void ClearCurrentSetting()
	{
		lock (lockObj)
		{
			CurrentMethod = Method.None;
		}
	}

	private void NotifyThread()
	{
		try
		{
			uResetEvent.Set();
		}
		catch (ObjectDisposedException)
		{
		}
		catch
		{
		}
	}

	private void StartThread()
	{
		IsTrdRunning = true;
		TrdUpdater = new Thread(Run);
		TrdUpdater.IsBackground = true;
		TrdUpdater.Start();
	}

	private void CloseThread()
	{
		IsTrdRunning = false;
		if (TrdUpdater == null || !TrdUpdater.IsAlive)
		{
			return;
		}
		try
		{
			TrdUpdater.Abort();
		}
		catch
		{
		}
		finally
		{
			TrdUpdater = null;
		}
	}

	private void Run()
	{
		try
		{
			while (IsTrdRunning)
			{
				uResetEvent.WaitOne();
				if (CurrentState != State.Running)
				{
					continue;
				}
				Method currentMethod = CurrentMethod;
				int index = curDevIndex;
				byte slaveAddr = curPort;
				byte[] dataBuffer = curHotkey;
				byte[] dataBuffer2 = curMacrokey;
				ushort enable = curEnable;
				List<byte> list = curPorts;
				ClearCurJoystickSet();
				ClearCurrentSetting();
				switch (currentMethod)
				{
				case Method.ApplyJoystickSet:
					joystickUnit.SetHotkey(AppSetting.GetWindowHandle(), index, slaveAddr, dataBuffer);
					joystickUnit.SetMacrokey(AppSetting.GetWindowHandle(), index, slaveAddr, dataBuffer2);
					if (this.OnSetJoystickDone != null)
					{
						this.OnSetJoystickDone();
					}
					break;
				case Method.SetFunctionEnable:
					joystickUnit.SetMacrokeyHotkeyEnable(AppSetting.GetWindowHandle(), index, slaveAddr, enable);
					if (this.OnSetJoystickDone != null)
					{
						this.OnSetJoystickDone();
					}
					break;
				case Method.GetFunctionEnable:
				{
					bool enable2 = false;
					Dictionary<byte, bool> dictionary = new Dictionary<byte, bool>();
					foreach (byte item in list)
					{
						joystickUnit.GetMacrokeyHotkeyEnable(AppSetting.GetWindowHandle(), index, item, out enable2);
						dictionary.Add(item, enable2);
					}
					if (this.OnGetJoystickEnable != null)
					{
						this.OnGetJoystickEnable(dictionary);
					}
					break;
				}
				case Method.GetHotkeySets:
					joystickUnit.GetHotkey(out getHotkeys);
					if (this.OnGetHotkeySets != null)
					{
						this.OnGetHotkeySets(getHotkeys);
					}
					break;
				case Method.GetMacrokeys:
					joystickUnit.GetMacrokey(out getMacrokeys);
					if (this.OnGetMacrokeys != null)
					{
						this.OnGetMacrokeys(getMacrokeys);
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
}
