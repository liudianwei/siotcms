namespace CMS.Data.Stressing;

public readonly record struct ProjectIdentity
{
	public string? ProjectId { get; }

	public string? ProjectPath { get; }

	public ProjectIdentity(string projectId, string projectPath)
	{
		ProjectId = projectId;
		ProjectPath = projectPath;
	}
}
