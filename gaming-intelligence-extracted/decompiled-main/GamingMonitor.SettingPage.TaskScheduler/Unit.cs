using System;
using System.Diagnostics;
using Microsoft.Win32.TaskScheduler;

namespace GamingMonitor.SettingPage.TaskScheduler;

internal class Unit
{
	private const string taskName = "OSDAppAutoStartUp";

	private static string FileName = AppSetting.APPFolder + "GamingIntelligence.exe";

	public static bool UpdateTaskEnabled(bool enabled)
	{
		try
		{
			using (TaskService taskService = new TaskService())
			{
				Task task = taskService.GetTask("OSDAppAutoStartUp");
				if (task == null)
				{
					return false;
				}
				TaskDefinition definition = task.Definition;
				definition.Settings.Enabled = enabled;
				definition.Settings.ExecutionTimeLimit = TimeSpan.Zero;
				definition.Settings.AllowHardTerminate = false;
				taskService.RootFolder.RegisterTaskDefinition("OSDAppAutoStartUp", definition);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static void CreateScheduleTask(bool enabled)
	{
		try
		{
			using TaskService taskService = new TaskService();
			TaskDefinition taskDefinition = taskService.NewTask();
			taskDefinition.Principal.RunLevel = TaskRunLevel.Highest;
			taskDefinition.Principal.LogonType = TaskLogonType.InteractiveToken;
			taskDefinition.Principal.GroupId = "S-1-5-32-545";
			taskDefinition.Settings.DisallowStartIfOnBatteries = false;
			taskDefinition.Settings.StopIfGoingOnBatteries = false;
			taskDefinition.Settings.StartWhenAvailable = true;
			taskDefinition.Settings.IdleSettings.StopOnIdleEnd = false;
			taskDefinition.Settings.Priority = ProcessPriorityClass.High;
			taskDefinition.Settings.MultipleInstances = TaskInstancesPolicy.IgnoreNew;
			taskDefinition.Settings.ExecutionTimeLimit = TimeSpan.Zero;
			taskDefinition.Settings.AllowHardTerminate = false;
			taskDefinition.Settings.Enabled = enabled;
			LogonTrigger logonTrigger = new LogonTrigger();
			logonTrigger.StartBoundary = new DateTime(1990, 1, 1, 0, 0, 0);
			taskDefinition.Triggers.Add(logonTrigger);
			taskDefinition.Actions.Add(new ExecAction(FileName, "-autostart"));
			taskService.RootFolder.RegisterTaskDefinition("OSDAppAutoStartUp", taskDefinition);
		}
		catch
		{
		}
	}
}
