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
using GamingMonitor.ThemeSetting;
using Microsoft.Win32;
using MonitorControlLibrary;
using SecondScreenLibrary;

namespace GamingMonitor.Features.SplitWindow.Control;

public class CtrlSplitWindow : UserControl, IControl, IComponentConnector, IStyleConnector
{
	private ISecondScreen ISecondScrn;

	private BoundTypeCoordinator boundTypeCoordinator;

	private WindowInfo previewWinInfo;

	private const string DictionaryPath = "..\\Features\\SplitWindow\\Resources\\Dictionary\\";

	private const string DictionaryName = "RD_SecondScreen";

	internal CtrlSplitWindow MainWindow;

	internal Grid main;

	internal ComboBox MonitorDeviceList;

	internal Button CleanBtn;

	internal Button ApplyBtn;

	internal StackPanel MainPanel;

	internal Grid BoundPanel;

	internal ListView LvBoundsList;

	internal ListView LvWindowList;

	private bool _contentLoaded;

	private event EventHandler OnMicroKeyPressedEvent;

	public event EventHandler OnControlEvent;

	public CtrlSplitWindow()
	{
		InitializeComponent();
		Init();
	}

	public void ChangeTheme(ThemeType type)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		string text = "pack://application:,,,/GamingIntelligence;component/Features/SplitWindow/Resources/Dictionary/";
		text = type switch
		{
			ThemeType.MAG => text + "RD_SecondScreen_MAG.xaml", 
			ThemeType.MPG => text + "RD_SecondScreen_MPG.xaml", 
			ThemeType.MEG => text + "RD_SecondScreen_MEG.xaml", 
			_ => text + "RD_SecondScreen_GI.xaml", 
		};
		try
		{
			if (((FrameworkElement)main).Resources.MergedDictionaries.Count > 0)
			{
				((FrameworkElement)main).Resources.MergedDictionaries.RemoveAt(0);
			}
		}
		catch
		{
		}
		ResourceDictionary val = new ResourceDictionary();
		val.Source = new Uri(text, UriKind.Absolute);
		((FrameworkElement)main).Resources.MergedDictionaries.Add(val);
	}

	public void Select()
	{
	}

	public void Unselect()
	{
	}

	public void ReceiveMessage(int msg, IntPtr wParam, IntPtr lParam)
	{
	}

	public void Close()
	{
	}

	public void ChangeLayout(MonitorFactory.ModelType model)
	{
	}

	private void Init()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		ISecondScrn = (ISecondScreen)((FrameworkElement)this).DataContext;
		boundTypeCoordinator = new BoundTypeCoordinator();
		boundTypeCoordinator.InitDevListInstance(ISecondScrn.GetDevViewModel());
		boundTypeCoordinator.InitWndListInstance(ISecondScrn.GetWndViewModel());
		boundTypeCoordinator.RefreshBoundList();
		ISecondScrn.OnMoveWindowsCompleted += ISecondScrn_OnMoveWindowsCompleted;
		ISecondScrn.OnDevListRefreshed += ISecondScrn_OnDevListRefreshed;
		SystemEvents.DisplaySettingsChanged += SystemEvents_DisplaySettingsChanged;
		SystemEvents.UserPreferenceChanged += new UserPreferenceChangedEventHandler(SystemEvents_UserPreferenceChanged);
	}

	private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
	{
	}

	private void SystemEvents_DisplaySettingsChanged(object sender, EventArgs e)
	{
	}

	private void ISecondScrn_OnDevListRefreshed(object sender, EventArgs e)
	{
		boundTypeCoordinator.RefreshBoundList();
		if (((Selector)LvBoundsList).SelectedIndex < 0)
		{
			((Selector)LvBoundsList).SelectedIndex = 0;
		}
		if (((Selector)MonitorDeviceList).SelectedIndex < 0)
		{
			((Selector)MonitorDeviceList).SelectedIndex = 0;
		}
	}

	private void ISecondScrn_OnMoveWindowsCompleted()
	{
		if (this.OnControlEvent != null)
		{
			this.OnControlEvent(CtrlFactory.CtrlType.SplitWindow, null);
		}
	}

	private void LvWindowListScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ScrollViewer val = (ScrollViewer)sender;
		val.ScrollToVerticalOffset(val.VerticalOffset - (double)e.Delta);
		((RoutedEventArgs)e).Handled = true;
	}

	private void LvWindowList_ManipulationBoundaryFeedback(object sender, ManipulationBoundaryFeedbackEventArgs e)
	{
		((RoutedEventArgs)e).Handled = true;
	}

	private void LvWindowList_ToolTipOpening(object sender, ToolTipEventArgs e)
	{
	}

	private void LvWindowList_ToolTipClosing(object sender, ToolTipEventArgs e)
	{
	}

	private void CleanBtn_Click(object sender, RoutedEventArgs e)
	{
		((ListBox)LvWindowList).UnselectAll();
	}

	private void ApplyBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void RegisterPreviewWindow(WindowInfo info)
	{
	}

	private void Grid_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		_ = ((FrameworkElement)((sender is Grid) ? sender : null)).ActualWidth;
		_ = 530.0;
	}

	private void LvWindowList_SizeChanged(object sender, SizeChangedEventArgs e)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/features/splitwindow/control/ctrlsplitwindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			MainWindow = (CtrlSplitWindow)target;
			break;
		case 2:
			main = (Grid)target;
			break;
		case 3:
			MonitorDeviceList = (ComboBox)target;
			break;
		case 4:
			CleanBtn = (Button)target;
			((ButtonBase)CleanBtn).Click += new RoutedEventHandler(CleanBtn_Click);
			break;
		case 5:
			ApplyBtn = (Button)target;
			((ButtonBase)ApplyBtn).Click += new RoutedEventHandler(ApplyBtn_Click);
			break;
		case 6:
			MainPanel = (StackPanel)target;
			break;
		case 7:
			BoundPanel = (Grid)target;
			break;
		case 8:
			LvBoundsList = (ListView)target;
			break;
		case 9:
			((FrameworkElement)(Grid)target).SizeChanged += new SizeChangedEventHandler(Grid_SizeChanged);
			break;
		case 10:
			LvWindowList = (ListView)target;
			((UIElement)LvWindowList).ManipulationBoundaryFeedback += LvWindowList_ManipulationBoundaryFeedback;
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
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		if (connectionId == 11)
		{
			((FrameworkElement)(StackPanel)target).ToolTipOpening += new ToolTipEventHandler(LvWindowList_ToolTipOpening);
		}
	}
}
