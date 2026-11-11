namespace NetUpdaterClone.Core;

public sealed class UpdateConfig
{
	public string Version = "Unspecified";

	public string ReleaseDate = "Unspecified";

	public string ImageUrl = "";

	public string ReleaseNotesUrl = "";

	public string SpecialPostInstructions = "";

	public override string ToString()
	{
		return Version + " - " + ReleaseDate;
	}
}
