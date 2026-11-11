using System;
using System.Xml.Serialization;

namespace Hmg.Parameter;

public class Param
{
	private ParamAddress address;

	private string name;

	private uint rawValue;

	private uint indexedValue;

	private bool shareRanges;

	private bool active;

	private ParamConverterCollection converters;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	[XmlAttribute]
	public ParamAddress Address
	{
		get
		{
			return address;
		}
		set
		{
			address = value;
		}
	}

	[XmlIgnore]
	public bool Active
	{
		get
		{
			return active;
		}
		set
		{
			active = value;
			OnActiveChanged();
		}
	}

	[XmlAttribute]
	public bool ShareRanges
	{
		get
		{
			return shareRanges;
		}
		set
		{
			shareRanges = value;
		}
	}

	[XmlArrayItem("ValueConverter", typeof(ValuePrmConverter))]
	[XmlArray("Converters")]
	[XmlArrayItem("MetaConverter", typeof(ComplexParamConverter))]
	[XmlArrayItem("TableConverter", typeof(TablePrmConverter))]
	public ParamConverterCollection Converters => converters;

	[XmlIgnore]
	public virtual uint RawValue
	{
		get
		{
			return rawValue;
		}
		set
		{
			bool valueChanged = SetRawValueInternal(value);
			OnRawValueSet(valueChanged);
		}
	}

	[XmlIgnore]
	public virtual uint IndexedValue
	{
		get
		{
			return indexedValue;
		}
		set
		{
			bool valueChanged = SetIndexedValueInternal(value);
			OnIndexedValueSet(valueChanged);
		}
	}

	[XmlIgnore]
	public virtual uint MaxIndexedValue
	{
		get
		{
			if (converters.Count > 0)
			{
				return converters[converters.Count - 1].RangeMax;
			}
			return 0u;
		}
	}

	[XmlIgnore]
	public virtual string ValueString
	{
		get
		{
			ParamConverter activeConverter = GetActiveConverter();
			if (activeConverter != null)
			{
				return activeConverter.ToString(indexedValue);
			}
			return "";
		}
		set
		{
			uint num = IndexedValue;
			int num2 = 0;
			foreach (ParamConverter converter in converters)
			{
				int conf;
				uint num3 = converter.ToVal(value, out conf);
				if (conf > num2 && (shareRanges || (num3 >= converter.RangeMin && num3 <= converter.RangeMax)))
				{
					num2 = conf;
					num = num3;
				}
			}
			IndexedValue = num;
		}
	}

	public event ParamSetEventHandler RawValueSet;

	public event ParamSetEventHandler IndexedValueSet;

	public event EventHandler ValueChanged;

	public event EventHandler ActiveChanged;

	public Param(ParamAddress address, string name, ParamConverter[] converters, bool active)
	{
		Init(address, name, active, converters);
	}

	public Param(ParamAddress address, string name, ParamConverter converter, bool active)
	{
		Init(address, name, converter, active);
	}

	public Param(ParamAddress address, string name, ParamConverter[] converters)
	{
		Init(address, name, active: true, converters);
	}

	public Param(ParamAddress address, string name, ParamConverter converter)
	{
		Init(address, name, converter, active: true);
	}

	public Param(ParamAddress address, string name)
	{
		Init(address, name, null, active: true);
	}

	public virtual bool IsValidRawValue(uint value)
	{
		return value <= MaxIndexedValue;
	}

	public ParamConverter GetActiveConverter()
	{
		if (converters != null)
		{
			foreach (ParamConverter converter in converters)
			{
				if (indexedValue >= converter.RangeMin && indexedValue <= converter.RangeMax)
				{
					return converter;
				}
			}
		}
		return null;
	}

	protected bool SetRawValueInternal(uint value)
	{
		rawValue = value;
		uint num = RawToIndexedValue(value);
		if (IndexedValue != num)
		{
			SetIndexedValueInternal(num);
			return true;
		}
		return false;
	}

	protected virtual uint RawToIndexedValue(uint rawVal)
	{
		return rawVal;
	}

	protected virtual uint IndexedToRawValue(uint indexedVal)
	{
		return indexedVal;
	}

	protected bool SetIndexedValueInternal(uint value)
	{
		indexedValue = Math.Min(value, MaxIndexedValue);
		uint num = IndexedToRawValue(indexedValue);
		if (rawValue != num)
		{
			SetRawValueInternal(num);
			return true;
		}
		return false;
	}

	protected virtual void OnValueChanged()
	{
		if (this.ValueChanged != null)
		{
			this.ValueChanged(this, EventArgs.Empty);
		}
	}

	protected virtual void OnIndexedValueSet(bool valueChanged)
	{
		if (this.IndexedValueSet != null)
		{
			this.IndexedValueSet(this, new ParamSetEventArgs(valueChanged));
		}
		if (valueChanged)
		{
			OnValueChanged();
		}
	}

	protected virtual void OnRawValueSet(bool valueChanged)
	{
		if (this.RawValueSet != null)
		{
			this.RawValueSet(this, new ParamSetEventArgs(valueChanged));
		}
		if (valueChanged)
		{
			OnValueChanged();
		}
	}

	public override string ToString()
	{
		return Name + " (" + Address.ToString() + "): " + ValueString + " (" + RawValue + ")";
	}

	public virtual void CopyCore(Param src)
	{
		converters = (ParamConverterCollection)src.converters.Clone();
		shareRanges = src.shareRanges;
		RawValue = src.RawValue;
		active = src.active;
		name = src.name;
		address = src.address;
	}

	protected virtual void OnActiveChanged()
	{
		if (this.ActiveChanged != null)
		{
			this.ActiveChanged(this, EventArgs.Empty);
		}
	}

	private void Init(ParamAddress address, string name, bool active, ParamConverter[] converters)
	{
		this.address = address;
		this.name = name;
		this.active = active;
		if (converters == null || converters.Length == 0)
		{
			throw new ArgumentException("Parameter cannot accept a null or emtpy converter array");
		}
		this.converters = new ParamConverterCollection();
		this.converters.AddRange(converters);
		this.converters.MappingChanged += converters_MappingChanged;
	}

	private void Init(ParamAddress address, string name, ParamConverter converter, bool active)
	{
		this.address = address;
		this.name = name;
		this.active = active;
		converters = new ParamConverterCollection();
		if (converter != null)
		{
			converters.Add(converter);
		}
		converters.MappingChanged += converters_MappingChanged;
	}

	private void converters_MappingChanged(object sender, EventArgs e)
	{
		if (converters.Count > 0)
		{
			if (IsValidRawValue(rawValue))
			{
				SetRawValueInternal(rawValue);
			}
			else
			{
				SetIndexedValueInternal(indexedValue);
			}
		}
		OnMappingChanged();
	}

	protected virtual void OnMappingChanged()
	{
	}
}
