using System.Collections.Generic;
using SecondScreenLibrary;

namespace GamingMonitor.Features.SplitWindow.MonitorBounds;

internal class MonitorBaseBounds
{
	protected List<BoundsType> BoundTypeList = new List<BoundsType>
	{
		BoundsType.Single,
		BoundsType.DualHorizontal,
		BoundsType.DualHorizontalLeft,
		BoundsType.DualVertical,
		BoundsType.TripleLeft,
		BoundsType.TripleRight,
		BoundsType.TripleTop,
		BoundsType.TripleBottom,
		BoundsType.TripleBalance,
		BoundsType.Quad,
		BoundsType.QuintupleCenterFor24,
		BoundsType.QuintupleCenterFor27
	};

	public virtual List<string> GetBoundTypeList()
	{
		List<string> list = new List<string>();
		foreach (BoundsType boundType in BoundTypeList)
		{
			list.Add(boundType.ToString());
		}
		return list;
	}
}
