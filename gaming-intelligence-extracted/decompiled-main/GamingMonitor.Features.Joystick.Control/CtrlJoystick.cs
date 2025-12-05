using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using GamingMonitor.Features.Interface;
using GamingMonitor.ThemeSetting;
using MonitorControlLibrary;

namespace GamingMonitor.Features.Joystick.Control;

public class CtrlJoystick : UserControl, IControl, IComponentConnector
{
	private JoystickViewModel viewModel;

	internal Grid MainPanel;

	internal ListView ButtonList;

	internal Grid JoystickXBoxButtons;

	internal Button Button1;

	internal Button Button2;

	internal Button Button3;

	internal Button Button4;

	internal Button Button5;

	internal Button Button6;

	internal Button Button7;

	internal Button Button8;

	internal Button Button9;

	internal Button Button10;

	internal Button Button11;

	internal Button Button12;

	internal ListView MacrokeyList;

	internal ComboBox DeviceCbx;

	internal ToggleButton SupportListIntro;

	internal Grid CheckKeyDuplicatedPanel;

	internal ToggleButton JoystickListTipButton;

	internal Button RefreshDeviceBtn;

	private bool _contentLoaded;

	public event EventHandler OnControlEvent;

	public CtrlJoystick()
	{
		InitializeComponent();
		init();
	}

	private void init()
	{
		viewModel = new JoystickViewModel();
		viewModel.Init();
		((FrameworkElement)this).DataContext = viewModel;
	}

	public void ChangeTheme(ThemeType type)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		string text = "pack://application:,,,/GamingIntelligence;component/Features/Joystick/Resources/Dictionary/";
		text = type switch
		{
			ThemeType.MAG => text + "RD_Joystick_MAG.xaml", 
			ThemeType.MPG => text + "RD_Joystick_MPG.xaml", 
			ThemeType.MEG => text + "RD_Joystick_MEG.xaml", 
			_ => text + "RD_Joystick_GI.xaml", 
		};
		try
		{
			if (((FrameworkElement)MainPanel).Resources.MergedDictionaries.Count > 0)
			{
				((FrameworkElement)MainPanel).Resources.MergedDictionaries.RemoveAt(0);
			}
		}
		catch
		{
		}
		ResourceDictionary val = new ResourceDictionary();
		val.Source = new Uri(text, UriKind.Absolute);
		((FrameworkElement)MainPanel).Resources.MergedDictionaries.Add(val);
	}

	public void Select()
	{
		viewModel.CheckJoystickDevice();
		viewModel.CheckButtonSettingNonSaved();
	}

	public void Unselect()
	{
		viewModel.StopDetectJoystick();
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

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/features/joystick/control/ctrljoystick.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			MainPanel = (Grid)target;
			break;
		case 2:
			ButtonList = (ListView)target;
			break;
		case 3:
			JoystickXBoxButtons = (Grid)target;
			break;
		case 4:
			Button1 = (Button)target;
			break;
		case 5:
			Button2 = (Button)target;
			break;
		case 6:
			Button3 = (Button)target;
			break;
		case 7:
			Button4 = (Button)target;
			break;
		case 8:
			Button5 = (Button)target;
			break;
		case 9:
			Button6 = (Button)target;
			break;
		case 10:
			Button7 = (Button)target;
			break;
		case 11:
			Button8 = (Button)target;
			break;
		case 12:
			Button9 = (Button)target;
			break;
		case 13:
			Button10 = (Button)target;
			break;
		case 14:
			Button11 = (Button)target;
			break;
		case 15:
			Button12 = (Button)target;
			break;
		case 16:
			MacrokeyList = (ListView)target;
			break;
		case 17:
			DeviceCbx = (ComboBox)target;
			break;
		case 18:
			SupportListIntro = (ToggleButton)target;
			break;
		case 19:
			CheckKeyDuplicatedPanel = (Grid)target;
			break;
		case 20:
			JoystickListTipButton = (ToggleButton)target;
			break;
		case 21:
			RefreshDeviceBtn = (Button)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
