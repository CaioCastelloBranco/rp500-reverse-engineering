using System;

namespace Hmg.Parameter;

public class MetaParam : ComplexParam
{
	private MetaParamItem prevSelectedItem;

	private IParamCollection controllableParams;

	public int AssociatedParamCount => SelectedItem.AssociatedParamAddresses.Count;

	public new MetaParamItem SelectedItem => (MetaParamItem)GetItem(IndexedValue);

	public IParamCollection AssociatedParamsPool
	{
		get
		{
			return controllableParams;
		}
		set
		{
			controllableParams = value;
		}
	}

	public MetaParam(ParamAddress address, string name, ComplexParamConverter converter, IParamCollection controllableParams)
		: base(address, name, converter)
	{
		if (controllableParams == null)
		{
			throw new ArgumentNullException("controllableParams argument cannot be null");
		}
		this.controllableParams = controllableParams;
		if (converter == null)
		{
			throw new ArgumentNullException("Parameter converter cannot be null");
		}
		foreach (MetaParamItem item in converter.Items)
		{
			DeactivateItemParams(item);
		}
		UpdateActiveParams();
	}

	protected override void OnValueChanged()
	{
		UpdateActiveParams();
		base.OnValueChanged();
	}

	private void UpdateActiveParams()
	{
		if (prevSelectedItem != null)
		{
			DeactivateItemParams(prevSelectedItem);
		}
		MetaParamItem item = (MetaParamItem)((ComplexParamConverter)base.Converters[0]).Items[(int)IndexedValue];
		if (base.Active)
		{
			ActivateItemParams(item);
		}
		prevSelectedItem = item;
	}

	public Param[] GetAssociatedParams()
	{
		Param[] array = new Param[SelectedItem.AssociatedParamAddresses.Count];
		for (int i = 0; i < SelectedItem.AssociatedParamAddresses.Count; i++)
		{
			array[i] = controllableParams.GetParam(SelectedItem.AssociatedParamAddresses[i]);
		}
		return array;
	}

	public Param GetAssociatedParam(int index)
	{
		return controllableParams.GetParam(SelectedItem.AssociatedParamAddresses[index]);
	}

	private void DeactivateItemParams(MetaParamItem item)
	{
		foreach (ParamAddress associatedParamAddress in item.AssociatedParamAddresses)
		{
			Param param = controllableParams.TryGetParam(associatedParamAddress);
			if (param != null)
			{
				param.Active = false;
			}
		}
	}

	private void ActivateItemParams(MetaParamItem item)
	{
		foreach (ParamAddress associatedParamAddress in item.AssociatedParamAddresses)
		{
			controllableParams.GetParam(associatedParamAddress).Active = true;
		}
	}

	protected override void OnActiveChanged()
	{
		base.OnActiveChanged();
		if (SelectedItem != null)
		{
			if (base.Active)
			{
				ActivateItemParams(SelectedItem);
			}
			else
			{
				DeactivateItemParams(SelectedItem);
			}
		}
	}

	protected override void OnMappingChanged()
	{
		prevSelectedItem = null;
		if (base.Converters.Count != 1)
		{
			return;
		}
		foreach (MetaParamItem item in ((ComplexParamConverter)base.Converters[0]).Items)
		{
			DeactivateItemParams(item);
		}
		UpdateActiveParams();
	}
}
