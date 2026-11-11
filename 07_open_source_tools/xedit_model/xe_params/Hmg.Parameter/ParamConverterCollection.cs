using System;
using System.Collections;

namespace Hmg.Parameter;

public class ParamConverterCollection : CollectionBase, ICloneable
{
	private EventHandler converterMappingChangedHandler;

	public ParamConverter this[int index]
	{
		get
		{
			return (ParamConverter)base.List[index];
		}
		set
		{
			base.List[index] = value;
		}
	}

	public event EventHandler MappingChanged;

	public ParamConverterCollection()
	{
		converterMappingChangedHandler = ConverterMappingChanged;
	}

	public int Add(ParamConverter converter)
	{
		return base.List.Add(converter);
	}

	public void AddRange(ParamConverter[] converters)
	{
		base.InnerList.AddRange(converters);
		OnMappingChanged();
	}

	public void AddRange(ParamConverterCollection converters)
	{
		base.InnerList.AddRange(converters);
		OnMappingChanged();
	}

	public void Insert(int index, ParamConverter converter)
	{
		base.List.Insert(index, converter);
	}

	public void Remove(ParamConverter converter)
	{
		base.List.Remove(converter);
	}

	public bool Contains(ParamConverter converter)
	{
		return base.List.Contains(converter);
	}

	public int IndexOf(ParamConverter converter)
	{
		return base.List.IndexOf(converter);
	}

	public void CopyTo(ParamConverterCollection destCollection)
	{
		if (destCollection.Count > 0)
		{
			destCollection.Clear();
		}
		destCollection.AddRange(this);
	}

	protected override void OnClearComplete()
	{
		base.OnClearComplete();
		OnMappingChanged();
	}

	protected override void OnRemoveComplete(int index, object value)
	{
		base.OnRemoveComplete(index, value);
		((ParamConverter)value).MappingChanged -= converterMappingChangedHandler;
		OnMappingChanged();
	}

	protected override void OnInsertComplete(int index, object value)
	{
		base.OnInsertComplete(index, value);
		((ParamConverter)value).MappingChanged += converterMappingChangedHandler;
		OnMappingChanged();
	}

	protected override void OnSetComplete(int index, object oldValue, object newValue)
	{
		base.OnSetComplete(index, oldValue, newValue);
		((ParamConverter)oldValue).MappingChanged -= converterMappingChangedHandler;
		((ParamConverter)newValue).MappingChanged += converterMappingChangedHandler;
		OnMappingChanged();
	}

	private void OnMappingChanged()
	{
		if (this.MappingChanged != null)
		{
			this.MappingChanged(this, EventArgs.Empty);
		}
	}

	private void ConverterMappingChanged(object sender, EventArgs args)
	{
		OnMappingChanged();
	}

	public object Clone()
	{
		ParamConverterCollection paramConverterCollection = new ParamConverterCollection();
		paramConverterCollection.InnerList.AddRange(this);
		return paramConverterCollection;
	}
}
