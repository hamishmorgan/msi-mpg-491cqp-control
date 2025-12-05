using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using GamingMonitor.Features.ScenarioActions.Control;
using GamingMonitor.Features.Setting.Control;
using GamingMonitor.Features.SplitWindow.Control;
using GamingMonitor.ThemeSetting;

namespace GamingMonitor.Features;

public class WindowSettingControl : UserControl, IComponentConnector
{
	public enum Function
	{
		Tool,
		Window,
		Application
	}

	private CtrlSetting toolsCtrl;

	private CtrlSplitWindow splitWindowCtrl;

	private CtrlScenarioAction scenarioActionCtrl;

	private WindowSettingViewModel viewModel;

	private ThemeType curThemeType;

	private Function function;

	private int splitWindowIndex;

	internal WindowSettingControl MainWindow;

	internal Grid MonitorControlBg;

	internal StackPanel TabButtonPanel;

	internal RadioButton Tools;

	internal RadioButton SplitWindow;

	internal Grid CtrlContent;

	internal ComboBox SplitWindowCBX;

	private bool _contentLoaded;

	public event EventHandler onApplicationStart;

	public event EventHandler onApplicationDone;

	public WindowSettingControl()
	{
		InitializeComponent();
		viewModel = new WindowSettingViewModel();
		((FrameworkElement)this).DataContext = viewModel;
		try
		{
			if (((Panel)CtrlContent).Children.Count > 0)
			{
				((Panel)CtrlContent).Children.Clear();
			}
			((Panel)CtrlContent).Children.Add((UIElement)(object)toolsCtrl);
		}
		catch (Exception)
		{
		}
	}

	public void Init()
	{
		splitWindowCtrl = new CtrlSplitWindow();
		scenarioActionCtrl = new CtrlScenarioAction();
		scenarioActionCtrl.onScenarioActionDone += ScenarioActionCtrl_onScenarioActionDone;
		scenarioActionCtrl.onScrnatioActionStart += ScenarioActionCtrl_onScrnatioActionStart;
	}

	public void ChangeTheme(ThemeType type)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		curThemeType = type;
		string text = "pack://application:,,,/GamingIntelligence;component/Features/Resources/Dictionary/";
		text = type switch
		{
			ThemeType.MAG => text + "RD_WindowSetting_MAG.xaml", 
			ThemeType.MPG => text + "RD_WindowSetting_MPG.xaml", 
			ThemeType.MEG => text + "RD_WindowSetting_MEG.xaml", 
			_ => text + "RD_WindowSetting_GI.xaml", 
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
		if (((Panel)CtrlContent).Children.Count > 0)
		{
			UIElement val2 = ((Panel)CtrlContent).Children[0];
			if ((object)val2 == toolsCtrl)
			{
				toolsCtrl.ChangeTheme(curThemeType);
			}
			else if ((object)val2 == splitWindowCtrl)
			{
				splitWindowCtrl.ChangeTheme(curThemeType);
			}
			else if ((object)val2 == scenarioActionCtrl)
			{
				scenarioActionCtrl.ChangeTheme(curThemeType);
			}
		}
	}

	public void SelectFunction(Function func)
	{
		switch (func)
		{
		case Function.Window:
			viewModel.SelectedFunc = 0;
			if (((ToggleButton)SplitWindow).IsChecked == false)
			{
				((ToggleButton)SplitWindow).IsChecked = true;
			}
			else
			{
				ShowSplitWindow();
			}
			break;
		case Function.Application:
			viewModel.SelectedFunc = 1;
			if (((ToggleButton)SplitWindow).IsChecked == false)
			{
				((ToggleButton)SplitWindow).IsChecked = true;
			}
			else
			{
				ShowSplitWindow();
			}
			break;
		}
	}

	public void ReceiveMessage(int msg, IntPtr wParam, IntPtr lParam)
	{
		switch (function)
		{
		case Function.Tool:
			if (toolsCtrl != null)
			{
				toolsCtrl.ReceiveMessage(msg, wParam, lParam);
			}
			break;
		case Function.Window:
			if (splitWindowCtrl != null)
			{
				splitWindowCtrl.ReceiveMessage(msg, wParam, lParam);
			}
			break;
		case Function.Application:
			if (scenarioActionCtrl != null)
			{
				scenarioActionCtrl.ReceiveMessage(msg, wParam, lParam);
			}
			break;
		}
	}

	private void Tools_Checked(object sender, RoutedEventArgs e)
	{
		if (toolsCtrl == null)
		{
			toolsCtrl = new CtrlSetting();
		}
		try
		{
			if (((Panel)CtrlContent).Children.Count > 0)
			{
				((Panel)CtrlContent).Children.Clear();
			}
			((Panel)CtrlContent).Children.Add((UIElement)(object)toolsCtrl);
			toolsCtrl.ChangeTheme(curThemeType);
		}
		catch (Exception)
		{
		}
		function = Function.Tool;
	}

	private void Tools_Unchecked(object sender, RoutedEventArgs e)
	{
	}

