namespace CMS.Project;

public abstract class AuthProjectService : BaseProjectService
{
	public override bool AuthRequired { get; } = true;

	public override bool AllowTrial { get; } = true;

	public override bool AllowBaseAuth { get; } = true;
}
