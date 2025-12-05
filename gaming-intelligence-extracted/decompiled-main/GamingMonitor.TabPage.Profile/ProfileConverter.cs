using System;
using System.Collections.Generic;
using System.Linq;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile;

public class ProfileConverter
{
	private static ProfileConverter instance;

	private ProfileInfo curSource;

	private DeviceCoordinator deviceCoordinator = DeviceCoordinator.GetInstance();

	private ConvertFactory modeConvert = ConvertFactory.GetInstance();

	private int timeBase = 100;

	public event EventHandler OnConvertDone;

	public static ProfileConverter GetInstance()
	{
		if (instance == null)
		{
			instance = new ProfileConverter();
		}
		return instance;
	}

	public void ClearOldProfileSource()
	{
		curSource = null;
	}

	public void Convert(List<BaseCmd> GetStatus, ProfileInfo source)
	{
		Dictionary<CommandType, int> dictionary = new Dictionary<CommandType, int>();
		foreach (BaseCmd item in GetStatus)
		{
			if (item.CmdValue < 0)
			{
				item.CmdValue = 0;
			}
			if (!dictionary.ContainsKey(item.CmdType))
			{
				dictionary.Add(item.CmdType, item.CmdValue);
			}
		}
		List<BaseCmd> list = source.BuildGetCommand((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion());
		list.AddRange(source.Global.GetCmds((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()));
		modeConvert.Init((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel());
		source.ModelIndex = deviceCoordinator.GetCurrentModel();
		foreach (BaseCmd item2 in list)
		{
			if (!dictionary.ContainsKey(item2.CmdType))
			{
				continue;
			}
			if (item2.CmdType == CommandType.Crosshair)
			{
				if (dictionary[item2.CmdType] == 0)
				{
					source.Gaming.CrosshairEnable.CmdValue = 0;
					source.Gaming.Crosshair.CmdValue = 0;
				}
				else
				{
					source.Gaming.CrosshairEnable.CmdValue = 1;
					source.Gaming.Crosshair.CmdValue = dictionary[item2.CmdType];
				}
			}
			else if (item2.CmdType == CommandType.PIPPBPOff)
			{
				item2.CmdValue = dictionary[item2.CmdType];
			}
			else if (item2.CmdType == CommandType.GameTimer)
			{
				item2.CmdValue = dictionary[item2.CmdType];
				if (dictionary[item2.CmdType] == 0)
				{
					source.Gaming.GameTimerEnabled = 0;
				}
				else
				{
					source.Gaming.GameTimerEnabled = 1;
				}
			}
			else if (item2.CmdType == CommandType.CurMode)
			{
				BaseCmd baseCmd = GetStatus.Find((BaseCmd c) => c.CmdType == CommandType.CurMode);
				if (baseCmd != null)
				{
					item2.CmdValue = modeConvert.ConvertCMDByteToValue(baseCmd.CmdByte, deviceCoordinator.GetUARTVersion());
				}
				else
				{
					item2.CmdValue = 0;
				}
			}
			else if (item2.CmdType != CommandType.GameTimerSettingSelection)
			{
				item2.CmdValue = dictionary[item2.CmdType];
			}
			item2.Enabled = true;
		}
		if (source.Gaming.Mode.CmdValue != 0 && source.Perfessional.Mode.CmdValue != 0)
		{
			source.Gaming.Mode.CmdValue = 0;
			source.Perfessional.Mode.CmdValue = 0;
		}
		int[] array = HundredNumberIn(source.Image.ColorAll.CmdValue).ToArray();
		if (array.Count() <= 2)
		{
			source.Image.ColorR.CmdValue = 0;
		}
		else
		{
			source.Image.ColorR.CmdValue = array[2];
		}
		if (array.Count() <= 1)
		{
			source.Image.ColorG.CmdValue = 0;
		}
		else
		{
			source.Image.ColorG.CmdValue = array[1];
		}
		if (array.Count() <= 0)
		{
			source.Image.ColorB.CmdValue = 0;
		}
		else
		{
			source.Image.ColorB.CmdValue = array[0];
		}
		int[] array2 = HundredNumberIn(source.Image.SaturationCMY.CmdValue).ToArray();
		if (array2.Count() <= 2)
		{
			source.Image.SaturationC = 0;
		}
		else
		{
			source.Image.SaturationC = array2[2];
		}
		if (array2.Count() <= 1)
		{
			source.Image.SaturationM = 0;
		}
		else
		{
			source.Image.SaturationM = array2[1];
		}
		if (array2.Count() <= 0)
		{
			source.Image.SaturationY = 0;
		}
		else
		{
			source.Image.SaturationY = array2[0];
		}
		array2 = HundredNumberIn(source.Image.SaturationRGB.CmdValue).ToArray();
		if (array2.Count() <= 2)
		{
			source.Image.SaturationR = 0;
		}
		else
		{
			source.Image.SaturationR = array2[2];
		}
		if (array2.Count() <= 1)
		{
			source.Image.SaturationG = 0;
		}
		else
		{
			source.Image.SaturationG = array2[1];
		}
		if (array2.Count() <= 0)
		{
			source.Image.SaturationB = 0;
		}
		else
		{
			source.Image.SaturationB = array2[0];
		}
		array2 = HundredNumberIn(source.Image.HueCMY.CmdValue).ToArray();
		if (array2.Count() <= 2)
		{
			source.Image.HueC = 0;
		}
		else
		{
			source.Image.HueC = array2[2];
		}
		if (array2.Count() <= 1)
		{
			source.Image.HueM = 0;
		}
		else
		{
			source.Image.HueM = array2[1];
		}
		if (array2.Count() <= 0)
		{
			source.Image.HueY = 0;
		}
		else
		{
			source.Image.HueY = array2[0];
		}
		array2 = HundredNumberIn(source.Image.HueRGB.CmdValue).ToArray();
		if (array2.Count() <= 2)
		{
			source.Image.HueR = 0;
		}
		else
		{
			source.Image.HueR = array2[2];
		}
		if (array2.Count() <= 1)
		{
			source.Image.HueG = 0;
		}
		else
		{
			source.Image.HueG = array2[1];
		}
		if (array2.Count() <= 0)
		{
			source.Image.HueB = 0;
		}
		else
		{
			source.Image.HueB = array2[0];
		}
		curSource = source;
		if (this.OnConvertDone != null)
		{
			this.OnConvertDone(null, null);
		}
	}

	public ProfileInfo GetSourceProfile()
	{
		return curSource;
	}

	public void SetSourceProfile(ProfileInfo source)
	{
		curSource = source;
	}

	private void GetGameTimer(ProfileInfo source)
	{
		source.Gaming.GameMinTime1 = source.Gaming.GameTimerCounter1.CmdValue / timeBase;
		source.Gaming.GameSecTime1 = source.Gaming.GameTimerCounter1.CmdValue - source.Gaming.GameMinTime1 * timeBase;
		source.Gaming.GameMinTime2 = source.Gaming.GameTimerCounter2.CmdValue / timeBase;
		source.Gaming.GameSecTime2 = source.Gaming.GameTimerCounter2.CmdValue - source.Gaming.GameMinTime2 * timeBase;
		source.Gaming.GameMinTime3 = source.Gaming.GameTimerCounter3.CmdValue / timeBase;
		source.Gaming.GameSecTime3 = source.Gaming.GameTimerCounter3.CmdValue - source.Gaming.GameMinTime3 * timeBase;
		source.Gaming.GameMinTime4 = source.Gaming.GameTimerCounter4.CmdValue / timeBase;
		source.Gaming.GameSecTime4 = source.Gaming.GameTimerCounter4.CmdValue - source.Gaming.GameMinTime4 * timeBase;
	}

	private Stack<int> HundredNumberIn(int value)
	{
		if (value == 0)
		{
			return new Stack<int>();
		}
		Stack<int> stack = HundredNumberIn(value / 1000);
		stack.Push(value % 1000);
		return stack;
	}
}
