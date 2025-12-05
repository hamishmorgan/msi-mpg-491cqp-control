using System.Collections.Generic;
using SecondScreenLibrary;

namespace GamingMonitor.Features.SplitWindow;

internal class SplitWindowConfig
{
	public const string RESOURCE_IMAGE_FOLDER_PATH = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\";

	public const string DEFAULT_WINDOW_ICON_PATH = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\DefaultIcon.png";

	public const string RESOURCE_BOUNDS_IMAGE_FOLDER_PATH = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\Bound\\";

	public const string GI_RESOURCE_IMAGE_FOLDER_PATH = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\GI\\";

	public const string GI_DEFAULT_WINDOW_ICON_PATH = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\GI\\DefaultIcon.png";

	public const string GI_RESOURCE_BOUNDS_IMAGE_FOLDER_PATH = "pack://application:,,,/Features/SplitWindow/Resources\\Image\\Bound\\";

	public static readonly Dictionary<BoundsType, string> BoundsImgDictionary = new Dictionary<BoundsType, string>
	{
		{
			BoundsType.Single,
			"pic_singlewindow.png"
		},
		{
			BoundsType.DualHorizontal,
			"pic_dualwindow_horizontal.png"
		},
		{
			BoundsType.DualHorizontalLeft,
			"pic_dualwindow_horizontal_left.png"
		},
		{
			BoundsType.DualVertical,
			"pic_dualwindow_vertical.png"
		},
		{
			BoundsType.TripleLeft,
			"pic_triplewindow.png"
		},
		{
			BoundsType.TripleRight,
			"pic_triplewindow_right.png"
		},
		{
			BoundsType.TripleTop,
			"pic_triplewindow_top.png"
		},
		{
			BoundsType.TripleBottom,
			"pic_triplewindow_bottom.png"
		},
		{
			BoundsType.TripleBalance,
			"pic_triplewindow_balance.png"
		},
		{
			BoundsType.Quad,
			"pic_quad.png"
		},
		{
			BoundsType.QuintupleCenterFor27,
			"pic_quintuple_1.png"
		},
		{
			BoundsType.QuintupleCenterFor24,
			"pic_quintuple_2.png"
		}
	};

	public static readonly Dictionary<BoundsType, string> BoundsPreviewImgDictionary = new Dictionary<BoundsType, string>
	{
		{
			BoundsType.Single,
			"pic_singlewindow.png"
		},
		{
			BoundsType.DualHorizontal,
			"pic_dualwindow_horizontal.png"
		},
		{
			BoundsType.DualHorizontalLeft,
			"pic_dualwindow_horizontal_left.png"
		},
		{
			BoundsType.DualVertical,
			"pic_dualwindow_vertical.png"
		},
		{
			BoundsType.TripleLeft,
			"pic_triplewindow.png"
		},
		{
			BoundsType.TripleRight,
			"pic_triplewindow_right.png"
		},
		{
			BoundsType.TripleTop,
			"pic_triplewindow_top.png"
		},
		{
			BoundsType.TripleBottom,
			"pic_triplewindow_bottom.png"
		},
		{
			BoundsType.TripleBalance,
			"pic_triplewindow_balance.png"
		},
		{
			BoundsType.Quad,
			"pic_quad.png"
		},
		{
			BoundsType.QuintupleCenterFor27,
			"pic_quintuple_1.png"
		},
		{
			BoundsType.QuintupleCenterFor24,
			"pic_quintuple_2.png"
		}
	};
}
