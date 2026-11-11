using System.Globalization;

namespace NetUpdaterClone.Core;

public static class VersionComparer
{
	public static int Compare(string a, string b)
	{
		Parse(a, out var major, out var minor);
		Parse(b, out var major2, out var minor2);
		if (major != major2)
		{
			if (major <= major2)
			{
				return -1;
			}
			return 1;
		}
		if (minor == minor2)
		{
			return 0;
		}
		if (minor <= minor2)
		{
			return -1;
		}
		return 1;
	}

	public static bool IsNewer(string revision, string current)
	{
		return Compare(revision, current) > 0;
	}

	private static void Parse(string s, out int major, out int minor)
	{
		major = 0;
		minor = 0;
		if (string.IsNullOrEmpty(s))
		{
			return;
		}
		string[] array = s.Split('.');
		int num = 0;
		if (array.Length >= 1 && int.TryParse(array[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			major = result;
			num++;
		}
		if (array.Length >= 2 && int.TryParse(array[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
		{
			minor = result2;
			num++;
		}
		if (num == 1 && int.TryParse(array[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result3))
		{
			major = result3;
			if (array.Length >= 2 && int.TryParse(array[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result4))
			{
				minor = result4;
			}
		}
	}
}
