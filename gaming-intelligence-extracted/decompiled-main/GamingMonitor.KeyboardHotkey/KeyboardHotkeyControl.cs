using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using GamingMonitor.ThemeSetting;

namespace GamingMonitor.KeyboardHotkey;

public class KeyboardHotkeyControl : UserControl, IComponentConnector, IStyleConnector
{
	private KeyboardHotkeyViewModel viewModel;

	internal Grid HotkeyPanel;

	internal CheckBox HotkeyCb;

	internal ListView HotkeyListView;

	private bool _contentLoaded;

	public KeyboardHotkeyControl()
	{
		InitializeComponent();
		viewModel = new KeyboardHotkeyViewModel();
		viewModel.Init();
		((FrameworkElement)this).DataContext = viewModel;
	}

	public void Init()
	{
		viewModel.InitHotkeySetting();
	}

	public void ChangeTheme(ThemeType type)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		string text = "pack://application:,,,/GamingIntelligence;component/KeyboardHotkey/Resources/Dictionary/";
		text = type switch
		{
			ThemeType.MAG => text + "KeyboardHotkeyDictionary_MAG.xaml", 
			ThemeType.MPG => text + "KeyboardHotkeyDictionary_MPG.xaml", 
			ThemeType.MEG => text + "KeyboardHotkeyDictionary_MEG.xaml", 
			_ => text + "KeyboardHotkeyDictionary_GI.xaml", 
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

	public void ReceiveHotkey(int id)
	{
		viewModel.SendHotKeyFunction(id);
	}

	private void HotkeyCb_Checked(object sender, RoutedEventArgs e)
	{
		viewModel.AddHotkey();
		viewModel.SetHotkeyStatus(enabled: true);
	}

	private void HotkeyCb_Unchecked(object sender, RoutedEventArgs e)
	{
		((ListBox)HotkeyListView).UnselectAll();
		viewModel.RemoveHotkey();
		viewModel.SetHotkeyStatus(enabled: false);
	}

	private void HotkeyListView_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between Unknown and I4
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Invalid comparison between Unknown and I4
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Invalid comparison between Unknown and I4
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		ListView val = (ListView)((sender is ListView) ? sender : null);
		Key key = e.Key;
		((RoutedEventArgs)e).Handled = true;
		if ((int)e.Key == 156 && (int)e.SystemKey == 99)
		{
			key = e.SystemKey;
		}
		if ((int)e.Key != 74 && (int)e.Key != 75 && (int)e.Key != 76 && (int)e.Key != 77 && (int)e.Key != 78 && (int)e.Key != 79 && (int)e.Key != 80 && (int)e.Key != 81 && (int)e.Key != 82 && (int)e.Key != 83 && (int)e.Key != 74 && (int)e.Key != 88 && (int)e.Key != 155)
		{
			viewModel.SetHotkey(((Selector)val).SelectedIndex, ((KeyboardEventArgs)e).KeyboardDevice.Modifiers, key, e.SystemKey);
		}
	}

	private void HotkeyListView_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void HotkeyListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		viewModel.AddHotkey();
		viewModel.SaveHotkeyList();
	}

	private void CheckBox_Checked(object sender, RoutedEventArgs e)
	{
		viewModel.SetHotkey(((Selector)HotkeyListView).SelectedIndex);
	}

	private void HotkeyRestore_Click(object sender, RoutedEventArgs e)
	{
		viewModel.ClearHotkeySetting(((Selector)HotkeyListView).SelectedIndex);
		viewModel.SaveHotkeyList();
	}

	private void HotkeyPanel_MouseDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (((object)VisualTreeHelper.HitTest((Visual)(object)this, ((MouseEventArgs)e).GetPosition((IInputElement)(object)this)).VisualHit).GetType() != typeof(ListBoxItem))
		{
			((ListBox)HotkeyListView).UnselectAll();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/keyboardhotkey/keyboardhotkeycontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			HotkeyPanel = (Grid)target;
			((UIElement)HotkeyPanel).MouseDown += new MouseButtonEventHandler(HotkeyPanel_MouseDown);
			break;
		case 2:
			HotkeyCb = (CheckBox)target;
			((ToggleButton)HotkeyCb).Checked += new RoutedEventHandler(HotkeyCb_Checked);
			((ToggleButton)HotkeyCb).Unchecked += new RoutedEventHandler(HotkeyCb_Unchecked);
			break;
		case 3:
			HotkeyListView = (ListView)target;
			((UIElement)HotkeyListView).PreviewKeyDown += new KeyEventHandler(HotkeyListView_PreviewKeyDown);
			((UIElement)HotkeyListView).KeyDown += new KeyEventHandler(HotkeyListView_KeyDown);
			((Selector)HotkeyListView).SelectionChanged += new SelectionChangedEventHandler(HotkeyListView_SelectionChanged);
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IStyleConnector.Connect(int connectionId, object target)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		switch (connectionId)
		{
		case 4:
			((ToggleButton)(CheckBox)target).Checked += new RoutedEventHandler(CheckBox_Checked);
			((ToggleButton)(CheckBox)target).Unchecked += new RoutedEventHandler(CheckBox_Checked);
			break;
		case 5:
			((ToggleButton)(CheckBox)target).Checked += new RoutedEventHandler(CheckBox_Checked);
			((ToggleButton)(CheckBox)target).Unchecked += new RoutedEventHandler(CheckBox_Checked);
			break;
		case 6:
			((ToggleButton)(CheckBox)target).Checked += new RoutedEventHandler(CheckBox_Checked);
			((ToggleButton)(CheckBox)target).Unchecked += new RoutedEventHandler(CheckBox_Checked);
			break;
		case 7:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(HotkeyRestore_Click);
			break;
		}
	}
}
