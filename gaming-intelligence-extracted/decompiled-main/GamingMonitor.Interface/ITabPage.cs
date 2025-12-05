using System;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.ThemeSetting;

namespace GamingMonitor.Interface;

public interface ITabPage
{
	event EventHandler OnDelect;

	event EventHandler OnChangeProfile;

	event EventHandler OnLoadProfileDone;

	event EventHandler OnApplySetting;

	event EventHandler OnSettingDone;

	event EventHandler OnFreeSyncChange;

	event EventHandler OnCheckMonitor;

	event EventHandler OnAfterCheckCommandDone;

	event EventHandler OnOSDFunctionChange;

	event EventHandler OnOSDFunctionChangeLayout;

	event EventHandler OnSystemSettingDone;

	event EventHandler OnHDRGrayOutModeToReloadMonitor;

	event EventHandler OnLoadMonitorUpdateProfileHDRStatus;

	event EventHandler OnChangeStreamTypeWithWrongMode;

	event EventHandler OnExportProfile;

	event EventHandler OnImportProfile;

	event EventHandler OnFileFormatError;

	void Init_UpdateUI();

	void Select();

	void Unselect();

	void Delete();

	void LoadMonitorStatus(object monitorData);

	void LoadMonitorStatus(object monitorData, object monitorBehavior, int HDRStatus);

	void RemoveEvent();

	void AddEvent();

	void CancelImportProfile();

	void ChangeTheme(ThemeType type);

	GlobalSetting GetGlobalSetting();

	void ReceiveNaviKeySetting(object data);

	void SetCurrentControlType();
}
