using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Threading;
using System.Windows.Forms;
using Hmg.Comm;
using Hmg.Device.Library;
using Hmg.Effect;
using Hmg.Parameter;
using Hmg.Windows.Framework;
using Hmg.Windows.Utilities;

namespace Hmg.Device;

public abstract class XDevice : IDisposable, IModel
{
	private delegate void ReportException(string message);

	private struct ParamTxInfo
	{
		public ParamAddress ParamAddress;

		public uint RawValue;
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	protected struct CommTimeouts
	{
		private const int debugMultiplier = 1;

		public const int WaitParamValueAck = 1000;

		public const int WaitBulkRequest = 5000;

		public const int WaitBulkReceive = 2000;

		public const int WaitBulkReceiveLast = 30000;

		public const int WaitGlobalParamsRequest = 1500;

		public const int WaitPresetRequest = 2000;

		public const int WaitPresetStore = 10000;

		public const int WaitPresetLoad = 2000;

		public const int WaitPresetReceive = 7000;

		public const int WaitPresetNameReqest = 1000;

		public const int WaitPresetRename = 10000;

		public const int WaitIdentityRequest = 1000;

		public const int WaitConfigRequest = 1000;

		public const int WaitBankPresetNamesRequest = 3000;

		public const int WaitModifierLinkablesRequest = 5000;

		public const int WaitObjectNameRequest = 1000;

		public const int WaitObjectNameReceive = 1000;

		public const int WaitPresetMove = 10000;

		public const int WaitReceiveIndexTable = 10000;

		public const int WaitStartOsDump = 2000;

		public const int WaitRequestSectorOrder = 1000;

		public const int WaitReceiveFlashData = 4000;

		public const int WaitReenumPorts = 1000;

		public const int WaitParamDequeueTimeout = 500;
	}

	public const int WM_COMM_MESSAGE = 33268;

	public string PresetClipboardFormat;

	public ViewCollection views;

	private FirmwareVersion firmwareVersion;

	private ProtocolVersion protocolVersion;

	private string deviceName;

	private bool mediaCardPresent;

	private int maxPresetNameLength;

	private PresetLocation currentPresetLocation;

	private BankLibNode userBankNode;

	private BankLibNode factoryBankNode;

	private EventHandler PresetSelect;

	private EventHandler PresetOpen;

	private ParamCollectionParamSetEventHandler outgoingParamValSet;

	private EventHandler currentPresetNameChanged;

	private PhysicalDevice parentDevice;

	private VirtualDeviceInfo deviceInfo;

	private CommManager comm;

	private BlockingQueue<ParamTxInfo> paramTxQueue;

	private Thread paramTxThread;

	private bool runParamTxThread;

	private CommManager.DeviceRegistration deviceRegistration;

	private XPreset currentPreset;

	private ParamCollection globalParams;

	private bool ignorePresetSelect;

	private DeviceLibNode deviceLibBranch;

	private Image iconImage;

	public string QuasiUniqueIdentifier
	{
		get
		{
			if (parentDevice != null && parentDevice.Info.SupportsGuid)
			{
				return parentDevice.Info.Guid.ToString() + "-" + deviceName;
			}
			return deviceInfo.Port.Name + "-" + deviceName;
		}
	}

	public string Name => deviceName;

	public FirmwareVersion FirmwareVersion => firmwareVersion;

	public ProtocolVersion Protocol => protocolVersion;

	public virtual bool SupportsPresetReorder => true;

	public virtual bool SupportsPresetCopy => true;

	protected IStatusMonitor StatusMonitor => comm.StatusMonitor;

	protected IProgressMonitor ProgressMonitor => comm.ProgressMonitor;

	public ParamCollection GlobalParams => globalParams;

	public int MaxPresetNameLength => maxPresetNameLength;

	public bool MediaCardPresent
	{
		get
		{
			return mediaCardPresent;
		}
		set
		{
			if (mediaCardPresent != value)
			{
				mediaCardPresent = value;
				OnMediaCardPresentChanged();
			}
		}
	}

