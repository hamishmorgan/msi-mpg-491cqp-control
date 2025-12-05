using System;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.ThemeSetting;

namespace GamingMonitor.TabPage.Control.AIMenu.InterFace;

public interface IAIMenuCtrl
{
	event EventHandler OnAppDetected;

	event EventHandler OnProfileApplyDone;

	event EventHandler OnShowDeleteProfilePanel;

	event EventHandler OnShowAddAppPanel;

	event EventHandler OnShowOverridePanel;

	event EventHandler OnShowImportWrongFile;

	event EventHandler OnCheckMonitor;

	void Init();

	void Init_UpdateUI();

	void UpdateResizeLayout();

	bool AddDropFilePath(string path);

	bool GetProfileStatus();

	void ChangeTheme(ThemeType type);

	void SetProfileChangeStatus(bool isChanged);

	void SaveProfileChanges();

	void CancelDeleteProfile();

	void DeleteProfile();

	bool AddAIMenuProfile(string FileName, PageFactory.ModeType modeType);

	bool CheckAppExist(string FileName);

	void ImportOverrideProfile(ProfileInfo info);
}
