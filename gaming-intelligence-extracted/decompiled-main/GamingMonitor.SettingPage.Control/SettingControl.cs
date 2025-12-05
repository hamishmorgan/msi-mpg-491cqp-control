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
using System.Windows.Media;
using System.Windows.Threading;
using GamingMonitor.GI;
using GamingMonitor.Helper;
using GamingMonitor.Interface;
using GamingMonitor.Monitor.Remote;
using MonitorControlLibrary;

namespace GamingMonitor.SettingPage.Control;

public class SettingControl : UserControl, IComponentConnector, IStyleConnector
{
	public delegate void dlg_OnFWUpdateOpen();

	public delegate void dlg_OnMCUUpdateOpen();

	public delegate void dlg_OnJoystickFWUpdateOpen();

	public delegate void dlg_OnUpdateSpectrumBarStatus(int value);

	private SettingViewModel viewModel;

	private Unit RemoteUnit;

	private string DictionaryPath = "..\\SettingPage\\Resources\\Dictionary\\";

	private string DictionaryName = "SettingDictionary";

	internal Grid MainBg;

	internal Border SystemSettingBg;

	internal Border HotkeyBg;

	internal Border NavikeyBg;

	internal Grid FiveWaysHotkeyPanel;

	internal Grid NavikeyMarginPanel;

	internal ComboBox NaviUpCbx;

	internal ComboBox NaviLeftCbx;

	internal ComboBox NaviDownCbx;

	internal ComboBox NaviRightCbx;

	internal Grid HotkeyPanel;

	internal Grid HotkeyMarginPanel;

	internal CheckBox HotkeyCb;

	internal ListView HotkeyListView;

	internal Grid SystemPanel;

	internal Grid SettingMarginPanel;

	internal ComboBox LanguageCb;

	internal ListView InputSourceList;

	internal ListView AudioSourceList;

	internal ListView TransparencyList;

	internal CheckBox RemoteEnabledCb;

	internal CheckBox ECOFriendlyCb;

	internal CheckBox AutoscanBtn;

	internal Grid AudtioSourcePanel_powerbtn;

	internal Grid PowerBtnPanel;

	internal Grid OSDTimeoutAndHDMICECPanel;

	internal CheckBox InfoOnScrnBtn;

	internal CheckBox QCBtn;

	internal Grid OSDTimeoutPanel;

	internal Slider AudioVolume;

	internal Grid TransparencyPanel;

	internal ListView NewTransparencyList;

	internal Grid FWUpdateAndTransPanel;

	internal ListView FWTransparencyList;

	internal Button FWUpdateBtn;

	internal StackPanel GIFirmwareUpdate;

	internal Button ScalerUpdateBtn;

	internal ComboBox MysticLightCb;

	internal ComboBox RGBBrightnessCb;

	internal ListView GITransparencyList;

	internal RadioButton SystemSettingRbtn;

	private bool _contentLoaded;

	public event EventHandler OnCloseSetting;

	public event EventHandler OnSendingCommand;

	public event EventHandler OnSendingCommandDone;

	public event dlg_OnFWUpdateOpen OnFWUpdateOpen;

	public event dlg_OnMCUUpdateOpen OnMCUUpdateOpen;

	public event dlg_OnJoystickFWUpdateOpen OnJoystickFWUpdateOpen;

	public event dlg_OnUpdateSpectrumBarStatus OnUpdateSpectrumBarStatus;

	public SettingControl()
	{
		InitializeComponent();
		Init();
	}

	private void Init()
	{
		viewModel = new SettingViewModel();
		((FrameworkElement)this).DataContext = viewModel;
		viewModel.OnOneSettingDone += ViewModel_OnOneSettingDone;
		viewModel.OnCheckGlobalStatusDone += ViewModel_OnCheckGlobalStatusDone;
		RemoteUnit = Unit.GetInstance();
		viewModel.CheckModelLayout();
	}

