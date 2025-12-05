using System.Collections.ObjectModel;
using GamingMonitor.MutilLanguage;
using GamingMonitor.TabPage.Profile;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage;

public class PageUnit
{
	private static PageUnit instance;

	private ProfileEditor editor = ProfileEditor.GetInstance();

	private DeviceCoordinator devCoordinator = DeviceCoordinator.GetInstance();

	private static int count;

	public static PageUnit GetInstance()
	{
		if (instance == null)
		{
			instance = new PageUnit();
		}
		return instance;
	}

	private void Init()
	{
	}

	private TabInfo GetDefaultInfo(MonitorFactory.ModelType model)
	{
		count = 0;
		ProfileInfo profileInfo = editor.LoadStandardProfile(model, devCoordinator.GetUARTVersion());
		TabInfo tabInfo = ((profileInfo == null) ? new TabInfo(_tabSelected: true, PageFactory.PageType.Standard, GetProfileInfo(PageFactory.ModeType.User, LanguageProvider.FindString(LanguageProvider.ResourceType.Standard)), count.ToString()) : new TabInfo(_tabSelected: true, PageFactory.PageType.Standard, profileInfo, count.ToString()));
		tabInfo.Info.Tag = "0";
		count++;
		return tabInfo;
	}

	public ObservableCollection<TabInfo> LoadTabList(MonitorFactory.ModelType model)
	{
		return new ObservableCollection<TabInfo> { GetDefaultInfo(model) };
	}

	public static TabInfo CreateTabInfo(PageFactory.PageType pageType, ProfileInfo info, int index)
	{
		info.Tag = index.ToString();
		TabInfo result = new TabInfo(_tabSelected: true, pageType, info, index.ToString());
		count++;
		return result;
	}

	public ProfileInfo GetProfileInfo(PageFactory.ModeType type, string name)
	{
		return PageFactory.GetModeTemplate(type, name, (MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion());
	}
}
