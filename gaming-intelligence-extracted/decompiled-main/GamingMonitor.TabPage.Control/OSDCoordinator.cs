using System;
using System.Collections.Generic;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Control.OSDBehavior;
using GamingMonitor.TabPage.Control.OSDBehavior.Model;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.CombineCommand;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control;

internal class OSDCoordinator
{
	private static OSDCoordinator instance;

	private IBehaviorChanged ibehaviorchanged;

	private IBehavior ibehavior;

	public static OSDCoordinator GetInstance()
	{
		if (instance == null)
		{
			instance = new OSDCoordinator();
		}
		return instance;
	}

	public void GetDefaultSetting(CommandType type, int value, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		CommandType commandType = type;
		int cmdValue = value;
		int num = 0;
		ibehavior = BehaviorCoordinator.newInstance(model);
		Dictionary<CommandType, BaseCmdRule> dictionary = new Dictionary<CommandType, BaseCmdRule>();
		while (commandType != CommandType.None)
		{
			if (ibehavior != null)
			{
				List<BehaviorInfo> behavior = ibehavior.GetBehavior(commandType);
				if (behavior != null)
				{
					CommandType commandType2 = commandType;
					Console.WriteLine("Current Command:" + commandType);
					ibehaviorchanged = BehaviorConvertor.Convertor(model, commandType);
					foreach (BehaviorInfo item in behavior)
					{
						if (ibehaviorchanged == null)
						{
							continue;
						}
						BaseCmdRule baseCmdRule = ibehaviorchanged.ChangeValue(cmdValue, item.RelatedCmd, profile, model, version);
						if (!dictionary.ContainsKey(item.RelatedCmd) && item.RelatedCmd != type && baseCmdRule != null)
						{
							dictionary.Add(item.RelatedCmd, baseCmdRule);
						}
						if (!item.IsKeyCmd)
						{
							continue;
						}
						commandType = item.RelatedCmd;
						foreach (BaseCmd item2 in profile.BuildAllCMD(model, version))
						{
							if (item2.CmdType == commandType)
							{
								num = ((baseCmdRule == null || !dictionary[item.RelatedCmd].ValueChanged) ? item2.CmdValue : dictionary[item.RelatedCmd].CmdStatus.CmdValue);
								break;
							}
						}
					}
					cmdValue = num;
					if (commandType == commandType2)
					{
						commandType = CommandType.None;
					}
				}
				else
				{
					commandType = CommandType.None;
				}
			}
			else
			{
				commandType = CommandType.None;
			}
		}
		foreach (KeyValuePair<CommandType, BaseCmdRule> item3 in dictionary)
		{
			foreach (BaseCmd item4 in profile.BuildAllCMD(model, version))
			{
				if (item3.Value != null && item3.Key == item4.CmdType)
				{
					item4.Enabled = item3.Value.CmdStatus.Enabled;
					item4.Visible = item3.Value.CmdStatus.Visible;
					if (item3.Value.ValueChanged)
					{
						item4.CmdValue = item3.Value.CmdStatus.CmdValue;
					}
					Console.WriteLine("Changed " + item4.CmdType.ToString() + ":" + item4.Enabled + ":" + item4.CmdValue + " Visible" + item4.Visible);
					break;
				}
			}
		}
	}

	public void UpdateSetting(CommandType type, int value, ProfileInfo profile, MonitorFactory.ModelType model, int version)
	{
		CommandType commandType = type;
		int cmdValue = value;
		int num = 0;
		ibehavior = BehaviorCoordinator.newInstance(model);
		Dictionary<CommandType, BaseCmdRule> dictionary = new Dictionary<CommandType, BaseCmdRule>();
		while (commandType != CommandType.None)
		{
			if (ibehavior != null)
			{
				List<BehaviorInfo> behavior = ibehavior.GetBehavior(commandType);
				if (behavior != null)
				{
					CommandType commandType2 = commandType;
					Console.WriteLine("Current Command:" + commandType);
					ibehaviorchanged = BehaviorConvertor.Convertor(model, commandType);
					foreach (BehaviorInfo item in behavior)
					{
						if (ibehaviorchanged == null)
						{
							continue;
						}
						BaseCmdRule baseCmdRule = ibehaviorchanged.ChangeValue(cmdValue, item.RelatedCmd, profile, model, version);
						if (!dictionary.ContainsKey(item.RelatedCmd) && item.RelatedCmd != type && baseCmdRule != null)
						{
							dictionary.Add(item.RelatedCmd, baseCmdRule);
						}
						if (!item.IsKeyCmd)
						{
							continue;
						}
						commandType = item.RelatedCmd;
						foreach (BaseCmd longCMD in Converter.GetLongCMDList(profile))
						{
							if (longCMD.CmdType == commandType)
							{
								num = ((baseCmdRule == null || !dictionary[item.RelatedCmd].ValueChanged) ? longCMD.CmdValue : dictionary[item.RelatedCmd].CmdStatus.CmdValue);
								break;
							}
						}
					}
					cmdValue = num;
					if (commandType == commandType2)
					{
						commandType = CommandType.None;
					}
				}
				else
				{
					commandType = CommandType.None;
				}
			}
			else
			{
				commandType = CommandType.None;
			}
		}
		foreach (KeyValuePair<CommandType, BaseCmdRule> item2 in dictionary)
		{
			foreach (BaseCmd longCMD2 in Converter.GetLongCMDList(profile))
			{
				if (item2.Value != null && item2.Key == longCMD2.CmdType)
				{
					longCMD2.Enabled = item2.Value.CmdStatus.Enabled;
					longCMD2.Visible = item2.Value.CmdStatus.Visible;
					if (item2.Value.ValueChanged)
					{
						longCMD2.CmdValue = item2.Value.CmdStatus.CmdValue;
					}
					Console.WriteLine("Changed " + longCMD2.CmdType.ToString() + ":" + longCMD2.Enabled + ":" + longCMD2.CmdValue + " Visible" + longCMD2.Visible);
					break;
				}
			}
		}
	}
}
