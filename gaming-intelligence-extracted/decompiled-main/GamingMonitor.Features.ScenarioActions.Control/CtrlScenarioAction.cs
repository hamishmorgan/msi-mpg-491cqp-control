using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using GamingMonitor.Features.Interface;
using GamingMonitor.Features.SplitWindow;
using GamingMonitor.GI;
using GamingMonitor.Interface;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.ThemeSetting;
using GamingMonitor.UAC;
using Microsoft.Win32;
using MonitorControlLibrary;
using SecondScreenLibrary;
using SecondScreenLibrary.SplitWindowAction;

namespace GamingMonitor.Features.ScenarioActions.Control;

public class CtrlScenarioAction : UserControl, IControl, IMicroKey, IComponentConnector, IStyleConnector
{
	private ISecondScreen ISecondScrn;

	private BoundTypeCoordinator boundTypeCoordinator;

	private ProfileManager profileManger;

	private List<ComboBox> ActionListSave = new List<ComboBox>();

	private MicroKeyUnit microKeyUnit;

	private const string DictionaryPath = "..\\Features\\SplitWindow\\Resources\\Dictionary\\";

	private const string DictionaryName = "RD_SecondScreen";

	private ProcessInfo curProcInfo;

	internal CtrlScenarioAction MainWindow;

	internal Grid main;

	internal ComboBox ActionDeviceList;

	internal ComboBox ActionListCob;

	internal Button AddActionBtn;

	internal Button DelBtn;

	internal Button CleanBtn;

	internal Button ApplyBtn;

	internal StackPanel MainPanel;

	internal Grid BoundPanel;

	internal ListView LvBoundsList;

	internal ListView LvWindowList;

	internal Grid AddActionBorder;

	internal TextBlock ActionNameExitedAlarm;

	internal TextBox ActionNameBox;

	internal Button ActionCancelBtn;

	internal Button ActionAddBtn;

	internal Grid DisplaySettingPanel;

	internal Button NonAppBtn;

	private bool _contentLoaded;

	public event EventHandler onScenarioActionDone;

	public event EventHandler onScrnatioActionStart;

	public event EventHandler OnControlEvent;

	public CtrlScenarioAction()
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

	public MicroKeyUnit.FunctionType GetMicroKeyType()
	{
		return MicroKeyUnit.FunctionType.SplitAction;
	}

