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

namespace GamingMonitor.Norton;

public class NortonInstaller : Window, IComponentConnector
{
	private NortonViewModel viewModel;

	internal Button CloseBtn;

	internal Button InstallBtn;

	internal Button NonInstallBtn;

	private bool _contentLoaded;

	public NortonInstaller()
	{
		InitializeComponent();
		Init();
	}

	private void Init()
	{
		viewModel = new NortonViewModel();
		viewModel.Init();
		viewModel.OnInstallStarted += ViewModel_OnInstallStarted;
		((FrameworkElement)this).DataContext = viewModel;
	}

	private void ViewModel_OnInstallStarted()
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)delegate
		{
			((Window)this).Close();
		});
	}

	private void CloseBtn_Click(object sender, RoutedEventArgs e)
	{
		((Window)this).Close();
	}

	private void InstallBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.StartNortonIsInstall();
		((Window)this).Close();
	}

	private void NonInstallBtn_Click(object sender, RoutedEventArgs e)
	{
		viewModel.NeverShowPopup();
		((Window)this).Close();
	}

	private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		try
		{
			((Window)this).DragMove();
		}
		catch
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri("/GamingIntelligence;component/norton/nortoninstaller.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			((UIElement)(NortonInstaller)target).MouseLeftButtonDown += new MouseButtonEventHandler(Window_MouseLeftButtonDown);
			break;
		case 2:
			CloseBtn = (Button)target;
			((ButtonBase)CloseBtn).Click += new RoutedEventHandler(CloseBtn_Click);
			break;
		case 3:
			InstallBtn = (Button)target;
			((ButtonBase)InstallBtn).Click += new RoutedEventHandler(InstallBtn_Click);
			break;
		case 4:
			NonInstallBtn = (Button)target;
			((ButtonBase)NonInstallBtn).Click += new RoutedEventHandler(NonInstallBtn_Click);
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
