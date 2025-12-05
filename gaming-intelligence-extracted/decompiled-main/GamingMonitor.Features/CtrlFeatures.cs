using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using GamingMonitor.Features.Interface;
using MonitorControlLibrary;

namespace GamingMonitor.Features;

public class CtrlFeatures : UserControl, IComponentConnector, IStyleConnector
{
	private FeaturesViewModel viewModel;

	internal Grid CtrlContent;

	private bool _contentLoaded;

	public event EventHandler OnMoveWindowCompleted;

	public event EventHandler OnSplitWindowActStart;

	public CtrlFeatures()
	{
		InitializeComponent();
		viewModel = new FeaturesViewModel();
		((FrameworkElement)this).DataContext = viewModel.ctrlInfoProvider;
		Init();
	}

	public void Close()
	{
		viewModel.Close();
	}

	private void Init()
	{
		viewModel.OnMoveWindowCompleted += viewModel_OnMoveWindowCompleted;
		viewModel.OnSplitWindowActStart += ViewModel_OnSplitWindowActStart;
		SwitchControl(CtrlFactory.CtrlType.SplitWindow);
	}

	private void ViewModel_OnSplitWindowActStart(object sender, EventArgs e)
	{
		if (this.OnSplitWindowActStart != null)
		{
			this.OnSplitWindowActStart(null, null);
		}
	}

	private void viewModel_OnMoveWindowCompleted(object sender, EventArgs e)
	{
		if (this.OnMoveWindowCompleted != null)
		{
			this.OnMoveWindowCompleted(null, null);
		}
	}

	public void SwitchControl(CtrlFactory.CtrlType type)
	{
		try
		{
			if (((Panel)CtrlContent).Children.Count > 0)
			{
				((Panel)CtrlContent).Children.Clear();
			}
			viewModel.SelectControl(type);
			((Panel)CtrlContent).Children.Add((UIElement)(object)viewModel.GetControl(type));
		}
		catch (Exception)
		{
		}
	}

	public void ReceiveMessage(int msg, IntPtr wParam, IntPtr lParam)
	{
		if (((Panel)CtrlContent).Children[0] is IControl control)
		{
			control.ReceiveMessage(msg, wParam, lParam);
		}
	}

	public void ChangeLayout(MonitorFactory.ModelType model)
	{
		foreach (object value in Enum.GetValues(typeof(CtrlFactory.CtrlType)))
		{
			((IControl)viewModel.GetControl((CtrlFactory.CtrlType)value)).ChangeLayout(model);
		}
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		Button val = (Button)((sender is Button) ? sender : null);
		SwitchControl((CtrlFactory.CtrlType)((FrameworkElement)val).Tag);
	}

	public void VisibleChanged(bool isVisible)
	{
		if (!isVisible)
		{
			if (((Panel)CtrlContent).Children.Count > 0 && ((Panel)CtrlContent).Children[0] is IControl control)
			{
				control.Unselect();
			}
		}
		else if (((Panel)CtrlContent).Children.Count > 0 && ((Panel)CtrlContent).Children[0] is IControl control2)
		{
			control2.Select();
		}
	}

	public void SwitchToMainPage()
	{
		try
		{
			if (((Panel)CtrlContent).Children.Count > 0 && ((Panel)CtrlContent).Children[0] is IControl control)
			{
				control.Unselect();
			}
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
			Uri uri = new Uri("/GamingIntelligence;component/features/ctrlfeatures.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		if (connectionId == 2)
		{
			CtrlContent = (Grid)target;
		}
		else
		{
			_contentLoaded = true;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IStyleConnector.Connect(int connectionId, object target)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		if (connectionId == 1)
		{
			((ButtonBase)(Button)target).Click += new RoutedEventHandler(Button_Click);
		}
	}
}
