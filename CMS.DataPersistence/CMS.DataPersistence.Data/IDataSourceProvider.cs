using Ao.Stock;

namespace CMS.DataPersistence.Data;

public interface IDataSourceProvider : IStockIntangible
{
	string Name { get; }

	string CreateConnectionString(string database);

	string? GetFilePath(string db);
}
