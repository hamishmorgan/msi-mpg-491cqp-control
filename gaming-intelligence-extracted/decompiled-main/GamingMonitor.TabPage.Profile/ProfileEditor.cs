using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Xml;
using GamingMonitor.Monitor.IconOnScreen;
using GamingMonitor.MutilLanguage;
using GamingMonitor.SettingPage;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;
using Newtonsoft.Json;
using SecondScreenLibrary.SplitWindowAction;

namespace GamingMonitor.TabPage.Profile;

public class ProfileEditor
{
	public enum EditType
	{
		Export,
		Import
	}

	private static ProfileEditor Instance;

	public static string Version = "0_4";

	private string CustomFilePath = "C:\\Program Files\\GamingIntelligence\\Profile\\Custom";

	private string StandardFilePath = "C:\\Program Files\\GamingIntelligence\\Profile\\Standard";

	private string HotkeyFilePath = "C:\\Program Files\\GamingIntelligence\\Setting\\Hotkey";

	private string CustomFileSavePath = AppSetting.AppDataFolder + "\\GamingIntelligence\\Profile\\Custom";

	private string StandardFileSavePath = AppSetting.AppDataFolder + "\\GamingIntelligence\\Profile\\Standard";

	private string HotkeyFileSavePath = AppSetting.AppDataFolder + "\\GamingIntelligence\\Setting\\Hotkey";

	private string iconPosSavePath = AppSetting.AppDataFolder + "\\GamingIntelligence\\IconPosition";

	private string ByVersionFilePath = AppSetting.AppDataFolder + "\\GamingIntelligence\\Profile\\";

	private string ByVersionCustomFilePath = string.Empty;

	private string ByVersionStandardFilePath = string.Empty;

	private string TempCustomFileName = "TempCustomProfile.txt";

	private string CustomFileName = "CustomProfile.txt";

	private string StandardFileName = "StandardProfile.txt";

	private string HotkeyFileName = "HotkeySetting.txt";

	private object lockObj = new object();

	private string AIMenuFileName = "AIMenu.txt";

	private object lockObjAI = new object();

	private List<ProfileInfo> curProfile;

	private List<ProfileInfo> curStandardProfile;

	private string ActionFilePath = AppSetting.APPFolder + "\\Action";

	private ObservableCollection<ActionInfo> curActFiles;

	private List<int> curActFileList;

	private string ActionFileName = "ActionFile.txt";

	private string ActionListFileName = "ActionFileList.txt";

	private string iconPosPath = "C:\\Program Files\\GamingIntelligence\\IconPosition";

	private Dictionary<string, List<IconPosition>> curIconPos;

	private string curModelName = string.Empty;

	private ConvertFactory modeConverter = ConvertFactory.GetInstance();

	public const string DefaultVersion = "Default";

	private string profileItemsOrderPath = "C:\\Program Files\\GamingIntelligence\\Profile";

	private string profileItemsOrderName = "ProfileOrder.txt";

	private string profileItemsCollapseName = "ProfileCollapse.txt";

	private string loadSelectedModePath = string.Empty;

	private Dictionary<PageFactory.ModeType, bool> ModeEnabled = new Dictionary<PageFactory.ModeType, bool>
	{
		{
			PageFactory.ModeType.HDR,
			true
		},
		{
			PageFactory.ModeType.AdobeRGB,
			true
		},
		{
			PageFactory.ModeType.DisplayP3,
			true
		},
		{
			PageFactory.ModeType.BlackWhite,
			true
		}
	};

