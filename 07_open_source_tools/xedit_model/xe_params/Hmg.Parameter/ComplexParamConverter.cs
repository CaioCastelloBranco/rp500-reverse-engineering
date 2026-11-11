using System;
using System.Collections;

namespace Hmg.Parameter;

[Serializable]
public class ComplexParamConverter : TablePrmConverter
{
	private Hashtable itemHash;

	protected Hashtable ItemHash => itemHash;

	public ComplexParamConverter()
	{
		Items.ItemsChanged += ItemsChanged;
	}

	public ComplexParamConverter(ComplexParamItem[] items)
		: base(items)
	{
		Items.ItemsChanged += ItemsChanged;
		BuildHash();
	}

	public bool IsValidItemID(uint id)
	{
		if (itemHash != null)
		{
			return itemHash.ContainsKey(id);
		}
		return false;
	}

	public virtual int LookupIndex(uint id)
	{
		if (itemHash != null)
		{
			object obj = itemHash[id];
			if (obj != null)
			{
				return (int)obj;
			}
			throw new ArgumentException("ID '" + id + "' is not a valid raw value for this parameter converter");
		}
		throw new InvalidOperationException("Must initialize Items before using ComplexParamConverter");
	}

	private void ItemsChanged(object sender, EventArgs e)
	{
		BuildHash();
	}

	private void BuildHash()
	{
		if (itemHash == null || Items.Count != itemHash.Count)
		{
			itemHash = new Hashtable(Items.Count);
		}
		else
		{
			itemHash.Clear();
		}
		for (int i = 0; i < Items.Count; i++)
		{
			itemHash.Add(((ComplexParamItem)Items[i]).ID, i);
		}
	}
}
