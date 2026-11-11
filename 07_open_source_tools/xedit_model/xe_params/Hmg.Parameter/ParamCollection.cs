using System;
using System.Collections;
using System.Collections.Generic;

namespace Hmg.Parameter;

public class ParamCollection : IParamCollection, IEnumerable<Param>, IEnumerable
{
	public class ParamEnumerator : IEnumerator<Param>, IDisposable, IEnumerator
	{
		private SortedList<ParamAddress, Param> sortedList;

		private int index = -1;

		public Param Current => sortedList.Values[index];

		object IEnumerator.Current => Current;

		public ParamEnumerator(SortedList<ParamAddress, Param> paramsList)
		{
			sortedList = paramsList;
		}

		public void Reset()
		{
			index = -1;
		}

		public bool MoveNext()
		{
			if (index < sortedList.Count - 1)
			{
				index++;
				return true;
			}
			return false;
		}

		public void Dispose()
		{
		}
	}

	private SortedList<ParamAddress, Param> prms;

	private ParamSetEventHandler outgoingParamValSetInt;

	private EventHandler paramValChangedInt;

	public int Count => prms.Count;

	public int Capacity
	{
		get
		{
			return prms.Capacity;
		}
		set
		{
			prms.Capacity = value;
		}
	}

	public int ActiveCount
	{
		get
		{
			int num = 0;
			using IEnumerator<Param> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				Param current = enumerator.Current;
				if (current.Active)
				{
					num++;
				}
			}
			return num;
		}
	}

	public Param this[ParamAddress paramAddress]
	{
		get
		{
			return GetParam(paramAddress);
		}
		set
		{
			Param param = TryGetParam(paramAddress);
			if (param != null)
			{
				param.IndexedValueSet -= outgoingParamValSetInt;
				param.ValueChanged -= paramValChangedInt;
			}
			prms[paramAddress] = value;
			value.IndexedValueSet += outgoingParamValSetInt;
			value.ValueChanged += paramValChangedInt;
		}
	}

	public event ParamCollectionParamSetEventHandler OutgoingParamValSet;

	public event ParamCollectionParamEventHandler ParamValChanged;

	public ParamCollection(int initCapacity)
	{
		prms = new SortedList<ParamAddress, Param>(initCapacity);
		outgoingParamValSetInt = OnOutgoingParamValueSet;
		paramValChangedInt = OnParamValueChanged;
	}

	public void AddParam(Param param)
	{
		prms.Add(param.Address, param);
		param.IndexedValueSet += outgoingParamValSetInt;
		param.ValueChanged += paramValChangedInt;
	}

	public void Clear()
	{
		prms.Clear();
	}

	public void RemoveByPosition(byte paramPosition)
	{
		for (int num = prms.Keys.Count - 1; num >= 0; num--)
		{
			if (prms.Keys[num].Position == paramPosition)
			{
				prms.RemoveAt(num);
			}
		}
	}

	public void DeactivateByPosition(byte paramPosition)
	{
		foreach (KeyValuePair<ParamAddress, Param> prm in prms)
		{
			if (prm.Key.Position == paramPosition)
			{
				prm.Value.Active = false;
			}
		}
	}

	public void ActivateByPosition(byte paramPosition)
	{
		foreach (KeyValuePair<ParamAddress, Param> prm in prms)
		{
			if (prm.Key.Position == paramPosition)
			{
				prm.Value.Active = true;
			}
		}
	}

	protected virtual void OnOutgoingParamValueSet(object sender, ParamSetEventArgs e)
	{
		if (this.OutgoingParamValSet != null)
		{
			this.OutgoingParamValSet(this, new ParamCollectionParamSetEventArgs((Param)sender, e.ValueChanged));
		}
	}

	protected virtual void OnParamValueChanged(object sender, EventArgs e)
	{
		if (this.ParamValChanged != null)
		{
			this.ParamValChanged(this, new ParamCollectionParamEventArgs((Param)sender));
		}
	}

	public Param GetParam(ParamAddress paramAddress)
	{
		try
		{
			return prms[paramAddress];
		}
		catch (Exception)
		{
			throw new ArgumentException(string.Concat("A parameter with address ", paramAddress, " is not in the collection"));
		}
	}

	public Param TryGetParam(ParamAddress address)
	{
		if (prms.TryGetValue(address, out var value))
		{
			return value;
		}
		return null;
	}

	public IEnumerator<Param> GetEnumerator()
	{
		return new ParamEnumerator(prms);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		throw new Exception("The method or operation is not implemented.");
	}
}
