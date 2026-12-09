using CMS.Data.Stressing;
using CommandDotNet;

namespace CMS.Host;

public class RestoreOptions : IArgumentModel
{
	[Operand("backupFilePath", 33, Description = "Backup file path to restore")]
	public string BackupFilePath { get; set; }

	[Option("project", 112, Description = "Project path")]
	public string ProjectPath { get; set; }

	[Option("ids", 105, Description = "Include clean use ids, use , to split")]
	public string Ids { get; set; }

	[Option("all", 97, Description = "Is clean all")]
	public bool All { get; set; }

	[Option("mode", 109, Description = "Restore mode")]
	public RestoreMode RestoreMode { get; set; }
}
