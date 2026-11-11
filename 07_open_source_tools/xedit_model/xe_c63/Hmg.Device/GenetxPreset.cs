using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Xml;
using Hmg.Comm;
using Hmg.Device.Gnx;
using Hmg.Device.Library;
using Hmg.Parameter;

namespace Hmg.Device;

public abstract class GenetxPreset : XPreset
{
	public sealed class WeakEventHandler : WeakReference
	{
		private MethodInfo targetMethod;

		public WeakEventHandler(GenetxPreset target, MethodInfo targetMethod)
			: base(target)
		{
			this.targetMethod = targetMethod;
		}

		public void HandleIt(object sender, EventArgs args)
		{
			GenetxPreset genetxPreset = (GenetxPreset)Target;
			if (genetxPreset != null)
			{
				targetMethod.Invoke(genetxPreset, new object[2] { sender, args });
			}
		}

		~WeakEventHandler()
		{
		}
	}

	protected const int GenetxMessageCount = 4;

	protected const int GenetxMessageWithCustomCount = 8;

	private GenetxModel[] amps;

	private GenetxModel[] cabs;

	private GenetxModel[] customAmps;

	private GenetxModel[] customCabs;

	private GenetxDevice device;

	public GenetxVersion GenetxVersion => device.GenetxVersion;

	public GenetxModel AmpModelChannel1
	{
		get
		{
			return amps[0];
		}
		set
		{
			amps[0] = value;
		}
	}

	public GenetxModel AmpModelChannel2
	{
		get
		{
			return amps[1];
		}
		set
		{
			amps[1] = value;
		}
	}

	public GenetxModel CabModelChannel1
	{
		get
		{
			return cabs[0];
		}
		set
		{
			cabs[0] = value;
		}
	}

	public GenetxModel CabModelChannel2
	{
		get
		{
			return cabs[1];
		}
		set
		{
			cabs[1] = value;
		}
	}

	public override bool HasModifiers => true;

	public GenetxPreset(int paramsHashSize, int maxNameLength, GenetxDevice device)
		: base(paramsHashSize, maxNameLength, "http://www.digitech.com")
	{
		amps = new GenetxModel[2];
		cabs = new GenetxModel[2];
		customAmps = new GenetxModel[2];
		customCabs = new GenetxModel[2];
		this.device = device;
		if (device != null)
		{
			WeakEventHandler weakEventHandler = new WeakEventHandler(this, typeof(GenetxPreset).GetMethod("UserAmpModelBankNode_PresetNameChanged", BindingFlags.Instance | BindingFlags.NonPublic));
			WeakEventHandler weakEventHandler2 = new WeakEventHandler(this, typeof(GenetxPreset).GetMethod("UserCabModelBankNode_PresetNameChanged", BindingFlags.Instance | BindingFlags.NonPublic));
			device.UserAmpModelBankNode.PresetNameChanged += weakEventHandler.HandleIt;
			device.UserCabModelBankNode.PresetNameChanged += weakEventHandler2.HandleIt;
		}
	}

	~GenetxPreset()
	{
	}

	protected override void SaveExtendedData(XmlWriter writer)
	{
		base.SaveExtendedData(writer);
		writer.WriteStartElement("Genetx");
		amps[0].Save(writer);
		amps[1].Save(writer);
		cabs[0].Save(writer);
		cabs[1].Save(writer);
		writer.WriteEndElement();
	}

	protected override void LoadExtendedData(XmlNodeReader nodeReader, decimal schemaVersion)
	{
		base.LoadExtendedData(nodeReader, schemaVersion);
		nodeReader.ReadStartElement("Genetx");
		LoadGenetxModel(nodeReader, schemaVersion);
		LoadGenetxModel(nodeReader, schemaVersion);
		LoadGenetxModel(nodeReader, schemaVersion);
		LoadGenetxModel(nodeReader, schemaVersion);
		CreateDefaultCustomModels();
		nodeReader.ReadEndElement();
	}

	protected void LoadGenetxModel(XmlNodeReader nodeReader, decimal schemaVersion)
	{
		GenetxModel genetxModel = new GenetxModel();
		genetxModel.Load(nodeReader, schemaVersion);
		AssignGenetxModel(genetxModel);
		if (genetxModel.Custom)
		{
			OnCustomModelLoaded(genetxModel, imported: false);
		}
	}

