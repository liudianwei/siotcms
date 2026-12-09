namespace CMS.Data.Stressing;

public interface IBackupPackageFactory
{
	string Id { get; }

	string Name { get; }

	DataTypes Types { get; }

	DataStore DataStore { get; }

	DataPackage CreateDataPackage(ProjectIdentity identity, PathInfo pathInfo);
}
