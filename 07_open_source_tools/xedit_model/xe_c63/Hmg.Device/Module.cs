using Hmg.Parameter;

namespace Hmg.Device;

public abstract class Module
{
	private ParamCollection _params;

	private int _position;

	public ParamCollection Params => _params;

	public int Position
	{
		get
		{
			return _position;
		}
		set
		{
			_position = value;
			foreach (Param item in _params)
			{
				item.Address = new ParamAddress(item.Address.ID, (byte)value);
			}
		}
	}

	public Module()
	{
		_params = new ParamCollection(10);
	}
}
