using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using GamingMonitor.Features.Interface;
using GamingMonitor.GI;
using GamingMonitor.ThemeSetting;
using GamingMonitor.TrueColor;
using GamingOSDLiteLibrary.Helper;
using MonitorControlLibrary;

namespace GamingMonitor.Features.Setting.Control;

public class CtrlSetting : UserControl, IControl, IComponentConnector
{
	private SettingViewModel viewModel;

	private string DictionaryPath = "..\\Features\\Setting\\Resources\\Dictionary\\";

	private string DictionaryName = "RD_LiteSetting";

	private double mouseWidth = 739.0;

	private double mpWidth = 739.0;

	private double kaWidth = 739.0;

	private double powerSettingWidth = 739.0;

	internal Grid MouseSetting;

	internal ColumnDefinition MouseColumn;

	internal StackPanel PointerSpeedPanel;

	internal StackPanel MouseMoveSpeedPanel;

	internal Slider MouseSpeedSlider;

	internal StackPanel DoubleClickSpeedPanel;

	internal StackPanel MouseDoubleClickSpeedPanel;

	internal Slider DoubleClickSpeedSlider;

	internal StackPanel VerticalScrollingPanel;

	internal StackPanel MouseScrollPanel;

	internal Slider MouseScrollSlider;

	internal Grid MagnifierAndProjectPanel;

	internal ColumnDefinition MagnifierAndProjectColumn;

	internal Grid MagnifierPanel;

	internal Button ZoomInBtn;

	internal Button ZoomOutBtn;

	internal Button MagnifierCloseBtn;

	internal Grid ProjectPanel;

	internal StackPanel ProjectPanelBtns;

	internal Button InternalBtn;

	internal Button CloneBtn;

	internal Button ExtendBtn;

	internal Button ExternalBtn;

	internal Grid KeyboardAndAnotherPanel;

	internal Grid KeyboardPanel;

	internal Button OnScrnKbBtn;

	internal Grid WirelessDisplayPanel;

	internal Button connectDisplay;

	internal Grid PowerSettingAndAppPanel;

	internal ColumnDefinition PowerAndAppColumn;

	internal Grid PowerSettingPanel;

	internal StackPanel PowerSettingsBtnPanel;

	internal StackPanel ShutDownTimePanel;

	internal TextBlock CurrentSelectedTime;

	internal ComboBox AutoShutDownCombobox;

	internal Button startshutdownBtn;

	internal Button cancelshutdownBtn;

	internal Button powersleepBtn;

	internal Grid ApplicationPanel;

	internal StackPanel NortonPanel;

	internal Button NortonInstallBtn;

	internal StackPanel TrueColorPanel;

	internal Button TrueColorBtn;

	internal Border ShutdownDisable;

	internal Grid ShutdownDialog;

	internal Button shutdownYesBtn;

	internal Button shutdownNoBtn;

	private bool _contentLoaded;

	public event EventHandler OnControlEvent;

	public CtrlSetting()
	{
		InitializeComponent();
		Init();
	}

	public void ChangeTheme(ThemeType type)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		string text = "pack://application:,,,/GamingIntelligence;component/Features/Setting/Resources/Dictionary/";
		text = type switch
		{
			ThemeType.MAG => text + "RD_LiteSetting_MAG.xaml", 
			ThemeType.MPG => text + "RD_LiteSetting_MPG.xaml", 
			ThemeType.MEG => text + "RD_LiteSetting_MEG.xaml", 
			_ => text + "RD_LiteSetting_GI.xaml", 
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

	public void Select()
	{
		viewModel.StartWatchMouseInfo();
	}

	public void Unselect()
	{
		viewModel.StopWatchMouseInfo();
	}

	public void ReceiveMessage(int msg, IntPtr wParam, IntPtr lParam)
	{
	}

	public void Close()
	{
	}

	public void ChangeLayout(MonitorFactory.ModelType model)
	{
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
		((FrameworkElement)this).Resources.MergedDictionaries.Add(GIModelFactory.GetDictionary(DictionaryPath, DictionaryName, model));
	}

	private void Init()
	{
		viewModel = new SettingViewModel();
		((FrameworkElement)this).DataContext = viewModel;
	}

	private void MouseSpeedSlider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		Slider val = (Slider)((sender is Slider) ? sender : null);
		viewModel.SetMouseMoveSpeed((int)((RangeBase)val).Value);
		viewModel.SettingDone();
	}

