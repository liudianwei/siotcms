using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CMS.Data.Stressing;

public class AnyTablePackageFactory : DataStore, IBackupPackageFactory
{
	public DataTypes Types { get; }

	public Func<ProjectIdentity, List<TableIdentity>> IdentitiesFactory { get; }

	public IServiceProvider ServiceProvider { get; }

	public DataStore DataStore => this;

	public Dictionary<string, List<List<object>>> AdditionDatas { get; set; }

	public Dictionary<string, List<string>> AdditionDataColumns { get; set; }

	public AnyTablePackageFactory(string id, string name, DataTypes types, Func<ProjectIdentity, List<TableIdentity>> identitiesFactory, IServiceProvider serviceProvider)
		: base(id, name)
	{
		Types = types;
		IdentitiesFactory = identitiesFactory;
		ServiceProvider = serviceProvider;
	}

	public AnyTablePackageFactory(string id, string name, DataTypes types, List<TableIdentity> identities, IServiceProvider serviceProvider)
		: this(id, name, types, (ProjectIdentity _) => identities, serviceProvider)
	{
	}

	public DataPackage CreateDataPackage(ProjectIdentity identity, PathInfo pathInfo)
	{
		List<TableIdentity> tableIdentitys = (from x in IdentitiesFactory(identity)
			select new TableIdentity(identity.ProjectId + x.DatabaseName, x.TableName, x.BackupMode)).ToList();
		return new TableDataStore(Id, Name, Types, tableIdentitys, pathInfo, ServiceProvider.GetRequiredService<ILogger<TableDataStore>>())
		{
			AdditionDatas = AdditionDatas,
			AdditionDataColumns = AdditionDataColumns
		};
	}
}
