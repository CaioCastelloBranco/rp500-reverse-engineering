using System;

namespace Hmg.Parameter;

public class ParamCollectionParamEventArgs : EventArgs
{
	private Param _param;

	public Param Param => _param;

	public ParamCollectionParamEventArgs(Param param)
	{
		_param = param;
	}
}
