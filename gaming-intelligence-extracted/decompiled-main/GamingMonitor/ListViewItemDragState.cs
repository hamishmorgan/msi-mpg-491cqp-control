using System.Windows;
using System.Windows.Controls;

namespace GamingMonitor;

public static class ListViewItemDragState
{
	public static readonly DependencyProperty IsBeingDraggedProperty = DependencyProperty.RegisterAttached("IsBeingDragged", typeof(bool), typeof(ListViewItemDragState), (PropertyMetadata)new UIPropertyMetadata((object)false));

	public static readonly DependencyProperty IsUnderDragCursorProperty = DependencyProperty.RegisterAttached("IsUnderDragCursor", typeof(bool), typeof(ListViewItemDragState), (PropertyMetadata)new UIPropertyMetadata((object)false));

	public static bool GetIsBeingDragged(ListViewItem item)
	{
		return (bool)((DependencyObject)item).GetValue(IsBeingDraggedProperty);
	}

	internal static void SetIsBeingDragged(ListViewItem item, bool value)
	{
		((DependencyObject)item).SetValue(IsBeingDraggedProperty, (object)value);
	}

	public static bool GetIsUnderDragCursor(ListViewItem item)
	{
		return (bool)((DependencyObject)item).GetValue(IsUnderDragCursorProperty);
	}

	internal static void SetIsUnderDragCursor(ListViewItem item, bool value)
	{
		((DependencyObject)item).SetValue(IsUnderDragCursorProperty, (object)value);
	}
}
