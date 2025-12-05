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
using GamingMonitor.TabPage.Control;
using GamingMonitor.ThemeSetting;
using GamingMonitor.UAC;
using MonitorControlLibrary;

namespace GamingMonitor.Features.OneKey.Control;

public class CtrlOneKey : UserControl, IControl, IComponentConnector, IStyleConnector
{
	private OneKeyViewModel viewModel;

	private const string DictionaryPath = "..\\Features\\OneKey\\Resources\\Dictionary\\";

	private const string DictionaryName = "RD_OneKey";

	private double comboboxWidth = 372.0;

	private double funcWidth = 372.0;

	internal Grid main;

	internal ColumnDefinition column1;

	internal ColumnDefinition column2;

	internal StackPanel funcComboboxPanel;

	internal ComboBox OneKeyFuncList;

	internal Grid funcContext;

	internal Grid ItemListPanel;

	internal ListView OneKeyFuncValueList;

	internal Grid ImagePanel;

	internal Border FaceIcon;

	internal Border AmbientLightIcon;

	internal Border SwitchProfileIcon;

	internal StackPanel ForgroundIcon;

	internal StackPanel SplitWindowIcon;

	internal StackPanel PIPIcon;

	internal StackPanel PBPIcon;

	internal StackPanel InfoIcon;

	internal StackPanel SoundTuneIcon;

	internal StackPanel AmbientRGBLightIcon;

	internal Border OptixScopeIcon;

	internal Grid CanNotToUse;

	internal StackPanel ScreenAssistancePanel;

	internal ListView CrosshairVPanel;

	internal StackPanel SmartCrosshairPanel;

	internal ListView SmartCrosshairVPanel;

	internal ListView SmartCrosshairColor;

	internal ListView CrosshairSize;

	internal Grid OptixScopePanel;

	internal ListView OptixScopeSizeList;

	internal ListView OptixScopeRatioList;

	internal Button EditBtn;

	private bool _contentLoaded;

	public event EventHandler OnControlEvent;

	public CtrlOneKey()
	{
		InitializeComponent();
		Init();
	}

	public void ChangeTheme(ThemeType type)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		string text = "pack://application:,,,/GamingIntelligence;component/Features/OneKey/Resources/Dictionary/";
		text = type switch
		{
			ThemeType.MAG => text + "RD_OneKey_MAG.xaml", 
			ThemeType.MPG => text + "RD_OneKey_MPG.xaml", 
			ThemeType.MEG => text + "RD_OneKey_MEG.xaml", 
			_ => text + "RD_OneKey_GI.xaml", 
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

	private void Init()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		viewModel = new OneKeyViewModel();
		((FrameworkElement)this).DataContext = viewModel;
		((Selector)OneKeyFuncList).SelectionChanged += new SelectionChangedEventHandler(OneKeyFuncList_SelectionChanged);
		((Selector)OneKeyFuncValueList).SelectionChanged += new SelectionChangedEventHandler(OneKeyFuncValueList_SelectionChanged);
	}

	public void Select()
	{
		viewModel.InitOnekeyList();
		viewModel.UpdateOneKeyList(viewModel.SelectedOneKeyFunc);
		viewModel.InitProfile();
		ChangeFuncIcon();
		UpdateListSelectedIndex();
	}

