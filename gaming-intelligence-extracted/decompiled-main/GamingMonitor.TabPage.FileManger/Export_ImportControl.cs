using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.ThemeSetting;
using Microsoft.Win32;

namespace GamingMonitor.TabPage.FileManger;

public class Export_ImportControl : UserControl, IComponentConnector
{
	private FileViewModel fileViewModel;

	private bool _contentLoaded;

	public event EventHandler SetDone;

	public event EventHandler Cancel;

	public Export_ImportControl()
	{
		InitializeComponent();
	}

	public void Init()
	{
		fileViewModel = new FileViewModel();
		fileViewModel.Init();
		((FrameworkElement)this).DataContext = fileViewModel;
	}

	public void ChangeTheme(ThemeType type)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		string text = "pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Dictionary/";
		text = type switch
		{
			ThemeType.MPG => text + "PageDictionary_MPG.xaml", 
			ThemeType.MEG => text + "PageDictionary_MEG.xaml", 
			ThemeType.MAG => text + "PageDictionary_MAG.xaml", 
			_ => text + "PageDictionary_GI.xaml", 
		};
		try
		{
			if (((FrameworkElement)this).Resources.MergedDictionaries.Count > 0)
			{
				((FrameworkElement)this).Resources.MergedDictionaries.RemoveAt(0);
			}
		}
		catch
		{
		}
		ResourceDictionary val = new ResourceDictionary();
		val.Source = new Uri(text, UriKind.Absolute);
		((FrameworkElement)this).Resources.MergedDictionaries.Add(val);
	}

	public void UpdateModeList()
	{
		fileViewModel.UpdateModeList();
	}

	public void UpdateCanSelectMode(List<PageFactory.ModeType> tempList)
	{
		fileViewModel.UpdateCanSelectedMode(tempList);
	}

	public void SelectFunction(ProfileEditor.EditType type)
	{
		fileViewModel.SelectFunction(type);
	}

	private void Cancel_Click(object sender, RoutedEventArgs e)
	{
		fileViewModel.ClearImportPath();
		if (this.Cancel != null)
		{
			this.Cancel(null, null);
		}
	}

	private void Access_Click(object sender, RoutedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (fileViewModel.CheckCurEditType())
		{
			SaveFileDialog val = new SaveFileDialog
			{
				Filter = "Text file|*.txt"
			};
			((FileDialog)val).FileOk += SaveFileDialog_FileOk;
			((CommonDialog)val).ShowDialog();
		}
		else
		{
			fileViewModel.ImportEdit();
		}
		if (this.SetDone != null)
		{
			this.SetDone(null, null);
		}
	}

	private void ImportFileDialog_FileOk(object sender, CancelEventArgs e)
	{
	}

	private void SaveFileDialog_FileOk(object sender, CancelEventArgs e)
	{
		SaveFileDialog val = (SaveFileDialog)((sender is SaveFileDialog) ? sender : null);
		fileViewModel.ExportEdit(((FileDialog)val).FileName);
	}

	private void Button_Click_2(object sender, RoutedEventArgs e)
	{
		fileViewModel.ClearImportPath();
		if (this.Cancel != null)
		{
			this.Cancel(null, null);
		}
	}

	private void CheckBox_Checked(object sender, RoutedEventArgs e)
	{
		fileViewModel.SelectAll();
	}

	private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
	{
		fileViewModel.UnSelectAll();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/tabpage/filemanger/export_importcontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Button_Click_2);
			break;
		case 2:
			((ToggleButton)(CheckBox)target).Checked += new RoutedEventHandler(CheckBox_Checked);
			((ToggleButton)(CheckBox)target).Unchecked += new RoutedEventHandler(CheckBox_Unchecked);
			break;
		case 3:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Cancel_Click);
			break;
		case 4:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Access_Click);
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
