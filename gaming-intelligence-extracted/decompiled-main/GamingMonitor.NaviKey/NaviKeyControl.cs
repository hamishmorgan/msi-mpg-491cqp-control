using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using GamingMonitor.ThemeSetting;
using MonitorControlLibrary;

namespace GamingMonitor.NaviKey;

public class NaviKeyControl : UserControl, IComponentConnector
{
	private NaviKeyViewModel viewModel;

	internal Grid Main;

	internal Grid NavikeyMarginPanel;

	internal ComboBox NaviUpCbx;

	internal ComboBox NaviLeftCbx;

	internal ComboBox NaviDownCbx;

	internal ComboBox NaviRightCbx;

	private bool _contentLoaded;

	public event EventHandler OnSendingCommand;

	public event EventHandler OnChangeNaviKey;

	public NaviKeyControl()
	{
		InitializeComponent();
		viewModel = new NaviKeyViewModel();
		viewModel.Init();
		((FrameworkElement)this).DataContext = viewModel;
	}

	public void ChangeTheme(ThemeType type)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		string text = "pack://application:,,,/GamingIntelligence;component/NaviKey/Resources/Dictionary/";
		text = type switch
		{
			ThemeType.MAG => text + "NaviKeyDictionary_MAG.xaml", 
			ThemeType.MPG => text + "NaviKeyDictionary_MPG.xaml", 
			ThemeType.MEG => text + "NaviKeyDictionary_MEG.xaml", 
			_ => text + "NaviKeyDictionary_GI.xaml", 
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

	public void LoadMonitorSetting()
	{
		viewModel.LoadGlobalSetting();
		viewModel.InitSettingData();
		UpdateUI();
	}

	private void UpdateUI()
	{
		switch (Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName)
		{
		case "de":
		case "es":
		case "id":
		case "ru":
		case "tr":
			((FrameworkElement)NaviUpCbx).Height = 34.0;
			((FrameworkElement)NaviLeftCbx).Height = 34.0;
			((FrameworkElement)NaviRightCbx).Height = 34.0;
			((FrameworkElement)NaviDownCbx).Height = 34.0;
			break;
		default:
			((FrameworkElement)NaviUpCbx).Height = 24.0;
			((FrameworkElement)NaviLeftCbx).Height = 24.0;
			((FrameworkElement)NaviRightCbx).Height = 24.0;
			((FrameworkElement)NaviDownCbx).Height = 24.0;
			break;
		}
	}

	private void HotkeyRestoreDefault(object sender, RoutedEventArgs e)
	{
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		viewModel.RestoreDefaultNaviKey();
	}

	private void NavikeyCbx_DropDownClosed(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		int num = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		switch ((CommandType)num)
		{
		case CommandType.NaviKeyUp:
			if (viewModel.naviup == ((Selector)val).SelectedIndex)
			{
				return;
			}
			viewModel.naviup = ((Selector)val).SelectedIndex;
			break;
		case CommandType.NaviKeyDown:
			if (viewModel.navidown == ((Selector)val).SelectedIndex)
			{
				return;
			}
			viewModel.navidown = ((Selector)val).SelectedIndex;
			break;
		case CommandType.NaviKeyLeft:
			if (viewModel.navileft == ((Selector)val).SelectedIndex)
			{
				return;
			}
			viewModel.navileft = ((Selector)val).SelectedIndex;
			break;
		case CommandType.NaviKeyRight:
			if (viewModel.naviright == ((Selector)val).SelectedIndex)
			{
				return;
			}
			viewModel.naviright = ((Selector)val).SelectedIndex;
			break;
		}
		if (viewModel.IsSupportLongCMD())
		{
			if (this.OnChangeNaviKey != null)
			{
				this.OnChangeNaviKey(viewModel.SystemSetting, null);
			}
			return;
		}
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		viewModel.SendCMD((CommandType)num, ((Selector)val).SelectedIndex);
	}

	private void NavikeyCbx_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		try
		{
			if (val != null && !val.IsDropDownOpen)
			{
				((RoutedEventArgs)e).Handled = true;
			}
		}
		catch
		{
		}
	}

	private void NavikeyCbx_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		try
		{
			if (val == null)
			{
				return;
			}
			if (!val.IsDropDownOpen)
			{
				((RoutedEventArgs)e).Handled = true;
			}
			else
			{
				if ((int)e.Key != 6)
				{
					return;
				}
				{
					foreach (object item in (IEnumerable)((ItemsControl)val).Items)
					{
						if (((UIElement)(FrameworkElement)((ItemsControl)val).ItemContainerGenerator.ContainerFromItem(item)).IsFocused && ((Selector)val).SelectedItem != item)
						{
							((Selector)val).SelectedItem = item;
							break;
						}
					}
					return;
				}
			}
		}
		catch
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/navikey/navikeycontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected O, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			Main = (Grid)target;
			break;
		case 2:
			NavikeyMarginPanel = (Grid)target;
			break;
		case 3:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(HotkeyRestoreDefault);
			break;
		case 4:
			NaviUpCbx = (ComboBox)target;
			NaviUpCbx.DropDownClosed += NavikeyCbx_DropDownClosed;
			((UIElement)NaviUpCbx).PreviewMouseWheel += new MouseWheelEventHandler(NavikeyCbx_PreviewMouseWheel);
			((UIElement)NaviUpCbx).PreviewKeyDown += new KeyEventHandler(NavikeyCbx_PreviewKeyDown);
			break;
		case 5:
			NaviLeftCbx = (ComboBox)target;
			NaviLeftCbx.DropDownClosed += NavikeyCbx_DropDownClosed;
			((UIElement)NaviLeftCbx).PreviewMouseWheel += new MouseWheelEventHandler(NavikeyCbx_PreviewMouseWheel);
			((UIElement)NaviLeftCbx).PreviewKeyDown += new KeyEventHandler(NavikeyCbx_PreviewKeyDown);
			break;
		case 6:
			NaviDownCbx = (ComboBox)target;
			NaviDownCbx.DropDownClosed += NavikeyCbx_DropDownClosed;
			((UIElement)NaviDownCbx).PreviewMouseWheel += new MouseWheelEventHandler(NavikeyCbx_PreviewMouseWheel);
			((UIElement)NaviDownCbx).PreviewKeyDown += new KeyEventHandler(NavikeyCbx_PreviewKeyDown);
			break;
		case 7:
			NaviRightCbx = (ComboBox)target;
			NaviRightCbx.DropDownClosed += NavikeyCbx_DropDownClosed;
			((UIElement)NaviRightCbx).PreviewMouseWheel += new MouseWheelEventHandler(NavikeyCbx_PreviewMouseWheel);
			((UIElement)NaviRightCbx).PreviewKeyDown += new KeyEventHandler(NavikeyCbx_PreviewKeyDown);
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