	private void UpdateListSelectedIndex()
	{
		int returnValue = 0;
		int returnValue2 = 0;
		switch (viewModel.GetFuncType())
		{
		case MicroKeyUnit.FuncActive.SplitAction:
		case MicroKeyUnit.FuncActive.Profile:
		case MicroKeyUnit.FuncActive.NightVision:
		case MicroKeyUnit.FuncActive.InputSource:
		case MicroKeyUnit.FuncActive.AutoBrightnessControl:
		case MicroKeyUnit.FuncActive.KVM:
		{
			int num = viewModel.OneKeyValueList.FindIndex((string i) => i.Equals(viewModel.GetFunctionItem()));
			if (num < 0)
			{
				num = 0;
			}
			((Selector)OneKeyFuncValueList).SelectedIndex = num;
			break;
		}
		case MicroKeyUnit.FuncActive.Crosshair:
		{
			viewModel.GetFunctionValue(out returnValue);
			int num = returnValue - 1;
			if (num < 0)
			{
				num = 0;
			}
			((Selector)CrosshairVPanel).SelectedIndex = num;
			BaseRadioBtn baseRadioBtn = (BaseRadioBtn)((Selector)CrosshairVPanel).SelectedItem;
			if (baseRadioBtn != null)
			{
				viewModel.OnChangeFuncValue();
				viewModel.UpdateOneKeyFuncValue(baseRadioBtn.Tag);
			}
			break;
		}
		case MicroKeyUnit.FuncActive.SmartCrosshair:
		{
			viewModel.GetFunctionValue(out returnValue);
			int num = returnValue - 1;
			if (num < 0)
			{
				num = 0;
			}
			((Selector)SmartCrosshairVPanel).SelectedIndex = num;
			if (viewModel.GetFunctionSecondValue(out returnValue2))
			{
				((Selector)SmartCrosshairColor).SelectedIndex = returnValue2;
			}
			else
			{
				((Selector)SmartCrosshairColor).SelectedIndex = 2;
			}
			BaseRadioBtn baseRadioBtn = (BaseRadioBtn)((Selector)SmartCrosshairVPanel).SelectedItem;
			if (baseRadioBtn != null)
			{
				viewModel.OnChangeFuncValue();
				viewModel.UpdateOneKeyFuncValue(baseRadioBtn.Tag);
			}
			break;
		}
		case MicroKeyUnit.FuncActive.AICrosshair:
		{
			viewModel.GetFunctionValue(out returnValue);
			int num = returnValue - 1;
			if (num < 0)
			{
				num = 0;
			}
			((Selector)SmartCrosshairVPanel).SelectedIndex = num;
			if (viewModel.GetFunctionSecondValue(out returnValue2))
			{
				((Selector)SmartCrosshairColor).SelectedIndex = returnValue2;
			}
			else
			{
				((Selector)SmartCrosshairColor).SelectedIndex = 2;
			}
			if (viewModel.GetFunctionThirdValue(out returnValue2))
			{
				((Selector)CrosshairSize).SelectedIndex = returnValue2;
			}
			else
			{
				((Selector)CrosshairSize).SelectedIndex = 2;
			}
			BaseRadioBtn baseRadioBtn = (BaseRadioBtn)((Selector)SmartCrosshairVPanel).SelectedItem;
			if (baseRadioBtn != null)
			{
				viewModel.OnChangeFuncValue();
				viewModel.UpdateOneKeyFuncValue(baseRadioBtn.Tag);
			}
			break;
		}
		case MicroKeyUnit.FuncActive.OptixScope:
			viewModel.GetFunctionValue(out returnValue);
			viewModel.GetFunctionSecondValue(out returnValue2);
			((Selector)OptixScopeSizeList).SelectedIndex = returnValue;
			((Selector)OptixScopeRatioList).SelectedIndex = returnValue2;
			break;
		}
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

	private void OneKeyFuncList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		if (((Selector)val).SelectedItem != null)
		{
			viewModel.UpdateOneKeyList((OneKeyFuncInfo)((Selector)val).SelectedItem);
			ChangeFuncIcon();
			UpdateListSelectedIndex();
		}
	}

