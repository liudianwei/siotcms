using CommandDotNet;

namespace CMS.Host;

public class BackupOptions : IArgumentModel
{
	[Operand("outputDirPath", 17, Description = "Output path for backup file")]
	public string OutputDirPath { get; set; }

	[Option("project", 112, Description = "Project path")]
	public string ProjectPath { get; set; }

	[Option("ids", 105, Description = "Include backup use ids, use , to split")]
	public string Ids { get; set; }

	[Option("all", 97, Description = "Is backup all")]
	public bool All { get; set; }
}
