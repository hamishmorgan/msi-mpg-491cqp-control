using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Threading;
using SecondScreenLibrary.SplitWindowAction;

namespace GamingMonitor.TabPage.Profile;

public class ProfileManager
{
	private object lockObj = new object();

	private bool FileSaving;

	private ProfileEditor editor;

	private DispatcherTimer editorTimer = new DispatcherTimer();

	private static ProfileManager instance;

	public ProfileManager()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		editor = ProfileEditor.GetInstance();
		editorTimer.Interval = TimeSpan.FromMilliseconds(500.0);
		editorTimer.Tick += editorTimer_Tick;
	}

	public static ProfileManager GetInstance()
	{
		if (instance == null)
		{
			instance = new ProfileManager();
		}
		return instance;
	}

	private void editorTimer_Tick(object sender, EventArgs e)
	{
		try
		{
			editorTimer.Stop();
			editor.Save();
		}
		catch
		{
		}
		finally
		{
			ChangeSavingStatus(isSaving: false);
		}
	}

	public void SetProfiles(ObservableCollection<TabInfo> profiles)
	{
		List<ProfileInfo> list = new List<ProfileInfo>();
		foreach (TabInfo profile in profiles)
		{
			if (profile.Type == PageFactory.PageType.Custom)
			{
				list.Add(profile.Info);
			}
		}
		editor.UpdateProfiles(list);
	}

	public void StartSaveTimer()
	{
		if (!editorTimer.IsEnabled && !FileSaving)
		{
			ChangeSavingStatus(isSaving: true);
			editorTimer.Start();
		}
	}

	public void StopSaveTimer()
	{
		ChangeSavingStatus(isSaving: false);
		editorTimer.Stop();
	}

	private void ChangeSavingStatus(bool isSaving)
	{
		lock (lockObj)
		{
			FileSaving = isSaving;
		}
	}

	public void SetActionFiles(ObservableCollection<ActionInfo> acts)
	{
		editor.UpdateActionFile(acts);
	}

	public ObservableCollection<ActionInfo> LoadActionFile()
	{
		return editor.LoadActionFile();
	}

	public void SetActionListFiles(List<int> actList)
	{
		editor.UpdateActionFileList(actList);
	}

	public List<int> LoadActionList()
	{
		return editor.LoadActionListFile();
	}
}
