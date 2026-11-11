using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Threading;
using Hmg.Windows.Framework;
using Hmg.Windows.Utilities;

namespace Hmg.Comm;

public class CommManager : IDisposable
{
	public class DeviceRegistration
	{
		private VirtualDeviceInfo _deviceInfo;

		private EventHandler<ProcedureMessageEventArgs> _asyncInputCallback;

		public EventHandler<ProcedureMessageEventArgs> AsyncInputCallback => _asyncInputCallback;

		public VirtualDeviceInfo DeviceInfo => _deviceInfo;

		public DeviceRegistration(VirtualDeviceInfo deviceInfo, EventHandler<ProcedureMessageEventArgs> asyncInputCallback)
		{
			_deviceInfo = deviceInfo;
			_asyncInputCallback = asyncInputCallback;
		}
	}

	public class Status : IDisposable
	{
		private IStatusMonitor _monitor;

		private string _statusText;

		public Status(IStatusMonitor monitor, string statusText)
		{
			_monitor = monitor;
			_statusText = statusText;
			monitor?.PushStatus(this);
		}

		~Status()
		{
			Dispose();
		}

		public void Dispose()
		{
			if (_monitor != null)
			{
				_monitor.PopStatus();
			}
			GC.SuppressFinalize(this);
		}

		public override string ToString()
		{
			return _statusText;
		}
	}

	private const byte _guidSectionID = 9;

	private const byte _guidBank = 0;

	private const ushort _guidIndex = 0;

	private object _syncRoot;

	private bool _disposed;

	private List<IPort> _ports;

	private ISynchronizeInvoke _synchronizer;

	private IStatusMonitor _statusMonitor;

	private IProgressMonitor _progressMonitor;

	private Queue<DeviceInMessage> _commMsgQueue;

	private ManualResetEvent _reqCommDataAvailEvent;

	private AutoResetEvent _reqCommErrEvent;

	private volatile int _syncOpLockCnt;

	private string _reqCommErrMsg;

	private VirtualDeviceInfo _syncOpDeviceInfo;

	private CommMsgID[] _syncOpWaitProcedureIDs;

	private List<DeviceRegistration> _deviceRegistrations;

	private ReadOnlyCollection<DeviceRegistration> _readOnlyDeviceRegistrations;

	private ReadOnlyCollection<IPort> _readOnlyPorts;

	public IStatusMonitor StatusMonitor
	{
		get
		{
			return _statusMonitor;
		}
		set
		{
			_statusMonitor = value;
		}
	}

	public IProgressMonitor ProgressMonitor
	{
		get
		{
			return _progressMonitor;
		}
		set
		{
			_progressMonitor = value;
		}
	}

	public ISynchronizeInvoke Synchronizer
	{
		get
		{
			return _synchronizer;
		}
		set
		{
			_synchronizer = value;
		}
	}

	public bool Disposed => _disposed;

	public object SyncRoot => _syncRoot;

	public ReadOnlyCollection<DeviceRegistration> DeviceRegistrations => _readOnlyDeviceRegistrations;

	public ReadOnlyCollection<IPort> Ports => _readOnlyPorts;

	private string CommRequestErrorMsg
	{
		get
		{
			return _reqCommErrMsg;
		}
		set
		{
			_reqCommErrMsg = value;
		}
	}

	public event InboundErrorHandler ErrorReceived;

	public CommManager(IPort[] ports, ISynchronizeInvoke synchronizer)
		: this(synchronizer)
	{
		AddPorts(ports);
	}

	public CommManager(ISynchronizeInvoke synchronizer)
	{
		_ports = new List<IPort>();
		_readOnlyPorts = new ReadOnlyCollection<IPort>(_ports);
		_synchronizer = synchronizer;
		_syncRoot = new object();
		_reqCommDataAvailEvent = new ManualResetEvent(initialState: false);
		_reqCommErrEvent = new AutoResetEvent(initialState: false);
		_commMsgQueue = new Queue<DeviceInMessage>(16);
		_deviceRegistrations = new List<DeviceRegistration>();
		_readOnlyDeviceRegistrations = new ReadOnlyCollection<DeviceRegistration>(_deviceRegistrations);
	}

	~CommManager()
	{
		Dispose();
	}

