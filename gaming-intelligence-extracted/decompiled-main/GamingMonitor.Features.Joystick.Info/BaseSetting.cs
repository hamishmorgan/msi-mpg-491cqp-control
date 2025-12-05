using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace GamingMonitor.Features.Joystick.Info;

internal class BaseSetting
{
	public static Dictionary<int, byte[]> Setting = new Dictionary<int, byte[]>
	{
		{
			1,
			new byte[4] { 9, 11, 1, 2 }
		},
		{
			2,
			new byte[4] { 10, 12, 1, 2 }
		},
		{
			10,
			new byte[4] { 9, 11, 2, 3 }
		},
		{
			11,
			new byte[4] { 10, 12, 2, 3 }
		}
	};

	public static ObservableCollection<ButtonInfo> GetDefaultSetting(int MacrokeyID)
	{
		ObservableCollection<ButtonInfo> observableCollection = new ObservableCollection<ButtonInfo>();
		if (Setting.ContainsKey(MacrokeyID))
		{
			byte[] array = Setting[MacrokeyID];
			foreach (byte buttonType in array)
			{
				observableCollection.Add(new ButtonInfo
				{
					ButtonType = buttonType
				});
			}
		}
		return observableCollection;
	}
}
