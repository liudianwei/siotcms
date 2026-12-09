using CommandDotNet;

namespace CMS.Host;

public class RunOptions : IArgumentModel
{
	[Operand("ProjectPath", 8, Description = "Project path")]
	public string? ProjectPath { get; set; }

	[Option('d', "detach", 11, Description = "detach run")]
	public bool Detach { get; set; }
}
