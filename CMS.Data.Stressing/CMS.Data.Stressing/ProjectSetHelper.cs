namespace CMS.Data.Stressing;

public static class ProjectSetHelper
{
	public static string[] GetProjectTails()
	{
		return new string[3] { "_data", "_runtime", "_project" };
	}

	public static string[] GetProjectSets(string identity)
	{
		return new string[3]
		{
			identity + "_data",
			identity + "_runtime",
			identity + "_project"
		};
	}
}
