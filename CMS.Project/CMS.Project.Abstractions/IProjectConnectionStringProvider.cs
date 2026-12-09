namespace CMS.Project.Abstractions;

public interface IProjectConnectionStringProvider
{
	string CreateConnectionString(string databaseIdentifier);
}
