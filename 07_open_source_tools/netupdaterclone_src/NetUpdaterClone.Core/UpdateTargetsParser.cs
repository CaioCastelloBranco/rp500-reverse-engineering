using System;
using System.Collections.Generic;
using System.Xml;

namespace NetUpdaterClone.Core;

public static class UpdateTargetsParser
{
	public static List<ProductInfo> Parse(string xmlText)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(xmlText);
		}
		catch (XmlException ex)
		{
			throw new InvalidOperationException("Invalid Targets File: " + ex.Message);
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		if (documentElement == null || documentElement.Name != "Config")
		{
			throw new InvalidOperationException("Invalid element encountered. Expecting Config");
		}
		List<ProductInfo> list = new List<ProductInfo>();
		foreach (XmlElement item in Children(documentElement, "Brand"))
		{
			string text = Attr(item, "Name", "");
			int brandId = ((text == "Lexicon") ? 1 : ((text == "DigiTech") ? 2 : 0));
			foreach (XmlElement item2 in Children(item, "Family"))
			{
				int familyId = ParseHex(Attr(item2, "FamilyID", "0x7F"));
				foreach (XmlElement item3 in Children(item2, "Product"))
				{
					ProductInfo productInfo = new ProductInfo
					{
						BrandName = text,
						FamilyName = Attr(item2, "Name", ""),
						Name = Attr(item3, "Name", "Unspecified"),
						ProductId = ParseHex(Attr(item3, "ProductID", "0x7F")),
						FamilyId = familyId,
						BrandId = brandId,
						SpecialPreInstructions = Attr(item3, "SpecialPreInstructions", "")
					};
					string text2 = Attr(item3, "UpdateProductID", null);
					productInfo.UpdateProductId = (string.IsNullOrEmpty(text2) ? productInfo.ProductId : ParseHex(text2));
					XmlElement xmlElement = Child(item3, "Revisions");
					if (xmlElement != null)
					{
						foreach (XmlElement item4 in Children(xmlElement, "Revision"))
						{
							productInfo.Revisions.Add(new UpdateConfig
							{
								Version = Attr(item4, "Version", "Unspecified"),
								ReleaseDate = Attr(item4, "ReleaseDate", "Unspecified"),
								ImageUrl = Attr(item4, "ImageUrl", ""),
								ReleaseNotesUrl = Attr(item4, "ReleaseNotesUrl", ""),
								SpecialPostInstructions = Attr(item4, "SpecialPostInstructions", "")
							});
						}
					}
					XmlElement xmlElement2 = Child(item3, "Ports");
					if (xmlElement2 != null)
					{
						foreach (XmlElement item5 in Children(xmlElement2, "Port"))
						{
							productInfo.Ports.Add(new PortInfo
							{
								Name = Attr(item5, "Name", ""),
								Count = ParseInt(Attr(item5, "Count", "1"))
							});
						}
					}
					list.Add(productInfo);
				}
			}
		}
		return list;
	}

	private static IEnumerable<XmlElement> Children(XmlElement parent, string name)
	{
		foreach (XmlNode childNode in parent.ChildNodes)
		{
			if (childNode is XmlElement xmlElement && xmlElement.Name == name)
			{
				yield return xmlElement;
			}
		}
	}

	private static XmlElement Child(XmlElement parent, string name)
	{
		foreach (XmlNode childNode in parent.ChildNodes)
		{
			if (childNode is XmlElement xmlElement && xmlElement.Name == name)
			{
				return xmlElement;
			}
		}
		return null;
	}

	private static string Attr(XmlElement el, string name, string fallback)
	{
		string attribute = el.GetAttribute(name);
		if (!string.IsNullOrEmpty(attribute) || fallback == null)
		{
			return attribute;
		}
		return fallback;
	}

	private static int ParseHex(string s)
	{
		int num = 0;
		for (int i = 0; i < s.Length; i++)
		{
			int num2 = HexDigit(s[i]);
			if (num2 >= 0)
			{
				num = (num << 4) | num2;
			}
		}
		return num;
	}

	private static int HexDigit(char c)
	{
		if (c >= '0' && c <= '9')
		{
			return c - 48;
		}
		if (c >= 'a' && c <= 'f')
		{
			return c - 97 + 10;
		}
		if (c >= 'A' && c <= 'F')
		{
			return c - 65 + 10;
		}
		return -1;
	}

	private static int ParseInt(string s)
	{
		if (int.TryParse(s, out var result))
		{
			return result;
		}
		return 1;
	}
}