	private List<int> profileItemsOrder = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7 };

	private List<bool> profileItemsCollapse = new List<bool> { true, true, true, true, true, true, true, true };

	public event EventHandler ImportDone;

	public static ProfileEditor GetInstance()
	{
		if (Instance == null)
		{
			Instance = new ProfileEditor();
		}
		return Instance;
	}

	public void ExportStandardProfile(string path, List<PageFactory.ModeType> selectedList)
	{
		try
		{
			if (curStandardProfile == null)
			{
				return;
			}
			string empty = string.Empty;
			List<ProfileInfo> list = new List<ProfileInfo>();
			foreach (ProfileInfo item in curStandardProfile)
			{
				foreach (PageFactory.ModeType selected in selectedList)
				{
					if (item.Type == selected)
					{
						list.Add(item);
						break;
					}
				}
			}
			empty = string.Empty;
			empty = JsonConvert.SerializeObject(list);
			File.WriteAllText(path, empty);
		}
		catch
		{
		}
	}

	public void ImportStandardProfile(List<PageFactory.ModeType> selectedList, MonitorFactory.ModelType model, int UARTVersion)
	{
		try
		{
			if (string.IsNullOrEmpty(loadSelectedModePath))
			{
				return;
			}
			modeConverter.Init(model);
			string text = File.ReadAllText(loadSelectedModePath);
			List<ProfileInfo> list = JsonConvert.DeserializeObject<List<ProfileInfo>>(text);
			if (list != null && text.Count() > 0)
			{
				foreach (PageFactory.ModeType m in selectedList)
				{
					ProfileInfo profileInfo = curStandardProfile.Find((ProfileInfo s) => s.Type == m);
					ProfileInfo profileInfo2 = list.Find((ProfileInfo j) => j.Type == m);
					if (profileInfo == null || profileInfo2 == null)
					{
						continue;
					}
					profileInfo.FileName = profileInfo2.FileName;
					profileInfo.Version = profileInfo2.Version;
					profileInfo.ModelIndex = profileInfo2.ModelIndex;
					profileInfo.ModeVersion = profileInfo2.ModeVersion;
					profileInfo.Gaming.GameTimerEnabled = profileInfo2.Gaming.GameTimerEnabled;
					profileInfo.Gaming.GameTimerSelectedIndex = profileInfo2.Gaming.GameTimerSelectedIndex;
					profileInfo.Gaming.GameMinTime1 = profileInfo2.Gaming.GameMinTime1;
					profileInfo.Gaming.GameMinTime2 = profileInfo2.Gaming.GameMinTime2;
					profileInfo.Gaming.GameMinTime3 = profileInfo2.Gaming.GameMinTime3;
					profileInfo.Gaming.GameMinTime4 = profileInfo2.Gaming.GameMinTime4;
					profileInfo.Gaming.GameSecTime1 = profileInfo2.Gaming.GameSecTime1;
					profileInfo.Gaming.GameSecTime2 = profileInfo2.Gaming.GameSecTime2;
					profileInfo.Gaming.GameSecTime3 = profileInfo2.Gaming.GameSecTime3;
					profileInfo.Gaming.GameSecTime4 = profileInfo2.Gaming.GameSecTime4;
					profileInfo.Image.ColorR.CmdValue = profileInfo2.Image.ColorR.CmdValue;
					profileInfo.Image.ColorG.CmdValue = profileInfo2.Image.ColorG.CmdValue;
					profileInfo.Image.ColorB.CmdValue = profileInfo2.Image.ColorB.CmdValue;
					profileInfo.Gaming.ScreenAssistancePX = profileInfo2.Gaming.ScreenAssistancePX;
					profileInfo.Gaming.ScreenAssistancePY = profileInfo2.Gaming.ScreenAssistancePY;
					profileInfo.Gaming.AlarmClockPX = profileInfo2.Gaming.AlarmClockPX;
					profileInfo.Gaming.AlarmClockPY = profileInfo2.Gaming.AlarmClockPY;
					profileInfo.Gaming.RefreshRatePX = profileInfo2.Gaming.RefreshRatePX;
					profileInfo.Gaming.RefreshRatePY = profileInfo2.Gaming.RefreshRatePY;
					profileInfo.PIPPBP.PIPPX = profileInfo2.PIPPBP.PIPPX;
					profileInfo.PIPPBP.PIPPY = profileInfo2.PIPPBP.PIPPY;
					foreach (BaseCmd cmd in profileInfo2.BuildAllCMD(model, UARTVersion))
					{
						IEnumerable<BaseCmd> enumerable = from c in profileInfo.BuildAllCMD(model, UARTVersion)
							where c.CmdType == cmd.CmdType
							select c;
						if (enumerable != null && enumerable.Count() != 0)
						{
							enumerable.First().CmdValue = cmd.CmdValue;
							enumerable.First().Enabled = cmd.Enabled;
							enumerable.First().DelayTime = cmd.DelayTime;
						}
					}
				}
			}
		}
		catch
		{
		}
		loadSelectedModePath = string.Empty;
		if (this.ImportDone != null)
		{
			this.ImportDone(null, null);
		}
	}

	public void ClearSelectloadPath()
	{
		loadSelectedModePath = string.Empty;
	}

	public bool GetFileModes(string path, out List<PageFactory.ModeType> modeList)
	{
		loadSelectedModePath = path;
		List<ProfileInfo> list = null;
		modeList = null;
		string value = File.ReadAllText(path);
		try
		{
			list = JsonConvert.DeserializeObject<List<ProfileInfo>>(value);
		}
		catch (Exception)
		{
			return false;
		}
		List<PageFactory.ModeType> list2 = new List<PageFactory.ModeType>();
		if (list == null)
		{
			return false;
		}
		foreach (ProfileInfo item in list)
		{
			list2.Add(item.Type);
		}
		modeList = list2;
		return true;
	}

	public void ChangeProfileItemOrder(int A, int B)
	{
		int index = profileItemsOrder.IndexOf(A);
		int index2 = profileItemsOrder.IndexOf(B);
		bool item = profileItemsCollapse[index];
		profileItemsOrder.Remove(A);
		profileItemsOrder.Insert(index2, A);
		profileItemsCollapse.RemoveAt(index);
		profileItemsCollapse.Insert(index2, item);
	}

	public void SetItemCollapse(int id, bool isCollapse)
	{
		int index = profileItemsOrder.IndexOf(id);
		profileItemsCollapse[index] = isCollapse;
		SaveProfileItemCollapse();
	}

	public void SetAllItemCollaspeStatus(bool isCollaspe)
	{
		for (int i = 0; i < profileItemsCollapse.Count; i++)
		{
			profileItemsCollapse[i] = isCollaspe;
		}
		SaveProfileItemCollapse();
	}

	public void SaveProfileItemOrder()
	{
		try
		{
			string contents = JsonConvert.SerializeObject(profileItemsOrder);
			if (!Directory.Exists(profileItemsOrderPath))
			{
				Directory.CreateDirectory(profileItemsOrderPath);
			}
			File.WriteAllText(profileItemsOrderPath + "\\" + profileItemsOrderName, contents);
		}
		catch
		{
		}
		SaveProfileItemCollapse();
	}

	public void SaveProfileItemCollapse()
	{
		try
		{
			string contents = JsonConvert.SerializeObject(profileItemsCollapse);
			if (!Directory.Exists(profileItemsOrderPath))
			{
				Directory.CreateDirectory(profileItemsOrderPath);
			}
			File.WriteAllText(profileItemsOrderPath + "\\" + profileItemsCollapseName, contents);
		}
		catch
		{
		}
	}

	public void LoadProfileItemOrder()
	{
		try
		{
			List<int> list = JsonConvert.DeserializeObject<List<int>>(File.ReadAllText(profileItemsOrderPath + "\\" + profileItemsOrderName));
			if (list != null)
			{
				profileItemsOrder = list;
			}
		}
		catch (Exception ex)
		{
			Console.Write(ex.Message);
		}
		try
		{
			List<bool> list2 = JsonConvert.DeserializeObject<List<bool>>(File.ReadAllText(profileItemsOrderPath + "\\" + profileItemsCollapseName));
			if (list2 != null)
			{
				profileItemsCollapse = list2;
			}
		}
		catch (Exception ex2)
		{
			Console.Write(ex2.Message);
		}
	}

	public List<int> GetSavedItemOrder()
	{
		return profileItemsOrder;
	}

	public List<bool> GetSavedItemsCollapse()
	{
		return profileItemsCollapse;
	}

	public void SaveAIMenuFile(MonitorFactory.ModelType model, int UARTVersion, List<ProfileInfo> profiles)
	{
		lock (lockObjAI)
		{
			string empty = string.Empty;
			string text = string.Empty;
			_ = string.Empty;
			if (curStandardProfile != null && curStandardProfile.Count > 0)
			{
				try
				{
					text = model.ToString();
					modeConverter.Init(model);
					modeConverter.GetModeVersion(UARTVersion).ToString();
				}
				catch
				{
				}
			}
			try
			{
				if (profiles == null)
				{
					return;
				}
				string empty2 = string.Empty;
				string empty3 = string.Empty;
				empty = JsonConvert.SerializeObject(profiles);
				ByVersionCustomFilePath = ByVersionFilePath + text + "\\AIMenu\\";
				if (!Directory.Exists(ByVersionCustomFilePath))
				{
					Directory.CreateDirectory(ByVersionCustomFilePath);
				}
				empty3 = text + "_TempAIMenu.txt";
				empty2 = text + "_AIMenu.txt";
				File.WriteAllText(ByVersionCustomFilePath + empty3, empty);
				if (Directory.Exists(ByVersionCustomFilePath) && File.Exists(ByVersionCustomFilePath + empty3))
				{
					empty = File.ReadAllText(ByVersionCustomFilePath + empty3);
					List<ProfileInfo> list = JsonConvert.DeserializeObject<List<ProfileInfo>>(empty);
					if (profiles.Count == 0)
					{
						File.Copy(ByVersionCustomFilePath + empty3, ByVersionCustomFilePath + empty2, overwrite: true);
					}
					else if (list != null && list.Count > 0)
					{
						File.Copy(ByVersionCustomFilePath + empty3, ByVersionCustomFilePath + empty2, overwrite: true);
					}
				}
			}
			catch
			{
			}
		}
	}

	public List<ProfileInfo> LoadAIMenuFile(MonitorFactory.ModelType model, int UARTVersion)
	{
		lock (lockObjAI)
		{
			List<ProfileInfo> result = new List<ProfileInfo>();
			try
			{
				modeConverter.Init(model);
				string text = string.Empty;
				ByVersionCustomFilePath = ByVersionFilePath + model.ToString() + "\\AIMenu\\";
				string text2 = model.ToString() + "_AIMenu.txt";
				if (text.Equals(string.Empty))
				{
					text = File.ReadAllText(ByVersionCustomFilePath + text2);
				}
				List<ProfileInfo> list = JsonConvert.DeserializeObject<List<ProfileInfo>>(text);
				list[0].ModelIndex = (int)model;
				list[0].ModeVersion = UARTVersion;
				if (list == null)
				{
					return result;
				}
				if (list != null)
				{
					result = list;
				}
			}
			catch
			{
			}
			return result;
		}
	}

	public void UpdateActionFileList(List<int> actFileList)
	{
		lock (lockObj)
		{
			curActFileList = actFileList;
		}
	}

	public void UpdateActionFile(ObservableCollection<ActionInfo> actFiles)
	{
		lock (lockObj)
		{
			curActFiles = actFiles;
		}
	}

	public void SaveActionFile(ObservableCollection<ActionInfo> actFiles)
	{
		try
		{
			string contents = JsonConvert.SerializeObject(actFiles);
			if (!Directory.Exists(ActionFilePath))
			{
				Directory.CreateDirectory(ActionFilePath);
			}
			File.WriteAllText(ActionFilePath + "\\" + ActionFileName, contents);
		}
		catch
		{
		}
	}

	public ObservableCollection<ActionInfo> LoadActionFile()
	{
		try
		{
			ObservableCollection<ActionInfo> observableCollection = JsonConvert.DeserializeObject<ObservableCollection<ActionInfo>>(File.ReadAllText(ActionFilePath + "\\" + ActionFileName));
			if (observableCollection != null)
			{
				return observableCollection;
			}
		}
		catch (Exception ex)
		{
			Console.Write(ex.Message);
		}
		return null;
	}

	public List<int> LoadActionListFile()
	{
		try
		{
			List<int> list = JsonConvert.DeserializeObject<List<int>>(File.ReadAllText(ActionFilePath + "\\" + ActionListFileName));
			if (list != null)
			{
				return list;
			}
		}
		catch
		{
		}
		return null;
	}

	public void Save()
	{
		lock (lockObj)
		{
			string empty = string.Empty;
			string text = string.Empty;
			_ = string.Empty;
			if (curStandardProfile != null && curStandardProfile.Count > 0)
			{
				try
				{
					text = ((MonitorFactory.ModelType)curStandardProfile[0].ModelIndex/*cast due to .constrained prefix*/).ToString();
					modeConverter.Init((MonitorFactory.ModelType)curStandardProfile[0].ModelIndex);
					modeConverter.GetModeVersion(curStandardProfile[0].ModeVersion).ToString();
				}
				catch
				{
				}
			}
			try
			{
				if (curProfile == null)
				{
					return;
				}
				string empty2 = string.Empty;
				string empty3 = string.Empty;
				empty = JsonConvert.SerializeObject(curProfile);
				ByVersionCustomFilePath = ByVersionFilePath + text + "\\Custom\\";
				if (!Directory.Exists(ByVersionCustomFilePath))
				{
					Directory.CreateDirectory(ByVersionCustomFilePath);
				}
				empty3 = text + "_TempCustom.txt";
				empty2 = text + "_Custom.txt";
				File.WriteAllText(ByVersionCustomFilePath + empty3, empty);
				if (!Directory.Exists(ByVersionCustomFilePath) || !File.Exists(ByVersionCustomFilePath + empty3))
				{
					return;
				}
				empty = File.ReadAllText(ByVersionCustomFilePath + empty3);
				List<ProfileInfo> list = JsonConvert.DeserializeObject<List<ProfileInfo>>(empty);
				if (curProfile.Count == 0)
				{
					File.Copy(ByVersionCustomFilePath + empty3, ByVersionCustomFilePath + empty2, overwrite: true);
				}
				else if (list != null && list.Count > 0)
				{
					File.Copy(ByVersionCustomFilePath + empty3, ByVersionCustomFilePath + empty2, overwrite: true);
				}
			}
			catch
			{
			}
			try
			{
				if (curStandardProfile == null)
				{
					return;
				}
				ByVersionStandardFilePath = ByVersionFilePath + text + "\\Standard\\";
				string empty4 = string.Empty;
				empty = string.Empty;
				empty = JsonConvert.SerializeObject(curStandardProfile);
				empty4 = text + "_Standard.txt";
				if (!Directory.Exists(ByVersionStandardFilePath))
				{
					Directory.CreateDirectory(ByVersionStandardFilePath);
				}
				File.WriteAllText(ByVersionStandardFilePath + empty4, empty);
			}
			catch
			{
			}
			try
			{
				if (curActFiles != null)
				{
					empty = string.Empty;
					empty = JsonConvert.SerializeObject(curActFiles);
					if (!Directory.Exists(ActionFilePath))
					{
						Directory.CreateDirectory(ActionFilePath);
					}
					File.WriteAllText(ActionFilePath + "\\" + ActionFileName, empty);
				}
			}
			catch
			{
			}
			try
			{
				if (curActFileList != null)
				{
					empty = string.Empty;
					empty = JsonConvert.SerializeObject(curActFileList);
					if (!Directory.Exists(ActionFilePath))
					{
						Directory.CreateDirectory(ActionFilePath);
					}
					File.WriteAllText(ActionFilePath + "\\" + ActionListFileName, empty);
				}
			}
			catch
			{
			}
			try
			{
				if (curIconPos != null)
				{
					if (!Directory.Exists(iconPosSavePath))
					{
						Directory.CreateDirectory(iconPosSavePath);
					}
					SaveIconPosData(curModelName, curIconPos);
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
		}
	}

	public void UpdataStandardProfile(List<ProfileInfo> profile)
	{
		lock (lockObj)
		{
			curStandardProfile = profile;
		}
	}

	public void UpdateProfiles(List<ProfileInfo> profiles)
	{
		lock (lockObj)
		{
			curProfile = profiles;
		}
	}

	public List<ProfileInfo> LoadProfiles(MonitorFactory.ModelType model, int UARTVersion)
	{
		lock (lockObj)
		{
			List<ProfileInfo> result = new List<ProfileInfo>();
			try
			{
				modeConverter.Init(model);
				curProfile = null;
				string text = string.Empty;
				bool flag = false;
				ByVersionCustomFilePath = ByVersionFilePath + model.ToString() + "\\Custom\\";
				string text2 = model.ToString() + "_Custom.txt";
				if (!Directory.Exists(ByVersionCustomFilePath))
				{
					if (!Directory.Exists(CustomFilePath))
					{
						return result;
					}
					if (File.Exists(CustomFilePath + "\\" + CustomFileName))
					{
						flag = true;
						text = File.ReadAllText(CustomFilePath + "\\" + CustomFileName);
					}
				}
				else if (!File.Exists(ByVersionCustomFilePath + text2) && File.Exists(CustomFilePath + "\\" + CustomFileName))
				{
					flag = true;
					text = File.ReadAllText(CustomFilePath + "\\" + CustomFileName);
				}
				if (text.Equals(string.Empty))
				{
					text = File.ReadAllText(ByVersionCustomFilePath + text2);
				}
				List<ProfileInfo> list = JsonConvert.DeserializeObject<List<ProfileInfo>>(text);
				list[0].ModelIndex = (int)model;
				list[0].ModeVersion = UARTVersion;
				if (flag)
				{
					list[0].Version = Version;
				}
				if (list == null)
				{
					return result;
				}
				if (list != null)
				{
					curProfile = list;
					result = list;
				}
			}
			catch
			{
			}
			return result;
		}
	}

	public ProfileInfo LoadStandardProfile(MonitorFactory.ModelType model, int UARTVersion)
	{
		lock (lockObj)
		{
			try
			{
				modeConverter.Init(model);
				curStandardProfile = null;
				ByVersionStandardFilePath = ByVersionFilePath + model.ToString() + "\\Standard\\";
				string text = model.ToString() + "_Standard.txt";
				if (!File.Exists(ByVersionStandardFilePath + text))
				{
					return null;
				}
				string text2 = File.ReadAllText(ByVersionStandardFilePath + text);
				List<ProfileInfo> list = JsonConvert.DeserializeObject<List<ProfileInfo>>(text2);
				if (list != null && text2.Count() > 0)
				{
					curStandardProfile = list;
					foreach (ProfileInfo item in curStandardProfile)
					{
						item.FileName = LanguageProvider.FindString(LanguageProvider.ResourceType.Standard);
						item.CurMode.CmdValue = modeConverter.ConvertModeTypeToModeIndex(item.Type, UARTVersion);
					}
					return list.First();
				}
			}
			catch
			{
			}
			return null;
		}
	}

	public List<ProfileInfo> GetStandardProfiles()
	{
		try
		{
			if (curStandardProfile.Count > 0)
			{
				return curStandardProfile;
			}
		}
		catch
		{
		}
		return null;
	}

	public List<ProfileInfo> GetStandardTemplates()
	{
		try
		{
			List<ProfileInfo> list = JsonConvert.DeserializeObject<List<ProfileInfo>>(File.ReadAllText(StandardFilePath + "\\" + StandardFileName));
			if (list != null)
			{
				return list;
			}
		}
		catch
		{
		}
		return null;
	}

	public void SaveHotkey(List<BaseHotkeySetting> hotkeys)
	{
		try
		{
			string contents = JsonConvert.SerializeObject(hotkeys);
			if (!Directory.Exists(HotkeyFileSavePath))
			{
				Directory.CreateDirectory(HotkeyFileSavePath);
			}
			File.WriteAllText(HotkeyFileSavePath + "\\" + HotkeyFileName, contents);
		}
		catch
		{
		}
	}

	public List<BaseHotkeySetting> LoadHotkey()
	{
		try
		{
			if (!File.Exists(HotkeyFileSavePath + "\\" + HotkeyFileName))
			{
				return null;
			}
			List<BaseHotkeySetting> list = JsonConvert.DeserializeObject<List<BaseHotkeySetting>>(File.ReadAllText(HotkeyFileSavePath + "\\" + HotkeyFileName));
			if (list != null)
			{
				return list;
			}
		}
		catch
		{
		}
		return null;
	}

	public void ExportProfile(string path, ProfileInfo profile)
	{
		lock (lockObj)
		{
			try
			{
				string contents = JsonConvert.SerializeObject(profile);
				File.WriteAllText(path, contents);
			}
			catch
			{
			}
		}
	}

	public ProfileInfo ImportProfile(string path)
	{
		lock (lockObj)
		{
			try
			{
				ProfileInfo profileInfo = JsonConvert.DeserializeObject<ProfileInfo>(File.ReadAllText(path));
				if (profileInfo.Version.Equals("Default"))
				{
					profileInfo.ModelIndex = curStandardProfile[0].ModelIndex;
					profileInfo.ModeVersion = curStandardProfile[0].ModeVersion;
					profileInfo.Version = Version;
				}
				if (profileInfo != null)
				{
					return profileInfo;
				}
			}
			catch
			{
			}
			return null;
		}
	}

	public Dictionary<string, List<IconPosition>> GetModelPosData(MonitorFactory.ModelType model)
	{
		if (!Directory.Exists(iconPosSavePath))
		{
			Directory.CreateDirectory(iconPosSavePath);
		}
		if (File.Exists(iconPosSavePath + "\\" + model.ToString() + ".xml"))
		{
			return LoadIconPosData(model);
		}
		return null;
	}

	public void SaveIconPosData(string model, Dictionary<string, List<IconPosition>> datas)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		try
		{
			if (!Directory.Exists(iconPosSavePath))
			{
				Directory.CreateDirectory(iconPosSavePath);
			}
			XmlDocument val = new XmlDocument();
			val.PreserveWhitespace = true;
			XmlElement val2 = val.CreateElement("IconPosition");
			((XmlNode)val).AppendChild((XmlNode)(object)val2);
			XmlElement val3 = val.CreateElement("ModeList");
			((XmlNode)val2).AppendChild((XmlNode)(object)val3);
			foreach (KeyValuePair<string, List<IconPosition>> data in datas)
			{
				XmlElement val4 = val.CreateElement("Profile");
				val4.SetAttribute("Name", data.Key);
				foreach (IconPosition item in data.Value)
				{
					XmlElement val5 = val.CreateElement("Icon");
					val5.SetAttribute("Type", item.CmdType.ToString());
					val5.SetAttribute("X", item.PosX.ToString());
					val5.SetAttribute("Y", item.PosY.ToString());
					((XmlNode)val4).AppendChild((XmlNode)(object)val5);
				}
				((XmlNode)val3).AppendChild((XmlNode)(object)val4);
			}
			val.Save(iconPosSavePath + "\\" + model + ".xml");
		}
		catch
		{
		}
	}

	public Dictionary<string, List<IconPosition>> LoadIconPosData(MonitorFactory.ModelType model)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		Dictionary<string, List<IconPosition>> dictionary = new Dictionary<string, List<IconPosition>>();
		try
		{
			if (File.Exists(iconPosSavePath + "\\" + model.ToString() + ".xml"))
			{
				XmlDocument val = new XmlDocument();
				string text = iconPosSavePath + "\\" + model.ToString() + ".xml";
				val.Load(text);
				XmlElement val2 = (XmlElement)((XmlNode)val).SelectSingleNode("IconPosition").SelectSingleNode("ModeList");
				if (val2 != null)
				{
					foreach (XmlElement childNode in ((XmlNode)val2).ChildNodes)
					{
						XmlElement val3 = childNode;
						List<IconPosition> list = new List<IconPosition>();
						foreach (XmlElement childNode2 in ((XmlNode)val3).ChildNodes)
						{
							XmlElement val4 = childNode2;
							list.Add(new IconPosition((CommandType)Enum.Parse(typeof(CommandType), val4.GetAttribute("Type")))
							{
								PosX = Convert.ToInt32(val4.GetAttribute("X")),
								PosY = Convert.ToInt32(val4.GetAttribute("Y"))
							});
						}
						dictionary.Add(val3.GetAttribute("Name"), list);
					}
				}
			}
		}
		catch
		{
		}
		return dictionary;
	}

	public void UpdateIconPosData(MonitorFactory.ModelType model, Dictionary<string, List<IconPosition>> datas)
	{
		lock (lockObj)
		{
			curIconPos = datas;
			curModelName = model.ToString();
		}
	}

	public void SetModeEnable(PageFactory.ModeType mode, bool isEnable)
	{
		if (ModeEnabled.ContainsKey(mode))
		{
			ModeEnabled[mode] = isEnable;
		}
	}

	public bool GetModeEnalbe(PageFactory.ModeType mode)
	{
		if (ModeEnabled.ContainsKey(mode))
		{
			return ModeEnabled[mode];
		}
		return true;
	}
}