	public override ProcedureOutMessage[] Save(PresetLocation location, ProtocolVersion protocolVersion)
	{
		PresetLocation protocolEditBufferLocation = XDevice.GetProtocolEditBufferLocation(protocolVersion);
		if (location == protocolEditBufferLocation)
		{
			return new ProcedureOutMessage[11]
			{
				BuildPresetStartMessage(location, protocolVersion, 10),
				BuildParamsMessage(protocolVersion),
				amps[0].Save(protocolVersion),
				amps[1].Save(protocolVersion),
				cabs[0].Save(protocolVersion),
				cabs[1].Save(protocolVersion),
				customAmps[0].Save(protocolVersion),
				customAmps[1].Save(protocolVersion),
				customCabs[0].Save(protocolVersion),
				customCabs[1].Save(protocolVersion),
				BuildPresetEndMessage(protocolVersion)
			};
		}
		return new ProcedureOutMessage[7]
		{
			BuildPresetStartMessage(location, protocolVersion, 6),
			BuildParamsMessage(protocolVersion),
			amps[0].Save(protocolVersion),
			amps[1].Save(protocolVersion),
			cabs[0].Save(protocolVersion),
			cabs[1].Save(protocolVersion),
			BuildPresetEndMessage(protocolVersion)
		};
	}

	protected override bool LoadExtendedData(ProcedureInMessage[] extMsgs, ProtocolVersion protocolVersion)
	{
		base.LoadExtendedData(extMsgs, protocolVersion);
		if (extMsgs.Length != 4 && extMsgs.Length != 8)
		{
			throw new ArgumentException("Invalid GeNetX message count: " + extMsgs.Length);
		}
		LoadGenetxModel(extMsgs[0], protocolVersion);
		LoadGenetxModel(extMsgs[1], protocolVersion);
		LoadGenetxModel(extMsgs[2], protocolVersion);
		LoadGenetxModel(extMsgs[3], protocolVersion);
		if (extMsgs.Length == 8)
		{
			LoadGenetxModel(extMsgs[4], protocolVersion);
			LoadGenetxModel(extMsgs[5], protocolVersion);
			LoadGenetxModel(extMsgs[6], protocolVersion);
			LoadGenetxModel(extMsgs[7], protocolVersion);
		}
		else
		{
			CreateDefaultCustomModels();
		}
		return true;
	}

	private void CreateDefaultCustomModels()
	{
		customAmps[0] = (GenetxModel)amps[0].Clone();
		customAmps[0].Channel = SecondaryAmpChannel.CustomChannel1;
		customAmps[1] = (GenetxModel)amps[1].Clone();
		customAmps[1].Channel = SecondaryAmpChannel.CustomChannel2;
		customCabs[0] = (GenetxModel)cabs[0].Clone();
		customCabs[0].Channel = SecondaryAmpChannel.CustomChannel1;
		customCabs[1] = (GenetxModel)cabs[1].Clone();
		customCabs[1].Channel = SecondaryAmpChannel.CustomChannel2;
		OnCustomModelLoaded(customAmps[0], imported: false);
		OnCustomModelLoaded(customAmps[1], imported: false);
		OnCustomModelLoaded(customCabs[0], imported: false);
		OnCustomModelLoaded(customCabs[1], imported: false);
	}

	protected void LoadGenetxModel(ProcedureInMessage genetxModelMsg, ProtocolVersion version)
	{
		GenetxModel genetxModel = new GenetxModel();
		genetxModel.Load(genetxModelMsg, version);
		AssignGenetxModel(genetxModel);
		if (genetxModel.Custom)
		{
			OnCustomModelLoaded(genetxModel, imported: false);
		}
	}

	public void LoadCustomAmpCab(string fileName, PrimaryAmpChannel channel)
	{
		Cursor.Current = Cursors.WaitCursor;
		Stream stream = null;
		try
		{
			stream = new FileStream(fileName, FileMode.Open);
			GenetxModel genetxModel = new GenetxModel();
			genetxModel.Load(stream);
			GenetxModel genetxModel2 = new GenetxModel();
			genetxModel2.Load(stream);
			SecondaryAmpChannel channel2 = ((channel != PrimaryAmpChannel.Channel1) ? SecondaryAmpChannel.CustomChannel2 : SecondaryAmpChannel.CustomChannel1);
			if (device != null)
			{
				device.SetEditBufferGenetxModel(genetxModel, channel2);
				device.SetEditBufferGenetxModel(genetxModel2, channel2);
			}
			OnCustomModelLoaded(genetxModel, imported: true);
			OnCustomModelLoaded(genetxModel2, imported: true);
		}
		finally
		{
			stream?.Close();
		}
	}

	public virtual void OnCustomModelLoaded(GenetxModel model, bool imported)
	{
	}

	public void LoadCustomCab(string fileName, PrimaryAmpChannel channel)
	{
		Cursor.Current = Cursors.WaitCursor;
		Stream stream = null;
		try
		{
			stream = new FileStream(fileName, FileMode.Open);
			GenetxModel genetxModel = new GenetxModel();
			genetxModel.Load(stream);
			if (device != null)
			{
				device.SetEditBufferGenetxModel(genetxModel, (SecondaryAmpChannel)channel);
			}
			OnCustomModelLoaded(genetxModel, imported: true);
		}
		finally
		{
			stream?.Close();
		}
	}

