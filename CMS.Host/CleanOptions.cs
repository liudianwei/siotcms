using CommandDotNet;

namespace CMS.Host;

public class CleanOptions : IArgumentModel
{
	[Option("project", 112, Description = "Project path")]
	public string ProjectPath { get; set; }

	[Option("ids", 105, Description = "Include clean use ids, use , to split")]
	public string Ids { get; set; }

	[Option("all", 97, Description = "Is clean all")]
	public bool All { get; set; }
}
