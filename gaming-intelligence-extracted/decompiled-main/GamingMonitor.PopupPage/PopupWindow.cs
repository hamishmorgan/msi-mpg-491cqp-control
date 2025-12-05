using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using GamingMonitor.GI;
using MonitorControlLibrary;

namespace GamingMonitor.PopupPage;

public class PopupWindow : Window, IComponentConnector
{
	private PopupViewModel viewModel;

	private string DictionaryPath = "../Resources\\Dictionary\\";

	private string DictionaryName = "RD_MainWindowDictionary";

	internal Button AcceptBtn;

	internal Button CancelBtn;

	internal TextBlock DisplaySettingText;

	private bool _contentLoaded;

	public PopupWindow()
	{
		InitializeComponent();
		Init();
	}

	private void Init()
	{
		viewModel = new PopupViewModel();
		viewModel.Init();
		viewModel.ClosePinCodeWindowEvent += viewModel_ClosePinCodeWindowEvent;
		((FrameworkElement)this).DataContext = viewModel;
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

	private void viewModel_ClosePinCodeWindowEvent(object sender, EventArgs e)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			((UIElement)this).Visibility = (Visibility)2;
		});
	}

	public void SetPinCode(string code)
	{
		viewModel.SetPopupContext(code);
	}

	private void AcceptBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.SetPinCodeStatus(accepted: true);
		((UIElement)this).Visibility = (Visibility)2;
	}

	private void CancelBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.SetPinCodeStatus(accepted: false);
		((UIElement)this).Visibility = (Visibility)2;
	}

	private void Window_MouseDown(object sender, MouseButtonEventArgs e)
	{
		((Window)this).DragMove();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/popuppage/popupwindow.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((UIElement)(PopupWindow)target).MouseDown += new MouseButtonEventHandler(Window_MouseDown);
			break;
		case 2:
			AcceptBtn = (Button)target;
			((ButtonBase)AcceptBtn).Click += new RoutedEventHandler(AcceptBtn_Click);
			break;
		case 3:
			CancelBtn = (Button)target;
			((ButtonBase)CancelBtn).Click += new RoutedEventHandler(CancelBtn_Click);
			break;
		case 4:
			DisplaySettingText = (TextBlock)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
