using System.Collections.Generic;
using System.ComponentModel;
using GamingMonitor.MutilLanguage;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.FileManger;

internal class FileViewModel : INotifyPropertyChanged
{
	private ProfileEditor.EditType curType;

	private ProfileEditor editor;

	private string accessText = string.Empty;

	private string titleText = string.Empty;

	private List<ProfileTypeInfo> modeInfoList;

	private DeviceCoordinator devCoordinator;

	public string AccessText
	{
		get
		{
			return accessText;
		}
		set
		{
			accessText = value;
			OnPropertyChanged("AccessText");
		}
	}

	public string TitleText
	{
		get
		{
			return titleText;
		}
		set
		{
			titleText = value;
			OnPropertyChanged("TitleText");
		}
	}

	public List<ProfileTypeInfo> ModeInfoList
	{
		get
		{
			return modeInfoList;
		}
		set
		{
			modeInfoList = value;
			OnPropertyChanged("ModeInfoList");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void Init()
	{
		devCoordinator = DeviceCoordinator.GetInstance();
		editor = ProfileEditor.GetInstance();
	}

	public void SelectFunction(ProfileEditor.EditType type)
	{
		switch (type)
		{
		case ProfileEditor.EditType.Export:
			TitleText = LanguageProvider.FindString(LanguageProvider.ResourceType.ExportProfile);
			AccessText = LanguageProvider.FindString(LanguageProvider.ResourceType.Export);
			curType = ProfileEditor.EditType.Export;
			break;
		case ProfileEditor.EditType.Import:
			TitleText = "Import Profile";
			AccessText = "Import";
			curType = ProfileEditor.EditType.Import;
			break;
		}
	}

	public void UpdateModeList()
	{
		List<ProfileTypeInfo> list = new List<ProfileTypeInfo>();
		foreach (ModeInfo mode in PageFactory.GetModeList((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion()))
		{
			list.Add(new ProfileTypeInfo
			{
				Type = mode.Type,
				Name = mode.Name,
				IsEnabled = true,
				IsSelected = false
			});
		}
		ModeInfoList = list;
	}

	public void UpdateCanSelectedMode(List<PageFactory.ModeType> tempList)
	{
		foreach (ProfileTypeInfo modeInfo in ModeInfoList)
		{
			if (tempList.IndexOf(modeInfo.Type) < 0)
			{
				modeInfo.IsEnabled = false;
			}
		}
	}

	public void SelectAll()
	{
		foreach (ProfileTypeInfo modeInfo in ModeInfoList)
		{
			if (modeInfo.IsEnabled)
			{
				modeInfo.IsSelected = true;
			}
		}
	}

	public void UnSelectAll()
	{
		foreach (ProfileTypeInfo modeInfo in ModeInfoList)
		{
			modeInfo.IsSelected = false;
		}
	}

	public bool CheckCurEditType()
	{
		if (curType == ProfileEditor.EditType.Export)
		{
			return true;
		}
		return false;
	}

	public void ExportEdit(string path)
	{
		List<PageFactory.ModeType> list = new List<PageFactory.ModeType>();
		foreach (ProfileTypeInfo modeInfo in ModeInfoList)
		{
			if (modeInfo.IsSelected)
			{
				list.Add(modeInfo.Type);
			}
		}
		editor.ExportStandardProfile(path, list);
	}

	public void ImportEdit()
	{
		List<PageFactory.ModeType> list = new List<PageFactory.ModeType>();
		foreach (ProfileTypeInfo modeInfo in ModeInfoList)
		{
			if (modeInfo.IsSelected)
			{
				list.Add(modeInfo.Type);
			}
		}
		editor.ImportStandardProfile(list, (MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion());
	}

	public void ClearImportPath()
	{
		editor.ClearSelectloadPath();
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