	private void ViewModel_OnCheckGlobalStatusDone()
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			((Selector)RGBBrightnessCb).SelectedIndex = viewModel.ConvertBrightnessValueToIndex();
			((Selector)MysticLightCb).SelectedIndex = viewModel.GetMysticLightValue();
		});
		if (this.OnUpdateSpectrumBarStatus != null)
		{
			this.OnUpdateSpectrumBarStatus(viewModel.GetMysticLightValue());
		}
	}

	private void ViewModel_OnOneSettingDone(object sender, EventArgs e)
	{
		if (this.OnSendingCommandDone != null)
		{
			this.OnSendingCommandDone(sender, null);
		}
	}

	public void ReceiveHotkey(int id)
	{
		viewModel.SendHotKeyFunction(id);
	}

	public void LoadMonitorSetting()
	{
		viewModel.LoadGlobalSetting();
		viewModel.InitSettingData();
		UpdateUI();
	}

	public void SyncGlobalSetting()
	{
		viewModel.SyncGlobalStatusWithMonitor();
	}

	public void AddHotkey()
	{
		viewModel.AddHotkey();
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

	private void UpdateUI()
	{
		viewModel.CheckModelLayout();
		string keyValue = string.Empty;
		RegistryUnit.TryGetKeyValue(RegistryUnit.path, RegistryUnit.autoStartUpKey, out keyValue);
		if (string.IsNullOrEmpty(keyValue))
		{
			viewModel.AutolaunchEnable = true;
		}
		else if (Convert.ToBoolean(keyValue))
		{
			viewModel.AutolaunchEnable = true;
		}
		else
		{
			viewModel.AutolaunchEnable = false;
		}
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
		UpdateUI_FWUpdate();
		try
		{
			int selectedIndex = Math.Abs(viewModel.SystemSetting.Transparency.CmdValue - 5);
			((Selector)TransparencyList).SelectedIndex = selectedIndex;
			((Selector)NewTransparencyList).SelectedIndex = selectedIndex;
			((Selector)FWTransparencyList).SelectedIndex = selectedIndex;
			((Selector)GITransparencyList).SelectedIndex = selectedIndex;
		}
		catch
		{
		}
		try
		{
			((Selector)MysticLightCb).SelectedIndex = viewModel.SystemSetting.MysticLight.CmdValue;
			((Selector)RGBBrightnessCb).SelectedIndex = viewModel.ConvertBrightnessValueToIndex();
			if (this.OnUpdateSpectrumBarStatus != null)
			{
				this.OnUpdateSpectrumBarStatus(viewModel.SystemSetting.MysticLight.CmdValue);
			}
		}
		catch
		{
		}
	}

	private void RadioButton_Checked(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int num = Convert.ToInt32(((FrameworkElement)(RadioButton)sender).Tag.ToString());
		((ListBox)HotkeyListView).UnselectAll();
		switch (num)
		{
		case 1:
			((UIElement)SystemSettingBg).Visibility = (Visibility)0;
			((UIElement)HotkeyBg).Visibility = (Visibility)2;
			((UIElement)NavikeyBg).Visibility = (Visibility)2;
			((UIElement)SystemPanel).Visibility = (Visibility)0;
			((UIElement)HotkeyPanel).Visibility = (Visibility)2;
			((UIElement)FiveWaysHotkeyPanel).Visibility = (Visibility)2;
			break;
		case 2:
			((UIElement)SystemSettingBg).Visibility = (Visibility)2;
			((UIElement)HotkeyBg).Visibility = (Visibility)0;
			((UIElement)NavikeyBg).Visibility = (Visibility)2;
			((UIElement)SystemPanel).Visibility = (Visibility)2;
			((UIElement)HotkeyPanel).Visibility = (Visibility)0;
			((UIElement)FiveWaysHotkeyPanel).Visibility = (Visibility)2;
			break;
		case 3:
			((UIElement)SystemSettingBg).Visibility = (Visibility)2;
			((UIElement)HotkeyBg).Visibility = (Visibility)2;
			((UIElement)NavikeyBg).Visibility = (Visibility)0;
			((UIElement)SystemPanel).Visibility = (Visibility)2;
			((UIElement)HotkeyPanel).Visibility = (Visibility)2;
			((UIElement)FiveWaysHotkeyPanel).Visibility = (Visibility)0;
			break;
		}
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		((ToggleButton)SystemSettingRbtn).IsChecked = true;
		if (this.OnCloseSetting != null)
		{
			this.OnCloseSetting(null, null);
		}
	}

	private void Grid_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void CheckBox_Checked(object sender, RoutedEventArgs e)
	{
		viewModel.SetHotkey(((Selector)HotkeyListView).SelectedIndex);
	}

	private void InputSource_Checked(object sender, RoutedEventArgs e)
	{
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		int value = Convert.ToInt32(((FrameworkElement)((sender is Button) ? sender : null)).Tag.ToString());
		viewModel.SelectInputSource(CommandType.InputSource, value);
	}

	private void Slider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		Slider val = (Slider)((sender is Slider) ? sender : null);
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		viewModel.SendCMD(CommandType.OSDTimeOut, (int)((RangeBase)val).Value);
	}

	private void TransparencyRbtn_Checked(object sender, RoutedEventArgs e)
	{
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		int value = Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag.ToString());
		viewModel.SendCMD(CommandType.Transparency, value);
	}

	private void HotkeyListView_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		viewModel.SendCMD((CommandType)type, ((Selector)val).SelectedIndex);
	}

	private void HotkeyRestoreDefault(object sender, RoutedEventArgs e)
	{
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		viewModel.RestoreDefaultNaviKey();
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

	private void HotkeyListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		viewModel.AddHotkey();
		viewModel.SaveHotkeyList();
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

	private void AudioSource_Checked(object sender, RoutedEventArgs e)
	{
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		int value = Convert.ToInt32(((FrameworkElement)((sender is Button) ? sender : null)).Tag.ToString());
		viewModel.SendCMD(CommandType.AudioSelect, value);
	}

	private void CheckBox_Checked_1(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked == true)
		{
			viewModel.SetAutoStartUp(enabled: true);
			RegistryUnit.SetKeyValue(RegistryUnit.path, RegistryUnit.autoStartUpKey, "true");
		}
		else
		{
			viewModel.SetAutoStartUp(enabled: false);
			RegistryUnit.SetKeyValue(RegistryUnit.path, RegistryUnit.autoStartUpKey, "false");
		}
	}

	private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
	{
		RegistryUnit.SetKeyValue(RegistryUnit.path, RegistryUnit.remoteKey, "false");
		RemoteUnit.Stop();
	}

	private void NaviUpCbx_DropDownClosed(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		if (viewModel.naviup != ((Selector)val).SelectedIndex)
		{
			if (this.OnSendingCommand != null)
			{
				this.OnSendingCommand(null, null);
			}
			viewModel.naviup = ((Selector)val).SelectedIndex;
			viewModel.SendCMD((CommandType)type, ((Selector)val).SelectedIndex);
		}
	}

	private void NaviLeftCbx_DropDownClosed(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		if (viewModel.navileft != ((Selector)val).SelectedIndex)
		{
			if (this.OnSendingCommand != null)
			{
				this.OnSendingCommand(null, null);
			}
			viewModel.navileft = ((Selector)val).SelectedIndex;
			viewModel.SendCMD((CommandType)type, ((Selector)val).SelectedIndex);
		}
	}

	private void NaviDownCbx_DropDownClosed(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		if (viewModel.navidown != ((Selector)val).SelectedIndex)
		{
			if (this.OnSendingCommand != null)
			{
				this.OnSendingCommand(null, null);
			}
			viewModel.navidown = ((Selector)val).SelectedIndex;
			viewModel.SendCMD((CommandType)type, ((Selector)val).SelectedIndex);
		}
	}

	private void NaviRightCbx_DropDownClosed(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		if (viewModel.naviright != ((Selector)val).SelectedIndex)
		{
			if (this.OnSendingCommand != null)
			{
				this.OnSendingCommand(null, null);
			}
			viewModel.naviright = ((Selector)val).SelectedIndex;
			viewModel.SendCMD((CommandType)type, ((Selector)val).SelectedIndex);
		}
	}

	private void NaviUpCbx_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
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

	private void ECOFriendlyCb_Checked(object sender, RoutedEventArgs e)
	{
		viewModel.SendECOFriendlyCMD(1);
	}

	private void ECOFriendlyCb_Unchecked(object sender, RoutedEventArgs e)
	{
		viewModel.SendECOFriendlyCMD(0);
	}

	private void ECOFriendlyCb_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is CheckBox) ? sender : null);
		int enabled = 0;
		if (((ToggleButton)obj).IsChecked == true)
		{
			enabled = 1;
		}
		viewModel.SendECOFriendlyCMD(enabled);
	}

	public void SetECOFriendlyOFF()
	{
		viewModel.SystemSetting.ECOFriendly.CmdValue = 0;
		viewModel.SendECOFriendlyCMD(0);
	}

	public void SetProfileInterface(IProfileCMDSending instance)
	{
		viewModel.SetProfileInterface(instance);
	}

	private void PowerBtn_Click(object sender, RoutedEventArgs e)
	{
		int value = Convert.ToInt32(((FrameworkElement)((sender is Button) ? sender : null)).Tag);
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		viewModel.SendCMD(CommandType.DeepSleep, value);
	}

	private void InfoOnScrnBtn_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is CheckBox) ? sender : null);
		int value = 0;
		if (((ToggleButton)obj).IsChecked == true)
		{
			value = 1;
		}
		if (viewModel.GetCurModel() != MonitorFactory.ModelType.MAG401QR && this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		viewModel.SendCMD(CommandType.Information, value);
	}

	private void QCBtn_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is CheckBox) ? sender : null);
		int value = 0;
		if (((ToggleButton)obj).IsChecked == true)
		{
			value = 1;
		}
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		viewModel.SendCMD(CommandType.QuickCharger, value);
	}

	private void AudioVolume_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		Slider val = (Slider)((sender is Slider) ? sender : null);
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		viewModel.SendCMD(CommandType.AudioVolume, (int)((RangeBase)val).Value);
	}

	private void AutoscanBtn_Click(object sender, RoutedEventArgs e)
	{
		CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		if (((ToggleButton)val).IsChecked == true)
		{
			viewModel.SendCMD(CommandType.AutoScan, 1);
		}
		else if (((ToggleButton)val).IsChecked == false)
		{
			viewModel.SendCMD(CommandType.AutoScan, 0);
		}
	}

	private void UpdateUI_MCUUpdate()
	{
	}

	private void UpdateUI_JoystickUpdate()
	{
	}

	private void UpdateUI_FWUpdate()
	{
		if (viewModel.IsFWUpdateSupport())
		{
			((UIElement)TransparencyPanel).Visibility = (Visibility)2;
			((UIElement)FWUpdateAndTransPanel).Visibility = (Visibility)0;
			((UIElement)GIFirmwareUpdate).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)TransparencyPanel).Visibility = (Visibility)0;
			((UIElement)FWUpdateAndTransPanel).Visibility = (Visibility)2;
			((UIElement)GIFirmwareUpdate).Visibility = (Visibility)2;
		}
	}

	private void Button_Click_1(object sender, RoutedEventArgs e)
	{
		if (this.OnFWUpdateOpen != null)
		{
			this.OnFWUpdateOpen();
		}
	}

	private void HDMICEC_Click(object sender, RoutedEventArgs e)
	{
		CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		if (((ToggleButton)val).IsChecked == true)
		{
			viewModel.SendCMD(CommandType.HDMICEC, 1);
		}
		else if (((ToggleButton)val).IsChecked == false)
		{
			viewModel.SendCMD(CommandType.HDMICEC, 0);
		}
	}

	private void ECOMode_Click(object sender, RoutedEventArgs e)
	{
		CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		if (((ToggleButton)val).IsChecked == true)
		{
			viewModel.SendCMD(CommandType.Transparency, 1);
		}
		else if (((ToggleButton)val).IsChecked == false)
		{
			viewModel.SendCMD(CommandType.Transparency, 0);
		}
	}

	private void MCUUpdateBtn_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnMCUUpdateOpen != null)
		{
			this.OnMCUUpdateOpen();
		}
	}

	private void JoystickFWUpdateBtn_Click(object sender, RoutedEventArgs e)
	{
		if (this.OnJoystickFWUpdateOpen != null)
		{
			this.OnJoystickFWUpdateOpen();
		}
	}

	private void RGBBrightnessCb_DropDownClosed(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		if (viewModel.ConvertBrightnessValueToIndex() != ((Selector)val).SelectedIndex)
		{
			if (this.OnSendingCommand != null)
			{
				this.OnSendingCommand(null, null);
			}
			viewModel.SendRGBBrightnessCMD(((Selector)val).SelectedIndex);
		}
	}

	private void MysticLightCb_DropDownClosed(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)val).Tag.ToString());
		if (viewModel.SystemSetting.MysticLight.CmdValue != ((Selector)val).SelectedIndex)
		{
			if (this.OnSendingCommand != null)
			{
				this.OnSendingCommand(null, null);
			}
			viewModel.SystemSetting.MysticLight.CmdValue = ((Selector)val).SelectedIndex;
			viewModel.SendCMD((CommandType)type, ((Selector)val).SelectedIndex);
			if (this.OnUpdateSpectrumBarStatus != null)
			{
				this.OnUpdateSpectrumBarStatus(viewModel.SystemSetting.MysticLight.CmdValue);
			}
		}
	}

	private void NaviUpCbx_PreviewKeyDown(object sender, KeyEventArgs e)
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

	private void PowerLED_Click(object sender, RoutedEventArgs e)
	{
		CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		if (((ToggleButton)val).IsChecked == true)
		{
			viewModel.SendCMD(CommandType.PowerLED, 1);
		}
		else if (((ToggleButton)val).IsChecked == false)
		{
			viewModel.SendCMD(CommandType.PowerLED, 0);
		}
	}

	private void CheckBox_Click(object sender, RoutedEventArgs e)
	{
		CheckBox val = (CheckBox)((sender is CheckBox) ? sender : null);
		if (this.OnSendingCommand != null)
		{
			this.OnSendingCommand(null, null);
		}
		if (((ToggleButton)val).IsChecked == true)
		{
			viewModel.SendCMD(CommandType.ECOFriendly, 1);
		}
		else if (((ToggleButton)val).IsChecked == false)
		{
			viewModel.SendCMD(CommandType.ECOFriendly, 0);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/settingpage/control/settingcontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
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
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected O, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected O, but got Unknown
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected O, but got Unknown
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Expected O, but got Unknown
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Expected O, but got Unknown
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Expected O, but got Unknown
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Expected O, but got Unknown
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected O, but got Unknown
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Expected O, but got Unknown
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Expected O, but got Unknown
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected O, but got Unknown
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Expected O, but got Unknown
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Expected O, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Expected O, but got Unknown
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Expected O, but got Unknown
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Expected O, but got Unknown
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Expected O, but got Unknown
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Expected O, but got Unknown
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Expected O, but got Unknown
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Expected O, but got Unknown
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Expected O, but got Unknown
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Expected O, but got Unknown
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Expected O, but got Unknown
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Expected O, but got Unknown
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Expected O, but got Unknown
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Expected O, but got Unknown
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Expected O, but got Unknown
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Expected O, but got Unknown
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Expected O, but got Unknown
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Expected O, but got Unknown
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Expected O, but got Unknown
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Expected O, but got Unknown
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Expected O, but got Unknown
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Expected O, but got Unknown
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Expected O, but got Unknown
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Expected O, but got Unknown
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Expected O, but got Unknown
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Expected O, but got Unknown
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Expected O, but got Unknown
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Expected O, but got Unknown
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Expected O, but got Unknown
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Expected O, but got Unknown
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Expected O, but got Unknown
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Expected O, but got Unknown
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Expected O, but got Unknown
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Expected O, but got Unknown
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Expected O, but got Unknown
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Expected O, but got Unknown
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Expected O, but got Unknown
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Expected O, but got Unknown
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Expected O, but got Unknown
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Expected O, but got Unknown
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Expected O, but got Unknown
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Expected O, but got Unknown
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Expected O, but got Unknown
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Expected O, but got Unknown
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Expected O, but got Unknown
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Expected O, but got Unknown
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Expected O, but got Unknown
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Expected O, but got Unknown
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Expected O, but got Unknown
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Expected O, but got Unknown
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Expected O, but got Unknown
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Expected O, but got Unknown
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_070d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Expected O, but got Unknown
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Expected O, but got Unknown
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Expected O, but got Unknown
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Expected O, but got Unknown
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Expected O, but got Unknown
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Expected O, but got Unknown
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Expected O, but got Unknown
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d3: Expected O, but got Unknown
		//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Expected O, but got Unknown
		//IL_07ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Expected O, but got Unknown
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Expected O, but got Unknown
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Expected O, but got Unknown
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_082a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Expected O, but got Unknown
		//IL_0836: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Expected O, but got Unknown
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0864: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			MainBg = (Grid)target;
			break;
		case 2:
			SystemSettingBg = (Border)target;
			break;
		case 3:
			HotkeyBg = (Border)target;
			break;
		case 4:
			NavikeyBg = (Border)target;
			break;
		case 5:
			FiveWaysHotkeyPanel = (Grid)target;
			break;
		case 6:
			NavikeyMarginPanel = (Grid)target;
			break;
		case 7:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(HotkeyRestoreDefault);
			break;
		case 8:
			NaviUpCbx = (ComboBox)target;
			NaviUpCbx.DropDownClosed += NaviUpCbx_DropDownClosed;
			((UIElement)NaviUpCbx).PreviewMouseWheel += new MouseWheelEventHandler(NaviUpCbx_PreviewMouseWheel);
			((UIElement)NaviUpCbx).PreviewKeyDown += new KeyEventHandler(NaviUpCbx_PreviewKeyDown);
			break;
		case 9:
			NaviLeftCbx = (ComboBox)target;
			NaviLeftCbx.DropDownClosed += NaviLeftCbx_DropDownClosed;
			((UIElement)NaviLeftCbx).PreviewMouseWheel += new MouseWheelEventHandler(NaviUpCbx_PreviewMouseWheel);
			((UIElement)NaviLeftCbx).PreviewKeyDown += new KeyEventHandler(NaviUpCbx_PreviewKeyDown);
			break;
		case 10:
			NaviDownCbx = (ComboBox)target;
			NaviDownCbx.DropDownClosed += NaviDownCbx_DropDownClosed;
			((UIElement)NaviDownCbx).PreviewMouseWheel += new MouseWheelEventHandler(NaviUpCbx_PreviewMouseWheel);
			((UIElement)NaviDownCbx).PreviewKeyDown += new KeyEventHandler(NaviUpCbx_PreviewKeyDown);
			break;
		case 11:
			NaviRightCbx = (ComboBox)target;
			NaviRightCbx.DropDownClosed += NaviRightCbx_DropDownClosed;
			((UIElement)NaviRightCbx).PreviewMouseWheel += new MouseWheelEventHandler(NaviUpCbx_PreviewMouseWheel);
			((UIElement)NaviRightCbx).PreviewKeyDown += new KeyEventHandler(NaviUpCbx_PreviewKeyDown);
			break;
		case 12:
			HotkeyPanel = (Grid)target;
			((UIElement)HotkeyPanel).MouseDown += new MouseButtonEventHandler(HotkeyPanel_MouseDown);
			break;
		case 13:
			HotkeyMarginPanel = (Grid)target;
			break;
		case 14:
			HotkeyCb = (CheckBox)target;
			((ToggleButton)HotkeyCb).Checked += new RoutedEventHandler(HotkeyCb_Checked);
			((ToggleButton)HotkeyCb).Unchecked += new RoutedEventHandler(HotkeyCb_Unchecked);
			break;
		case 15:
			HotkeyListView = (ListView)target;
			((UIElement)HotkeyListView).PreviewKeyDown += new KeyEventHandler(HotkeyListView_PreviewKeyDown);
			((UIElement)HotkeyListView).KeyDown += new KeyEventHandler(HotkeyListView_KeyDown);
			((Selector)HotkeyListView).SelectionChanged += new SelectionChangedEventHandler(HotkeyListView_SelectionChanged);
			break;
		case 20:
			SystemPanel = (Grid)target;
			break;
		case 21:
			SettingMarginPanel = (Grid)target;
			break;
		case 22:
			LanguageCb = (ComboBox)target;
			break;
		case 23:
			InputSourceList = (ListView)target;
			break;
		case 25:
			AudioSourceList = (ListView)target;
			break;
		case 27:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			break;
		case 28:
			TransparencyList = (ListView)target;
			break;
		case 30:
			RemoteEnabledCb = (CheckBox)target;
			((ButtonBase)RemoteEnabledCb).Click += new RoutedEventHandler(CheckBox_Checked_1);
			break;
		case 31:
			ECOFriendlyCb = (CheckBox)target;
			((ButtonBase)ECOFriendlyCb).Click += new RoutedEventHandler(ECOFriendlyCb_Click);
			break;
		case 32:
			AutoscanBtn = (CheckBox)target;
			((ButtonBase)AutoscanBtn).Click += new RoutedEventHandler(AutoscanBtn_Click);
			break;
		case 34:
			AudtioSourcePanel_powerbtn = (Grid)target;
			break;
		case 36:
			PowerBtnPanel = (Grid)target;
			break;
		case 38:
			OSDTimeoutAndHDMICECPanel = (Grid)target;
			break;
		case 39:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			break;
		case 40:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(CheckBox_Checked_1);
			break;
		case 41:
			InfoOnScrnBtn = (CheckBox)target;
			((ButtonBase)InfoOnScrnBtn).Click += new RoutedEventHandler(InfoOnScrnBtn_Click);
			break;
		case 42:
			QCBtn = (CheckBox)target;
			((ButtonBase)QCBtn).Click += new RoutedEventHandler(QCBtn_Click);
			break;
		case 43:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(ECOFriendlyCb_Click);
			break;
		case 44:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(HDMICEC_Click);
			break;
		case 45:
			OSDTimeoutPanel = (Grid)target;
			break;
		case 46:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			break;
		case 47:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			break;
		case 48:
			AudioVolume = (Slider)target;
			((UIElement)AudioVolume).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(AudioVolume_PreviewMouseLeftButtonUp);
			break;
		case 49:
			TransparencyPanel = (Grid)target;
			break;
		case 50:
			NewTransparencyList = (ListView)target;
			break;
		case 52:
			FWUpdateAndTransPanel = (Grid)target;
			break;
		case 53:
			FWTransparencyList = (ListView)target;
			break;
		case 55:
			FWUpdateBtn = (Button)target;
			((ButtonBase)FWUpdateBtn).Click += new RoutedEventHandler(Button_Click_1);
			break;
		case 57:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(AutoscanBtn_Click);
			break;
		case 58:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(CheckBox_Checked_1);
			break;
		case 59:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(InfoOnScrnBtn_Click);
			break;
		case 60:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(QCBtn_Click);
			break;
		case 61:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(HDMICEC_Click);
			break;
		case 62:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(PowerLED_Click);
			break;
		case 63:
			((ButtonBase)(CheckBox)target).Click += new RoutedEventHandler(CheckBox_Click);
			break;
		case 65:
			GIFirmwareUpdate = (StackPanel)target;
			break;
		case 66:
			ScalerUpdateBtn = (Button)target;
			((ButtonBase)ScalerUpdateBtn).Click += new RoutedEventHandler(Button_Click_1);
			break;
		case 67:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(MCUUpdateBtn_Click);
			break;
		case 68:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(JoystickFWUpdateBtn_Click);
			break;
		case 70:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(AudioVolume_PreviewMouseLeftButtonUp);
			break;
		case 71:
			MysticLightCb = (ComboBox)target;
			MysticLightCb.DropDownClosed += MysticLightCb_DropDownClosed;
			((UIElement)MysticLightCb).PreviewMouseWheel += new MouseWheelEventHandler(NaviUpCbx_PreviewMouseWheel);
			((UIElement)MysticLightCb).PreviewKeyDown += new KeyEventHandler(NaviUpCbx_PreviewKeyDown);
			break;
		case 72:
			RGBBrightnessCb = (ComboBox)target;
			RGBBrightnessCb.DropDownClosed += RGBBrightnessCb_DropDownClosed;
			((UIElement)RGBBrightnessCb).PreviewMouseWheel += new MouseWheelEventHandler(NaviUpCbx_PreviewMouseWheel);
			((UIElement)RGBBrightnessCb).PreviewKeyDown += new KeyEventHandler(NaviUpCbx_PreviewKeyDown);
			break;
		case 73:
			((UIElement)(Slider)target).PreviewMouseLeftButtonUp += new MouseButtonEventHandler(Slider_PreviewMouseLeftButtonUp);
			break;
		case 74:
			GITransparencyList = (ListView)target;
			break;
		case 76:
			SystemSettingRbtn = (RadioButton)target;
			((ToggleButton)SystemSettingRbtn).Checked += new RoutedEventHandler(RadioButton_Checked);
			break;
		case 77:
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(RadioButton_Checked);
			break;
		case 78:
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(RadioButton_Checked);
			break;
		case 79:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Button_Click);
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
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected O, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected O, but got Unknown
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected O, but got Unknown
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected O, but got Unknown
		switch (connectionId)
		{
		case 16:
			((ToggleButton)(CheckBox)target).Checked += new RoutedEventHandler(CheckBox_Checked);
			((ToggleButton)(CheckBox)target).Unchecked += new RoutedEventHandler(CheckBox_Checked);
			break;
		case 17:
			((ToggleButton)(CheckBox)target).Checked += new RoutedEventHandler(CheckBox_Checked);
			((ToggleButton)(CheckBox)target).Unchecked += new RoutedEventHandler(CheckBox_Checked);
			break;
		case 18:
			((ToggleButton)(CheckBox)target).Checked += new RoutedEventHandler(CheckBox_Checked);
			((ToggleButton)(CheckBox)target).Unchecked += new RoutedEventHandler(CheckBox_Checked);
			break;
		case 19:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(HotkeyRestore_Click);
			break;
		case 24:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(InputSource_Checked);
			break;
		case 26:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(AudioSource_Checked);
			break;
		case 29:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(TransparencyRbtn_Checked);
			break;
		case 33:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(InputSource_Checked);
			break;
		case 35:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(AudioSource_Checked);
			break;
		case 37:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(PowerBtn_Click);
			break;
		case 51:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(TransparencyRbtn_Checked);
			break;
		case 54:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(TransparencyRbtn_Checked);
			break;
		case 56:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(InputSource_Checked);
			break;
		case 64:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(PowerBtn_Click);
			break;
		case 69:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(AudioSource_Checked);
			break;
		case 75:
			((ButtonBase)(RadioButton)target).Click += new RoutedEventHandler(TransparencyRbtn_Checked);
			break;
		}
	}
}
