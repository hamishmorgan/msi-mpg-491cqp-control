using System;
using System.Collections.Generic;
using MysticLightLibrary;
using MysticLightLibrary.Interface;

namespace GamingMonitor.Monitor.MysticLight;

internal class Sender
{
	public enum LEDMode
	{
		Close,
		Static,
		GamingEcho,
		MSI_Marquee,
		WaterDrop,
		Rainbow,
		Lighting,
		Breathing,
		Flashing,
		Random,
		Synchronize,
		Marquee,
		Meteor,
		ColorPulse,
		ColorCycle,
		ColorWave
	}

	public enum SwitchState
	{
		Previous,
		Next
	}

	private Dictionary<LEDMode, LEDMsg.CmdMode> ModeDictionary = new Dictionary<LEDMode, LEDMsg.CmdMode>
	{
		{
			LEDMode.Close,
			LEDMsg.CmdMode.Disable
		},
		{
			LEDMode.Static,
			LEDMsg.CmdMode.Static
		},
		{
			LEDMode.GamingEcho,
			LEDMsg.CmdMode.Audio
		},
		{
			LEDMode.MSI_Marquee,
			LEDMsg.CmdMode.MSI_Marquee
		},
		{
			LEDMode.WaterDrop,
			LEDMsg.CmdMode.Water_Drop
		},
		{
			LEDMode.Rainbow,
			LEDMsg.CmdMode.Rainbow_wave
		},
		{
			LEDMode.Lighting,
			LEDMsg.CmdMode.Lighting
		},
		{
			LEDMode.Breathing,
			LEDMsg.CmdMode.Breathing
		},
		{
			LEDMode.Flashing,
			LEDMsg.CmdMode.Flashing
		},
		{
			LEDMode.Random,
			LEDMsg.CmdMode.Random
		},
		{
			LEDMode.Synchronize,
			LEDMsg.CmdMode.ScreenExtractorColor
		},
		{
			LEDMode.Marquee,
			LEDMsg.CmdMode.Marquee
		},
		{
			LEDMode.Meteor,
			LEDMsg.CmdMode.Meteor
		},
		{
			LEDMode.ColorPulse,
			LEDMsg.CmdMode.Color_Pulse
		},
		{
			LEDMode.ColorCycle,
			LEDMsg.CmdMode.Color_Shift
		},
		{
			LEDMode.ColorWave,
			LEDMsg.CmdMode.Color_Wave
		}
	};

	private Dictionary<LEDMsg.CmdMode, LEDMode> CmdDictionary = new Dictionary<LEDMsg.CmdMode, LEDMode>
	{
		{
			LEDMsg.CmdMode.Disable,
			LEDMode.Close
		},
		{
			LEDMsg.CmdMode.Static,
			LEDMode.Static
		},
		{
			LEDMsg.CmdMode.Audio,
			LEDMode.GamingEcho
		},
		{
			LEDMsg.CmdMode.MSI_Marquee,
			LEDMode.MSI_Marquee
		},
		{
			LEDMsg.CmdMode.Water_Drop,
			LEDMode.WaterDrop
		},
		{
			LEDMsg.CmdMode.Rainbow_wave,
			LEDMode.Rainbow
		},
		{
			LEDMsg.CmdMode.Lighting,
			LEDMode.Lighting
		},
		{
			LEDMsg.CmdMode.Breathing,
			LEDMode.Breathing
		},
		{
			LEDMsg.CmdMode.Flashing,
			LEDMode.Flashing
		},
		{
			LEDMsg.CmdMode.Random,
			LEDMode.Random
		},
		{
			LEDMsg.CmdMode.ScreenExtractorColor,
			LEDMode.Synchronize
		},
		{
			LEDMsg.CmdMode.Marquee,
			LEDMode.Marquee
		},
		{
			LEDMsg.CmdMode.Meteor,
			LEDMode.Meteor
		},
		{
			LEDMsg.CmdMode.Color_Pulse,
			LEDMode.ColorPulse
		},
		{
			LEDMsg.CmdMode.Color_Shift,
			LEDMode.ColorCycle
		},
		{
			LEDMsg.CmdMode.Color_Wave,
			LEDMode.ColorWave
		}
	};

	private Dictionary<SwitchState, MysticLightLibrary.Interface.SwitchState> SwitchDictionary = new Dictionary<SwitchState, MysticLightLibrary.Interface.SwitchState>
	{
		{
			SwitchState.Previous,
			MysticLightLibrary.Interface.SwitchState.Previous
		},
		{
			SwitchState.Next,
			MysticLightLibrary.Interface.SwitchState.Next
		}
	};

	private static Sender instance;

	public static Sender GetInstance()
	{
		if (instance == null)
		{
			instance = new Sender();
		}
		return instance;
	}

	public int ConvertLEDMsgCmd(int cmd)
	{
		return (int)CmdDictionary[(LEDMsg.CmdMode)cmd];
	}

	public void Send(int mode)
	{
		MsgSender.Send(1495, (int)ModeDictionary[(LEDMode)mode]);
	}

	public void SwitchMonitor(int state)
	{
		MsgSender.Send(5013, (int)SwitchDictionary[(SwitchState)state]);
	}

	public int GetLEDMode()
	{
		if (!CmdDictionary.ContainsKey((LEDMsg.CmdMode)LEDStateSetting.GetMode()))
		{
			return 1;
		}
		return (int)CmdDictionary[(LEDMsg.CmdMode)LEDStateSetting.GetMode()];
	}

	public int GetLEDDeviceCount()
	{
		try
		{
			return Convert.ToInt32(LEDStateSetting.GetDeviceCount());
		}
		catch
		{
			return 0;
		}
	}

	public int GetLEDDeviceIndex()
	{
		try
		{
			return Convert.ToInt32(LEDStateSetting.GetCurrentDeviceIndex());
		}
		catch
		{
			return 0;
		}
	}
}
