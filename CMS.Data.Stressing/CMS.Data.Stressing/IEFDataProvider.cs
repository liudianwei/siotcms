using System.Collections.Generic;
using CMS.Project;

namespace CMS.Data.Stressing;

public interface IEFDataProvider
{
	string ProviderName { get; }

	string EFMigrationTableName { get; }

	IList<EFMigrationItem> GetMigrationItems(ProjectInfo projectInfo);

	void Restore(ProjectInfo projectInfo, IList<EFMigrationItem> items);
}