	private void DoubleClickSpeedSlider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		Slider val = (Slider)((sender is Slider) ? sender : null);
		viewModel.SetMouseDoubleClickSpeed((int)((RangeBase)val).Value);
		viewModel.SettingDone();
	}

	private void MouseScrollSlider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		Slider val = (Slider)((sender is Slider) ? sender : null);
		viewModel.SetMouseWheelLines((int)((RangeBase)val).Value);
		viewModel.SettingDone();
	}

	private void InternalBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.DisplayProject(0);
	}

	private void CloneBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.DisplayProject(1);
	}

	private void ExtendBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.DisplayProject(2);
	}

	private void ExternalBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.DisplayProject(3);
	}

	private void startshutdownBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)ShutdownDisable).Visibility = (Visibility)0;
		((UIElement)ShutdownDialog).Visibility = (Visibility)0;
		viewModel.UpdateShutdownTimeText();
	}

	private void cancelshutdownBtn_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is Button) ? sender : null);
		((UIElement)obj).IsEnabled = false;
		viewModel.CancelShutdown();
		((UIElement)obj).IsEnabled = true;
		((UIElement)startshutdownBtn).IsEnabled = true;
		((UIElement)AutoShutDownCombobox).IsEnabled = true;
		((UIElement)ShutDownTimePanel).Visibility = (Visibility)2;
	}

	private void shutdownYesBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)startshutdownBtn).IsEnabled = false;
		((UIElement)AutoShutDownCombobox).IsEnabled = false;
		((UIElement)ShutdownDisable).Visibility = (Visibility)2;
		((UIElement)ShutdownDialog).Visibility = (Visibility)2;
		viewModel.StartShutdown();
		viewModel.UpdateShutdownTimeText();
		((UIElement)ShutDownTimePanel).Visibility = (Visibility)0;
	}

	private void shutdownNoBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)ShutdownDisable).Visibility = (Visibility)2;
		((UIElement)ShutdownDialog).Visibility = (Visibility)2;
	}

	private void powersleepBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.ShowPowerAndSleep();
	}

	private void ZoomInBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.Magnifier(Win32Api.MagnifierMode.Zoomin);
	}

	private void ZoomOutBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.Magnifier(Win32Api.MagnifierMode.Zoomout);
	}

	private void MagnifierCloseBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.Magnifier(Win32Api.MagnifierMode.Close);
	}

	private void connectDisplay_Click(object sender, RoutedEventArgs e)
	{
		viewModel.ShowProjectCharmBar();
	}

	private void OnScrnKbBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.OnScreenKeyboard();
	}

	private void DPIControlPanel_Click(object sender, RoutedEventArgs e)
	{
		viewModel.WindowsDisplaySetting();
	}

	private void MouseSpeedSlider_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		viewModel.OnSetting();
	}

	private void MouseSpeedSlider_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I4
		if ((int)e.Key == 23 || (int)e.Key == 26 || (int)e.Key == 20)
		{
			viewModel.OnSetting();
			if ((double)viewModel.MouseMoveSpeed - ((RangeBase)MouseSpeedSlider).LargeChange > ((RangeBase)MouseSpeedSlider).Minimum)
			{
				viewModel.MouseMoveSpeed -= (int)((RangeBase)MouseSpeedSlider).LargeChange;
			}
			else
			{
				viewModel.MouseMoveSpeed = (int)((RangeBase)MouseSpeedSlider).Minimum;
			}
		}
		else if ((int)e.Key == 25 || (int)e.Key == 24 || (int)e.Key == 19)
		{
			viewModel.OnSetting();
			if ((double)viewModel.MouseMoveSpeed + ((RangeBase)MouseSpeedSlider).LargeChange < ((RangeBase)MouseSpeedSlider).Maximum)
			{
				viewModel.MouseMoveSpeed += (int)((RangeBase)MouseSpeedSlider).LargeChange;
			}
			else
			{
				viewModel.MouseMoveSpeed = (int)((RangeBase)MouseSpeedSlider).Maximum;
			}
		}
	}

	private void MouseSpeedSlider_PreviewKeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		if ((int)e.Key == 23 || (int)e.Key == 26 || (int)e.Key == 20 || (int)e.Key == 25 || (int)e.Key == 24 || (int)e.Key == 19)
		{
			viewModel.SetMouseMoveSpeed(viewModel.MouseMoveSpeed);
			viewModel.SettingDone();
		}
	}

	private void DoubleClickSpeedSlider_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I4
		if ((int)e.Key == 23 || (int)e.Key == 26 || (int)e.Key == 20)
		{
			viewModel.OnSetting();
			if ((double)viewModel.MouseDoubleClickSpeed - ((RangeBase)DoubleClickSpeedSlider).LargeChange > ((RangeBase)DoubleClickSpeedSlider).Minimum)
			{
				viewModel.MouseDoubleClickSpeed -= (int)((RangeBase)DoubleClickSpeedSlider).LargeChange;
			}
			else
			{
				viewModel.MouseDoubleClickSpeed = (int)((RangeBase)DoubleClickSpeedSlider).Minimum;
			}
		}
		else if ((int)e.Key == 25 || (int)e.Key == 24 || (int)e.Key == 19)
		{
			viewModel.OnSetting();
			if ((double)viewModel.MouseDoubleClickSpeed + ((RangeBase)DoubleClickSpeedSlider).LargeChange < ((RangeBase)DoubleClickSpeedSlider).Maximum)
			{
				viewModel.MouseDoubleClickSpeed += (int)((RangeBase)DoubleClickSpeedSlider).LargeChange;
			}
			else
			{
				viewModel.MouseDoubleClickSpeed = (int)((RangeBase)DoubleClickSpeedSlider).Maximum;
			}
		}
	}

	private void DoubleClickSpeedSlider_PreviewKeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		if ((int)e.Key == 23 || (int)e.Key == 26 || (int)e.Key == 20 || (int)e.Key == 25 || (int)e.Key == 24 || (int)e.Key == 19)
		{
			viewModel.SetMouseDoubleClickSpeed(viewModel.MouseDoubleClickSpeed);
			viewModel.SettingDone();
		}
	}

	private void MouseScrollSlider_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I4
		if ((int)e.Key == 23 || (int)e.Key == 26 || (int)e.Key == 20)
		{
			viewModel.OnSetting();
			if ((double)viewModel.MouseWheelLines - ((RangeBase)MouseScrollSlider).LargeChange > ((RangeBase)MouseScrollSlider).Minimum)
			{
				viewModel.MouseWheelLines -= (int)((RangeBase)MouseScrollSlider).LargeChange;
			}
			else
			{
				viewModel.MouseWheelLines = (int)((RangeBase)MouseScrollSlider).Minimum;
			}
		}
		else if ((int)e.Key == 25 || (int)e.Key == 24 || (int)e.Key == 19)
		{
			viewModel.OnSetting();
			if ((double)viewModel.MouseWheelLines + ((RangeBase)MouseScrollSlider).LargeChange < ((RangeBase)MouseScrollSlider).Maximum)
			{
				viewModel.MouseWheelLines += (int)((RangeBase)MouseScrollSlider).LargeChange;
			}
			else
			{
				viewModel.MouseWheelLines = (int)((RangeBase)MouseScrollSlider).Maximum;
			}
		}
	}

	private void MouseScrollSlider_PreviewKeyUp(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		if ((int)e.Key == 23 || (int)e.Key == 26 || (int)e.Key == 20 || (int)e.Key == 25 || (int)e.Key == 24 || (int)e.Key == 19)
		{
			viewModel.SetMouseWheelLines(viewModel.MouseWheelLines);
			viewModel.SettingDone();
		}
	}

	private void MouseSetting_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (MouseColumn.ActualWidth <= ((FrameworkElement)PointerSpeedPanel).ActualWidth && !viewModel.MouseWrap)
		{
			viewModel.MouseWrap = true;
			if (mouseWidth < ((FrameworkElement)MouseSetting).ActualWidth)
			{
				mouseWidth = ((FrameworkElement)MouseSetting).ActualWidth;
			}
			Grid.SetRow((UIElement)(object)PointerSpeedPanel, 0);
			Grid.SetRowSpan((UIElement)(object)PointerSpeedPanel, 1);
			Grid.SetRow((UIElement)(object)DoubleClickSpeedPanel, 1);
			Grid.SetRowSpan((UIElement)(object)DoubleClickSpeedPanel, 1);
			Grid.SetRow((UIElement)(object)VerticalScrollingPanel, 2);
			Grid.SetRowSpan((UIElement)(object)VerticalScrollingPanel, 1);
			Grid.SetColumn((UIElement)(object)PointerSpeedPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)PointerSpeedPanel, 3);
			Grid.SetColumn((UIElement)(object)DoubleClickSpeedPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)DoubleClickSpeedPanel, 3);
			Grid.SetColumn((UIElement)(object)VerticalScrollingPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)VerticalScrollingPanel, 3);
		}
		else if (((FrameworkElement)MouseSetting).ActualWidth > mouseWidth && viewModel.MouseWrap)
		{
			viewModel.MouseWrap = false;
			Grid.SetColumn((UIElement)(object)PointerSpeedPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)PointerSpeedPanel, 1);
			Grid.SetColumn((UIElement)(object)DoubleClickSpeedPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)DoubleClickSpeedPanel, 1);
			Grid.SetColumn((UIElement)(object)VerticalScrollingPanel, 2);
			Grid.SetColumnSpan((UIElement)(object)VerticalScrollingPanel, 1);
			Grid.SetRow((UIElement)(object)PointerSpeedPanel, 0);
			Grid.SetRowSpan((UIElement)(object)PointerSpeedPanel, 3);
			Grid.SetRow((UIElement)(object)DoubleClickSpeedPanel, 0);
			Grid.SetRowSpan((UIElement)(object)DoubleClickSpeedPanel, 3);
			Grid.SetRow((UIElement)(object)VerticalScrollingPanel, 0);
			Grid.SetRowSpan((UIElement)(object)VerticalScrollingPanel, 3);
		}
	}

	private void MagnifierAndProjectPanel_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (MagnifierAndProjectColumn.ActualWidth <= ((FrameworkElement)ProjectPanelBtns).ActualWidth && !viewModel.MagnifierAndProjectWrap)
		{
			if (mpWidth < ((FrameworkElement)MagnifierAndProjectPanel).ActualWidth)
			{
				mpWidth = ((FrameworkElement)MagnifierAndProjectPanel).ActualWidth;
			}
			viewModel.MagnifierAndProjectWrap = true;
			Grid.SetRow((UIElement)(object)MagnifierPanel, 0);
			Grid.SetRowSpan((UIElement)(object)MagnifierPanel, 1);
			Grid.SetRow((UIElement)(object)ProjectPanel, 1);
			Grid.SetRowSpan((UIElement)(object)ProjectPanel, 1);
			Grid.SetColumn((UIElement)(object)MagnifierPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)MagnifierPanel, 2);
			Grid.SetColumn((UIElement)(object)ProjectPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)ProjectPanel, 2);
		}
		else if (mpWidth < ((FrameworkElement)MagnifierAndProjectPanel).ActualWidth && viewModel.MagnifierAndProjectWrap)
		{
			viewModel.MagnifierAndProjectWrap = false;
			Grid.SetColumn((UIElement)(object)MagnifierPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)MagnifierPanel, 1);
			Grid.SetColumn((UIElement)(object)ProjectPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)ProjectPanel, 1);
			Grid.SetRow((UIElement)(object)MagnifierPanel, 0);
			Grid.SetRowSpan((UIElement)(object)MagnifierPanel, 2);
			Grid.SetRow((UIElement)(object)ProjectPanel, 0);
			Grid.SetRowSpan((UIElement)(object)ProjectPanel, 2);
		}
	}

	private void KeyboardAndAnotherPanel_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)KeyboardAndAnotherPanel).ActualWidth <= kaWidth && !viewModel.KeyboardAndAnotherWrap)
		{
			viewModel.KeyboardAndAnotherWrap = true;
			Grid.SetRow((UIElement)(object)KeyboardPanel, 0);
			Grid.SetRowSpan((UIElement)(object)KeyboardPanel, 1);
			Grid.SetRow((UIElement)(object)WirelessDisplayPanel, 1);
			Grid.SetRowSpan((UIElement)(object)WirelessDisplayPanel, 1);
			Grid.SetColumn((UIElement)(object)KeyboardPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)KeyboardPanel, 2);
			Grid.SetColumn((UIElement)(object)WirelessDisplayPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)WirelessDisplayPanel, 2);
		}
		else if (((FrameworkElement)KeyboardAndAnotherPanel).ActualWidth > kaWidth && viewModel.KeyboardAndAnotherWrap)
		{
			viewModel.KeyboardAndAnotherWrap = false;
			Grid.SetColumn((UIElement)(object)KeyboardPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)KeyboardPanel, 1);
			Grid.SetColumn((UIElement)(object)WirelessDisplayPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)WirelessDisplayPanel, 1);
			Grid.SetRow((UIElement)(object)KeyboardPanel, 0);
			Grid.SetRowSpan((UIElement)(object)KeyboardPanel, 2);
			Grid.SetRow((UIElement)(object)WirelessDisplayPanel, 0);
			Grid.SetRowSpan((UIElement)(object)WirelessDisplayPanel, 2);
		}
	}

	private void PowerSettingAndAppPanel_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (PowerAndAppColumn.ActualWidth <= ((FrameworkElement)PowerSettingsBtnPanel).ActualWidth && !viewModel.PowerSettingAndAppWrap)
		{
			viewModel.PowerSettingAndAppWrap = true;
			Grid.SetRow((UIElement)(object)PowerSettingPanel, 0);
			Grid.SetRowSpan((UIElement)(object)PowerSettingPanel, 1);
			Grid.SetRow((UIElement)(object)ApplicationPanel, 1);
			Grid.SetRowSpan((UIElement)(object)ApplicationPanel, 1);
			Grid.SetColumn((UIElement)(object)PowerSettingPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)PowerSettingPanel, 2);
			Grid.SetColumn((UIElement)(object)ApplicationPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)ApplicationPanel, 2);
		}
		else if (((FrameworkElement)PowerSettingsBtnPanel).ActualWidth < PowerAndAppColumn.ActualWidth && viewModel.PowerSettingAndAppWrap)
		{
			viewModel.PowerSettingAndAppWrap = false;
			Grid.SetColumn((UIElement)(object)PowerSettingPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)PowerSettingPanel, 1);
			Grid.SetColumn((UIElement)(object)ApplicationPanel, 1);
			Grid.SetColumnSpan((UIElement)(object)ApplicationPanel, 1);
			Grid.SetRow((UIElement)(object)PowerSettingPanel, 0);
			Grid.SetRowSpan((UIElement)(object)PowerSettingPanel, 2);
			Grid.SetRow((UIElement)(object)ApplicationPanel, 0);
			Grid.SetRowSpan((UIElement)(object)ApplicationPanel, 2);
		}
	}

	private void NortonInstallBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.StartNortonInstall();
	}

	private void TrueColorBtn_Click(object sender, RoutedEventArgs e)
	{
		Utility.LaunchApp();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/features/setting/control/ctrlsetting.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected O, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected O, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected O, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected O, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected O, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected O, but got Unknown
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected O, but got Unknown
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected O, but got Unknown
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected O, but got Unknown
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Expected O, but got Unknown
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Expected O, but got Unknown
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected O, but got Unknown
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected O, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected O, but got Unknown
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Expected O, but got Unknown
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Expected O, but got Unknown
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Expected O, but got Unknown
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Expected O, but got Unknown
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Expected O, but got Unknown
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Expected O, but got Unknown
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Expected O, but got Unknown
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Expected O, but got Unknown
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Expected O, but got Unknown
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Expected O, but got Unknown
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Expected O, but got Unknown
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Expected O, but got Unknown
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Expected O, but got Unknown
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Expected O, but got Unknown
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Expected O, but got Unknown
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Expected O, but got Unknown
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Expected O, but got Unknown
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Expected O, but got Unknown
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Expected O, but got Unknown
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Expected O, but got Unknown
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Expected O, but got Unknown
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Expected O, but got Unknown
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Expected O, but got Unknown
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Expected O, but got Unknown
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Expected O, but got Unknown
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Expected O, but got Unknown
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Expected O, but got Unknown
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Expected O, but got Unknown
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Expected O, but got Unknown
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Expected O, but got Unknown
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Expected O, but got Unknown
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Expected O, but got Unknown
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Expected O, but got Unknown
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Expected O, but got Unknown
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Expected O, but got Unknown
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Expected O, but got Unknown
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Expected O, but got Unknown
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Expected O, but got Unknown
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Expected O, but got Unknown
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Expected O, but got Unknown
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Expected O, but got Unknown
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Expected O, but got Unknown
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Expected O, but got Unknown
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Expected O, but got Unknown
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Expected O, but got Unknown
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Expected O, but got Unknown
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Expected O, but got Unknown
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Expected O, but got Unknown
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Expected O, but got Unknown
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Expected O, but got Unknown
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Expected O, but got Unknown
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			MouseSetting = (Grid)target;
			((FrameworkElement)MouseSetting).SizeChanged += new SizeChangedEventHandler(MouseSetting_SizeChanged);
			break;
		case 2:
			MouseColumn = (ColumnDefinition)target;
			break;
		case 3:
			PointerSpeedPanel = (StackPanel)target;
			break;
		case 4:
			MouseMoveSpeedPanel = (StackPanel)target;
			break;
		case 5:
			MouseSpeedSlider = (Slider)target;
			((UIElement)MouseSpeedSlider).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(MouseSpeedSlider_PreviewMouseLeftButtonUp);
			((UIElement)MouseSpeedSlider).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(MouseSpeedSlider_PreviewMouseLeftButtonDown);
			((UIElement)MouseSpeedSlider).PreviewKeyDown += new KeyEventHandler(MouseSpeedSlider_PreviewKeyDown);
			((UIElement)MouseSpeedSlider).PreviewKeyUp += new KeyEventHandler(MouseSpeedSlider_PreviewKeyUp);
			break;
		case 6:
			DoubleClickSpeedPanel = (StackPanel)target;
			break;
		case 7:
			MouseDoubleClickSpeedPanel = (StackPanel)target;
			break;
		case 8:
			DoubleClickSpeedSlider = (Slider)target;
			((UIElement)DoubleClickSpeedSlider).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(DoubleClickSpeedSlider_PreviewMouseLeftButtonUp);
			((UIElement)DoubleClickSpeedSlider).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(MouseSpeedSlider_PreviewMouseLeftButtonDown);
			((UIElement)DoubleClickSpeedSlider).PreviewKeyDown += new KeyEventHandler(DoubleClickSpeedSlider_PreviewKeyDown);
			((UIElement)DoubleClickSpeedSlider).PreviewKeyUp += new KeyEventHandler(DoubleClickSpeedSlider_PreviewKeyUp);
			break;
		case 9:
			VerticalScrollingPanel = (StackPanel)target;
			break;
		case 10:
			MouseScrollPanel = (StackPanel)target;
			break;
		case 11:
			MouseScrollSlider = (Slider)target;
			((UIElement)MouseScrollSlider).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(MouseScrollSlider_PreviewMouseLeftButtonUp);
			((UIElement)MouseScrollSlider).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(MouseSpeedSlider_PreviewMouseLeftButtonDown);
			((UIElement)MouseScrollSlider).PreviewKeyDown += new KeyEventHandler(MouseScrollSlider_PreviewKeyDown);
			((UIElement)MouseScrollSlider).PreviewKeyUp += new KeyEventHandler(MouseScrollSlider_PreviewKeyUp);
			break;
		case 12:
			MagnifierAndProjectPanel = (Grid)target;
			((FrameworkElement)MagnifierAndProjectPanel).SizeChanged += new SizeChangedEventHandler(MagnifierAndProjectPanel_SizeChanged);
			break;
		case 13:
			MagnifierAndProjectColumn = (ColumnDefinition)target;
			break;
		case 14:
			MagnifierPanel = (Grid)target;
			break;
		case 15:
			ZoomInBtn = (Button)target;
			((ButtonBase)ZoomInBtn).Click += new RoutedEventHandler(ZoomInBtn_Click);
			break;
		case 16:
			ZoomOutBtn = (Button)target;
			((ButtonBase)ZoomOutBtn).Click += new RoutedEventHandler(ZoomOutBtn_Click);
			break;
		case 17:
			MagnifierCloseBtn = (Button)target;
			((ButtonBase)MagnifierCloseBtn).Click += new RoutedEventHandler(MagnifierCloseBtn_Click);
			break;
		case 18:
			ProjectPanel = (Grid)target;
			break;
		case 19:
			ProjectPanelBtns = (StackPanel)target;
			break;
		case 20:
			InternalBtn = (Button)target;
			((ButtonBase)InternalBtn).Click += new RoutedEventHandler(InternalBtn_Click);
			break;
		case 21:
			CloneBtn = (Button)target;
			((ButtonBase)CloneBtn).Click += new RoutedEventHandler(CloneBtn_Click);
			break;
		case 22:
			ExtendBtn = (Button)target;
			((ButtonBase)ExtendBtn).Click += new RoutedEventHandler(ExtendBtn_Click);
			break;
		case 23:
			ExternalBtn = (Button)target;
			((ButtonBase)ExternalBtn).Click += new RoutedEventHandler(ExternalBtn_Click);
			break;
		case 24:
			KeyboardAndAnotherPanel = (Grid)target;
			((FrameworkElement)KeyboardAndAnotherPanel).SizeChanged += new SizeChangedEventHandler(KeyboardAndAnotherPanel_SizeChanged);
			break;
		case 25:
			KeyboardPanel = (Grid)target;
			break;
		case 26:
			OnScrnKbBtn = (Button)target;
			((ButtonBase)OnScrnKbBtn).Click += new RoutedEventHandler(OnScrnKbBtn_Click);
			break;
		case 27:
			WirelessDisplayPanel = (Grid)target;
			break;
		case 28:
			connectDisplay = (Button)target;
			((ButtonBase)connectDisplay).Click += new RoutedEventHandler(connectDisplay_Click);
			break;
		case 29:
			PowerSettingAndAppPanel = (Grid)target;
			((FrameworkElement)PowerSettingAndAppPanel).SizeChanged += new SizeChangedEventHandler(PowerSettingAndAppPanel_SizeChanged);
			break;
		case 30:
			PowerAndAppColumn = (ColumnDefinition)target;
			break;
		case 31:
			PowerSettingPanel = (Grid)target;
			break;
		case 32:
			PowerSettingsBtnPanel = (StackPanel)target;
			break;
		case 33:
			ShutDownTimePanel = (StackPanel)target;
			break;
		case 34:
			CurrentSelectedTime = (TextBlock)target;
			break;
		case 35:
			AutoShutDownCombobox = (ComboBox)target;
			break;
		case 36:
			startshutdownBtn = (Button)target;
			((ButtonBase)startshutdownBtn).Click += new RoutedEventHandler(startshutdownBtn_Click);
			break;
		case 37:
			cancelshutdownBtn = (Button)target;
			((ButtonBase)cancelshutdownBtn).Click += new RoutedEventHandler(cancelshutdownBtn_Click);
			break;
		case 38:
			powersleepBtn = (Button)target;
			((ButtonBase)powersleepBtn).Click += new RoutedEventHandler(powersleepBtn_Click);
			break;
		case 39:
			ApplicationPanel = (Grid)target;
			break;
		case 40:
			NortonPanel = (StackPanel)target;
			break;
		case 41:
			NortonInstallBtn = (Button)target;
			((ButtonBase)NortonInstallBtn).Click += new RoutedEventHandler(NortonInstallBtn_Click);
			break;
		case 42:
			TrueColorPanel = (StackPanel)target;
			break;
		case 43:
			TrueColorBtn = (Button)target;
			((ButtonBase)TrueColorBtn).Click += new RoutedEventHandler(TrueColorBtn_Click);
			break;
		case 44:
			ShutdownDisable = (Border)target;
			break;
		case 45:
			ShutdownDialog = (Grid)target;
			break;
		case 46:
			shutdownYesBtn = (Button)target;
			((ButtonBase)shutdownYesBtn).Click += new RoutedEventHandler(shutdownYesBtn_Click);
			break;
		case 47:
			shutdownNoBtn = (Button)target;
			((ButtonBase)shutdownNoBtn).Click += new RoutedEventHandler(shutdownNoBtn_Click);
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