	public void Dispose()
	{
		lock (_syncRoot)
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
			foreach (IPort port in _ports)
			{
				port.MessageReceived -= MsgReceived;
				port.ErrorReported -= ErrReported;
				try
				{
					port.Dispose();
				}
				catch (CommMediaException)
				{
				}
			}
			GC.SuppressFinalize(this);
		}
	}

	public void AddPorts(IPort[] ports)
	{
		_ports.AddRange(ports);
		foreach (IPort port in ports)
		{
			port.MessageReceived += MsgReceived;
			port.ErrorReported += ErrReported;
		}
	}

	public void RemovePort(IPort port)
	{
		port.MessageReceived -= MsgReceived;
		port.ErrorReported -= ErrReported;
		_ports.Remove(port);
	}

	public void RemoveAllPorts()
	{
		foreach (IPort port in _ports)
		{
			port.MessageReceived -= MsgReceived;
			port.ErrorReported -= ErrReported;
		}
		_ports.Clear();
	}

	public PhysicalDeviceInfo[] DiscoDevices(DeviceMessageHeader filter)
	{
		return DiscoDevices(new DeviceMessageHeader[1] { filter });
	}

	public PhysicalDeviceInfo[] DiscoDevices(DeviceMessageHeader[] filters)
	{
		lock (_syncRoot)
		{
			DeviceInMessage deviceInMessage = null;
			List<PhysicalDeviceInfo> list = new List<PhysicalDeviceInfo>();
			BlockingQueue<DeviceInMessage> msgQueue = new BlockingQueue<DeviceInMessage>();
			PhysicalDeviceInfo physicalDeviceInfo = null;
			VirtualDeviceInfo virtualDeviceInfo = null;
			foreach (IPort port in _ports)
			{
				EventHandler<DeviceMessageEventArgs> value = delegate(object sender, DeviceMessageEventArgs args)
				{
					msgQueue.Enqueue(args.Message);
					args.Handled = true;
				};
				port.MessageReceived += value;
				foreach (DeviceMessageHeader header in filters)
				{
					byte[] data = new byte[3];
					port.SendDeviceMessage(new DeviceOutMessage(header, new ProcedureOutMessage(CommMsgID.ReqIdentity, data)));
					while (true)
					{
						deviceInMessage = msgQueue.WaitDequeue(500, exitContext: false);
						if (deviceInMessage == null || deviceInMessage.Payload.ID != CommMsgID.RxIdentity)
						{
							break;
						}
						string name = ProductNames.GetName(deviceInMessage.Header);
						string instanceName;
						Guid guid;
						bool supportsGuid;
						VirtualDeviceInfo virtualDeviceInfo2;
						bool canRename;
						if (deviceInMessage.Payload.DataLength > 4)
						{
							deviceInMessage.Payload.ReadPosition += 3;
							deviceInMessage.Payload.ReadByte();
							ProtocolVersion protocolVersion = (ProtocolVersion)deviceInMessage.Payload.ReadByte();
							if ((int)protocolVersion < 2)
							{
								throw new DeviceCommException("Unexpected protocol version");
							}
							deviceInMessage.Payload.ReadString();
							instanceName = deviceInMessage.Payload.ReadString().Trim();
							guid = deviceInMessage.Payload.ReadGuid();
							supportsGuid = true;
							string instanceName2 = deviceInMessage.Payload.ReadString().Trim();
							virtualDeviceInfo2 = new VirtualDeviceInfo(deviceInMessage.Header, instanceName2, port);
							canRename = true;
						}
						else
						{
							Match match = Regex.Match(port.Name, "\\((\\d)\\)");
							instanceName = ((!match.Success) ? "" : match.Groups[1].Value);
							guid = Guid.Empty;
							supportsGuid = false;
							string instanceName2 = name;
							canRename = false;
							virtualDeviceInfo2 = new VirtualDeviceInfo(deviceInMessage.Header, instanceName2, port);
						}
						if (virtualDeviceInfo == null || virtualDeviceInfo.Port != virtualDeviceInfo2.Port || virtualDeviceInfo.MessageHeader.FamilyID != virtualDeviceInfo2.MessageHeader.FamilyID || virtualDeviceInfo.MessageHeader.ProductID != virtualDeviceInfo2.MessageHeader.ProductID)
						{
							physicalDeviceInfo = new PhysicalDeviceInfo(port, deviceInMessage.Header.ManufID, deviceInMessage.Header.ProductID, name, instanceName, canRename, guid, supportsGuid);
							list.Add(physicalDeviceInfo);
						}
						physicalDeviceInfo.VirtualDeviceInfos.Add(virtualDeviceInfo2);
						virtualDeviceInfo = virtualDeviceInfo2;
					}
				}
				foreach (PhysicalDeviceInfo item in list)
				{
					if (item.SupportsGuid && item.Guid == Guid.Empty)
					{
						if (item.VirtualDeviceInfos.Count == 0)
						{
							throw new InvalidOperationException("No virtual devices found in physical device");
						}
						Guid guid2 = Guid.NewGuid();
						SetDeviceGuid(item.VirtualDeviceInfos[0], guid2);
						deviceInMessage = msgQueue.WaitDequeue(500, exitContext: false);
						physicalDeviceInfo.Guid = guid2;
					}
				}
				port.MessageReceived -= value;
			}
			return list.ToArray();
		}
	}

	private void SetDeviceGuid(VirtualDeviceInfo info, Guid guid)
	{
		ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.RxObject);
		procedureOutMessage.WriteByte(9);
		procedureOutMessage.WriteByte(0);
		procedureOutMessage.WriteUshort(0);
		procedureOutMessage.WriteString("");
		procedureOutMessage.WriteUshort(16);
		procedureOutMessage.WriteGuid(guid);
		SendDeviceMessage(info, procedureOutMessage);
	}

	public DeviceRegistration RegisterDevice(VirtualDeviceInfo deviceInfo, EventHandler<ProcedureMessageEventArgs> asyncInputCallback)
	{
		lock (_syncRoot)
		{
			DeviceRegistration deviceRegistration = new DeviceRegistration(deviceInfo, asyncInputCallback);
			_deviceRegistrations.Add(deviceRegistration);
			return deviceRegistration;
		}
	}

	public void UnregisterDevice(DeviceRegistration reg)
	{
		lock (_syncRoot)
		{
			_deviceRegistrations.Remove(reg);
		}
	}

	public void SendDeviceMessage(VirtualDeviceInfo info, ProcedureOutMessage msg)
	{
		lock (_syncRoot)
		{
			info.Port.SendDeviceMessage(new DeviceOutMessage(info.MessageHeader, msg));
		}
	}

	public void SendDeviceMessages(VirtualDeviceInfo info, ProcedureOutMessage[] msgs)
	{
		lock (_syncRoot)
		{
			foreach (ProcedureOutMessage payload in msgs)
			{
				info.Port.SendDeviceMessage(new DeviceOutMessage(info.MessageHeader, payload));
			}
		}
	}

	public ProcedureInMessage[] RequestDeviceMessages(VirtualDeviceInfo info, ProcedureOutMessage reqMsg, CommMsgID[] respIDs, int timeoutInterval)
	{
		lock (_syncRoot)
		{
			List<ProcedureInMessage> list = new List<ProcedureInMessage>(32);
			_ = respIDs.Length;
			try
			{
				_syncOpLockCnt++;
				using (new Status(_statusMonitor, "Requesting information..."))
				{
					SetMessageWaitParams(info, respIDs);
					SendDeviceMessage(info, reqMsg);
				}
				int num = 0;
				bool flag = false;
				do
				{
					using (new Status(_statusMonitor, "Receiving message " + (num + 1) + "..."))
					{
						DeviceInMessage deviceInMessage = WaitOnMessage(timeoutInterval, discardOthers: false);
						list.Add(deviceInMessage.Payload);
						num++;
						if (deviceInMessage.Payload.ID == respIDs[respIDs.Length - 1])
						{
							flag = true;
						}
					}
				}
				while (!flag);
			}
			finally
			{
				_syncOpLockCnt--;
			}
			return list.ToArray();
		}
	}

	public ProcedureInMessage[] RequestDeviceMessages(VirtualDeviceInfo info, ProcedureOutMessage reqMsg, CommMsgID[] respIDs, int expectedRespCount, int timeoutInterval)
	{
		return RequestDeviceMessages(info, reqMsg, respIDs, expectedRespCount, timeoutInterval, reportProgress: false);
	}

	public ProcedureInMessage[] RequestDeviceMessages(VirtualDeviceInfo info, ProcedureOutMessage reqMsg, CommMsgID[] respIDs, int expectedRespCount, int timeoutInterval, bool reportProgress)
	{
		lock (_syncRoot)
		{
			bool flag = reportProgress && _progressMonitor != null && expectedRespCount > 0;
			if (flag)
			{
				_progressMonitor.Max = expectedRespCount;
			}
			ProcedureInMessage[] array = new ProcedureInMessage[expectedRespCount];
			try
			{
				_syncOpLockCnt++;
				using (new Status(_statusMonitor, "Requesting information..."))
				{
					SetMessageWaitParams(info, respIDs);
					SendDeviceMessage(info, reqMsg);
				}
				for (int i = 0; i < expectedRespCount; i++)
				{
					using (new Status(_statusMonitor, "Receiving message " + (i + 1) + " of " + expectedRespCount + "..."))
					{
						array[i] = WaitOnMessage(timeoutInterval, discardOthers: false).Payload;
						if (flag)
						{
							_progressMonitor.Position++;
						}
					}
				}
			}
			finally
			{
				_syncOpLockCnt--;
				if (flag)
				{
					_progressMonitor.Position = _progressMonitor.Max;
				}
			}
			return array;
		}
	}

	public void RequestDeviceMessages(VirtualDeviceInfo info, ProcedureOutMessage reqMsg, CommMsgID[] respIDs, int timeoutInterval, RequestedMessageReceived rxCallback, object callbackToken)
	{
		lock (_syncRoot)
		{
			if (respIDs == null || respIDs.Length == 0)
			{
				throw new ArgumentNullException("At least one response ID must be provided");
			}
			if (rxCallback == null)
			{
				throw new ArgumentNullException("A callback delegate must be provided");
			}
			try
			{
				_syncOpLockCnt++;
				SetMessageWaitParams(info, respIDs);
				SendDeviceMessage(info, reqMsg);
				DeviceInMessage deviceInMessage;
				do
				{
					deviceInMessage = WaitOnMessage(timeoutInterval, discardOthers: false);
					rxCallback(deviceInMessage, callbackToken);
				}
				while (deviceInMessage.Payload.ID != respIDs[respIDs.Length - 1]);
			}
			finally
			{
				_syncOpLockCnt--;
			}
		}
	}

	public ProcedureInMessage SendAndReceiveOneDeviceMessage(VirtualDeviceInfo info, ProcedureOutMessage outMsg, CommMsgID inId, int timeoutInterval)
	{
		return SendAndReceiveOneDeviceMessage(info, outMsg, inId, timeoutInterval, "Requesting information...", null);
	}

	public ProcedureInMessage SendAndReceiveOneDeviceMessage(VirtualDeviceInfo info, ProcedureOutMessage outMsg, CommMsgID inId, int timeoutInterval, string sendStatusText, string waitStatusText)
	{
		lock (_syncRoot)
		{
			int num = 0;
			if (sendStatusText != null)
			{
				if (_statusMonitor != null)
				{
					_statusMonitor.PushStatus(sendStatusText);
				}
				num++;
			}
			try
			{
				_syncOpLockCnt++;
				SetMessageWaitParams(info, new CommMsgID[1] { inId });
				SendDeviceMessage(info, outMsg);
				if (waitStatusText != null)
				{
					if (_statusMonitor != null)
					{
						_statusMonitor.PushStatus(waitStatusText);
					}
					num++;
				}
				return WaitOnMessage(timeoutInterval, discardOthers: false).Payload;
			}
			finally
			{
				_syncOpLockCnt--;
				if (_statusMonitor != null)
				{
					for (int i = 0; i < num; i++)
					{
						_statusMonitor.PopStatus();
					}
				}
			}
		}
	}

	private void SetMessageWaitParams(VirtualDeviceInfo info, CommMsgID[] expectedMsgIDs)
	{
		_syncOpDeviceInfo = info;
		_syncOpWaitProcedureIDs = expectedMsgIDs;
	}

	private DeviceInMessage WaitOnMessage(int interval, bool discardOthers)
	{
		while (true)
		{
			switch (WaitHandle.WaitAny(new WaitHandle[2] { _reqCommDataAvailEvent, _reqCommErrEvent }, interval, exitContext: true))
			{
			case 0:
				lock (_commMsgQueue)
				{
					if (_commMsgQueue.Count <= 0)
					{
						break;
					}
					DeviceInMessage deviceInMessage = _commMsgQueue.Dequeue();
					if (deviceInMessage.Payload.ID != CommMsgID.Nack)
					{
						if (_commMsgQueue.Count == 0)
						{
							_reqCommDataAvailEvent.Reset();
						}
						return deviceInMessage;
					}
					CommMsgID id = (CommMsgID)deviceInMessage.Payload.ReadByte();
					ErrorCode nackCode = (ErrorCode)deviceInMessage.Payload.ReadByte();
					if (_commMsgQueue.Count > 0)
					{
						_commMsgQueue.Clear();
						_reqCommDataAvailEvent.Reset();
					}
					throw new DeviceNackException("device", id, nackCode);
				}
			case 1:
				throw new CommTransportException(CommRequestErrorMsg);
			default:
				if (_syncOpWaitProcedureIDs.Length == 1 && _syncOpWaitProcedureIDs[0] != CommMsgID.Null)
				{
					throw new ProcTimeoutException(string.Concat("No response was received from the device (Expecting command: ", _syncOpWaitProcedureIDs[0], ")"));
				}
				throw new ProcTimeoutException("No response was received from the device");
			}
		}
	}

	private void MsgReceived(object sender, DeviceMessageEventArgs args)
	{
		if (args.Handled)
		{
			return;
		}
		args.Handled = true;
		if (_syncOpLockCnt > 0)
		{
			bool flag = false;
			_ = _syncOpDeviceInfo;
			if (_syncOpDeviceInfo != null && _syncOpDeviceInfo.Port == (IPort)sender && _syncOpDeviceInfo.MessageHeader.MatchesInputHeader(args.Message.Header))
			{
				if (_syncOpWaitProcedureIDs != null)
				{
					for (int i = 0; i < _syncOpWaitProcedureIDs.Length; i++)
					{
						if (_syncOpWaitProcedureIDs[i] == args.Message.Payload.ID)
						{
							flag = true;
						}
					}
				}
				else
				{
					flag = true;
				}
			}
			if (flag || args.Message.Payload.ID == CommMsgID.Nack)
			{
				lock (_commMsgQueue)
				{
					_commMsgQueue.Enqueue(args.Message);
				}
				_reqCommDataAvailEvent.Set();
				return;
			}
		}
		DeviceRegistration deviceRegistration = LookupDeviceRegistration(args.Message.Header, (IPort)sender);
		if (deviceRegistration == null)
		{
			return;
		}
		lock (this)
		{
			if (_synchronizer.InvokeRequired)
			{
				_synchronizer.BeginInvoke(deviceRegistration.AsyncInputCallback, new object[2]
				{
					this,
					new ProcedureMessageEventArgs(args.Message.Payload)
				});
			}
			else
			{
				deviceRegistration.AsyncInputCallback(this, new ProcedureMessageEventArgs(args.Message.Payload));
			}
		}
	}

	private void ErrReported(object sender, CommInputErrorEventArgs args)
	{
		if (!args.Handled)
		{
			if (_syncOpLockCnt > 0)
			{
				CommRequestErrorMsg = args.ErrorMessage;
				_reqCommErrEvent.Set();
			}
			else if (this.ErrorReceived != null)
			{
				Synchronizer.BeginInvoke(this.ErrorReceived, new object[1] { args.ErrorMessage });
			}
			args.Handled = true;
		}
	}

	public DeviceRegistration LookupDeviceRegistration(DeviceMessageHeader inputHeader, IPort port)
	{
		for (int i = 0; i < _deviceRegistrations.Count; i++)
		{
			if (_deviceRegistrations[i].DeviceInfo.Port == port && _deviceRegistrations[i].DeviceInfo.MessageHeader.MatchesInputHeader(inputHeader))
			{
				return _deviceRegistrations[i];
			}
		}
		return null;
	}
}
