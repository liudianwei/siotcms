using FastBIRe;

namespace CMS.Unit.DataConfig.Abstractions;

public interface IDataMigrationProvider
{
	void Modify(string tableName, TableColumnDefine define);
}
