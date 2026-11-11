using System.Collections;

namespace Hmg.Parameter;

public interface IParamCollection : IEnumerable
{
	Param this[ParamAddress paramAddress] { get; }

	event ParamCollectionParamEventHandler ParamValChanged;

	Param GetParam(ParamAddress address);

	Param TryGetParam(ParamAddress address);
}
