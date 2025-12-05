using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using GamingMonitor.TabPage;

namespace GamingMonitor;

public class ListViewDragDropManager<ItemType> where ItemType : class
{
	private bool canInitiateDrag;

	private DragAdorner dragAdorner;

	private double dragAdornerOpacity;

	private int indexToSelect;

	private bool isDragInProgress;

	private ItemType itemUnderDragCursor;

	private ListView listView;

	private Point ptMouseDown;

	private bool showDragAdorner;

	private TextBlock textblock = new TextBlock();

	private Grid grid = new Grid();

	public double DragAdornerOpacity
	{
		get
		{
			return dragAdornerOpacity;
		}
		set
		{
			if (IsDragInProgress)
			{
				throw new InvalidOperationException("Cannot set the DragAdornerOpacity property during a drag operation.");
			}
			if (value < 0.0 || value > 1.0)
			{
				throw new ArgumentOutOfRangeException("DragAdornerOpacity", value, "Must be between 0 and 1.");
			}
			dragAdornerOpacity = value;
		}
	}

	public bool IsDragInProgress
	{
		get
		{
			return isDragInProgress;
		}
		private set
		{
			isDragInProgress = value;
		}
	}

	public ListView ListView
	{
		get
		{
			return listView;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Expected O, but got Unknown
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected O, but got Unknown
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Expected O, but got Unknown
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Expected O, but got Unknown
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Expected O, but got Unknown
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Expected O, but got Unknown
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Expected O, but got Unknown
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Expected O, but got Unknown
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Expected O, but got Unknown
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Expected O, but got Unknown
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Expected O, but got Unknown
			if (IsDragInProgress)
			{
				throw new InvalidOperationException("Cannot set the ListView property during a drag operation.");
			}
			if (listView != null)
			{
				((UIElement)listView).PreviewMouseLeftButtonDown -= new MouseButtonEventHandler(listView_PreviewMouseLeftButtonDown);
				((UIElement)listView).PreviewMouseMove -= new MouseEventHandler(listView_PreviewMouseMove);
				((UIElement)listView).DragOver -= new DragEventHandler(listView_DragOver);
				((UIElement)listView).DragLeave -= new DragEventHandler(listView_DragLeave);
				((UIElement)listView).DragEnter -= new DragEventHandler(listView_DragEnter);
				((UIElement)listView).Drop -= new DragEventHandler(listView_Drop);
			}
			listView = value;
			if (listView != null)
			{
				if (!((UIElement)listView).AllowDrop)
				{
					((UIElement)listView).AllowDrop = true;
				}
				((UIElement)listView).PreviewMouseLeftButtonDown += new MouseButtonEventHandler(listView_PreviewMouseLeftButtonDown);
				((UIElement)listView).PreviewMouseMove += new MouseEventHandler(listView_PreviewMouseMove);
				((UIElement)listView).DragOver += new DragEventHandler(listView_DragOver);
				((UIElement)listView).DragLeave += new DragEventHandler(listView_DragLeave);
				((UIElement)listView).DragEnter += new DragEventHandler(listView_DragEnter);
				((UIElement)listView).Drop += new DragEventHandler(listView_Drop);
			}
		}
	}

	public bool ShowDragAdorner
	{
		get
		{
			return showDragAdorner;
		}
		set
		{
			if (IsDragInProgress)
			{
				throw new InvalidOperationException("Cannot set the ShowDragAdorner property during a drag operation.");
			}
			showDragAdorner = value;
		}
	}

