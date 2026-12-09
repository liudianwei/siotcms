namespace CMS.Project.Abstractions;

public interface IProjectActionWith
{
	Project Project { get; set; }

	bool All { get; set; }
}