	private void SplitWindow_Checked(object sender, RoutedEventArgs e)
	{
		ShowSplitWindow();
	}

	private void ShowSplitWindow()
	{
		if (viewModel.SelectedFunc == 0)
		{
			function = Function.Window;
		}
		else if (viewModel.SelectedFunc == 1)
		{
			function = Function.Application;
		}
		((UIElement)SplitWindowCBX).Visibility = (Visibility)0;
		if (function == Function.Window)
		{
			if (splitWindowCtrl == null)
			{
				splitWindowCtrl = new CtrlSplitWindow();
			}
			try
			{
				if (((Panel)CtrlContent).Children.Count > 0)
				{
					((Panel)CtrlContent).Children.Clear();
				}
				((Panel)CtrlContent).Children.Add((UIElement)(object)splitWindowCtrl);
				splitWindowCtrl.ChangeTheme(curThemeType);
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		if (function != Function.Application)
		{
			return;
		}
		if (scenarioActionCtrl == null)
		{
			scenarioActionCtrl = new CtrlScenarioAction();
			scenarioActionCtrl.onScenarioActionDone += ScenarioActionCtrl_onScenarioActionDone;
			scenarioActionCtrl.onScrnatioActionStart += ScenarioActionCtrl_onScrnatioActionStart;
		}
		try
		{
			if (((Panel)CtrlContent).Children.Count > 0)
			{
				((Panel)CtrlContent).Children.Clear();
			}
			((Panel)CtrlContent).Children.Add((UIElement)(object)scenarioActionCtrl);
			scenarioActionCtrl.ChangeTheme(curThemeType);
		}
		catch (Exception)
		{
		}
	}

	private void SplitWindow_Unchecked(object sender, RoutedEventArgs e)
	{
		((UIElement)SplitWindowCBX).Visibility = (Visibility)2;
	}

	private void SplitWindowCBX_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		splitWindowIndex = ((Selector)val).SelectedIndex;
	}

	private void SplitWindowCBX_DropDownClosed(object sender, EventArgs e)
	{
		int selectedIndex = ((Selector)((sender is ComboBox) ? sender : null)).SelectedIndex;
		if (selectedIndex == splitWindowIndex)
		{
			return;
		}
		switch (selectedIndex)
		{
		case 0:
			try
			{
				if (((Panel)CtrlContent).Children.Count > 0)
				{
					((Panel)CtrlContent).Children.Clear();
				}
				((Panel)CtrlContent).Children.Add((UIElement)(object)splitWindowCtrl);
				splitWindowCtrl.ChangeTheme(curThemeType);
			}
			catch (Exception)
			{
			}
			function = Function.Window;
			break;
		case 1:
			if (scenarioActionCtrl == null)
			{
				scenarioActionCtrl = new CtrlScenarioAction();
				scenarioActionCtrl.onScenarioActionDone += ScenarioActionCtrl_onScenarioActionDone;
				scenarioActionCtrl.onScrnatioActionStart += ScenarioActionCtrl_onScrnatioActionStart;
			}
			try
			{
				if (((Panel)CtrlContent).Children.Count > 0)
				{
					((Panel)CtrlContent).Children.Clear();
				}
				((Panel)CtrlContent).Children.Add((UIElement)(object)scenarioActionCtrl);
				scenarioActionCtrl.ChangeTheme(curThemeType);
			}
			catch (Exception)
			{
			}
			function = Function.Application;
			break;
		}
	}

	private void ScenarioActionCtrl_onScrnatioActionStart(object sender, EventArgs e)
	{
		if (this.onApplicationStart != null)
		{
			this.onApplicationStart(this, EventArgs.Empty);
		}
	}

	private void ScenarioActionCtrl_onScenarioActionDone(object sender, EventArgs e)
	{
		if (this.onApplicationDone != null)
		{
			this.onApplicationDone(this, EventArgs.Empty);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/features/windowsettingcontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			MainWindow = (WindowSettingControl)target;
			break;
		case 2:
			MonitorControlBg = (Grid)target;
			break;
		case 3:
			TabButtonPanel = (StackPanel)target;
			break;
		case 4:
			Tools = (RadioButton)target;
			((ToggleButton)Tools).Checked += new RoutedEventHandler(Tools_Checked);
			((ToggleButton)Tools).Unchecked += new RoutedEventHandler(Tools_Unchecked);
			break;
		case 5:
			SplitWindow = (RadioButton)target;
			((ToggleButton)SplitWindow).Checked += new RoutedEventHandler(SplitWindow_Checked);
			((ToggleButton)SplitWindow).Unchecked += new RoutedEventHandler(SplitWindow_Unchecked);
			break;
		case 6:
			CtrlContent = (Grid)target;
			break;
		case 7:
			SplitWindowCBX = (ComboBox)target;
			SplitWindowCBX.DropDownOpened += SplitWindowCBX_DropDownOpened;
			SplitWindowCBX.DropDownClosed += SplitWindowCBX_DropDownClosed;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