	private void OneKeyFuncValueList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ListView val = (ListView)((sender is ListView) ? sender : null);
		if (((Selector)val).SelectedItem != null)
		{
			viewModel.UpdateOneKeyFuncValue(((Selector)val).SelectedItem.ToString());
		}
	}

	private void ChangeFuncIcon()
	{
		MicroKeyUnit.FuncActive funcType = viewModel.GetFuncType();
		((UIElement)FaceIcon).Visibility = (Visibility)2;
		((UIElement)AmbientLightIcon).Visibility = (Visibility)2;
		((UIElement)ForgroundIcon).Visibility = (Visibility)2;
		((UIElement)PBPIcon).Visibility = (Visibility)2;
		((UIElement)PIPIcon).Visibility = (Visibility)2;
		((UIElement)SwitchProfileIcon).Visibility = (Visibility)2;
		((UIElement)SplitWindowIcon).Visibility = (Visibility)2;
		((UIElement)SoundTuneIcon).Visibility = (Visibility)2;
		((UIElement)AmbientRGBLightIcon).Visibility = (Visibility)2;
		((UIElement)OptixScopeIcon).Visibility = (Visibility)2;
		switch (funcType)
		{
		case MicroKeyUnit.FuncActive.AmbientLight:
			((UIElement)AmbientLightIcon).Visibility = (Visibility)0;
			break;
		case MicroKeyUnit.FuncActive.Foreground:
			((UIElement)ForgroundIcon).Visibility = (Visibility)0;
			break;
		case MicroKeyUnit.FuncActive.PBP:
			((UIElement)PBPIcon).Visibility = (Visibility)0;
			break;
		case MicroKeyUnit.FuncActive.PIP:
			((UIElement)PIPIcon).Visibility = (Visibility)0;
			break;
		case MicroKeyUnit.FuncActive.ProfileSwitch:
			((UIElement)SwitchProfileIcon).Visibility = (Visibility)0;
			break;
		case MicroKeyUnit.FuncActive.SwitchSplitWindow:
			((UIElement)SplitWindowIcon).Visibility = (Visibility)0;
			break;
		case MicroKeyUnit.FuncActive.SmartProfile:
			((UIElement)FaceIcon).Visibility = (Visibility)0;
			break;
		case MicroKeyUnit.FuncActive.AmbientRGBLight:
			((UIElement)AmbientRGBLightIcon).Visibility = (Visibility)0;
			break;
		case MicroKeyUnit.FuncActive.SoundTune:
			((UIElement)SoundTuneIcon).Visibility = (Visibility)0;
			break;
		case MicroKeyUnit.FuncActive.OptixScope:
		case MicroKeyUnit.FuncActive.OptixScopeRatio:
		case MicroKeyUnit.FuncActive.OptixScopeSize:
			((UIElement)OptixScopeIcon).Visibility = (Visibility)0;
			break;
		}
		EditBtnVisible();
	}

	private void EditBtnVisible()
	{
		MicroKeyUnit.FuncActive funcType = viewModel.GetFuncType();
		if ((uint)(funcType - 1) <= 1u)
		{
			if (UACUtility.GetInstance().GetCurrentFuncStatus() == UACUtility.AppFunction.Complete)
			{
				((UIElement)EditBtn).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)EditBtn).Visibility = (Visibility)2;
			}
		}
		else
		{
			((UIElement)EditBtn).Visibility = (Visibility)2;
		}
	}

	private void RadioButton_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		viewModel.OnChangeFuncValue();
		viewModel.UpdateOneKeyFuncValue(((FrameworkElement)val).Tag.ToString());
	}

	private void EditBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.EditFunction();
	}

	private void OneKeyFuncValueList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
	}

	private void OneKeyFuncList_DropDownOpened(object sender, EventArgs e)
	{
		viewModel.CheckOneKeyVisableOfList();
	}

	private void MacroKeyItem_Checked(object sender, RoutedEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		viewModel.OnChangeFuncValue();
		viewModel.UpdateOneKeyFuncValue(((ContentControl)val).Content.ToString());
	}

	private void SmartColorRbtn_Checked(object sender, RoutedEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		viewModel.OnChangeFuncValue();
		viewModel.UpdateOneKeyFuncSubValue(((FrameworkElement)val).Tag.ToString());
	}

	private void OptixScopeSizeList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ListView val = (ListView)((sender is ListView) ? sender : null);
		viewModel.OnChangeFuncValue();
		viewModel.UpdateOneKeyFuncValue(((Selector)val).SelectedIndex.ToString());
	}

	private void OptixScopeRatioList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ListView val = (ListView)((sender is ListView) ? sender : null);
		viewModel.OnChangeFuncValue();
		viewModel.UpdateOneKeyFuncSubValue(((Selector)val).SelectedIndex.ToString());
	}

	private void Grid_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (((FrameworkElement)main).ActualWidth <= 1000.0 && !viewModel.FuncWarp)
		{
			viewModel.FuncWarp = true;
			funcWidth = ((FrameworkElement)main).ActualWidth;
			Grid.SetRow((UIElement)(object)funcComboboxPanel, 0);
			Grid.SetRowSpan((UIElement)(object)funcComboboxPanel, 1);
			Grid.SetRow((UIElement)(object)funcContext, 1);
			Grid.SetRowSpan((UIElement)(object)funcContext, 1);
			Grid.SetColumn((UIElement)(object)funcComboboxPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)funcComboboxPanel, 2);
			Grid.SetColumn((UIElement)(object)funcContext, 0);
			Grid.SetColumnSpan((UIElement)(object)funcContext, 2);
		}
		else if (((FrameworkElement)main).ActualWidth > 1000.0 && viewModel.FuncWarp)
		{
			viewModel.FuncWarp = false;
			Grid.SetColumn((UIElement)(object)funcComboboxPanel, 0);
			Grid.SetColumnSpan((UIElement)(object)funcComboboxPanel, 1);
			Grid.SetColumn((UIElement)(object)funcContext, 1);
			Grid.SetColumnSpan((UIElement)(object)funcContext, 1);
			Grid.SetRow((UIElement)(object)funcComboboxPanel, 0);
			Grid.SetRowSpan((UIElement)(object)funcComboboxPanel, 2);
			Grid.SetRow((UIElement)(object)funcContext, 0);
			Grid.SetRowSpan((UIElement)(object)funcContext, 2);
		}
	}

	private void SmartSizeRbtn_Checked(object sender, RoutedEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		viewModel.OnChangeFuncValue();
		viewModel.UpdateOneKeyFuncThirdValue(((FrameworkElement)val).Tag.ToString());
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/features/onekey/control/ctrlonekey.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected O, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected O, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected O, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected O, but got Unknown
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected O, but got Unknown
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected O, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Expected O, but got Unknown
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected O, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected O, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected O, but got Unknown
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Expected O, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected O, but got Unknown
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Expected O, but got Unknown
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected O, but got Unknown
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Expected O, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected O, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Expected O, but got Unknown
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			main = (Grid)target;
			break;
		case 2:
			((FrameworkElement)(Grid)target).SizeChanged += new SizeChangedEventHandler(Grid_SizeChanged);
			break;
		case 3:
			column1 = (ColumnDefinition)target;
			break;
		case 4:
			column2 = (ColumnDefinition)target;
			break;
		case 5:
			funcComboboxPanel = (StackPanel)target;
			break;
		case 6:
			OneKeyFuncList = (ComboBox)target;
			OneKeyFuncList.DropDownOpened += OneKeyFuncList_DropDownOpened;
			break;
		case 7:
			funcContext = (Grid)target;
			break;
		case 8:
			ItemListPanel = (Grid)target;
			break;
		case 9:
			OneKeyFuncValueList = (ListView)target;
			break;
		case 11:
			ImagePanel = (Grid)target;
			break;
		case 12:
			FaceIcon = (Border)target;
			break;
		case 13:
			AmbientLightIcon = (Border)target;
			break;
		case 14:
			SwitchProfileIcon = (Border)target;
			break;
		case 15:
			ForgroundIcon = (StackPanel)target;
			break;
		case 16:
			SplitWindowIcon = (StackPanel)target;
			break;
		case 17:
			PIPIcon = (StackPanel)target;
			break;
		case 18:
			PBPIcon = (StackPanel)target;
			break;
		case 19:
			InfoIcon = (StackPanel)target;
			break;
		case 20:
			SoundTuneIcon = (StackPanel)target;
			break;
		case 21:
			AmbientRGBLightIcon = (StackPanel)target;
			break;
		case 22:
			OptixScopeIcon = (Border)target;
			break;
		case 23:
			CanNotToUse = (Grid)target;
			break;
		case 24:
			ScreenAssistancePanel = (StackPanel)target;
			break;
		case 25:
			CrosshairVPanel = (ListView)target;
			break;
		case 27:
			SmartCrosshairPanel = (StackPanel)target;
			break;
		case 28:
			SmartCrosshairVPanel = (ListView)target;
			break;
		case 30:
			SmartCrosshairColor = (ListView)target;
			break;
		case 32:
			CrosshairSize = (ListView)target;
			break;
		case 34:
			OptixScopePanel = (Grid)target;
			break;
		case 35:
			OptixScopeSizeList = (ListView)target;
			((Selector)OptixScopeSizeList).SelectionChanged += new SelectionChangedEventHandler(OptixScopeSizeList_SelectionChanged);
			break;
		case 36:
			OptixScopeRatioList = (ListView)target;
			((Selector)OptixScopeRatioList).SelectionChanged += new SelectionChangedEventHandler(OptixScopeRatioList_SelectionChanged);
			break;
		case 37:
			EditBtn = (Button)target;
			((ButtonBase)EditBtn).Click += new RoutedEventHandler(EditBtn_Click);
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
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		switch (connectionId)
		{
		case 10:
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(MacroKeyItem_Checked);
			break;
		case 26:
			((UIElement)(RadioButton)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(RadioButton_PreviewMouseLeftButtonDown);
			break;
		case 29:
			((UIElement)(RadioButton)target).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(RadioButton_PreviewMouseLeftButtonDown);
			break;
		case 31:
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(SmartColorRbtn_Checked);
			break;
		case 33:
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(SmartSizeRbtn_Checked);
			break;
		}
	}
}
