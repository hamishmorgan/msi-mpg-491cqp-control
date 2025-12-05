using System.Collections.Generic;
using System.Collections.ObjectModel;
using GamingMonitor.TabPage;
using GamingMonitor.TabPage.Profile;
using MonitorControlLibrary.Helper;

namespace GamingMonitor;

internal class AppLinkFilter
{
	private Dictionary<string, string> AppLinkDictionary = new Dictionary<string, string>();

	private ObservableCollection<TabInfo> CurProfileCollection;

	private ProfileInfo PreProfileInfo;

	private static AppLinkFilter instance;

	private string AppName = AppSetting.APPFolder + "GamingIntelligence.exe";

	public static AppLinkFilter GetInstance()
	{
		if (instance == null)
		{
			instance = new AppLinkFilter();
		}
		return instance;
	}

	public void ApplyAppLinkProfile(string appName)
	{
		string key = appName.ToLowerInvariant();
		if (AppLinkDictionary.ContainsKey(key))
		{
			foreach (TabInfo item in CurProfileCollection)
			{
				if (item.Info.FileName.Equals(AppLinkDictionary[key]) && item.IsEnabled)
				{
					item.TabSelected = true;
					break;
				}
			}
			return;
		}
		foreach (TabInfo item2 in CurProfileCollection)
		{
			if (item2.Info.FileName.Equals(PreProfileInfo.FileName) && item2.IsEnabled)
			{
				item2.TabSelected = true;
				break;
			}
		}
	}

	public void AddLink(string AppPath, string profileName)
	{
		if (!AppLinkDictionary.ContainsKey(AppPath.ToLowerInvariant()))
		{
			AppLinkDictionary.Add(AppPath.ToLowerInvariant(), profileName);
		}
	}

	public void ReNameAppLink(string newName, string oldName)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> item in AppLinkDictionary)
		{
			if (item.Value.Equals(oldName))
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		foreach (KeyValuePair<string, string> item2 in dictionary)
		{
			AppLinkDictionary.Remove(item2.Key);
			AppLinkDictionary.Add(item2.Key, newName);
		}
	}

	public void RemoveLink(string FileName)
	{
		if (AppLinkDictionary.ContainsKey(FileName))
		{
			AppLinkDictionary.Remove(FileName);
		}
	}

	public bool CheckAppLinkExist(string name)
	{
		if (BlackListManager.CheckAppNameInList(name.ToLowerInvariant()))
		{
			return true;
		}
		if (AppLinkDictionary.ContainsKey(name.ToLowerInvariant()))
		{
			return true;
		}
		return false;
	}

	public void SetPreProfile(ProfileInfo Info)
	{
		PreProfileInfo = Info;
	}

	public void InitApplinkFilterStatus(ObservableCollection<TabInfo> tempCollection)
	{
		CurProfileCollection = tempCollection;
		SetPreProfile(CurProfileCollection[0].Info);
		if (AppLinkDictionary != null)
		{
			AppLinkDictionary.Clear();
		}
	}
}
