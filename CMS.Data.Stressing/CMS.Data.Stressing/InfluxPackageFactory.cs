using Microsoft.Extensions.DependencyInjection;

namespace CMS.Data.Stressing;

public class InfluxPackageFactory : DataStore, IBackupPackageFactory
{
	public DataTypes Types { get; }

	public DataStore DataStore => this;

	public IServiceScopeFactory ServiceScopeFactory { get; }

	public InfluxPackageFactory(string id, string name, DataTypes types, IServiceScopeFactory serviceScopeFactory)
		: base(id, name)
	{
		Types = types;
		ServiceScopeFactory = serviceScopeFactory;
	}

	public DataPackage CreateDataPackage(ProjectIdentity identity, PathInfo dir)
	{
		return new InfluxDataPackage(Id, Name, dir, Types, ServiceScopeFactory, identity.ProjectId);
	}
}
