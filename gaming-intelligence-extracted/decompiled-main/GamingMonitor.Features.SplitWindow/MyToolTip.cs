using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace GamingMonitor.Features.SplitWindow;

public class MyToolTip : ToolTip
{
	protected override void OnTemplateChanged(ControlTemplate oldTemplate, ControlTemplate newTemplate)
	{
		if (newTemplate != null)
		{
			((UIElement)this).Visibility = (Visibility)2;
			((ToolTip)this).IsOpen = true;
			Popup popupFromVisualChild = GetPopupFromVisualChild((Visual)(object)this);
			if (popupFromVisualChild != null)
			{
				popupFromVisualChild.AllowsTransparency = false;
			}
			((ToolTip)this).IsOpen = false;
			((UIElement)this).Visibility = (Visibility)0;
		}
	}

	private static Popup GetPopupFromVisualChild(Visual child)
	{
		Visual val = child;
		FrameworkElement val2 = null;
		while (val != null)
		{
			val2 = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
			DependencyObject parent = VisualTreeHelper.GetParent((DependencyObject)(object)val);
			val = (Visual)(object)((parent is Visual) ? parent : null);
		}
		Popup result = null;
		if (val2 != null)
		{
			DependencyObject parent2 = val2.Parent;
			result = (Popup)(object)((parent2 is Popup) ? parent2 : null);
		}
		return result;
	}
}
