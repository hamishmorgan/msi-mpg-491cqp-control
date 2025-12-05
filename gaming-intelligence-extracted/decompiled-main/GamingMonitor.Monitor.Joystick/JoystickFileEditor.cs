using System.Collections.Generic;
using System.IO;
using GamingMonitor.Features.Joystick.Info;
using MonitorControlLibrary;
using Newtonsoft.Json;

namespace GamingMonitor.Monitor.Joystick;

internal class JoystickFileEditor
{
	private string SavePath = AppSetting.AppDataFolder + "\\GamingIntelligence\\Joystick";

	private static JoystickFileEditor instance;

	private bool TestSetting = true;

	public static JoystickFileEditor GetInstance()
	{
		if (instance == null)
		{
			instance = new JoystickFileEditor();
		}
		return instance;
	}

	public List<JoystickFileInfo> LoadFile(MonitorFactory.ModelType model, string deviceID, string port)
	{
		List<JoystickFileInfo> result = new List<JoystickFileInfo>();
		try
		{
			_ = string.Empty;
			if (Directory.Exists(SavePath))
			{
				string empty = string.Empty;
				empty = ((!TestSetting) ? (model.ToString() + "_" + port + ".txt") : (model.ToString() + "_" + deviceID + "_" + port + ".txt"));
				if (File.Exists(SavePath + "\\" + empty))
				{
					List<JoystickFileInfo> list = JsonConvert.DeserializeObject<List<JoystickFileInfo>>(File.ReadAllText(SavePath + "\\" + empty));
					if (list != null)
					{
						result = list;
					}
				}
			}
		}
		catch
		{
		}
		return result;
	}

	public void SaveFile(List<JoystickFileInfo> file, MonitorFactory.ModelType model, string deviceID, string port)
	{
		string text = string.Empty;
		try
		{
			if (file == null)
			{
				return;
			}
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (TestSetting)
			{
				empty2 = "Temp_" + model.ToString() + "_" + deviceID + "_" + port + ".txt";
				empty = model.ToString() + "_" + deviceID + "_" + port + ".txt";
			}
			else
			{
				empty2 = "Temp_" + model.ToString() + "_" + port + ".txt";
				empty = model.ToString() + "_" + port + ".txt";
			}
			text = JsonConvert.SerializeObject(file);
			if (!Directory.Exists(SavePath))
			{
				Directory.CreateDirectory(SavePath);
			}
			File.WriteAllText(SavePath + "\\" + empty2, text);
			if (Directory.Exists(SavePath) && File.Exists(SavePath + "\\" + empty2))
			{
				text = File.ReadAllText(SavePath + "\\" + empty2);
				List<JoystickFileInfo> list = JsonConvert.DeserializeObject<List<JoystickFileInfo>>(text);
				if (file.Count == 0)
				{
					File.Copy(SavePath + "\\" + empty2, SavePath + "\\" + empty, overwrite: true);
				}
				else if (list != null && list.Count > 0)
				{
					File.Copy(SavePath + "\\" + empty2, SavePath + "\\" + empty, overwrite: true);
				}
			}
		}
		catch
		{
			text.IndexOf("-");
			_ = 0;
		}
	}
}
