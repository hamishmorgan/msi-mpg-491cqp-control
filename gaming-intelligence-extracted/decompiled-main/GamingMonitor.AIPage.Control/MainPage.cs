using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Navigation;

namespace GamingMonitor.AIPage.Control;

public class MainPage : UserControl, IComponentConnector, IStyleConnector
{
	public delegate void dlg_OnClosing();

	public dlg_OnClosing OnClosing;

	private ViewModel viewModel;

	internal Grid FaceRecognizationPanel;

	internal CheckBox FaceRecLoginCb;

	internal Button UserDetectBtn;

	internal ListView FaceProfileList;

	internal Grid CreateFaceFilePanel;

	internal Button CreateFaceFileBackBtn;

	internal Button EditFaceFileBackBtn;

	internal Image WebCamImage;

	internal Button FaceRecShotBtn;

	internal Button FaceRecEditBtn;

	internal TextBox faceRecUserName;

	internal Grid EditImage;

	internal Image SavedImage;

	internal Button DeleteImageBtn;

	internal ListView UserCorrespondProfileList;

	internal StackPanel EditAlarmPanel;

	internal Button SaveBtn;

	internal Grid SmartRGBPanel;

	internal Grid SmartRGBTemperatureIntro;

	internal Grid SmartRGBWeatherIntro;

	internal Border TemperatureIntroImg;

	internal Border WeatherIntroImg;

	internal Button LocationBtn;

	internal CheckBox SmartRGBEnableBtn;

	internal RadioButton WeatherBtn;

	internal RadioButton TemperatureBtn;

	internal Button CloseBtn;

	private bool _contentLoaded;

	public MainPage()
	{
		InitializeComponent();
		Init();
	}

	private void Init()
	{
		viewModel = new ViewModel();
		((FrameworkElement)this).DataContext = viewModel;
		viewModel.UpdateProfileList();
	}

	public void SwitchPage(int idx)
	{
		switch (idx)
		{
		case 0:
			((UIElement)FaceRecognizationPanel).Visibility = (Visibility)0;
			viewModel.CheckFaceInitStatus();
			((UIElement)SmartRGBPanel).Visibility = (Visibility)2;
			viewModel.UpdateProfileList();
			break;
		case 1:
			((UIElement)FaceRecognizationPanel).Visibility = (Visibility)2;
			((UIElement)SmartRGBPanel).Visibility = (Visibility)2;
			break;
		case 2:
			((UIElement)FaceRecognizationPanel).Visibility = (Visibility)2;
			((UIElement)SmartRGBPanel).Visibility = (Visibility)0;
			break;
		}
	}

