using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Unit.Connection.Models.Dtos.DBConnections;
using CMS.Unit.Connection.Models.Enums;

namespace CMS.Unit.Connection.Abstractions;

public interface IDBConnectionItemService
{
	Task<List<DBConnectionItemDto>> ItemAdd(DBConnectionItemAddIDto inDto);

	Task<DBConnectionItemPreviewODto> ItemPreview(DBConnectionItemPreviewIDto inDto);

	Task StatusSet(long id, StatusType statusType, bool isParentNode = false);

	Task ItemNameUpdate(ItemNameUpdateIDto inDto);

	Task<DBConnectionItemDto> ItemCopy(long itemId, string ItemName);

	Task Delete(long id, bool isParentNode = false);

	Task ItemSqlUpdate(ItemSqlUpdateIDto inDto);

	Task FieldConfigSave(FieldConfigInfoDto inDto);

	Task<List<string>> TableNamesGet(long connectionItemId);

	Task<FieldConfigInfoDto> TableFieldsGet(long itemId);

	Task<FieldConfigInfoDto> MappingTableFieldsGet(long itemId);

	Task<IEnumerable<FieldConfigDto>> TableFieldsGet(long connectionItemId, string tableName);

	Task<List<IDictionary<string, object?>>> DatatableDataGet(long itemId, int count);

	Task<List<DBConnectionItemDto>> GetAll();

	Task<DBConnectionItemDto> GetById(long itemId);
}
