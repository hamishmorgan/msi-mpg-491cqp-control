using System.Collections.Generic;
using SecondScreenLibrary;

namespace GamingMonitor.Features.SplitWindow.MonitorBounds;

internal class MAG321CQR : MonitorBaseBounds
{
	private List<BoundsType> SupportBounds = new List<BoundsType>
	{
		BoundsType.QuintupleCenterFor24,
		BoundsType.QuintupleCenterFor27
	};

	public override List<string> GetBoundTypeList()
	{
		List<string> list = new List<string>();
		foreach (BoundsType boundType in BoundTypeList)
		{
			list.Add(boundType.ToString());
		}
		foreach (BoundsType supportBound in SupportBounds)
		{
			list.Add(supportBound.ToString());
		}
		return list;
	}
}
