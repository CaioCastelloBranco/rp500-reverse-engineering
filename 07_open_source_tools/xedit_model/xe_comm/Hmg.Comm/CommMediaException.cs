namespace Hmg.Comm;

public class CommMediaException : CommException
{
	public enum Cause
	{
		CommSubsystemError,
		PortInUse,
		PortNotFound,
		PortClosureFailed
	}

	private Cause _cause;

	public override string Message
	{
		get
		{
			switch (_cause)
			{
			case Cause.PortInUse:
				return "The communication port is already in use";
			case Cause.PortNotFound:
				return "The communication port was not found";
			case Cause.PortClosureFailed:
				return "The communication port could not be closed";
			default:
				if (base.Message.Length > 0)
				{
					return base.Message;
				}
				return "An unspecified communication error has occurred";
			}
		}
	}

	public Cause ExceptionCause => _cause;

	public CommMediaException(string subsystemMessage)
		: base(subsystemMessage)
	{
		_cause = Cause.CommSubsystemError;
	}

	public CommMediaException(Cause cause)
	{
		_cause = cause;
	}
}
