using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using GamingMonitor.ThemeSetting;

namespace GamingMonitor.FirmwareUpdate;

public class FirmwareUpdateControl : UserControl, IComponentConnector
{
	public delegate void dlg_OnFWUpdateOpen();

	public delegate void dlg_OnMCUUpdateOpen();

	public delegate void dlg_OnJoystickFWUpdateOpen();

	private FirmwareUpdateViewModel viewModel = new FirmwareUpdateViewModel();

	private FirmwareUpdateInfo selectedItem;

	internal Grid MainPanel;

	internal ComboBox ChooseUpdateCbx;

	internal Button ShowFWUpdateBtn;

	private bool _contentLoaded;

	public event dlg_OnFWUpdateOpen OnFWUpdateOpen;

	public event dlg_OnMCUUpdateOpen OnMCUUpdateOpen;

	public event dlg_OnJoystickFWUpdateOpen OnJoystickFWUpdateOpen;

	public FirmwareUpdateControl()
	{
		InitializeComponent();
		viewModel.Init();
		((FrameworkElement)this).DataContext = viewModel;
	}

	public void ChangeTheme(ThemeType type)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		string text = "pack://application:,,,/GamingIntelligence;component/FirmwareUpdate/Resource/Dictionary/";
		text = type switch
		{
			ThemeType.MAG => text + "CtrlFWUpdateDictionary_MAG.xaml", 
			ThemeType.MPG => text + "CtrlFWUpdateDictionary_MPG.xaml", 
			ThemeType.MEG => text + "CtrlFWUpdateDictionary_MEG.xaml", 
			_ => text + "CtrlFWUpdateDictionary_GI.xaml", 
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

	public void Update()
	{
		viewModel.UpdateList();
		((Selector)ChooseUpdateCbx).SelectedIndex = 0;
	}

	private void ChooseUpdateCbx_DropDownClosed(object sender, EventArgs e)
	{
	}

	private void ChooseUpdateCbx_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		ComboBox val = (ComboBox)sender;
		if (((Selector)val).SelectedIndex > -1)
		{
			selectedItem = (FirmwareUpdateInfo)((Selector)val).SelectedItem;
		}
	}

	private void ShowFWUpdateBtn_Click(object sender, RoutedEventArgs e)
	{
		if (selectedItem.FunctionType == 0)
		{
			if (this.OnFWUpdateOpen != null)
			{
				this.OnFWUpdateOpen();
			}
		}
		else if (selectedItem.FunctionType == 1)
		{
			if (this.OnMCUUpdateOpen != null)
			{
				this.OnMCUUpdateOpen();
			}
		}
		else if (selectedItem.FunctionType == 2 && this.OnJoystickFWUpdateOpen != null)
		{
			this.OnJoystickFWUpdateOpen();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/firmwareupdate/firmwareupdatecontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			MainPanel = (Grid)target;
			break;
		case 2:
			ChooseUpdateCbx = (ComboBox)target;
			((Selector)ChooseUpdateCbx).SelectionChanged += new SelectionChangedEventHandler(ChooseUpdateCbx_SelectionChanged);
			break;
		case 3:
			ShowFWUpdateBtn = (Button)target;
			((ButtonBase)ShowFWUpdateBtn).Click += new RoutedEventHandler(ShowFWUpdateBtn_Click);
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