	private void AssignGenetxModel(GenetxModel model)
	{
		if (model.Channel == SecondaryAmpChannel.Active)
		{
			throw new ArgumentException();
		}
		int num = 0;
		if (model.Channel == SecondaryAmpChannel.Channel2 || model.Channel == SecondaryAmpChannel.CustomChannel2)
		{
			num = 1;
		}
		if (model.ModelType == GenetxModelType.Amp)
		{
			if (model.Custom)
			{
				customAmps[num] = model;
			}
			else
			{
				amps[num] = model;
			}
		}
		else if (model.Custom)
		{
			customCabs[num] = model;
		}
		else
		{
			cabs[num] = model;
		}
	}

	public abstract Param GetGenetxModelTypeParam(GenetxModelType modelType, PrimaryAmpChannel channel);

	private void Chan1AmpTypeChanged(object sender, EventArgs args)
	{
		UpdateGenetxModelFromDevice(ref amps[0]);
	}

	private void Chan2AmpTypeChanged(object sender, EventArgs args)
	{
		UpdateGenetxModelFromDevice(ref amps[1]);
	}

	private void Chan1CabTypeChanged(object sender, EventArgs args)
	{
		UpdateGenetxModelFromDevice(ref cabs[0]);
	}

	private void Chan2CabTypeChanged(object sender, EventArgs args)
	{
		UpdateGenetxModelFromDevice(ref cabs[1]);
	}

	private void UpdateGenetxModelFromDevice(ref GenetxModel model)
	{
		if (device == null)
		{
			throw new InvalidOperationException("Unable to get GeNetX data. No device specified.");
		}
		try
		{
			model = device.GetEditBufferGenetxModel(model.ModelType, model.Channel);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "GeNetX Synchronization Failure", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	protected override void OnLoaded()
	{
		Param genetxModelTypeParam = GetGenetxModelTypeParam(GenetxModelType.Amp, PrimaryAmpChannel.Channel1);
		genetxModelTypeParam.ValueChanged += Chan1AmpTypeChanged;
		genetxModelTypeParam = GetGenetxModelTypeParam(GenetxModelType.Amp, PrimaryAmpChannel.Channel2);
		genetxModelTypeParam.ValueChanged += Chan2AmpTypeChanged;
		genetxModelTypeParam = GetGenetxModelTypeParam(GenetxModelType.Cabinet, PrimaryAmpChannel.Channel1);
		genetxModelTypeParam.ValueChanged += Chan1CabTypeChanged;
		genetxModelTypeParam = GetGenetxModelTypeParam(GenetxModelType.Cabinet, PrimaryAmpChannel.Channel2);
		genetxModelTypeParam.ValueChanged += Chan2CabTypeChanged;
	}

	public override void Copy(XPreset src)
	{
		if (!(src is GenetxPreset genetxPreset))
		{
			throw new InvalidOperationException("A type mismatch occurred during preset copying");
		}
		base.Copy(src);
		if (genetxPreset.amps[0] != null)
		{
			amps[0] = (GenetxModel)genetxPreset.amps[0].Clone();
		}
		if (genetxPreset.amps[1] != null)
		{
			amps[1] = (GenetxModel)genetxPreset.amps[1].Clone();
		}
		if (genetxPreset.cabs[0] != null)
		{
			cabs[0] = (GenetxModel)genetxPreset.cabs[0].Clone();
		}
		if (genetxPreset.cabs[1] != null)
		{
			cabs[1] = (GenetxModel)genetxPreset.cabs[1].Clone();
		}
		if (genetxPreset.customAmps[0] != null)
		{
			customAmps[0] = (GenetxModel)genetxPreset.customAmps[0].Clone();
		}
		if (genetxPreset.customAmps[1] != null)
		{
			customAmps[1] = (GenetxModel)genetxPreset.customAmps[1].Clone();
		}
		if (genetxPreset.customCabs[0] != null)
		{
			customCabs[0] = (GenetxModel)genetxPreset.customCabs[0].Clone();
		}
		if (genetxPreset.customCabs[1] != null)
		{
			customCabs[1] = (GenetxModel)genetxPreset.customCabs[1].Clone();
		}
		device = genetxPreset.device;
	}

	protected virtual void OnGlobalUserModelNameChanged(GenetxModelType modelType, int index, string name)
	{
	}

	private void UserAmpModelBankNode_PresetNameChanged(object sender, EventArgs e)
	{
		LibNodeBase libNodeBase = (LibNodeBase)sender;
		OnGlobalUserModelNameChanged(GenetxModelType.Amp, libNodeBase.Index, libNodeBase.Name);
	}

	private void UserCabModelBankNode_PresetNameChanged(object sender, EventArgs e)
	{
		LibNodeBase libNodeBase = (LibNodeBase)sender;
		OnGlobalUserModelNameChanged(GenetxModelType.Cabinet, libNodeBase.Index, libNodeBase.Name);
	}
}
