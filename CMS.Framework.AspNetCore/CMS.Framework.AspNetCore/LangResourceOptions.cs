namespace CMS.Framework.AspNetCore;

public class LangResourceOptions
{
	internal static readonly string[] DefaultLangFolders = new string[3] { "Langs", "Strings", "Languages" };

	public bool ReloadOnChanged { get; set; }

	public string[]? LangFolders { get; set; }

	internal static LangResourceOptions FromDefault()
	{
		return new LangResourceOptions
		{
			LangFolders = DefaultLangFolders,
			ReloadOnChanged = true
		};
	}
}