	public XPreset CurrentPreset
	{
		get
		{
			if (currentPreset == null)
			{
				try
				{
					GetCurrentPresetFromDevice();
				}
				catch (DeviceCommException ex)
				{
					MessageBox.Show("Unable to get the current " + EditorConfiguration.PresetMonikerLC + " from the device. " + ex.Message, "Communication Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			return currentPreset;
		}
		set
		{
			try
			{
				SetCurrentPreset(value, sendToDevice: true);
			}
			catch (DeviceCommException ex)
			{
				string text = ((value == null) ? ("Unable to send " + EditorConfiguration.PresetMonikerLC + " to the device. " + ex.Message) : ("Unable to send " + EditorConfiguration.PresetMonikerLC + " " + value.Name + " to the device. " + ex.Message));
				MessageBox.Show(text, "Communication Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
	}

	public PresetLocation CurrentPresetLocation
	{
		get
		{
			return currentPresetLocation;
		}
		set
		{
			ProcedureOutMessage procedureOutMessage;
			if ((int)protocolVersion >= 1)
			{
				procedureOutMessage = new ProcedureOutMessage(CommMsgID.MovePreset);
				procedureOutMessage.WriteByte((byte)value.Bank);
				procedureOutMessage.WriteByte((byte)value.Index);
				procedureOutMessage.WriteByte(4);
				procedureOutMessage.WriteByte(0);
				procedureOutMessage.WriteString("");
				procedureOutMessage.WriteByte(1);
			}
			else
			{
				procedureOutMessage = new ProcedureOutMessage(CommMsgID.LoadPreset, new byte[2]
				{
					(byte)value.Bank,
					(byte)value.Index
				});
			}
			comm.SendAndReceiveOneDeviceMessage(deviceInfo, procedureOutMessage, CommMsgID.Ack, 2000);
			currentPresetLocation = value;
			SetCurrentPreset(null, sendToDevice: false);
			OnPresetMoved(new PresetMoveEventArgs(value, PresetLocation.EditBuffer));
		}
	}

	private XPreset CurrentPresetCore
	{
		set
		{
			if (currentPreset != null)
			{
				currentPreset.Params.OutgoingParamValSet -= outgoingParamValSet;
				currentPreset.NameChanged -= currentPresetNameChanged;
			}
			currentPreset = value;
			if (value != null)
			{
				currentPreset.Params.OutgoingParamValSet += outgoingParamValSet;
				currentPreset.NameChanged += currentPresetNameChanged;
			}
		}
	}

	public DeviceLibNode LibraryNode => deviceLibBranch;

	public bool Dirty
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public IView TopView
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public CommManager CommManager => comm;

	public Image IconImage
	{
		get
		{
			return iconImage;
		}
		set
		{
			iconImage = value;
		}
	}

	public VirtualDeviceInfo DeviceInfo => deviceInfo;

	public PhysicalDevice ParentDevice => parentDevice;

	public event EventHandler Disposed;

	public event EventHandler CurrentPresetChanged;

	public event PresetMoveHandler PresetMoved;

	public event PresetEventHandler LibraryPresetOpening;

	public event ViewEventHandler ViewCreated;

	public event ViewEventHandler ViewActivated;

	public event ViewEventHandler ViewDeactivate;

	public event ViewEventHandler ViewClosed;

	public XDevice(CommManager comm, PhysicalDevice parentDevice, VirtualDeviceInfo deviceInfo, string deviceName, int numGlobalParams, int maxPresetNameLength, Image iconImage)
	{
		this.parentDevice = parentDevice;
		parentDevice.VirtualDevices.Add(this);
		views = new ViewCollection();
		this.iconImage = iconImage;
		this.deviceInfo = deviceInfo;
		deviceRegistration = comm.RegisterDevice(deviceInfo, AsyncProcedureMessageReceived);
		this.maxPresetNameLength = maxPresetNameLength;
		this.deviceName = deviceName;
		this.comm = comm;
		PresetClipboardFormat = "DigiTech Preset XML: " + Name;
		paramTxQueue = new BlockingQueue<ParamTxInfo>();
		runParamTxThread = true;
		paramTxThread = new Thread(ParamTxThreadMethod);
		paramTxThread.IsBackground = true;
		paramTxThread.Start();
		outgoingParamValSet = OutgoingParamValSet;
		currentPresetNameChanged = CurrentPresetRenamed;
		PresetSelect = PresetNodeSelect;
		PresetOpen = PresetNodeOpen;
		using (new Status(StatusMonitor, "Loading device configuration..."))
		{
			GetDeviceConfig();
			deviceLibBranch = new DeviceLibNode(deviceName, currentPresetLocation);
			globalParams = new ParamCollection(numGlobalParams + 1);
			globalParams.OutgoingParamValSet += OutgoingParamValSet;
			CreateGlobalParams();
			GetGlobalParams();
			userBankNode = new BankLibNode("User", Bank.User);
			userBankNode.PresetNameChanged += BankPresetRenamed;
			userBankNode.Nodes.NodeSet += BankPresetReplaced;
			factoryBankNode = new BankLibNode("Factory", Bank.Factory);
			deviceLibBranch.Nodes.Add(userBankNode);
			deviceLibBranch.Nodes.Add(factoryBankNode);
			LoadBank(userBankNode);
			LoadBank(factoryBankNode);
		}
	}

	~XDevice()
	{
		Dispose();
	}

	protected virtual void CreateGlobalParams()
	{
		Param param = new Param(new ParamAddress(ParamID.GuiModeEnable), "", new ValuePrmConverter(0u, 1u));
		globalParams.AddParam(param);
		param.IndexedValue = 1u;
	}

	public void Dispose()
	{
		if (deviceRegistration != null)
		{
			comm.UnregisterDevice(deviceRegistration);
		}
		if (currentPreset != null)
		{
			CurrentPresetCore = null;
		}
		OnCurrentPresetChanged();
		if (paramTxThread != null)
		{
			while (paramTxQueue.Count > 0)
			{
			}
			runParamTxThread = false;
			paramTxThread.Join();
		}
		if (globalParams != null)
		{
			Param param = globalParams.TryGetParam(new ParamAddress(ParamID.GuiModeEnable));
			if (param != null)
			{
				param.IndexedValue = 0u;
				try
				{
					SendParamValChangeCore(param.Address, param.RawValue);
				}
				catch (Exception)
				{
				}
			}
		}
		if (this.Disposed != null)
		{
			this.Disposed(this, EventArgs.Empty);
		}
		GC.SuppressFinalize(this);
	}

	[OneWay]
	private void AsyncProcedureMessageReceived(object sender, ProcedureMessageEventArgs args)
	{
		try
		{
			switch (args.Message.ID)
			{
			case CommMsgID.RxParamValue:
				OnParamValChangeMsg(args.Message);
				break;
			case CommMsgID.RxChangeNotify:
				OnChangeNotifyMsg(args.Message);
				break;
			case CommMsgID.RxModifierLinkablesList:
				OnLinkableParamsReceive(args.Message, CurrentPreset);
				break;
			}
		}
		catch (Exception ex)
		{
			ExceptionMessageBox.Show(ex.Message, "Communication Error");
		}
	}

	[OneWay]
	private void ErrorReceived(string message)
	{
		MessageBox.Show(message, "Communication Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
	}

	private void OutgoingParamValSet(object sender, ParamCollectionParamSetEventArgs e)
	{
		if (e.ValueChanged && runParamTxThread)
		{
			SendParamValChange(e.Param);
		}
	}

	public void SendParamValChange(Param sender)
	{
		lock (paramTxQueue.SyncRoot)
		{
			if (paramTxQueue.Peek(out var item) && item.ParamAddress == sender.Address)
			{
				paramTxQueue.WaitDequeue(0, exitContext: false);
			}
		}
		ParamTxInfo item2 = new ParamTxInfo
		{
			ParamAddress = sender.Address,
			RawValue = sender.RawValue
		};
		paramTxQueue.Enqueue(item2);
	}

	private void ParamTxThreadMethod()
	{
		while (runParamTxThread)
		{
			if (paramTxQueue.WaitDequeue(out var item, 500, exitContext: false))
			{
				try
				{
					SendParamValChangeCore(item.ParamAddress, item.RawValue);
				}
				catch
				{
					ReportException ex = ReportCommException;
					ex("A device is no longer connected. Please close the application.");
				}
			}
		}
	}

	private void SendParamValChangeCore(ParamAddress address, uint rawValue)
	{
		ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.RxParamValue);
		procedureOutMessage.WriteUshort((ushort)address.ID);
		if ((int)protocolVersion >= 1)
		{
			procedureOutMessage.WriteByte(address.Position);
		}
		procedureOutMessage.WriteMag7Uint(rawValue);
		lock (comm.SyncRoot)
		{
			if (!comm.Disposed)
			{
				comm.SendDeviceMessage(deviceInfo, procedureOutMessage);
			}
		}
	}

	[OneWay]
	private void ReportCommException(string message)
	{
		ExceptionMessageBox.Show(message);
	}

	private void OnParamValChangeMsg(ProcedureInMessage msg)
	{
		ParamAddress paramAddress = new ParamAddress
		{
			ID = (ParamID)msg.ReadUshort()
		};
		if ((int)protocolVersion >= 1)
		{
			paramAddress.Position = msg.ReadByte();
		}
		uint rawValue = msg.ReadMag7Uint();
		if (paramAddress.IsGlobalParam)
		{
			globalParams[paramAddress].RawValue = rawValue;
		}
		else if (currentPreset != null)
		{
			currentPreset.Params[paramAddress].RawValue = rawValue;
		}
	}

	private void OnChangeNotifyMsg(ProcedureInMessage msg)
	{
		DeviceChangeNotifyCode deviceChangeNotifyCode = (DeviceChangeNotifyCode)msg.ReadByte();
		try
		{
			switch (deviceChangeNotifyCode)
			{
			case DeviceChangeNotifyCode.PresetStore:
			{
				byte index7 = msg.ReadByte();
				OnPresetStoreNotify(new PresetLocation(Bank.User, index7));
				break;
			}
			case DeviceChangeNotifyCode.PresetLoad:
			{
				Bank bank7 = (Bank)msg.ReadByte();
				byte index8 = msg.ReadByte();
				OnPresetLoadNotify(new PresetLocation(bank7, index8));
				break;
			}
			case DeviceChangeNotifyCode.PresetLinkablesChange:
				if (currentPreset != null)
				{
					GetLinkableParams((ModifierGroupID)msg.ReadUshort(), CurrentPreset);
				}
				break;
			case DeviceChangeNotifyCode.PresetMoved:
			{
				Bank bank5 = (Bank)msg.ReadByte();
				uint index5 = msg.ReadByte();
				Bank bank6 = (Bank)msg.ReadByte();
				uint index6 = msg.ReadByte();
				OnPresetMoveNotify(new PresetLocation(bank5, index5), new PresetLocation(bank6, index6));
				break;
			}
			case DeviceChangeNotifyCode.ObjectMoved:
			{
				UserDataSection section2 = (UserDataSection)msg.ReadByte();
				Bank bank3 = (Bank)msg.ReadByte();
				uint index3 = msg.ReadUshort();
				Bank bank4 = (Bank)msg.ReadByte();
				uint index4 = msg.ReadUshort();
				OnObjectMoveNotify(section2, new PresetLocation(bank3, index3), new PresetLocation(bank4, index4));
				break;
			}
			case DeviceChangeNotifyCode.ObjectRenamed:
			{
				UserDataSection section = (UserDataSection)msg.ReadByte();
				Bank bank2 = (Bank)msg.ReadByte();
				uint index2 = msg.ReadUshort();
				OnObjectRenameNotify(section, new PresetLocation(bank2, index2));
				break;
			}
			case DeviceChangeNotifyCode.MediaCardPresentChanged:
				MediaCardPresent = msg.ReadByte() > 0;
				break;
			case DeviceChangeNotifyCode.PresetRenamed:
			{
				Bank bank = (Bank)msg.ReadByte();
				uint index = msg.ReadByte();
				OnPresetRenamedNotify(new PresetLocation(bank, index));
				break;
			}
			case DeviceChangeNotifyCode.AllGlobalsChanged:
			case DeviceChangeNotifyCode.PresetIndexTableChanged:
				break;
			}
		}
		catch (DeviceCommException ex)
		{
			MessageBox.Show(ex.Message, "Communication Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		catch (Exception ex2)
		{
			MessageBox.Show(ex2.Message, Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void OnPresetRenamedNotify(PresetLocation targetLocation)
	{
		UpdateModifiedPresetNode(targetLocation);
	}

	private void OnPresetLoadNotify(PresetLocation presetLocation)
	{
		ignorePresetSelect = true;
		try
		{
			deviceLibBranch.SelectedPresetLocation = presetLocation;
			CurrentPresetCore = null;
			OnCurrentPresetChanged();
		}
		finally
		{
			ignorePresetSelect = false;
		}
		currentPresetLocation = presetLocation;
		OnPresetMoved(new PresetMoveEventArgs(presetLocation, PresetLocation.EditBuffer));
	}

	private void OnPresetStoreNotify(PresetLocation presetLocation)
	{
		try
		{
			string name = UpdateModifiedPresetNode(presetLocation).Name;
			if (currentPreset != null)
			{
				currentPreset.Name = name;
				currentPreset.Dirty = false;
			}
			OnPresetMoved(new PresetMoveEventArgs(PresetLocation.EditBuffer, presetLocation));
		}
		catch (DeviceCommException ex)
		{
			MessageBox.Show("Unable to update " + EditorConfiguration.PresetMonikerLC + " name.  " + ex.Message, "Communication Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void OnPresetMoveNotify(PresetLocation sourceLocation, PresetLocation destLocation)
	{
		if (destLocation.Bank == Bank.EditBuffer)
		{
			OnPresetLoadNotify(sourceLocation);
		}
		else if (sourceLocation.Bank == Bank.EditBuffer && destLocation.Bank != Bank.EditBuffer)
		{
			OnPresetStoreNotify(destLocation);
		}
		else
		{
			OnPresetMoved(new PresetMoveEventArgs(sourceLocation, destLocation));
		}
	}

	protected virtual void OnPresetMoved(PresetMoveEventArgs args)
	{
		if (args.Destination.Bank == Bank.User || args.Destination.Bank == Bank.MediaCard)
		{
			try
			{
				UpdateModifiedPresetNode(args.Destination);
			}
			catch (DeviceCommException ex)
			{
				MessageBox.Show("Unable to update " + EditorConfiguration.PresetMonikerLC + " name.  " + ex.Message, "Communication Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		if (this.PresetMoved != null)
		{
			this.PresetMoved(this, args);
		}
	}

	private BankedPresetLibNode UpdateModifiedPresetNode(PresetLocation modifiedLocation)
	{
		ProcedureOutMessage outMsg = new ProcedureOutMessage(CommMsgID.ReqPresetName, new byte[2]
		{
			(byte)modifiedLocation.Bank,
			(byte)modifiedLocation.Index
		});
		ProcedureInMessage procedureInMessage = comm.SendAndReceiveOneDeviceMessage(deviceInfo, outMsg, CommMsgID.RxPresetName, 1000);
		procedureInMessage.ReadPosition = 2;
		BankLibNode bankNode = LibraryNode.GetBankNode(modifiedLocation.Bank);
		string name = procedureInMessage.ReadString().Trim();
		BankedPresetLibNode bankedPresetLibNode = (BankedPresetLibNode)bankNode.Nodes[(int)modifiedLocation.Index];
		bankedPresetLibNode.Name = name;
		return bankedPresetLibNode;
	}

	protected virtual void OnObjectMoveNotify(UserDataSection section, PresetLocation sourceLocation, PresetLocation destLocation)
	{
	}

	protected virtual void OnObjectRenameNotify(UserDataSection section, PresetLocation objectLocation)
	{
	}

	public void GetAllLinkableParams(XPreset targetPreset)
	{
		if (targetPreset.ActiveModifierGroups != null)
		{
			ModifierGroupID[] activeModifierGroups = targetPreset.ActiveModifierGroups;
			foreach (ModifierGroupID modifierGroup in activeModifierGroups)
			{
				GetLinkableParams(modifierGroup, targetPreset);
			}
		}
	}

	private void GetLinkableParams(ModifierGroupID modifierGroup, XPreset targetPreset)
	{
		if (targetPreset.HasModifiers)
		{
			ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.ReqModifierLinkablesList);
			procedureOutMessage.WriteUshort((ushort)modifierGroup);
			ProcedureInMessage rxMsg = comm.SendAndReceiveOneDeviceMessage(deviceInfo, procedureOutMessage, CommMsgID.RxModifierLinkablesList, 5000);
			OnLinkableParamsReceive(rxMsg, targetPreset);
		}
	}

	private void OnLinkableParamsReceive(ProcedureInMessage rxMsg, XPreset targetPreset)
	{
		if (currentPreset != null)
		{
			targetPreset.LoadModifierGroup(rxMsg, protocolVersion);
		}
	}

	protected string GetDataObjectName(UserDataSection section, Bank bank, uint index)
	{
		ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.ReqObjectName);
		procedureOutMessage.WriteByte((byte)section);
		procedureOutMessage.WriteByte((byte)bank);
		procedureOutMessage.WriteUshort((ushort)index);
		ProcedureInMessage procedureInMessage = comm.SendAndReceiveOneDeviceMessage(deviceInfo, procedureOutMessage, CommMsgID.RxObjectName, 1000);
		procedureInMessage.ReadPosition += 4;
		return procedureInMessage.ReadString();
	}

	protected void LoadBank(BankLibNode bankNode)
	{
		Cursor.Current = Cursors.WaitCursor;
		try
		{
			string[] presetBankNames = GetPresetBankNames(bankNode.Bank);
			bankNode.Nodes.Clear();
			bankNode.Nodes.NodeMoved -= BankLibNodeMoved;
			string[] array = presetBankNames;
			foreach (string name in array)
			{
				BankedPresetLibNode bankedPresetLibNode = CreatePresetNode(name);
				bankedPresetLibNode.Opening += PresetOpen;
				bankedPresetLibNode.Selecting += PresetSelect;
				bankNode.Nodes.Add(bankedPresetLibNode);
			}
			bankNode.Nodes.NodeMoved += BankLibNodeMoved;
		}
		catch (DeviceCommException ex)
		{
			MessageBox.Show(ex.Message, "Communication Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	protected virtual BankedPresetLibNode CreatePresetNode(string name)
	{
		return new BankedPresetLibNode(name);
	}

	private void BankLibNodeMoved(object sender, LibNodeMoveEventArgs args)
	{
		BankLibNode bankLibNode = (BankLibNode)args.Node.Parent;
		ArrayList arrayList = new ArrayList(bankLibNode.Nodes.Count);
		for (int i = 0; i < bankLibNode.Nodes.Count; i++)
		{
			arrayList.Add(i);
		}
		object value = arrayList[args.OldIndex];
		arrayList.RemoveAt(args.OldIndex);
		arrayList.Insert(args.NewIndex, value);
		Bank bank = ((BankLibNode)((LibNodeCollection)sender).OwnerNode).Bank;
		SendUserPresetIndexTable(bank, (int[])arrayList.ToArray(typeof(int)));
	}

	public void SendUserPresetIndexTable(Bank bank, int[] newIndexTable)
	{
		using (new Status(StatusMonitor, "Moving presets..."))
		{
			Cursor.Current = Cursors.WaitCursor;
			ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.RxUserPresetIndexTable);
			if ((int)protocolVersion >= 1)
			{
				procedureOutMessage.WriteByte((byte)bank);
			}
			procedureOutMessage.WriteByte((byte)newIndexTable.Length);
			for (int i = 0; i < newIndexTable.Length; i++)
			{
				procedureOutMessage.WriteByte((byte)newIndexTable[i]);
			}
			comm.SendAndReceiveOneDeviceMessage(deviceInfo, procedureOutMessage, CommMsgID.Ack, 10000);
		}
	}

	protected string[] GetPresetBankNames(Bank bank)
	{
		string[] array = null;
		using (new Status(StatusMonitor, "Loading " + EditorConfiguration.PresetMonikerLC + " names..."))
		{
			Cursor.Current = Cursors.WaitCursor;
			ProcedureInMessage procedureInMessage = comm.SendAndReceiveOneDeviceMessage(deviceInfo, new ProcedureOutMessage(CommMsgID.ReqBankPresetNames, new byte[1] { (byte)bank }), CommMsgID.RxBankPresetNames, 3000, null, null);
			procedureInMessage.ReadPosition = 1;
			int num = procedureInMessage.ReadByte();
			array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = procedureInMessage.ReadString().Trim();
			}
			return array;
		}
	}

	protected virtual void OnMediaCardPresentChanged()
	{
	}

	public virtual byte[] GetBulkDump()
	{
		Cursor.Current = Cursors.WaitCursor;
		List<ProcedureInMessage> list = new List<ProcedureInMessage>();
		try
		{
			if (StatusMonitor != null)
			{
				StatusMonitor.PushStatus("Receiving bulk message 1");
			}
			byte[] data = new byte[1];
			ProcedureOutMessage reqMsg = new ProcedureOutMessage(CommMsgID.ReqBulkDump, data);
			CommMsgID[] respIDs = new CommMsgID[9]
			{
				CommMsgID.RxBulkStart,
				CommMsgID.RxGlobalParams,
				CommMsgID.RxBankPresetNames,
				CommMsgID.RxPresetStart,
				CommMsgID.RxPresetParams,
				CommMsgID.RxObject,
				CommMsgID.RxPresetEnd,
				CommMsgID.RxTable,
				CommMsgID.RxBulkEnd
			};
			comm.RequestDeviceMessages(deviceInfo, reqMsg, respIDs, 5000, BulkMessageReceived, list);
		}
		finally
		{
			if (StatusMonitor != null)
			{
				StatusMonitor.PopStatus();
			}
			if (ProgressMonitor != null)
			{
				ProgressMonitor.Position = ProgressMonitor.Max;
			}
			Cursor.Current = Cursors.Default;
		}
		if (list.Count != list.Capacity)
		{
			throw new CommException("Not all expected messages were received.");
		}
		int num = 2;
		foreach (ProcedureInMessage item in list)
		{
			num += 5 + item.DataLength;
		}
		byte[] array = new byte[num];
		MemoryStream memoryStream = null;
		BinaryWriter binaryWriter = null;
		try
		{
			memoryStream = new MemoryStream(array);
			binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write((short)1);
			foreach (ProcedureInMessage item2 in list)
			{
				binaryWriter.Write((byte)item2.ID);
				binaryWriter.Write(item2.DataLength);
				binaryWriter.Write(item2.Data);
			}
			return array;
		}
		finally
		{
			if (binaryWriter != null)
			{
				binaryWriter.Close();
			}
			else
			{
				memoryStream?.Close();
			}
		}
	}

	private void BulkMessageReceived(DeviceInMessage deviceMsg, object token)
	{
		ProcedureInMessage payload = deviceMsg.Payload;
		List<ProcedureInMessage> list = (List<ProcedureInMessage>)token;
		if (StatusMonitor != null)
		{
			StatusMonitor.PopStatus();
		}
		if (payload.ID == CommMsgID.RxBulkStart)
		{
			int num = payload.ReadUshort();
			payload.ReadUint();
			payload.ReadByte();
			if (ProgressMonitor != null)
			{
				ProgressMonitor.Max = num;
			}
			list.Capacity = num + 1;
		}
		list.Add(payload);
		if (StatusMonitor != null)
		{
			StatusMonitor.PushStatus("Receiving bulk message " + list.Count + " of " + list.Capacity + "...");
		}
		if (ProgressMonitor != null)
		{
			ProgressMonitor.Position++;
		}
	}

	public virtual void SendBulkDump(byte[] bulkData)
	{
		Cursor.Current = Cursors.WaitCursor;
		MemoryStream memoryStream = null;
		BinaryReader binaryReader = null;
		try
		{
			memoryStream = new MemoryStream(bulkData);
			binaryReader = new BinaryReader(memoryStream);
			binaryReader.ReadInt16();
			int num = 0;
			int num2;
			while (memoryStream.Position < memoryStream.Length)
			{
				binaryReader.ReadByte();
				num2 = binaryReader.ReadInt32();
				memoryStream.Position += num2;
				num++;
			}
			if (ProgressMonitor != null)
			{
				ProgressMonitor.Max = num;
			}
			int i = 0;
			memoryStream.Position = 2L;
			CommMsgID id;
			byte[] data;
			ProcedureOutMessage outMsg;
			for (; i < num - 1; i++)
			{
				id = (CommMsgID)binaryReader.ReadByte();
				num2 = binaryReader.ReadInt32();
				data = binaryReader.ReadBytes(num2);
				outMsg = new ProcedureOutMessage(id, data);
				comm.SendAndReceiveOneDeviceMessage(deviceInfo, outMsg, CommMsgID.Ack, 2000, "Sending bulk message " + (i + 1) + " of " + num + "...", null);
				if (ProgressMonitor != null)
				{
					ProgressMonitor.Position++;
				}
			}
			id = (CommMsgID)binaryReader.ReadByte();
			num2 = binaryReader.ReadInt32();
			data = binaryReader.ReadBytes(num2);
			outMsg = new ProcedureOutMessage(id, data);
			comm.SendAndReceiveOneDeviceMessage(deviceInfo, outMsg, CommMsgID.Ack, 30000, "Sending bulk message " + i + 1 + " of " + num + "...", "Waiting for presets to be stored...");
			if (ProgressMonitor != null)
			{
				ProgressMonitor.Position++;
			}
			if (ParentDevice != null)
			{
				ParentDevice.OnBulkDumpRestored();
			}
			else
			{
				OnBulkDumpRestored();
			}
		}
		finally
		{
			if (binaryReader != null)
			{
				binaryReader.Close();
			}
			else
			{
				memoryStream?.Close();
			}
			if (ProgressMonitor != null)
			{
				ProgressMonitor.Position = ProgressMonitor.Max;
			}
			Cursor.Current = Cursors.Default;
		}
	}

	internal virtual void OnBulkDumpRestored()
	{
		GetGlobalParams();
		foreach (BankLibNode node in deviceLibBranch.Nodes)
		{
			LoadBank(node);
		}
	}

	protected void GetDeviceConfig()
	{
		Cursor.Current = Cursors.WaitCursor;
		ProcedureInMessage procedureInMessage = comm.SendAndReceiveOneDeviceMessage(deviceInfo, new ProcedureOutMessage(CommMsgID.ReqConfig), CommMsgID.RxConfig, 1000);
		byte msb = procedureInMessage.ReadByte();
		byte lsb = procedureInMessage.ReadByte();
		firmwareVersion = FirmwareVersion.FromBcd(msb, lsb);
		procedureInMessage.ReadPosition = 4;
		protocolVersion = (ProtocolVersion)procedureInMessage.ReadByte();
		Bank bank = (Bank)procedureInMessage.ReadByte();
		uint index = procedureInMessage.ReadByte();
		currentPresetLocation = new PresetLocation(bank, index);
		if ((int)protocolVersion >= 1)
		{
			mediaCardPresent = procedureInMessage.ReadByte() > 0;
		}
	}

	protected void GetGlobalParams()
	{
		Cursor.Current = Cursors.WaitCursor;
		ProcedureInMessage procedureInMessage = comm.SendAndReceiveOneDeviceMessage(deviceInfo, new ProcedureOutMessage(CommMsgID.ReqGlobalParams), CommMsgID.RxGlobalParams, 1500);
		int num = procedureInMessage.ReadUshort();
		for (int i = 0; i < num; i++)
		{
			ParamAddress paramAddress = new ParamAddress
			{
				ID = (ParamID)procedureInMessage.ReadUshort()
			};
			if ((int)protocolVersion >= 1)
			{
				paramAddress.Position = procedureInMessage.ReadByte();
			}
			else
			{
				paramAddress.Position = ParamAddress.PositionUnused;
			}
			uint rawValue = procedureInMessage.ReadMag7Uint();
			globalParams.GetParam(paramAddress).RawValue = rawValue;
		}
	}

	public static PresetLocation GetProtocolEditBufferLocation(ProtocolVersion version)
	{
		if (version == ProtocolVersion.Version0)
		{
			return new PresetLocation(Bank.User, 255);
		}
		return new PresetLocation(Bank.EditBuffer, 0);
	}

	public abstract XPreset CreatePreset(ProcedureInMessage[] msgs, ProtocolVersion protocolVersion);

	public abstract XPreset CreatePreset();

	public virtual XPreset GetPreset(PresetLocation location)
	{
		ProcedureInMessage[] presetMessages = GetPresetMessages(location);
		XPreset xPreset = CreatePreset(presetMessages, protocolVersion);
		GetLinkableParams(ModifierGroupID.Common, xPreset);
		return xPreset;
	}

	public void SetPreset(XPreset preset, PresetLocation location)
	{
		Cursor.Current = Cursors.WaitCursor;
		ProcedureOutMessage[] array = preset.Save(location, protocolVersion);
		try
		{
			if (ProgressMonitor != null)
			{
				ProgressMonitor.Max = array.Length;
			}
			string sendStatusText = "Sending " + EditorConfiguration.PresetMonikerLC + " " + preset.Name + " to the device...";
			for (int i = 0; i < array.Length - 1; i++)
			{
				comm.SendAndReceiveOneDeviceMessage(deviceInfo, array[i], CommMsgID.Ack, 7000, sendStatusText, null);
				if (ProgressMonitor != null)
				{
					ProgressMonitor.Position++;
				}
			}
			if (location.Bank != Bank.EditBuffer)
			{
				sendStatusText = "Waiting for the device to finish storing...";
			}
			comm.SendAndReceiveOneDeviceMessage(deviceInfo, array[array.Length - 1], CommMsgID.Ack, 10000, sendStatusText, null);
			if (ProgressMonitor != null)
			{
				ProgressMonitor.Position++;
			}
			if (location != GetProtocolEditBufferLocation(protocolVersion))
			{
				deviceLibBranch.GetPresetNode(location).Name = preset.Name;
			}
		}
		finally
		{
			if (ProgressMonitor != null)
			{
				ProgressMonitor.Position = ProgressMonitor.Max;
			}
			Cursor.Current = Cursors.Default;
		}
	}

	public void StoreCurrentPreset(string name, Bank bank, uint presetIndex)
	{
		Cursor.Current = Cursors.WaitCursor;
		ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.MovePreset);
		if ((int)protocolVersion >= 1)
		{
			procedureOutMessage.WriteByte(4);
			procedureOutMessage.WriteByte(0);
			procedureOutMessage.WriteByte((byte)bank);
		}
		else if (bank != GetProtocolEditBufferLocation(protocolVersion).Bank)
		{
			throw new ArgumentException("Invalid Bank for this protocol version");
		}
		procedureOutMessage.WriteByte((byte)presetIndex);
		procedureOutMessage.WriteString(name);
		procedureOutMessage.WriteByte(0);
		comm.SendAndReceiveOneDeviceMessage(deviceInfo, procedureOutMessage, CommMsgID.Ack, 10000);
		OnPresetMoved(new PresetMoveEventArgs(PresetLocation.EditBuffer, new PresetLocation(bank, presetIndex)));
		BankLibNode bankNode = LibraryNode.GetBankNode(bank);
		bankNode.Nodes[(int)presetIndex].Name = name;
	}

	public bool IsCurrentPreset(XPreset preset)
	{
		return currentPreset == preset;
	}

	protected void SetCurrentPreset(XPreset preset, bool sendToDevice)
	{
		CurrentPresetCore = preset;
		if (preset != null && sendToDevice)
		{
			SetPreset(preset, GetProtocolEditBufferLocation(protocolVersion));
			GetAllLinkableParams(preset);
		}
		OnCurrentPresetChanged();
	}

	protected virtual void OnCurrentPresetChanged()
	{
		if (this.CurrentPresetChanged != null)
		{
			this.CurrentPresetChanged(this, EventArgs.Empty);
		}
	}

	public virtual void GetCurrentPresetFromDevice()
	{
		ProcedureInMessage[] editBufferPresetMessages = GetEditBufferPresetMessages();
		XPreset xPreset = (CurrentPresetCore = CreatePreset(editBufferPresetMessages, protocolVersion));
		GetAllLinkableParams(xPreset);
		xPreset.ValidateModifierAssignments();
		OnCurrentPresetChanged();
	}

	protected virtual ProcedureInMessage[] GetEditBufferPresetMessages()
	{
		return GetPresetMessages(GetProtocolEditBufferLocation(protocolVersion));
	}

	protected virtual ProcedureInMessage[] GetPresetMessages(PresetLocation location)
	{
		Cursor.Current = Cursors.WaitCursor;
		byte[] data = new byte[2]
		{
			(byte)location.Bank,
			(byte)location.Index
		};
		ProcedureOutMessage reqMsg = new ProcedureOutMessage(CommMsgID.ReqPreset, data);
		CommMsgID[] respIDs = new CommMsgID[3]
		{
			CommMsgID.RxPresetStart,
			CommMsgID.RxPresetParams,
			CommMsgID.RxPresetEnd
		};
		return comm.RequestDeviceMessages(deviceInfo, reqMsg, respIDs, 3, 2000, reportProgress: true);
	}

	public PresetLocation GetDefaultPresetStorageLocation()
	{
		BankLibNode[] writableBankNodes = LibraryNode.GetWritableBankNodes();
		if (writableBankNodes.Length == 0)
		{
			throw new InvalidOperationException("No writable banks available");
		}
		PresetLocation result = new PresetLocation(Bank.User, 0);
		Predicate<BankLibNode> match = (BankLibNode bankNode) => bankNode.Bank == currentPresetLocation.Bank;
		if (Array.Exists(writableBankNodes, match))
		{
			return currentPresetLocation;
		}
		return result;
	}

	private void PresetNodeSelect(object sender, EventArgs args)
	{
		if (ignorePresetSelect)
		{
			return;
		}
		try
		{
			Cursor.Current = Cursors.WaitCursor;
			BankedPresetLibNode bankedPresetLibNode = (BankedPresetLibNode)sender;
			BankLibNode bankLibNode = (BankLibNode)bankedPresetLibNode.Parent;
			CurrentPresetLocation = new PresetLocation(bankLibNode.Bank, (uint)bankedPresetLibNode.Index);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Preset Selection Failed", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
			Cursor.Current = Cursors.Default;
		}
	}

	private void PresetNodeOpen(object sender, EventArgs args)
	{
		if (this.LibraryPresetOpening != null)
		{
			BankedPresetLibNode bankedPresetLibNode = (BankedPresetLibNode)sender;
			this.LibraryPresetOpening(this, new PresetEventArgs(bankedPresetLibNode.Location));
		}
	}

	private void BankPresetReplaced(object sender, LibNodeSetEventArgs e)
	{
		SetPreset((XPreset)e.NewNode.GetNodeData(), ((BankedPresetLibNode)e.NewNode).Location);
	}

	protected void BankPresetRenamed(object sender, EventArgs e)
	{
		LibNodeBase libNodeBase = (LibNodeBase)sender;
		PresetLocation presetLocation = new PresetLocation(((BankLibNode)libNodeBase.Parent).Bank, (uint)libNodeBase.Index);
		SendPresetRename(presetLocation, libNodeBase.Name);
	}

	protected void CurrentPresetRenamed(object sender, EventArgs e)
	{
		SendPresetRename(GetProtocolEditBufferLocation(Protocol), currentPreset.Name);
	}

	protected void SendPresetRename(PresetLocation presetLocation, string name)
	{
		if (name != null && name.Length > maxPresetNameLength)
		{
			throw new ArgumentException("Name exceeds the maximum length of " + maxPresetNameLength + " characters");
		}
		try
		{
			Cursor.Current = Cursors.WaitCursor;
			ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.RxPresetName);
			procedureOutMessage.WriteByte((byte)presetLocation.Bank);
			procedureOutMessage.WriteByte((byte)presetLocation.Index);
			procedureOutMessage.WriteString(name);
			comm.SendAndReceiveOneDeviceMessage(deviceInfo, procedureOutMessage, CommMsgID.Ack, 10000);
		}
		catch (DeviceCommException ex)
		{
			MessageBox.Show("Unable to rename " + EditorConfiguration.PresetMonikerLC + " on the device.  " + ex.Message, "Communication Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
			Cursor.Current = Cursors.Default;
		}
	}

	public void ShowViews()
	{
		throw new InvalidOperationException("Method unimplemented");
	}

	public IView CreateView(Type viewType, Control parent, Form mdiParent)
	{
		IView view = null;
		int num = views.FindViewType(0, viewType);
		if (num >= 0)
		{
			view = views[num];
		}
		else
		{
			ConstructorInfo constructor = viewType.GetConstructor(new Type[1] { typeof(XDevice) });
			if (constructor == null)
			{
				throw new Exception(string.Concat("The IView-derived class ", viewType, " must have a constructor that takes a XDevice parameter"));
			}
			view = (IView)constructor.Invoke(new object[1] { this });
			view.Activated += view_Activated;
			view.Deactivate += view_Deactivate;
			view.Closed += view_Closed;
			view.Parent = parent;
			if (mdiParent != null)
			{
				((Form)view).MdiParent = mdiParent;
			}
			views.Add(view);
			view.Synchronize(null, initial: true);
			if (this.ViewCreated != null)
			{
				this.ViewCreated(this, new ViewEventArgs(view));
			}
		}
		return view;
	}

	private void view_Activated(object sender, EventArgs e)
	{
		if (this.ViewActivated != null)
		{
			this.ViewActivated(this, new ViewEventArgs((IView)sender));
		}
	}

	private void view_Deactivate(object sender, EventArgs e)
	{
		if (this.ViewDeactivate != null)
		{
			this.ViewDeactivate(this, new ViewEventArgs((IView)sender));
		}
	}

	private void view_Closed(object sender, EventArgs e)
	{
		IView view = (IView)sender;
		if (this.ViewClosed != null)
		{
			this.ViewClosed(this, new ViewEventArgs(view));
		}
		views.Remove(view);
		view.Activated -= view_Activated;
		view.Deactivate -= view_Deactivate;
		view.Closed -= view_Closed;
	}

	public void SetPhysicalDeviceInstanceName(string name)
	{
		using (Cursor.Current = Cursors.WaitCursor)
		{
			ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.RxObjectName);
			UserDataSection val = UserDataSection.PhysicalDeviceName;
			procedureOutMessage.WriteByte((byte)val);
			procedureOutMessage.WriteByte(0);
			procedureOutMessage.WriteUshort(0);
			procedureOutMessage.WriteString(name);
			comm.SendAndReceiveOneDeviceMessage(deviceInfo, procedureOutMessage, CommMsgID.Ack, 1000);
		}
	}

	public override string ToString()
	{
		return Name + " (" + deviceInfo.InstanceName + "), version " + firmwareVersion.ToString();
	}
}