	public void onMicroKeyPressed(MicroKeyUnit.FuncActive act, int value)
	{
		if (UACUtility.GetInstance().GetCurrentFuncStatus() == UACUtility.AppFunction.Incomplete)
		{
			return;
		}
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			if (value < 0)
			{
				value = 0;
			}
			((Selector)ActionListCob).SelectedIndex = value;
			((SecondScreenViewModel)((FrameworkElement)this).DataContext).ChangeActionCommand.Execute(((Selector)ActionListCob).SelectedItem);
			((SecondScreenViewModel)((FrameworkElement)this).DataContext).ActionApplyCommand.Execute(null);
		});
	}

	public void onMultiKeyValueFunctionAct(MicroKeyUnit.FuncActive act, List<int> value)
	{
	}

	public List<string> GetKeySubValues(MicroKeyUnit.FuncActive act)
	{
		List<string> list = new List<string>();
		foreach (ActionInfo action in ISecondScrn.GetActViewModel().ActionList)
		{
			list.Add(action.ActionName);
		}
		return list;
	}

	public void Select()
	{
	}

	public void Unselect()
	{
	}

	public void ReceiveMessage(int msg, IntPtr wParam, IntPtr lParam)
	{
		ISecondScrn.ReceiveMessage(msg, wParam, lParam);
	}

	public void Close()
	{
	}

	public void ChangeLayout(MonitorFactory.ModelType model)
	{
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
		((FrameworkElement)main).Resources.MergedDictionaries.Add(GIModelFactory.GetDictionary("..\\Features\\SplitWindow\\Resources\\Dictionary\\", "RD_SecondScreen", model));
	}

	private void Init()
	{
		profileManger = ProfileManager.GetInstance();
		ISecondScrn = (ISecondScreen)((FrameworkElement)this).DataContext;
		ISecondScrn.OnMoveWindowsCompleted += ISecondScrn_OnMoveWindowsCompleted;
		ISecondScrn.OnNonAction += ISecondScrn_OnNonAction;
		boundTypeCoordinator = new BoundTypeCoordinator();
		boundTypeCoordinator.InitDevListInstance(ISecondScrn.GetDevViewModel());
		boundTypeCoordinator.InitWndListInstance(ISecondScrn.GetWndViewModel());
		boundTypeCoordinator.RefreshBoundList();
		ISecondScrn.GetActViewModel().LoadActionList(profileManger.LoadActionFile());
		if (ISecondScrn.GetActViewModel().ActionList.Count != 0)
		{
			((SecondScreenViewModel)((FrameworkElement)this).DataContext).ChangeActionCommand.Execute(ISecondScrn.GetActViewModel().ActionList[0]);
		}
		else
		{
			ISecondScrn.GetActViewModel().NonProfileVisible = true;
		}
		microKeyUnit = MicroKeyUnit.GetInstance();
		microKeyUnit.AddKeyFunction(this);
	}

	private void ISecondScrn_OnNonAction()
	{
		if (ISecondScrn.GetActViewModel().ActionList.Count == 0)
		{
			ISecondScrn.GetActViewModel().NonProfileVisible = true;
		}
	}

	private void ISecondScrn_OnMoveWindowsCompleted()
	{
		try
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
			{
				if (this.onScenarioActionDone != null)
				{
					this.onScenarioActionDone(null, null);
				}
			});
		}
		catch
		{
		}
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)AddActionBorder).Visibility = (Visibility)0;
	}

	private void ActionAddBtn_Click(object sender, RoutedEventArgs e)
	{
		if (ActionNameBox.Text.Equals(string.Empty))
		{
			return;
		}
		foreach (ActionInfo action in ISecondScrn.GetActViewModel().ActionList)
		{
			if (action.ActionName.Equals(ActionNameBox.Text))
			{
				((UIElement)ActionNameExitedAlarm).Visibility = (Visibility)0;
				return;
			}
		}
		((UIElement)ActionNameExitedAlarm).Visibility = (Visibility)2;
		((UIElement)AddActionBorder).Visibility = (Visibility)2;
		SaveActionFiles();
	}

	private void ActionCancelBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)ActionNameExitedAlarm).Visibility = (Visibility)2;
		((UIElement)AddActionBorder).Visibility = (Visibility)2;
		ActionNameBox.Text = string.Empty;
		if (ISecondScrn.GetActViewModel().ActionList.Count == 0)
		{
			ISecondScrn.GetActViewModel().NonProfileVisible = true;
		}
	}

	private void Button_Click_1(object sender, RoutedEventArgs e)
	{
	}

	private void ActionSwitch_Checked(object sender, RoutedEventArgs e)
	{
		try
		{
			((UIElement)LvBoundsList).Visibility = (Visibility)0;
			((UIElement)ActionDeviceList).Visibility = (Visibility)0;
			((UIElement)AddActionBtn).Visibility = (Visibility)0;
			((UIElement)DelBtn).Visibility = (Visibility)0;
			if (((Selector)ActionListCob).SelectedItem == null)
			{
				((Selector)ActionListCob).SelectedIndex = 0;
			}
		}
		catch
		{
		}
	}

	private void ApplyBtn_Click(object sender, RoutedEventArgs e)
	{
		if (this.onScrnatioActionStart != null)
		{
			this.onScrnatioActionStart(null, null);
		}
	}

	private void CleanBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void LvBoundsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		SaveActionFiles();
	}

	private void SaveActionFiles()
	{
		if (ISecondScrn != null)
		{
			profileManger.SetActionFiles(ISecondScrn.GetActViewModel().ActionList);
			profileManger.StartSaveTimer();
		}
	}

	private void ActionDeviceList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		SaveActionFiles();
	}

	private void Button_Click_2(object sender, RoutedEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Button val = (Button)((sender is Button) ? sender : null);
		curProcInfo = ((FrameworkElement)val).Tag as ProcessInfo;
		OpenFileDialog val2 = new OpenFileDialog
		{
			Filter = "Execution file|*.exe",
			DereferenceLinks = true
		};
		((FileDialog)val2).FileOk += openFileDialog_FileOk;
		((CommonDialog)val2).ShowDialog();
	}

	private void openFileDialog_FileOk(object sender, CancelEventArgs e)
	{
		OpenFileDialog val = (OpenFileDialog)((sender is OpenFileDialog) ? sender : null);
		if (ISecondScrn.GetActViewModel().NorActionInfo.ProcessPath.Where((ProcessInfo p) => p == curProcInfo).Count() == 0)
		{
			foreach (ActionInfo action in ISecondScrn.GetActViewModel().ActionList)
			{
				if (action.ProcessPath.Where((ProcessInfo f) => f == curProcInfo).Count() <= 0)
				{
					continue;
				}
				foreach (ProcessInfo item in action.ProcessPath)
				{
					if (item.ProcessPath.Equals(((FileDialog)val).FileName))
					{
						return;
					}
				}
			}
		}
		else
		{
			foreach (ProcessInfo item2 in ISecondScrn.GetActViewModel().NorActionInfo.ProcessPath)
			{
				if (item2.ProcessPath.Equals(((FileDialog)val).FileName))
				{
					return;
				}
			}
		}
		curProcInfo.ProcessPath = ((FileDialog)val).FileName;
		SaveActionFiles();
	}

	private BitmapImage BitmapToBitmapImage(Bitmap bitmap)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		BitmapImage val = new BitmapImage();
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			((Image)bitmap).Save((Stream)memoryStream, ImageFormat.Png);
			memoryStream.Position = 0L;
			val.BeginInit();
			val.StreamSource = memoryStream;
			val.CacheOption = (BitmapCacheOption)1;
			val.EndInit();
		}
		catch (Exception)
		{
		}
		return val;
	}

	private int CheckSelectedIndexDuplicate(int index1, int index2)
	{
		if (index1 == index2)
		{
			return -1;
		}
		SaveActionList();
		return index1;
	}

	private void SaveActionList()
	{
		List<int> list = new List<int>();
		foreach (ComboBox item in ActionListSave)
		{
			list.Add(((Selector)item).SelectedIndex);
		}
		profileManger.SetActionListFiles(list);
	}

	private void Button_Click_3(object sender, RoutedEventArgs e)
	{
		(((FrameworkElement)((sender is Button) ? sender : null)).Tag as ProcessInfo).ProcessPath = string.Empty;
	}

	private static void CreatePathList(Dictionary<ActionInfo, List<string>> actionDictionary, ActionInfo action)
	{
		if (action == null)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (ProcessInfo item in action.ProcessPath)
		{
			if (item.Enabled)
			{
				list.Add(item.ProcessPath);
			}
		}
		if (!actionDictionary.ContainsKey(action))
		{
			actionDictionary.Add(action, list);
		}
	}

	private void ScenarioApplyBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void DelBtn_Click(object sender, RoutedEventArgs e)
	{
	}

	private void ActionDeleteBtn_Click(object sender, RoutedEventArgs e)
	{
		(((FrameworkElement)((sender is Button) ? sender : null)).Tag as ProcessInfo).ProcessPath = string.Empty;
	}

	private void NonAppBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)AddActionBorder).Visibility = (Visibility)0;
		ISecondScrn.GetActViewModel().NonProfileVisible = false;
	}

	private void DelBtn_Click_1(object sender, RoutedEventArgs e)
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/features/scenarioactions/control/ctrlscenarioaction.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected O, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected O, but got Unknown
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
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected O, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected O, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected O, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			MainWindow = (CtrlScenarioAction)target;
			break;
		case 2:
			main = (Grid)target;
			break;
		case 3:
			ActionDeviceList = (ComboBox)target;
			((Selector)ActionDeviceList).SelectionChanged += new SelectionChangedEventHandler(ActionDeviceList_SelectionChanged);
			break;
		case 4:
			ActionListCob = (ComboBox)target;
			break;
		case 5:
			AddActionBtn = (Button)target;
			((ButtonBase)AddActionBtn).Click += new RoutedEventHandler(Button_Click);
			break;
		case 6:
			DelBtn = (Button)target;
			break;
		case 7:
			CleanBtn = (Button)target;
			((ButtonBase)CleanBtn).Click += new RoutedEventHandler(CleanBtn_Click);
			break;
		case 8:
			ApplyBtn = (Button)target;
			((ButtonBase)ApplyBtn).Click += new RoutedEventHandler(ApplyBtn_Click);
			break;
		case 9:
			MainPanel = (StackPanel)target;
			break;
		case 10:
			BoundPanel = (Grid)target;
			break;
		case 11:
			LvBoundsList = (ListView)target;
			((Selector)LvBoundsList).SelectionChanged += new SelectionChangedEventHandler(LvBoundsList_SelectionChanged);
			break;
		case 12:
			LvWindowList = (ListView)target;
			break;
		case 15:
			AddActionBorder = (Grid)target;
			break;
		case 16:
			ActionNameExitedAlarm = (TextBlock)target;
			break;
		case 17:
			ActionNameBox = (TextBox)target;
			break;
		case 18:
			ActionCancelBtn = (Button)target;
			((ButtonBase)ActionCancelBtn).Click += new RoutedEventHandler(ActionCancelBtn_Click);
			break;
		case 19:
			ActionAddBtn = (Button)target;
			((ButtonBase)ActionAddBtn).Click += new RoutedEventHandler(ActionAddBtn_Click);
			break;
		case 20:
			DisplaySettingPanel = (Grid)target;
			break;
		case 21:
			NonAppBtn = (Button)target;
			((ButtonBase)NonAppBtn).Click += new RoutedEventHandler(NonAppBtn_Click);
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
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		switch (connectionId)
		{
		case 13:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(ActionDeleteBtn_Click);
			break;
		case 14:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Button_Click_2);
			break;
		}
	}
}
