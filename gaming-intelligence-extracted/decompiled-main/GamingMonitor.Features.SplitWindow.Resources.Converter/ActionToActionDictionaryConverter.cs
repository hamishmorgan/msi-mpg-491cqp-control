using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using SecondScreenLibrary.SplitWindowAction;

namespace GamingMonitor.Features.SplitWindow.Resources.Converter;

internal class ActionToActionDictionaryConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		Dictionary<ActionInfo, List<string>> dictionary = new Dictionary<ActionInfo, List<string>>();
		ActionInfo action = values[0] as ActionInfo;
		CreatePathList(dictionary, action);
		ActionInfo action2 = values[1] as ActionInfo;
		CreatePathList(dictionary, action2);
		return dictionary;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return null;
	}

	private static void CreatePathList(Dictionary<ActionInfo, List<string>> actionDictionary, ActionInfo action)
	{
		if (action == null)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (ProcessInfo item in action.ProcessPath)
		{
			if (item.Enabled)
			{
				list.Add(item.ProcessPath);
			}
		}
		if (!actionDictionary.ContainsKey(action))
		{
			actionDictionary.Add(action, list);
		}
	}
}
