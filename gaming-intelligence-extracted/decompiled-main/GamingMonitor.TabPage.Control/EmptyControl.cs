using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile.Info;
using GamingMonitor.ThemeSetting;

namespace GamingMonitor.TabPage.Control;

public class EmptyControl : UserControl, ITabPage, IComponentConnector
{
	private bool _contentLoaded;

	public event EventHandler OnDelect;

	public event EventHandler OnChangeProfile;

	public event EventHandler OnLoadProfileDone;

	public event EventHandler OnApplySetting;

	public event EventHandler OnSettingDone;

	public event EventHandler OnFreeSyncChange;

	public event EventHandler OnControlInitDone;

	public event EventHandler OnCheckMonitor;

	public event EventHandler OnAfterCheckCommandDone;

	public event EventHandler OnOSDFunctionChange;

	public event EventHandler OnOSDFunctionChangeLayout;

	public event EventHandler OnSystemSettingDone;

	public event EventHandler OnHDRGrayOutModeToReloadMonitor;

	public event EventHandler OnLoadMonitorUpdateProfileHDRStatus;

	public event EventHandler OnChangeStreamTypeWithWrongMode;

	public event EventHandler OnExportProfile;

	public event EventHandler OnImportProfile;

	public event EventHandler OnFileFormatError;

	public EmptyControl()
	{
		InitializeComponent();
	}

	public void SetCurrentControlType()
	{
	}

	public void CancelImportProfile()
	{
	}

	public void LoadMonitorStatus(object monitorData, object monitorBehavior, int HDRStatus)
	{
	}

	public void LoadMonitorStatus(object monitorData)
	{
	}

	public void Init_UpdateUI()
	{
	}

	public GlobalSetting GetGlobalSetting()
	{
		return null;
	}

	public void ReceiveNaviKeySetting(object data)
	{
	}

	public void Select()
	{
	}

	public void Unselect()
	{
	}

	public void Delete()
	{
	}

	public void RemoveEvent()
	{
	}

	public void AddEvent()
	{
	}

	public void ChangeTheme(ThemeType type)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/tabpage/control/empty/emptycontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		_contentLoaded = true;
	}
}
