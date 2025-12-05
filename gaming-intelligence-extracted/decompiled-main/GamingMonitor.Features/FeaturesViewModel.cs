using System;
using System.Collections.Generic;
using System.Windows.Controls;
using GamingMonitor.Features.Interface;
using GamingMonitor.Features.ScenarioActions.Control;

namespace GamingMonitor.Features;

internal class FeaturesViewModel
{
	private Dictionary<CtrlFactory.CtrlType, UserControl> ControlDictionary = new Dictionary<CtrlFactory.CtrlType, UserControl>();

	public CtrlInfoProvider ctrlInfoProvider;

	private CtrlFactory.CtrlType LastSelectControlType;

	public event EventHandler OnMoveWindowCompleted;

	public event EventHandler OnMicroKeyPressed;

	public event EventHandler OnSplitWindowActStart;

	public FeaturesViewModel()
	{
		ctrlInfoProvider = new CtrlInfoProvider();
		Init();
	}

	public UserControl GetControl(CtrlFactory.CtrlType type)
	{
		try
		{
			if (ControlDictionary.ContainsKey(type))
			{
				return ControlDictionary[type];
			}
		}
		catch
		{
		}
		return null;
	}

	public void SelectControl(CtrlFactory.CtrlType type)
	{
		if (GetControl(type) is IControl control)
		{
			if (GetControl(LastSelectControlType) is IControl control2)
			{
				control2.Unselect();
				control2.OnControlEvent -= curSelectedControl_OnControlEvent;
			}
			control.Select();
			control.OnControlEvent += curSelectedControl_OnControlEvent;
			LastSelectControlType = type;
		}
	}

	public void SendMsgToControl(int msg, IntPtr wParam, IntPtr lParam)
	{
		if (GetControl(LastSelectControlType) is IControl control)
		{
			control.ReceiveMessage(msg, wParam, lParam);
		}
	}

	private void curSelectedControl_OnControlEvent(object sender, EventArgs e)
	{
		if ((CtrlFactory.CtrlType)sender == CtrlFactory.CtrlType.SplitWindow && this.OnMoveWindowCompleted != null)
		{
			this.OnMoveWindowCompleted(null, null);
		}
	}

	public void Close()
	{
		foreach (TabInfo ctrlInfo in ctrlInfoProvider.CtrlInfoList)
		{
			CloseControl(ctrlInfo.Type);
		}
	}

	private void Init()
	{
		foreach (TabInfo ctrlInfo in ctrlInfoProvider.CtrlInfoList)
		{
			AddControl(ctrlInfo.Type, CtrlFactory.newInstance(ctrlInfo.Type));
		}
	}

	private void AddControl(CtrlFactory.CtrlType type, UserControl ctrl)
	{
		if (ctrl == null)
		{
			return;
		}
		try
		{
			if (!ControlDictionary.ContainsKey(type))
			{
				ControlDictionary.Add(type, ctrl);
				if (type == CtrlFactory.CtrlType.SplitWindowAction)
				{
					((CtrlScenarioAction)(object)ctrl).onScenarioActionDone += FeaturesViewModel_onScenarioActionDone;
					((CtrlScenarioAction)(object)ctrl).onScrnatioActionStart += FeaturesViewModel_onScrnatioActionStart;
				}
			}
		}
		catch
		{
		}
	}

	private void FeaturesViewModel_onScrnatioActionStart(object sender, EventArgs e)
	{
		if (this.OnSplitWindowActStart != null)
		{
			this.OnSplitWindowActStart(null, null);
		}
	}

	private void FeaturesViewModel_onScenarioActionDone(object sender, EventArgs e)
	{
		if (this.OnMoveWindowCompleted != null)
		{
			this.OnMoveWindowCompleted(null, null);
		}
	}

	private void CloseControl(CtrlFactory.CtrlType type)
	{
		try
		{
			if (ControlDictionary.ContainsKey(type) && ControlDictionary[type] is IControl control)
			{
				control.Close();
			}
		}
		catch
		{
		}
	}
}
