using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using GamingMonitor.Helper;

namespace GamingMonitor.ThemeSetting;

public class ThemeSettingControl : UserControl, IComponentConnector
{
	public delegate void dlg_OneThemeChange(ThemeType type);

	internal Grid MainPanel;

	internal RadioButton GIbtn;

	internal RadioButton MAGbtn;

	internal RadioButton MPGbtn;

	internal RadioButton MEGbtn;

	private bool _contentLoaded;

	public event dlg_OneThemeChange OnThemeChange;

	public ThemeSettingControl()
	{
		InitializeComponent();
	}

	public void Init()
	{
		string keyValue = string.Empty;
		RegistryUnit.TryGetKeyValue(RegistryUnit.ThemeSettingKeyPath, "Type", out keyValue);
		switch (keyValue)
		{
		default:
			ChangeTheme(ThemeType.GI);
			((ToggleButton)GIbtn).IsChecked = true;
			break;
		case "MAG":
			ChangeTheme(ThemeType.MAG);
			((ToggleButton)MAGbtn).IsChecked = true;
			break;
		case "MPG":
			ChangeTheme(ThemeType.MPG);
			((ToggleButton)MPGbtn).IsChecked = true;
			break;
		case "MEG":
			ChangeTheme(ThemeType.MEG);
			((ToggleButton)MEGbtn).IsChecked = true;
			break;
		}
	}

	private void ChangeTheme(ThemeType type)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		string text = "pack://application:,,,/GamingIntelligence;component/ThemeSetting/Resources/Dictionary/";
		text = type switch
		{
			ThemeType.MAG => text + "CtrlThemeDictionary_MAG.xaml", 
			ThemeType.MPG => text + "CtrlThemeDictionary_MPG.xaml", 
			ThemeType.MEG => text + "CtrlThemeDictionary_MEG.xaml", 
			_ => text + "CtrlThemeDictionary_GI.xaml", 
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

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		RegistryUnit.SetKeyValue(RegistryUnit.ThemeSettingKeyPath, "Type", "GI");
		if (this.OnThemeChange != null)
		{
			this.OnThemeChange(ThemeType.GI);
		}
	}

	private void Button_Click_1(object sender, RoutedEventArgs e)
	{
		RegistryUnit.SetKeyValue(RegistryUnit.ThemeSettingKeyPath, "Type", "MPG");
		if (this.OnThemeChange != null)
		{
			this.OnThemeChange(ThemeType.MPG);
		}
	}

	private void ThemeChange_Checked(object sender, RoutedEventArgs e)
	{
		switch (Convert.ToInt32(((FrameworkElement)((sender is RadioButton) ? sender : null)).Tag.ToString()))
		{
		default:
			RegistryUnit.SetKeyValue(RegistryUnit.ThemeSettingKeyPath, "Type", "GI");
			ChangeTheme(ThemeType.GI);
			if (this.OnThemeChange != null)
			{
				this.OnThemeChange(ThemeType.GI);
			}
			break;
		case 1:
			RegistryUnit.SetKeyValue(RegistryUnit.ThemeSettingKeyPath, "Type", "MAG");
			ChangeTheme(ThemeType.MAG);
			if (this.OnThemeChange != null)
			{
				this.OnThemeChange(ThemeType.MAG);
			}
			break;
		case 2:
			RegistryUnit.SetKeyValue(RegistryUnit.ThemeSettingKeyPath, "Type", "MPG");
			ChangeTheme(ThemeType.MPG);
			if (this.OnThemeChange != null)
			{
				this.OnThemeChange(ThemeType.MPG);
			}
			break;
		case 3:
			RegistryUnit.SetKeyValue(RegistryUnit.ThemeSettingKeyPath, "Type", "MEG");
			ChangeTheme(ThemeType.MEG);
			if (this.OnThemeChange != null)
			{
				this.OnThemeChange(ThemeType.MEG);
			}
			break;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/themesetting/themesettingcontrol.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			MainPanel = (Grid)target;
			break;
		case 2:
			GIbtn = (RadioButton)target;
			((ToggleButton)GIbtn).Checked += new RoutedEventHandler(ThemeChange_Checked);
			break;
		case 3:
			MAGbtn = (RadioButton)target;
			((ToggleButton)MAGbtn).Checked += new RoutedEventHandler(ThemeChange_Checked);
			break;
		case 4:
			MPGbtn = (RadioButton)target;
			((ToggleButton)MPGbtn).Checked += new RoutedEventHandler(ThemeChange_Checked);
			break;
		case 5:
			MEGbtn = (RadioButton)target;
			((ToggleButton)MEGbtn).Checked += new RoutedEventHandler(ThemeChange_Checked);
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
