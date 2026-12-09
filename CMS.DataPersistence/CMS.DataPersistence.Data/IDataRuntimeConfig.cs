using System.Collections;
using System.Collections.Generic;
using Ao.Stock;

namespace CMS.DataPersistence.Data;

public interface IDataRuntimeConfig : IStockEnvironment, IEnumerable<IStockIntangible>, IEnumerable
{
	string SqliteFolder { get; }

	string SqliteFullPath { get; }

	string DatabaseVersion { get; }

	IDataSourceProvider? GetCurrentProvider();

	string? CreateConnectionString(string database);
}