	private void OneKeyCb_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private void OneKeySubCb_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		viewModel.OnChangeOneKeyFunValue(((Selector)val).SelectedIndex);
	}

	private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
	}

	private void FaceRecStartBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.StartFaceRecognization();
	}

	private void FaceRecStopBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)CreateFaceFilePanel).Visibility = (Visibility)2;
		viewModel.StopFaceRecognization();
	}

	private void FaceRecShotBtn_Click(object sender, RoutedEventArgs e)
	{
		Button val = (Button)((sender is Button) ? sender : null);
		viewModel.ShotFaceImage(Convert.ToInt32(((FrameworkElement)val).Tag));
		viewModel.FaceResultText = string.Empty;
	}

	private void FaceRecProfileList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private void CreateUserBtn_Click(object sender, RoutedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		((Selector)UserCorrespondProfileList).SelectionChanged -= new SelectionChangedEventHandler(UserCorrespondProfileList_SelectionChanged);
		try
		{
			viewModel.ShowFaceRecPanel(((CollectionView)((ItemsControl)FaceProfileList).Items).Count);
			viewModel.SelectedProfile = string.Empty;
			viewModel.SelectedUserName = string.Empty;
			viewModel.SetBackStopRecEnable(enable: false);
			viewModel.StartFaceRecognization();
			viewModel.SetCloseEnable(enable: false);
			viewModel.SetUserNameAlarmEnable(enable: true);
			viewModel.SetProfileNameAlarmEnable(enable: true);
			viewModel.SetWebcamAlarmEnable(enable: false);
			((ListBox)UserCorrespondProfileList).UnselectAll();
		}
		catch
		{
		}
		((Selector)UserCorrespondProfileList).SelectionChanged += new SelectionChangedEventHandler(UserCorrespondProfileList_SelectionChanged);
	}

	private void UserFaceProfileCob_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private void FaceRecLoginCb_Checked(object sender, RoutedEventArgs e)
	{
		viewModel.OnSetLoginFaceRecEnable(enabled: true);
		if (!viewModel.CheckExistProfile())
		{
			viewModel.ShowFaceRecPanel(((CollectionView)((ItemsControl)FaceProfileList).Items).Count);
			viewModel.SelectedProfile = string.Empty;
			viewModel.SelectedUserName = string.Empty;
			viewModel.SetBackStopRecEnable(enable: false);
			viewModel.StartFaceRecognization();
			viewModel.SetCloseEnable(enable: false);
		}
	}

	private void FaceRecLoginCb_Unchecked(object sender, RoutedEventArgs e)
	{
		viewModel.OnSetLoginFaceRecEnable(enabled: false);
	}

	private void CloseBtn_Click(object sender, RoutedEventArgs e)
	{
		if (OnClosing != null)
		{
			OnClosing();
		}
	}

	private void DetectUserBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.UserFaceRecognization();
	}

	private void SmartRGBEnableBtn_Checked(object sender, RoutedEventArgs e)
	{
		viewModel.OnEnableSmartRGB(enabled: true);
	}

	private void SmartRGBEnableBtn_Unchecked(object sender, RoutedEventArgs e)
	{
	}

	private void WeatherBtn_Checked(object sender, RoutedEventArgs e)
	{
		((UIElement)SmartRGBWeatherIntro).Visibility = (Visibility)0;
		((UIElement)SmartRGBTemperatureIntro).Visibility = (Visibility)2;
		((UIElement)WeatherIntroImg).Visibility = (Visibility)0;
		((UIElement)TemperatureIntroImg).Visibility = (Visibility)2;
	}

	private void TemperatureBtn_Checked(object sender, RoutedEventArgs e)
	{
		((UIElement)SmartRGBWeatherIntro).Visibility = (Visibility)2;
		((UIElement)SmartRGBTemperatureIntro).Visibility = (Visibility)0;
		((UIElement)WeatherIntroImg).Visibility = (Visibility)2;
		((UIElement)TemperatureIntroImg).Visibility = (Visibility)0;
	}

	private void SmartRGBEnableBtn_Click(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked == true)
		{
			viewModel.OnEnableSmartRGB(enabled: true);
		}
		else
		{
			viewModel.OnEnableSmartRGB(enabled: false);
		}
	}

	private void LocationBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.OnShowLocationPage();
	}

	private void SaveBtn_Click(object sender, RoutedEventArgs e)
	{
		Button val = (Button)((sender is Button) ? sender : null);
		string profileName = string.Empty;
		if (viewModel.CheckUserNameExisted(faceRecUserName.Text, Convert.ToInt32(((FrameworkElement)val).Tag)))
		{
			viewModel.SetDuplicateUserNameAlarmEnable(enable: true);
			return;
		}
		if (((Selector)UserCorrespondProfileList).SelectedItem != null)
		{
			profileName = ((Selector)UserCorrespondProfileList).SelectedItem.ToString();
		}
		viewModel.ChangeFaceRecInfo(faceRecUserName.Text, profileName, Convert.ToInt32(((FrameworkElement)val).Tag));
		viewModel.HideFaceRecPanel();
		viewModel.SetCloseEnable(enable: true);
		viewModel.SetDuplicateUserNameAlarmEnable(enable: false);
	}

	private void DeleteImageBtn_Click(object sender, RoutedEventArgs e)
	{
		((UIElement)EditImage).Visibility = (Visibility)2;
	}

	private void UserImage_MouseEnter(object sender, MouseEventArgs e)
	{
		Image val = (Image)((sender is Image) ? sender : null);
		viewModel.ChangeEditFileStatus(status: true, Convert.ToInt32(((FrameworkElement)val).Tag));
	}

	private void EditPanel_MouseLeave(object sender, MouseEventArgs e)
	{
		Grid val = (Grid)((sender is Grid) ? sender : null);
		viewModel.ChangeEditFileStatus(status: false, Convert.ToInt32(((FrameworkElement)val).Tag));
	}

	private void EditBtn_Click(object sender, RoutedEventArgs e)
	{
		Button val = (Button)((sender is Button) ? sender : null);
		((UIElement)EditFaceFileBackBtn).Visibility = (Visibility)0;
		viewModel.ShowEditFaceRecPanel(Convert.ToInt32(((FrameworkElement)val).Tag));
		viewModel.SetFaceSaveBtnEnable(enable: false);
		viewModel.SetFaceAlarmEnable(enable: false);
		viewModel.SetUserNameAlarmEnable(enable: false);
		viewModel.SetProfileNameAlarmEnable(enable: false);
		viewModel.SetWebcamAlarmEnable(enable: false);
		viewModel.SetCloseEnable(enable: false);
	}

	private void DeleteBtn_Click(object sender, RoutedEventArgs e)
	{
		Button val = (Button)((sender is Button) ? sender : null);
		viewModel.OnDeleteFace(Convert.ToInt32(((FrameworkElement)val).Tag));
	}

	private void CreateFaceFileBackBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.OnClearTempFile();
		viewModel.HideFaceRecPanel();
		viewModel.SetBackStopRecEnable(enable: true);
		viewModel.StopFaceRecognization();
		viewModel.SetCloseEnable(enable: true);
		viewModel.FaceResultText = string.Empty;
	}

	private void FaceRecUserName_TextChanged(object sender, TextChangedEventArgs e)
	{
		TextBox val = (TextBox)((sender is TextBox) ? sender : null);
		if (viewModel.EditFaceImageBtnEnable && !string.IsNullOrEmpty(viewModel.SelectedProfile) && !string.IsNullOrEmpty(val.Text))
		{
			viewModel.SetFaceSaveBtnEnable(enable: true);
			viewModel.SetFaceAlarmEnable(enable: false);
		}
		else
		{
			viewModel.SetFaceSaveBtnEnable(enable: false);
			viewModel.SetFaceAlarmEnable(enable: true);
		}
		if (!string.IsNullOrEmpty(val.Text))
		{
			viewModel.SetUserNameAlarmEnable(enable: false);
		}
		else
		{
			viewModel.SetUserNameAlarmEnable(enable: true);
		}
	}

	private void EditFaceFileBackBtn_Click(object sender, RoutedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		((Selector)UserCorrespondProfileList).SelectionChanged -= new SelectionChangedEventHandler(UserCorrespondProfileList_SelectionChanged);
		try
		{
			viewModel.OnClearTempFile();
			viewModel.HideFaceRecPanel();
			viewModel.SetBackStopRecEnable(enable: true);
			viewModel.StopFaceRecognization();
			((UIElement)EditFaceFileBackBtn).Visibility = (Visibility)2;
			viewModel.SetCloseEnable(enable: true);
			viewModel.FaceResultText = string.Empty;
			((ListBox)UserCorrespondProfileList).UnselectAll();
		}
		catch
		{
		}
		((Selector)UserCorrespondProfileList).SelectionChanged += new SelectionChangedEventHandler(UserCorrespondProfileList_SelectionChanged);
	}

	private void FaceRecEditBtn_Click(object sender, RoutedEventArgs e)
	{
		Button val = (Button)((sender is Button) ? sender : null);
		viewModel.ShowFaceRecPanel(Convert.ToInt32(((FrameworkElement)val).Tag));
		viewModel.SetBackStopRecEnable(enable: false);
		viewModel.StartFaceRecognization();
		viewModel.SetFaceSaveBtnEnable(enable: false);
		viewModel.SetFaceAlarmEnable(enable: true);
		viewModel.SetCloseEnable(enable: false);
		viewModel.FaceResultText = string.Empty;
	}

	private void UserCorrespondProfileList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (viewModel.EditFaceImageBtnEnable && !string.IsNullOrEmpty(viewModel.SelectedProfile) && !string.IsNullOrEmpty(viewModel.SelectedUserName))
		{
			viewModel.SetFaceSaveBtnEnable(enable: true);
			viewModel.SetFaceAlarmEnable(enable: false);
		}
		else
		{
			viewModel.SetFaceSaveBtnEnable(enable: false);
			viewModel.SetFaceAlarmEnable(enable: true);
		}
		if (!string.IsNullOrEmpty(viewModel.SelectedProfile))
		{
			viewModel.SetProfileNameAlarmEnable(enable: false);
		}
		else
		{
			viewModel.SetProfileNameAlarmEnable(enable: true);
		}
	}

	private void FaceRecLoginCb_Click(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)((sender is CheckBox) ? sender : null)).IsChecked == true)
		{
			viewModel.OnSetLoginFaceRecEnable(enabled: true);
			if (!viewModel.CheckExistProfile())
			{
				viewModel.ShowFaceRecPanel(((CollectionView)((ItemsControl)FaceProfileList).Items).Count);
				viewModel.SelectedProfile = string.Empty;
				viewModel.SelectedUserName = string.Empty;
				viewModel.SetBackStopRecEnable(enable: false);
				viewModel.StartFaceRecognization();
				viewModel.SetCloseEnable(enable: false);
			}
		}
		else
		{
			viewModel.OnSetLoginFaceRecEnable(enabled: false);
		}
	}

	private void TemperatureBtn_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is RadioButton) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag);
		if (((ToggleButton)obj).IsChecked == true)
		{
			viewModel.ChangeSmartRGBType(type);
		}
	}

	private void WeatherBtn_Click(object sender, RoutedEventArgs e)
	{
		object obj = ((sender is RadioButton) ? sender : null);
		int type = Convert.ToInt32(((FrameworkElement)obj).Tag);
		if (((ToggleButton)obj).IsChecked == true)
		{
			viewModel.ChangeSmartRGBType(type);
		}
	}

	private void UserDetectBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.OnUserDetect();
	}

	private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
	{
		try
		{
			Process.Start(new ProcessStartInfo("https://www.msi.com//Monitors//"));
		}
		catch
		{
			Process.Start("IExplore.exe", "https://www.msi.com//Monitors//");
		}
	}

	private void FaceProfileItem_Checked(object sender, RoutedEventArgs e)
	{
		RadioButton val = (RadioButton)((sender is RadioButton) ? sender : null);
		if (val != null)
		{
			viewModel.SelectedProfile = ((ContentControl)val).Content.ToString();
		}
		if (viewModel.EditFaceImageBtnEnable && !string.IsNullOrEmpty(viewModel.SelectedProfile) && !string.IsNullOrEmpty(viewModel.SelectedUserName))
		{
			viewModel.SetFaceSaveBtnEnable(enable: true);
			viewModel.SetFaceAlarmEnable(enable: false);
		}
		else
		{
			viewModel.SetFaceSaveBtnEnable(enable: false);
			viewModel.SetFaceAlarmEnable(enable: true);
		}
		if (!string.IsNullOrEmpty(viewModel.SelectedProfile))
		{
			viewModel.SetProfileNameAlarmEnable(enable: false);
		}
		else
		{
			viewModel.SetProfileNameAlarmEnable(enable: true);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/aipage/control/mainpage.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected O, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected O, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected O, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected O, but got Unknown
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected O, but got Unknown
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected O, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected O, but got Unknown
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Expected O, but got Unknown
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected O, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Expected O, but got Unknown
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected O, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected O, but got Unknown
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Expected O, but got Unknown
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Expected O, but got Unknown
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Expected O, but got Unknown
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected O, but got Unknown
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Expected O, but got Unknown
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Expected O, but got Unknown
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected O, but got Unknown
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected O, but got Unknown
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Expected O, but got Unknown
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Expected O, but got Unknown
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected O, but got Unknown
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Expected O, but got Unknown
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Expected O, but got Unknown
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Expected O, but got Unknown
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			FaceRecognizationPanel = (Grid)target;
			break;
		case 2:
			((Hyperlink)target).RequestNavigate += new RequestNavigateEventHandler(Hyperlink_RequestNavigate);
			break;
		case 3:
			FaceRecLoginCb = (CheckBox)target;
			((ButtonBase)FaceRecLoginCb).Click += new RoutedEventHandler(FaceRecLoginCb_Click);
			break;
		case 4:
			UserDetectBtn = (Button)target;
			((ButtonBase)UserDetectBtn).Click += new RoutedEventHandler(UserDetectBtn_Click);
			break;
		case 5:
			FaceProfileList = (ListView)target;
			break;
		case 11:
			CreateFaceFilePanel = (Grid)target;
			break;
		case 12:
			CreateFaceFileBackBtn = (Button)target;
			((ButtonBase)CreateFaceFileBackBtn).Click += new RoutedEventHandler(CreateFaceFileBackBtn_Click);
			break;
		case 13:
			EditFaceFileBackBtn = (Button)target;
			((ButtonBase)EditFaceFileBackBtn).Click += new RoutedEventHandler(EditFaceFileBackBtn_Click);
			break;
		case 14:
			WebCamImage = (Image)target;
			break;
		case 15:
			FaceRecShotBtn = (Button)target;
			((ButtonBase)FaceRecShotBtn).Click += new RoutedEventHandler(FaceRecShotBtn_Click);
			break;
		case 16:
			FaceRecEditBtn = (Button)target;
			((ButtonBase)FaceRecEditBtn).Click += new RoutedEventHandler(FaceRecEditBtn_Click);
			break;
		case 17:
			faceRecUserName = (TextBox)target;
			((TextBoxBase)faceRecUserName).TextChanged += new TextChangedEventHandler(FaceRecUserName_TextChanged);
			break;
		case 18:
			EditImage = (Grid)target;
			break;
		case 19:
			SavedImage = (Image)target;
			break;
		case 20:
			DeleteImageBtn = (Button)target;
			((ButtonBase)DeleteImageBtn).Click += new RoutedEventHandler(DeleteImageBtn_Click);
			break;
		case 21:
			UserCorrespondProfileList = (ListView)target;
			break;
		case 23:
			EditAlarmPanel = (StackPanel)target;
			break;
		case 24:
			SaveBtn = (Button)target;
			((ButtonBase)SaveBtn).Click += new RoutedEventHandler(SaveBtn_Click);
			break;
		case 25:
			SmartRGBPanel = (Grid)target;
			break;
		case 26:
			SmartRGBTemperatureIntro = (Grid)target;
			break;
		case 27:
			SmartRGBWeatherIntro = (Grid)target;
			break;
		case 28:
			TemperatureIntroImg = (Border)target;
			break;
		case 29:
			WeatherIntroImg = (Border)target;
			break;
		case 30:
			LocationBtn = (Button)target;
			((ButtonBase)LocationBtn).Click += new RoutedEventHandler(LocationBtn_Click);
			break;
		case 31:
			SmartRGBEnableBtn = (CheckBox)target;
			((ButtonBase)SmartRGBEnableBtn).Click += new RoutedEventHandler(SmartRGBEnableBtn_Click);
			break;
		case 32:
			WeatherBtn = (RadioButton)target;
			((ToggleButton)WeatherBtn).Checked += new RoutedEventHandler(WeatherBtn_Checked);
			((ButtonBase)WeatherBtn).Click += new RoutedEventHandler(WeatherBtn_Click);
			break;
		case 33:
			TemperatureBtn = (RadioButton)target;
			((ButtonBase)TemperatureBtn).Click += new RoutedEventHandler(TemperatureBtn_Click);
			((ToggleButton)TemperatureBtn).Checked += new RoutedEventHandler(TemperatureBtn_Checked);
			break;
		case 34:
			CloseBtn = (Button)target;
			((ButtonBase)CloseBtn).Click += new RoutedEventHandler(CloseBtn_Click);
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
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		switch (connectionId)
		{
		case 6:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(CreateUserBtn_Click);
			break;
		case 7:
			((UIElement)(Image)target).MouseEnter += new MouseEventHandler(UserImage_MouseEnter);
			break;
		case 8:
			((UIElement)(Grid)target).MouseLeave += new MouseEventHandler(EditPanel_MouseLeave);
			break;
		case 9:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(EditBtn_Click);
			break;
		case 10:
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(DeleteBtn_Click);
			break;
		case 22:
			((ToggleButton)(RadioButton)target).Checked += new RoutedEventHandler(FaceProfileItem_Checked);
			break;
		}
	}
}
