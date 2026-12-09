using System;

namespace CMS.Data.Stressing;

[Obsolete("请使用IBackupPackageFactory", true)]
public interface IDataPackageFactory
{
	string Id { get; }

	string Name { get; }

	DataTypes Types { get; }

	DataStore DataStore { get; }

	DataPackage CreateDataPackage(ProjectIdentity identity, string dir);
}
