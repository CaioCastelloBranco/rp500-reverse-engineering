using System;
using System.Text;
using System.Xml;
using Hmg.Comm;
using Hmg.Effect;
using Hmg.Parameter;
using Hmg.Windows.Framework;

namespace Hmg.Device;

public abstract class XPreset
{
	public const byte Version0EditBuffPresetNum = byte.MaxValue;

	private readonly int maxNameLen;

	private ParamCollection presetParams;

	private string name = "UNTTLD";

	private string xmlNamespaceUri;

	private bool dirty;

	private bool lockoutParamDirty;

	private ParamCollectionParamEventHandler paramValChangedHandler;

	public ParamCollection Params => presetParams;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (name != null && name.Length > maxNameLen)
			{
				throw new ArgumentException("Preset name exceeds maximum length");
			}
			if (!(name == value))
			{
				name = value;
				OnNameChanged();
				Dirty = true;
			}
		}
	}

	public int MaxNameLength => maxNameLen;

	public bool Dirty
	{
		get
		{
			return dirty;
		}
		set
		{
			if (dirty != value)
			{
				dirty = value;
				OnDirtyChanged();
			}
			OnDirtySet();
		}
	}

	protected virtual decimal PresetSchemaVersion => 1.2m;

	public virtual ModifierGroupID[] ActiveModifierGroups => new ModifierGroupID[1] { ModifierGroupID.Common };

	public abstract bool HasModifiers { get; }

	public event EventHandler DirtyChanged;

	public event EventHandler DirtySet;

	public event EventHandler NameChanged;

	public XPreset(int paramsHashSize, int maxNameLength, string xmlNamespaceUri)
	{
		presetParams = new ParamCollection(paramsHashSize);
		paramValChangedHandler = ParamValChanged;
		presetParams.ParamValChanged += paramValChangedHandler;
		maxNameLen = maxNameLength;
		this.xmlNamespaceUri = xmlNamespaceUri;
	}

	public virtual void OnNameChanged()
	{
		if (this.NameChanged != null)
		{
			this.NameChanged(this, EventArgs.Empty);
		}
	}

	public virtual void Load(ProcedureInMessage[] presetMsgs, ProtocolVersion protocolVersion)
	{
		if (presetMsgs.Length < 3)
		{
			throw new ArgumentException("Invalid " + EditorConfiguration.PresetMonikerLC + " message count: " + presetMsgs.Length);
		}
		LoadPresetStart(presetMsgs[0], protocolVersion);
		LoadParams(presetMsgs[1], protocolVersion);
		int num = presetMsgs.Length - 3;
		if (num > 0)
		{
			ProcedureInMessage[] array = new ProcedureInMessage[num];
			Array.Copy(presetMsgs, 2, array, 0, num);
			LoadExtendedData(array, protocolVersion);
		}
		LoadPresetEnd(presetMsgs[presetMsgs.Length - 1], protocolVersion);
		OnLoaded();
	}

	protected virtual void LoadPresetStart(ProcedureInMessage startMsg, ProtocolVersion protocolVersion)
	{
		startMsg.ReadPosition += 2;
		name = startMsg.ReadString().Trim();
		Dirty = startMsg.ReadByte() > 0;
	}

	protected virtual void LoadParams(ProcedureInMessage paramsMsg, ProtocolVersion protocolVersion)
	{
		presetParams.ParamValChanged -= paramValChangedHandler;
		StringBuilder stringBuilder = new StringBuilder(1028);
		try
		{
			int num = paramsMsg.ReadUshort();
			for (int i = 0; i < num; i++)
			{
				ParamAddress paramAddress = new ParamAddress
				{
					ID = (ParamID)paramsMsg.ReadUshort()
				};
				if ((int)protocolVersion >= 1)
				{
					paramAddress.Position = paramsMsg.ReadByte();
				}
				else
				{
					paramAddress.Position = ParamAddress.PositionUnused;
				}
				uint rawValue = paramsMsg.ReadMag7Uint();
				Param param = null;
				try
				{
					param = presetParams.GetParam(paramAddress);
					param.RawValue = rawValue;
				}
				catch (Exception ex)
				{
					stringBuilder.Append(string.Concat("BAD PARAM: ", paramAddress, " -- ", ex.Message, "\n"));
				}
			}
			if (stringBuilder.Length > 0)
			{
				ExceptionMessageBox.Show(stringBuilder.ToString());
			}
		}
		finally
		{
			presetParams.ParamValChanged += paramValChangedHandler;
		}
	}

	protected virtual bool LoadExtendedData(ProcedureInMessage[] extMsgs, ProtocolVersion protocolVersion)
	{
		return false;
	}

	protected virtual void LoadPresetEnd(ProcedureInMessage endMsg, ProtocolVersion protocolVersion)
	{
	}

	public virtual ProcedureOutMessage[] Save(PresetLocation location, ProtocolVersion protocolVersion)
	{
		ProcedureOutMessage[] array = BuildExtendedDataMessages(protocolVersion);
		ProcedureOutMessage[] array2 = new ProcedureOutMessage[3 + array.Length];
		array.CopyTo(array2, 2);
		int numSubsequentMsgs = array2.Length - 1;
		array2[0] = BuildPresetStartMessage(location, protocolVersion, numSubsequentMsgs);
		array2[1] = BuildParamsMessage(protocolVersion);
		array2[array2.Length - 1] = BuildPresetEndMessage(protocolVersion);
		return array2;
	}

	protected virtual ProcedureOutMessage BuildPresetStartMessage(PresetLocation location, ProtocolVersion protocolVersion, int numSubsequentMsgs)
	{
		ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.RxPresetStart);
		if (protocolVersion == ProtocolVersion.Version0 && location.Bank == Bank.EditBuffer)
		{
			procedureOutMessage.WriteByte(1);
			procedureOutMessage.WriteByte(byte.MaxValue);
		}
		else
		{
			procedureOutMessage.WriteByte((byte)location.Bank);
			procedureOutMessage.WriteByte((byte)location.Index);
		}
		procedureOutMessage.WriteString(name);
		procedureOutMessage.WriteByte((byte)(dirty ? 1u : 0u));
		procedureOutMessage.WriteByte((byte)numSubsequentMsgs);
		return procedureOutMessage;
	}

	protected virtual ProcedureOutMessage BuildParamsMessage(ProtocolVersion protocolVersion)
	{
		ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.RxPresetParams);
		procedureOutMessage.WriteUshort((ushort)presetParams.ActiveCount);
		foreach (Param presetParam in presetParams)
		{
			if (presetParam.Active)
			{
				procedureOutMessage.WriteUshort((ushort)presetParam.Address.ID);
				if ((int)protocolVersion >= 1)
				{
					procedureOutMessage.WriteByte(presetParam.Address.Position);
				}
				procedureOutMessage.WriteMag7Uint(presetParam.RawValue);
			}
		}
		return procedureOutMessage;
	}

	protected virtual ProcedureOutMessage[] BuildExtendedDataMessages(ProtocolVersion protocolVersion)
	{
		return new ProcedureOutMessage[0];
	}

	protected virtual ProcedureOutMessage BuildPresetEndMessage(ProtocolVersion protocolVersion)
	{
		return new ProcedureOutMessage(CommMsgID.RxPresetEnd);
	}

	public virtual void Save(XmlWriter writer)
	{
		string localName = GetType().Name;
		writer.WriteStartElement(localName, xmlNamespaceUri);
		writer.WriteAttributeString("SchemaVersion", XmlConvert.ToString(PresetSchemaVersion));
		SavePreset(writer);
	}

	protected virtual void SavePreset(XmlWriter writer)
	{
		writer.WriteElementString("Name", name);
		writer.WriteStartElement("Params");
		SaveParams(writer);
		writer.WriteEndElement();
		SaveExtendedData(writer);
		writer.WriteEndElement();
	}

	protected virtual void SaveExtendedData(XmlWriter writer)
	{
	}

	protected virtual void SaveParams(XmlWriter writer)
	{
		foreach (Param presetParam in presetParams)
		{
			if (presetParam.Active)
			{
				writer.WriteStartElement("Param");
				writer.WriteElementString("ID", XmlConvert.ToString((ushort)presetParam.Address.ID));
				writer.WriteElementString("Position", XmlConvert.ToString(presetParam.Address.Position));
				writer.WriteElementString("Value", XmlConvert.ToString(presetParam.RawValue));
				writer.WriteElementString("Name", presetParam.Name);
				writer.WriteElementString("Text", presetParam.ValueString);
				writer.WriteEndElement();
			}
		}
	}

	public virtual void Load(XmlReader reader)
	{
		string localname = GetType().Name;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(reader);
		XmlNodeReader xmlNodeReader = new XmlNodeReader(xmlDocument);
		xmlNodeReader.MoveToContent();
		decimal schemaVersion = 1.0m;
		if (xmlNodeReader.HasAttributes)
		{
			string attribute = xmlNodeReader.GetAttribute("SchemaVersion");
			if (attribute != null)
			{
				schemaVersion = XmlConvert.ToDecimal(attribute);
			}
		}
		xmlNodeReader.ReadStartElement(localname, xmlNamespaceUri);
		LoadPreset(xmlNodeReader, schemaVersion);
		xmlNodeReader.ReadEndElement();
		OnLoaded();
	}

	protected virtual void LoadPreset(XmlNodeReader nodeReader, decimal schemaVersion)
	{
		name = nodeReader.ReadElementString("Name");
		nodeReader.ReadStartElement("Params");
		LoadParams(nodeReader, schemaVersion);
		nodeReader.ReadEndElement();
		LoadExtendedData(nodeReader, schemaVersion);
	}

	protected virtual void LoadParams(XmlNodeReader nodeReader, decimal schemaVersion)
	{
		while (nodeReader.Name == "Param")
		{
			nodeReader.ReadStartElement();
			ParamAddress paramAddress = new ParamAddress
			{
				ID = (ParamID)XmlConvert.ToUInt16(nodeReader.ReadElementString("ID"))
			};
			if (schemaVersion >= 1.1m)
			{
				paramAddress.Position = XmlConvert.ToByte(nodeReader.ReadElementString("Position"));
			}
			else
			{
				paramAddress.Position = ParamAddress.PositionUnused;
			}
			Param param = presetParams.GetParam(paramAddress);
			param.RawValue = XmlConvert.ToUInt32(nodeReader.ReadElementString("Value"));
			while (nodeReader.LocalName == "Name" || nodeReader.LocalName == "Text")
			{
				nodeReader.Skip();
			}
			nodeReader.ReadEndElement();
		}
	}

	protected virtual void LoadExtendedData(XmlNodeReader nodeReader, decimal schemaVersion)
	{
	}

	public virtual void SetPreConversionDefaults()
	{
	}

	public virtual bool CanIgnoreMissingConversionParam(Param sourceParam)
	{
		return false;
	}

	public virtual ModifierAssignParam[] GetModifierAssignParams(ModifierGroupID groupID)
	{
		return null;
	}

	public void LoadModifierGroup(ProcedureInMessage modifiersMsg, ProtocolVersion protocolVersion)
	{
		ModifierGroupID groupID = (ModifierGroupID)modifiersMsg.ReadUshort();
		int num = modifiersMsg.ReadUshort();
		ComplexParamItem[] array = new ComplexParamItem[num];
		for (int i = 0; i < num; i++)
		{
			ParamAddress paramAddress = new ParamAddress
			{
				ID = (ParamID)modifiersMsg.ReadUshort()
			};
			if ((int)protocolVersion >= 1)
			{
				paramAddress.Position = modifiersMsg.ReadByte();
			}
			else
			{
				paramAddress.Position = ParamAddress.PositionUnused;
			}
			Param param = Params[paramAddress];
			array[i] = new ComplexParamItem(paramAddress.ToPackedUint(), param.Name);
		}
		lockoutParamDirty = true;
		try
		{
			ModifierAssignParam[] modifierAssignParams = GetModifierAssignParams(groupID);
			ModifierAssignParam[] array2 = modifierAssignParams;
			foreach (ModifierAssignParam modifierAssignParam in array2)
			{
				modifierAssignParam.Converters.Clear();
				modifierAssignParam.Converters.Add(new ModifierAssignParamConverter(array));
			}
		}
		catch (Exception ex)
		{
			throw new PresetException("Invalid linkable parameters list.  " + ex.Message);
		}
		finally
		{
			lockoutParamDirty = false;
		}
	}

	protected virtual void OnLoaded()
	{
	}

	protected virtual void OnDirtyChanged()
	{
		if (this.DirtyChanged != null)
		{
			this.DirtyChanged(this, EventArgs.Empty);
		}
	}

	protected virtual void OnParamChanged()
	{
	}

	protected virtual void OnDirtySet()
	{
		if (this.DirtySet != null)
		{
			this.DirtySet(this, EventArgs.Empty);
		}
	}

	public virtual void Copy(XPreset src)
	{
		name = src.name;
		dirty = src.dirty;
		xmlNamespaceUri = src.xmlNamespaceUri;
		foreach (Param presetParam in presetParams)
		{
			presetParam.CopyCore(src.Params.GetParam(presetParam.Address));
		}
	}

	public void ValidateModifierAssignments()
	{
		if (!HasModifiers)
		{
			return;
		}
		ModifierGroupID[] activeModifierGroups = ActiveModifierGroups;
		foreach (ModifierGroupID groupID in activeModifierGroups)
		{
			ModifierAssignParam[] modifierAssignParams = GetModifierAssignParams(groupID);
			if (modifierAssignParams == null)
			{
				continue;
			}
			ModifierAssignParam[] array = modifierAssignParams;
			foreach (ModifierAssignParam modifierAssignParam in array)
			{
				if (!modifierAssignParam.IsValidRawValue(modifierAssignParam.RawValue))
				{
					throw new InvalidOperationException("Modifier assignment is invalid. " + modifierAssignParam.ToString());
				}
			}
		}
	}

	private void ParamValChanged(object sender, EventArgs e)
	{
		OnParamChanged();
		if (!lockoutParamDirty)
		{
			Dirty = true;
		}
	}
}
