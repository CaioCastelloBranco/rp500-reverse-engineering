using System;
using System.Collections;
using System.Xml.Serialization;

namespace Hmg.Parameter;

[Serializable]
public class TablePrmConverter : ParamConverter
{
	public class ParamEntryCollection : CollectionBase
	{
		public object this[int index]
		{
			get
			{
				try
				{
					return base.List[index];
				}
				catch (Exception)
				{
				}
				return null;
			}
			set
			{
				base.List[index] = value;
			}
		}

		public event EventHandler ItemsChanged;

		public int Add(object item)
		{
			return base.List.Add(item);
		}

		public void AddRange(object[] items)
		{
			base.InnerList.AddRange(items);
			OnItemsChanged();
		}

		public void Insert(int index, object item)
		{
			base.List.Insert(index, item);
		}

		public void Remove(object item)
		{
			base.List.Remove(item);
		}

		public bool Contains(object item)
		{
			return base.List.Contains(item);
		}

		public int IndexOf(object item)
		{
			return base.List.IndexOf(item);
		}

		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			OnItemsChanged();
		}

		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			OnItemsChanged();
		}

		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			OnItemsChanged();
		}

		protected override void OnSetComplete(int index, object oldValue, object newValue)
		{
			base.OnSetComplete(index, oldValue, newValue);
			OnItemsChanged();
		}

		private void OnItemsChanged()
		{
			if (this.ItemsChanged != null)
			{
				this.ItemsChanged(this, EventArgs.Empty);
			}
		}
	}

	private ParamEntryCollection items;

	private uint rangeMin;

	[XmlArrayItem("ParamItem", typeof(string))]
	[XmlArray]
	[XmlArrayItem("ComplexParamItem", typeof(ComplexParamItem))]
	public virtual ParamEntryCollection Items => items;

	[XmlIgnore]
	public override uint RangeMax
	{
		get
		{
			if (items.Count > 0)
			{
				return (uint)((int)RangeMin + items.Count - 1);
			}
			return RangeMin;
		}
	}

	public override uint RangeMin
	{
		get
		{
			return rangeMin;
		}
		set
		{
			rangeMin = value;
		}
	}

	public TablePrmConverter()
	{
		items = new ParamEntryCollection();
		items.ItemsChanged += items_ItemsChanged;
	}

	public TablePrmConverter(object[] items)
	{
		this.items = new ParamEntryCollection();
		this.items.AddRange(items);
		this.items.ItemsChanged += items_ItemsChanged;
	}

	public TablePrmConverter(uint rangeMin, object[] items)
	{
		RangeMin = rangeMin;
		this.items = new ParamEntryCollection();
		this.items.AddRange(items);
		this.items.ItemsChanged += items_ItemsChanged;
	}

	private void items_ItemsChanged(object sender, EventArgs e)
	{
		OnMappingChanged();
	}

	public override uint ToVal(string dispText, out int conf)
	{
		conf = 0;
		string value = dispText.Trim().ToUpper();
		for (int i = 0; i < items.Count; i++)
		{
			string text = items[i].ToString().ToUpper();
			if (text.StartsWith(value))
			{
				conf = int.MaxValue;
				return (uint)i + RangeMin;
			}
		}
		return 0u;
	}

	public override string ToString(uint val)
	{
		val -= RangeMin;
		if (items.Count == 0)
		{
			return "";
		}
		if (val >= items.Count)
		{
			throw new ArgumentOutOfRangeException("val", val, "Parameter value is out of range");
		}
		return items[(int)val].ToString();
	}
}
