using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Hmg.Comm;
using Hmg.Device.Library;

namespace Hmg.Device.Gnx;

public abstract class GenetxDevice : XDevice
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct GenetxCommTimeouts
	{
		public const int WaitGenetxModelRequest = 2000;

		public const int WaitPresetRequest = 2000;

		public const int WaitGenetxModelMove = 1000;

		public const int WaitGenetxModelReceive = 1000;

		public const int WaitGenetxNamesRequest = 2000;
	}

	private const int PresetMessageCount = 7;

	private BankLibNode userAmpModelBankNode;

	private BankLibNode userCabModelBankNode;

	private GenetxVersion genetxVersion;

	public BankLibNode UserAmpModelBankNode => userAmpModelBankNode;

	public BankLibNode UserCabModelBankNode => userCabModelBankNode;

	public GenetxVersion GenetxVersion => genetxVersion;

	public GenetxDevice(CommManager comm, PhysicalDevice parentDevice, VirtualDeviceInfo info, string deviceName, int numGlobalParams, int maxPresetNameLength, Image icon, GenetxVersion genetxVersion)
		: base(comm, parentDevice, info, deviceName, numGlobalParams, maxPresetNameLength, icon)
	{
		userAmpModelBankNode = new BankLibNode("User Amp Models", Bank.User);
		userCabModelBankNode = new BankLibNode("User Cabinet Models", Bank.User);
		this.genetxVersion = genetxVersion;
		LoadUserModelBank(GenetxModelType.Amp, userAmpModelBankNode);
		LoadUserModelBank(GenetxModelType.Cabinet, userCabModelBankNode);
	}

	protected override ProcedureInMessage[] GetPresetMessages(PresetLocation location)
	{
		Cursor.Current = Cursors.WaitCursor;
		byte[] data = new byte[2]
		{
			(byte)location.Bank,
			(byte)location.Index
		};
		ProcedureOutMessage reqMsg = new ProcedureOutMessage(CommMsgID.ReqPreset, data);
		CommMsgID[] respIDs = new CommMsgID[4]
		{
			CommMsgID.RxPresetStart,
			CommMsgID.RxPresetParams,
			CommMsgID.RxObject,
			CommMsgID.RxPresetEnd
		};
		try
		{
			return base.CommManager.RequestDeviceMessages(base.DeviceInfo, reqMsg, respIDs, 7, 2000, reportProgress: true);
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	protected override ProcedureInMessage[] GetEditBufferPresetMessages()
	{
		Cursor.Current = Cursors.WaitCursor;
		PresetLocation protocolEditBufferLocation = XDevice.GetProtocolEditBufferLocation(base.Protocol);
		byte[] data = new byte[2]
		{
			(byte)protocolEditBufferLocation.Bank,
			(byte)protocolEditBufferLocation.Index
		};
		ProcedureOutMessage reqMsg = new ProcedureOutMessage(CommMsgID.ReqPreset, data);
		CommMsgID[] respIDs = new CommMsgID[11]
		{
			CommMsgID.RxPresetStart,
			CommMsgID.RxPresetParams,
			CommMsgID.RxObject,
			CommMsgID.RxObject,
			CommMsgID.RxObject,
			CommMsgID.RxObject,
			CommMsgID.RxObject,
			CommMsgID.RxObject,
			CommMsgID.RxObject,
			CommMsgID.RxObject,
			CommMsgID.RxPresetEnd
		};
		return base.CommManager.RequestDeviceMessages(base.DeviceInfo, reqMsg, respIDs, 11, 2000, reportProgress: true);
	}

	public void StoreActiveGenetxModel(GenetxModelType modelType, string name, Bank bank, uint location)
	{
		Cursor.Current = Cursors.WaitCursor;
		ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.MoveObject);
		UserDataSection dataSectionFromTypeAndVersion = GenetxModel.GetDataSectionFromTypeAndVersion(modelType, genetxVersion);
		procedureOutMessage.WriteByte((byte)dataSectionFromTypeAndVersion);
		procedureOutMessage.WriteByte(4);
		procedureOutMessage.WriteUshort(4);
		procedureOutMessage.WriteByte((byte)bank);
		procedureOutMessage.WriteUshort((ushort)location);
		procedureOutMessage.WriteString(name);
		base.CommManager.SendAndReceiveOneDeviceMessage(base.DeviceInfo, procedureOutMessage, CommMsgID.Ack, 1000);
		if (modelType == GenetxModelType.Amp)
		{
			UserAmpModelBankNode.Nodes[(int)location].Name = name;
		}
		else
		{
			UserCabModelBankNode.Nodes[(int)location].Name = name;
		}
	}

	public void SaveActiveCab(string fileName)
	{
		Cursor.Current = Cursors.WaitCursor;
		Stream stream = null;
		try
		{
			stream = new FileStream(fileName, FileMode.Create);
			GenetxModel editBufferGenetxModel = GetEditBufferGenetxModel(GenetxModelType.Cabinet, SecondaryAmpChannel.Active);
			string name = CreateGenetxModelName(fileName);
			editBufferGenetxModel.Name = name;
			editBufferGenetxModel.Save(stream);
		}
		finally
		{
			stream?.Close();
		}
	}

	public void SaveActiveAmpCab(string fileName)
	{
		Cursor.Current = Cursors.WaitCursor;
		Stream stream = null;
		try
		{
			stream = new FileStream(fileName, FileMode.Create);
			GenetxModel editBufferGenetxModel = GetEditBufferGenetxModel(GenetxModelType.Amp, SecondaryAmpChannel.Active);
			GenetxModel editBufferGenetxModel2 = GetEditBufferGenetxModel(GenetxModelType.Cabinet, SecondaryAmpChannel.Active);
			string name = (editBufferGenetxModel.Name = CreateGenetxModelName(fileName));
			editBufferGenetxModel2.Name = name;
			editBufferGenetxModel.Save(stream);
			editBufferGenetxModel2.Save(stream);
		}
		finally
		{
			stream?.Close();
		}
	}

	private static string CreateGenetxModelName(string fileName)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
		return fileNameWithoutExtension.Substring(0, Math.Min(10, fileNameWithoutExtension.Length));
	}

	public void SetEditBufferGenetxModel(GenetxModel model, SecondaryAmpChannel channel)
	{
		Cursor.Current = Cursors.WaitCursor;
		model.Channel = channel;
		ProcedureOutMessage outMsg = model.Save(base.Protocol);
		base.CommManager.SendAndReceiveOneDeviceMessage(base.DeviceInfo, outMsg, CommMsgID.Ack, 1000, "Sending GeNetX model...", null);
	}

	public GenetxModel GetEditBufferGenetxModel(GenetxModelType modelType, SecondaryAmpChannel channel)
	{
		Cursor.Current = Cursors.WaitCursor;
		ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.ReqObject);
		UserDataSection dataSectionFromTypeAndVersion = GenetxModel.GetDataSectionFromTypeAndVersion(modelType, genetxVersion);
		procedureOutMessage.WriteByte((byte)dataSectionFromTypeAndVersion);
		procedureOutMessage.WriteByte(4);
		procedureOutMessage.WriteUshort((ushort)channel);
		ProcedureInMessage genetxMsg = base.CommManager.SendAndReceiveOneDeviceMessage(base.DeviceInfo, procedureOutMessage, CommMsgID.RxObject, 2000, "Synchronizing GeNetX models...", null);
		GenetxModel genetxModel = new GenetxModel();
		genetxModel.Load(genetxMsg, base.Protocol);
		Cursor.Current = Cursors.Default;
		return genetxModel;
	}

	public void LoadUserModelBank(GenetxModelType modelType, BankLibNode bankNode)
	{
		Cursor.Current = Cursors.WaitCursor;
		ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.ReqObjectNames);
		UserDataSection dataSectionFromTypeAndVersion = GenetxModel.GetDataSectionFromTypeAndVersion(modelType, genetxVersion);
		procedureOutMessage.WriteByte((byte)dataSectionFromTypeAndVersion);
		procedureOutMessage.WriteByte(1);
		ProcedureInMessage procedureInMessage = base.CommManager.SendAndReceiveOneDeviceMessage(base.DeviceInfo, procedureOutMessage, CommMsgID.RxObjectNames, 2000, "Receiving GeNetX model names...", null);
		UserDataSection userDataSection = (UserDataSection)procedureInMessage.ReadByte();
		if (userDataSection != dataSectionFromTypeAndVersion)
		{
			throw new CommTransportException("Invalid data section received from device");
		}
		if (procedureInMessage.ReadByte() != 1)
		{
			throw new CommTransportException("Invalid bank received from device");
		}
		ushort num = procedureInMessage.ReadUshort();
		bankNode.Nodes.Clear();
		for (int i = 0; i < num; i++)
		{
			string name = procedureInMessage.ReadString().Trim();
			bankNode.Nodes.Add(new GenetxModelLibNode(name, 10));
		}
	}

	protected override void OnObjectMoveNotify(UserDataSection section, PresetLocation sourceLocation, PresetLocation destLocation)
	{
		base.OnObjectMoveNotify(section, sourceLocation, destLocation);
		if ((GenetxModel.IsDataSectionModelType(section, GenetxModelType.Amp) || GenetxModel.IsDataSectionModelType(section, GenetxModelType.Cabinet)) && destLocation.Bank == Bank.User)
		{
			UpdateUserModelName(section, destLocation.Index);
		}
	}

	protected override void OnObjectRenameNotify(UserDataSection section, PresetLocation objectLocation)
	{
		base.OnObjectRenameNotify(section, objectLocation);
		if ((GenetxModel.IsDataSectionModelType(section, GenetxModelType.Amp) || GenetxModel.IsDataSectionModelType(section, GenetxModelType.Cabinet)) && objectLocation.Bank == Bank.User)
		{
			UpdateUserModelName(section, objectLocation.Index);
		}
	}

	private void UpdateUserModelName(UserDataSection section, uint index)
	{
		switch (GenetxModel.GetModelTypeFromDataSection(section))
		{
		case GenetxModelType.Amp:
			UserAmpModelBankNode.Nodes[(int)index].Name = GetDataObjectName(section, Bank.User, index);
			break;
		case GenetxModelType.Cabinet:
			UserCabModelBankNode.Nodes[(int)index].Name = GetDataObjectName(section, Bank.User, index);
			break;
		default:
			throw new ArgumentException();
		}
	}

	internal override void OnBulkDumpRestored()
	{
		base.OnBulkDumpRestored();
		LoadUserModelBank(GenetxModelType.Amp, userAmpModelBankNode);
		LoadUserModelBank(GenetxModelType.Cabinet, userCabModelBankNode);
	}
}
