namespace Hmg.Device;

public class FirmwareVersion
{
	private byte majorVersion;

	private byte minorVersion;

	public byte MajorVersion
	{
		get
		{
			return majorVersion;
		}
		set
		{
			majorVersion = value;
		}
	}

	public byte MinorVersion
	{
		get
		{
			return minorVersion;
		}
		set
		{
			minorVersion = value;
		}
	}

	private FirmwareVersion()
	{
	}

	public FirmwareVersion(byte majorVersion, byte minorVersion)
	{
		this.majorVersion = majorVersion;
		this.minorVersion = minorVersion;
	}

	public static FirmwareVersion FromBcd(byte msb, byte lsb)
	{
		FirmwareVersion firmwareVersion = new FirmwareVersion();
		firmwareVersion.majorVersion = (byte)(msb & 0xF);
		firmwareVersion.majorVersion += (byte)((msb >> 4) * 16);
		firmwareVersion.minorVersion = (byte)(lsb & 0xF);
		firmwareVersion.minorVersion += (byte)((lsb >> 4) * 10);
		if (msb == 0)
		{
			firmwareVersion.majorVersion = (byte)(lsb >> 4);
			firmwareVersion.minorVersion = (byte)(lsb & 0xF);
		}
		return firmwareVersion;
	}

	public override string ToString()
	{
		if (majorVersion > 9)
		{
			return $"{majorVersion:X}{minorVersion}";
		}
		return $"{majorVersion}.{minorVersion}";
	}

	public static bool operator ==(FirmwareVersion v1, FirmwareVersion v2)
	{
		if (v1.majorVersion == v2.majorVersion)
		{
			return v1.minorVersion == v2.minorVersion;
		}
		return false;
	}

	public static bool operator !=(FirmwareVersion v1, FirmwareVersion v2)
	{
		if (v1.majorVersion == v2.majorVersion)
		{
			return v1.minorVersion != v2.minorVersion;
		}
		return true;
	}

	public static bool operator >(FirmwareVersion v1, FirmwareVersion v2)
	{
		int num = v1.majorVersion * 256 + v1.minorVersion;
		int num2 = v2.majorVersion * 256 + v2.minorVersion;
		return num > num2;
	}

	public static bool operator >=(FirmwareVersion v1, FirmwareVersion v2)
	{
		int num = v1.majorVersion * 256 + v1.minorVersion;
		int num2 = v2.majorVersion * 256 + v2.minorVersion;
		return num >= num2;
	}

	public static bool operator <(FirmwareVersion v1, FirmwareVersion v2)
	{
		int num = v1.majorVersion * 256 + v1.minorVersion;
		int num2 = v2.majorVersion * 256 + v2.minorVersion;
		return num < num2;
	}

	public static bool operator <=(FirmwareVersion v1, FirmwareVersion v2)
	{
		int num = v1.majorVersion * 256 + v1.minorVersion;
		int num2 = v2.majorVersion * 256 + v2.minorVersion;
		return num <= num2;
	}

	public override bool Equals(object ob)
	{
		if (ob is FirmwareVersion)
		{
			return (FirmwareVersion)ob == this;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode() ^ (majorVersion * 255 + minorVersion);
	}
}
