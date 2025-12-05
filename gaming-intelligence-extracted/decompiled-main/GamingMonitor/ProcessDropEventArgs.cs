using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace GamingMonitor;

public class ProcessDropEventArgs<ItemType> : EventArgs where ItemType : class
{
	private ObservableCollection<ItemType> itemsSource;

	private ItemType dataItem;

	private int oldIndex;

	private int newIndex;

	private DragDropEffects allowedEffects;

	private DragDropEffects effects;

	public ObservableCollection<ItemType> ItemsSource => itemsSource;

	public ItemType DataItem => dataItem;

	public int OldIndex => oldIndex;

	public int NewIndex => newIndex;

	public DragDropEffects AllowedEffects => allowedEffects;

	public DragDropEffects Effects
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return effects;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			effects = value;
		}
	}

	internal ProcessDropEventArgs(ObservableCollection<ItemType> itemsSource, ItemType dataItem, int oldIndex, int newIndex, DragDropEffects allowedEffects)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		this.itemsSource = itemsSource;
		this.dataItem = dataItem;
		this.oldIndex = oldIndex;
		this.newIndex = newIndex;
		this.allowedEffects = allowedEffects;
	}
}
