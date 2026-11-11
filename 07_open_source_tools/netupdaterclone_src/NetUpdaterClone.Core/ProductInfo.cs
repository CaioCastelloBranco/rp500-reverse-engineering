using System.Collections.Generic;

namespace NetUpdaterClone.Core;

public sealed class ProductInfo
{
	public string Name = "Unspecified";

	public int ProductId = 127;

	public int UpdateProductId = 127;

	public int FamilyId = 127;

	public int BrandId;

	public string SpecialPreInstructions = "";

	public string BrandName = "";

	public string FamilyName = "";

	public List<PortInfo> Ports = new List<PortInfo>();

	public List<UpdateConfig> Revisions = new List<UpdateConfig>();
}