	private bool CanStartDragOperation
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			try
			{
				if ((int)Mouse.LeftButton != 1)
				{
					return false;
				}
				if (!canInitiateDrag)
				{
					return false;
				}
				if (indexToSelect == -1)
				{
					return false;
				}
				if (!HasCursorLeftDragThreshold)
				{
					return false;
				}
				return true;
			}
			catch
			{
				return false;
			}
		}
	}

	private bool HasCursorLeftDragThreshold
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (indexToSelect < 0)
				{
					return false;
				}
				ListViewItem listViewItem = GetListViewItem(indexToSelect);
				Rect descendantBounds = VisualTreeHelper.GetDescendantBounds((Visual)(object)listViewItem);
				Point val = ((UIElement)listView).TranslatePoint(ptMouseDown, (UIElement)(object)listViewItem);
				double val2 = Math.Abs(((Point)(ref val)).Y);
				double val3 = Math.Abs(((Rect)(ref descendantBounds)).Height - ((Point)(ref val)).Y);
				double val4 = Math.Min(val2, val3);
				double num = SystemParameters.MinimumHorizontalDragDistance * 2.0;
				double num2 = Math.Min(SystemParameters.MinimumVerticalDragDistance, val4) * 2.0;
				Size val5 = default(Size);
				((Size)(ref val5))._002Ector(num, num2);
				Rect val6 = default(Rect);
				((Rect)(ref val6))._002Ector(ptMouseDown, val5);
				((Rect)(ref val6)).Offset(((Size)(ref val5)).Width / -2.0, ((Size)(ref val5)).Height / -2.0);
				Point mousePosition = MouseUtilities.GetMousePosition((Visual)(object)listView);
				return !((Rect)(ref val6)).Contains(mousePosition);
			}
			catch
			{
				return false;
			}
		}
	}

	private int IndexUnderDragCursor
	{
		get
		{
			int result = -1;
			for (int i = 0; i < ((CollectionView)((ItemsControl)listView).Items).Count; i++)
			{
				ListViewItem listViewItem = GetListViewItem(i);
				if (IsMouseOver((Visual)(object)listViewItem))
				{
					result = i;
					break;
				}
			}
			return result;
		}
	}

	private bool IsMouseOverScrollbar
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			Point mousePosition = MouseUtilities.GetMousePosition((Visual)(object)listView);
			HitTestResult val = VisualTreeHelper.HitTest((Visual)(object)listView, mousePosition);
			if (val == null)
			{
				return false;
			}
			for (DependencyObject val2 = val.VisualHit; val2 != null; val2 = ((!(val2 is Visual) && !(val2 is Visual3D)) ? LogicalTreeHelper.GetParent(val2) : VisualTreeHelper.GetParent(val2)))
			{
				if (val2 is ScrollBar)
				{
					return true;
				}
			}
			return false;
		}
	}

	private ItemType ItemUnderDragCursor
	{
		get
		{
			return itemUnderDragCursor;
		}
		set
		{
			if (itemUnderDragCursor == value)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				if (i == 1)
				{
					itemUnderDragCursor = value;
				}
				if (itemUnderDragCursor != null)
				{
					ListViewItem listViewItem = GetListViewItem(itemUnderDragCursor);
					if (listViewItem != null)
					{
						ListViewItemDragState.SetIsUnderDragCursor(listViewItem, i == 1);
					}
				}
			}
		}
	}

	private bool ShowDragAdornerResolved
	{
		get
		{
			if (ShowDragAdorner)
			{
				return DragAdornerOpacity > 0.0;
			}
			return false;
		}
	}

	public event EventHandler OnDrop;

	public event EventHandler<ProcessDropEventArgs<ItemType>> ProcessDrop;

	public ListViewDragDropManager()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		canInitiateDrag = false;
		dragAdornerOpacity = 0.7;
		indexToSelect = -1;
		showDragAdorner = true;
		((FrameworkElement)grid).Width = 149.0;
		((FrameworkElement)grid).Height = 29.0;
		((Panel)grid).Background = (Brush)(object)Brushes.Transparent;
		((FrameworkElement)textblock).Width = 112.0;
		((FrameworkElement)textblock).Height = 20.0;
		((FrameworkElement)textblock).Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
		textblock.Background = (Brush)(object)Brushes.Transparent;
		((FrameworkElement)textblock).VerticalAlignment = (VerticalAlignment)0;
		((FrameworkElement)textblock).HorizontalAlignment = (HorizontalAlignment)0;
		textblock.FontStyle = FontStyles.Normal;
		textblock.TextTrimming = (TextTrimming)2;
		textblock.FontFamily = new FontFamily("SegoeUI-Semibold");
		textblock.FontSize = 20.0;
		textblock.TextAlignment = (TextAlignment)2;
		textblock.Foreground = (Brush)(object)Brushes.White;
		((Panel)grid).Children.Add((UIElement)(object)textblock);
	}

	public ListViewDragDropManager(ListView listView)
		: this()
	{
		ListView = listView;
	}

	public ListViewDragDropManager(ListView listView, double dragAdornerOpacity)
		: this(listView)
	{
		DragAdornerOpacity = dragAdornerOpacity;
	}

	public ListViewDragDropManager(ListView listView, bool showDragAdorner)
		: this(listView)
	{
		ShowDragAdorner = showDragAdorner;
	}

	private void listView_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (IsMouseOverScrollbar)
		{
			canInitiateDrag = false;
			return;
		}
		int indexUnderDragCursor = IndexUnderDragCursor;
		canInitiateDrag = indexUnderDragCursor > 0;
		if (canInitiateDrag)
		{
			ptMouseDown = MouseUtilities.GetMousePosition((Visual)(object)listView);
			indexToSelect = indexUnderDragCursor;
		}
		else
		{
			ptMouseDown = new Point(-10000.0, -10000.0);
			indexToSelect = -1;
		}
	}

	private void listView_PreviewMouseMove(object sender, MouseEventArgs e)
	{
		try
		{
			if (!CanStartDragOperation)
			{
				return;
			}
			if (((Selector)listView).SelectedIndex != indexToSelect)
			{
				((Selector)listView).SelectedIndex = indexToSelect;
			}
			if (((Selector)listView).SelectedItem != null)
			{
				ListViewItem listViewItem = GetListViewItem(((Selector)listView).SelectedIndex);
				if (listViewItem != null)
				{
					textblock.Text = ((TabInfo)((FrameworkElement)listViewItem).DataContext).Info.FileName;
					AdornerLayer adornerLayer = (ShowDragAdornerResolved ? InitializeAdornerLayer(listViewItem) : null);
					InitializeDragOperation(listViewItem);
					PerformDragOperation();
					FinishDragOperation(listViewItem, adornerLayer);
				}
			}
		}
		catch
		{
		}
	}

	private void listView_DragOver(object sender, DragEventArgs e)
	{
		e.Effects = (DragDropEffects)2;
		if (ShowDragAdornerResolved)
		{
			UpdateDragAdornerLocation();
		}
		int indexUnderDragCursor = IndexUnderDragCursor;
		ItemUnderDragCursor = ((indexUnderDragCursor < 0) ? null : (((ItemsControl)ListView).Items[indexUnderDragCursor] as ItemType));
	}

	private void listView_DragLeave(object sender, DragEventArgs e)
	{
		if (!IsMouseOver((Visual)(object)listView))
		{
			if (ItemUnderDragCursor != null)
			{
				ItemUnderDragCursor = null;
			}
			if (dragAdorner != null)
			{
				((UIElement)dragAdorner).Visibility = (Visibility)2;
			}
		}
	}

	private void listView_DragEnter(object sender, DragEventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (IndexUnderDragCursor <= 0)
		{
			((RoutedEventArgs)e).Handled = true;
		}
		else if (dragAdorner != null && (int)((UIElement)dragAdorner).Visibility != 0)
		{
			UpdateDragAdornerLocation();
			((UIElement)dragAdorner).Visibility = (Visibility)0;
		}
	}

	private void listView_Drop(object sender, DragEventArgs e)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (ItemUnderDragCursor != null)
		{
			ItemUnderDragCursor = null;
		}
		e.Effects = (DragDropEffects)0;
		if (!e.Data.GetDataPresent(typeof(ItemType)) || !(e.Data.GetData(typeof(ItemType)) is ItemType val))
		{
			return;
		}
		if (!(((ItemsControl)listView).ItemsSource is ObservableCollection<ItemType> observableCollection))
		{
			throw new Exception("A ListView managed by ListViewDragManager must have its ItemsSource set to an ObservableCollection<ItemType>.");
		}
		int num = observableCollection.IndexOf(val);
		int num2 = IndexUnderDragCursor;
		if (num2 == 0)
		{
			return;
		}
		if (num2 < 0)
		{
			if (observableCollection.Count == 0)
			{
				num2 = 0;
			}
			else
			{
				if (num >= 0)
				{
					return;
				}
				num2 = observableCollection.Count;
			}
		}
		if (num == num2)
		{
			return;
		}
		if (this.ProcessDrop != null)
		{
			ProcessDropEventArgs<ItemType> e2 = new ProcessDropEventArgs<ItemType>(observableCollection, val, num, num2, e.AllowedEffects);
			this.ProcessDrop(this, e2);
			e.Effects = e2.Effects;
		}
		else
		{
			if (num > -1)
			{
				observableCollection.Move(num, num2);
			}
			else
			{
				observableCollection.Insert(num2, val);
			}
			e.Effects = (DragDropEffects)2;
		}
		if (this.OnDrop != null)
		{
			this.OnDrop(null, null);
		}
	}

	private void FinishDragOperation(ListViewItem draggedItem, AdornerLayer adornerLayer)
	{
		ListViewItemDragState.SetIsBeingDragged(draggedItem, value: false);
		IsDragInProgress = false;
		if (ItemUnderDragCursor != null)
		{
			ItemUnderDragCursor = null;
		}
		if (adornerLayer != null)
		{
			adornerLayer.Remove((Adorner)(object)dragAdorner);
			dragAdorner = null;
		}
	}

	private ListViewItem GetListViewItem(int index)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)((ItemsControl)listView).ItemContainerGenerator.Status != 2)
		{
			return null;
		}
		DependencyObject obj = ((ItemsControl)listView).ItemContainerGenerator.ContainerFromIndex(index);
		return (ListViewItem)(object)((obj is ListViewItem) ? obj : null);
	}

	private ListViewItem GetListViewItem(ItemType dataItem)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)((ItemsControl)listView).ItemContainerGenerator.Status != 2)
		{
			return null;
		}
		DependencyObject obj = ((ItemsControl)listView).ItemContainerGenerator.ContainerFromItem((object)dataItem);
		return (ListViewItem)(object)((obj is ListViewItem) ? obj : null);
	}

	private AdornerLayer InitializeAdornerLayer(ListViewItem itemToDrag)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		new VisualBrush((Visual)(object)grid);
		dragAdorner = new DragAdorner((UIElement)(object)listView, (FrameworkElement)(object)itemToDrag);
		((UIElement)dragAdorner).Opacity = DragAdornerOpacity;
		AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((Visual)(object)listView);
		adornerLayer.Add((Adorner)(object)dragAdorner);
		ptMouseDown = MouseUtilities.GetMousePosition((Visual)(object)listView);
		return adornerLayer;
	}

	private void InitializeDragOperation(ListViewItem itemToDrag)
	{
		IsDragInProgress = true;
		canInitiateDrag = false;
		ListViewItemDragState.SetIsBeingDragged(itemToDrag, value: true);
	}

	private bool IsMouseOver(Visual target)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Rect descendantBounds = VisualTreeHelper.GetDescendantBounds(target);
		if ((object)target == listView)
		{
			Size renderSize = ((UIElement)(ListViewItem)((ItemsControl)listView).ItemContainerGenerator.ContainerFromIndex(0)).RenderSize;
			double width = ((Size)(ref renderSize)).Width;
			renderSize = ((UIElement)listView).RenderSize;
			((Rect)(ref descendantBounds)).Width = ((Size)(ref renderSize)).Width - width;
			((Rect)(ref descendantBounds)).Location = new Point(width, 0.0);
		}
		Point mousePosition = MouseUtilities.GetMousePosition(target);
		return ((Rect)(ref descendantBounds)).Contains(mousePosition);
	}

	private void PerformDragOperation()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ItemType val = ((Selector)listView).SelectedItem as ItemType;
			DragDropEffects val2 = (DragDropEffects)6;
			if ((int)DragDrop.DoDragDrop((DependencyObject)(object)listView, (object)val, val2) != 0)
			{
				((Selector)listView).SelectedItem = val;
			}
		}
		catch (Exception)
		{
		}
	}

	private void UpdateDragAdornerLocation()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (dragAdorner != null)
		{
			Point mousePosition = MouseUtilities.GetMousePosition((Visual)(object)ListView);
			Point val = ((UIElement)GetListViewItem(indexToSelect)).TranslatePoint(new Point(0.0, 0.0), (UIElement)(object)ListView);
			double left = ((Point)(ref val)).X + ((Point)(ref mousePosition)).X - ((Point)(ref ptMouseDown)).X;
			double top = ((Point)(ref val)).Y + ((Point)(ref mousePosition)).Y - ((Point)(ref ptMouseDown)).Y;
			dragAdorner.SetOffsets(left, top);
		}
	}
}
