using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;

namespace GamingMonitor;

public class DragAdorner : Adorner
{
	private Rectangle child;

	private double offsetLeft;

	private double offsetTop;

	public double OffsetLeft
	{
		get
		{
			return offsetLeft;
		}
		set
		{
			offsetLeft = value;
			UpdateLocation();
		}
	}

	public double OffsetTop
	{
		get
		{
			return offsetTop;
		}
		set
		{
			offsetTop = value;
			UpdateLocation();
		}
	}

	protected override int VisualChildrenCount => 1;

	public DragAdorner(UIElement adornedElement, FrameworkElement selectedItem)
		: base(adornedElement)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		double actualWidth = selectedItem.ActualWidth;
		double actualHeight = selectedItem.ActualHeight;
		VisualBrush val = new VisualBrush((Visual)(object)selectedItem);
		((TileBrush)val).ViewboxUnits = (BrushMappingMode)0;
		((TileBrush)val).Viewbox = new Rect(((UIElement)selectedItem).TranslatePoint(new Point(0.0, 0.0), (UIElement)(object)selectedItem), new Size(actualWidth, actualHeight));
		Rectangle val2 = new Rectangle();
		((Shape)val2).Fill = (Brush)(object)val;
		((FrameworkElement)val2).Width = actualWidth;
		((FrameworkElement)val2).Height = actualHeight;
		((UIElement)val2).IsHitTestVisible = false;
		child = val2;
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0034: Expected O, but got Unknown
		GeneralTransformGroup val = new GeneralTransformGroup();
		val.Children.Add(((Adorner)this).GetDesiredTransform(transform));
		val.Children.Add((GeneralTransform)new TranslateTransform(offsetLeft, offsetTop));
		return (GeneralTransform)val;
	}

	public void SetOffsets(double left, double top)
	{
		offsetLeft = left;
		offsetTop = top;
		UpdateLocation();
	}

	protected override Size MeasureOverride(Size constraint)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)child).Measure(constraint);
		return ((UIElement)child).DesiredSize;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)child).Arrange(new Rect(finalSize));
		return finalSize;
	}

	protected override Visual GetVisualChild(int index)
	{
		return (Visual)(object)child;
	}

	private void UpdateLocation()
	{
		DependencyObject parent = ((FrameworkElement)this).Parent;
		AdornerLayer val = (AdornerLayer)(object)((parent is AdornerLayer) ? parent : null);
		if (val != null)
		{
			val.Update(((Adorner)this).AdornedElement);
		}
	}
}
