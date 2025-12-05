using System;
using System.Collections.Generic;
using GamingMonitor.Features.SplitWindow.MonitorBounds;
using SecondScreenLibrary;

namespace GamingMonitor.Features.SplitWindow;

internal class BoundTypeCoordinator
{
	private Dictionary<string, MonitorBaseBounds> MonitorBoundsDictonary = new Dictionary<string, MonitorBaseBounds>();

	private WindowListViewModel wndListViewModel;

	private DeviceListViewModel devListViewModel;

	public void InitWndListInstance(WindowListViewModel instance)
	{
		wndListViewModel = instance;
	}

	public void InitDevListInstance(DeviceListViewModel instance)
	{
		devListViewModel = instance;
	}

	public void RefreshBoundList()
	{
		MonitorBaseBounds bounds = new MonitorBaseBounds();
		foreach (DeviceInfo displayDev in devListViewModel.DisplayDevList)
		{
			string[] array = displayDev.FriendlyName.ToUpperInvariant().Split(new string[1] { " | " }, StringSplitOptions.None);
			foreach (string key in array)
			{
				if (MonitorBoundsDictonary.ContainsKey(key))
				{
					bounds = MonitorBoundsDictonary[key];
				}
			}
		}
		UpdateBounds(bounds);
	}

	private void UpdateBounds(MonitorBaseBounds bounds)
	{
		List<string> list = new List<string>();
		foreach (string boundsType in wndListViewModel.BoundsTypeList)
		{
			if (!bounds.GetBoundTypeList().Contains(boundsType))
			{
				list.Add(boundsType);
			}
		}
		foreach (string item in list)
		{
			wndListViewModel.BoundsTypeList.Remove(item);
		}
		foreach (string boundType in bounds.GetBoundTypeList())
		{
			if (!wndListViewModel.BoundsTypeList.Contains(boundType))
			{
				wndListViewModel.BoundsTypeList.Add(boundType);
			}
		}
	}
}
