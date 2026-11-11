using System;
using System.IO;
using System.Text;
using System.Xml;
using Hmg.Comm;

namespace Hmg.Device.Gnx;

public class GenetxModel : ICloneable
{
	public const int MaxNameLength = 10;

	private string name;

	private GenetxVersion version;

	private byte[] data;

	private GenetxModelType modelType;

	private SecondaryAmpChannel channel;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (value.Length > 10)
			{
				throw new ArgumentException("Model names are limited to " + 10 + " characters");
			}
			name = value;
		}
	}

	public GenetxModelType ModelType
	{
		get
		{
			return modelType;
		}
		set
		{
			modelType = value;
		}
	}

	public SecondaryAmpChannel Channel
	{
		get
		{
			return channel;
		}
		set
		{
			channel = value;
		}
	}

	public bool Custom
	{
		get
		{
			if (channel != SecondaryAmpChannel.CustomChannel1)
			{
				return channel == SecondaryAmpChannel.CustomChannel2;
			}
			return true;
		}
	}

	public byte[] Data
	{
		get
		{
			return data;
		}
		set
		{
			data = value;
		}
	}

	public GenetxVersion Version => version;

	public UserDataSection DataSection => GetDataSectionFromTypeAndVersion(modelType, version);

	public static GenetxModelType GetModelTypeFromDataSection(UserDataSection section)
	{
		switch (section)
		{
		case UserDataSection.GenetxAmp:
		case UserDataSection.GenetxV2Amp:
			return GenetxModelType.Amp;
		case UserDataSection.GenetxCab:
		case UserDataSection.GenetxV2Cab:
			return GenetxModelType.Cabinet;
		default:
			throw new ArgumentOutOfRangeException("An invalid data section was specified");
		}
	}

	public static GenetxVersion GetGenetxVersionFromDataSection(UserDataSection section)
	{
		switch (section)
		{
		case UserDataSection.GenetxAmp:
		case UserDataSection.GenetxCab:
			return GenetxVersion.Version1;
		case UserDataSection.GenetxV2Amp:
		case UserDataSection.GenetxV2Cab:
			return GenetxVersion.Version2;
		default:
			throw new ArgumentOutOfRangeException("An invalid data section was specified");
		}
	}

	public static UserDataSection GetDataSectionFromTypeAndVersion(GenetxModelType modelType, GenetxVersion version)
	{
		switch (modelType)
		{
		case GenetxModelType.Amp:
			switch (version)
			{
			case GenetxVersion.Version1:
				return UserDataSection.GenetxAmp;
			case GenetxVersion.Version2:
				return UserDataSection.GenetxV2Amp;
			}
			break;
		case GenetxModelType.Cabinet:
			switch (version)
			{
			case GenetxVersion.Version1:
				return UserDataSection.GenetxCab;
			case GenetxVersion.Version2:
				return UserDataSection.GenetxV2Cab;
			}
			break;
		}
		throw new InvalidOperationException("Invalid model type or version");
	}

	public static bool IsDataSectionModelType(UserDataSection section, GenetxModelType modelType)
	{
		if (((section == UserDataSection.GenetxAmp || section == UserDataSection.GenetxV2Amp) && modelType == GenetxModelType.Amp) || ((section == UserDataSection.GenetxCab || section == UserDataSection.GenetxV2Cab) && modelType == GenetxModelType.Cabinet))
		{
			return true;
		}
		return false;
	}

	public virtual ProcedureOutMessage Save(ProtocolVersion protocolVersion)
	{
		ProcedureOutMessage procedureOutMessage = new ProcedureOutMessage(CommMsgID.RxObject);
		procedureOutMessage.WriteByte((byte)DataSection);
		procedureOutMessage.WriteByte(4);
		procedureOutMessage.WriteUshort((ushort)channel);
		procedureOutMessage.WriteString(name);
		procedureOutMessage.WriteUshort((ushort)data.Length);
		procedureOutMessage.WriteData(data);
		return procedureOutMessage;
	}

	public virtual void Save(XmlWriter writer)
	{
		writer.WriteStartElement("GenetxModel");
		writer.WriteElementString("Version", version.ToString());
		writer.WriteElementString("Type", modelType.ToString());
		writer.WriteElementString("Channel", channel.ToString());
		writer.WriteElementString("Name", name);
		writer.WriteStartElement("Data");
		writer.WriteBase64(data, 0, data.Length);
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	public virtual void Save(Stream stream)
	{
		BinaryWriter binaryWriter = new BinaryWriter(stream, Encoding.ASCII);
		binaryWriter.Write((byte)DataSection);
		binaryWriter.Write(name.ToCharArray());
		binaryWriter.Write('\0');
		binaryWriter.Write((byte)(data.Length >> 8));
		binaryWriter.Write((byte)data.Length);
		binaryWriter.Write(data);
	}

	public virtual void Load(ProcedureInMessage genetxMsg, ProtocolVersion protocolVersion)
	{
		UserDataSection section = (UserDataSection)genetxMsg.ReadByte();
		modelType = GetModelTypeFromDataSection(section);
		version = GetGenetxVersionFromDataSection(section);
		genetxMsg.ReadByte();
		channel = (SecondaryAmpChannel)genetxMsg.ReadUshort();
		name = genetxMsg.ReadString().Trim();
		int num = genetxMsg.ReadUshort();
		if (num != genetxMsg.Data.Length - genetxMsg.ReadPosition)
		{
			throw new DeviceCommException("User data section data length is invalid");
		}
		data = new byte[num];
		Array.Copy(genetxMsg.Data, genetxMsg.ReadPosition, data, 0, data.Length);
	}

	public virtual void Load(XmlNodeReader reader, decimal schemaVersion)
	{
		reader.ReadStartElement("GenetxModel");
		if (schemaVersion == 1.2m)
		{
			version = (GenetxVersion)Enum.Parse(typeof(GenetxVersion), reader.ReadElementString("Version"));
		}
		else
		{
			version = GenetxVersion.Version1;
		}
		modelType = (GenetxModelType)Enum.Parse(typeof(GenetxModelType), reader.ReadElementString("Type"));
		channel = (SecondaryAmpChannel)Enum.Parse(typeof(SecondaryAmpChannel), reader.ReadElementString("Channel"));
		name = reader.ReadElementString("Name");
		string s = reader.ReadElementString("Data");
		data = Convert.FromBase64String(s);
		reader.ReadEndElement();
	}

	public virtual void Load(Stream stream)
	{
		BinaryReader binaryReader = new BinaryReader(stream, Encoding.ASCII);
		UserDataSection section = (UserDataSection)binaryReader.ReadByte();
		modelType = GetModelTypeFromDataSection(section);
		version = GetGenetxVersionFromDataSection(section);
		StringBuilder stringBuilder = new StringBuilder(10);
		while (true)
		{
			char c = binaryReader.ReadChar();
			if (c == '\0')
			{
				break;
			}
			stringBuilder.Append(c);
		}
		name = stringBuilder.ToString();
		int num = binaryReader.ReadByte();
		num = (num << 8) | binaryReader.ReadByte();
		data = binaryReader.ReadBytes(num);
	}

	public object Clone()
	{
		GenetxModel genetxModel = (GenetxModel)Activator.CreateInstance(GetType());
		genetxModel.name = name;
		genetxModel.version = version;
		genetxModel.modelType = modelType;
		genetxModel.channel = channel;
		genetxModel.data = (byte[])data.Clone();
		return genetxModel;
	}
}
